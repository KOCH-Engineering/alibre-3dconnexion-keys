# To do – next version

The rule for everything: **the add-on does what the user would do with the mouse** – the button on Alibre's ribbon now, in the window the user works in. Run [docs/TEST-LIST.md](docs/TEST-LIST.md) before every release.




- **Next time the loader changes anyway** (needs Alibre closed): remove the menu item "Reload add-on" - the core reloads by itself when a new core is installed (0.13.2, Henrik 2026-12-19); rename the menu item "3Dconnexion keys…" to "Settings…", write "3Dconnexion Keys" (capital K) in the loader's message boxes and shorten its tooltip - it has the same name as the button above it and the tooltip covers the items below (Henrik 2026-12-16). Update README, USER-GUIDE, installer texts too.

- **When Harold confirms radial menu 2 works:** ask him (reply or private message) whether he would make a YouTube video about the add-on - wait until he is happy with it (Henrik 2026-12-15). Draft: "Thanks for testing, Harold! I've seen your videos on YouTube – would you consider making one about the add-on some day? ... No pressure at all – only if you find it useful."

- **More devices - wait until a user with one asks and can test** (Henrik 2026-12-17). Measured in 3DxWare's Base.xml: SpaceMouse Pro / Pro Wireless already get the radial menu (MENU = V3DK_MENU); their keys 1-4 are V3DK_1..V3DK_4 (not bound - idea: the first 4 keys of the SpaceMouse layout per mode; 3DxWare shows them on its Virtual LCD). CadMouse Pro / Wireless: radial button V2DK_RADIALMENU (not bound - idea: the same radial menu).

- **0.13.2 (in test):** "Alibre shortcuts…" gives commands without a ribbon button a free shortcut in Alibre's own Keyboard Shortcuts table; keys then press it. Right-click menu names (Edit in Separate Window = EDIT_PARTS_SUBASSEM_CANVAS_NEW_WINDOW) lead to the command's shortcut. Measured working on Henrik's PC with Safe (TEST14). Left before release: Save to Alibre tested, a button to remove the shortcuts the add-on gave, right-click menu on keys tested, CHANGELOG, reply to the forum.

- **Export Parts and Send to Slicer:** the same self-reload when a new core is installed (watch the .Core.dll, compare its hash, reload 2 s later when none of the add-on's windows is open), and the "Reload add-on" menu item out at their next loader change (Henrik 2026-12-19).

- **0.14 - one way for every key** (Henrik 2026-12-19, agreed): today a key runs one of two ways - a function with a known shortcut is a keystroke macro in the 3DxWare profile (3DxWare types it, the add-on never sees it), every other function gets an invisible key (F13-F24) the add-on catches. Grown over time; it makes e.g. a click sound or live-following Alibre shortcuts awkward. New: every key goes through the add-on, with one invisible key per key POSITION (key 1-12, Keyboard Pro 1-12, radial slots 1-8, radial 2) instead of per function; the add-on knows the mode and the function on that position and runs it the one way (type shortcut / Alibre's shortcut table / click the ribbon). The 3DxWare profile then only changes when keys are moved, not on every mode switch. A clean-up release with no new features, tested on every device and mode (like 0.11.6).

- **0.14 - use count** (Henrik 2026-12-19): count presses per function and mode, key or radial menu; show as a small number on each key in the preview ("Show use count") and/or a Usage… window (most used first, never used last, Reset). Only on the user's PC. Build after TEST1 (speed + click sound) is tested; ask which view.

- **Click sound (after 0.14):** optional "Click sound when a key is pressed", off by default, own synthesized click (not a recording of a real switch). Easy once 0.14 sends every key through the add-on (Henrik 2026-12-19).

## Done
- 2026-12-18: "Edit in Separate Window" from a key (asked for in the forum) - not implemented (Henrik): right-click menu only, no keyboard shortcut; its hidden menu item does nothing from code, also after a right-click (Visibility stays OnlyInRuntime); Shift+F10 does not open the menu in the Design Explorer; Alibre's API (OpenFileWithUI) needs a file path, and designs in Alibre Safe (PDM) have none ("Reference is not a file", measured). Use the right-click menu.
- 2026-12-17: Windows display scaling confirmed fixed by bolsover in the forum with 0.13.1 ("Fixed - good work!", screenshot: nothing cut off).
- 2026-12-15: units toggle answered in the forum (not possible: AlibreX reads units, cannot set them; use Document Properties). Waiting: the right button (radial menu 2) tested on a Compact. Reported to Alibre: add-ons missing from the Add-on ribbon tab in Weldment parts (V29.1).
- 0.13.0 (2026-12-15): Sheet Metal / Weldment modes with top-level tabs (detected by CMD_ tags on a shown tab, measured); first layout from Alibre's own tab (own groups first, then the groups after; one of each name); radial menu 2 on V3DK_MENU_2 (Compact right button, from 3DxWare Base.xml) - right button itself to be tested by Harold; log rotation (0.12.6 folded in).
- 0.12.4 (2026-12-12) – 4 or 8 radial slots chosen per mode (Henrik: "for hver mode skal der være et valg om man ønsker 4 eller 8"). The old global choice is the start value for every mode.
- 0.12.4 – "First key press after Edit Here is lost": not reproduced 2026-12-12 (twice, first press worked; the very first took 2 s while the new window's ribbon was read). Every SpaceMouse key is now logged ("Key F21, Control from 3DxWare -> …; in front: …"), so it shows at once if it comes back.
- 0.12.3 (2026-12-06) – "Show Reference Geometry" (Alt+0) from a key: the hidden right-click item only works after the first right-click, and Alt+0 sent all at once (SendKeys) beeped in the 3D view (focus GeometryCanvas) but worked in the Design Explorer (AdaptedTreeView). Fix: type the shortcut, and press shortcuts like a person (modifiers held, released 100 ms later). Measured working in both places; Ctrl+Z typed OK.
- 0.12.0 (2026-12-06) – clean-up: sketch mode by one rule (Exit Sketch of the window in front), names as on the ribbon, one list entry per command, hidden duplicates gone, lists per mode with *Show all functions* for the rest, Edit Here / separate window, LCD preview names, code split (AlibreCommands / AlibreRun / AlibreSketchMode), Run in one order, migrations in one place, test list.
- Default keys for activate/deactivate sketch: not added – users map them themselves (Henrik 2026-12-06).
