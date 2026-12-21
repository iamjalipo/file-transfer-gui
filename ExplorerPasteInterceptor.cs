using System.Collections.Specialized;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Text;

namespace Win95Copy;

internal sealed record PasteRequest(TransferMode Mode, string[] Sources, string Destination, nint ExplorerHwnd);

internal sealed class ExplorerPasteInterceptor : IDisposable
{
    private const int WH_KEYBOARD_LL = 13;
    private const int WM_KEYDOWN = 0x0100;
    private const int WM_SYSKEYDOWN = 0x0104;
    private const int VK_V = 0x56;
    private const int VK_CONTROL = 0x11;
    private const int VK_SHIFT = 0x10;
    private const int VK_MENU = 0x12;
    private const int VK_LWIN = 0x5B;
    private const int VK_RWIN = 0x5C;
    private const uint CF_HDROP = 15;
    private static readonly nuint MagicExtraInfo = 0x57393543; // "W95C"

    private delegate nint LowLevelKeyboardProc(int nCode, nint wParam, nint lParam);

    [StructLayout(LayoutKind.Sequential)]
    private struct KBDLLHOOKSTRUCT
    {
        public uint vkCode;
        public uint scanCode;
        public uint flags;
        public uint time;
        public nuint dwExtraInfo;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct GUITHREADINFO
    {
        public int cbSize;
        public uint flags;
        public nint hwndActive;
        public nint hwndFocus;
        public nint hwndCapture;
        public nint hwndMenuOwner;
        public nint hwndMoveSize;
        public nint hwndCaret;
        public RECT rcCaret;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct RECT
    {
        public int Left, Top, Right, Bottom;
    }

    [DllImport("user32.dll", SetLastError = true)]
    private static extern nint SetWindowsHookEx(int idHook, LowLevelKeyboardProc lpfn, nint hMod, uint dwThreadId);

    [DllImport("user32.dll", SetLastError = true)]
    private static extern bool UnhookWindowsHookEx(nint hhk);

    [DllImport("user32.dll")]
    private static extern nint CallNextHookEx(nint hhk, int nCode, nint wParam, nint lParam);

    [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
    private static extern nint GetModuleHandle(string? lpModuleName);

    [DllImport("user32.dll")]
    private static extern nint GetForegroundWindow();

    [DllImport("user32.dll", CharSet = CharSet.Unicode)]
    private static extern int GetClassName(nint hWnd, StringBuilder lpClassName, int nMaxCount);

    [DllImport("user32.dll")]
    private static extern short GetAsyncKeyState(int vKey);

    [DllImport("user32.dll")]
    private static extern bool IsClipboardFormatAvailable(uint format);

    [DllImport("user32.dll")]
    private static extern uint GetWindowThreadProcessId(nint hWnd, out uint processId);

    [DllImport("user32.dll")]
    private static extern bool GetGUIThreadInfo(uint idThread, ref GUITHREADINFO lpgui);

    [DllImport("user32.dll")]
    private static extern void keybd_event(byte bVk, byte bScan, uint dwFlags, nuint dwExtraInfo);

    private const uint KEYEVENTF_KEYUP = 0x0002;

    private readonly Control _marshalControl;
    private readonly Action<PasteRequest> _onPasteDetected;
    private readonly LowLevelKeyboardProc _proc;
    private nint _hookId;
    private bool _disposed;

    public bool IsEnabled => _hookId != 0;

    public ExplorerPasteInterceptor(Control marshalControl, Action<PasteRequest> onPasteDetected)
    {
        _marshalControl = marshalControl;
        _onPasteDetected = onPasteDetected;
        _proc = HookCallback;
    }

    public void Enable()
    {
        if (_disposed || _hookId != 0) return;
        using var curProcess = Process.GetCurrentProcess();
        using var curModule = curProcess.MainModule;
        nint modHandle = GetModuleHandle(curModule?.ModuleName);
        _hookId = SetWindowsHookEx(WH_KEYBOARD_LL, _proc, modHandle, 0);
    }

    public void Disable()
    {
        if (_hookId == 0) return;
        UnhookWindowsHookEx(_hookId);
        _hookId = 0;
    }

    private nint HookCallback(int nCode, nint wParam, nint lParam)
    {
        if (nCode >= 0 && (wParam == WM_KEYDOWN || wParam == WM_SYSKEYDOWN))
        {
            var kb = Marshal.PtrToStructure<KBDLLHOOKSTRUCT>(lParam);

            // Ignore synthetic keystrokes we replayed ourselves
            if (kb.dwExtraInfo == MagicExtraInfo)
            {
                return CallNextHookEx(_hookId, nCode, wParam, lParam);
            }

            if (kb.vkCode == VK_V && IsPureCtrlPressed())
            {
                nint fg = GetForegroundWindow();
                if (fg != 0 && IsExplorerOrDesktopWindow(fg) && !IsTextInputFocused(fg))
                {
                    if (IsClipboardFormatAvailable(CF_HDROP))
                    {
                        // Defer COM/Clipboard inspection off the WH_KEYBOARD_LL callback thread
                        _marshalControl.BeginInvoke(() => HandlePotentialPaste(fg));
                        return 1;
                    }
                }
            }
        }

        return CallNextHookEx(_hookId, nCode, wParam, lParam);
    }

    private void HandlePotentialPaste(nint explorerHwnd)
    {
        try
        {
            string? destination = TryGetExplorerFolderPath(explorerHwnd);
            if (string.IsNullOrWhiteSpace(destination) || !Directory.Exists(destination))
            {
                ReplayCtrlV();
                return;
            }

            if (!Clipboard.ContainsFileDropList())
            {
                ReplayCtrlV();
                return;
            }

            StringCollection dropList = Clipboard.GetFileDropList();
            if (dropList.Count == 0)
            {
                ReplayCtrlV();
                return;
            }

            var sources = new string[dropList.Count];
            dropList.CopyTo(sources, 0);

            TransferMode mode = IsMoveDropEffect() ? TransferMode.Move : TransferMode.Copy;
            _onPasteDetected(new PasteRequest(mode, sources, destination, explorerHwnd));
        }
        catch
        {
            ReplayCtrlV();
        }
    }

    private static bool IsPureCtrlPressed()
    {
        bool ctrl = (GetAsyncKeyState(VK_CONTROL) & 0x8000) != 0;
        bool shift = (GetAsyncKeyState(VK_SHIFT) & 0x8000) != 0;
        bool alt = (GetAsyncKeyState(VK_MENU) & 0x8000) != 0;
        bool win = (GetAsyncKeyState(VK_LWIN) & 0x8000) != 0 || (GetAsyncKeyState(VK_RWIN) & 0x8000) != 0;
        return ctrl && !shift && !alt && !win;
    }

    private static bool IsExplorerOrDesktopWindow(nint hwnd)
    {
        string cls = GetWindowClassName(hwnd);
        return cls is "CabinetWClass" or "ExploreWClass" or "Progman" or "WorkerW";
    }

    private static bool IsTextInputFocused(nint fgHwnd)
    {
        uint tid = GetWindowThreadProcessId(fgHwnd, out _);
        if (tid == 0) return false;

        var info = new GUITHREADINFO { cbSize = Marshal.SizeOf<GUITHREADINFO>() };
        if (!GetGUIThreadInfo(tid, ref info) || info.hwndFocus == 0) return false;

        string cls = GetWindowClassName(info.hwndFocus);
        return cls.Contains("Edit", StringComparison.OrdinalIgnoreCase) ||
               cls.Contains("RichEdit", StringComparison.OrdinalIgnoreCase) ||
               cls.Equals("Windows.UI.Core.CoreWindow", StringComparison.OrdinalIgnoreCase);
    }

    private static string GetWindowClassName(nint hwnd)
    {
        var sb = new StringBuilder(128);
        int len = GetClassName(hwnd, sb, sb.Capacity);
        return len > 0 ? sb.ToString(0, len) : "";
    }

    private static bool IsMoveDropEffect()
    {
        try
        {
            IDataObject? data = Clipboard.GetDataObject();
            if (data?.GetDataPresent("Preferred DropEffect") == true &&
                data.GetData("Preferred DropEffect") is MemoryStream ms)
            {
                byte[] bytes = new byte[4];
                if (ms.Read(bytes, 0, 4) == 4)
                {
                    int effect = BitConverter.ToInt32(bytes, 0);
                    return (effect & 2) != 0; // DROPEFFECT_MOVE
                }
            }
        }
        catch
        {
            // Default safely to Copy if clipboard effect cannot be read
        }
        return false;
    }

    private static string? TryGetExplorerFolderPath(nint hwnd)
    {
        string cls = GetWindowClassName(hwnd);
        if (cls is "Progman" or "WorkerW")
        {
            return Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory);
        }

        Type? shellType = Type.GetTypeFromProgID("Shell.Application");
        if (shellType is null) return null;

        dynamic shell = Activator.CreateInstance(shellType)!;
        dynamic windows = shell.Windows();
        int count = windows.Count;

        for (int i = 0; i < count; i++)
        {
            try
            {
                dynamic? win = windows.Item(i);
                if (win is null) continue;
                nint winHwnd = (nint)(long)win.HWND;
                if (winHwnd == hwnd)
                {
                    string? path = win.Document?.Folder?.Self?.Path as string;
                    if (!string.IsNullOrWhiteSpace(path))
                    {
                        return path;
                    }
                }
            }
            catch
            {
                // Skip non-standard Explorer tabs/windows
            }
        }
        return null;
    }

    private static void ReplayCtrlV()
    {
        keybd_event(VK_V, 0, 0, MagicExtraInfo);
        keybd_event(VK_V, 0, KEYEVENTF_KEYUP, MagicExtraInfo);
    }

    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;
        Disable();
    }
}
