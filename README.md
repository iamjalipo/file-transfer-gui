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

## 🧮 Formal Proofs & Laws of Eggplant Physics

*Peer-reviewed by zero physicists, strictly verified against [ClassicFolderAnimation.cs](ClassicFolderAnimation.cs).*

### Theorem 1 — Center-of-Basket Swish Convergence
For any basket of width $W = 36\text{ px}$ with rim origin $x_L$ (source) and $x_R$ (target), define the **Swish** trajectory for normalized flight time $t \in [0, 1]$:

$$x(t) = \left(x_L + \frac{W}{2}\right) + (x_R - x_L)\,t, \qquad y(t) = y_0 - h\,\sin^{3/4}(\pi t)$$

where $h \in [26, 32]\text{ px}$ is the randomized apex height.

**Proof.**
1. At launch ($t = 0$): $x(0) = x_L + 18$ and $y(0) = y_0 - h\cdot 0 = y_0$ (exact horizontal center of source basket).
2. At apex ($t = \tfrac{1}{2}$): $\sin(\tfrac{\pi}{2}) = 1 \implies y\!\left(\tfrac{1}{2}\right) = y_0 - h$, and by symmetry $y'(t) = -\frac{3\pi h}{4}\sin^{-1/4}(\pi t)\cos(\pi t) = 0$.
3. At impact ($t = 1$): $x(1) = x_R + 18$ and $y(1) = y_0$ (exact center of target basket).
4. Because the exponent $\tfrac{3}{4} < 1$, the vertical launch and drop speeds diverge near the rims ($\lim_{t \to 0^+} |y'(t)| = \infty$), producing the iconic **vertical pop-out & crisp basket drop**. $\blacksquare$

### Theorem 2 — Conservation of Angular Eggplant Momentum
Each eggplant spins at constant angular velocity parameterized by a random sign $s \in \{-1, +1\}$ and boost $\Delta\theta \sim \mathcal{U}(0, 180^\circ)$:

$$\theta(t) = s\,(360^\circ + \Delta\theta)\,t \implies \omega = \frac{d\theta}{dt} = \text{const}, \quad \alpha = \frac{d^2\theta}{dt^2} = 0$$

Since no external torque acts on the eggplant in the Windows 95 vacuum ($\tau_{\text{net}} = 0$), every toss completes **at least one full 360° spin** before landing — or flying into the void. $\blacksquare$

### Theorem 3 — The Airball Divergence Criterion
When the RNG selects an **Airball** ($\text{roll} \ge 83$), an extra gravitational betrayal term activates past $t_c = 0.55$:

$$y_{\text{airball}}(t) = y_0 - h\sin(\pi t) + 190\,(t - 0.55)^2 \cdot \mathbf{1}_{t > 0.55}$$

Differentiating twice for $t > 0.55$ yields a constant downward acceleration anomaly:

$$\frac{d^2 y_{\text{airball}}}{dt^2} = \pi^2 h \sin(\pi t) + 380 > 0 \quad \forall\, t \in (0.55, 1]$$

Thus the eggplant strictly accelerates away from the target basket and exits the dialog frame, regardless of user hope or prayer. $\blacksquare$

### Theorem 4 — Fundamental Theorem of File Integrity Under Vegetable Chaos
Let $M \in \{\text{Swish}, \text{Overshoot}, \text{Airball}\}$ be the visual throw outcome, and let $B_i$ be the event that byte $i$ is faithfully transferred by `FileTransferEngine`. Because the animation layer shares **zero mutable state** with the I/O stream:

$$P(M \neq \text{Swish}) = 0.18 + 0.17 = 0.35, \qquad P(B_i \mid M) = P(B_i) = 1$$

Therefore, even when 100% of your eggplants fly into the stratosphere, **100% of your bytes arrive intact**. $\blacksquare$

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
