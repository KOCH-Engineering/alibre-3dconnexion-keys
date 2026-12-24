# Changelog

## 0.16.0 – 2026-12-24
- Season greeting (until 6 January): Settings → *Season greeting* → Christmas or New Year. On a SpaceMouse Enterprise the twelve keys tell a little picture story and each key plays a tune; the last key, *Sound off*, stops it – pressed twice, your own keys are back. Without an Enterprise the radial menu shows it with eight slots. Christmas turns into New Year by itself on 30 December, and the greeting turns itself off after 6 January. Off: your own keys are back.
- A small speech bubble offers the greeting once, a little after Alibre has started.

## 0.15.4 – 2026-12-23
- Report a problem: a report that cannot be sent right away is kept and sent by itself the next time Alibre Design starts – no e-mail program needed. The add-on's log notes each step of sending.

## 0.15.3 – 2026-12-22
- In a German Alibre, the built-in functions now really take the names from the ribbon. The add-on now goes by Alibre's own language setting – 0.15.1 guessed from the ribbon, and a few sketch commands Alibre leaves in English made it guess wrong.
- Report a problem: the "Thank you – sent" message comes on top of Alibre and names the folder of the copy. The add-on's log notes whether a report was sent.
- A clearer message when an update needs Alibre closed; the installer never waits unseen while Alibre runs.

## 0.15.1 – 2026-12-22
- In a German, French … Alibre, the built-in functions (Boss Extrude, Fillet, Undo … on the keys and radial menu from the start) now take the names from your Alibre's ribbon. Names you gave yourself are kept.
- The command list shows each built-in function once – a German Alibre listed both *Undo* and *Rückgängig*, and some lists had *Undo* and *Select All* twice. Keys that used the second copy now use the built-in function.
- Report a problem: more of the report is anonymized when *Hide file names* is ticked.

## 0.15.0 – 2026-12-21
- **Simpler menu:** *Add-on → 3Dconnexion Keys* now has **Settings…** (was *3Dconnexion keys…*) and **About…**. *Reload add-on* is gone – the add-on has reloaded itself after every update since 0.13.2, so it was no longer needed.
- Shorter tooltips on the menu, and "3Dconnexion Keys" written the same way everywhere.
- **Updating:** this version changes the part Alibre loads at start, so it is installed **when you close Alibre Design** – click **Update**, finish your work and close Alibre; Windows asks for permission once.

## 0.14.3 – 2026-12-21
- **Radial menu:** with *Show use count* on, the count of a slot on the left side no longer runs into the circle.
- **Keyboard Pro preview:** keys are a little taller, so names get two lines, and the icon stays in one place when you turn *Show use count* on or off.
- **Click sound** is made ready as soon as you turn it on, so the very first key press clicks at once.
- **Layout check** for testers: *Ctrl+Shift+L* in the 3Dconnexion keys window checks every device view for clipped texts and overlapping parts and saves a picture of each view.
- The log notes only the name of a program other than Alibre, not its window title.

