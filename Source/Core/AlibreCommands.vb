' KOCH 3Dconnexion Keys - read Alibre's own commands (caption, shortcut, icon) from its ribbon at run time
' (c) 2026 KOCH Engineering - MIT License
'
' Alibre Design uses DevExpress ribbons. Every command is a BarItem with a caption, an optional
' ItemShortcut and an image (raster or SVG). The add-on runs inside Alibre, so it can look at the
' open windows and read them. Reflection is used, so no DevExpress reference is needed.

Option Strict Off

Imports System.Collections
Imports System.Collections.Generic
Imports System.Drawing
Imports System.Linq
Imports System.Reflection
Imports System.Windows.Forms

Namespace Koch3DconnexionKeys

    Public Class FoundCommand
        Public Property Id As String = ""
        Public Property Caption As String = ""
        Public Property Shortcut As String = ""
        Public Property Page As String = ""
        Public Property Window As String = ""
        ''' <summary>Ribbon items for this command; the icon is rendered only when first needed.</summary>
        Friend ReadOnly Items As New List(Of Object)
        Private _image As Bitmap
        Private _imageDone As Boolean

        Public Property Image As Bitmap
            Get
                If Not _imageDone Then
                    _imageDone = True
                    For Each it In Items
                        Try
                            _image = AlibreCommands.ImageOf(it)
                        Catch
                        End Try
                        If _image IsNot Nothing Then Exit For
                    Next
                End If
                Return _image
            End Get
            Set(value As Bitmap)
                _image = value
                _imageDone = True
            End Set
        End Property
    End Class

    Public Module AlibreCommands

        ''' <summary>Diagnostics from the last scan (written to the add-on log).</summary>
        Public LastReport As New List(Of String)

        Private _cache As List(Of FoundCommand)

        ''' <summary>Scan once and reuse it while Alibre runs (rescans until a design window has been seen).</summary>
        Public Function ScanCached() As List(Of FoundCommand)
            If _cache Is Nothing Then
                Dim sw = Diagnostics.Stopwatch.StartNew()
                Dim found = Scan()
                LastReport.Add("Scan took " & sw.ElapsedMilliseconds & " ms")
                If found.Count >= 500 Then _cache = found
                Return found
            End If
            LastReport.Clear()
            LastReport.Add("Using cached command list (" & _cache.Count & " commands)")
            Return _cache
        End Function

        Public Function Scan() As List(Of FoundCommand)
            LastReport.Clear()
            _imgDiag = 0
            _svgReady = False
            _svgFailLogged = False
            Dim result As New Dictionary(Of String, FoundCommand)
            Dim seen As New HashSet(Of Object)
            Dim forms As New List(Of Form)
            For Each f As Form In Application.OpenForms
                forms.Add(f)
            Next
            LastReport.Add("Open forms: " & forms.Count)
            For Each f In forms
                Dim ribbons As New List(Of Object)
                FindRibbons(f, ribbons, 0)
                LastReport.Add("  " & f.GetType().FullName & " '" & f.Text & "': " & ribbons.Count & " ribbon/bar managers")
                Dim fn = f.GetType().FullName
                If ribbons.Count = 0 AndAlso (fn.EndsWith("DesignEditor") OrElse fn.EndsWith("CommandCenter") OrElse fn.Contains("Editor")) Then
                    Dim budget = 120
                    DumpTree(f, 0, budget)
                    DumpFields(f)
                End If
                For Each r In ribbons
                    If seen.Contains(r) Then Continue For
                    seen.Add(r)
                    ReadItems(r, f.Text, result)
                Next
            Next
            LastReport.Add("Commands found: " & result.Count & ", with shortcut: " & result.Values.Where(Function(c) c.Shortcut <> "").Count() &
                           " (icons are rendered when shown)")
            ' the same command often exists twice (ribbon button and menu item "...") - keep one per caption,
            ' preferring the one with a shortcut; the others' ribbon items are kept as alternatives
            Dim merged As New List(Of FoundCommand)
            For Each grp In result.Values.GroupBy(Function(c) c.Caption, StringComparer.OrdinalIgnoreCase)
                Dim best = grp.OrderBy(Function(c) If(c.Shortcut = "", 1, 0)).First()
                For Each other In grp
                    If other IsNot best Then
                        For Each it In other.Items
                            If best.Items.Count < 6 Then best.Items.Add(it)
                        Next
                        If best.Page = "" Then best.Page = other.Page
                    End If
                Next
                merged.Add(best)
            Next
            LastReport.Add("Unique commands: " & merged.Count)
            Return merged.OrderBy(Function(c) c.Caption, StringComparer.CurrentCultureIgnoreCase).ToList()
        End Function

        ''' <summary>True if t is, or derives from, a DevExpress ribbon or bar manager.</summary>
        Private Function IsBarHost(t As Type) As Boolean
            While t IsNot Nothing
                Dim n = t.FullName
                If n IsNot Nothing AndAlso (n = "DevExpress.XtraBars.Ribbon.RibbonControl" OrElse n = "DevExpress.XtraBars.BarManager") Then Return True
                t = t.BaseType
            End While
            Return False
        End Function

        Private Function BaseChain(t As Type) As String
            Dim parts As New List(Of String)
            While t IsNot Nothing AndAlso parts.Count < 6
                parts.Add(t.FullName)
                t = t.BaseType
            End While
            Return String.Join(" < ", parts)
        End Function

        ' Ribbons are controls; BarManagers are components referenced from fields (of any control).
        Private Sub FindRibbons(c As Control, found As List(Of Object), depth As Integer)
            If depth > 30 Then Return
            If IsBarHost(c.GetType()) AndAlso Not found.Contains(c) Then found.Add(c)
            Dim t = c.GetType()
            While t IsNot Nothing AndAlso Not t.FullName.StartsWith("System.")
                For Each fi In t.GetFields(BindingFlags.Instance Or BindingFlags.NonPublic Or BindingFlags.Public Or BindingFlags.DeclaredOnly)
                    If fi.FieldType.IsValueType OrElse fi.FieldType Is GetType(String) Then Continue For
                    Try
                        Dim v = fi.GetValue(c)
                        If v IsNot Nothing AndAlso Not TypeOf v Is Control AndAlso IsBarHost(v.GetType()) AndAlso Not found.Contains(v) Then found.Add(v)
                    Catch
                    End Try
                Next
                t = t.BaseType
            End While
            For Each child As Control In c.Controls
                FindRibbons(child, found, depth + 1)
            Next
        End Sub

        ''' <summary>Writes the control tree of a window (types only) to the report, to see how Alibre builds it.</summary>
        Private Sub DumpTree(c As Control, depth As Integer, ByRef budget As Integer)
            If depth > 7 OrElse budget <= 0 Then Return
            budget -= 1
            LastReport.Add(New String(" "c, 4 + depth * 2) & BaseChain(c.GetType()) & If(String.IsNullOrEmpty(c.Name), "", " [" & c.Name & "]"))
            For Each child As Control In c.Controls
                DumpTree(child, depth + 1, budget)
            Next
        End Sub

        ''' <summary>Field names/types of a window that look like command, menu or ribbon holders.</summary>
        Private Sub DumpFields(o As Object)
            Dim t = o.GetType()
            While t IsNot Nothing AndAlso Not t.FullName.StartsWith("System.")
                For Each fi In t.GetFields(BindingFlags.Instance Or BindingFlags.NonPublic Or BindingFlags.Public Or BindingFlags.DeclaredOnly)
                    Dim ft = fi.FieldType.FullName
                    If ft Is Nothing Then Continue For
                    Dim l = (fi.Name & " " & ft).ToLowerInvariant()
                    If l.Contains("ribbon") OrElse l.Contains("bar") OrElse l.Contains("command") OrElse l.Contains("menu") OrElse l.Contains("shortcut") OrElse l.Contains("toolbar") OrElse l.Contains("action") Then
                        Dim v As Object = Nothing
                        Try
                            v = fi.GetValue(o)
                        Catch
                        End Try
                        LastReport.Add("    field " & t.Name & "." & fi.Name & " : " & ft & If(v Is Nothing, " = null", " = " & v.GetType().FullName))
                    End If
                Next
                t = t.BaseType
            End While
        End Sub

        Private Sub ReadItems(owner As Object, windowText As String, result As Dictionary(Of String, FoundCommand))
            Dim items As IEnumerable = Nothing
            Try
                items = owner.Items
            Catch ex As Exception
                LastReport.Add("    no Items on " & owner.GetType().FullName & ": " & ex.Message)
                Return
            End Try
            Dim pageOf = PageMap(owner)
            Dim n = 0
            For Each it In items
                n += 1
                Try
                    Dim tn = it.GetType().FullName
                    If Not (tn.Contains("BarButtonItem") OrElse tn.Contains("BarLargeButtonItem") OrElse tn.Contains("BarCheckItem")) Then Continue For
                    Dim caption = CStr(it.Caption)
                    Dim title = TipTitle(it)
                    If title <> "" Then caption = title
                    If String.IsNullOrWhiteSpace(caption) Then Continue For
                    caption = Contexts.Readable(caption.Replace("&", "").Trim().TrimEnd("."c, "…"c).Trim())
                    Dim name As String = ""
                    Try
                        If TypeOf it.Tag Is String Then name = CStr(it.Tag)
                    Catch
                    End Try
                    If String.IsNullOrEmpty(name) Then name = CStr(it.Name)
                    If String.IsNullOrEmpty(name) Then name = caption
                    Dim key = name & "|" & caption
                    Dim fc As FoundCommand = Nothing
                    If Not result.TryGetValue(key, fc) Then
                        fc = New FoundCommand With {.Id = name, .Caption = caption, .Window = windowText}
                        result(key) = fc
                    End If
                    If fc.Shortcut = "" Then fc.Shortcut = ShortcutOf(it)
                    If fc.Shortcut = "" Then fc.Shortcut = ShortcutFromHint(it)
                    If fc.Page = "" Then
                        Dim p As String = Nothing
                        If pageOf.TryGetValue(it, p) Then fc.Page = p
                    End If
                    If fc.Items.Count < 3 Then fc.Items.Add(it)
                Catch
                End Try
            Next
            LastReport.Add("    " & owner.GetType().Name & ": " & n & " items")
        End Sub

        ' item -> "Page / Group" for ribbons
        Private Function PageMap(owner As Object) As Dictionary(Of Object, String)
            Dim map As New Dictionary(Of Object, String)
            Try
                For Each page In AllPages(owner)
                    For Each grp In page.Groups
                        For Each link In grp.ItemLinks
                            AddToPageMap(map, link, CStr(page.Text) & " / " & CStr(grp.Text), 0)
                        Next
                    Next
                Next
            Catch
            End Try
            Return map
        End Function

        ' an item and - for flyouts and drop-down buttons - the items inside it get the page and group of the button
        Private Sub AddToPageMap(map As Dictionary(Of Object, String), link As Object, place As String, depth As Integer)
            Dim item As Object = Nothing
            Try
                item = link.Item
            Catch
            End Try
            If item Is Nothing OrElse map.ContainsKey(item) Then Return
            map(item) = place
            If depth >= 3 Then Return
            For Each holder In {item, Prop(item, "DropDownControl")}
                If holder Is Nothing Then Continue For
                Dim links = TryCast(Prop(holder, "ItemLinks"), IEnumerable)
                If links Is Nothing Then Continue For
                Try
                    For Each l In links
                        AddToPageMap(map, l, place, depth + 1)
                    Next
                Catch
                End Try
            Next
        End Sub

        ''' <summary>All tabs of a ribbon: the normal ones and those of contextual categories (e.g. "2D Sketch",
        ''' which ribbon.Pages does not include).</summary>
        Private Function AllPages(ribbon As Object) As List(Of Object)
            Dim result As New List(Of Object)
            Dim addFrom = Sub(pages As Object)
                              Dim e = TryCast(pages, IEnumerable)
                              If e Is Nothing Then Return
                              Try
                                  For Each p In e
                                      If p IsNot Nothing AndAlso Not result.Contains(p) Then result.Add(p)
                                  Next
                              Catch
                              End Try
                          End Sub
            addFrom(Prop(ribbon, "Pages"))
            Dim cats = TryCast(Prop(ribbon, "PageCategories"), IEnumerable)
            If cats IsNot Nothing Then
                Try
                    For Each c In cats
                        addFrom(Prop(c, "Pages"))
                    Next
                Catch
                End Try
            End If
            Return result
        End Function

        Private ReadOnly _hasRibbon As New Dictionary(Of Form, Boolean)

        ''' <summary>Does this window have a ribbon (a design window), or is it a dialog? Remembered per window.</summary>
        Public Function HasRibbon(form As Form) As Boolean
            If form Is Nothing Then Return False
            Dim yes As Boolean
            If _hasRibbon.TryGetValue(form, yes) Then Return yes
            For Each dead In _hasRibbon.Keys.Where(Function(f) f.IsDisposed).ToList()
                _hasRibbon.Remove(dead)
            Next
            Dim ribbons As New List(Of Object)
            Try
                FindRibbons(form, ribbons, 0)
            Catch
            End Try
            yes = ribbons.Any(Function(r) AllPages(r).Count > 0)
            _hasRibbon(form) = yes
            Return yes
        End Function

        ''' <summary>The ribbon tabs shown in this window right now, in ribbon order.</summary>
        Public Function VisiblePages(form As Form) As List(Of String)
            Dim result As New List(Of String)
            If form Is Nothing Then Return result
            Dim ribbons As New List(Of Object)
            FindRibbons(form, ribbons, 0)
            For Each r In ribbons
                Try
                    For Each page In AllPages(r)
                        Dim cat = Prop(page, "Category")
                        If Not NotFalse(Prop(page, "Visible")) Then Continue For
                        If cat IsNot Nothing AndAlso Not NotFalse(Prop(cat, "Visible")) Then Continue For
                        Dim t = CStr(If(Prop(page, "Text"), "")).Replace("&", "").Trim()
                        If t <> "" AndAlso Not result.Contains(t) Then result.Add(t)
                    Next
                Catch
                End Try
            Next
            Return result
        End Function

        ' First line of the screen tip, e.g. "Extrude Boss"
        Private Function TipTitle(it As Object) As String
            Try
                Dim tip = it.SuperTip
                If tip Is Nothing Then Return ""
                For Each t In tip.Items
                    Dim txt = CStr(t.Text)
                    If Not String.IsNullOrWhiteSpace(txt) Then
                        txt = txt.Trim()
                        If txt.Length <= 40 AndAlso Not txt.Contains(".") Then Return txt
                        Return ""
                    End If
                Next
            Catch
            End Try
            Return ""
        End Function

        Private Function ShortcutOf(it As Object) As String
            Try
                Dim sc = it.ItemShortcut
                If sc Is Nothing Then Return ""
                Dim k As Keys = CType(sc.Key, Keys)
                If k = Keys.None Then Return ""
                Return KeyStroke.FromKeys(k)
            Catch
                Return ""
            End Try
        End Function

        ' Alibre writes "(Ctrl+Alt+B)" at the end of the screen tip text
        Private Function ShortcutFromHint(it As Object) As String
            Dim texts As New List(Of String)
            Try
                texts.Add(CStr(it.Hint))
            Catch
            End Try
            Try
                Dim tip = it.SuperTip
                If tip IsNot Nothing Then
                    For Each t In tip.Items
                        Try
                            texts.Add(CStr(t.Text))
                        Catch
                        End Try
                    Next
                End If
            Catch
            End Try
            For Each t In texts
                If String.IsNullOrEmpty(t) Then Continue For
                Dim m = System.Text.RegularExpressions.Regex.Match(t, "\(((?:Ctrl|Alt|Shift)(?:\+(?:Ctrl|Alt|Shift))*\+[^\)\s]+|F\d{1,2})\)\s*$")
                If m.Success Then
                    Dim s = m.Groups(1).Value.ToUpperInvariant().Replace("DEL", "DELETE").Replace("DELETEETE", "DELETE")
                    Dim mods As List(Of String) = Nothing
                    Dim usage As Integer
                    If KeyStroke.Parse(s, mods, usage) Then Return s
                End If
            Next
            Return ""
        End Function

        Friend Function ImageOf(it As Object) As Bitmap
            ' 1) raster images
            For Each getter In New Func(Of Object)() {
                    Function() it.ImageOptions.LargeImage,
                    Function() it.ImageOptions.Image,
                    Function() it.LargeGlyph,
                    Function() it.Glyph}
                Try
                    Dim img = TryCast(getter(), Image)
                    If img IsNot Nothing Then Return New Bitmap(img)
                Catch
                End Try
            Next
            ' 2) image lists
            Try
                Dim idx As Integer = it.ImageOptions.LargeImageIndex
                If idx >= 0 Then
                    Dim img = ImageFromCollection(it.Manager.LargeImages, idx)
                    If img IsNot Nothing Then Return img
                End If
            Catch
            End Try
            Try
                Dim idx As Integer = it.ImageOptions.ImageIndex
                If idx >= 0 Then
                    Dim img = ImageFromCollection(it.Manager.Images, idx)
                    If img IsNot Nothing Then Return img
                End If
            Catch
            End Try
            ' 3) SVG images
            Try
                Dim svg = it.ImageOptions.SvgImage
                If svg IsNot Nothing Then Return RenderSvg(svg)
            Catch
            End Try
            Return Nothing
        End Function

        Private _imgDiag As Integer
        Private Sub DescribeImage(it As Object, caption As String)
            LastReport.Add("    image diag '" & caption & "' " & it.GetType().FullName)
            For Each pth In {"ImageOptions.Image", "ImageOptions.LargeImage", "ImageOptions.ImageIndex", "ImageOptions.LargeImageIndex",
                             "ImageOptions.SvgImage", "ImageOptions.ImageUri", "ImageOptions.Images", "ImageOptions.LargeImages",
                             "Glyph", "LargeGlyph", "ImageIndex", "LargeImageIndex", "Manager.Images", "Manager.LargeImages", "Tag"}
                Dim v As Object = it
                Try
                    For Each part In pth.Split("."c)
                        v = v.GetType().InvokeMember(part, BindingFlags.GetProperty Or BindingFlags.Public Or BindingFlags.Instance, Nothing, v, Nothing)
                        If v Is Nothing Then Exit For
                    Next
                    LastReport.Add("      " & pth & " = " & If(v Is Nothing, "null", v.GetType().FullName & " : " & v.ToString()))
                Catch ex As Exception
                    LastReport.Add("      " & pth & " ! " & ex.GetType().Name)
                End Try
            Next
            ' Alibre-specific properties on the item type
            For Each pi In it.GetType().GetProperties(BindingFlags.Instance Or BindingFlags.Public Or BindingFlags.NonPublic Or BindingFlags.DeclaredOnly)
                Try
                    Dim v = pi.GetValue(it, Nothing)
                    LastReport.Add("      own " & pi.Name & " : " & pi.PropertyType.Name & " = " & If(v Is Nothing, "null", v.ToString()))
                Catch
                End Try
            Next
            For Each fi In it.GetType().GetFields(BindingFlags.Instance Or BindingFlags.Public Or BindingFlags.NonPublic Or BindingFlags.DeclaredOnly)
                Try
                    Dim v = fi.GetValue(it)
                    LastReport.Add("      field " & fi.Name & " : " & fi.FieldType.Name & " = " & If(v Is Nothing, "null", v.ToString()))
                Catch
                End Try
            Next
        End Sub

        Private Function ImageFromCollection(images As Object, idx As Integer) As Bitmap
            If images Is Nothing Then Return Nothing
            Try
                Dim il = TryCast(images, ImageList)
                If il IsNot Nothing Then Return New Bitmap(il.Images(idx))
                Dim img = TryCast(images.Images(idx), Image)
                If img IsNot Nothing Then Return New Bitmap(img)
            Catch
            End Try
            Return Nothing
        End Function

        Private _svgReady As Boolean
        Private _svgBitmapType As Type
        Private _svgFailLogged As Boolean

        Private Function RenderSvg(svg As Object) As Bitmap
            If Not _svgReady Then
                _svgReady = True
                For Each a In AppDomain.CurrentDomain.GetAssemblies()
                    If Not a.FullName.StartsWith("DevExpress") Then Continue For
                    Try
                        For Each t In a.GetTypes()
                            If t.Name = "SvgBitmap" AndAlso t.IsClass Then
                                _svgBitmapType = t
                                Exit For
                            End If
                        Next
                    Catch
                    End Try
                    If _svgBitmapType IsNot Nothing Then Exit For
                Next
                LastReport.Add("    SvgBitmap type: " & If(_svgBitmapType Is Nothing, "not found", _svgBitmapType.AssemblyQualifiedName))
                If _svgBitmapType IsNot Nothing Then
                    For Each m In _svgBitmapType.GetMethods(BindingFlags.Public Or BindingFlags.Instance Or BindingFlags.Static)
                        If m.Name = "Create" OrElse m.Name = "Render" OrElse m.Name.StartsWith("Render") Then
                            LastReport.Add("      " & If(m.IsStatic, "static ", "") & m.Name & "(" &
                                String.Join(", ", m.GetParameters().Select(Function(q) q.ParameterType.Name & " " & q.Name)) & ") As " & m.ReturnType.Name)
                        End If
                    Next
                End If
            End If
            If _svgBitmapType Is Nothing Then Return Nothing
            Try
                ' get an SvgBitmap: constructor(SvgImage) or static Create(SvgImage)
                Dim sb As Object = Nothing
                Dim ctor = _svgBitmapType.GetConstructor(New Type() {svg.GetType()})
                If ctor IsNot Nothing Then
                    sb = ctor.Invoke(New Object() {svg})
                Else
                    For Each m In _svgBitmapType.GetMethods(BindingFlags.Public Or BindingFlags.Static)
                        If m.Name = "Create" AndAlso m.GetParameters().Length = 1 AndAlso m.GetParameters()(0).ParameterType.IsAssignableFrom(svg.GetType()) Then
                            sb = m.Invoke(Nothing, New Object() {svg})
                            Exit For
                        End If
                    Next
                End If
                If sb Is Nothing Then Return Nothing
                ' Render(...): fill parameters - palette = Nothing, scale = 2, Size = 48x48, other = default
                For Each m In _svgBitmapType.GetMethods(BindingFlags.Public Or BindingFlags.Instance).Where(Function(x) x.Name = "Render").OrderBy(Function(x) x.GetParameters().Length)
                    Dim ps = m.GetParameters()
                    Dim args(ps.Length - 1) As Object
                    Dim ok = True
                    For k = 0 To ps.Length - 1
                        Dim pt = ps(k).ParameterType
                        If pt Is GetType(Double) Then
                            args(k) = 2.0R
                        ElseIf pt Is GetType(Single) Then
                            args(k) = 2.0F
                        ElseIf pt Is GetType(Size) Then
                            args(k) = New Size(48, 48)
                        ElseIf Not pt.IsValueType Then
                            args(k) = Nothing
                        ElseIf ps(k).HasDefaultValue Then
                            args(k) = ps(k).DefaultValue
                        Else
                            Try
                                args(k) = Activator.CreateInstance(pt)
                            Catch
                                ok = False
                            End Try
                        End If
                    Next
                    If Not ok Then Continue For
                    Try
                        Dim img = TryCast(m.Invoke(sb, args), Image)
                        If img IsNot Nothing Then Return New Bitmap(img)
                    Catch ex As Exception
                        If Not _svgFailLogged Then
                            _svgFailLogged = True
                            LastReport.Add("    Render failed: " & If(ex.InnerException, ex).Message)
                        End If
                    End Try
                Next
            Catch ex As Exception
                If Not _svgFailLogged Then
                    _svgFailLogged = True
                    LastReport.Add("    SVG render failed: " & ex.Message)
                End If
            End Try
            Return Nothing
        End Function

        ' ---------------------------------------------------------------- run a command

        ' per window: command name -> ribbon item, and caption -> ribbon item
        Private ReadOnly _itemsByForm As New Dictionary(Of Form, Tuple(Of Dictionary(Of String, Object), Dictionary(Of String, Object), Dictionary(Of String, Object)))

        ''' <summary>The ribbon item of this window for a command: by its name, else its caption, else its shortcut.</summary>
        Public Function FindItem(form As Form, command As String, caption As String, shortcut As String) As Object
            For Each dead In _itemsByForm.Keys.Where(Function(f) f.IsDisposed).ToList()
                _itemsByForm.Remove(dead)
            Next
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
            If Not String.IsNullOrEmpty(command) AndAlso maps.Item1.TryGetValue(command, found) Then Return OnRibbon(form, found)
            If Not String.IsNullOrEmpty(caption) AndAlso maps.Item2.TryGetValue(caption.Trim(), found) Then Return OnRibbon(form, found)
            If Not String.IsNullOrEmpty(shortcut) AndAlso maps.Item3.TryGetValue(shortcut.Trim().ToUpperInvariant(), found) Then Return OnRibbon(form, found)
            Return Nothing
        End Function

        ''' <summary>Is this item a button on one of the ribbon's tabs (not only in Alibre's hidden menus)?</summary>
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

        ' Alibre's API does not tell reliably whether a sketch is being edited, but the sketch tools in the
        ' ribbon are only enabled while it is. True/False, or Nothing if this window has no such tool.
        Public Function SketchToolsEnabled(form As Form) As Boolean?
            If form Is Nothing Then Return Nothing
            ' best: the "2D Sketch" tab, which Alibre shows only while a sketch is being edited
            Dim tab = SketchTabShown(form)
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

        ' Alibre's internal names of buttons that only sit on the 2D Sketch tab - the same in every language
        Private ReadOnly SketchOnlyButtons As String() = {"rectTwoPointBtn", "rectangleCenterBtn", "rectangleTwoPointBtn", "rectangleTwoPointGroup"}

        ''' <summary>The contextual 2D Sketch tab - "2D Sketch" in English, "2D-Skizze" in German (Rainer) etc.:
        ''' found by its English name or by the sketch-only buttons on it.</summary>
        Private Function IsSketchPage(page As Object) As Boolean
            Dim r As Boolean
            If _isSketchPage.TryGetValue(page, r) Then Return r
            Dim t = CStr(If(Prop(page, "Text"), ""))
            r = t.IndexOf("Sketch", StringComparison.OrdinalIgnoreCase) >= 0
            If Not r Then
                Try
                    For Each grp In page.Groups
                        For Each link In grp.ItemLinks
                            Dim n = CStr(If(Prop(Prop(link, "Item"), "Name"), ""))
                            If SketchOnlyButtons.Contains(n, StringComparer.OrdinalIgnoreCase) Then r = True : Exit For
                        Next
                        If r Then Exit For
                    Next
                Catch
                End Try
                If Not r Then r = SketchTool(page) IsNot Nothing
            End If
            _isSketchPage(page) = r
            Return r
        End Function

        ''' <summary>Why the last check said sketch or not (for the log).</summary>
        Public Property SketchReason As String = ""
        ''' <summary>Set once when the sketch tool could not be found (for the log).</summary>
        Public Property SketchToolDiag As String = ""

        ' Alibre's "Exit Sketch" button (Tag CMD_EXIT_SKETCH_MODE, the same in every language): enabled only while a
        ' sketch is being edited, disabled while one is merely selected (the case where the 2D Sketch tab stays)
        Private _exitSketch As New List(Of Object)
        Private _exitSketchCount As Integer = -1
        ' one per open design window; returns a stand-in whose Enabled is True if any of them is enabled
        Private Function ExitSketchButton() As Object
            If _places.Count <> _exitSketchCount Then
                _exitSketchCount = _places.Count
                _exitSketch = _places.Keys.Where(Function(it) String.Equals(TryCast(Prop(it, "Tag"), String),
                                  "CMD_EXIT_SKETCH_MODE", StringComparison.OrdinalIgnoreCase)).ToList()
            End If
            If _exitSketch.Count = 0 Then Return Nothing
            Return New EnabledProbe With {.Enabled = _exitSketch.Any(Function(it) NotFalse(Prop(it, "Enabled")))}
        End Function

        ''' <summary>For the log: the 2D Sketch tab and every Exit Sketch button with Enabled / Visibility / shown on the ribbon.</summary>
        Public Function SketchStateForLog(form As Form) As String
            Dim tab = SketchTabShownRaw(form)
            ExitSketchButton()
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
                parts.Add("Exit Sketch Enabled=" & en & " Visibility=" & vis & " on " & shown)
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

        Private ReadOnly _sketchTool As New Dictionary(Of Object, Object)
        Private _toolsOffSince As Date = Date.MinValue

        ' a drawing tool on the 2D Sketch tab (Rectangle), whose Enabled says whether a sketch is being edited
        Private Function SketchTool(page As Object) As Object
            Dim it As Object = Nothing
            If _sketchTool.TryGetValue(page, it) Then Return it
            ' the rectangle buttons sit in a drop-down on the tab: look through all places, flyouts included
            Dim seen As New List(Of String)
            For Each kv In _places
                If Not kv.Value.Any(Function(pl) pl(0) Is page) Then Continue For
                Dim n = CStr(If(Prop(kv.Key, "Name"), ""))
                Dim t = TryCast(Prop(kv.Key, "Tag"), String)
                If seen.Count < 40 Then seen.Add(n & If(String.IsNullOrEmpty(t), "", "/" & t))
                If SketchOnlyButtons.Contains(n, StringComparer.OrdinalIgnoreCase) OrElse
                   (t IsNot Nothing AndAlso SketchOnlyButtons.Contains(t, StringComparer.OrdinalIgnoreCase)) Then it = kv.Key : Exit For
            Next
            If it IsNot Nothing Then
                _sketchTool(page) = it
            ElseIf seen.Count > 0 AndAlso SketchToolDiag = "" Then
                SketchToolDiag = "no sketch tool found on the tab; its buttons: " & String.Join(", ", seen)
            End If
            Return it
        End Function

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
            Dim found As Boolean? = Nothing
            For Each r In ribbons
                For Each page In AllPages(r)
                    If Not IsSketchPage(page) Then Continue For
                    Dim cat = Prop(page, "Category")
                    Dim shown = NotFalse(Prop(page, "Visible")) AndAlso (cat Is Nothing OrElse NotFalse(Prop(cat, "Visible")))
                    If shown Then
                        ' Alibre also shows the tab while a sketch is only selected (in the Design Explorer, e.g. right
                        ' after leaving it to extrude it - Rainer); its drawing tools are then disabled
                        Dim tool = ExitSketchButton()
                        Dim en = If(tool Is Nothing, Nothing, Prop(tool, "Enabled"))
                        If TypeOf en Is Boolean AndAlso Not CBool(en) Then
                            ' only after a whole second: a moment with disabled tools while drawing must not switch
                            If _toolsOffSince = Date.MinValue Then _toolsOffSince = Date.Now
                            If (Date.Now - _toolsOffSince).TotalMilliseconds < 1000 Then
                                SketchReason = "2D Sketch tab shown, Exit Sketch disabled for a moment"
                                Return True
                            End If
                            SketchReason = "2D Sketch tab shown, but Exit Sketch has been disabled for 1 s (sketch only selected)"
                            Return False
                        End If
                        _toolsOffSince = Date.MinValue
                        SketchReason = "2D Sketch tab shown" & If(TypeOf en Is Boolean, ", Exit Sketch enabled", ", Exit Sketch button not found")
                        Return True
                    End If
                    SketchReason = "2D Sketch tab hidden"
                    found = False
                Next
            Next
            Return found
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

        ''' <summary>Guess Part/Assembly/Sketch/Drawing/General from the ribbon page and window.</summary>
        Public Function GuessCategory(fc As FoundCommand) As String
            Dim s = (fc.Page & " " & fc.Window).ToLowerInvariant()
            If s.Contains("sketch") Then Return "Sketch"
            If s.Contains("drawing") OrElse s.Contains("sheet") OrElse s.Contains(".ad_drw") Then Return "Drawing"
            If s.Contains("assembl") OrElse s.Contains(".ad_asm") Then Return "Assembly"
            If s.Contains("feature") OrElse s.Contains(".ad_prt") Then Return "Part"
            Return "General"
        End Function
    End Module

End Namespace
