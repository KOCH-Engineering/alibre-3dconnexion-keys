' KOCH 3Dconnexion Keys - layout check (KOCH Engineering, Henrik J. Koch, Denmark)
'
' Ctrl+Shift+L in the 3Dconnexion keys window goes through every device page (SpaceMouse Enterprise, Keyboard Pro,
' Radial menu, Radial menu 2 when turned on), the radial menu with 8 and 4 slots, and the use count on and off. For each
' view it
'   - checks every control: clipped text, controls on top of each other, controls outside their parent or the window
'   - checks what the preview drew itself: key number and use count box apart and inside the key; radial names and
'     counts outside the circle, not on top of each other and inside the preview
'   - saves a picture of the window in %LOCALAPPDATA%\Alibre AddOns\Koch3DconnexionKeys\layout-check
' and writes the result to the log. Settings changed for the check (slot count, use count) are put back afterwards.
' Made because clipped and overlapping texts kept turning up only in Henrik's screenshots (2026-12-19).
Imports System.Collections.Generic
Imports System.Drawing
Imports System.Drawing.Imaging
Imports System.IO
Imports System.Linq
Imports System.Windows.Forms

Namespace Koch3DconnexionKeys

    Partial Public Class ConfigForm

        Private Shared ReadOnly CheckFolder As String =
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Alibre AddOns", "Koch3DconnexionKeys", "layout-check")

        Friend Sub RunLayoutCheck()
            Dim problems As New List(Of String)
            Dim views = 0
            Dim device0 = _device, selected0 = _selected
            Dim useCount0 = _settings.ShowUseCount
            Dim size0 As New Dictionary(Of String, Integer)
            Try
                Directory.CreateDirectory(CheckFolder)
                For Each old In Directory.GetFiles(CheckFolder, "*.png")
                    Try
                        File.Delete(old)
                    Catch
                    End Try
                Next
            Catch
            End Try
            Cursor = Cursors.WaitCursor
            Try
                Dim devices As New List(Of Integer) From {0, 1, 2}
                If _settings.Radial2 Then devices.Add(3)
                For Each d In devices
                    ShowDevice(d)
                    If Not size0.ContainsKey(SizeKey) AndAlso RadialMode Then size0(SizeKey) = _settings.RadialSizeFor(SizeKey)
                    For Each slots In If(RadialMode, {8, 4}, {0})
                        If slots > 0 Then ShowRadialSize(slots)
                        Dim without As List(Of KeyValuePair(Of String, RectangleF)) = Nothing
                        For Each uc In {False, True}
                            _useCount.Checked = uc         ' its handler repaints the preview
                            Dim name = {"enterprise", "keyboard", "radial", "radial2"}(d) &
                                       If(slots > 0, "-" & slots & "slots", "") & If(uc, "-usecount", "")
                            Application.DoEvents()
                            _lcd.Refresh()
                            CheckView(name, problems)
                            views += 1
                            If uc Then NothingMoves(name, without, _lcd.Drawn.ToList(), problems) Else without = _lcd.Drawn.ToList()
                        Next
                    Next
                Next
            Catch ex As Exception
                problems.Add("the check itself failed: " & ex.Message)
            Finally
                ' put back what the check changed
                Try
                    For Each kv In size0
                        _settings.SetRadialSize(kv.Key, kv.Value)
                    Next
                    _useCount.Checked = useCount0
                    ShowDevice(device0)
                    _selected = Math.Min(selected0, SlotCount - 1)
                    StyleSelectors()
                    LoadContext()
                Catch
                End Try
                Cursor = Cursors.Default
            End Try

            ' the same problem in several views is one problem: "text clipped ... (in 12 views)"
            Dim grouped = problems.GroupBy(Function(p) If(p.Contains(": "), p.Substring(p.IndexOf(": ") + 2), p)).
                                   Select(Function(gr) If(gr.Count() = 1, gr.First(), gr.Key & " (in " & gr.Count() & " views)")).ToList()
            Diag.Log("Layout check: " & views & " views, " & grouped.Count & " problem(s); pictures in " & CheckFolder)
            For Each p In grouped
                Diag.Log("  layout: " & p)
            Next
            ' which build ran the check - a run with an older core looked like a missed error (2026-12-19)
            Dim built = ""
            Try
                ' the core is loaded from memory (Location is empty), so look at the installed file
                Dim core = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData),
                                        "Alibre AddOns", "Koch3DconnexionKeys", "Koch3DconnexionKeys.Core.dll")
                built = " · core built " & File.GetLastWriteTime(core).ToString("yyyy-MM-dd HH:mm")
            Catch
            End Try
            Diag.Log("Layout check ran with " & Plugin.Version & built)
            MessageBox.Show(Me, "Layout check (" & Plugin.Version & built & "): " & views & " views checked, " & grouped.Count & " problem(s)." & vbCrLf & vbCrLf &
                            If(grouped.Count = 0, "Everything fits.", String.Join(vbCrLf & vbCrLf, grouped.Take(10)) & If(grouped.Count > 10, vbCrLf & "…", "")) &
                            vbCrLf & vbCrLf & "Details in the log, pictures in" & vbCrLf & CheckFolder,
                            "Layout check", MessageBoxButtons.OK, If(problems.Count = 0, MessageBoxIcon.Information, MessageBoxIcon.Warning))
        End Sub

        Private Sub ShowDevice(d As Integer)
            If d = _device Then Return
            OnDevice(New Control With {.Tag = d}, EventArgs.Empty)
        End Sub

        Private Sub ShowRadialSize(n As Integer)
            OnRadialSize(New Control With {.Tag = n}, EventArgs.Empty)
        End Sub

        Private Sub CheckView(view As String, problems As List(Of String))
            ' picture of the window
            Try
                Using bmp As New Bitmap(Width, Height)
                    DrawToBitmap(bmp, New Rectangle(0, 0, Width, Height))
                    bmp.Save(Path.Combine(CheckFolder, view & ".png"), ImageFormat.Png)
                End Using
            Catch ex As Exception
                problems.Add(view & ": no picture (" & ex.Message & ")")
            End Try
            CheckControls(Me, view, problems)
            CheckPreview(view, problems)
        End Sub

        ' ---- the window's own controls

        Private Shared Sub CheckControls(parent As Control, view As String, problems As List(Of String))
            Dim shown = parent.Controls.Cast(Of Control)().Where(Function(c) c.Visible AndAlso c.Width > 0 AndAlso c.Height > 0).ToList()
            Dim area = parent.ClientRectangle
            For Each c In shown
                Dim id = Describe(c)
                If Not area.Contains(c.Bounds) Then
                    problems.Add(view & ": " & id & " goes outside " & Describe(parent) & " (" & Rect(c.Bounds) & " in " & Rect(area) & ")")
                End If
                Dim clip = ClippedText(c)
                If clip <> "" Then problems.Add(view & ": " & id & " – " & clip)
            Next
            ' siblings on top of each other (a control drawn on top of a panel it doesn't belong to, two labels ...)
            For i = 0 To shown.Count - 1
                For j = i + 1 To shown.Count - 1
                    Dim a = shown(i), b = shown(j)
                    Dim x = Rectangle.Intersect(a.Bounds, b.Bounds)
                    If x.Width > 2 AndAlso x.Height > 2 AndAlso Not IsBackdrop(a) AndAlso Not IsBackdrop(b) Then
                        problems.Add(view & ": " & Describe(a) & " and " & Describe(b) & " overlap (" & Rect(x) & ")")
                    End If
                Next
            Next
            For Each c In shown
                If c.HasChildren AndAlso Not TypeOf c Is LcdPreview AndAlso Not TypeOf c Is ComboBox AndAlso
                   Not TypeOf c Is NumericUpDown Then CheckControls(c, view, problems)
            Next
        End Sub

        ' a panel or line that other controls sit on by design
        Private Shared Function IsBackdrop(c As Control) As Boolean
            Return (TypeOf c Is Panel AndAlso Not c.HasChildren) OrElse (TypeOf c Is Label AndAlso String.IsNullOrEmpty(c.Text))
        End Function

        ' Does the control's text fit? Asked of the control itself (GetPreferredSize), which knows its own padding, border,
        ' check box and image - measuring the text alone reported 240 false alarms on the first run.
        Private Shared Function ClippedText(c As Control) As String
            Dim t = c.Text
            If String.IsNullOrEmpty(t) Then Return ""
            If Not (TypeOf c Is Label OrElse TypeOf c Is ButtonBase) Then Return ""
            Dim lbl = TryCast(c, Label)
            ' an auto-size control grows with its text - unless a maximum size holds it back
            If c.AutoSize AndAlso c.MaximumSize.Width = 0 AndAlso c.MaximumSize.Height = 0 Then Return ""
            Dim oneLine = c.GetPreferredSize(Size.Empty)
            If oneLine.Width <= c.Width + 1 AndAlso oneLine.Height <= c.Height + 1 Then Return ""
            ' one line that is wide enough and as high as the font: fits - the preferred height only adds space below it
            If oneLine.Width <= c.Width + 1 AndAlso c.Height >= c.Font.Height Then Return ""
            ' wider than one line: fine if it wraps into the height it has (labels wrap, buttons and check boxes too)
            Dim wrapped = c.GetPreferredSize(New Size(c.Width, 0))
            If wrapped.Width <= c.Width + 1 AndAlso wrapped.Height <= c.Height + 1 Then Return ""
            If lbl IsNot Nothing AndAlso lbl.AutoEllipsis Then
                Return "text cut with '…': '" & ShortText(t) & "' needs " & oneLine.Width & " px, has " & c.Width
            End If
            Return "text clipped: '" & ShortText(t) & "' needs " & wrapped.Width & "×" & wrapped.Height & " px, has " & c.Width & "×" & c.Height
        End Function

        ' ---- what the preview drew itself

        Private Sub CheckPreview(view As String, problems As List(Of String))
            Dim drawn = _lcd.Drawn.ToList()
            Dim box As New RectangleF(0, 0, _lcd.Width, _lcd.Height)
            For Each kv In drawn
                If Not box.Contains(kv.Value) Then problems.Add(view & ": preview " & kv.Key & " goes outside the preview (" & Rect(kv.Value) & ")")
            Next
            If RadialMode Then
                Dim texts = drawn.Where(Function(kv) kv.Key.StartsWith("name ") OrElse kv.Key.StartsWith("count ")).ToList()
                For Each kv In texts
                    If HitsCircle(kv.Value, _lcd.CircleCenter, _lcd.CircleOuter) Then
                        problems.Add(view & ": radial " & kv.Key & " runs into the circle (" & Rect(kv.Value) & ")")
                    End If
                Next
                Overlaps(view, "radial", texts, problems)
            Else
                For Each kv In drawn.Where(Function(d) d.Key.StartsWith("cut name "))
                    problems.Add(view & ": " & kv.Key)
                Next
                ' per key: the number, icon and use count box apart and inside the key
                For Each key In drawn.Where(Function(kv) kv.Key.StartsWith("key "))
                    Dim slot = key.Key.Substring(4)
                    Dim parts = drawn.Where(Function(kv) kv.Key.EndsWith(" " & slot) AndAlso Not kv.Key.StartsWith("key ") AndAlso
                                                         Not kv.Key.StartsWith("cut name ")).ToList()
                    For Each p In parts
                        If Not key.Value.Contains(p.Value) Then problems.Add(view & ": " & p.Key & " goes outside key " & slot)
                    Next
                    Overlaps(view, "key " & slot, parts, problems)
                Next
            End If
        End Sub

        ' Turning the use count on may only add the counts - nothing else may move (Henrik 2026-12-19: the Keyboard Pro icon
        ' jumped down when the count was turned on - "amatøragtigt")
        Private Shared Sub NothingMoves(view As String, before As List(Of KeyValuePair(Of String, RectangleF)),
                                        after As List(Of KeyValuePair(Of String, RectangleF)), problems As List(Of String))
            If before Is Nothing Then Return
            Dim added = {"badge ", "count "}
            For Each a In after.Where(Function(kv) Not added.Any(Function(x) kv.Key.StartsWith(x)))
                Dim b = before.Where(Function(kv) kv.Key = a.Key).Select(Function(kv) kv.Value).DefaultIfEmpty(RectangleF.Empty).First()
                If b.IsEmpty Then Continue For
                If Math.Abs(a.Value.X - b.X) > 0.5 OrElse Math.Abs(a.Value.Y - b.Y) > 0.5 OrElse
                   Math.Abs(a.Value.Width - b.Width) > 0.5 OrElse Math.Abs(a.Value.Height - b.Height) > 0.5 Then
                    problems.Add(view & ": " & a.Key & " moves when the use count is turned on (" & Rect(b) & " -> " & Rect(a.Value) & ")")
                End If
            Next
        End Sub

        Private Shared Sub Overlaps(view As String, where As String, items As List(Of KeyValuePair(Of String, RectangleF)), problems As List(Of String))
            For i = 0 To items.Count - 1
                For j = i + 1 To items.Count - 1
                    Dim x = RectangleF.Intersect(items(i).Value, items(j).Value)
                    If x.Width > 1 AndAlso x.Height > 1 Then
                        problems.Add(view & ": " & where & " – " & items(i).Key & " and " & items(j).Key & " overlap")
                    End If
                Next
            Next
        End Sub

        ' does the rectangle reach into the circle? (nearest point of the rectangle closer to the centre than the radius)
        Private Shared Function HitsCircle(r As RectangleF, c As PointF, radius As Single) As Boolean
            If radius <= 0 Then Return False
            Dim nx = Math.Max(r.Left, Math.Min(c.X, r.Right))
            Dim ny = Math.Max(r.Top, Math.Min(c.Y, r.Bottom))
            Dim dx = c.X - nx, dy = c.Y - ny
            Return dx * dx + dy * dy < (radius - 1) * (radius - 1)
        End Function

        Private Shared Function Describe(c As Control) As String
            Dim t = If(String.IsNullOrEmpty(c.Text), "", " '" & ShortText(c.Text) & "'")
            Return c.GetType().Name & t
        End Function

        Private Shared Function ShortText(t As String) As String
            t = t.Replace(vbCrLf, " ").Replace(vbLf, " ")
            Return If(t.Length > 40, t.Substring(0, 40) & "…", t)
        End Function

        Private Shared Function Rect(r As RectangleF) As String
            Return CInt(r.X) & "," & CInt(r.Y) & " " & CInt(r.Width) & "×" & CInt(r.Height)
        End Function
    End Class

End Namespace
