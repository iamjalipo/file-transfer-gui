# Win95 Classic File Transfer

A safe, standalone Windows 95/98-style file copy and move dialog for Windows 10/11 — with **wicker fruit baskets** and **spinning eggplants** flying across in randomized arcs (including the occasional overshoot and airball).

## Features

- **Authentic Windows 95/98 UI**: Custom-drawn 3D beveled gray frame (`#C0C0C0`), navy blue title bar (`#000080`), segmented progress bar, and classic `Cancel` / `Confirm File Replace` dialogs.
- **Fruit Baskets & Eggplants Animation**: Wicker baskets with fruit peeking out, tossing 1 or 2 spinning purple eggplants per wave — most land dead-center, some overshoot off the screen, and some drop short.
- **Safe Explorer `Ctrl+V` Interceptor (System Tray)**: Intercepts `Ctrl+C`/`Ctrl+X` → `Ctrl+V` inside File Explorer and Desktop **without** hooking `explorer.exe` or modifying system files, so it survives Windows updates cleanly.
  - Passes text/image pastes, rename boxes, address bar, and virtual folders straight through untouched.
  - Persists your toggle in `%APPDATA%\Win95Copy\settings.json`.
- **Explorer `Send to` & Drag-and-Drop**: Add a `Win95 Copy` shortcut to the right-click `Send to` menu, or drag files directly into the launcher window.
- **Classic Setup & Uninstaller**: Per-user installer (`Win95CopySetup`) with no admin rights required, Desktop/Start Menu/`Send to` shortcuts, optional startup, and full registration in **Windows Settings → Apps → Installed apps**.

## Requirements

- Windows 10 / 11
- [.NET 10 SDK](https://dotnet.microsoft.com/) (to build) or .NET 10 Desktop Runtime (to run)

## Build

```powershell
# Build main app
dotnet build Win95Copy.csproj -c Release

# Preview the dialog directly
.\bin\Release\net10.0-windows\Win95Copy.exe --demo
```

### Build the Installer (`Win95CopySetup.exe`)

```powershell
New-Item -ItemType Directory -Path dist -Force | Out-Null
Compress-Archive -Path `
  bin\Release\net10.0-windows\Win95Copy.exe, `
  bin\Release\net10.0-windows\Win95Copy.dll, `
  bin\Release\net10.0-windows\Win95Copy.runtimeconfig.json, `
  bin\Release\net10.0-windows\Win95Copy.deps.json `
  -DestinationPath dist\payload.zip -Force

dotnet build installer\Win95CopySetup.csproj -c Release -o dist\Setup
```

## CLI Usage

```powershell
Win95Copy.exe --demo                          # Preview classic dialog
Win95Copy.exe --tray                          # Start minimized in system tray
Win95Copy.exe --copy <dest> <src1> [src2...]  # Copy files/folders
Win95Copy.exe --move <dest> <src1> [src2...]  # Move files/folders
Win95Copy.exe --sendto <src1> [src2...]       # Prompt destination, then copy
```
