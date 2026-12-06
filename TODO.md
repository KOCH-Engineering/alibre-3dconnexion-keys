# To do – next version

The rule for everything: **the add-on does what the user would do with the mouse** – the button on Alibre's ribbon now, in the window the user works in. Run [docs/TEST-LIST.md](docs/TEST-LIST.md) before every release.

- **4 or 8 radial slots per mode – discuss with Henrik before building.** Today "8 slots / 4 slots" is one global choice (Settings.RadialSize) and 4 slots = slots 1–4 of the 8, which move position when switching (8: top, top-right, right, bottom-right; 4: top, right, bottom, left). Options: (1) remember 4/8 per mode (suggested), or (2) separate 4- and 8-slot layouts per mode.

- **Larger Windows text scaling (125 % / 150 % / "Make text bigger")** – 0.11.2 fixed what bolsover saw; ask him for a new screenshot to confirm.

- **First key press after "Edit Here" is lost** (Henrik 2026-12-06). After right-click → Edit Here the keyboard focus is in the Design Explorer tree; the first SpaceMouse key never reaches the add-on (no log line), the second works. Clicking in the drawing area first makes the first press work. Measure where the key goes (log focus / window on each key) before fixing.

## Done
- 0.12.3 (2026-12-06) – "Show Reference Geometry" (Alt+0) from a key: the hidden right-click item only works after the first right-click, and Alt+0 sent all at once (SendKeys) beeped in the 3D view (focus GeometryCanvas) but worked in the Design Explorer (AdaptedTreeView). Fix: type the shortcut, and press shortcuts like a person (modifiers held, released 100 ms later). Measured working in both places; Ctrl+Z typed OK.
- 0.12.0 (2026-12-06) – clean-up: sketch mode by one rule (Exit Sketch of the window in front), names as on the ribbon, one list entry per command, hidden duplicates gone, lists per mode with *Show all functions* for the rest, Edit Here / separate window, LCD preview names, code split (AlibreCommands / AlibreRun / AlibreSketchMode), Run in one order, migrations in one place, test list.
- Default keys for activate/deactivate sketch: not added – users map them themselves (Henrik 2026-12-06).