## 0.14.2 – 2026-12-19
- **Fixed: a radial menu could be hidden by an old 3DxWare setting.** If you had once given a button of your SpaceMouse its own action in 3DxWare's settings for Alibre – e.g. a radial menu of your own on the right button of a SpaceMouse Compact – that setting won, and the add-on's radial menu never showed (reported in the forum). When the add-on puts a radial menu on the MENU button or the right button, it now removes such an old setting for that button, as you would in 3DxWare. Your 3DxWare profile is still backed up before every change.
- The About window links to the new [project page](https://koch-engineering.github.io/alibre-3dconnexion-keys/) and to [GitHub Sponsors](https://github.com/sponsors/KOCH-Engineering).

## 0.14.1 – 2026-12-19
- **Send a problem report with one click.** *About → Report a problem…* now has **Send report**: the zip with the log and settings goes over a secure connection straight to KOCH Engineering's own web server, which passes it on by e-mail – no e-mail program, no attaching. Nothing is sent before you click it. You can add your e-mail address if you would like an answer. Reports are deleted from the server after 90 days. If sending fails (no internet), the e-mail way is offered as before. The receiving script is in the repo: [server/report/index.php](server/report/index.php).
- The text above the preview is kept to one line – for *Radial menu 2* its second line covered the name of slot 1 (reported in the forum).

## 0.14.0 – 2026-12-19
- **Faster keys.** A key with a keyboard shortcut is now typed as soon as Alibre is ready – usually after about 80 ms instead of always 150 ms.
- **Click sound** (off by default): tick *Click sound* at the bottom of the window and every SpaceMouse key and radial menu slot gives a short click, so you hear that the key was taken – also when Alibre takes a moment.
- **Use count.** Tick *Show use count* above the preview: each key shows in a small box how often it was used in this mode (*12×*, *0×* when not used yet). **Usage…** lists every function on your keys with its presses per mode – most used first, not used yet (0) last – with **Reset…**. Handy for putting the most used functions on the best keys. The counts stay on your PC.
- A problem report now includes the use count and the keyboard shortcuts the add-on gave in Alibre.

## 0.13.2 – 2026-12-19

### New: automatic keyboard shortcuts for Alibre commands

Some Alibre commands have no ribbon button, only a right-click menu – e.g. *Edit in Separate Window* in an assembly (asked for in the forum). A key can't click them, but it can press a keyboard shortcut. The add-on now assigns those shortcuts for you, also with Alibre Safe (PDM).

**You don't have to remember any of these shortcuts.** They are only used behind the scenes: you press your SpaceMouse or Keyboard Pro key, and the add-on presses the shortcut in Alibre for you.

**The quick way:** put the command on a key and click **Save to devices**. If it has no shortcut, the add-on suggests a free one. Click **Yes**, and the key works.

**The new window:** *Add-on → 3Dconnexion Keys → 3Dconnexion keys… → Alibre shortcuts…*

- **Tick a command** and it gets a free shortcut: `Ctrl+Alt+Shift` + a letter, digit or F1–F12.
- **Tick all on this tab** assigns shortcuts to every command in the list at once. Search first to assign only the matches.
- **Already ticked for you:** commands on your keys that need a shortcut.
- **Tabs** for Part & Assembly, Sheet Metal, Weldment and Drawing. Search tells you which tab a command is on.
- **Untick** a command to take its shortcut away again.
- **Nothing changes in Alibre until you click Save.** Shortcuts set by you or Alibre are never changed, and combinations reserved by Windows or other programs are skipped.

There is nothing more to set up. If you are curious, you can see the shortcuts in Alibre under *System Options → Keyboard Shortcuts*. If you change one there, the key follows. If an Alibre update resets them, the add-on offers to give them back.

### Also new

- Right-click-menu commands with a shortcut are in the function list, in turquoise with *"… in Alibre"*.
- **The add-on reloads by itself** when a new version is installed while Alibre runs.
- **Right-click a key in the preview** for *Choose function…*, *Choose icon…* and *Clear*.
- A command that can't be run from a key says why, and what to do.
- About window: "Designed and engineered by KOCH Engineering – coded with help from Claude (Anthropic)".

## 0.13.1 – 2026-12-16
- **Windows display scaling (125 %, 150 % …):** all windows of the add-on now grow together with the text. Before, only the text grew, so *8 slots / 4 slots*, the top name of the radial menu and the profile line could be cut off (reported in the forum). On a small screen the window is kept small enough to fit.
- **8 slots / 4 slots** are always inside the window, also with *Radial menu 2* turned on.
- **"● Alibre is in Part"** beside the mode tabs says what the green dot means while you look at another mode; click it to go there.
- The help texts on the mode tabs appear again.
- A long note in a function box ("(not in Part)") no longer covers the icon, and the "mode not seen yet" note no longer lies under the text next to it.

## 0.13.0 – 2026-12-15
- **Sheet Metal and Weldment get their own layouts** (asked for in the forum). The settings window has three tabs at the top: *Part & Assembly* (as before), *Sheet Metal* and *Weldment* – each with its own Sketch. The add-on recognises a sheet metal or weldment window by Alibre's own command names, so it works in every Alibre language. The green dot shows which one Alibre is in.
- **A ready first layout:** the first time you open a sheet metal or weldment part, its keys and radial menu are filled with the commands from Alibre's own Sheet Metal / Weldments tab (Tab, Contour, Flange … / Weldment Structure, Trim and Extend …), with Alibre's icons. Their Sketch starts as a copy of your Sketch layout. Change anything you like – a layout you made yourself is never touched.
- **Radial menu 2 on the right button** (asked for in the forum). For the SpaceMouse Compact and Wireless: tick *Radial menu 2 on the right button* at the bottom of the window, and the right button opens a second radial menu (one per mode) instead of Fit. Off by default.
- **Device row with icons:** SpaceMouse Enterprise, Keyboard Pro and the radial menus each have a small icon, and the chosen one is light blue like the chosen tab; *Save to devices* is the same blue, solid.
- **The log stays small:** when `addon.log` passes 1 MB, it becomes `addon.old.log` and a new log starts (at most about 2 MB). A problem report includes both.

## 0.12.5 – 2026-12-12
- **Live preview on the SpaceMouse.** While the settings window is in front, the SpaceMouse display and the radial menu (MENU button) show the mode tab you are looking at – with your changes, before you save. Click back into Alibre, or press *Cancel*, and the saved layout for Alibre's mode comes back. *Save to devices* saves as before. 3DxWare needs about a second to show a change.

## 0.12.4 – 2026-12-12
- **4 or 8 radial slots for each mode.** On the *Radial menu* tab, *8 slots / 4 slots* now applies to the mode you are on (Part, Assembly, Sketch or Drawing), so e.g. Sketch can have 4 big slots and Part 8. Your earlier choice is the start value for every mode. Switching to 4 only hides slots 5–8; switch back to 8 and they are still there.
- The log now has a line for every SpaceMouse key the add-on receives, with the window in front – it makes problem reports easier to read.

## 0.12.3 – 2026-12-06
- **Fixed: "Show Reference Geometry" (Alt+0) from a key** (thanks to a user in Germany). The command is only in Alibre's right-click menu of a part in an assembly. The add-on clicked that hidden menu item, which only works after you have right-clicked once. It now presses Alt+0 instead, as you would on the keyboard. "Show Reference Geometry" is now in the list (Assembly).
- **Shortcuts are pressed like a person presses them.** Ctrl, Alt and Shift are held down while the key is pressed and released a moment later. Before, everything was sent at once – Alibre's Design Explorer accepted that, but the 3D view missed Alt and beeped.

## 0.12.2 – 2026-12-06
- **Fixed: your own function with a keyboard shortcut said "not available here"** (thanks to a user in Germany). A function you made under *Edit functions…* – e.g. Alt+0 for "Show reference geometry" from Alibre's right-click menu, which is on no ribbon – is now always typed, just as you would press it yourself.

## 0.12.1 – 2026-12-06
- **Fixed: the second "Edit Here" on a part in an assembly stayed in Sketch** (a user in Germany). Alibre adds new tabs and buttons to the same window each time; the add-on now reads the window's ribbon again when it changes, and no longer falls back to an old guess (whether Trim is active) when the window has no Exit Sketch button of its own.

## 0.12.0 – 2026-12-06
- **Names as on Alibre's ribbon.** The function list shows the text you see on Alibre's ribbon (e.g. "Deactivate Sketch", "Fillet"), not the tooltip title. Only internal names like CHAMFER_EDGE are replaced by the tooltip title. Your own keys keep working and get the ribbon's name.
- **One entry per Alibre command.** A ribbon button and its copies in Alibre's menus (same internal command name, e.g. SKETCH_FILLET) are one entry. Commands that share a name on the ribbon ("Fillet" on Model and on 2D Sketch) are both kept, and the open list shows the tab next to each.
- Fixed: a menu item could borrow the tab of a ribbon button with the same name and show up in the wrong mode's list.
- **Clearer lists.** Without *Show all functions* a mode's list shows only that mode's own ribbon tab (in Sketch: *2D Sketch*), your own functions that aren't Alibre commands, and whatever is already on a key of the layout. Part functions in the Sketch list, Alibre's old menu bar and commands picked earlier now only appear with *Show all functions*.
- **Fixed: a part opened from an assembly with "Edit in separate window" stayed in Sketch** (a user in Germany). Only the Exit Sketch button of the window you work in counts now, not another window's.
- LCD preview: long names no longer show a half-cut second line (smaller font, whole lines, "…").
- Inside: the code is tidied up (Alibre ribbon reading split in three parts, one fixed order for running a function, settings migrations in one place) and a test list (docs/TEST-LIST.md) is run before every release.
- **Alibre's hidden menu copies are gone** from the list altogether (about 400 of them) – they are internal duplicates of ribbon buttons. Keys already using one keep working.

## 0.11.6 – 2026-12-06
- **Fixed: in a non-English Alibre the keys could still stay in Sketch while a sketch was only selected** (a user in Germany). Sketch mode is now decided by one rule: Alibre's *Exit Sketch* button – the same in every language – is enabled exactly while a sketch is being edited (measured: disabled in Part, after leaving a sketch and while a sketch is only selected). The older guesses (the tab's English name, the Trim button) are only used for an Alibre without that button.
- The log records the state of the 2D Sketch tab and the Exit Sketch button whenever it changes.

