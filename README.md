![banner](docs/banner.png)

# KOCH 3Dconnexion Keys – keys and radial menu for every 3Dconnexion SpaceMouse in Alibre Design

[![Latest release](https://img.shields.io/github/v/release/KOCH-Engineering/alibre-3dconnexion-keys?label=latest&color=f7931e)](https://github.com/KOCH-Engineering/alibre-3dconnexion-keys/releases/latest) [![Downloads](https://img.shields.io/github/downloads/KOCH-Engineering/alibre-3dconnexion-keys/total?label=downloads&color=185fa5)](https://github.com/KOCH-Engineering/alibre-3dconnexion-keys/releases) ![License: MIT](https://img.shields.io/badge/license-MIT-555)

**Designed and engineered by [KOCH Engineering](https://www.linkedin.com/in/henrikjkoch/) (Henrik J. Koch, Denmark) – coded with help from Claude (Anthropic).**

🌐 **[See what it does](https://koch-engineering.github.io/alibre-3dconnexion-keys/)** – the project page · 📄 [Tech sheet (PDF)](https://koch-engineering.github.io/alibre-3dconnexion-keys/KOCH-3Dconnexion-Keys-Tech-Sheet.pdf)

💬 **Questions, ideas or bugs?** Join the discussion in the [Alibre forum](https://www.alibre.com/forum/index.php?threads/three-free-add-ons-for-alibre-design-%E2%80%93-export-parts-send-to-prusaslicer-3dconnexion-keys.27260/) or open a GitHub issue.

With this Alibre Design add-on you choose what the **12 LCD keys of a 3Dconnexion SpaceMouse Enterprise**, the **12 macro keys of a 3Dconnexion Keyboard Pro** and a **radial menu on the MENU button of any SpaceMouse** (also the two-button SpaceMouse Compact) do. Each key and slot gets a name and an icon, the way SOLIDWORKS users already have it. Part, Assembly, Sketch, Drawing, Sheet Metal and Weldment each get their own layout, and everything **switches automatically** when you move between them in Alibre. **Any Alibre ribbon command** works – no keyboard shortcut needed.

Alibre Design has no native 3Dconnexion integration for these keys, so the add-on adds one.

<p align="center"><img src="docs/dialog.png" width="560" alt="3Dconnexion keys dialog – SpaceMouse Enterprise LCD keys"></p>

<table align="center"><tr>
<td align="center"><img src="docs/keyboard-pro.png" width="380" alt="Keyboard Pro keys"><br><sub>Keyboard Pro – 12 macro keys</sub></td>
<td align="center"><img src="docs/radial-menu.png" width="380" alt="Radial menu for any SpaceMouse"><br><sub>Radial menu – any SpaceMouse, also the Compact</sub></td>
</tr></table>

## Features

- **12 LCD keys** on the SpaceMouse Enterprise, each with a name and an icon on the display.
- **12 macro keys** on the Keyboard Pro, shown as three groups of four. The keyboard has no display, but the dialog still shows icons, so you can see what is mapped where.
- **Radial menu for every SpaceMouse** – also the two-button SpaceMouse Compact. Eight functions around the cursor, opened with the MENU button (left button on the Compact, MENU key on Pro and Enterprise). Idea by HaroldL.
- **A layout per mode:** Part, Assembly, Sketch and Drawing – and on their own tabs Sheet Metal and Weldment, each with its own sketch layout. The add-on follows Alibre – also into and out of a sketch – and updates the keys within about half a second. It keeps the layout while another window is in front (the radial menu, an Alibre dialog, another program), so the keys don't jump to Part in the middle of a sketch.
- **Lists that fit the mode.** The add-on learns from Alibre's own ribbon which commands work in each mode. The function list starts with the mode's own tab, grouped like the ribbon (in Sketch: *2D Sketch › Sketch Figures*, *Sketch Tools*, *Constraints* …). *Show all functions* shows the rest.
- **Opens on the mode you are in**, with a green dot showing it. The window is not modal – keep working in Alibre while it is open.
- **Clear a key or slot** with ✕, the Delete key, or *Clear* in the list.
- **No manual macros.** The add-on creates the 3DxWare macros, button actions (name + icon) and key assignments for you – nothing to set up in the 3Dconnexion app.
- **Every Alibre command in one list.** The add-on reads Alibre's ribbon at runtime, over 900 commands with their real Alibre icons.
- **Type to search** in every key picker. Functions already used on another key are highlighted.
- **Report a problem** from the About window: a zip with the log and settings – file names and your user name hidden – sent with one click on **Send report**. Nothing is sent before you click it.
- **Custom icons:** use Alibre's, generate a coloured initials tile, or pick your own PNG/JPG.
- **Import and export** of layouts as XML files, for backup or for sharing with colleagues.
- Only the devices you own are shown. The add-on reads 3DxWare's device list.
- The 3DxWare profile is **backed up** before every change (the 10 most recent copies are kept).

## Requirements

| | |
|---|---|
| CAD | Alibre Design Professional or Expert, 64-bit (tested with version 29) |
| Hardware | 3Dconnexion **SpaceMouse Enterprise** and/or **Keyboard Pro** for the keys; **any SpaceMouse** (Compact, Wireless, Pro, Enterprise) for the radial menu |
| Driver | **3DxWare 10** with the Alibre Design profile, which 3DxWare installs automatically when Alibre is detected |
| Windows | Windows 10/11, .NET Framework 4.8 |

## Install

1. Download `KOCH-3Dconnexion-Keys-Setup-x.y.z.zip` from **[Releases](../../releases)** and unzip it.
2. Close Alibre Design and run `KOCH-3Dconnexion-Keys-Setup-x.y.z.exe` (Yes / Next / I Agree / Finish).
3. Start Alibre Design and click **Add-on → 3Dconnexion Keys → Settings…**

![Add-on tab](docs/ribbon.png)

The installer is not code-signed, so Windows SmartScreen may say *"Windows protected your PC"*: click **More info → Run anyway**.

**Uninstall** from **Windows Settings → Apps → KOCH 3Dconnexion Keys (Alibre add-on)**. The keys go back to the 3DxWare defaults; your own settings are kept.

### Install from source (developers)

1. Install the [.NET SDK](https://dotnet.microsoft.com/download) (5.0 or newer).
2. Clone this repository, **close Alibre Design**, double-click **`install.cmd`** and answer **Yes**.
   It builds against your newest Alibre installation, installs to `C:\ProgramData\Alibre AddOns\Koch3DconnexionKeys` and registers the add-on (log: `install.log`).
3. Later updates: run `install.cmd` while Alibre is open – only the core is replaced, and the add-on reloads itself. `uninstall.cmd` removes a source install.

To build the installer, install [NSIS](https://nsis.sourceforge.io/) and run `makensis installer\setup.nsi` after building both projects in Release.

## Quick start

1. Open a part in Alibre and go to **Add-on → 3Dconnexion Keys → Settings…**
2. Pick a context tab (**Part**, **Assembly**, **Sketch** or **Drawing**) and a device (**SpaceMouse Enterprise** or **Keyboard Pro**).
3. Click a key in the preview, or a picker below it, type part of a command name (e.g. `fillet`), and press **Enter**.
4. Click **Save to devices**. The add-on creates the macros and key assignments in 3DxWare for you, and the LCD updates within a second or two.

Read the **[User guide](docs/USER-GUIDE.md)** for the details: shortcuts, icons, import/export and troubleshooting.

## Important: how a key runs a command

3DxWare can only send **keystrokes**. So every function gets an invisible key (F13–F24 with Ctrl/Shift/Alt, which no normal keyboard has). 3DxWare sends that key, the add-on catches it inside Alibre and runs the function in the Alibre window:

- Commands that **have a shortcut in Alibre** (e.g. Extrude Boss = `Ctrl+Alt+B`) are typed as that shortcut, as you would.
- **Every other ribbon command works too, with nothing to set up:** the add-on clicks its ribbon button – also inside flyouts. The list shows these as *run by add-on*.
- A greyed-out command gives a short message at the mouse pointer and a beep instead.
- **Commands with no ribbon button** – only in a right-click menu, like *Edit in Separate Window* – need a keyboard shortcut in Alibre, and the add-on gives them one: tick them in **Alibre shortcuts…** (or say yes when *Save to devices* offers it). The add-on then presses that shortcut, as you would. It uses free `Ctrl+Alt+Shift` combinations and never changes a shortcut you or Alibre already have. Works with Alibre Safe (PDM) too.
- Only your own functions that are not in Alibre at all (e.g. an Alibre Script) need a shortcut in **Edit functions…**.

## Files on your PC

| What | Where |
|---|---|
| Add-on | `C:\ProgramData\Alibre AddOns\Koch3DconnexionKeys` |
| Your functions, layouts and icons | `%APPDATA%\KOCH Engineering\Koch3DconnexionKeys\` (`settings.xml`, `icons\`) |
| What the add-on learned about the modes | `%APPDATA%\KOCH Engineering\Koch3DconnexionKeys\modes2.txt` |
| 3DxWare profile that is written | `%APPDATA%\3Dconnexion\3DxWare\Cfg\Alibre Design V2.xml` |
| Profile backups | `%APPDATA%\3Dconnexion\3DxWare\Cfg\bak\*.koch-<timestamp>.bak` |
| Log | `%LOCALAPPDATA%\Alibre AddOns\Koch3DconnexionKeys\addon.log` |

## How it works

```
Alibre Design ──(AlibreX API: active window type)──► KOCH 3Dconnexion Keys add-on
      ▲                                                     │ writes KOCH_* actions, macros and
      │ keyboard shortcut                                   │ button mappings (name + 24×24 PNG)
      │                                                     ▼
3DxWare 10  ◄──────── reloads the profile live ── "Alibre Design V2.xml"
      │
      └─► SpaceMouse Enterprise LCD (HIDButton_13…24) · Keyboard Pro (V3DX_F1…F12)
```

- **Loader / Core:** Alibre locks the add-on DLL while it runs, so `Koch3DconnexionKeys.dll` is only a small loader. It reads `Koch3DconnexionKeys.Core.dll` into memory and swaps it at runtime: when a new core is installed, it reloads itself.
- **Context:** a 500 ms timer asks AlibreX for the top-most session (part, assembly or drawing). Whether a sketch is being edited is read from the ribbon (the contextual *2D Sketch* tab). Only an Alibre design window in front counts. When the context changes, the add-on writes that context's layout to the profile.
- **Modes:** after two seconds in a mode the add-on notes the visible ribbon tabs and the clickable commands (`modes2.txt`), and builds the function lists from that.
- **Profile:** only entries whose IDs start with `KOCH_` are added or removed. Everything else in your 3DxWare profile is left as it is.
- **Command list:** the add-on walks Alibre's DevExpress ribbons through reflection and reads each button's caption, tag, super-tip (for the shortcut) and SVG icon.

## Updates and privacy

Once a day the add-on asks GitHub for the latest release of this repository (`api.github.com/repos/KOCH-Engineering/…/releases/latest`). If there is a newer version, a window shows what's new and offers **Update**, **Later** or **Skip this version**. **About → Check for updates** checks at once.

- **Nothing about you is sent.** The check is an ordinary anonymous HTTPS request to GitHub – no data about you, your PC, your files or Alibre. KOCH Engineering runs no server and receives nothing.
- **Nothing is installed without you.** You click **Update**, and Windows asks for permission when the installer runs. Usually it is installed **right away, while Alibre runs**, and the add-on reloads itself – no restart. Only when the part Alibre has open (the loader) changed, it is installed when you close Alibre Design.
- **The download is checked** against the SHA-256 checksum GitHub publishes for the release, and checked again just before it runs.
- **You can switch it off** at any time: **About → Check automatically once a day** (also in the update window).

**Report a problem** (About window) makes a zip in Documents\KOCH Engineering reports with the log and settings – names of your files and your Windows user name hidden by default – and sends it to KOCH Engineering's own web server when you click **Send report** ([what the server does with it](server/report/index.php): e-mails it to KOCH Engineering and deletes it after 90 days). Nothing is sent before that click.

## Help us make it better

This add-on sits between Alibre Design and the 3Dconnexion driver, which were never made to work together this way. There are many SpaceMouse models, 3DxWare and Alibre versions, Windows languages and settings out there – far more than can be tested here on one PC with one SpaceMouse Enterprise, and 3Dconnexion's software doesn't make it easier. If something doesn't work on your setup, **About → Report a problem…** is the quickest way to get it fixed. Please don't post logs publicly – they are better sent by mail.

## Build from source (developers)

```
Source/
  Loader/   Koch3DconnexionKeys.vbproj   – the add-on DLL Alibre loads (references AlibreX / AlibreAddOn)
  Core/     Koch3DconnexionKeys.Core.vbproj – all logic and UI (.NET Framework 4.8, VB.NET)
```

`install.ps1` finds the newest `C:\Program Files\Alibre Design*` installation, builds both projects with `dotnet build`, and installs them. Alibre's own DLLs are referenced from your installation and are **not** included in this repository.

## Roadmap

- [x] Run **any** ribbon command without a keyboard shortcut (0.7.1).
- [x] Radial menu for every SpaceMouse (0.8).
- [x] Automatic updates (0.9).
- [x] Lists per mode learned from the ribbon, reliable sketch detection, Report a problem (0.10).
- [x] Works in any Alibre language, also in a separate window and with Edit Here (0.11–0.12).
- [x] Keyboard shortcuts pressed like a person, incl. right-click-menu commands like Show Reference Geometry (0.12.3).
- [x] 4 or 8 radial slots for each mode (0.12.4).
- [x] Live preview on the SpaceMouse while you edit (0.12.5).
- [x] Sheet Metal and Weldment layouts, radial menu 2 on the right button of a SpaceMouse Compact / Wireless (0.13).
- [x] Commands with no ribbon button (right-click menus, e.g. Edit in Separate Window) from a key – the add-on gives them a keyboard shortcut in Alibre (0.13.2).
- [x] Faster keys, optional click sound, use count per key (0.14).
- [ ] More 3Dconnexion devices (SpaceMouse Pro, CadMouse Pro).

## Related

- [Export Parts](https://github.com/KOCH-Engineering/alibre-export-parts) exports STL/STEP for every part in an assembly in one click.
- [Send to Slicer](https://github.com/KOCH-Engineering/alibre-send-to-slicer) sends the open part or assembly straight to PrusaSlicer, Bambu Studio or OrcaSlicer.

## License and trademarks

MIT, © 2026 KOCH Engineering. See [LICENSE](LICENSE).

Alibre and Alibre Design are trademarks of Alibre, LLC. 3Dconnexion, SpaceMouse and 3DxWare are trademarks of 3Dconnexion. LinkedIn and the LinkedIn logo are trademarks of LinkedIn Corporation; the logo is used only as a link to the author's profile. This project is not affiliated with or endorsed by any of these companies. Command icons shown in the dialog are read from your own Alibre installation at runtime and are not distributed with this project.

## Support

This project is free and open source. If it saves you time and you'd like to say thanks, you can [♥ sponsor KOCH Engineering](https://github.com/sponsors/KOCH-Engineering?frequency=one-time) on GitHub – thank you!
