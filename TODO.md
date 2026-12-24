# To do – next version

The rule for everything: **the add-on does what the user would do with the mouse** – the button on Alibre's ribbon now, in the window the user works in. Run [docs/TEST-LIST.md](docs/TEST-LIST.md) before every release.




- **Report mails (later):** SPF/DKIM for koch-engineering.com at Simply.com, so the mails from server/report/index.php don't land in spam (the first one did; Henrik 2026-12-19: wait).

- **When Harold confirms radial menu 2 works:** ask him (reply or private message) whether he would make a YouTube video about the add-on - wait until he is happy with it (Henrik 2026-12-15). Draft: "Thanks for testing, Harold! I've seen your videos on YouTube – would you consider making one about the add-on some day? ... No pressure at all – only if you find it useful."

- **More devices - wait until a user with one asks and can test** (Henrik 2026-12-17). Measured in 3DxWare's Base.xml: SpaceMouse Pro / Pro Wireless already get the radial menu (MENU = V3DK_MENU); their keys 1-4 are V3DK_1..V3DK_4 (not bound - idea: the first 4 keys of the SpaceMouse layout per mode; 3DxWare shows them on its Virtual LCD). CadMouse Pro / Wireless: radial button V2DK_RADIALMENU (not bound - idea: the same radial menu).

## Done

- **0.14.0 (2026-12-19):** faster keys (typed when Alibre is ready, ~80 ms, not always 150 ms), optional click sound, use count per function and mode with Usage window. Finding while planning: every key already goes through the add-on (one invisible key per function, up to 96) - only past 96 functions would 3DxWare type a shortcut itself. Per-position invisible keys only if that limit is ever reached.
- **0.13.2 (2026-12-19):** Alibre shortcuts for commands with no ribbon button (Edit in Separate Window, also with Safe), self-reload when a new core is installed.
- 2026-12-18: "Edit in Separate Window" from a key (asked for in the forum) - not implemented (Henrik): right-click menu only, no keyboard shortcut; its hidden menu item does nothing from code, also after a right-click (Visibility stays OnlyInRuntime); Shift+F10 does not open the menu in the Design Explorer; Alibre's API (OpenFileWithUI) needs a file path, and designs in Alibre Safe (PDM) have none ("Reference is not a file", measured). Use the right-click menu.
- 2026-12-17: Windows display scaling confirmed fixed by bolsover in the forum with 0.13.1 ("Fixed - good work!", screenshot: nothing cut off).
- 2026-12-15: units toggle answered in the forum (not possible: AlibreX reads units, cannot set them; use Document Properties). Waiting: the right button (radial menu 2) tested on a Compact. Reported to Alibre: add-ons missing from the Add-on ribbon tab in Weldment parts (V29.1).
- 0.13.0 (2026-12-15): Sheet Metal / Weldment modes with top-level tabs (detected by CMD_ tags on a shown tab, measured); first layout from Alibre's own tab (own groups first, then the groups after; one of each name); radial menu 2 on V3DK_MENU_2 (Compact right button, from 3DxWare Base.xml) - right button itself to be tested by Harold; log rotation (0.12.6 folded in).
- 0.12.4 (2026-12-12) – 4 or 8 radial slots chosen per mode (Henrik: "for hver mode skal der være et valg om man ønsker 4 eller 8"). The old global choice is the start value for every mode.
- 0.12.4 – "First key press after Edit Here is lost": not reproduced 2026-12-12 (twice, first press worked; the very first took 2 s while the new window's ribbon was read). Every SpaceMouse key is now logged ("Key F21, Control from 3DxWare -> …; in front: …"), so it shows at once if it comes back.
- 0.12.3 (2026-12-06) – "Show Reference Geometry" (Alt+0) from a key: the hidden right-click item only works after the first right-click, and Alt+0 sent all at once (SendKeys) beeped in the 3D view (focus GeometryCanvas) but worked in the Design Explorer (AdaptedTreeView). Fix: type the shortcut, and press shortcuts like a person (modifiers held, released 100 ms later). Measured working in both places; Ctrl+Z typed OK.
- 0.12.0 (2026-12-06) – clean-up: sketch mode by one rule (Exit Sketch of the window in front), names as on the ribbon, one list entry per command, hidden duplicates gone, lists per mode with *Show all functions* for the rest, Edit Here / separate window, LCD preview names, code split (AlibreCommands / AlibreRun / AlibreSketchMode), Run in one order, migrations in one place, test list.
- Default keys for activate/deactivate sketch: not added – users map them themselves (Henrik 2026-12-06).

- **Names of ribbon functions without a stored copy** (Henrik 2026-12-22): today a function taken from Alibre's ribbon stores the ribbon's name, and a check at start renames it when Alibre has renamed the command. Cleaner: store a name only when the user typed one, and always show Alibre's current name otherwise. Touches every user's settings – a version of its own, with a migration and tests.
- **Colour palette helper** (idea, Henrik 2026-12-22): Alibre's palettes Gray / Blue / Dark Mode / Deuteranopia / Protanopia / Tritanopia are hard to choose by name. Show the same small example (selected face, preselected edge, error) in each palette side by side, let the user pick where they see the difference best, and set that palette. Not a diagnosis. First find where Alibre stores the palette: compare `%APPDATA%\Alibre Design\default user\User.NET.profile_29` before and after switching (written when Alibre closes; a copy from before is on Henrik's device in the session's snap folder), otherwise the registry.

## Problem reports - next round (Henrik 2026-12-22/23, all four add-ons; build with the step log already in main)
- **Upload the new server/report/index.php** to koch-engineering.com/report/ (Simply.com) - it keeps data/requests.log
  and accepts KOCH Tools.
- **Keep and send again** (like a space probe): a report that could not be sent stays in a "not sent" folder and is
  sent again by itself at the next Alibre start; the log says "sent on second try". No e-mail program needed.
- **The server sees how far a send got, also one that never finished:** before the upload the add-on sends a small
  "hello" (report number made by the add-on, product, version, size) -> requests.log "started, expects x KB";
  then the upload -> "received x KB"; then "saved / mail sent". "started" without "received" = it broke off on the way.
  The server also logs PHP's own upload error (e.g. UPLOAD_ERR_PARTIAL = the connection broke during the upload).
  Maybe send in pieces (e.g. 64 KB) so the log shows "piece 3 of 7" - only if reports get big.
- **Status page only Henrik can see** (Henrik 2026-12-23): koch-engineering.com/report/status.php behind a password
  (HTTP login set up at Simply.com, or a password in a file outside the web folder). Shows, newest first: sends that
  started but never finished, finished reports (number, add-on, version, size, mail sent or not, a Download button for the
  zip) and the last lines of requests.log, also as a download. Only reads data/ - changes nothing. Not linked from anywhere, not indexed.

## Season greeting 2026/27 - take it out again (Henrik 2026-12-24)
- The first regular version after 6 January 2027 removes it completely: Greeting.vb, Jingle.vb, GreetingBubble.vb (and its part of
  Plugin.vb: MaybeOfferGreeting, OfferNow), Source/Core/images/greeting-*.png, the GreetingOffered setting,
  the Greeting setting (Model.vb), the combo in ConfigForm, the lines in Plugin.WriteProfile / UpdateRunner, Icons.LcdPng,
  CommandRunner (HookProc and Run), tools/greeting_*.py. A saved <Greeting> in settings.xml is then simply ignored.
