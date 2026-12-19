' KOCH 3Dconnexion Keys - Alibre's own keyboard shortcut table (Tools > Options > Keyboard Shortcuts)
' (c) 2026 KOCH Engineering - MIT License
'
' Alibre keeps one shortcut table per editor (Part, Assembly, Sheet Metal, Weldment, Drawing ...) in its user
' profile, under "<editor>\SHORTCUTS": command id (e.g. EDIT_PARTS_SUBASSEM) -> System.Windows.Forms.Keys.
' The Keyboard Shortcuts page of System Options edits exactly that table. Open windows watch the profile and
' pick up a change at once (StandardBrowser.ShortcutsProfileObserver).
'
' The add-on does what that page does - the same calls, inside Alibre - so commands that are only in a
' right-click menu (Edit Part/Subassembly) can be run from a key by pressing their shortcut, like a person would.
' Only commands with an EMPTY shortcut are ever given one: what the user or Alibre has set is never changed
' (Henrik 2026-12-18). Measured on Alibre 29.1.1: Ctrl+Alt+P set by hand, stored as EDIT_PARTS_SUBASSEM.

Option Strict Off

Imports System.Collections
Imports System.Collections.Generic
Imports System.Linq
Imports System.IO
Imports System.Windows.Forms

Namespace Koch3DconnexionKeys

    Public Module AlibreShortcuts

        Public Log As Action(Of String) = Sub(s)
                                          End Sub

        ''' <summary>Alibre's editors, as named in the profile (KeyboardShortcutsMediator.ALL_WORKSPACE_PREFIXES).</summary>
        Public ReadOnly Editors As String() = {"Design Part Browser", "Design Assembly Browser", "Design Sheet Metal Browser",
                                               "Weldments Browser", "Drawing Browser", "Design Assembly Exploded View Browser",
                                               "Design Boolean Browser", "Command Center Browser", "BOM Editor", "GlobalParam Editor"}

        ' editor -> property of ProfilePrototypeManager.Singleton that lists the commands that can have a shortcut there
        Private ReadOnly _prototypeOf As New Dictionary(Of String, String) From {
            {"Design Part Browser", "partProfilePrototype"}, {"Design Assembly Browser", "assemblyProfilePrototype"},
            {"Design Sheet Metal Browser", "sheetMetalProfilePrototype"}, {"Weldments Browser", "weldmentsProfilePrototype"},
            {"Drawing Browser", "drawingProfilePrototype"}, {"Design Assembly Exploded View Browser", "assemblyExplodedViewProfilePrototype"},
            {"Design Boolean Browser", "designBooleanProfilePrototype"}, {"Command Center Browser", "commandCenterProfilePrototype"},
            {"BOM Editor", "bomProfilePrototype"}, {"GlobalParam Editor", "globalParamProfilePrototype"}}

        Private Function FindType(fullName As String) As Type
            For Each a In AppDomain.CurrentDomain.GetAssemblies()
                Try
                    Dim t = a.GetType(fullName, False)
                    If t IsNot Nothing Then Return t
                Catch
                End Try
            Next
            Return Nothing
        End Function

        Private Function Singleton(typeName As String) As Object
            Dim t = FindType(typeName)
            If t Is Nothing Then Return Nothing
            Dim p = t.GetProperty("Singleton", Reflection.BindingFlags.Public Or Reflection.BindingFlags.Static)
            Return If(p Is Nothing, Nothing, p.GetValue(Nothing, Nothing))
        End Function

        Private Function ClientContext() As Object
            Return Singleton("com.alibre.client.ClientContext")
        End Function

        Private Function UserProfile() As Object
            Dim cc = ClientContext()
            Return If(cc Is Nothing, Nothing, cc.UserProfile)
        End Function

        ''' <summary>True when Alibre's shortcut table can be read (Alibre is running, the add-on is inside it).</summary>
        Public Function Available() As Boolean
            Try
                Return Table(UserProfile(), Editors(0)) IsNot Nothing
            Catch
                Return False
            End Try
        End Function

        Private Function Table(profile As Object, editor As String) As Object
            If profile Is Nothing Then Return Nothing
            Try
                Return profile.getValue(editor & "\SHORTCUTS")
            Catch
                Return Nothing
            End Try
        End Function

        Private Function KeysIn(tbl As Object, commandId As String) As Keys
            If tbl Is Nothing Then Return Keys.None
            Try
                Dim v = tbl.getValue(commandId)
                If v Is Nothing Then Return Keys.None
                Return CType(CInt(v), Keys)
            Catch
                Return Keys.None
            End Try
        End Function

        ''' <summary>The shortcut Alibre has for a command ("CTRL+ALT+P"), or "". The given editor is asked first.</summary>
        Public Function Lookup(commandId As String, Optional preferEditor As String = "") As String
            If String.IsNullOrEmpty(commandId) Then Return ""
            Try
                Dim profile = UserProfile()
                If profile Is Nothing Then Return ""
                For Each ed In {preferEditor}.Concat(Editors)
                    If String.IsNullOrEmpty(ed) Then Continue For
                    Dim k = KeysIn(Table(profile, ed), commandId)
                    If k <> Keys.None Then
                        Dim s = KeyStroke.FromKeys(k)
                        If s <> "" Then Return s
                    End If
                Next
            Catch
            End Try
            Return ""
        End Function

        ''' <summary>Is this key combination used by any command in any editor?</summary>
        Public Function InUse(k As Keys) As Boolean
            Return InUse(k, Editors)
        End Function

        ''' <summary>Is it used in one of these editors? Each editor has its own table, so the same keys can mean
        ''' different commands in Drawing and in Part - as many of Alibre's own shortcuts do.</summary>
        Public Function InUse(k As Keys, editorsToCheck As IEnumerable(Of String)) As Boolean
            Dim profile = UserProfile()
            For Each ed In editorsToCheck
                Dim tbl = Table(profile, ed)
                If tbl Is Nothing Then Continue For
                Try
                    Dim e = TryCast(tbl.getKeys(CObj(CInt(k))), IEnumerator)
                    If e IsNot Nothing AndAlso e.MoveNext() Then Return True
                Catch
                End Try
            Next
            Return False
        End Function

        ' editor -> the commands that can have a shortcut there (fixed while Alibre runs). Alibre's list per editor
        ' (ProfilePrototype.CustomShortcutCommands) is a map: category -> String() of command ids.
        Private _maps As Dictionary(Of String, HashSet(Of String))

        Private Function Maps() As Dictionary(Of String, HashSet(Of String))
            If _maps IsNot Nothing AndAlso _maps.Count > 0 Then Return _maps
            Dim result As New Dictionary(Of String, HashSet(Of String))
            Dim mgr As Object = Nothing
            Try
                mgr = Singleton("com.alibre.design.app.ProfilePrototypeManager")
            Catch ex As Exception
                Log("Alibre shortcuts: no ProfilePrototypeManager (" & ex.Message & ")")
            End Try
            If mgr Is Nothing Then Return result
            For Each ed In Editors
                Try
                    Dim proto = CallByName(mgr, _prototypeOf(ed), CallType.Get)
                    If proto Is Nothing Then Continue For
                    Dim map = proto.CustomShortcutCommands
                    If map Is Nothing Then Continue For
                    Dim ids As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)
                    Dim e = TryCast(map.keys(), IEnumerator)
                    While e IsNot Nothing AndAlso e.MoveNext()
                        Dim v = map.get(e.Current)
                        Dim arr = TryCast(v, IEnumerable)
                        If TypeOf v Is String Then
                            ids.Add(CStr(v))
                        ElseIf arr IsNot Nothing Then
                            For Each x In arr
                                If TypeOf x Is String Then ids.Add(CStr(x))
                            Next
                        End If
                    End While
                    result(ed) = ids
                Catch ex As Exception
                    Log("Alibre shortcuts: commands of '" & ed & "' not read (" & ex.Message & ")")
                End Try
            Next
            Log("Alibre shortcuts: " & String.Join(", ", result.Select(Function(kv) kv.Key & " " & kv.Value.Count)))
            _maps = result
            Return result
        End Function

        ''' <summary>The editors in which this command can have a shortcut (Alibre's own list for each editor).</summary>
        Public Function EditorsFor(commandId As String) As List(Of String)
            Dim result As New List(Of String)
            If String.IsNullOrEmpty(commandId) Then Return result
            For Each kv In Maps()
                If kv.Value.Contains(commandId) Then result.Add(kv.Key)
            Next
            Return result
        End Function

        ''' <summary>The command id the shortcut table uses for a menu item's id: EDIT_PARTS_SUBASSEM_CONTEXT
        ''' (right-click menu) -> EDIT_PARTS_SUBASSEM. "" when no editor knows it.</summary>
        Public Function TableId(itemId As String) As String
            If String.IsNullOrEmpty(itemId) Then Return ""
            Dim id = itemId
            For i = 0 To 3
                If EditorsFor(id).Count > 0 Then Return id
                Dim cut = id.LastIndexOf("_"c)
                If cut <= 0 Then Exit For
                Dim tail = id.Substring(cut + 1)
                If Not {"CONTEXT", "CANVAS", "WINDOW", "NEW", "POPUP", "MENU"}.Contains(tail) Then Exit For
                id = id.Substring(0, cut)
            Next
            Return ""
        End Function

        Private ReadOnly _names As New Dictionary(Of String, String)(StringComparer.OrdinalIgnoreCase)
        Private _parse As Reflection.MethodInfo
        Private _token As Object

        ''' <summary>The name Alibre shows for a command id in its Keyboard Shortcuts page (EDIT_PARTS_SUBASSEM ->
        ''' "Edit Part/Subassembly"): StringHelper.parseResourceString(id, LStringToken 2), as that page does.</summary>
        Public Function CommandName(commandId As String) As String
            Dim n As String = Nothing
            If _names.TryGetValue(commandId, n) Then Return n
            n = RawName(commandId)
            If n = "" Then n = Contexts.Readable(commandId)
            _names(commandId) = n
            Return n
        End Function

        ''' <summary>Alibre's own text for a resource id, or "" if it has none.</summary>
        Private Function RawName(commandId As String) As String
            Dim n = ""
            Try
                If _parse Is Nothing Then
                    Dim t = FindType("com.alibre.utils.StringHelper")
                    If t IsNot Nothing Then
                        _parse = t.GetMethods().FirstOrDefault(Function(m) m.Name = "parseResourceString" AndAlso m.GetParameters().Length = 2)
                        If _parse IsNot Nothing Then _token = [Enum].ToObject(_parse.GetParameters()(1).ParameterType, 2)
                    End If
                End If
                If _parse IsNot Nothing Then n = CStr(_parse.Invoke(Nothing, New Object() {commandId, _token}))
            Catch
            End Try
            n = If(n, "").Replace("&", "").Trim().TrimEnd("."c, "…"c).Trim()
            If n = commandId OrElse n.StartsWith("<") Then n = ""
            Return n
        End Function

        ' the same command in a right-click menu has an id of its own with its own text:
        ' EDIT_PARTS_SUBASSEM_CANVAS_NEW_WINDOW = "Edit in Separate Window" (measured in a user's report 2026-12-18)
        ' not "_CANVAS" alone: EDIT_PARTS_SUBASSEM_CANVAS is "Edit Here" (edit in place) - another command (log 2026-12-19)
        Private ReadOnly MenuVariants As String() = {"_CANVAS_NEW_WINDOW", "_CONTEXT", "_NEW_WINDOW", "_POPUP", "_MENU"}

        Private _byName As Dictionary(Of String, String)

        ''' <summary>The command id for a name as Alibre shows it ("Edit Part/Subassembly"), or "".</summary>
        Public Function IdByName(name As String) As String
            If String.IsNullOrWhiteSpace(name) Then Return ""
            If _byName Is Nothing OrElse _byName.Count = 0 Then
                _byName = New Dictionary(Of String, String)(StringComparer.OrdinalIgnoreCase)
                Dim ids = AllCommandIds().OrderBy(Function(x) x, StringComparer.Ordinal).ToList()
                For Each id In ids
                    Dim nm = CommandName(id)
                    If Not _byName.ContainsKey(nm) Then _byName(nm) = id
                Next
                ' names of the right-click menu versions ("Edit in Separate Window") lead to the same command
                Dim extra As New List(Of String)
                For Each id In ids
                    For Each v In MenuVariants
                        Dim nm = RawName(id & v)
                        If nm <> "" AndAlso Not _byName.ContainsKey(nm) Then
                            _byName(nm) = id
                            extra.Add("'" & nm & "' = " & id)
                        End If
                    Next
                Next
                Log("Alibre shortcuts: " & _byName.Count & " command names; right-click menu names: " & String.Join(", ", extra.Take(40)))
            End If
            Dim r As String = Nothing
            Return If(_byName.TryGetValue(name.Replace("&", "").Trim().TrimEnd("."c, "…"c).Trim(), r), r, "")
        End Function

        ''' <summary>The shortcut-table id for a menu item: by its internal name (Tag), else by the name shown -
        ''' a right-click menu item like "Edit Part/Subassembly" has no internal name.</summary>
        Public Function Resolve(tag As String, name As String) As String
            Dim id = TableId(tag)
            If id = "" Then id = IdByName(name)
            If id = "" Then id = IdByName(tag)
            Return id
        End Function

        ''' <summary>Give a command a shortcut in every editor that knows it - the same calls as Alibre's Keyboard
        ''' Shortcuts page on OK. Never overwrites: an editor where the command already has keys is left alone.</summary>
        Public Function Assign(commandId As String, k As Keys, Optional saveNow As Boolean = True) As Integer
            Dim profile = UserProfile()
            If profile Is Nothing Then Return 0
            Dim n = 0
            For Each ed In EditorsFor(commandId)
                Dim tbl = Table(profile, ed)
                If tbl Is Nothing OrElse KeysIn(tbl, commandId) <> Keys.None Then Continue For
                If InUse(k, {ed}) Then                  ' taken by another command in this editor - never two on one key
                    Log("Alibre shortcuts: " & KeyStroke.FromKeys(k) & " is used in " & ed & " - not given to " & commandId & " there")
                    Continue For
                End If
                Dim copy = tbl.Clone()
                copy.setValue(commandId, CInt(k))
                profile.setValue(ed & "\SHORTCUTS", CObj(copy))
                n += 1
            Next
            If n > 0 AndAlso saveNow Then Save()
            Return n
        End Function

        ' what the add-on gave, so it can take exactly that back: command id <TAB> keys
        Private ReadOnly Property GivenFile As String
            Get
                Return Path.Combine(Settings.Folder, "alibre-shortcuts.txt")
            End Get
        End Property

        ''' <summary>The shortcuts the add-on has given (command id -> keys), as saved.</summary>
        Public Function Given() As Dictionary(Of String, Keys)
            Dim result As New Dictionary(Of String, Keys)(StringComparer.OrdinalIgnoreCase)
            Try
                If File.Exists(GivenFile) Then
                    For Each line In File.ReadAllLines(GivenFile)
                        Dim p = line.Split(ControlChars.Tab)
                        Dim n As Integer
                        If p.Length = 2 AndAlso Integer.TryParse(p(1), n) Then result(p(0)) = CType(n, Keys)
                    Next
                End If
            Catch
            End Try
            Return result
        End Function

        Private Sub SaveGiven(given As Dictionary(Of String, Keys))
            Try
                Directory.CreateDirectory(Settings.Folder)
                File.WriteAllLines(GivenFile, given.Select(Function(kv) kv.Key & ControlChars.Tab & CInt(kv.Value)))
            Catch ex As Exception
                Log("Alibre shortcuts: could not save the list of given shortcuts: " & ex.Message)
            End Try
        End Sub

        ''' <summary>Remember a shortcut the add-on gave.</summary>
        Public Sub RememberGiven(commandId As String, k As Keys)
            Dim g = Given()
            g(commandId) = k
            SaveGiven(g)
        End Sub

        ''' <summary>Take back the shortcuts the add-on gave - only where they are still the same keys (one the user
        ''' changed in Alibre since is left alone). Returns how many commands lost theirs.</summary>
        Public Function RemoveGiven() As Integer
            Return RemoveGiven(Nothing)
        End Function

        ''' <summary>As RemoveGiven(), for these commands only (Nothing = all the add-on gave).</summary>
        Public Function RemoveGiven(only As ICollection(Of String)) As Integer
            Dim profile = UserProfile()
            If profile Is Nothing Then Return 0
            Dim g = Given()
            Dim removed = 0
            For Each kv In g.ToList()
                If only IsNot Nothing AndAlso Not only.Contains(kv.Key) Then Continue For
                Dim any = False
                For Each ed In EditorsFor(kv.Key)
                    Dim tbl = Table(profile, ed)
                    If tbl Is Nothing OrElse KeysIn(tbl, kv.Key) <> kv.Value Then Continue For
                    Dim copy = tbl.Clone()
                    copy.setValue(kv.Key, 0)
                    profile.setValue(ed & "\SHORTCUTS", CObj(copy))
                    any = True
                Next
                If any Then removed += 1
                Log("Alibre shortcuts: removed " & KeyStroke.FromKeys(kv.Value) & " from " & kv.Key & If(any, "", " (not there any more, or changed by you - left alone)"))
                g.Remove(kv.Key)
            Next
            SaveGiven(g)
            If removed > 0 Then Save()
            Return removed
        End Function

        ''' <summary>Write Alibre's profile now, as its Options window does on OK.</summary>
        Public Sub Save()
            Try
                ClientContext().saveUserProfile()
            Catch ex As Exception
                Log("Alibre shortcuts: could not save Alibre's profile now (" & ex.Message & ") - Alibre saves it when it closes")
            End Try
        End Sub

        ''' <summary>Every command Alibre lets you give a shortcut, in any editor (its own lists).</summary>
        Public Function AllCommandIds() As HashSet(Of String)
            Dim result As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)
            For Each kv In Maps()
                result.UnionWith(kv.Value)
            Next
            Return result
        End Function

        ''' <summary>Combinations the add-on hands out, in this order (each only when free): Ctrl+Alt+Shift + letter,
        ''' digit, F1-F12 - 48, rarely used by Windows or other programs. Not Alt+Shift: it can switch the keyboard
        ''' language in Windows (Henrik 2026-12-19).</summary>
        Public Iterator Function Pool() As IEnumerable(Of Keys)
            Dim mods = Keys.Control Or Keys.Alt Or Keys.Shift
            Dim all As New List(Of Keys)
            For c = AscW("A"c) To AscW("Z"c)
                all.Add(mods Or CType(c, Keys))
            Next
            For c = AscW("0"c) To AscW("9"c)
                all.Add(mods Or CType(c, Keys))
            Next
            For n = 0 To 11
                all.Add(mods Or CType(CInt(Keys.F1) + n, Keys))
            Next
            For Each k In all
                If Not TakenByWindows(k) Then Yield k
            Next
        End Function

        <Runtime.InteropServices.DllImport("user32.dll", SetLastError:=True)>
        Private Function RegisterHotKey(hWnd As IntPtr, id As Integer, fsModifiers As UInteger, vk As UInteger) As Boolean
        End Function
        <Runtime.InteropServices.DllImport("user32.dll", SetLastError:=True)>
        Private Function UnregisterHotKey(hWnd As IntPtr, id As Integer) As Boolean
        End Function

        Private ReadOnly _windowsTaken As New Dictionary(Of Keys, Boolean)

        ''' <summary>Has Windows or another program reserved this combination for itself (a global hotkey: the
        ''' graphics driver, a screenshot tool ...)? It would get the keys before Alibre. Found by reserving it for a
        ''' moment: if Windows refuses, someone else has it; if not, it is let go at once (Henrik 2026-12-19).</summary>
        Public Function TakenByWindows(k As Keys) As Boolean
            Dim r As Boolean
            If _windowsTaken.TryGetValue(k, r) Then Return r
            Dim m As UInteger = &H4000UI                ' MOD_NOREPEAT
            If (k And Keys.Alt) = Keys.Alt Then m = m Or 1UI
            If (k And Keys.Control) = Keys.Control Then m = m Or 2UI
            If (k And Keys.Shift) = Keys.Shift Then m = m Or 4UI
            Dim vk = CUInt(k And Keys.KeyCode)
            Const id = &HBEEF
            Try
                If RegisterHotKey(IntPtr.Zero, id, m, vk) Then
                    UnregisterHotKey(IntPtr.Zero, id)
                    r = False
                Else
                    r = (Runtime.InteropServices.Marshal.GetLastWin32Error() = 1409)   ' ERROR_HOTKEY_ALREADY_REGISTERED
                    If r Then Log("Alibre shortcuts: " & KeyStroke.FromKeys(k) & " is taken by Windows or another program - not used")
                End If
            Catch
                r = False
            End Try
            _windowsTaken(k) = r
            Return r
        End Function

        ''' <summary>Commands that can have a shortcut but are no use on a SpaceMouse key - not offered.</summary>
        Public ReadOnly NotOffered As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase) From {
            "Customize Toolbars", "Continue Previously Created PDF", "About Alibre Design", "Alibre Forum", "Close Window",
            "Exit", "Help", "Help Topics", "Check for Updates", "Customize Ribbon"}

        ''' <summary>Shortcuts the add-on gave that Alibre no longer has - after an Alibre update (a new profile), or
        ''' taken away by hand in Alibre's Keyboard Shortcuts.</summary>
        Public Function MissingGiven() As Dictionary(Of String, Keys)
            Dim result As New Dictionary(Of String, Keys)(StringComparer.OrdinalIgnoreCase)
            If Not Available() Then Return result
            For Each kv In Given()
                If EditorsFor(kv.Key).Count = 0 Then Continue For       ' Alibre doesn't know the command (any more)
                If Lookup(kv.Key) = "" Then result(kv.Key) = kv.Value
            Next
            Return result
        End Function

        ''' <summary>Give them back - the same keys when still free, else the next free one. Returns how many.</summary>
        Public Function Restore(missing As Dictionary(Of String, Keys)) As Integer
            Dim n = 0
            Dim used As New HashSet(Of Keys)
            For Each kv In missing
                Dim k = kv.Value
                Dim eds = EditorsFor(kv.Key)
                If InUse(k, eds) OrElse used.Contains(k) Then
                    k = Pool().FirstOrDefault(Function(x) Not InUse(x, eds) AndAlso Not used.Contains(x))
                    If k = Keys.None Then Continue For
                End If
                If Assign(kv.Key, k, False) > 0 Then
                    RememberGiven(kv.Key, k)
                    used.Add(k)
                    n += 1
                    Log("Alibre shortcuts: gave " & KeyStroke.FromKeys(k) & " back to " & kv.Key)
                End If
            Next
            If n > 0 Then Save()
            Return n
        End Function

        ''' <summary>Stop remembering these - the user doesn't want them back.</summary>
        Public Sub Forget(ids As IEnumerable(Of String))
            Dim g = Given()
            For Each id In ids.ToList()
                g.Remove(id)
            Next
            SaveGiven(g)
        End Sub

    End Module

End Namespace
