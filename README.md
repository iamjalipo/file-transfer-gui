<div align="center">

# 🍆 Win95 Classic File Transfer (Eggplant Edition)

**Modern Windows file copying is too serious. We fixed it.**

A completely safe, open-source, pixel-retro **Windows 95/98 copy dialog** for Windows 10/11 — except instead of boring flying paper sheets, it tosses **spinning eggplants between two wicker fruit baskets** (and sometimes completely misses).

![Windows](https://img.shields.io/badge/Windows-10%20%7C%2011-0078D6?style=flat-square&logo=windows)
![.NET](https://img.shields.io/badge/.NET-10.0%20WinForms-512BD4?style=flat-square&logo=dotnet)
![License](https://img.shields.io/badge/License-MIT-green?style=flat-square)
![Vibe](https://img.shields.io/badge/Vibe-100%25%20Certified%20Troll-8A2BE2?style=flat-square)

<br />

<img src="assets/preview.png" alt="Win95 Classic File Transfer preview showing fruit baskets and spinning eggplants" width="420" />

</div>

---

## Why Does This Exist?

Because Windows 95 gave us flying papers, Windows 11 gave us a green bar, and **nobody asked for spinning eggplants inside wicker fruit baskets — yet here we are.**

Behind the joke, it's actually a **real, working, safe file copy/move engine** that doesn't hack `explorer.exe`, doesn't patch system files, and **won't break on Windows updates**.

---

## ✨ Features

- **Authentic Windows 95/98 Chrome** — Custom-drawn 3D beveled `#C0C0C0` frame, navy blue `#000080` title bar, discrete block progress bar, and classic `Confirm File Replace` dialog.
- **🧺 Fruit Basket & 🍆 Eggplant Physics** — Every wave launches **1 or 2 spinning purple eggplants** from the left basket:
  - **~65% Swish:** Clean high arc right into the center of the right basket.
  - **~18% Overshoot:** yeeted straight over the basket and off the screen.
  - **~17% Airball:** Sad weak throw that drops short into the void.
  *(Don't worry — your actual files are copied safely with zero eggplants dropped on disk.)*
- **Safe Explorer `Ctrl+V` Interceptor (System Tray)** — Runs quietly in your taskbar tray and catches `Ctrl+C`/`Ctrl+X` → `Ctrl+V` inside File Explorer and Desktop:
  - Ignores text/image pastes, rename boxes, address bars, and virtual folders (`This PC`, etc.).
  - Supports both **Copy** and **Move**.
  - Remembers your toggle in `%APPDATA%\Win95Copy\settings.json`.
- **Drag & Drop + Explorer `Send to`** — Drag files straight into the launcher or add a `Win95 Copy` entry to the right-click `Send to` menu.
- **Classic Setup & Uninstaller (`Win95CopySetup.exe`)** — Per-user install with **no admin rights needed**, optional Desktop/Start Menu/`Send to`/Startup shortcuts, and clean one-click uninstall from **Windows Settings → Apps → Installed apps**.

---

## 🚀 Quick Start

### Option 1: Install (Recommended)
1. Download the latest release zip containing `Win95CopySetup.exe`.
2. Run **`Win95CopySetup.exe`**.
3. Pick your shortcuts and click **Install**.
4. Right-click the yellow folder icon in your system tray → **`Preview Copying Dialog`** to watch the eggplants fly, or just `Ctrl+C` / `Ctrl+V` a file in Explorer!

> To uninstall anytime: **Windows Settings → Apps → Installed apps → Win95 Classic File Transfer → Uninstall**.

### Option 2: Build from Source

Requires Windows 10/11 and the [.NET 10 SDK](https://dotnet.microsoft.com/).

```powershell
# Clone the repo
git clone https://github.com/YOUR_USERNAME/YOUR_REPO.git
cd YOUR_REPO

# Build the app
dotnet build Win95Copy.csproj -c Release

# Preview the dialog immediately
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
- **No telemetry, no network calls** — just honest local buffered file streaming (128 KB chunks) and rogue eggplants.

---

## 🤝 Contributing

Ideas welcome! Swap in bananas, add a sound effect when an eggplant misses, give the baskets a tiny bounce on catch, or PR your own chaotic vegetable physics.

## 📄 License

[MIT](LICENSE) — fork it, prank your friends, enjoy responsibly.