## 0.11.5 – 2026-12-06
- **Fixed: the keys stayed in Sketch while the sketch was only selected** (thanks to a user in Germany). After leaving a sketch Alibre keeps it selected – ready to extrude – and still shows the *2D Sketch* tab. The add-on now also checks Alibre's *Exit Sketch* button, which is only active while a sketch is being edited, so the keys switch to Part and you can extrude right away. The log now says why the keys switched.

## 0.11.4 – 2026-12-06
- **Fixed: in a non-English Alibre the keys could stay in Sketch after leaving the sketch** (thanks to a user in Germany). The add-on recognised the *2D Sketch* tab by its English name; it now recognises it by the buttons on it, in every language.
- **Fixed: "Regenerate All" did nothing in a non-English Alibre.** It now uses Alibre's own shortcut F5, which works in every language (and still clicks the ribbon button when it finds it).

## 0.11.3 – 2026-12-06
- **Fixed: Chamfer (and sometimes Undo/Redo) said "not available" in a part** (thanks to Harold). The add-on found the 2D Sketch chamfer, which has the same name; when the button found looks unavailable, a function with a keyboard shortcut is now typed, and Alibre decides.
- **Fixed: "the file is being used by another process"** when switching between part and sketch. The add-on now waits a moment and tries again, and swaps the 3DxWare file in one step, so 3DxWare never finds it missing (which could show "No <CreateCfgInfo> element found" in 3DxSmartUI).
- **Fixed: Boss Extrude, Cut Extrude and Fillet did nothing with nothing selected** (Harold). The add-on typed their shortcut; it now clicks the button on the ribbon, like you do, so the dialog opens.
- **Fixed: "Regenerate All" started a sketch** (Harold). It typed "R", which is not Alibre's shortcut; it now clicks the ribbon button.
- **Fixed: a few functions (e.g. Midline Constraint) failed with an error** when Alibre could not run them. You now get a message suggesting the ribbon version.
- The text "Alibre is in Part mode" under the company name is gone; instead the green dot on the tab is bigger, with a tooltip.

