' KOCH 3Dconnexion Keys - data model
' (c) 2026 KOCH Engineering - MIT License

Imports System.Collections.Generic
Imports System.IO
Imports System.Linq
Imports System.Xml.Linq

Namespace Koch3DconnexionKeys

    ''' <summary>A function that can be put on a SpaceMouse key.</summary>
    Public Class KeyFunction
        Public Property Id As String = ""
        Public Property Name As String = ""
        ''' <summary>Keyboard shortcut, e.g. "CTRL+ALT+E". Empty = no shortcut yet.</summary>
        Public Property Shortcut As String = ""
        ''' <summary>Part, Assembly, Sketch, Drawing or General - used for the icon colour.</summary>
        Public Property Category As String = "General"
        ''' <summary>PNG file name in the user's icon folder. Empty = generated icon.</summary>
        Public Property Icon As String = ""
        ''' <summary>Alibre ribbon command (item tag or name). Used to run the command when it has no shortcut.</summary>
        Public Property Command As String = ""
        ''' <summary>The user's shortcut when Shortcut holds the add-on's invisible key (copy written to 3DxWare; not saved).</summary>
        Public Property RealShortcut As String = ""

        Public Overrides Function ToString() As String
            Return Name
        End Function
    End Class

    Public Module Contexts
        ' Sheet Metal and Weldment are Alibre document types of their own (0.13, HaroldL / Henrik 2026-12-14), each with
        ' its own sketch layout. Ids without spaces; Title/ModeTab give the names shown.
        Public ReadOnly All As String() = {"Part", "Assembly", "Sketch", "Drawing", "SheetMetal", "SheetMetalSketch", "Weldment", "WeldmentSketch"}
        ''' <summary>Top-level tabs of the settings window; the first is the window as it was before 0.13.</summary>
        Public ReadOnly Groups As String() = {"Part & Assembly", "Sheet Metal", "Weldment"}

        Public Function GroupOf(ctx As String) As String
            If ctx.StartsWith("SheetMetal") Then Return "Sheet Metal"
            If ctx.StartsWith("Weldment") Then Return "Weldment"
            Return "Part & Assembly"
        End Function

        Public Function InGroup(group As String) As String()
            Return All.Where(Function(c) GroupOf(c) = group).ToArray()
        End Function

        ''' <summary>Name on a mode tab: "Sheet Metal", "Sketch" ...</summary>
        Public Function ModeTab(ctx As String) As String
            If ctx.EndsWith("Sketch") Then Return "Sketch"
            If ctx = "SheetMetal" Then Return "Sheet Metal"
            Return ctx
        End Function

        ''' <summary>Full name for texts: "Sheet Metal Sketch" ...</summary>
        Public Function Title(ctx As String) As String
            Select Case ctx
                Case "SheetMetal" : Return "Sheet Metal"
                Case "SheetMetalSketch" : Return "Sheet Metal Sketch"
                Case "WeldmentSketch" : Return "Weldment Sketch"
                Case Else : Return ctx
            End Select
        End Function

        ''' <summary>The classic mode a function's category is compared with: a sheet metal sketch is a sketch.</summary>
        Public Function Base(ctx As String) As String
            If ctx.EndsWith("Sketch") Then Return "Sketch"
            If ctx = "SheetMetal" OrElse ctx = "Weldment" Then Return "Part"
            Return ctx
        End Function
        Public Const KeyCount As Integer = 12
        Public Const KeyboardSuffix As String = "|Keyboard"
        ''' <summary>Radial menu on the MENU button of any SpaceMouse (Compact, Wireless, Pro, Enterprise).</summary>
        Public Const RadialSuffix As String = "|Radial"
        ''' <summary>Radial menu 2 (0.13.1, HaroldL): the right button of a SpaceMouse Compact / Wireless (Fit by default).</summary>
        Public Const Radial2Suffix As String = "|Radial2"
        Public Const RadialSlots As Integer = 8

        ''' <summary>Layout keys: "Part" ... for the SpaceMouse, "Part|Keyboard" ... for the Keyboard Pro
        ''' and "Part|Radial" ... for the radial menu (12 slots stored, the first 8 used).</summary>
        ' Alibre has a few ribbon items without a real caption, only an id like "ACIS_DRAFT" or "CMD_DESIGN_CHECK_BODY".
        ' Turn those into "Draft" / "Design Check Body"; normal captions are returned unchanged.
        Public Function Readable(caption As String) As String
            If String.IsNullOrEmpty(caption) OrElse caption.Contains(" ") OrElse Not caption.Contains("_") Then Return caption
            If caption.ToUpperInvariant() <> caption Then Return caption
            Dim words = caption.Split("_"c).Where(Function(w) w <> "").ToList()
            While words.Count > 1 AndAlso {"ACIS", "CMD", "ID", "BTN", "COMMAND"}.Contains(words(0))
                words.RemoveAt(0)
            End While
            Return String.Join(" ", words.Select(Function(w) If(w.Length <= 1, w, w.Substring(0, 1) & w.Substring(1).ToLowerInvariant())))
        End Function

        Public Function AllLayoutKeys() As String()
            Return All.Concat(All.Select(Function(c) c & KeyboardSuffix)).Concat(All.Select(Function(c) c & RadialSuffix)) _
                      .Concat(All.Select(Function(c) c & Radial2Suffix)).ToArray()
        End Function
    End Module

    ''' <summary>The user's catalog of functions and the 12-key layout for each context.</summary>
    Public Class Settings
        Public Property Functions As New List(Of KeyFunction)
        ''' <summary>Context -> 12 function ids ("" = 3DxWare default for that key).</summary>
        Public Property Layouts As New Dictionary(Of String, String())
        Public Property AutoSwitch As Boolean = True
        ''' <summary>Modes whose first layout has been made from Alibre's ribbon (SheetMetal, Weldment) - only once.</summary>
        Public ReadOnly Property Seeded As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)
        ' Radial menu with 8 slots (default) or 4 bigger ones (easier to hit by tilting the cap)
        ''' <summary>Radial menu 2 on the right button (Compact / Wireless); off by default - that button is Fit.</summary>
        Public Property Radial2 As Boolean
        ''' <summary>The season greeting on the SpaceMouse: "" (off), "Christmas" or "NewYear" - only shown 1 Dec - 6 Jan (Greeting.vb).</summary>
        Public Property Greeting As String = ""
        ''' <summary>Which season greetings were offered with the speech bubble, e.g. "Christmas2026,NewYear2027" (GreetingBubble.vb).</summary>
        Public Property GreetingOffered As String = ""
        ''' <summary>A click sound when a key is pressed; off by default (Henrik 2026-12-19).</summary>
        Public Property ClickSound As Boolean
        ''' <summary>A small use count on each key in the preview (Henrik 2026-12-19).</summary>
        Public Property ShowUseCount As Boolean
        Public Property RadialSize As Integer = 8   ' before 0.12.4 one choice for all modes; now the default for a mode without its own
        ' 4 or 8 slots for each mode (Part, Assembly, Sketch, Drawing) - Henrik 2026-12-12
        Public ReadOnly Property RadialSizes As New Dictionary(Of String, Integer)(StringComparer.OrdinalIgnoreCase)

        Public Function RadialSizeFor(context As String) As Integer
            Dim n As Integer
            If RadialSizes.TryGetValue(context, n) AndAlso (n = 4 OrElse n = 8) Then Return n
            Return RadialSize
        End Function

        Public Sub SetRadialSize(context As String, n As Integer)
            RadialSizes(context) = If(n = 4, 4, 8)
        End Sub

        Public Shared ReadOnly Property Folder As String
            Get
                Return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                                    "KOCH Engineering", "Koch3DconnexionKeys")
            End Get
        End Property

        Public Shared ReadOnly Property IconFolder As String
            Get
                Return Path.Combine(Folder, "icons")
            End Get
        End Property

        Public Shared ReadOnly Property FilePath As String
            Get
                Return Path.Combine(Folder, "settings.xml")
            End Get
        End Property

        Public Function Find(id As String) As KeyFunction
            If String.IsNullOrEmpty(id) Then Return Nothing
            If id.StartsWith("greet_", StringComparison.Ordinal) Then Return Koch3DconnexionKeys.Greeting.Find(id)
            Return Functions.FirstOrDefault(Function(f) f.Id = id)
        End Function

        Public Function Layout(context As String) As String()
            Dim l As String() = Nothing
            If Not Layouts.TryGetValue(context, l) OrElse l Is Nothing OrElse l.Length <> KeyCount Then
                l = Enumerable.Repeat("", KeyCount).ToArray()
                Layouts(context) = l
            End If
            Return l
        End Function

        ''' <summary>Invisible keys (F13-F24 with Ctrl/Shift/Alt) for the functions on keys and menus: 3DxWare sends
        ''' that key, the add-on catches it inside Alibre and clicks the ribbon command (or types the shortcut if
        ''' the command is not in the ribbon), and says so when the command is not available in that window.
        ''' Function id -> key text, e.g. "CTRL+F14". Up to 96 functions; the rest send their shortcut directly.</summary>
        Public Function HiddenKeys() As Dictionary(Of String, String)
            Dim mods = {"", "CTRL+", "SHIFT+", "ALT+", "CTRL+SHIFT+", "CTRL+ALT+", "ALT+SHIFT+", "CTRL+ALT+SHIFT+"}
            Dim ids = Contexts.AllLayoutKeys().SelectMany(Function(c) Layout(c)).Where(Function(id) id <> "").Distinct() _
                      .Select(Function(id) Find(id)).Where(Function(f) f IsNot Nothing) _
                      .OrderBy(Function(f) If(String.IsNullOrWhiteSpace(f.Shortcut), 0, 1)).ThenBy(Function(f) f.Id, StringComparer.Ordinal) _
                      .Select(Function(f) f.Id).ToList()
            ' the season greeting's keys first - they are on the keys while it is on (Greeting.vb)
            Dim g = Koch3DconnexionKeys.Greeting.Active(Greeting)
            If g <> "" Then ids.InsertRange(0, Koch3DconnexionKeys.Greeting.Ids(g))
            Dim map As New Dictionary(Of String, String)
            For k = 0 To Math.Min(ids.Count, mods.Length * 12) - 1
                map(ids(k)) = mods(k \ 12) & "F" & (13 + k Mod 12)
            Next
            Return map
        End Function

        Public Function NewId() As String
            Return "f_" & Guid.NewGuid().ToString("N").Substring(0, 10)
        End Function

        ' ---------------------------------------------------------------- load / save

        ''' <summary>Loads the user's settings; on first run copies defaults (and icons) from the add-on folder.</summary>
        Public Shared Function Load(installFolder As String) As Settings
            Directory.CreateDirectory(IconFolder)
            If Not File.Exists(FilePath) Then
                Dim def = Path.Combine(installFolder, "defaults", "settings.xml")
                If File.Exists(def) Then File.Copy(def, FilePath)
                Dim defIcons = Path.Combine(installFolder, "defaults", "icons")
                If Directory.Exists(defIcons) Then
                    For Each f In Directory.GetFiles(defIcons, "*.png")
                        Dim target = Path.Combine(IconFolder, Path.GetFileName(f))
                        If Not File.Exists(target) Then File.Copy(f, target)
                    Next
                End If
            End If
            If File.Exists(FilePath) Then Return FromXml(XDocument.Load(FilePath))
            Return New Settings()
        End Function

        Public Sub Save()
            Directory.CreateDirectory(Folder)
            Dim tmp = FilePath & ".tmp"
            ToXml().Save(tmp)
            If File.Exists(FilePath) Then File.Delete(FilePath)
            File.Move(tmp, FilePath)
        End Sub

        Public Function ToXml() As XDocument
            Dim root As New XElement("SpaceMouse",
                New XAttribute("version", "1"),
                New XElement("AutoSwitch", AutoSwitch),
                New XElement("RadialSize", RadialSize),
                New XElement("Radial2", Radial2),
                New XElement("ClickSound", ClickSound),
                New XElement("Greeting", If(Greeting, "")),
                New XElement("GreetingOffered", If(GreetingOffered, "")),
                New XElement("ShowUseCount", ShowUseCount),
                New XElement("Seeded", String.Join(",", Seeded)))
            For Each c In Contexts.All
                root.Add(New XElement("RadialSize", New XAttribute("context", c), RadialSizeFor(c)))
                root.Add(New XElement("RadialSize", New XAttribute("context", c & Contexts.Radial2Suffix), RadialSizeFor(c & Contexts.Radial2Suffix)))
            Next
            Dim fx As New XElement("Functions")
            For Each f In Functions
                fx.Add(New XElement("Function",
                    New XAttribute("id", f.Id),
                    New XAttribute("name", f.Name),
                    New XAttribute("shortcut", f.Shortcut),
                    New XAttribute("category", f.Category),
                    New XAttribute("icon", f.Icon),
                    New XAttribute("command", f.Command)))
            Next
            root.Add(fx)
            Dim lx As New XElement("Layouts")
            For Each c In Contexts.AllLayoutKeys()
                Dim l = Layout(c)
                Dim e As New XElement("Layout", New XAttribute("context", c))
                For i = 0 To KeyCount - 1
                    e.Add(New XElement("Key", New XAttribute("n", i + 1), New XAttribute("function", l(i))))
                Next
                lx.Add(e)
            Next
            root.Add(lx)
            Return New XDocument(root)
        End Function

        ''' <summary>
        ''' Every fix of a saved function from an older version, in one place (run when the settings are read):
        '''  - names: trimmed, internal names made readable (CMD_DESIGN_CHECK_BODY -> Design Check Body);
        '''  - before 0.7.1 a function taken from Alibre's ribbon had its command only in the id (alibre_XYZ);
        '''  - before 0.11.3 the default "Regenerate All" typed R, which is not Alibre's shortcut (it started a sketch for
        '''    Harold); 0.11.3 only clicked the ribbon button, found by its English caption - not in a German Alibre.
        '''    Alibre's shortcut is F5 in every language.
        ''' Names as on the ribbon (0.12) are set when the dialog reads Alibre's ribbon (ConfigForm.ScanAlibre).
        ''' </summary>
        Private Shared Sub MigrateFunctions(fs As List(Of KeyFunction))
            For Each f In fs
                f.Name = Contexts.Readable(f.Name.Trim().TrimEnd("."c, "…"c).Trim())
                If f.Command = "" AndAlso f.Id.StartsWith("alibre_") Then f.Command = f.Id.Substring(7)
                If f.Id = "f_regenerate" AndAlso (f.Shortcut = "R" OrElse f.Shortcut = "") Then f.Shortcut = "F5"
            Next
            ' "Show Reference Geometry" (Alt+0) is only in the right-click menu of a part in an assembly; the add-on types Alt+0
            Dim srg = fs.FirstOrDefault(Function(x) x.Id = "f_show_ref_geometry")
            If srg Is Nothing Then
                fs.Add(New KeyFunction With {.Id = "f_show_ref_geometry", .Name = "Show Reference Geometry", .Shortcut = "ALT+0",
                                             .Category = "Assembly", .Icon = "f_toggle_refs.png"})
            ElseIf srg.Shortcut = "" Then
                srg.Shortcut = "ALT+0"
            End If
        End Sub

        Public Shared Function FromXml(doc As XDocument) As Settings
            Dim s As New Settings()
            Dim root = doc.Root
            Dim a = root.Element("AutoSwitch")
            If a IsNot Nothing Then s.AutoSwitch = (a.Value.Trim().ToLowerInvariant() = "true")
            Dim sd = root.Element("Seeded")
            If sd IsNot Nothing Then
                For Each m In sd.Value.Split(","c)
                    If m.Trim() <> "" Then s.Seeded.Add(m.Trim())
                Next
            End If
            Dim suc = root.Element("ShowUseCount")
            If suc IsNot Nothing Then s.ShowUseCount = String.Equals(suc.Value.Trim(), "true", StringComparison.OrdinalIgnoreCase)
            Dim gr = root.Element("Greeting")
            If gr IsNot Nothing Then s.Greeting = gr.Value.Trim()
            Dim go = root.Element("GreetingOffered")
            If go IsNot Nothing Then s.GreetingOffered = go.Value.Trim()
            Dim cs = root.Element("ClickSound")
            If cs IsNot Nothing Then s.ClickSound = String.Equals(cs.Value.Trim(), "true", StringComparison.OrdinalIgnoreCase)
            Dim r2 = root.Element("Radial2")
            If r2 IsNot Nothing Then s.Radial2 = String.Equals(r2.Value.Trim(), "true", StringComparison.OrdinalIgnoreCase)
            For Each rs In root.Elements("RadialSize")
                Dim n = If(rs.Value.Trim() = "4", 4, 8)
                Dim ctx = If(rs.Attribute("context") Is Nothing, "", rs.Attribute("context").Value)
                If ctx = "" Then s.RadialSize = n Else s.RadialSizes(ctx) = n
            Next
            Dim fx = root.Element("Functions")
            If fx IsNot Nothing Then
                For Each e In fx.Elements("Function")
                    s.Functions.Add(New KeyFunction With {
                        .Id = Attr(e, "id"), .Name = Attr(e, "name"), .Shortcut = Attr(e, "shortcut"),
                        .Category = If(Attr(e, "category") = "", "General", Attr(e, "category")),
                        .Icon = Attr(e, "icon"), .Command = Attr(e, "command")})
                Next
                MigrateFunctions(s.Functions)
            End If
            Dim lx = root.Element("Layouts")
            Dim present As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)
            If lx IsNot Nothing Then
                For Each e In lx.Elements("Layout")
                    Dim ctx = Attr(e, "context")
                    present.Add(ctx)
                    If Not Contexts.AllLayoutKeys().Contains(ctx) Then Continue For
                    Dim l = s.Layout(ctx)
                    For Each k In e.Elements("Key")
                        Dim n As Integer
                        If Integer.TryParse(Attr(k, "n"), n) AndAlso n >= 1 AndAlso n <= KeyCount Then
                            l(n - 1) = Attr(k, "function")
                        End If
                    Next
                Next
            End If
            ' 0.13: the sheet metal and weldment sketches start as a copy of the sketch layout (keys, keyboard, radial menu)
            For Each target In {"SheetMetalSketch", "WeldmentSketch"}
                If present.Contains(target) Then Continue For
                For Each suffix In {"", Contexts.KeyboardSuffix, Contexts.RadialSuffix, Contexts.Radial2Suffix}
                    s.Layouts(target & suffix) = CType(s.Layout("Sketch" & suffix).Clone(), String())
                Next
                If Not s.RadialSizes.ContainsKey(target) Then s.RadialSizes(target) = s.RadialSizeFor("Sketch")
            Next
            For Each c In Contexts.AllLayoutKeys()
                s.Layout(c)
            Next
            Return s
        End Function

        Private Shared Function Attr(e As XElement, name As String) As String
            Dim a = e.Attribute(name)
            Return If(a Is Nothing, "", a.Value)
        End Function

        ''' <summary>Exports just the layouts plus the functions they use (for sharing).</summary>
        Public Sub ExportLayout(file As String)
            ToXml().Save(file)
        End Sub

        ''' <summary>Imports a shared file: functions are merged by name, layouts replaced.</summary>
        Public Sub ImportLayout(file As String)
            Dim other = FromXml(XDocument.Load(file))
            Dim map As New Dictionary(Of String, String)
            For Each f In other.Functions
                Dim mine = Functions.FirstOrDefault(Function(x) String.Equals(x.Name, f.Name, StringComparison.OrdinalIgnoreCase))
                If mine Is Nothing Then
                    mine = New KeyFunction With {.Id = NewId(), .Name = f.Name, .Shortcut = f.Shortcut,
                                                 .Category = f.Category, .Icon = f.Icon, .Command = f.Command}
                    Functions.Add(mine)
                End If
                map(f.Id) = mine.Id
            Next
            For Each c In Contexts.AllLayoutKeys()
                Dim src = other.Layout(c)
                Dim dst = Layout(c)
                For i = 0 To KeyCount - 1
                    Dim id = ""
                    If src(i) <> "" AndAlso map.TryGetValue(src(i), id) Then dst(i) = id Else dst(i) = ""
                Next
            Next
        End Sub
    End Class

End Namespace
