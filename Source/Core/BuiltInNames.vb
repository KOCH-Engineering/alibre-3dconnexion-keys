' KOCH 3Dconnexion Keys - the built-in functions take the names of the user's Alibre
' (c) 2026 KOCH Engineering (Henrik J. Koch, Denmark) - MIT License
'
' The built-in functions (Boss Extrude, Fillet, Undo ... on the keys and radial menu from the start) come with
' English names. In a German, French ... Alibre the commands from the ribbon have that language's names, so the
' display mixed the two (noticed in a German review, 2026-12-21). When Alibre is not English, a built-in function
' that still has its English name gets the name of the same command on the user's ribbon. A name the user gave is
' kept. The command is found by its Alibre command id, or else by the keyboard shortcut both have.
'
' Each built-in function is also tied to its Alibre command from the start, so the command list shows it once:
' before, a German Alibre listed both "Undo" (built-in) and "Rückgängig" (from the ribbon) - the two were only tied
' together through the keyboard shortcut, and that did not always match (German review, 2026-12-21).

Imports System.Collections.Generic
Imports System.Linq

Namespace Koch3DconnexionKeys

    Friend Module BuiltInNames

        ' the English names the built-in functions are shipped with (defaults\settings.xml)
        Private ReadOnly English As New Dictionary(Of String, String)(StringComparer.OrdinalIgnoreCase) From {
            {"f_boss_extrude", "Boss Extrude"}, {"f_cut_extrude", "Cut Extrude"}, {"f_fillet", "Fillet"},
            {"f_chamfer", "Chamfer"}, {"f_regenerate", "Regenerate All"}, {"f_toggle_refs", "Toggle References"},
            {"f_new_part", "New Part"}, {"f_undo", "Undo"}, {"f_redo", "Redo"}, {"f_select_all", "Select All"},
            {"f_save", "Save"}, {"f_copy", "Copy"}, {"f_paste", "Paste"}, {"f_delete", "Delete"},
            {"f_show_ref_geometry", "Show Reference Geometry"}}

        ' Alibre's command id for each built-in function (as Alibre Design 29 has them)
        Private ReadOnly CommandOf As New Dictionary(Of String, String)(StringComparer.OrdinalIgnoreCase) From {
            {"f_boss_extrude", "BOSS_EXTRUDE"}, {"f_cut_extrude", "CUT_EXTRUDE"}, {"f_fillet", "FILLET_EDGE"},
            {"f_chamfer", "CHAMFER_EDGE"}, {"f_toggle_refs", "TOGGLE_ALLREFS"}, {"f_undo", "UNDO"}, {"f_redo", "REDO"},
            {"f_select_all", "SELECTALL"}, {"f_save", "SAVE_DESIGN"}, {"f_copy", "COPY"}, {"f_paste", "PASTE"},
            {"f_edit_separate", "EDIT_PARTS_SUBASSEM"}}

        ''' <summary>Ties built-in functions without an Alibre command to theirs, when this Alibre has it. Returns how many.</summary>
        Public Function TieToAlibre(settings As Settings, found As List(Of FoundCommand)) As Integer
            If found Is Nothing OrElse found.Count = 0 Then Return 0
            Dim ids As New HashSet(Of String)(found.Where(Function(c) c.Id <> "").Select(Function(c) c.Id), StringComparer.OrdinalIgnoreCase)
            Dim n = 0
            For Each f In settings.Functions
                Dim cmd As String = Nothing
                If String.IsNullOrWhiteSpace(f.Command) AndAlso CommandOf.TryGetValue(f.Id, cmd) AndAlso ids.Contains(cmd) Then
                    f.Command = cmd
                    n += 1
                End If
            Next
            Return n
        End Function

        ''' <summary>One entry per Alibre command and name: a copy of a built-in function made from the ribbon with the same
        ''' name (alibre_UNDO next to the built-in Undo) is folded into the built-in one - its keys point to it, and it gets
        ''' the ribbon's icon. Henrik's list showed Undo and Select All twice (2026-12-22). Returns how many were folded in.</summary>
        Public Function MergeCopies(settings As Settings) As Integer
            Dim n = 0
            For Each kept In settings.Functions.Where(Function(f) CommandOf.ContainsKey(f.Id) AndAlso Not String.IsNullOrWhiteSpace(f.Command)).ToList()
                ' only a copy with the same name: one under another name ("Extrude" next to "Boss Extrude") is a choice the
                ' user can see and tell apart - folding it in would change the name on their keys (Henrik 2026-12-22)
                Dim copies = settings.Functions.Where(Function(f) f IsNot kept AndAlso f.Id.StartsWith("alibre_", StringComparison.OrdinalIgnoreCase) AndAlso
                                                          String.Equals(f.Command, kept.Command, StringComparison.OrdinalIgnoreCase) AndAlso
                                                          String.Equals(f.Name.Trim(), kept.Name.Trim(), StringComparison.OrdinalIgnoreCase)).ToList()
                For Each c In copies
                    ' Alibre's own icon (sharp, from the ribbon) is better than the add-on's old drawing of it
                    If Not String.IsNullOrWhiteSpace(c.Icon) Then kept.Icon = c.Icon
                    For Each ids In settings.Layouts.Values
                        For i = 0 To ids.Length - 1
                            If String.Equals(ids(i), c.Id, StringComparison.OrdinalIgnoreCase) Then ids(i) = kept.Id
                        Next
                    Next
                    settings.Functions.Remove(c)
                    n += 1
                Next
            Next
            Return n
        End Function

        ''' <summary>The built-in function for an Alibre command, if there is one (so no copy of it is made).</summary>
        Public Function BuiltInFor(settings As Settings, command As String) As KeyFunction
            Return settings.Functions.FirstOrDefault(Function(f) CommandOf.ContainsKey(f.Id) AndAlso String.Equals(f.Command, command, StringComparison.OrdinalIgnoreCase))
        End Function

        ''' <summary>Functions taken from Alibre's ribbon keep the ribbon's current name ("Sketch Fillet" -> "Fillet").
        ''' Done here on the add-on's own settings and saved - before, only the 3Dconnexion keys window did it, on its
        ''' copy, so after Close without saving the same rename came again every time (2026-12-22). Returns how many.</summary>
        Public Function SyncRibbonNames(settings As Settings, found As List(Of FoundCommand)) As Integer
            If found Is Nothing Then Return 0
            Dim byCommand As New Dictionary(Of String, KeyFunction)(StringComparer.OrdinalIgnoreCase)
            For Each f In settings.Functions
                If Not String.IsNullOrWhiteSpace(f.Command) AndAlso Not byCommand.ContainsKey(f.Command) Then byCommand(f.Command) = f
            Next
            Dim n = 0
            For Each c In found
                Dim mine As KeyFunction = Nothing
                If c.Id <> "" AndAlso c.Page <> "" AndAlso c.Caption <> "" AndAlso byCommand.TryGetValue(c.Id, mine) AndAlso
                   mine.Id.StartsWith("alibre_", StringComparison.OrdinalIgnoreCase) AndAlso mine.Name <> c.Caption Then
                    mine.Name = c.Caption
                    n += 1
                End If
            Next
            Return n
        End Function

        ' The probe looks only at the commands the built-in functions use. A German Alibre 29 leaves some sketch
        ' commands in English on its ribbon (Chamfer = SKETCH_CHAMFER, Fillet = SKETCH_FILLET, Mirror = MIRROR_SKETCH),
        ' so "any English caption anywhere" took a German Alibre for an English one (seen 2026-12-22).
        Private ReadOnly EnglishCaption As New Dictionary(Of String, String)(StringComparer.OrdinalIgnoreCase) From {
            {"UNDO", "Undo"}, {"REDO", "Redo"}, {"COPY", "Copy"}, {"PASTE", "Paste"}, {"SELECTALL", "Select All"},
            {"FILLET_EDGE", "Fillet|Fillet Edge"}, {"CHAMFER_EDGE", "Chamfer|Chamfer Edge"}, {"SAVE_DESIGN", "Save"},
            {"BOSS_EXTRUDE", "Extrude|Extrude Boss|Boss Extrude"}, {"CUT_EXTRUDE", "Extrude|Extrude Cut|Cut Extrude"}}

        ''' <summary>English names among the built-in functions' commands, as "Name=ID", and how many commands were looked at.</summary>
        Private Function EnglishHits(found As IEnumerable(Of FoundCommand), ByRef looked As Integer) As List(Of String)
            Dim ids As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)
            Dim hits As New List(Of String)
            Dim hitIds As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)
            For Each c In found
                Dim eng As String = Nothing
                If c.Id = "" OrElse c.Caption = "" OrElse Not EnglishCaption.TryGetValue(c.Id, eng) Then Continue For
                ids.Add(c.Id)
                ' one per command - Alibre has some ids in two spellings (Copy and COPY)
                If eng.Split("|"c).Contains(c.Caption.Trim(), StringComparer.Ordinal) AndAlso hitIds.Add(c.Id) Then hits.Add(c.Caption & "=" & c.Id.ToUpperInvariant())
            Next
            looked = ids.Count
            Return hits
        End Function

        ''' <summary>Alibre's own language setting (Tools - Options - General - Select Language), as Alibre keeps it:
        ''' a three-letter code such as "enu" (English), "deu" (German), "fra" (French). Read with Alibre's own
        ''' com.alibre.executive.locale.Localizer.getPreferredLocale(), which reads
        ''' HKCU\Software\Alibre, Inc.\Alibre Design\&lt;version&gt;\PreferredLocale. "" when it cannot be read.
        ''' Windows' own language is not used: a Danish Windows can run an English Alibre.</summary>
        Public Function AlibreLanguage() As String
            Try
                For Each a In AppDomain.CurrentDomain.GetAssemblies()
                    Dim t = a.GetType("com.alibre.executive.locale.Localizer", False)
                    If t Is Nothing Then Continue For
                    Dim m = t.GetMethod("getPreferredLocale", Reflection.BindingFlags.Public Or Reflection.BindingFlags.Static)
                    If m Is Nothing Then Return ""
                    Return If(TryCast(m.Invoke(Nothing, Nothing), String), "").Trim().ToLowerInvariant()
                Next
            Catch
            End Try
            Return ""
        End Function

        ''' <summary>Why the last Localize changed nothing (for the log - a German Alibre showed no names, 2026-12-22).</summary>
        Public Property LastWhy As String = ""

        ''' <summary>Renames built-in functions to the ribbon's names in a non-English Alibre. Returns how many.
        ''' English or not is Alibre's own language setting. Only if that cannot be read, the ribbon decides: English
        ''' when at least half of the built-in functions' commands have their English name there. language: for the
        ''' test (tests/BuiltInNames); Nothing = ask Alibre.</summary>
        Public Function Localize(settings As Settings, found As List(Of FoundCommand), Optional language As String = Nothing) As Integer
            LastWhy = ""
            If found Is Nothing OrElse found.Count < 50 Then LastWhy = "too few commands (" & If(found Is Nothing, 0, found.Count) & ")" : Return 0
            If language Is Nothing Then language = AlibreLanguage()
            If language <> "" Then
                If language.StartsWith("en", StringComparison.OrdinalIgnoreCase) Then LastWhy = "Alibre is English (Alibre's language setting: " & language & ")" : Return 0
            Else
                Dim looked = 0
                Dim hits = EnglishHits(found, looked)
                If looked = 0 OrElse hits.Count * 2 >= looked Then LastWhy = "Alibre looks English (language setting not readable; " & hits.Count & " of " & looked & " built-in commands English on the ribbon)" : Return 0
            End If
            ' a real caption - never the command id itself
            Dim named = found.Where(Function(c) c.Id <> "" AndAlso c.Caption <> "" AndAlso Not String.Equals(c.Caption, c.Id, StringComparison.OrdinalIgnoreCase)).ToList()
            Dim byId = named.GroupBy(Function(c) c.Id, StringComparer.OrdinalIgnoreCase).ToDictionary(Function(g) g.Key, Function(g) g.First(), StringComparer.OrdinalIgnoreCase)
            Dim byKeys = named.Where(Function(c) c.Shortcut <> "" AndAlso c.Caption <> "").GroupBy(Function(c) c.Shortcut.Trim(), StringComparer.OrdinalIgnoreCase).ToDictionary(Function(g) g.Key, Function(g) g.First(), StringComparer.OrdinalIgnoreCase)
            Dim n = 0
            Dim notes As New List(Of String)
            For Each f In settings.Functions
                Dim eng As String = Nothing
                If Not English.TryGetValue(f.Id, eng) Then Continue For
                If f.Name <> eng Then notes.Add(f.Id & ": named '" & f.Name & "'") : Continue For   ' renamed by the user
                Dim c As FoundCommand = Nothing
                If Not (f.Command <> "" AndAlso byId.TryGetValue(f.Command, c)) Then
                    If String.IsNullOrWhiteSpace(f.Shortcut) OrElse Not byKeys.TryGetValue(f.Shortcut.Trim(), c) Then
                        notes.Add(f.Id & ": command '" & f.Command & "' / keys '" & f.Shortcut & "' not on the ribbon")
                        Continue For
                    End If
                End If
                If c.Caption = f.Name Then notes.Add(f.Id & ": ribbon says '" & c.Caption & "' too") : Continue For
                f.Name = c.Caption
                If f.Command = "" Then f.Command = c.Id
                n += 1
            Next
            If n = 0 Then LastWhy = "Alibre language '" & language & "', but nothing matched: " & String.Join("; ", notes.Take(12))
            Return n
        End Function

    End Module

End Namespace
