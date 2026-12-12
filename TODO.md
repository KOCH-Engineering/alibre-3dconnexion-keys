# To do – next version

The rule for everything: **the add-on does what the user would do with the mouse** – the button on Alibre's ribbon now, in the window the user works in. Run [docs/TEST-LIST.md](docs/TEST-LIST.md) before every release.

- **Larger Windows text scaling (125 % / 150 % / "Make text bigger")** – 0.11.2 fixed what bolsover saw; ask him for a new screenshot to confirm.

- **0.12.6 built, not tested or released** (2026-12-12): log over 1 MB → addon.old.log at core start; problem report includes both. Test: copy a >1 MB addon.log in place, Reload add-on, check addon.old.log + new log line "Log was … KB"; make a problem report and check both files are in the zip.

## Done
- 0.12.4 (2026-12-12) – 4 or 8 radial slots chosen per mode (Henrik: "for hver mode skal der være et valg om man ønsker 4 eller 8"). The old global choice is the start value for every mode.
- 0.12.4 – "First key press after Edit Here is lost": not reproduced 2026-12-12 (twice, first press worked; the very first took 2 s while the new window's ribbon was read). Every SpaceMouse key is now logged ("Key F21, Control from 3DxWare -> …; in front: …"), so it shows at once if it comes back.
- 0.12.3 (2026-12-06) – "Show Reference Geometry" (Alt+0) from a key: the hidden right-click item only works after the first right-click, and Alt+0 sent all at once (SendKeys) beeped in the 3D view (focus GeometryCanvas) but worked in the Design Explorer (AdaptedTreeView). Fix: type the shortcut, and press shortcuts like a person (modifiers held, released 100 ms later). Measured working in both places; Ctrl+Z typed OK.
- 0.12.0 (2026-12-06) – clean-up: sketch mode by one rule (Exit Sketch of the window in front), names as on the ribbon, one list entry per command, hidden duplicates gone, lists per mode with *Show all functions* for the rest, Edit Here / separate window, LCD preview names, code split (AlibreCommands / AlibreRun / AlibreSketchMode), Run in one order, migrations in one place, test list.
- Default keys for activate/deactivate sketch: not added – users map them themselves (Henrik 2026-12-06).
