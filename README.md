<div align="center">

<img src="assets/hero-banner.jpg" alt="Win95 Classic File Transfer Eggplant Edition Banner" width="100%" />

```text
__        ___       ___  ____   _____                   
\ \      / (_)_ __ / _ \| ___| / ____|___  _ __  _   _  
 \ \ /\ / /| | '_ \ (_) |___ \| |   / _ \| '_ \| | | | 
  \ V  V / | | | | \__, |___) | |__| (_) | |_) | |_| | 
   \_/\_/  |_|_| |_| /_/|____/ \____\___/| .__/ \__, | 
                                         |_|    |___/  
             ~~~ Eggplant Basket Edition ~~~
```

# 🍆 Win95 Classic File Transfer

**Modern Windows file copying is too serious. We fixed it.**

A completely safe, open-source, pixel-retro **Windows 95/98 copy dialog** for Windows 10/11 — except instead of boring flying paper sheets, it tosses **spinning eggplants between two wicker fruit baskets** (and sometimes completely misses).

[![Windows](https://img.shields.io/badge/Windows-10%20%7C%2011-0078D6?style=for-the-badge&logo=windows&logoColor=white)](https://github.com)
[![.NET 10](https://img.shields.io/badge/.NET-10.0%20WinForms-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/)
[![License](https://img.shields.io/badge/License-MIT-2ea44f?style=for-the-badge)](LICENSE)
[![Chaos Level](https://img.shields.io/badge/Vibe-Certified%20Troll-7B2CBF?style=for-the-badge)](README.md)

</div>

---

## 📸 Live App Screenshot

<div align="center">
  <img src="assets/preview.png" alt="Live Win95 Classic File Transfer dialog with wicker fruit baskets and spinning eggplants" width="440" />
  <br />
  <sub><em>Actual running dialog on Windows 11 — 100% immune to dark mode, rounded corners, and boring progress bars.</em></sub>
</div>

---

## 📐 Eggplant Physics v1.0 (Infographic)

Behind every copy operation is a rigorously unscientific trajectory engine tossing **1 or 2 spinning eggplants per wave**:

<div align="center">
  <img src="assets/eggplant-physics.jpg" alt="Eggplant Physics v1.0 trajectory analysis infographic" width="100%" />
</div>

| Throw Type | Probability | Trajectory | Actual File Status |
| :--- | :---: | :--- | :--- |
| 🟢 **SWISH** | **~65%** | Steep launch from dead-center of left basket, clean drop into right basket | Safely copied! |
| 🔴 **OVERSHOOT** | **~18%** | Yeeted way too hard right over the target basket and off the screen | Still safely copied! |
| 🟠 **AIRBALL** | **~17%** | Sad weak throw that drops straight into the void halfway across | Also safely copied! |

> **Zero data loss guaranteed.** Only the *visual* eggplants are chaotic — the real file engine uses buffered 128 KB streaming, preserves timestamps, prompts before overwriting, and cleans up partial files if you hit `Cancel`.

---

## ⚙️ How Safe `Ctrl+V` Interception Works

Unlike DLL-injecting Explorer mods, **Win95Copy** never touches `explorer.exe` or system files, so it **survives Windows updates cleanly**.

```mermaid
flowchart LR
    A["User presses Ctrl+V"] --> B{"Foreground is\nExplorer / Desktop?"}
    B -- No --> P["Pass straight to Windows"]
    B -- Yes --> C{"Typing in Rename /\nAddress Bar?"}
    C -- Yes --> P
    C -- No --> D{"Clipboard has\nfiles (CF_HDROP)?"}
    D -- No --> P
    D -- Yes --> E["Resolve folder path &\nCopy vs Cut (DropEffect)"]
    E -- "Virtual folder\n(e.g. This PC)" --> P
    E -- "Real folder path" --> F["Launch Win95Copy\nwith Flying Eggplants!"]
```

---

## ✨ Features

- **Authentic Windows 95/98 Chrome** — Custom-drawn 3D beveled `#C0C0C0` frame, navy blue `#000080` title bar, discrete block progress bar, and classic `Confirm File Replace` dialog.
- **System Tray Mode** — Toggle `Use for Explorer Ctrl+V (runs safely in tray)` and `Start with Windows`; your preference persists in `%APPDATA%\Win95Copy\settings.json`.
- **Drag & Drop + Explorer `Send to`** — Drag files into the launcher or add a `Win95 Copy` shortcut to the right-click `Send to` menu.
- **Classic Setup & Uninstaller (`Win95CopySetup.exe`)** — Per-user install with **no admin rights required**, Desktop/Start Menu/`Send to`/Startup shortcuts, and clean one-click uninstall from **Windows Settings → Apps → Installed apps**.

---

## 🚀 Quick Start

### Option 1: Install (Recommended)
1. Download the latest release containing **`Win95CopySetup.exe`**.
2. Run **`Win95CopySetup.exe`**.
3. Pick your shortcuts and click **Install**.
4. Right-click the yellow folder icon in your system tray → **`Preview Copying Dialog`**, or just `Ctrl+C` / `Ctrl+V` a file in File Explorer!

> **Uninstall anytime:** `Windows Settings → Apps → Installed apps → Win95 Classic File Transfer → Uninstall`

### Option 2: Build from Source

Requires Windows 10/11 and the [.NET 10 SDK](https://dotnet.microsoft.com/).

```powershell
# Build the main app
dotnet build Win95Copy.csproj -c Release

# Preview the dialog directly
.\bin\Release\net10.0-windows\Win95Copy.exe --demo
```

#### Build the Installer (`Win95CopySetup.exe`)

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

---

## 🎮 CLI Usage

```powershell
Win95Copy.exe --demo                          # Preview the eggplant animation
Win95Copy.exe --tray                          # Start minimized in the system tray
Win95Copy.exe --copy <dest> <src1> [src2...]  # Copy files or folders
Win95Copy.exe --move <dest> <src1> [src2...]  # Move files or folders
Win95Copy.exe --sendto <src1> [src2...]       # Prompt destination folder, then copy
```

---

## 🔒 Safety & Privacy

- **Zero Explorer injection** — never injects DLLs into `explorer.exe`.
- **Zero system file edits** — 100% immune to Windows feature updates.
- **No admin/UAC required** — installs to `%LocalAppData%\Programs\Win95Copy`.
- **No telemetry, no network calls** — just honest local buffered file streaming and rogue eggplants.

---

## 🤝 Contributing

Ideas welcome! Swap in bananas, add a comical *bonk* sound when an eggplant misses, make the basket bounce on catch, or PR your own chaotic vegetable physics.

## 📄 License

[MIT](LICENSE) — fork it, prank your friends, enjoy responsibly.
