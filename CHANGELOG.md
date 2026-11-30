# Changelog

## Unreleased
- An Alibre command with the same shortcut as a built-in function (Alibre's *Extrude Boss* = the built-in *Boss Extrude*, Ctrl+Alt+B) is listed once.
- The settings window is no longer modal: Alibre can be used while it is open (go into a sketch, take screenshots …), it has its own taskbar button, and the *Alibre is in … mode* line follows Alibre live. Opening it again brings the open one forward.
- Sketch mode is detected from Alibre's *2D Sketch* tab (shown only while a sketch is edited); the Trim/Extend check is the fallback.
- **Running commands, fixed**: Alibre has many commands twice - a ribbon button (often inside a flyout, e.g. *Extrude Boss* under *Boss*) and a hidden menu item. Clicking the hidden one could do nothing (*Extrude Boss*) or fail (*Coradial Constraint*, *Wrap* …). Now a command with a shortcut is typed into the Alibre window, like you would; one without is clicked through its ribbon button, also inside flyouts. The log says which (*Typed* / *Ran*), and a failing command logs the full error.
- **Report a problem…** (About window): write what happened; the add-on saves a zip with its log and settings on your Desktop and opens an e-mail to KOCH Engineering - you attach the zip and send it. Nothing is sent automatically. File names and your Windows user name are hidden in the report by default.
- The dialog opens on the mode Alibre is in - Sketch too (it opened on Part) - and shows it: a green dot on that tab and *● Alibre is in Sketch mode*. The other tabs can still be picked.
- **Fix: Sketch switched to Part** when Alibre was not the window in front - e.g. while 3Dconnexion's radial menu or this add-on's dialog was open - so Part functions could show while sketching (HaroldL). The layout now only changes while an Alibre design window is in front - not while one of Alibre's own dialogs is (e.g. *Edit Sketch*).
- **Functions per mode, like the ribbon**: the add-on learns which Alibre commands can be clicked in each mode (Part, Assembly, Sketch, Drawing) and which ribbon tabs belong to it, by watching the ribbon while you work. The function list starts with the mode's own tab grouped as in Alibre (e.g. *2D Sketch › Sketch Figures*, *2D Sketch › Sketch Tools*), then *Your functions*. *Show all functions* adds the other tabs, menu commands and the functions that don't work in this mode (marked). Until a mode has been seen, the dialog says so and the list is a guess. A key already set keeps its function until you change or clear it.
- Clear a key or radial slot (SpaceMouse, Keyboard Pro and radial menu): the ✕ next to a filled row, the Delete key, or *✕ Clear this key/slot* at the top of the function list
- **Fix: mixed radial menus** (HaroldL): each context now has its own radial menu with its own ID (Part, Assembly, Sketch, Drawing), all kept in the 3DxWare profile; a context switch only moves the MENU binding. Re-using one ID mixed slots from the previous menu into the new one.
- Log line when the ribbon has no sketch tools to detect sketch mode with.
- Update: the installer is checked once more just before it runs. README: *Updates and privacy*.

## 0.9.0 – 2026-11-29
- **Automatic updates**: once a day the add-on checks GitHub for a newer release. A window shows what's new; **Update** downloads the installer, checks its SHA-256 and installs it silently when you close Alibre Design (Windows asks for permission once). **Later**, **Skip this version**, and *Check for updates automatically* can be switched off. **About → Check for updates** checks at once.
- The installer can run silently (`/S`), used by the update.

## 0.8.3 – 2026-11-29
- Radial menu preview: the slot number sits near the MENU circle and the icon further out, both on the slot's centre line (the number of a filled slot could look like it belonged to the slot next to it).

## 0.8.2 – 2026-11-29
- Radial menu with **8 or 4 slots** – choose next to the device switch. 4 slots are bigger and easier to choose by tilting the cap (slot 1 at the top, then right, bottom, left). Slots 5–8 are kept when you switch to 4.

## 0.8.1 – 2026-11-29
- **Fix: radial menu on the SpaceMouse Compact** (and Wireless). Their left button is looked up as `V3DK_MENU_1`, where 3DxWare's own "Common Tools" menu is bound, so the Alibre menu did not appear. The add-on now binds both `V3DK_MENU` and `V3DK_MENU_1`. Thanks to HaroldL for testing.

## 0.8.0 – 2026-11-28
Release of the 0.7.x work:
- **Radial menu for every SpaceMouse**, also the two-button SpaceMouse Compact (idea: HaroldL): 8 functions around the pointer on the MENU button, one menu per Part, Assembly, Sketch and Drawing.
- **Every Alibre ribbon command works without a keyboard shortcut**: the add-on clicks the command in Alibre's ribbon itself, also from the radial menu.
- A beep and a short message when a command is not available in the active window.
- **Fix:** LCD keys 11 and 12 on the SpaceMouse Enterprise (they changed the Esc and Alt keys before).
- The Sketch layout is now used while a sketch is edited.
- Clearer dialog: context tabs with icons, device switch, readable command names, each command listed once.

## 0.7.13 – 2026-11-28
- The **Sketch** layout is used while you edit a sketch in a part: the add-on sees it from the sketch tools in Alibre's ribbon (Alibre's API did not report it).

