' AlibreCommands, part 3: is a sketch being edited? (one rule: Alibre's Exit Sketch button, CMD_EXIT_SKETCH_MODE)

Option Strict Off
Imports System.Collections
Imports System.Collections.Generic
Imports System.Drawing
Imports System.Linq
Imports System.Reflection
Imports System.Windows.Forms

Namespace Koch3DconnexionKeys

    Partial Public Module AlibreCommands

        ' Alibre's API does not tell reliably whether a sketch is being edited, but the sketch tools in the
        ' ribbon are only enabled while it is. True/False, or Nothing if this window has no such tool.
        Public Function SketchToolsEnabled(form As Form) As Boolean?
            If form Is Nothing Then Return Nothing
            ' One rule (measured 2026-12-06): Alibre's Exit Sketch button (Tag CMD_EXIT_SKETCH_MODE, the same in every
            ' language) is enabled exactly while a sketch is being edited - not in Part, not while a sketch is only
            ' selected. The tab and the Trim button below are only for an Alibre without that button.
            Dim tab = SketchTabShown(form) ' also reads the ribbon's buttons the first time
            Dim ex = TryCast(ExitSketchButton(form), EnabledProbe)
            If ex IsNot Nothing Then
                If ex.Enabled Then
                    _toolsOffSince = Date.MinValue
                    SketchReason = "Exit Sketch enabled"
                    _wasEditing = True
                    Return True
                End If
                ' a moment of a disabled button must not switch (1 s grace)
                If _toolsOffSince = Date.MinValue Then _toolsOffSince = Date.Now
                If (Date.Now - _toolsOffSince).TotalMilliseconds < 1000 AndAlso _wasEditing Then
                    SketchReason = "Exit Sketch disabled for a moment"
                    Return True
                End If
                _wasEditing = False
                SketchReason = "Exit Sketch disabled"
                Return False
            End If
            If _exitSketch.Count > 0 Then
                ' this Alibre has Exit Sketch buttons, just none in this window (yet): not editing a sketch here -
                ' never fall back to the old Trim guess, which stays on (a user in Germany, Edit Here)
                SketchReason = "no Exit Sketch button in this window"
                Return False
            End If
            SketchReason = "no Exit Sketch button at all - older guesses"
            If tab.HasValue Then Return tab
            For Each cap In {"Trim", "Extend", "Sketch Fillet"}
                Dim it = FindItem(form, "", cap, "")
                If it Is Nothing Then Continue For
                Dim en = Prop(it, "Enabled")
                If TypeOf en Is Boolean Then Return CBool(en)
            Next
            Return Nothing
        End Function

        Private ReadOnly _ribbonsOf As New Dictionary(Of Form, List(Of Object))

        Private ReadOnly _isSketchPage As New Dictionary(Of Object, Boolean)

        ' only for an Alibre without the Exit Sketch button: the tab by its English name
        Private Function IsSketchPage(page As Object) As Boolean
            Dim r As Boolean
            If _isSketchPage.TryGetValue(page, r) Then Return r
            r = CStr(If(Prop(page, "Text"), "")).IndexOf("Sketch", StringComparison.OrdinalIgnoreCase) >= 0
            _isSketchPage(page) = r
            Return r
        End Function

        ''' <summary>Why the last check said sketch or not (for the log).</summary>
        Public Property SketchReason As String = ""

        ' Alibre's "Exit Sketch" button (Tag CMD_EXIT_SKETCH_MODE, the same in every language): enabled only while a
        ' sketch is being edited, disabled while one is merely selected (the case where the 2D Sketch tab stays)
        Private _toolsOffSince As Date = Date.MinValue
        Private _wasEditing As Boolean
        Private _exitSketch As New List(Of Object)
        Private _exitSketchCount As Integer = -1
        ' one per open design window; returns a stand-in whose Enabled is True if any of them is enabled
        ' The Exit Sketch button(s) of THIS window only. With several Alibre windows open (an assembly and a part opened
        ' from it with "Edit in separate window" - a user in Germany), another window's enabled button must not count.
        Private Function ExitSketchButton(form As Form) As Object
            If _places.Count <> _exitSketchCount Then
                _exitSketchCount = _places.Count
                _exitSketch = _places.Keys.Where(Function(it) String.Equals(TryCast(Prop(it, "Tag"), String),
                                  "CMD_EXIT_SKETCH_MODE", StringComparison.OrdinalIgnoreCase)).ToList()
            End If
            Dim pages = PagesOf(form)
            Dim mine = _exitSketch.Where(Function(it) _places(it).Any(Function(pl) pages.Contains(pl(0)))).ToList()
            If mine.Count = 0 Then Return Nothing
            Return New EnabledProbe With {.Enabled = mine.Any(Function(it) NotFalse(Prop(it, "Enabled")))}
        End Function

        ' Sheet metal and weldment windows are part sessions to the API. Measured 2026-12-14: their ribbon has a tab of
        ' its own ("Sheet Metal" / "Weldments", Model hidden or absent). Tab names are translated (German Alibre), so
        ' the test is by Alibre's command names on a shown tab of this window - like Exit Sketch.
        Private ReadOnly SheetMetalTags As String() = {"CMD_SHEET_METAL_PARAMETERS", "CMD_INSERT_FLANGE", "CMD_UNBEND", "CMD_REBEND", "CMD_INSERT_CONTOUR_FLANGE",
                                                              "CMD_INSERT_LOFTED_FLANGE", "CMD_INSERT_SKETCH_BEND", "CMD_INSERT_CLOSED_CORNER",
                                                              "CMD_CORNER_ROUND", "CMD_CORNER_CHAMFER", "CMD_FORM_DIMPLE"}
        Private ReadOnly WeldmentTags As String() = {"CMD_WELDMENT_STRUCTURE", "CMD_WELDMENT_TRIM_EXTEND", "CMD_WELDMENT_CUTLIST_PROPERTIES"}
        Private _kindItems As List(Of Object)
        Private _kindCount As Integer = -1
        Public Property PartKindReason As String = ""

        ''' <summary>"SheetMetal", "Weldment" or "" (an ordinary part) for a part window. Call after SketchToolsEnabled
        ''' (which reads this window's ribbons).</summary>
        Public Function PartKind(form As Form) As String
            If _places.Count <> _kindCount OrElse _kindItems Is Nothing Then
                _kindCount = _places.Count
                _kindItems = _places.Keys.Where(Function(it)
                                                    Dim t = TryCast(Prop(it, "Tag"), String)
                                                    Return t IsNot Nothing AndAlso (SheetMetalTags.Contains(t) OrElse WeldmentTags.Contains(t))
                                                End Function).ToList()
            End If
            Dim pages = PagesOf(form)
            For Each it In _kindItems
                For Each pl In _places(it)
                    Dim page = pl(0)
                    If Not pages.Contains(page) OrElse Not NotFalse(Prop(page, "Visible")) Then Continue For
                    Dim cat = Prop(page, "Category")
                    If cat IsNot Nothing AndAlso Not NotFalse(Prop(cat, "Visible")) Then Continue For
                    Dim t = CStr(Prop(it, "Tag"))
                    PartKindReason = t & " on the '" & CStr(If(Prop(page, "Text"), "")) & "' tab"
                    Return If(SheetMetalTags.Contains(t), "SheetMetal", "Weldment")
                Next
            Next
            PartKindReason = ""
            Return ""
        End Function

        ''' <summary>The commands on this window's sheet metal or weldment tab, in ribbon order (the tab found by Alibre's
        ''' command names, so in any language). For a first layout of a new mode (Henrik 2026-12-15).</summary>
        ''' The tab starts with the groups every part has (Sketch, Edit: Undo, Copy ...) - with specificOnly, the list
        ''' has only the groups with the mode's own commands (measured 2026-12-15: Tab, Flange ... Unbend).
        Public Function TabCommands(form As Form, kind As String, Optional specificOnly As Boolean = False) As List(Of FoundCommand)
            Dim tags = If(kind = "SheetMetal", SheetMetalTags, WeldmentTags)
            Dim result As New List(Of FoundCommand)
            Dim seen As New HashSet(Of String)
            Dim ribbons As New List(Of Object)
            FindRibbons(form, ribbons, 0)
            For Each r In ribbons
                Try
                    For Each page In AllPages(r)
                        If Not NotFalse(Prop(page, "Visible")) Then Continue For
                        Dim found As New List(Of FoundCommand)
                        Dim others As New List(Of FoundCommand)
                        Dim mine = False
                        For Each grp In page.Groups
                            Dim groupStart = found.Count
                            Dim groupMine = False
                            For Each link In grp.ItemLinks
                                Dim it = link.Item
                                Dim tn = it.GetType().FullName
                                If Not (tn.Contains("BarButtonItem") OrElse tn.Contains("BarLargeButtonItem") OrElse tn.Contains("BarCheckItem")) Then Continue For
                                Dim tag = TryCast(Prop(it, "Tag"), String)
                                If String.IsNullOrEmpty(tag) OrElse Not IsCommandName(tag) Then Continue For
                                If tags.Contains(tag) Then mine = True : groupMine = True
                                If seen.Contains(tag) Then Continue For
                                seen.Add(tag)
                                Dim fc As New FoundCommand With {.Id = tag, .Caption = ShownName(CStr(it.Caption), TipTitle(it)),
                                                                 .Page = CStr(page.Text) & " / " & CStr(grp.Text), .Window = form.Text}
                                fc.Items.Add(it)
                                found.Add(fc)
                            Next
                            ' the groups with the mode's own commands first (Base Feature, Sheet Metal Tools, Bend / Weldments); the
                            ' groups after the first of them (Boss, Cut, Part Tools ...) only fill up; the general ones before (Sketch,
                            ' Edit) are left out - measured 2026-12-15, the weldment tab has just 5 own commands
                            If specificOnly AndAlso Not groupMine Then
                                If mine Then others.AddRange(found.GetRange(groupStart, found.Count - groupStart))
                                found.RemoveRange(groupStart, found.Count - groupStart)
                            End If
                        Next
                        If mine Then
                            result.AddRange(found)
                            result.AddRange(others)
                            Return result
                        End If
                    Next
                Catch
                End Try
            Next
            Return result
        End Function

        ' every ribbon tab of this window (its ribbons are read by SketchTabShown)
        Private Function PagesOf(form As Form) As HashSet(Of Object)
            Dim result As New HashSet(Of Object)
            Dim ribbons As List(Of Object) = Nothing
            If form Is Nothing OrElse Not _ribbonsOf.TryGetValue(form, ribbons) Then Return result
            For Each r In ribbons
                For Each pg In AllPages(r)
                    result.Add(pg)
                Next
            Next
            Return result
        End Function

        ''' <summary>For the log: the 2D Sketch tab and every Exit Sketch button with Enabled / Visibility / shown on the ribbon.</summary>
        Public Function SketchStateForLog(form As Form) As String
            Dim tab = SketchTabShownRaw(form)
            ExitSketchButton(form)
            Dim pages = PagesOf(form)
            Dim parts As New List(Of String)
            For Each it In _exitSketch
                Dim vis = CStr(If(Prop(it, "Visibility"), "?"))
                Dim en = CStr(If(Prop(it, "Enabled"), "?"))
                Dim shown = "no"
                Dim pl As List(Of Object()) = Nothing
                If _places.TryGetValue(it, pl) Then
                    shown = String.Join("+", pl.Select(Function(x) CStr(If(Prop(x(0), "Text"), "")) & If(NotFalse(Prop(x(0), "Visible")), "", "(hidden)") &
                                                         If(NotFalse(Prop(x(2), "Visible")), "", "[link hidden]")))
                End If
                Dim own = _places.ContainsKey(it) AndAlso _places(it).Any(Function(x) pages.Contains(x(0)))
                parts.Add(If(own, "this window", "other window") & ": Exit Sketch Enabled=" & en & " Visibility=" & vis & " on " & shown)
            Next
            Return "2D Sketch tab " & If(tab.HasValue, If(tab.Value, "shown", "hidden"), "not found") & "; " &
                   If(parts.Count = 0, "no Exit Sketch button", String.Join("; ", parts))
        End Function

        ' the tab alone, without the Exit Sketch rule
        Private Function SketchTabShownRaw(form As Form) As Boolean?
            Dim ribbons As List(Of Object) = Nothing
            If Not _ribbonsOf.TryGetValue(form, ribbons) Then Return Nothing
            Dim found As Boolean? = Nothing
            For Each r In ribbons
                For Each page In AllPages(r)
                    If Not IsSketchPage(page) Then Continue For
                    Dim cat = Prop(page, "Category")
                    If NotFalse(Prop(page, "Visible")) AndAlso (cat Is Nothing OrElse NotFalse(Prop(cat, "Visible"))) Then Return True
                    found = False
                Next
            Next
            Return found
        End Function

        Public Class EnabledProbe
            Public Property Enabled As Boolean
        End Class


        ' A window's ribbon can change while the window stays the same: "Edit Here" on a part in an assembly adds the
        ' part's tabs and buttons - new ones every time (a user in Germany: the 2nd Edit Here stayed in Sketch). When the
        ' number of tabs or buttons changes, read the window's ribbon again (places, buttons to click, Exit Sketch).
        Private ReadOnly _sigOf As New Dictionary(Of Form, String)

        Friend Sub EnsureFresh(form As Form, Optional ribbons As List(Of Object) = Nothing)
            If form Is Nothing Then Return
            ' look for the window's ribbons every time: the 2nd "Edit Here" gives the window a NEW ribbon, not just new buttons
            Dim current As New List(Of Object)
            Try
                FindRibbons(form, current, 0)
            Catch
            End Try
            Dim sig As New System.Text.StringBuilder()
            For Each r In current
                Try
                    sig.Append(Runtime.CompilerServices.RuntimeHelpers.GetHashCode(r)).Append(":")
                    sig.Append(AllPages(r).Count).Append("/").Append(CInt(r.Items.Count)).Append(";")
                Catch
                End Try
            Next
            Dim now = sig.ToString()
            Dim before As String = Nothing
            If _sigOf.TryGetValue(form, before) AndAlso before = now Then Return
            _sigOf(form) = now
            If before Is Nothing Then Return ' first look: everything is read anyway
            _ribbonsOf(form) = current
            For Each r In current
                RememberPlaces(r)
            Next
            _itemsByForm.Remove(form)
            _altsByForm.Remove(form)
            _exitSketchCount = -1
        End Sub

        ' True/False if the window has a sketch tab (shown or not), Nothing if it has none
        Private Function SketchTabShown(form As Form) As Boolean?
            Dim ribbons As List(Of Object) = Nothing
            If Not _ribbonsOf.TryGetValue(form, ribbons) Then
                For Each dead In _ribbonsOf.Keys.Where(Function(f) f.IsDisposed).ToList()
                    _ribbonsOf.Remove(dead)
                Next
                ribbons = New List(Of Object)
                Try
                    FindRibbons(form, ribbons, 0)
                Catch
                End Try
                For Each rb In ribbons
                    RememberPlaces(rb) ' needed to find the sketch tools inside drop-downs
                Next
                _ribbonsOf(form) = ribbons
            End If
            EnsureFresh(form)
            _ribbonsOf.TryGetValue(form, ribbons)
            Dim found As Boolean? = Nothing
            For Each r In ribbons
                For Each page In AllPages(r)
                    If Not IsSketchPage(page) Then Continue For
                    Dim cat = Prop(page, "Category")
                    Dim shown = NotFalse(Prop(page, "Visible")) AndAlso (cat Is Nothing OrElse NotFalse(Prop(cat, "Visible")))
                    If shown Then
                        SketchReason = "2D Sketch tab shown"
                        Return True
                    End If
                    SketchReason = "2D Sketch tab hidden"
                    found = False
                Next
            Next
            Return found
        End Function

    End Module

End Namespace
