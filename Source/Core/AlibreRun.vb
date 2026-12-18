' AlibreCommands, part 2: finding a command in the open window and clicking it like the user does.
' The rule: do what the user would do with the mouse - the button on Alibre's ribbon NOW, in the window in front.

Option Strict Off
Imports System.Collections
Imports System.Collections.Generic
Imports System.Drawing
Imports System.Linq
Imports System.Reflection
Imports System.Windows.Forms

Namespace Koch3DconnexionKeys

    Partial Public Module AlibreCommands
        Private ReadOnly _itemsByForm As New Dictionary(Of Form, Tuple(Of Dictionary(Of String, Object), Dictionary(Of String, Object), Dictionary(Of String, Object)))

        ''' <summary>The ribbon item of this window for a command: by its name, else its caption, else its shortcut.</summary>
        Public Function FindItem(form As Form, command As String, caption As String, shortcut As String) As Object
            For Each dead In _itemsByForm.Keys.Where(Function(f) f.IsDisposed).ToList()
                _itemsByForm.Remove(dead)
            Next
            EnsureFresh(form)
            Dim maps As Tuple(Of Dictionary(Of String, Object), Dictionary(Of String, Object), Dictionary(Of String, Object)) = Nothing
            If Not _itemsByForm.TryGetValue(form, maps) Then
                maps = Tuple.Create(New Dictionary(Of String, Object)(StringComparer.OrdinalIgnoreCase),
                                    New Dictionary(Of String, Object)(StringComparer.OrdinalIgnoreCase),
                                    New Dictionary(Of String, Object)(StringComparer.OrdinalIgnoreCase))
                Dim ribbons As New List(Of Object)
                FindRibbons(form, ribbons, 0)
                For Each r In ribbons
                    RememberPlaces(r)
                Next
                Dim alts As New Dictionary(Of String, List(Of Object))(StringComparer.OrdinalIgnoreCase)
                _altsByForm(form) = alts
                For Each r In ribbons
                    Try
                        For Each it In r.Items
                            Try
                                Dim tn = it.GetType().FullName
                                If Not (tn.Contains("BarButtonItem") OrElse tn.Contains("BarLargeButtonItem") OrElse tn.Contains("BarCheckItem")) Then Continue For
                                Dim name As String = ""
                                Try
                                    If TypeOf it.Tag Is String Then name = CStr(it.Tag)
                                Catch
                                End Try
                                If String.IsNullOrEmpty(name) Then name = CStr(it.Name)
                                If Not String.IsNullOrEmpty(name) AndAlso Not maps.Item1.ContainsKey(name) Then maps.Item1(name) = it
                                Dim cap = TipTitle(it)
                                If cap = "" Then cap = CStr(it.Caption)
                                If Not String.IsNullOrEmpty(cap) Then
                                    cap = cap.Replace("&", "").Trim().TrimEnd("."c, "…"c).Trim()
                                    If Not maps.Item2.ContainsKey(cap) Then maps.Item2(cap) = it
                                    _captionOf(it) = cap
                                    If Not alts.ContainsKey(cap) Then alts(cap) = New List(Of Object)
                                    alts(cap).Add(it)
                                    Dim nice = Contexts.Readable(cap)
                                    If nice <> cap AndAlso Not maps.Item2.ContainsKey(nice) Then maps.Item2(nice) = it
                                End If
                                Dim sc = ShortcutOf(it)
                                If sc = "" Then sc = ShortcutFromHint(it)
                                If sc <> "" AndAlso Not maps.Item3.ContainsKey(sc) Then maps.Item3(sc) = it
                            Catch
                            End Try
                        Next
                    Catch
                    End Try
                Next
                If maps.Item1.Count + maps.Item2.Count > 0 Then _itemsByForm(form) = maps
            End If
            Dim found As Object = Nothing
            If Not String.IsNullOrEmpty(command) AndAlso maps.Item1.TryGetValue(command, found) Then Return PreferShown(form, OnRibbon(form, found))
            If Not String.IsNullOrEmpty(caption) AndAlso maps.Item2.TryGetValue(caption.Trim(), found) Then Return PreferShown(form, OnRibbon(form, found))
            If Not String.IsNullOrEmpty(shortcut) AndAlso maps.Item3.TryGetValue(shortcut.Trim().ToUpperInvariant(), found) Then Return PreferShown(form, OnRibbon(form, found))
            Return Nothing
        End Function

        ' One window can hold the same command twice: editing a part inside its assembly ("Edit Here") keeps the
        ' assembly's "Activate 2D Sketch" (tab Features) next to the part's (tab Model). Take the one on a tab that is
        ' shown now - the one the user would click.
        Private Function PreferShown(form As Form, item As Object) As Object
            If item Is Nothing Then Return Nothing
            Dim shown = VisiblePages(form)
            If shown.Count = 0 OrElse OnShownTab(item, shown) Then Return item
            Dim tag = TryCast(Prop(item, "Tag"), String)
            Dim nm = CStr(If(Prop(item, "Name"), ""))
            For Each other In _places.Keys
                If other Is item Then Continue For
                Dim same = (Not String.IsNullOrEmpty(tag) AndAlso String.Equals(TryCast(Prop(other, "Tag"), String), tag, StringComparison.OrdinalIgnoreCase)) OrElse
                           (String.IsNullOrEmpty(tag) AndAlso nm <> "" AndAlso String.Equals(CStr(If(Prop(other, "Name"), "")), nm, StringComparison.OrdinalIgnoreCase))
                If same AndAlso OnShownTab(other, shown) Then Return other
            Next
            Return item
        End Function

        Private Function OnShownTab(item As Object, shown As List(Of String)) As Boolean
            Dim pl As List(Of Object()) = Nothing
            If Not _places.TryGetValue(item, pl) Then Return False
            Return pl.Any(Function(x) shown.Contains(CStr(If(Prop(x(0), "Text"), "")).Replace("&", "").Trim()))
        End Function

        ''' <summary>Is this item a button on one of the ribbon's tabs (not only in Alibre's hidden menus)?</summary>
        ''' <summary>Alibre's internal command name of a menu/ribbon item (its Tag), or "".</summary>
        Public Function TagOf(item As Object) As String
            Try
                Return If(TryCast(item.Tag, String), "")
            Catch
                Return ""
            End Try
        End Function

        Public Function IsOnRibbon(item As Object) As Boolean
            Return item IsNot Nothing AndAlso _places.ContainsKey(item)
        End Function

        Private ReadOnly _altsByForm As New Dictionary(Of Form, Dictionary(Of String, List(Of Object)))
        Private ReadOnly _captionOf As New Dictionary(Of Object, String)

        ' Alibre often has a command twice: the ribbon button and a hidden menu item (with the shortcut).
        ' Clicking the hidden one may do nothing or fail - use the ribbon button with the same caption.
        Private Function OnRibbon(form As Form, item As Object) As Object
            If item Is Nothing OrElse _places.ContainsKey(item) Then Return item
            Dim cap As String = Nothing
            Dim alts As Dictionary(Of String, List(Of Object)) = Nothing
            If _captionOf.TryGetValue(item, cap) AndAlso _altsByForm.TryGetValue(form, alts) Then
                Dim l As List(Of Object) = Nothing
                If alts.TryGetValue(cap, l) Then
                    Dim better = l.FirstOrDefault(Function(x) _places.ContainsKey(x))
                    If better IsNot Nothing Then Return better
                End If
            End If
            ' Same command under another name (hidden "Rectangle" = ribbon "Rectangle by Two Corners"):
            ' Alibre gives both the very same icon - use the ribbon button with that icon.
            Dim twin = IconTwin(form, item)
            If twin IsNot Nothing Then Return twin
            Return item
        End Function

        Private ReadOnly _iconKey As New Dictionary(Of Object, String)

        ' a fingerprint of the item's icon ("" if it has none)
        Private Function IconKey(it As Object) As String
            Dim k As String = Nothing
            If _iconKey.TryGetValue(it, k) Then Return k
            k = ""
            Try
                Using bmp = ImageOf(it)
                    If bmp IsNot Nothing Then
                        Using ms As New IO.MemoryStream()
                            bmp.Save(ms, Imaging.ImageFormat.Png)
                            Using md5 = Security.Cryptography.MD5.Create()
                                k = bmp.Width & "x" & bmp.Height & ":" & BitConverter.ToString(md5.ComputeHash(ms.ToArray()))
                            End Using
                        End Using
                    End If
                End Using
            Catch
            End Try
            _iconKey(it) = k
            Return k
        End Function

        ''' <summary>For a command only in Alibre's hidden menus: the ribbon button of this window with the same icon.</summary>
        Private Function IconTwin(form As Form, item As Object) As Object
            Dim key = IconKey(item)
            If key = "" Then Return Nothing
            Dim alts As Dictionary(Of String, List(Of Object)) = Nothing
            If Not _altsByForm.TryGetValue(form, alts) Then Return Nothing
            Dim best As Object = Nothing
            For Each it In alts.Values.SelectMany(Function(x) x).Distinct()
                If it Is item OrElse Not _places.ContainsKey(it) Then Continue For
                If IconKey(it) <> key Then Continue For
                ' a plain button beats the drop-down group holding it (e.g. filletBtn before filletGroup)
                Dim n = CStr(If(Prop(it, "Name"), ""))
                Dim isGroup = n.EndsWith("Group", StringComparison.OrdinalIgnoreCase) OrElse n.EndsWith("Flyout", StringComparison.OrdinalIgnoreCase)
                If best Is Nothing OrElse Not isGroup Then best = it
                If Not isGroup Then Exit For
            Next
            Return best
        End Function

        ''' <summary>The caption Alibre shows for a ribbon item (for the log).</summary>
        Public Function CaptionOf(item As Object) As String
            Dim c As String = Nothing
            If item IsNot Nothing AndAlso _captionOf.TryGetValue(item, c) Then Return c
            Return CStr(If(Prop(item, "Caption"), ""))
        End Function

        ' item -> the ribbon pages and groups it is shown in (checked when clicked: contextual pages come and go)
        Private ReadOnly _places As New Dictionary(Of Object, List(Of Object()))

        Private Sub RememberPlaces(ribbon As Object)
            Try
                For Each page In AllPages(ribbon)
                    For Each grp In page.Groups
                        For Each link In grp.ItemLinks
                            RememberPlace(page, grp, link, 0)
                        Next
                    Next
                Next
            Catch
            End Try
        End Sub

        ' a button and - inside flyouts and drop-down buttons (e.g. Extrude Boss under "Boss") - the buttons in it,
        ' each with its own link: clicking that link is what the user does
        Private Sub RememberPlace(page As Object, grp As Object, link As Object, depth As Integer)
            Dim it As Object = Nothing
            Try
                it = link.Item
            Catch
            End Try
            If it Is Nothing Then Return
            Dim l As List(Of Object()) = Nothing
            If Not _places.TryGetValue(it, l) Then
                l = New List(Of Object())
                _places(it) = l
            End If
            If l.Any(Function(x) x(2) Is link) Then Return
            l.Add(New Object() {page, grp, link})
            If depth >= 3 Then Return
            For Each holder In {it, Prop(it, "DropDownControl")}
                If holder Is Nothing Then Continue For
                Dim links = TryCast(Prop(holder, "ItemLinks"), IEnumerable)
                If links Is Nothing Then Continue For
                Try
                    For Each sub_ In links
                        RememberPlace(page, grp, sub_, depth + 1)
                    Next
                Catch
                End Try
            Next
        End Sub

        Private Function Prop(o As Object, name As String) As Object
            Try
                Return o.GetType().InvokeMember(name, BindingFlags.GetProperty Or BindingFlags.Public Or BindingFlags.Instance, Nothing, o, Nothing)
            Catch
                Return Nothing
            End Try
        End Function

        ' True unless the value is a False boolean (missing properties count as visible)
        Private Function NotFalse(v As Object) As Boolean
            Return Not (TypeOf v Is Boolean AndAlso Not CBool(v))
        End Function

        ''' <summary>Can the user click this item right now: enabled, not hidden, and on a page that is shown.</summary>
        Public Function Available(item As Object, ByRef why As String) As Boolean
            Dim info As New List(Of String)
            Dim ok = True
            Dim en = Prop(item, "Enabled")
            info.Add("Enabled=" & If(en, "?").ToString())
            If Not NotFalse(en) Then ok = False
            Dim vis = Prop(item, "Visibility")
            info.Add("Visibility=" & If(vis, "?").ToString())
            If vis IsNot Nothing AndAlso vis.ToString() = "Never" Then ok = False
            Dim l As List(Of Object()) = Nothing
            If _places.TryGetValue(item, l) AndAlso l.Count > 0 Then
                Dim shown = False
                For Each pl In l
                    Dim page = pl(0), grp = pl(1), link = pl(2)
                    Dim pv = Prop(page, "Visible"), gv = Prop(grp, "Visible"), lv = Prop(link, "Visible")
                    Dim cat = Prop(page, "Category")
                    Dim cv As Object = If(cat Is Nothing, Nothing, Prop(cat, "Visible"))
                    info.Add("page '" & CStr(If(Prop(page, "Text"), "")) & "' visible=" & If(pv, "?").ToString() &
                             If(cat Is Nothing, "", " category visible=" & If(cv, "?").ToString()) &
                             " group=" & If(gv, "?").ToString() & " link=" & If(lv, "?").ToString())
                    If NotFalse(pv) AndAlso NotFalse(gv) AndAlso NotFalse(lv) AndAlso NotFalse(cv) Then shown = True
                Next
                If Not shown Then ok = False
            Else
                info.Add("not on a ribbon page")
            End If
            why = String.Join("; ", info)
            Return ok
        End Function

        ''' <summary>Names and captions of every ribbon command that can be clicked in this window right now.</summary>
        Public Function ClickableNow(form As Form) As List(Of String)
            Dim result As New List(Of String)
            If form Is Nothing Then Return result
            FindItem(form, "", "", "")       ' builds the maps for this window
            Dim maps As Tuple(Of Dictionary(Of String, Object), Dictionary(Of String, Object), Dictionary(Of String, Object)) = Nothing
            If Not _itemsByForm.TryGetValue(form, maps) Then Return result
            Dim ok As New Dictionary(Of Object, Boolean)
            Dim why As String = Nothing
            For Each m In {maps.Item1, maps.Item2}
                For Each kv In m
                    Dim yes As Boolean
                    If Not ok.TryGetValue(kv.Value, yes) Then
                        Try
                            yes = Available(kv.Value, why)
                        Catch
                            yes = False
                        End Try
                        ok(kv.Value) = yes
                    End If
                    If yes Then result.Add(kv.Key)
                Next
            Next
            Return result
        End Function
        ''' <summary>Clicks a ribbon item, like the user would. Through one of its links when it has one:
        ''' some of Alibre's commands expect to know which button was clicked and fail without it.</summary>
        Public Sub Click(item As Object)
            Dim links As New List(Of Object)
            Dim l As List(Of Object()) = Nothing
            If _places.TryGetValue(item, l) Then
                links.AddRange(l.Where(Function(pl) NotFalse(Prop(pl(0), "Visible"))).Select(Function(pl) pl(2)))
                links.AddRange(l.Select(Function(pl) pl(2)))
            End If
            ' only links on the ribbon: a link in one of Alibre's hidden menus does nothing when clicked
            For Each link In links.Where(Function(x) x IsNot Nothing).Distinct()
                Dim m = link.GetType().GetMethod("PerformClick", Type.EmptyTypes)
                If m Is Nothing Then Continue For
                m.Invoke(link, Nothing)
                Return
            Next
            ' not on the ribbon: Alibre's hidden menu item (may throw inside Alibre, e.g. Midline Constraint)
            Try
                item.PerformClick()
            Catch ex As Exception
                Throw New InvalidOperationException("Alibre could not run its hidden menu item '" & CaptionOf(item) & "'", ex)
            End Try
        End Sub
    End Module

End Namespace
