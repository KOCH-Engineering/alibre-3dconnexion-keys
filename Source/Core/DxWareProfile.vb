' KOCH 3Dconnexion Keys - writes the 12 LCD keys into 3DxWare's profile for Alibre Design
' (c) 2026 KOCH Engineering - MIT License
'
' 3DxWare keeps one XML file per application in %APPDATA%\3Dconnexion\3DxWare\Cfg.
' Alibre Design connects as "Alibre Design 3DXware V2". In that profile:
'   ButtonActions/ButtonAction  - a named macro with an icon (PNG, base64) and a key sequence
'   MacroTable/MacroEntry       - a key stroke (HID usage codes, hex)
'   Devices/Device[ID_ProductID_C633]/ButtonBank - maps HIDButton_13..22, 77, 78 (LCD keys 1..12) to macros
' Everything this add-on writes has an ID starting with "KOCH_", so the user's own entries are kept.

Imports System.Collections.Generic
Imports System.IO
Imports System.Linq
Imports System.Text
Imports System.Xml
Imports System.Xml.Linq

Namespace Koch3DconnexionKeys

    Public Class DxWareProfile

        Public Const SiOpenAppName As String = "Alibre Design 3DXware V2"
        Public Const DeviceId As String = "ID_ProductID_C633"   ' SpaceMouse Enterprise
        Public Const KeyboardId As String = "ID_ProductID_C668" ' 3Dconnexion Keyboard Pro
        Public Const FirstLcdButton As Integer = 13              ' HIDButton_13 = LCD key 1

        ' LCD keys 1-10 are HIDButton_13..22, keys 11 and 12 are HIDButton_77 and 78 (from 3Dconnexion's Base.xml;
        ' HIDButton_23/24 are the Esc and Alt keys of the Enterprise)
        Public Shared Function SpaceMouseInput(i As Integer) As String
            If i < 10 Then Return "HIDButton_" & (FirstLcdButton + i)
            Return "HIDButton_" & (77 + i - 10)
        End Function

        Public Shared Function KeyboardInput(i As Integer) As String
            Return "V3DX_F" & (i + 1)                               ' Keyboard Pro keys 1..12
        End Function

        ''' <summary>Which 3Dconnexion devices 3DxWare knows on this PC (from Global.xml).</summary>
        Public Shared Sub DetectDevices(ByRef spaceMouse As Boolean, ByRef keyboard As Boolean)
            spaceMouse = False
            keyboard = False
            Try
                Dim g = Path.Combine(CfgFolder, "Global.xml")
                If IO.File.Exists(g) Then
                    Dim txt = IO.File.ReadAllText(g)
                    spaceMouse = txt.Contains(DeviceId)
                    keyboard = txt.Contains(KeyboardId)
                End If
                If Not keyboard Then
                    Dim sh = Path.Combine(CfgFolder, "SharedCfg.xml")
                    If IO.File.Exists(sh) Then keyboard = IO.File.ReadAllText(sh).Contains(KeyboardId)
                End If
            Catch
            End Try
        End Sub
        Private Const Prefix As String = "KOCH_"

        Public Shared ReadOnly Property CfgFolder As String
            Get
                Return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                                    "3Dconnexion", "3DxWare", "Cfg")
            End Get
        End Property

        ''' <summary>The profile file 3DxWare uses for Alibre Design (created if missing).</summary>
        Public Shared Function FindProfile() As String
            If Directory.Exists(CfgFolder) Then
                For Each f In Directory.GetFiles(CfgFolder, "*.xml")
                    Try
                        Dim txt = File.ReadAllText(f)
                        If txt.IndexOf("<SiOpenAppName>" & SiOpenAppName & "</SiOpenAppName>", StringComparison.OrdinalIgnoreCase) >= 0 Then Return f
                    Catch
                    End Try
                Next
            End If
            Return Path.Combine(CfgFolder, "Alibre Design V2.xml")
        End Function

        ''' <summary>Writes the 12 keys and the radial menu. functions(i) Nothing = leave key i+1 to 3DxWare's default.
        ''' radial all Nothing = the MENU button keeps 3DxWare's own menu.</summary>
        Public Shared Function Write(functions As KeyFunction(), keyboardFunctions As KeyFunction(),
                                     radials As Dictionary(Of String, KeyFunction()),
                                     context As String, iconFor As Func(Of KeyFunction, Byte())) As String
            Dim file = FindProfile()
            Dim doc As XDocument
            If IO.File.Exists(file) Then
                Backup(file)
                doc = Nothing
                For attempt = 1 To 10
                    Try
                        doc = XDocument.Load(file, LoadOptions.None)
                        Exit For
                    Catch ex As IOException When attempt < 10
                        Threading.Thread.Sleep(100 * attempt)
                    End Try
                Next
            Else
                Directory.CreateDirectory(CfgFolder)
                doc = NewProfile()
            End If
            Dim root = doc.Root

            Dim actions = GetOrAdd(root, "ButtonActions")
            Dim macros = GetOrAdd(root, "MacroTable")
            actions.Elements("ButtonAction").Where(Function(e) IdOf(e).StartsWith(Prefix)).ToList().ForEach(Sub(e) e.Remove())
            macros.Elements("MacroEntry").Where(Function(e) IdOf(e).StartsWith(Prefix)).ToList().ForEach(Sub(e) e.Remove())

            Dim written As New HashSet(Of String)
            WriteDevice(root, DeviceId, AddressOf SpaceMouseInput, functions, actions, macros, written, iconFor)
            If keyboardFunctions IsNot Nothing Then
                WriteDevice(root, KeyboardId, AddressOf KeyboardInput, keyboardFunctions, actions, macros, written, iconFor)
            End If
            WriteRadial(root, radials, context, actions, macros, written, iconFor)

            Dim ws As New XmlWriterSettings With {.Encoding = New UTF8Encoding(False), .Indent = True}
            Dim tmp = file & ".koch.tmp"
            Using w = XmlWriter.Create(tmp, ws)
                doc.Save(w)
            End Using
            ReplaceWithRetry(tmp, file)
            Return file
        End Function

        ' 3DxWare reads this file whenever it likes. Swap it in one step (never a moment without the file - 3DxSmartUI then
        ' says "No <CreateCfgInfo> element found") and wait a little if 3DxWare has it open ("used by another process").
        Private Shared Sub ReplaceWithRetry(tmp As String, file As String)
            For attempt = 1 To 10
                Try
                    If IO.File.Exists(file) Then
                        IO.File.Replace(tmp, file, Nothing, True)
                    Else
                        IO.File.Move(tmp, file)
                    End If
                    Return
                Catch ex As IOException When attempt < 10
                    Threading.Thread.Sleep(100 * attempt)
                Catch ex As UnauthorizedAccessException When attempt < 10
                    Threading.Thread.Sleep(100 * attempt)
                End Try
            Next
        End Sub

        Private Shared Sub WriteDevice(root As XElement, device As String, inputFor As Func(Of Integer, String), functions As KeyFunction(),
                                       actions As XElement, macros As XElement, written As HashSet(Of String),
                                       iconFor As Func(Of KeyFunction, Byte()))
            Dim bank = GetBank(root, device)
            Dim inputs As New HashSet(Of String)
            For i = 0 To Contexts.KeyCount - 1
                inputs.Add(inputFor(i))
            Next
            ' remove our old entries (also ones on wrong inputs from earlier versions) and anything on the keys we set
            bank.Elements("Button").Where(Function(b) inputs.Contains(InputOf(b)) OrElse OutputOf(b).StartsWith(Prefix)).ToList().ForEach(Sub(b) b.Remove())

            For i = 0 To Contexts.KeyCount - 1
                Dim f = functions(i)
                If f Is Nothing Then Continue For
                Dim actionId = AddAction(f, actions, macros, written, iconFor)
                bank.Add(New XElement("Button",
                    New XElement("Input", New XElement("ActionID", inputFor(i))),
                    New XElement("Output", New XElement("ActionID", actionId))))
            Next
        End Sub

        ''' <summary>Adds the ButtonAction (and its key stroke) for a function once; returns its action id.</summary>
        ' "Empty": a button action without keystrokes, for the radial menu's empty slots
        Private Shared Function AddEmpty(actions As XElement, written As HashSet(Of String)) As String
            Dim actionId = Prefix & "Empty"
            If written.Contains(actionId) Then Return actionId
            written.Add(actionId)
            Dim seq As New XElement("Sequence", New XAttribute("Pause", "120"))
            seq.Value = ""
            actions.Add(New XElement("ButtonAction", New XAttribute("Type", "Sequence"),
                New XElement("ID", actionId),
                New XElement("Name", "Empty"),
                seq))
            Return actionId
        End Function

        Private Shared Function AddAction(f As KeyFunction, actions As XElement, macros As XElement, written As HashSet(Of String),
                                          iconFor As Func(Of KeyFunction, Byte())) As String
            Dim actionId = Prefix & f.Id
            If written.Contains(actionId) Then Return actionId
            written.Add(actionId)
            Dim seq As New XElement("Sequence", New XAttribute("Pause", "120"))
            If Not String.IsNullOrWhiteSpace(f.Shortcut) Then
                Dim macroId = Prefix & f.Shortcut.ToUpperInvariant()
                If Not macros.Elements("MacroEntry").Any(Function(e) IdOf(e) = macroId) Then
                    macros.Add(KeyStroke.ToMacroEntry(macroId, f.Shortcut))
                End If
                seq.Add(New XElement("ActionID", New XAttribute("Pause", "40"), macroId))
            End If
            Dim action As New XElement("ButtonAction", New XAttribute("Type", "Sequence"),
                New XElement("ID", actionId),
                New XElement("Name", f.Name))
            Dim png = iconFor(f)
            If png IsNot Nothing AndAlso png.Length > 0 Then
                action.Add(New XElement("Image", New XAttribute("Type", "Data"),
                    New XElement("Data", New XAttribute("encoding", "base64"), Convert.ToBase64String(png))))
            End If
            If Not seq.HasElements Then seq.Value = ""   ' write <Sequence ...></Sequence> like 3DxWare does
            action.Add(seq)
            actions.Add(action)
            Return actionId
        End Function

        ' ---------------------------------------------------------------- radial menu
        '
        ' 3DxWare draws radial menus with 3DxPieMenus.exe. In the profile:
        '   Menus/Menu[@Type=Radial]   - ID, Name, Style (EightButton), Button: MenuButton_1..8 -> ButtonAction
        '   ButtonAction Type="Menu"   - opens a menu (MenuID); ID "RadialMenu_" + menu id
        '   Device ID_Standard_3D_Mouse - virtual keys shared by every SpaceMouse; V3DK_MENU is the MENU button
        '                                (left button on the SpaceMouse Compact, MENU key on Pro/Enterprise)

        Public Const StandardMouseId As String = "ID_Standard_3D_Mouse"
        ' The MENU button: V3DK_MENU on Pro/Enterprise; the SpaceMouse Compact's (and Wireless') left button is
        ' looked up as V3DK_MENU_1 first (3DxWare binds its "Common Tools" radial menu there), so bind both
        Public Shared ReadOnly MenuInputs As String() = {"V3DK_MENU", "V3DK_MENU_1"}
        ' the right button of the Compact / Wireless / SpaceNavigator: V3DKID V3DK_FIT, ParentID V3DK_MENU_2 (3DxWare's Base.xml)
        Public Const Menu2Input As String = "V3DK_MENU_2"
        ' One menu per context with its own ID ("KOCH_MenuRM_Part" ...). All of them stay in the profile; a context
        ' switch only moves the MENU binding. 3DxPieMenus keeps menus it has seen by ID, so re-using one ID for
        ' different contents mixed old and new slots (HaroldL: "part of the part buttons and part of the sketch").
        Private Shared Function MenuIdFor(ctx As String) As String
            Return Prefix & "MenuRM_" & ctx.Replace("|", "_")
        End Function

        Private Shared Function MenuActionFor(ctx As String) As String
            Return Prefix & "RadialMenu_" & ctx.Replace("|", "_")
        End Function

        Private Shared Sub WriteRadial(root As XElement, radials As Dictionary(Of String, KeyFunction()), context As String,
                                       actions As XElement, macros As XElement,
                                       written As HashSet(Of String), iconFor As Func(Of KeyFunction, Byte()))
            ' remove what we wrote before
            Dim menus = root.Element("Menus")
            If menus IsNot Nothing Then
                menus.Elements("Menu").Where(Function(m) IdOf(m).StartsWith(Prefix)).ToList().ForEach(Sub(m) m.Remove())
            End If
            Dim bank = GetBank(root, StandardMouseId)
            bank.Elements("Button").Where(Function(b) (MenuInputs.Contains(InputOf(b)) OrElse InputOf(b) = Menu2Input) AndAlso OutputOf(b).StartsWith(Prefix)).ToList().ForEach(Sub(b) b.Remove())

            Dim filled = If(radials, New Dictionary(Of String, KeyFunction())).
                         Where(Function(kv) kv.Value IsNot Nothing AndAlso kv.Value.Any(Function(f) f IsNot Nothing)).ToList()
            If filled.Count = 0 Then
                ' nothing chosen anywhere: leave the MENU button to 3DxWare
                If menus IsNot Nothing AndAlso Not menus.Elements("Menu").Any() Then menus.Remove()
                If Not bank.Elements("Button").Any() Then
                    Dim dev = bank.Parent
                    bank.Remove()
                    If dev IsNot Nothing AndAlso dev.Elements().All(Function(x) x.Name = "ID") Then dev.Remove()
                End If
                Return
            End If

            If menus Is Nothing Then
                menus = New XElement("Menus", New XElement("Executable", "3DxPieMenus.exe"))
                Dim before = root.Element("Devices")
                If before IsNot Nothing Then before.AddBeforeSelf(menus) Else root.Add(menus)
            ElseIf menus.Element("Executable") Is Nothing Then
                menus.AddFirst(New XElement("Executable", "3DxPieMenus.exe"))
            End If

            Dim xsi As XNamespace = "http://www.w3.org/2001/XMLSchema-instance"
            If root.Attribute(XNamespace.Xmlns + "xsi") Is Nothing Then root.Add(New XAttribute(XNamespace.Xmlns + "xsi", xsi.NamespaceName))
            For Each kv In filled
                Dim radial = kv.Value
                Dim two = kv.Key.EndsWith(Contexts.Radial2Suffix)
                Dim menuName = "Alibre " & Contexts.Title(If(two, kv.Key.Substring(0, kv.Key.Length - Contexts.Radial2Suffix.Length), kv.Key)) & If(two, " 2", "")
                Dim menu As New XElement("Menu", New XAttribute("Type", "Radial"),
                    New XElement("ID", MenuIdFor(kv.Key)),
                    New XElement("Name", menuName),
                    New XElement("GesturesEnabled", "true"),
                    New XElement("Style", If(radial.Length <= 4, "FourButton", "EightButton")))
                For i = 0 To Math.Min(radial.Length, Contexts.RadialSlots) - 1
                    Dim f = radial(i)
                    ' an empty slot is written too, as an action named "Empty" that does nothing: 3DxWare's radial menu window keeps the button of
                    ' the menu it showed before in every slot the new menu leaves out (HaroldL: Part functions in
                    ' the Sketch menu, or 3Dconnexion's own)
                    Dim actionId = If(f Is Nothing, AddEmpty(actions, written), AddAction(f, actions, macros, written, iconFor))
                    menu.Add(New XElement("Button",
                        New XElement("Input", New XElement("ActionID", "MenuButton_" & (i + 1))),
                        New XElement("Output", New XElement("ActionID", actionId))))
                Next
                menus.Add(menu)
                ' the ButtonAction that opens the menu (same form as 3DxWare writes it)
                actions.Add(New XElement("ButtonAction", New XAttribute("Type", "Menu"), New XAttribute(xsi + "type", "ButtonAction_Menu"),
                    New XElement("ID", MenuActionFor(kv.Key)),
                    New XElement("Name", menuName),
                    New XElement("MenuID", MenuIdFor(kv.Key))))
            Next

            ' MENU button -> the menu of the active context; with an empty menu there, 3DxWare's own menu comes back
            If filled.Any(Function(kv) kv.Key = context) Then
                bank.Elements("Button").Where(Function(b) MenuInputs.Contains(InputOf(b))).ToList().ForEach(Sub(b) b.Remove())
                For Each menuIn In MenuInputs
                    bank.Add(New XElement("Button",
                        New XElement("Input", New XElement("ActionID", menuIn)),
                        New XElement("Output", New XElement("ActionID", MenuActionFor(context)))))
                Next
                RemoveDeviceOverrides(root, "V3DK_MENU")
            End If
            ' radial menu 2 (only when turned on: the dictionary then has "Part|Radial2" ...) -> the right button of a
            ' SpaceMouse Compact / Wireless, which 3DxWare looks up as V3DK_MENU_2 before Fit (its Base.xml)
            Dim key2 = context & Contexts.Radial2Suffix
            If filled.Any(Function(kv) kv.Key = key2) Then
                bank.Elements("Button").Where(Function(b) InputOf(b) = Menu2Input).ToList().ForEach(Sub(b) b.Remove())
                bank.Add(New XElement("Button",
                    New XElement("Input", New XElement("ActionID", Menu2Input)),
                    New XElement("Output", New XElement("ActionID", MenuActionFor(key2)))))
                RemoveDeviceOverrides(root, "V3DK_MENU_2")
            End If
        End Sub

        ' A SpaceMouse can also have a binding of its own in the profile, for one physical button ("ID_ProductID_C635":
        ' HIDButton_2 -> a radial menu the user once made in 3DxWare). Such a device binding wins over the general one
        ' above, so our menu never showed (HaroldL 2026-12-19: the right button of his Compact kept his old menu).
        ' When we bind a menu button, its device bindings go - as the user would remove them in 3DxWare. Physical
        ' buttons from 3Dconnexion's Base.xml (ButtonID -> ParentID).
        Private Shared ReadOnly MenuButtonOf As New Dictionary(Of String, String()) From {
            {"V3DK_MENU", {"C62B", "C631", "C638", "C629", "C633", "C63C", "C626", "C62E", "C63A", "C628", "C635"}},
            {"V3DK_MENU_2", {"C626", "C62E", "C63A", "C628", "C635"}}}

        ''' <summary>What the last Write removed from device bindings, for the log.</summary>
        Public Shared ReadOnly Property LastRemoved As New List(Of String)

        Private Shared Sub RemoveDeviceOverrides(root As XElement, menuInput As String)
            Dim products As String() = Nothing
            If Not MenuButtonOf.TryGetValue(menuInput, products) Then Return
            Dim hid = If(menuInput = "V3DK_MENU_2", "HIDButton_2", "HIDButton_1")
            Dim devices = root.Element("Devices")
            If devices Is Nothing Then Return
            For Each dev In devices.Elements("Device").ToList()
                Dim id = If(dev.Element("ID")?.Value, "").Trim()
                If Not products.Any(Function(p) id.Equals("ID_ProductID_" & p, StringComparison.OrdinalIgnoreCase)) Then Continue For
                For Each b In dev.Descendants("Button").Where(Function(x) InputOf(x) = hid AndAlso Not OutputOf(x).StartsWith(Prefix)).ToList()
                    LastRemoved.Add(id & " " & hid & " -> " & OutputOf(b))
                    b.Remove()
                Next
            Next
        End Sub

        Private Shared Function OutputOf(button As XElement) As String
            Dim o = button.Element("Output")
            If o Is Nothing Then Return ""
            Dim a = o.Element("ActionID")
            Return If(a Is Nothing, "", a.Value.Trim())
        End Function

        ' ---------------------------------------------------------------- helpers

        Private Shared Sub Backup(file As String)
            Try
                Dim bak = Path.Combine(Path.GetDirectoryName(file), "bak")
                Directory.CreateDirectory(bak)
                Dim name = Path.GetFileNameWithoutExtension(file)
                IO.File.Copy(file, Path.Combine(bak, name & ".koch-" & DateTime.Now.ToString("yyyyMMdd-HHmmss") & ".bak"), True)
                ' keep the 10 newest backups made by this add-on
                Dim old = New DirectoryInfo(bak).GetFiles(name & ".koch-*.bak").OrderByDescending(Function(x) x.Name).Skip(10)
                For Each o In old
                    o.Delete()
                Next
            Catch
            End Try
        End Sub

        Private Shared Function NewProfile() As XDocument
            Return New XDocument(
                New XElement("AppCfg",
                    New XAttribute("Default", "false"), New XAttribute("CfgFormatVersion", "1.3"), New XAttribute("ThisFileVersion", "1.0"),
                    New XElement("AppInfo",
                        New XElement("Signature", New XElement("Name", "Alibre Design"), New XElement("SiOpenAppName", SiOpenAppName)),
                        New XElement("Options", New XElement("UseSiOpenAppName", "true"))),
                    New XElement("CfgProperties",
                        New XElement("ID", "ID_AlibreDesign"), New XElement("Name", "Alibre Design"), New XElement("InheritsFromID", "ID_AlibreDesign")),
                    New XElement("ButtonActions"),
                    New XElement("Devices"),
                    New XElement("MacroTable")))
        End Function

        Private Shared Function GetOrAdd(parent As XElement, name As String) As XElement
            Dim e = parent.Element(name)
            If e Is Nothing Then
                e = New XElement(name)
                parent.Add(e)
            End If
            Return e
        End Function

        Private Shared Function GetBank(root As XElement, device As String) As XElement
            Dim devices = GetOrAdd(root, "Devices")
            Dim dev = devices.Elements("Device").FirstOrDefault(Function(d) IdOf(d) = device)
            If dev Is Nothing Then
                dev = New XElement("Device", New XElement("ID", device))
                devices.AddFirst(dev)
            End If
            Dim bank = dev.Elements("ButtonBank").FirstOrDefault(Function(b) CStr(b.Attribute("Default")) = "true" OrElse IdOf(b) = "Default")
            If bank Is Nothing Then
                bank = New XElement("ButtonBank", New XAttribute("Default", "true"),
                                    New XElement("Name", "STR_DEFAULT_BUTTONBANK"), New XElement("ID", "Default"))
                dev.Element("ID").AddAfterSelf(bank)
            End If
            Return bank
        End Function

        Private Shared Function IdOf(e As XElement) As String
            Dim id = e.Element("ID")
            Return If(id Is Nothing, "", id.Value.Trim())
        End Function

        Private Shared Function InputOf(button As XElement) As String
            Dim inp = button.Element("Input")
            If inp Is Nothing Then Return ""
            Dim a = inp.Element("ActionID")
            Return If(a Is Nothing, "", a.Value.Trim())
        End Function
    End Class

    ''' <summary>Keyboard shortcuts as text ("CTRL+ALT+E") and as 3DxWare HID key strokes.</summary>
    Public Module KeyStroke

        Private ReadOnly Named As New Dictionary(Of String, Integer)(StringComparer.OrdinalIgnoreCase) From {
            {"ENTER", &H28}, {"ESC", &H29}, {"BACKSPACE", &H2A}, {"TAB", &H2B}, {"SPACE", &H2C},
            {"-", &H2D}, {"=", &H2E}, {"[", &H2F}, {"]", &H30}, {"\", &H31}, {";", &H33}, {"'", &H34},
            {"`", &H35}, {",", &H36}, {".", &H37}, {"/", &H38},
            {"INSERT", &H49}, {"HOME", &H4A}, {"PGUP", &H4B}, {"DELETE", &H4C}, {"END", &H4D}, {"PGDN", &H4E},
            {"RIGHT", &H4F}, {"LEFT", &H50}, {"DOWN", &H51}, {"UP", &H52}}

        Public Function Parse(shortcut As String, ByRef mods As List(Of String), ByRef usage As Integer) As Boolean
            mods = New List(Of String)
            usage = -1
            If String.IsNullOrWhiteSpace(shortcut) Then Return False
            Dim parts = shortcut.ToUpperInvariant().Split("+"c)
            ' "CTRL++" -> the last key is "+"
            For i = 0 To parts.Length - 1
                Dim p = parts(i).Trim()
                Select Case p
                    Case "CTRL", "CONTROL" : mods.Add("Control")
                    Case "ALT" : mods.Add("Alt")
                    Case "SHIFT" : mods.Add("Shift")
                    Case "WIN" : mods.Add("Win")
                    Case "" : Continue For
                    Case Else
                        If i <> parts.Length - 1 Then Return False
                        usage = KeyUsage(p)
                End Select
            Next
            Return usage >= 0
        End Function

        Public Function KeyUsage(key As String) As Integer
            If key.Length = 1 AndAlso key(0) >= "A"c AndAlso key(0) <= "Z"c Then Return &H4 + (AscW(key(0)) - AscW("A"c))
            If key.Length = 1 AndAlso key(0) >= "1"c AndAlso key(0) <= "9"c Then Return &H1E + (AscW(key(0)) - AscW("1"c))
            If key = "0" Then Return &H27
            If key.Length >= 2 AndAlso key(0) = "F"c Then
                Dim n As Integer
                If Integer.TryParse(key.Substring(1), n) AndAlso n >= 1 AndAlso n <= 12 Then Return &H3A + n - 1
                If n >= 13 AndAlso n <= 24 Then Return &H68 + n - 13        ' F13-F24: invisible keys run by the add-on
            End If
            Dim v As Integer
            If Named.TryGetValue(key, v) Then Return v
            Return -1
        End Function

        Public Function ToMacroEntry(id As String, shortcut As String) As XElement
            Dim mods As List(Of String) = Nothing
            Dim usage As Integer
            If Not Parse(shortcut, mods, usage) Then Throw New ArgumentException("Unknown shortcut: " & shortcut)
            Dim ks As New XElement("KeyStroke")
            If mods.Count > 0 Then
                ks.Add(New XElement("Modifiers", mods.Select(Function(m) New XElement("Modifier", m))))
            End If
            ks.Add(New XElement("Key", usage.ToString("X")))
            Return New XElement("MacroEntry", New XElement("ID", id), ks)
        End Function

        ''' <summary>Turns a WinForms key press into the text form, e.g. "CTRL+ALT+E".</summary>
        Public Function FromKeys(k As System.Windows.Forms.Keys) As String
            Dim code = k And System.Windows.Forms.Keys.KeyCode
            Select Case code
                Case System.Windows.Forms.Keys.ControlKey, System.Windows.Forms.Keys.ShiftKey,
                     System.Windows.Forms.Keys.Menu, System.Windows.Forms.Keys.LWin, System.Windows.Forms.Keys.RWin
                    Return ""   ' a modifier alone
            End Select
            Dim name As String = Nothing
            Select Case code
                Case System.Windows.Forms.Keys.Return : name = "ENTER"
                Case System.Windows.Forms.Keys.Escape : name = "ESC"
                Case System.Windows.Forms.Keys.Back : name = "BACKSPACE"
                Case System.Windows.Forms.Keys.Tab : name = "TAB"
                Case System.Windows.Forms.Keys.Space : name = "SPACE"
                Case System.Windows.Forms.Keys.Insert : name = "INSERT"
                Case System.Windows.Forms.Keys.Delete : name = "DELETE"
                Case System.Windows.Forms.Keys.Home : name = "HOME"
                Case System.Windows.Forms.Keys.End : name = "END"
                Case System.Windows.Forms.Keys.PageUp : name = "PGUP"
                Case System.Windows.Forms.Keys.PageDown : name = "PGDN"
                Case System.Windows.Forms.Keys.Left : name = "LEFT"
                Case System.Windows.Forms.Keys.Right : name = "RIGHT"
                Case System.Windows.Forms.Keys.Up : name = "UP"
                Case System.Windows.Forms.Keys.Down : name = "DOWN"
                Case System.Windows.Forms.Keys.OemMinus : name = "-"
                Case System.Windows.Forms.Keys.Oemplus : name = "="
                Case System.Windows.Forms.Keys.Oemcomma : name = ","
                Case System.Windows.Forms.Keys.OemPeriod : name = "."
                Case Else
                    If code >= System.Windows.Forms.Keys.A AndAlso code <= System.Windows.Forms.Keys.Z Then
                        name = ChrW(AscW("A"c) + (code - System.Windows.Forms.Keys.A))
                    ElseIf code >= System.Windows.Forms.Keys.D0 AndAlso code <= System.Windows.Forms.Keys.D9 Then
                        name = ChrW(AscW("0"c) + (code - System.Windows.Forms.Keys.D0))
                    ElseIf code >= System.Windows.Forms.Keys.F1 AndAlso code <= System.Windows.Forms.Keys.F12 Then
                        name = "F" & (code - System.Windows.Forms.Keys.F1 + 1)
                    End If
            End Select
            If name Is Nothing Then Return ""
            Dim sb As New StringBuilder()
            If (k And System.Windows.Forms.Keys.Control) <> 0 Then sb.Append("CTRL+")
            If (k And System.Windows.Forms.Keys.Alt) <> 0 Then sb.Append("ALT+")
            If (k And System.Windows.Forms.Keys.Shift) <> 0 Then sb.Append("SHIFT+")
            sb.Append(name)
            Return sb.ToString()
        End Function
    End Module

End Namespace
