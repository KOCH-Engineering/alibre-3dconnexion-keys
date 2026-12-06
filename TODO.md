# To do – next version

The rule for everything: **the add-on does what the user would do with the mouse** – the button on Alibre's ribbon now, in the window the user works in. Run [docs/TEST-LIST.md](docs/TEST-LIST.md) before every release.

- **4 or 8 radial slots per mode – discuss with Henrik before building.** Today "8 slots / 4 slots" is one global choice (Settings.RadialSize) and 4 slots = slots 1–4 of the 8, which move position when switching (8: top, top-right, right, bottom-right; 4: top, right, bottom, left). Options: (1) remember 4/8 per mode (suggested), or (2) separate 4- and 8-slot layouts per mode.

- **Larger Windows text scaling (125 % / 150 % / "Make text bigger")** – 0.11.2 fixed what bolsover saw; ask him for a new screenshot to confirm.

- **First key press after "Edit Here" is lost** (Henrik 2026-12-06). After right-click → Edit Here the keyboard focus is in the Design Explorer tree; the first SpaceMouse key never reaches the add-on (no log line), the second works. Clicking in the drawing area first makes the first press work. Measure where the key goes (log focus / window on each key) before fixing.

- **Commands from Alibre's right-click menu** (a user in Germany, 2026-12-06): "Show Reference Geometry" (Alt+0) on a part in an assembly. Measured on Henrik's PC: typing Alt+0 without the menu open → Windows beep; clicking Alibre's hidden item "Show Reference Geometry" (found, Enabled) → nothing; Shift+F10 in the Design Explorer → no menu. AlibreX has no API for it. Simulating a mouse right-click was rejected by Henrik ("der må være en mere rigtig måde"). The right way: find Alibre's own popup menu (the DevExpress PopupMenu that holds the item), open it in code for the selected part – Alibre probably sets the menu's context when it opens – and click the item. Needs investigation and testing.
  - Measured 21:20–21:23: Alt+0 from the keyboard works with the part selected in the Design Explorer *and* in the 3D view. The add-on's click on the hidden item **works once Alibre's right-click menu has been opened once in this Alibre session** (item then reports Visibility=Always). In a fresh Alibre session (Visibility=OnlyInRuntime) the click does nothing, silently. Right-click + Esc once → the key works.
  - Next: test the POPUP build (KOCH-3Dconnexion-Keys-Setup-0.12.2-POPUP.exe, code uncommitted: RunFromPopup + built-in f_show_ref_geometry) in a fresh Alibre session without right-clicking first. If the popup flashes, look for a way to make Alibre prepare the menu without showing it (BeforePopup handler).
  - POPUP build tested 21:28 in a fresh Alibre session: "no popup menu found" – the hidden item has **no links at all** until the user right-clicks. Alibre builds the right-click menu (and probably wires the item's click) only when the menu is opened, so there is nothing to open in code. Next: read Alibre's own code in the Program folder (decompile) to find what the right-click handler calls for "Show Reference Geometry" and whether that can be called directly. Can be done without Alibre (Henrik travelling).

## Done
- 0.12.0 (2026-12-06) – clean-up: sketch mode by one rule (Exit Sketch of the window in front), names as on the ribbon, one list entry per command, hidden duplicates gone, lists per mode with *Show all functions* for the rest, Edit Here / separate window, LCD preview names, code split (AlibreCommands / AlibreRun / AlibreSketchMode), Run in one order, migrations in one place, test list.
- Default keys for activate/deactivate sketch: not added – users map them themselves (Henrik 2026-12-06).
