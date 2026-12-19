# Test list – run before every release

**The rule behind it all:** the add-on does what the user would do with the mouse – it uses the button that is on Alibre's ribbon *now*, in the window the user works in. Lists, names, running and mode all follow from that.

Each line is something that once went wrong. Run it on a real PC with Alibre Design and a SpaceMouse, read the
add-on's log (`%LOCALAPPDATA%\Alibre AddOns\Koch3DconnexionKeys\addon.log`) where it says so, and tick it off.

## Install and update
- [ ] Install the new version over the old one **without closing Alibre** (`Setup.exe /S /HOT`), then *Add-on → 3Dconnexion Keys → Reload add-on*. Log: `Reloaded core x -> y`.
- [ ] *Update* in the add-on offers the new version once it is on GitHub.

## Mode switching (log: `Sketch tools … (reason)`)
- [ ] Part → enter a sketch → keys show **Sketch** (`Exit Sketch enabled`).
- [ ] Draw lines and use **Trim** with the mouse → keys stay in Sketch the whole time.
- [ ] Leave the sketch with the Exit/Deactivate Sketch key → keys show **Part** (`Exit Sketch disabled`).
- [ ] Leave the sketch so it stays selected → keys show Part; **Boss Extrude** opens its dialog with the sketch picked (Rainer).
- [ ] Assembly → right-click a part → **Edit Here**, select a plane → the Activate 2D Sketch key starts a sketch (the part's button on Model, not the assembly's on Features).
- [ ] Edit Here → back to the assembly (Edit Part/Subassembly) → Edit Here again, three times: keys Part / Sketch / Assembly every time (0.12.1).
- [ ] Assembly → right-click a part → **Edit in separate window** → keys show **Part**, not Sketch; back in the assembly window → **Assembly** (Rainer).
- [ ] An Alibre dialog in front (Edit Sketch, Fillet) → the layout does not change.
- [ ] Non-English Alibre if possible (German): the same as above.

## Running functions (log: `Ran …` / `Typed …`)
- [ ] Part, nothing selected: **Boss Extrude, Cut Extrude, Fillet, Chamfer** open their dialogs (Harold).
- [ ] **Regenerate All** regenerates and does not start a sketch (Harold).
- [ ] **Undo / Redo** work.
- [ ] Sketch: **Rectangle** (all variants), **Tangent Arc**, **Midline Constraint** start their tools.
- [ ] Radial menu: the same functions from the MENU button.
- [ ] A function only in Alibre's hidden menus shows the hint "pick the ribbon version".

## Function list
- [ ] Sketch tab, search "fillet" without *Show all functions*: only **Fillet · 2D Sketch** and what is on your keys.
- [ ] With *Show all functions*: also **Fillet · Model** and Alibre's old menu bar ("2D Fillet"); never "Sketch Fillet".
- [ ] Part tab: Boss Extrude, Fillet, Chamfer … are there.
- [ ] Names as on the ribbon ("Deactivate Sketch", not "Deactivate Sketch Mode").

## Display
- [ ] **Layout check first:** in *3Dconnexion keys…* press **Ctrl+Shift+L** – it must say *0 problem(s)*. It checks every device page, 8/4 slots and use count on/off: clipped texts, overlaps, radial texts in the circle, cut short names, and that turning the use count on moves nothing. Look at the pictures in `%LOCALAPPDATA%\Alibre AddOns\Koch3DconnexionKeys\layout-check` too. Every new kind of layout error found by eye becomes a rule in `LayoutCheck.vb`.
- [ ] LCD preview: no half-cut names (key 12 "Deactivate Sketch").
- [ ] With larger Windows text scaling (125 %/150 %): slot numbers 5–8 and "SpaceMouse Enterprise" are not clipped (bolsover).
- [ ] Settings at 100 %, 125 % and 150 % display scaling, radial menu shown, with and without *Radial menu 2*: *8 slots / 4 slots*, "Boss Extrude" at the top of the wheel, the profile line and all buttons are whole (0.13.1).
- [ ] Alibre in Part, click the Sketch tab: "● Alibre is in Part" at the right of the tabs; a click goes to Part and the line disappears. Also from Sheet Metal (0.13.1).
- [ ] Hold the mouse still on a mode tab: the help text appears (0.13.1).
- [ ] The green dot on the tab marks Alibre's current mode; the tooltip says so.

## Files
- [ ] Switching part ↔ sketch many times: no "file is being used by another process" in the log, no 3DxSmartUI error.
- [ ] *Report a problem → Send report* sends it (report number shown, e-mail arrives with the zip); without internet the e-mail way is offered.

## Sheet Metal and Weldment (0.13)
- [ ] Settings: three top tabs (Part & Assembly / Sheet Metal / Weldment); Part & Assembly looks as before.
- [ ] Home → Sheet Metal: log "Window kind: Sheet Metal (CMD_… on the '…' tab)"; display shows the Sheet Metal layout.
- [ ] Activate 2D Sketch / Deactivate Sketch in it: Sheet Metal Sketch layout and back.
- [ ] The same for Home → Weldment.
- [ ] An ordinary part afterwards: Part layout ("Window kind: part").
- [ ] Radial menu 2: tick at the bottom shows the "Radial menu 2" device button; untick hides it. (Right button: tester with a Compact/Wireless.)