## 0.11.2 – 2026-12-05
- **Symbols instead of letters** for the built-in functions that have no Alibre icon: Undo, Redo, Save, Copy, Paste, Select All, Delete, Escape and Enter now show a proper symbol on the LCD and in the window (Undo showed "Un"). Open the window and click **Save to devices** to update the LCD. Icons you picked yourself are kept.
- **Fixed: slot and key numbers cut off with larger text** (thanks to bolsover in the forum): at higher display scaling or with "Make text bigger" the word "Slot" covered half of the red number, so slots 6 and 8 looked like 5 and 3. The number is now placed after the word, whatever the text size.
- The device buttons fit their text ("SpaceMouse Enterprise" was cut off at larger text sizes), and the help line above the preview is shorter so it isn't cut off (the full text is in its tooltip).
- Alibre's hidden menu entries (e.g. "Sketch Rectangle Threepoint", the same as the ribbon's "Rectangle by 3 Corners") are no longer offered in a mode the add-on hasn't seen yet – only with **Show all functions**, as in the modes it knows.

## 0.11.1 – 2026-11-30
- **Fixed: some functions did nothing** (reported in the forum: "Rectangle"). Alibre has many commands twice – a button on the ribbon and an entry in a hidden menu, often under another name (the hidden "Rectangle" is the ribbon's "Rectangle by Two Corners"). Clicking the hidden one does nothing. The add-on now finds the ribbon button with the same icon and clicks that instead. This fixes e.g. Rectangle, Rectangle by Three Points, Add Fillet, Thin Wall Extrude Boss and Ambient Occlusion in every mode – your existing layouts keep working, nothing to change.
- If a function only exists in a hidden menu and has no ribbon button, you get a message suggesting to pick the ribbon version.

## 0.11.0 – 2026-11-30
- **Updates without closing Alibre Design**: after you click **Update**, the add-on installs the new version at once and reloads itself. Only when the part Alibre keeps open (the loader) has changed – as in this version – the update waits until you close Alibre.
- **One name everywhere** (KOCH Engineering add-ons now follow one rule): the add-on is installed in `C:\ProgramData\Alibre AddOns\Koch3DconnexionKeys` (was `KochSpaceMouse`), with `Koch3DconnexionKeys.dll`; settings in `%APPDATA%\KOCH Engineering\Koch3DconnexionKeys` (was `…\SpaceMouse`), log in `%LOCALAPPDATA%\Alibre AddOns\Koch3DconnexionKeys`. The old folders are cleaned up: the installer removes the old add-on folder and its entry in Windows' app list, and the add-on moves your settings, icons and log the first time it starts. The keys in 3DxWare are not touched.
- Downloaded update installers are deleted after a day.
- The button in Alibre's Add-on tab shows the product name on two lines, like the other KOCH add-ons.

## 0.10.4 – 2026-11-30
- Report a problem: the zip is saved in *Documents\KOCH Engineering reports* (was the Desktop), so **Show in folder** opens a folder window with it – on the Desktop it only selected the icon behind all windows.
- Report a problem: the report window closes when the report is made, so only the result is left on the screen; it always shows the e-mail address (with **Copy address**), as it can't be known whether an e-mail program really opened (a browser may take the mailto link and do nothing).

## 0.10.3 – 2026-11-30
- Report a problem: when the report is made, a window on top of everything shows where the zip file is (full path), with **Show in folder** and **Copy path** – the e-mail window could hide the Desktop. Alibre's start window *Home* is no longer renamed in the report.

## 0.10.2 – 2026-11-30
- **Fix: radial menu showed functions from another mode** (HaroldL): 3Dconnexion's radial menu window keeps the previous menu's button in every slot the new menu leaves out. Empty slots are now written as *Empty* (an action that does nothing), so a Sketch menu with 3 functions shows only those 3.

## 0.10.0 – 2026-11-30

**Fixes for HaroldL's report – the keys follow Alibre reliably**
- **Sketch no longer switches to Part** when another window comes to the front – 3Dconnexion's radial menu, one of Alibre's own dialogs (e.g. *Edit Sketch*), this add-on's window or another program. The layout only changes while an Alibre design window is in front.
- **Sketch is detected from Alibre's *2D Sketch* tab**, shown only while a sketch is edited (the Trim/Extend check is the fallback).
- **No more mixed radial menus:** each mode has its own radial menu in the 3DxWare profile; a mode change only moves the MENU button to it. Before, slots of the previous menu, or 3Dconnexion's own, could show up.

**Commands run reliably**
- Alibre has many commands twice: a ribbon button (often inside a flyout, e.g. *Extrude Boss* under *Boss*) and a hidden menu item. Clicking the hidden one could do nothing (*Extrude Boss*) or fail (*Coradial Constraint*, *Wrap*, *Activate ZX* …). Now a command with a shortcut is typed into the Alibre window, as you would; one without is clicked through its ribbon button, also inside flyouts.
- A command that is the same as a built-in function (Alibre's *Extrude Boss* = *Boss Extrude*, Ctrl+Alt+B) is listed once.

**Lists that fit the mode**
- The add-on learns, by looking at Alibre's ribbon while you work, which tabs belong to each mode and which commands can be clicked there. The function list starts with the mode's own tab, grouped as in Alibre (in Sketch: *2D Sketch › Sketch Figures*, *Sketch Tools*, *Constraints* …), then *Your functions*. **Show all functions** adds the other tabs, menu commands and, marked, the functions that don't work in this mode.
- Until a mode has been seen, its tab says *mode not seen yet – list is a guess*.

**The window**
- Opens on the mode Alibre is in – Sketch too – and shows it: a green dot on the tab and *● Alibre is in Sketch mode*, following Alibre live.
- Not modal any more: keep working in Alibre while it is open (go into a sketch, take screenshots …). It has its own taskbar button.
- **Clear a key or radial slot**: ✕ next to the row, the Delete key, or *✕ Clear this key / slot* at the top of the list.

**Help us help you**
- **About → Report a problem…**: write what happened; the add-on saves a zip with its log and settings on your Desktop and opens an e-mail to KOCH Engineering – you attach it and send it. Nothing is sent automatically; names of your files and your Windows user name are hidden by default. See *Something not working?* in the user guide.

**Other**
- Update: the installer is checked once more just before it runs. README: *Updates and privacy*.
- User guide and README updated.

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
