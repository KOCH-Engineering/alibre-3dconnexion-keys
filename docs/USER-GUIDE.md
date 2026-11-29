# KOCH 3Dconnexion Keys – User guide

*KOCH Engineering · Henrik J. Koch · Denmark*

This guide covers everything in the **3Dconnexion keys** dialog. For installation, see the [README](../README.md#install).

---

## 1. Opening the dialog

In Alibre Design, choose **Add-on → 3Dconnexion → 3Dconnexion keys…**

![Add-on tab](ribbon.png)

The **3Dconnexion** menu has two entries:

| Entry | What it does |
|---|---|
| **3Dconnexion keys…** | Opens the dialog described below |
| **Reload add-on** | Loads a newly installed version without restarting Alibre (used after `install.cmd` while Alibre is open) |

<img src="dialog.png" width="560" alt="Dialog overview">

> **You never have to make macros in the 3Dconnexion settings yourself.**
> When you choose a function for a key and click **Save to devices**, the add-on creates everything 3DxWare needs on its own: a **macro** with the function's keyboard shortcut, a **button action** with its name and icon, and the **key assignment** on your SpaceMouse Enterprise or Keyboard Pro. It does this for every context (Part, Assembly, Sketch, Drawing) and swaps them automatically when you change window in Alibre. You will see these entries in the 3Dconnexion app as macros and actions whose names start with **KOCH_** – leave them alone; the add-on keeps them up to date and removes them again when you uninstall.

---

## 2. The dialog, top to bottom

### 2.0 Header

At the top right you'll find who made the add-on: **KOCH Engineering** (click it to open the *About* window with the version number and a link to the source code), **Henrik J. Koch** with a LinkedIn link, and **Denmark © 2026**.

<img src="about.png" width="300" alt="About window">

### 2.1 Context tabs: Part · Assembly · Sketch · Drawing

Each context has its own layout. The tab you choose decides which layout you are editing. The tab that opens first is the one matching the window you have open in Alibre.

| Context | Active when… |
|---|---|
| **Part** | a part window is in front and no sketch is being edited |
| **Assembly** | an assembly window is in front |
| **Sketch** | you are editing a sketch in a part |
| **Drawing** | a 2D drawing window is in front |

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
| **Right-click** | Choose your own icon for the function on that key |

### 2.4 Function per key

Below the preview is one row per key: keys 1–6 on the left and 7–12 on the right. Each row has:

- **The picker:** click it, or just start typing, and a search box opens.
  - Type any part of the name, e.g. `ext boss` finds *Extrude Boss*. All words must match, and case doesn't matter.
  - Use **↑ ↓ PgUp PgDn** to move and **Enter** to choose. **Esc** cancels.
  - Functions **with a keyboard shortcut** are listed first and show it on the right.
  - An **amber background** with "key *n*" means the function is already on another key in this layout.
  - Choose **(3DxWare default)** to give the key back to 3DxWare's default.
- **The icon button** on the right of the row lets you choose an image for that function.

### 2.5 Switch layout automatically

When this is ticked (the default), the add-on checks the active Alibre window twice a second and loads the matching layout onto the devices. Untick it if you want the keys to stay fixed.

### 2.6 Buttons at the bottom

| Button | What it does |
|---|---|
| **Edit functions…** | Opens the function catalogue: names, shortcuts, categories and icons (section 3) |
| **Import layout…** | Loads a layout XML (yours or a colleague's) into the dialog |
| **Export layout…** | Saves all layouts to an XML file |
| **Cancel** | Closes the dialog without changing anything |
| **Save to devices** | Saves your settings and writes the current context to 3DxWare. The LCD updates within a second or two. |

---

## 3. Functions and keyboard shortcuts

### 3.1 Why shortcuts matter

The 3DxWare driver can only send **keystrokes** to Alibre.

- When you pick an Alibre command that **has** a shortcut (shown on the right in the list), the key "types" that shortcut.
- When a command has **no** shortcut, the list shows *run by add-on*. The add-on gives it an invisible key (F13–F24 with Ctrl/Shift/Alt; no normal keyboard has these keys). 3DxWare sends that key, the add-on catches it inside Alibre and clicks the command's ribbon button in the active window. **Nothing to set up.**
- Only your own functions that are not in Alibre's ribbon (e.g. an Alibre Script with its own shortcut) need a shortcut. **Save** warns you about those.

### 3.2 Giving a function a shortcut (only needed for your own functions)

1. In Alibre, open the keyboard-shortcut customisation (under **Preferences / Customize**, depending on your version) and assign a free combination, e.g. `Ctrl+Alt+Shift+1`.
2. In **3Dconnexion keys… → Edit functions…**, select the function, click the **Keyboard shortcut** box and **press the same keys**.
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

---

## 4. Icons

Each key on the SpaceMouse LCD shows a 24 × 24 icon with the function name below it. Icons come from, in order:

1. **Your own image**, if you picked one (right-click the key, the row's icon button, or **Edit functions… → Pick icon…**)
2. **Alibre's own ribbon icon**, copied from your Alibre installation when you choose the command
3. A **generated tile**: the function's initials on a colour that matches its category

Images are saved in `%APPDATA%\Koch Engineering\SpaceMouse\icons\`. Simple, high-contrast images with transparent backgrounds look best on the small LCD.

---

## 5. Sharing and backing up layouts

- **Export layout…** writes all layouts for both devices and all four contexts, together with the functions they use, to one `.xml` file.
- **Import layout…** reads such a file. Functions are matched by name; ones you don't already have are added to your catalogue. The imported layouts replace your current ones.
- Everything also lives in `%APPDATA%\Koch Engineering\SpaceMouse\settings.xml`. Copy that folder to move your whole setup to another PC.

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
| A key shows the right name but does nothing | Look at the mouse pointer: a short message says when the command is greyed out or not in this window (e.g. Boss Extrude on an assembly-level sketch). Commands only work where Alibre allows them. If there is no message at all, check `%LOCALAPPDATA%\Alibre AddOns\KochSpaceMouse\addon.log`. For a function with a shortcut: the shortcut must be the same as Alibre's (section 3.2). |
| The MENU button still shows 3DxWare's own menu | Fill at least one slot in **Radial menu** for this context and click **Save to devices**. If it still doesn't change, restart 3DxWare. |
| The keys don't follow Part/Assembly/Sketch | Make sure **Switch layout automatically** is ticked and click **Save to devices** once. |
| The command list is short or has no icons | Open a part *and* an assembly window first (the add-on reads the ribbons of open windows), then reopen the dialog. |
| The **3Dconnexion** menu is missing in Alibre | Check that `C:\ProgramData\Alibre AddOns\KochSpaceMouse` exists, then run `install.cmd` again with Alibre closed. Look in **Add-on Manager** that *KOCH 3Dconnexion Keys* is enabled. |
| Anything else | Look at `%LOCALAPPDATA%\Alibre AddOns\KochSpaceMouse\addon.log` and attach it to a [GitHub issue](../../issues). |

---

## 8. Uninstalling

Close Alibre and uninstall from **Windows Settings → Apps → KOCH 3Dconnexion Keys (Alibre add-on)** (or run `uninstall.cmd` if you installed from source). It:

- unregisters and deletes the add-on,
- removes all `KOCH_` entries from the 3DxWare profiles (a `.before-uninstall.bak` copy is made),
- **keeps** your settings in `%APPDATA%\Koch Engineering\SpaceMouse`. Delete that folder by hand if you don't need it.

---

*KOCH 3Dconnexion Keys is developed by KOCH Engineering (Henrik J. Koch, Denmark). Built with Claude (Anthropic). Feedback and ideas are welcome on [LinkedIn](https://www.linkedin.com/in/henrikjkoch/) or as GitHub issues.*