## 0.7.12 – 2026-11-28
- **Fix: LCD keys 11 and 12** were written to the Enterprise's **Esc** and **Alt** keys (HIDButton_23/24). They are now written to the right buttons (HIDButton_77/78), and the wrong entries from earlier versions are removed, so Esc and Alt work as before.

## 0.7.11 – 2026-11-28
- Context tabs with small icons (Part, Assembly, Sketch, Drawing), a light blue face on the chosen tab and a hover effect.

## 0.7.10 – 2026-11-28
- Each Alibre command is listed once: a ribbon button and a menu item with the same name ("Equation Editor" / "Equation Editor...") are merged, and the "..." is left out.

## 0.7.9 – 2026-11-28
- Readable names for the few Alibre ribbon items that only have an internal id: `ACIS_DRAFT` → *Draft*, `CMD_DESIGN_CHECK_BODY` → *Design Check Body* (also for functions already on your keys).

## 0.7.8 – 2026-11-28
- Before clicking a ribbon command, the add-on checks that it is enabled and on a ribbon page that is shown. An Alibre command that is not available in the active window gives a beep and a short message (e.g. *Boss Extrude is not available in this window* in an assembly sketch) instead of doing nothing.

## 0.7.5 – 2026-11-28
- Clearer dialog: the context (Part, Assembly, Sketch, Drawing) is a row of tabs with a blue bar under the chosen one; the device (SpaceMouse Enterprise, Keyboard Pro, Radial menu) is a smaller dark/light switch labelled *Device*. The chosen tab is now always shown.

## 0.7.4 – 2026-11-28
- **Every function now goes through the add-on**, also those with a shortcut. The add-on clicks the command in Alibre's ribbon of the active window (found by command, name or shortcut); a command that is not in the ribbon (e.g. an Alibre Script shortcut) is typed as its shortcut.
- **Feedback instead of silence:** if the command is greyed out or not in this window (e.g. Boss Extrude in an assembly sketch), you hear a beep and see a short message at the mouse pointer.
- Works from the radial menu too: the invisible keys are caught even when 3Dconnexion's menu window has the focus.
- In the function lists, commands for the selected tab (and general ones) come first; commands for another window type are marked, e.g. *(Part)*. They can still be chosen.

## 0.7.3 – 2026-11-28
- The selected context tab (Part, Assembly, Sketch, Drawing) stays highlighted when you choose a device.

## 0.7.2 – 2026-11-28
- Alibre commands chosen before 0.7.1 are also run by the add-on (no false warning on Save when the dialog is opened from another window type).
- About shows the version with three digits.

## 0.7.1 – 2026-11-28
- **Every Alibre ribbon command works on a key or in the radial menu, also without a keyboard shortcut.** The add-on gives such a command an invisible key (F13–F24 with Ctrl/Shift/Alt), catches it inside Alibre and clicks the ribbon button. The list shows *run by add-on*; Save only warns about functions that are not in Alibre's ribbon.
- Radial menu: empty slots are shown as *(empty)*.

## 0.7.0 – 2026-11-28
- **Radial menu** for every SpaceMouse, also the SpaceMouse Compact (idea: HaroldL). A third choice next to SpaceMouse Enterprise and Keyboard Pro: 8 functions around the cursor, opened with the MENU button (left button on the Compact, MENU key on Pro/Enterprise). One menu per context (Part, Assembly, Sketch, Drawing), and it follows the active Alibre window like the keys.
- If no slot is filled, the MENU button keeps 3DxWare's own menu.

## 0.6.3 – 2026-11-27
- **About…** in the menu, the same in all KOCH Engineering add-ons.
- The version is shown with three digits.

## 0.6.2 – 2026-11-25
- Credits always visible at the top right of the dialog: **KOCH Engineering** (opens About) · Henrik J. Koch (LinkedIn) · Denmark © 2026.
- Faster dialog: Alibre's command list is read once in the background after start-up and reused; icons are only rendered when they are shown.

## 0.6.1 – 2026-11-25
- About window: click "KOCH Engineering" in the dialog (KOCH Engineering · Henrik J. Koch · Denmark · © 2026, links to LinkedIn and GitHub).
- Windows installer (`KOCH-3Dconnexion-Keys-Setup-0.6.1.exe`) with uninstall from Windows Settings.

## 0.6.0 – 2026-11-25
- Keyboard Pro support: 12 macro keys (3 groups of 4), with their own layout per context and icons in the preview.
- Device selector that shows only the 3Dconnexion devices 3DxWare knows about.
- "KOCH Engineering" link in the dialog (Henrik J. Koch, Denmark).
- Renamed to **KOCH 3Dconnexion Keys** (menu Add-on → 3Dconnexion), since it now covers both mouse and keyboard.
- New add-on icon (SpaceMouse Enterprise seen from above).
- `uninstall.cmd`.

## 0.5.0
- Searchable key picker: type part of a name, use the arrow keys and Enter.
- Functions already used on another key are highlighted.

## 0.4.x
- Reads all ~1,300 Alibre ribbon commands with their real (SVG) icons and shortcuts.
- Clicking a key in the preview opens its picker; red key numbers; two-column layout.
- Hot reload: "Reload add-on" loads a new core without restarting Alibre.

## 0.3.0
- First working version: writes names, icons and shortcut macros to the 3DxWare Alibre profile, and switches automatically between Part, Assembly, Sketch and Drawing.
