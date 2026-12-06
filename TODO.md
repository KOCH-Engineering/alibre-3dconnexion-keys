# To do – next version

- **NEXT: clean-up round 0.11.6 – no new features** (agreed with Henrik 2026-12-06):
  - Sketch mode in one rule: Alibre's *Exit Sketch* button (Tag CMD_EXIT_SKETCH_MODE) enabled = editing a sketch. MEASURED on Henrik's PC 2026-12-06 (0.11.6-MEASURE): Part → Enabled=False, Visibility=1; editing a sketch → Enabled=True, Visibility=0; after Exit Sketch with the sketch selected → Enabled=False; clicking a sketch in the Design Explorer → no change. So Exit Sketch Enabled is exactly 'editing a sketch'. Now remove the old layers (English tab name, Trim fallback, SketchOnlyButtons/SketchTool/SketchToolDiag from the 0.11.5 guesses).
  - Split AlibreCommands.vb (~1000 lines) in three: read the ribbon, run a button, find the mode.
  - Rewrite CommandRunner.Run as one clear order: ribbon button → shortcut → hidden menu item, one log line per decision.
  - Collect the settings migrations in one place (f_regenerate R → F5 etc.).
  - DONE in 0.12.0 (test build 0.11.8): Function names: the list uses the tooltip title ("Deactivate Sketch Mode") where the ribbon says "Exit Sketch" – show the ribbon text (Henrik 2026-12-06: "Exit er bedre"); only when two buttons have the same ribbon text ("Extrude" for Boss and Cut) use the tooltip title. Existing layouts keep their function ids, only the shown names change.
  - LCD preview (and labels written to 3DxWare): long names wrap to a clipped second line ("Deactivate Sketch Mode" on key 12 shows only "Deactivate Sketch" + half a line, Henrik 2026-12-06). At most two whole lines, smaller font if needed, then "…" – never a half-cut line.
  - DONE in 0.12.0 (test build 0.11.8): One entry per command in the function list: entries for the same command (same icon / ribbon button + its hidden-menu twin / readable internal name like SKETCH_FILLET → "Sketch Fillet") collapse to the ribbon button; the rest only under "Show all functions". Henrik 2026-12-06: "Fillet sketch" and "Sketch Fillet" both in the Sketch list – "det duer ikke". Also: Part's "Add Fillet" must not be offered in Sketch.
  - A fixed test list to run before every release, covering Harold's, the German user's, the rectangles and Undo.

- **Check the whole window at 125 % / 150 % and with "Make text bigger"** – 0.11.2 fixed the slot numbers, device buttons and help line that bolsover saw; ask him for a new screenshot.

- **4 or 8 slots per mode – discuss with Henrik before building.** Today "8 slots / 4 slots" is one global choice (Settings.RadialSize) and 4 slots = slots 1–4 of the 8, which move position when switching (8: top, top-right, right, bottom-right; 4: top, right, bottom, left). Options: (1) remember 4/8 per mode (suggested), or (2) separate 4- and 8-slot layouts per mode.

- **Default keys to activate / deactivate a 2D sketch** (Harold, report 2026-11-30) – discuss with Henrik whether they go in the default layouts.
