# KOCH 3Dconnexion Keys – User guide

*KOCH Engineering · Henrik J. Koch · Denmark*

This guide covers everything in the **3Dconnexion keys** dialog. For installation, see the [README](../README.md#install).

---

## 1. Opening the dialog

In Alibre Design, choose **Add-on → 3Dconnexion Keys → Settings…**

![Add-on tab](ribbon.png)

The **3Dconnexion Keys** menu has these entries:

| Entry | What it does |
|---|---|
| **Settings…** | Opens the 3Dconnexion Keys window described below |
| **About…** | Version, updates, project page and *Report a problem…* |

<img src="dialog.png" width="560" alt="Dialog overview">

The window is **not modal**: you can keep working in Alibre while it is open – go in and out of a sketch, open another document, take screenshots. It has its own button on the Windows taskbar, and choosing **Settings…** again brings the open window forward. Your changes only take effect when you click **Save to devices**.

> **You never have to make macros in the 3Dconnexion settings yourself.**
> When you choose a function for a key and click **Save to devices**, the add-on creates everything 3DxWare needs on its own: a **macro** with the function's keyboard shortcut, a **button action** with its name and icon, and the **key assignment** on your SpaceMouse Enterprise or Keyboard Pro. It does this for every context (Part, Assembly, Sketch, Drawing) and swaps them automatically when you change window in Alibre. You will see these entries in the 3Dconnexion app as macros and actions whose names start with **KOCH_** – leave them alone; the add-on keeps them up to date and removes them again when you uninstall.

---

## 2. The dialog, top to bottom

### 2.0 Header

At the top right you'll find who made the add-on: **KOCH Engineering** (click it to open the *About* window with the version number and a link to the source code), **Henrik J. Koch** with a LinkedIn link, and **Denmark © 2026**.

<img src="about.png" width="300" alt="About window">

### 2.1 Context tabs (modes): Part · Assembly · Sketch · Drawing

Each mode has its own layout. The tab you choose decides which layout you are editing.

- The window **opens on the mode Alibre is in** – Sketch too.
- A **green dot** on a tab shows where you are in Alibre right now. While you look at another mode, the line **● Alibre is in Sketch** at the right of the tabs says the same; click it to go to that mode. They follow Alibre live while the window is open. You can still click another tab to edit that mode – the missing dot tells you it is not the one you are in.

| Mode | Active when… |
|---|---|
| **Part** | a part window is in front and no sketch is being edited |
| **Assembly** | an assembly window is in front |
| **Sketch** | you are editing a sketch – Alibre shows its **2D Sketch** tab |
| **Drawing** | a 2D drawing window is in front |

**How the add-on knows the mode.** Alibre only tells add-ons whether a part, assembly or drawing is open, not whether a sketch is being edited. So the add-on looks at Alibre's ribbon: while the **2D Sketch** tab is shown (in any language – e.g. *2D-Skizze* in German), the keys switch to Sketch, and when you leave the sketch they switch back to Part by themselves. The mode only changes while an **Alibre design window is in front**. When another program, the 3Dconnexion radial menu or one of Alibre's own dialogs (e.g. *Edit Sketch*) is in front, the current layout is kept – otherwise the keys could jump to Part in the middle of a sketch.

**How the add-on learns what belongs to a mode.** When you have been in a mode for about two seconds (with Alibre in front), the add-on notes which ribbon tabs are shown and which commands can be clicked there. It only looks – it doesn't click or change anything. This makes the function lists match *your* Alibre version and ribbon. Until a mode has been seen, its tab shows **⚠ … mode not seen yet – list is a guess**: just use that mode in Alibre for a moment and open the window again. What it learned is kept in `%APPDATA%\KOCH Engineering\Koch3DconnexionKeys\modes2.txt`.

### 2.2 Device: SpaceMouse Enterprise · Keyboard Pro · Radial menu

The add-on shows a button for each 3Dconnexion device that 3DxWare knows about. If it can't tell, it shows both. **Radial menu** is always there, because it works on every SpaceMouse. **Each device has its own layout for each context**, so you get 4 × 3 = 12 layouts in total.


<img src="keyboard-pro.png" width="420" alt="Keyboard Pro keys">

#### The radial menu (every SpaceMouse, also the Compact)

<img src="radial-menu.png" width="420" alt="Radial menu tab">

A radial menu is a ring of 8 functions that pops up around the mouse pointer. It is the way to get more than two commands out of a **SpaceMouse Compact** (idea: HaroldL), but it works on every model.

1. Press the **MENU** button: the left button on the Compact, the MENU key on the Pro and Enterprise.
2. The ring appears around the pointer, with slot 1 at the top and the others clockwise.
3. Click a slot with the mouse, or tilt the SpaceMouse cap towards it.
4. The command runs and the ring closes.

Choose **8 slots** or **4 slots** with the small switch that appears next to *Radial menu*. Four slots are bigger and easier to choose by tilting the cap (slot 1 at the top, then right, bottom, left); the functions in slots 5–8 are kept if you switch back to 8.

Like the keys, the ring has its own functions for Part, Assembly, Sketch and Drawing, and it follows the active Alibre window. If you leave all 8 slots *(empty)*, the MENU button keeps 3DxWare's own menu.

### 2.3 Key preview

- **SpaceMouse Enterprise:** 2 rows of 6, like the real LCD, with the gap between keys 3/4 and 9/10.
- **Keyboard Pro:** 1 row of 12 in three groups of 4 (keys 1–4, 5–8, 9–12). The keyboard has no display, so the icons are only there to give you an overview.

The red numbers are the key numbers. Keys used in more than one place show the same icon on each.

| Mouse action on a key | Result |
|---|---|
| **Left-click** | Opens the function picker for that key |
| **Right-click** | A menu: *Choose function…*, *Choose icon…* and *Clear* |

### 2.4 Function per key

Below the preview is one row per key: keys 1–6 on the left and 7–12 on the right. Each row has:

- **The picker:** click it, or just start typing, and a search box opens.
  - The list is **laid out like Alibre's ribbon**: first the mode's own tab, grouped as in Alibre – e.g. in Sketch *2D Sketch › Sketch Figures* (Line, Circle, Arc …), *2D Sketch › Sketch Tools* (Trim, Extend, Mirror …), *2D Sketch › Constraints* – then **Your functions** (your own and general ones such as Undo and Save).
  - Tick **Show all functions** (above the rows) to also see the other tabs (in Sketch e.g. *Model*, whose features Alibre lets you start from a sketch), Alibre's menu commands, and at the end the functions that don't work in this mode, marked *(not in Sketch)*.
  - Type any part of the name, e.g. `ext boss` finds *Extrude Boss*. All words must match, and case doesn't matter. A search looks through everything.
  - Use **↑ ↓ PgUp PgDn** to move and **Enter** to choose. **Esc** cancels.
  - A command's shortcut, or *run by add-on*, is shown on the right.
  - An **amber background** with "key *n*" means the function is already on another key in this layout. That is allowed – e.g. Undo both on a key and in the radial menu.
- **Clearing a key or slot** – three ways, for SpaceMouse, Keyboard Pro and radial menu alike:
  - the **✕** next to a row that has a function,
  - the **Delete** key on the selected row,
  - **✕ Clear this key / slot** at the top of the list.
  A cleared key goes back to 3DxWare's default; a cleared radial slot is empty.
- **The icon button** on the right of the row lets you choose an image for that function.

### 2.5 Switch layout automatically

When this is ticked (the default), the add-on checks the active Alibre window twice a second and loads the matching layout onto the devices. Untick it if you want the keys to stay fixed.

### 2.5a Click sound, use count

- **Click sound** (bottom row, off by default): a short click each time a SpaceMouse key or radial menu slot is pressed – you hear that the key was taken, also when Alibre takes a moment.
- **Show use count** (above the preview): a small box in the top right corner of each key shows how often it was used in this mode (*12×*, or *0×* when not used yet). **Usage…** lists every function on your keys with its presses per mode, most used first, the ones not used yet (0) last, and **Reset…** starts over. The counts stay on your PC; they are only in a problem report if you send one (section 9).

### 2.6 Buttons at the bottom

| Button | What it does |
|---|---|
| **Edit functions…** | Opens the function catalogue: names, shortcuts, categories and icons (section 3) |
| **Import layout…** | Loads a layout XML (yours or a colleague's) into the dialog |
| **Export layout…** | Saves all layouts to an XML file |
| **Alibre shortcuts…** | Gives Alibre commands that have no ribbon button a keyboard shortcut, so a key can run them (section 3.4) |
| **Cancel** | Closes the dialog without changing anything |
| **Save to devices** | Saves your settings and writes the current context to 3DxWare. The LCD updates within a second or two. |

---

## 3. Functions and keyboard shortcuts

### 3.1 Why shortcuts matter

The 3DxWare driver can only send **keystrokes** to Alibre. So the add-on gives every function an invisible key (F13–F24 with Ctrl/Shift/Alt; no normal keyboard has these keys). 3DxWare sends that key, the add-on catches it inside Alibre – also when the radial menu had the focus – and runs the function in the Alibre window:

- A command **with a keyboard shortcut** (shown on the right in the list, e.g. *Extrude Boss* `Ctrl+Alt+B`): the add-on brings the Alibre window forward and types the shortcut, exactly as you would.
- A command **without** a shortcut (*run by add-on*): the add-on clicks its button in the ribbon – also buttons inside a flyout, such as the variants under *Boss* or *Fillet*.
- If the command is greyed out or not in this window, a short message appears at the mouse pointer and you hear a beep – nothing else happens.

**Nothing to set up.** Only your own functions that are not in Alibre's ribbon (e.g. an Alibre Script with its own shortcut) need a shortcut. **Save** warns you about those.

*Why not just click everything?* Alibre has many commands twice: a ribbon button and a hidden menu item. Clicking the hidden one can do nothing (it was the case for *Extrude Boss*) or fail. Typing the shortcut or clicking the real ribbon button is what Alibre is built for.

### 3.2 Giving a function a shortcut (only needed for your own functions)

1. In Alibre, open the keyboard-shortcut customisation (under **Preferences / Customize**, depending on your version) and assign a free combination, e.g. `Ctrl+Alt+Shift+1`.
2. In **Settings… → Edit functions…**, select the function, click the **Keyboard shortcut** box and **press the same keys**.
3. Click **Close**, then **Save to devices**.

Tip: combinations with `Ctrl+Alt+Shift` are rarely used by Windows or other programs.

### 3.3 Edit functions…

| Field / button | Meaning |
|---|---|
| **Name** | The text shown on the LCD (keep it short, ~12 characters fit nicely) |
| **Keyboard shortcut in Alibre** | Click the box and press the keys. **Clear** removes it. |
| **Category** | Part / Assembly / Sketch / Drawing / General. This sets the colour of a generated icon. |
| **Icon → Pick icon…** | Use your own PNG/JPG; it is scaled and stored in your settings folder |
| **Icon → Use generated** | A coloured tile with the function's initials |
| **Add / Delete** | Create your own function (e.g. for a macro or Alibre Script shortcut) or remove one. Keys that used a deleted function go back to the 3DxWare default. |
| **Import from Alibre…** | Lists Alibre's ribbon commands with icons, so you can tick several at once. "Only commands with a keyboard shortcut" filters the list. |

### 3.4 Alibre shortcuts… – commands with no ribbon button

Some Alibre commands have no button on the ribbon – they are only in a right-click menu, like **Edit in Separate Window** in an assembly. A key can't click them, but it can press a keyboard shortcut, and Alibre lets you give any command one (Alibre's **System Options → Keyboard Shortcuts**). The add-on assigns those shortcuts for you, also with Alibre Safe (PDM).

**You don't have to remember any of these shortcuts.** They are only used behind the scenes: you press your SpaceMouse or Keyboard Pro key, and the add-on presses the shortcut in Alibre for you.

**The quick way:** put the command on a key and click **Save to devices**. If it has no shortcut, the add-on suggests a free one. Click **Yes**, and the key works.

**The window:**

1. Open **Add-on → 3Dconnexion Keys → Settings…** and click **Alibre shortcuts…** at the bottom.
2. The tabs are like the main window: *Part & Assembly*, *Sheet Metal*, *Weldment*, *Drawing*. Each lists the commands with no ribbon button and no shortcut. Use **Search** to find one – it tells you which tab it is on.
3. Commands on your keys that need a shortcut are **already ticked** for you.
4. **Tick** the commands you want. Each gets a free shortcut (`Ctrl+Alt+Shift` + a letter, digit or F1–F12), shown at once. **Tick all on this tab** does it for every command in the list at once – search first to tick only the matches. A command on several tabs gets the same shortcut on all of them (*Same shortcut also on*).
5. Click **Save**. Nothing changes in Alibre before that. The line at the bottom says how many will be added and removed.

The commands now appear in the function list (turquoise, *"… in Alibre"*), and a key with one of them presses its shortcut.

- **Take a shortcut away again:** untick it and click **Save**. Only shortcuts the add-on gave can be removed here; a shortcut you or Alibre set is never shown or changed.
- Combinations reserved by Windows or other programs are skipped.
- If you are curious, you can see the shortcuts in Alibre under *System Options → Keyboard Shortcuts*. If you change one there, the key follows.
- **After an Alibre update** Alibre may start with fresh settings and the shortcuts are gone. The add-on notices when Alibre starts and offers to give them back.

---

## 4. Icons

Each key on the SpaceMouse LCD shows a 24 × 24 icon with the function name below it. Icons come from, in order:

1. **Your own image**, if you picked one (right-click the key, the row's icon button, or **Edit functions… → Pick icon…**)
2. **Alibre's own ribbon icon**, copied from your Alibre installation when you choose the command
3. A **generated tile**: the function's initials on a colour that matches its category

Images are saved in `%APPDATA%\KOCH Engineering\Koch3DconnexionKeys\icons\`. Simple, high-contrast images with transparent backgrounds look best on the small LCD.

---

## 5. Sharing and backing up layouts

- **Export layout…** writes all layouts for both devices and all four contexts, together with the functions they use, to one `.xml` file.
- **Import layout…** reads such a file. Functions are matched by name; ones you don't already have are added to your catalogue. The imported layouts replace your current ones.
- Everything also lives in `%APPDATA%\KOCH Engineering\Koch3DconnexionKeys\settings.xml`. Copy that folder to move your whole setup to another PC.

---

## 6. What the add-on changes in 3DxWare

The add-on writes the macros, button actions and key assignments for you (see the note in section 1) – there is nothing to set up in the 3Dconnexion app.


- It only writes to Alibre's profile, `%APPDATA%\3Dconnexion\3DxWare\Cfg\Alibre Design V2.xml`.
- It only adds or removes entries whose IDs start with **`KOCH_`**. Your other 3DxWare settings (speed, axes, your own radial menus, other keys) are not touched. The radial menu is the menu named *Alibre …* bound to the MENU button.
- Before each write, the old profile is copied to `Cfg\bak\Alibre Design V2.koch-<date-time>.bak`. The 10 newest copies are kept.
- **To restore the original:** close the 3DxWare settings window, copy the oldest `.koch-….bak` back as `Alibre Design V2.xml`, or run `uninstall.cmd`.

**Keyboard Pro and the 3DxWare settings app:** keys you mapped *globally* in the 3Dconnexion app (e.g. Esc on key 8) live in a shared profile. A key you set in KOCH 3Dconnexion Keys belongs to the Alibre profile, so it applies **only while Alibre is active**. Leave a key on *(3DxWare default)* to keep your global mapping for it.

---

## 7. Troubleshooting

| Symptom | What to try |
|---|---|
| The LCD shows the 3DxWare defaults or "Desktop" | Click in the Alibre window so it has focus. Check that 3DxWare shows the *Alibre Design* profile. If 3DxWare got stuck, restart the 3DxWare service or the PC. |
| A key shows the right name but does nothing | Look at the mouse pointer: a short message says when the command is greyed out or not in this window (e.g. Boss Extrude on an assembly-level sketch). Commands only work where Alibre allows them. If there is no message at all, please send a report (section 9). For your own function with a shortcut: the shortcut must be the same as Alibre's (section 3.2). |
| The keys show Part functions while I'm in a sketch | Click in the Alibre window: the mode only changes while an Alibre design window is in front. Open the dialog – the green dot shows which mode the add-on thinks you are in. If it says Part while Alibre shows the *2D Sketch* tab, please send a report (section 9). |
| A tab says *mode not seen yet* | Use that mode in Alibre for a few seconds with Alibre in front, then open the dialog again. |
| The list doesn't have the command I want | Tick **Show all functions**, or type its name in the search box. |
| The MENU button still shows 3DxWare's own menu | Fill at least one slot in **Radial menu** for this context and click **Save to devices**. If it still doesn't change, restart 3DxWare. |
| The keys don't follow Part/Assembly/Sketch | Make sure **Switch layout automatically** is ticked and click **Save to devices** once. |
| The command list is short or has no icons | Open a part *and* an assembly window first (the add-on reads the ribbons of open windows), then reopen the dialog. |
| The **3Dconnexion Keys** menu is missing in Alibre | Check that `C:\ProgramData\Alibre AddOns\Koch3DconnexionKeys` exists, then run `install.cmd` again with Alibre closed. Look in **Add-on Manager** that *KOCH 3Dconnexion Keys* is enabled. |
| Anything else | Send a report (section 9). |

---

## 8. Uninstalling

Close Alibre and uninstall from **Windows Settings → Apps → KOCH 3Dconnexion Keys (Alibre add-on)** (or run `uninstall.cmd` if you installed from source). It:

- unregisters and deletes the add-on,
- removes all `KOCH_` entries from the 3DxWare profiles (a `.before-uninstall.bak` copy is made),
- **keeps** your settings in `%APPDATA%\KOCH Engineering\Koch3DconnexionKeys`. Delete that folder by hand if you don't need it.
- **keeps** the keyboard shortcuts the add-on gave in Alibre (section 3.4) – uninstalling can't reach into Alibre. To remove them, untick them in **Alibre shortcuts…** and click **Save** *before* you uninstall, or delete them in Alibre's *System Options → Keyboard Shortcuts*.

---

## 9. Something not working? Send a report

**Please read this – it is a short one, and it matters.** This add-on is more complex than it looks: it sits between Alibre Design and the 3Dconnexion driver, two programs that were never made to work together this way. It has to work with many SpaceMouse models (Compact, Wireless, Pro, Enterprise, Keyboard Pro …), several versions of 3DxWare and of Alibre, different Windows languages and settings – and 3Dconnexion's software doesn't always make it easy. We can only test on one PC with one SpaceMouse Enterprise. So things *will* turn up on your setup that we could never see here, and the quickest way to fix them is a report from you.

**About → Report a problem…**

1. Write in a few lines what you did, what you expected and what happened.
2. Leave **Hide file names and my Windows user name** ticked (recommended): names of your parts, assemblies and exports become `<file 1>`, `<file 2>` …, your Windows user name `<user>` and the PC name `<pc>`. Your own files are not changed – only the copies in the report.
3. If you would like an answer, write your e-mail address (optional).
4. Click **Send report**. The report goes over a secure connection to KOCH Engineering's own web server, which e-mails it on. You get a report number.

The report is a zip file with a short system summary (versions of the add-on, Alibre, Windows), the add-on's log, its settings, what it learned about the modes, the use count, the keyboard shortcuts it gave in Alibre, and the 3Dconnexion profile for Alibre. A copy is kept in Documents\KOCH Engineering reports – open it if you want to see exactly what was sent.

**Why a log?** It lets us follow, step by step and with exact times, what happened on your PC – which key you pressed, what Alibre showed, what the add-on did – so we can see exactly where it went wrong, even on a setup we have never seen. That is all it is used for. It stays on your PC until you send a report.

**Nothing is sent before you click Send report.** The report is only used to find the problem, is not shared with anyone and is deleted from the server after 90 days. If sending fails (no internet), the add-on offers the e-mail way instead: your e-mail program opens and you attach the zip file yourself.

Please don't post logs in the forum or on GitHub – they are public.

---

*KOCH 3Dconnexion Keys is designed and engineered by KOCH Engineering (Henrik J. Koch, Denmark) – coded with help from Claude (Anthropic). Feedback and ideas are welcome on [LinkedIn](https://www.linkedin.com/in/henrikjkoch/) or as GitHub issues.*
