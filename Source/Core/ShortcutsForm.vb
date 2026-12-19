' KOCH 3Dconnexion Keys - give Alibre commands that have no keyboard shortcut a free one
' (c) 2026 KOCH Engineering - MIT License
'
' Left: Alibre's commands without a shortcut. Right: the ones that will get one, with the keys proposed.
' Move them across like Office's "Customize Keyboard", then Save writes them into Alibre's own Keyboard
' Shortcuts table (AlibreShortcuts). Only empty shortcuts are filled - nothing already set is changed.
' Henrik 2026-12-18: "a list of all empty ones, move them from left to right, save - and they all have keys".

Imports System.Collections.Generic
Imports System.Drawing
Imports System.Linq
Imports System.Windows.Forms

Namespace Koch3DconnexionKeys

    Public Class ShortcutsForm
        Inherits Form

        Private Class Entry
            Public Name As String
            Public Where As String
            Public Id As String
            Public RightClick As Boolean
            Public Keys As Keys
        End Class

        Private ReadOnly _left As ListView
        Private ReadOnly _right As ListView
        Private ReadOnly _filter As TextBox
        Private ReadOnly _onlyMenu As CheckBox
        Private ReadOnly _count As Label
        Private ReadOnly _all As New List(Of Entry)
        Private ReadOnly _chosen As New List(Of Entry)
        Private ReadOnly _taken As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)
        Private ReadOnly _hasKeys As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)
        Private _shown As Integer

        Public Property AssignedCount As Integer

        Public Sub New(preselect As IEnumerable(Of String))
            Text = "Alibre shortcuts - give commands without one a keyboard shortcut"
            Font = Ui.F(9.0F)
            FormBorderStyle = FormBorderStyle.Sizable
            MinimizeBox = False
            StartPosition = FormStartPosition.CenterParent
            ShowInTaskbar = False
            AutoScaleMode = AutoScaleMode.None
            ClientSize = New Size(Ui.Px(1040), Ui.Px(600))
            MinimumSize = New Size(Ui.Px(700), Ui.Px(420))
            BackColor = Color.White

            Cursor = Cursors.WaitCursor
            Collect()
            Cursor = Cursors.Default

            Dim info As New Label With {.Location = New Point(Ui.Px(12), Ui.Px(10)), .Size = New Size(Ui.Px(1016), Ui.Px(48)),
                                        .Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right,
                                        .Text = "These Alibre commands have no button on the ribbon and no keyboard shortcut, so a key can't run them yet." & vbCrLf &
                                                "Move the ones you want to the right. Save gives each one a free shortcut in Alibre. Shortcuts you already have are not changed."}
            Controls.Add(info)
            Controls.Add(New Label With {.Text = "Search", .Location = New Point(Ui.Px(12), Ui.Px(66)), .AutoSize = True})
            _filter = New TextBox With {.Location = New Point(Ui.Px(64), Ui.Px(62)), .Size = New Size(Ui.Px(200), Ui.Px(24))}
            AddHandler _filter.TextChanged, Sub() FillLeft()
            Controls.Add(_filter)
            _onlyMenu = New CheckBox With {.Text = "Only commands without a ribbon button (the ones a key can't run without a shortcut)",
                                           .Location = New Point(Ui.Px(276), Ui.Px(64)), .AutoSize = True, .Checked = True}
            AddHandler _onlyMenu.CheckedChanged, Sub() FillLeft()
            Controls.Add(_onlyMenu)

            _left = MakeList({"Command without a shortcut", "Ribbon / editors"}, {Ui.Px(220), Ui.Px(255)})
            _left.Location = New Point(Ui.Px(12), Ui.Px(94))
            _left.Size = New Size(Ui.Px(500), Ui.Px(438))
            _left.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left
            AddHandler _left.DoubleClick, Sub() AssignSelected()
            Controls.Add(_left)

            _right = MakeList({"Gets a shortcut", "Keys"}, {Ui.Px(220), Ui.Px(155)})
            _right.Location = New Point(Ui.Px(628), Ui.Px(94))
            _right.Size = New Size(Ui.Px(400), Ui.Px(438))
            _right.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
            AddHandler _right.DoubleClick, Sub() RemoveSelected()
            AddHandler Resize, Sub()
                                   FitColumns(_left, 0.45)
                                   FitColumns(_right, 0.6)
                               End Sub
            Controls.Add(_right)

            Dim bx = Ui.Px(520)
            Dim btnAdd = SmallButton("Assign →", bx, Ui.Px(200))
            Dim btnAddAll = SmallButton("Assign all ⇒", bx, Ui.Px(240))
            Dim btnRemove = SmallButton("← Remove", bx, Ui.Px(300))
            Dim btnRemoveAll = SmallButton("⇐ Remove all", bx, Ui.Px(340))
            AddHandler btnAdd.Click, Sub() AssignSelected()
            AddHandler btnAddAll.Click, Sub() AssignAll()
            AddHandler btnRemove.Click, Sub() RemoveSelected()
            AddHandler btnRemoveAll.Click, Sub() RemoveAll()

            _count = New Label With {.Location = New Point(Ui.Px(12), Ui.Px(552)), .AutoSize = True, .ForeColor = Color.DimGray,
                                     .Anchor = AnchorStyles.Bottom Or AnchorStyles.Left}
            Controls.Add(_count)
            ' take back what the add-on gave (Henrik 2026-12-19)
            Dim given = AlibreShortcuts.Given().Count
            Dim undo As New Button With {.Text = "Undo shortcuts (" & given & ")…", .Size = New Size(Ui.Px(170), Ui.Px(30)),
                                         .Location = New Point(Ui.Px(600), Ui.Px(556)), .Anchor = AnchorStyles.Bottom Or AnchorStyles.Right,
                                         .Enabled = given > 0}
            Dim undoTip As New ToolTip() With {.ShowAlways = True}
            undoTip.SetToolTip(undo, "Removes the shortcuts 3Dconnexion Keys has given in Alibre - nothing else")
            AddHandler undo.Click, AddressOf OnRemoveGiven
            Controls.Add(undo)
            Dim cancel As New Button With {.Text = "Cancel", .Size = New Size(Ui.Px(90), Ui.Px(30)),
                                           .Location = New Point(Ui.Px(788), Ui.Px(556)), .Anchor = AnchorStyles.Bottom Or AnchorStyles.Right}
            AddHandler cancel.Click, Sub() Close()
            Controls.Add(cancel)
            CancelButton = cancel
            Dim save As New Button With {.Text = "Save to Alibre", .Size = New Size(Ui.Px(144), Ui.Px(30)),
                                         .Location = New Point(Ui.Px(884), Ui.Px(556)), .Anchor = AnchorStyles.Bottom Or AnchorStyles.Right,
                                         .BackColor = Color.FromArgb(&H18, &H5F, &HA5), .ForeColor = Color.White, .FlatStyle = FlatStyle.Flat}
            save.FlatAppearance.BorderColor = save.BackColor
            AddHandler save.Click, AddressOf OnSave
            Controls.Add(save)

            ' commands already on your keys that need one: proposed straight away
            If preselect IsNot Nothing Then
                For Each id In preselect
                    Dim e = _all.FirstOrDefault(Function(x) String.Equals(x.Id, id, StringComparison.OrdinalIgnoreCase))
                    If e IsNot Nothing AndAlso e.RightClick Then Choose(e)
                Next
            End If
            FillLeft()
            FillRight()
        End Sub

        Private Function MakeList(cols As String(), widths As Integer()) As ListView
            Dim lv As New ListView With {.View = View.Details, .FullRowSelect = True, .HideSelection = False, .MultiSelect = True,
                                         .HeaderStyle = ColumnHeaderStyle.Nonclickable}
            For i = 0 To cols.Length - 1
                lv.Columns.Add(cols(i), widths(i))
            Next
            Return lv
        End Function

        Private Function SmallButton(text As String, x As Integer, y As Integer) As Button
            Dim b As New Button With {.Text = text, .Location = New Point(x, y), .Size = New Size(Ui.Px(100), Ui.Px(30))}
            Controls.Add(b)
            Return b
        End Function

        ' Alibre's own list of commands that can have a shortcut (the Keyboard Shortcuts page), with its names. A command
        ' whose button is on a ribbon tab doesn't need one; the rest (right-click menus, no button) are the ones that do.
        Private Sub Collect()
            Dim found = AlibreCommands.Scan()
            Dim onRibbon As New Dictionary(Of String, String)(StringComparer.OrdinalIgnoreCase)   ' id or name -> ribbon place
            For Each c In found
                If c.Shortcut <> "" Then
                    _taken.Add(c.Shortcut)
                    _hasKeys.Add(c.Id)
                    _hasKeys.Add(c.Caption)
                End If
                If c.Page = "" Then Continue For
                If Not onRibbon.ContainsKey(c.Id) Then onRibbon(c.Id) = c.Page
                If Not onRibbon.ContainsKey(c.Caption) Then onRibbon(c.Caption) = c.Page
                For Each it In c.Items
                    Dim t = AlibreCommands.TagOf(it)
                    If t <> "" AndAlso Not onRibbon.ContainsKey(t) Then onRibbon(t) = c.Page
                Next
            Next
            For Each id In AlibreShortcuts.AllCommandIds()
                ' only the editors a SpaceMouse key works in (not the BOM, home window or parameter editor)
                Dim eds = AlibreShortcuts.EditorsFor(id).Where(Function(ed) KeyEditors.Contains(ed)).ToList()
                If eds.Count = 0 Then Continue For
                If AlibreShortcuts.Lookup(id) <> "" Then Continue For
                Dim name = AlibreShortcuts.CommandName(id)
                If _hasKeys.Contains(id) OrElse _hasKeys.Contains(name) Then Continue For   ' e.g. Copy - Ctrl+C on the ribbon
                Dim place As String = Nothing
                If Not onRibbon.TryGetValue(id, place) Then onRibbon.TryGetValue(name, place)
                ' a ribbon button seen in another mode before (a sketch tool while in an assembly) - by its name only:
                ' a right-click item can also be clickable in a hidden form under its internal id
                If place Is Nothing AndAlso ModeMemory.SeenAnywhere(name) Then place = "ribbon"
                _all.Add(New Entry With {.Name = name, .Id = id, .RightClick = (place Is Nothing),
                                         .Where = If(place IsNot Nothing, place, "no button  ·  ") & Editors(eds)})
            Next
            AlibreShortcuts.Log("Alibre shortcuts window: " & _all.Count & " commands without a shortcut, " &
                                _all.Where(Function(x) x.RightClick).Count() & " of them without a ribbon button")
        End Sub

        ' "Part, Assembly, Sheet Metal, Weldment" is long: all the model editors -> "Part & Assembly windows"
        Private Shared Function Editors(eds As List(Of String)) As String
            Dim names = eds.Select(Function(ed) EditorName(ed)).ToList()
            Dim models = {"Part", "Assembly", "Sheet Metal", "Weldment"}
            If models.Where(Function(m) names.Contains(m)).Count() >= 3 Then
                Dim rest = names.Where(Function(n) Not models.Contains(n)).ToList()
                Return "all models" & If(rest.Count > 0, ", " & String.Join(", ", rest), "")
            End If
            Return String.Join(", ", names)
        End Function

        Private Shared ReadOnly KeyEditors As String() = {"Design Part Browser", "Design Assembly Browser", "Design Sheet Metal Browser",
                                                          "Weldments Browser", "Drawing Browser"}

        ' "Design Assembly Browser" -> "Assembly"
        Private Shared Function EditorName(ed As String) As String
            Return ed.Replace("Design ", "").Replace(" Browser", "").Replace(" Editor", "").Replace("Weldments", "Weldment")
        End Function

        Private Sub FillLeft()
            Dim q = _filter.Text.Trim()
            _left.BeginUpdate()
            _left.Items.Clear()
            For Each e In _all.Where(Function(x) Not _chosen.Contains(x)) _
                              .OrderBy(Function(x) If(x.RightClick, 0, 1)).ThenBy(Function(x) x.Name, StringComparer.CurrentCultureIgnoreCase)
                If _onlyMenu.Checked AndAlso Not e.RightClick Then Continue For
                If q <> "" AndAlso e.Name.IndexOf(q, StringComparison.CurrentCultureIgnoreCase) < 0 AndAlso
                   e.Where.IndexOf(q, StringComparison.CurrentCultureIgnoreCase) < 0 Then Continue For
                Dim li As New ListViewItem(e.Name) With {.Tag = e}
                li.SubItems.Add(e.Where)
                ' right-click menu commands are the ones a key can't run without a shortcut - same teal as in the settings
                If e.RightClick Then li.ForeColor = ConfigForm.MenuKeysColor
                _left.Items.Add(li)
            Next
            _shown = _left.Items.Count
            FitColumns(_left, 0.45)
            _left.EndUpdate()
            UpdateCount()
        End Sub

        Private Sub FillRight()
            _right.BeginUpdate()
            _right.Items.Clear()
            For Each e In _chosen
                Dim li As New ListViewItem(e.Name) With {.Tag = e}
                li.SubItems.Add(KeyStroke.FromKeys(e.Keys))
                _right.Items.Add(li)
            Next
            FitColumns(_right, 0.6)
            _right.EndUpdate()
            UpdateCount()
        End Sub

        ' two columns that fill the list exactly - no sideways scrolling (Henrik 2026-12-18)
        Private Shared Sub FitColumns(lv As ListView, first As Double)
            ' never let a column width bring Alibre down - it runs while the window opens and closes (crash 2026-12-19)
            Try
                ' also called while the window closes and the columns are already gone (Henrik 2026-12-19: crash)
                If lv Is Nothing OrElse lv.IsDisposed OrElse lv.Disposing OrElse lv.Columns.Count < 2 Then Return
                Dim w = lv.ClientSize.Width - SystemInformation.VerticalScrollBarWidth - 2
                If w < 100 Then Return
                lv.Columns(0).Width = CInt(w * first)
                lv.Columns(1).Width = w - lv.Columns(0).Width
            Catch
            End Try
        End Sub

        Private Sub UpdateCount()
            If _count Is Nothing Then Return
            _count.Text = _shown & " can get a shortcut (left)  ·  " & _chosen.Count & " moved to the right - these get one when you save"
        End Sub

        ' the next free combination: not used in any Alibre editor, not on the ribbon, not given to another one here
        Private Function NextFree() As Keys
            For Each k In AlibreShortcuts.Pool()
                If _chosen.Any(Function(x) x.Keys = k) Then Continue For
                If _taken.Contains(KeyStroke.FromKeys(k)) Then Continue For
                If AlibreShortcuts.InUse(k) Then Continue For
                Return k
            Next
            Return Keys.None
        End Function

        Private Function Choose(e As Entry) As Boolean
            Dim k = NextFree()
            If k = Keys.None Then Return False
            e.Keys = k
            _chosen.Add(e)
            Return True
        End Function

        Private Sub Move(entries As IEnumerable(Of Entry))
            For Each e In entries.ToList()
                If Not Choose(e) Then
                    MessageBox.Show(Me, "No more free shortcuts in the add-on's set. Give the rest one in Alibre's Keyboard Shortcuts.",
                                    Text, MessageBoxButtons.OK, MessageBoxIcon.Information)
                    Exit For
                End If
            Next
            FillLeft()
            FillRight()
        End Sub

        Private Sub AssignSelected()
            Move(_left.SelectedItems.Cast(Of ListViewItem)().Select(Function(li) CType(li.Tag, Entry)))
        End Sub

        Private Sub AssignAll()
            Move(_left.Items.Cast(Of ListViewItem)().Select(Function(li) CType(li.Tag, Entry)))
        End Sub

        Private Sub RemoveSelected()
            For Each li As ListViewItem In _right.SelectedItems
                _chosen.Remove(CType(li.Tag, Entry))
            Next
            FillLeft()
            FillRight()
        End Sub

        Private Sub RemoveAll()
            _chosen.Clear()
            FillLeft()
            FillRight()
        End Sub

        Private Sub OnRemoveGiven(sender As Object, e As EventArgs)
            Dim g = AlibreShortcuts.Given()
            Dim list = String.Join(vbCrLf, g.Take(25).Select(Function(kv) "   " & AlibreShortcuts.CommandName(kv.Key) & "  –  " & KeyStroke.FromKeys(kv.Value))) &
                       If(g.Count > 25, vbCrLf & "   … and " & (g.Count - 25) & " more", "")
            If MessageBox.Show(Me, "Remove these shortcuts from Alibre again?" & vbCrLf & vbCrLf & list & vbCrLf & vbCrLf &
                               "Only the ones 3Dconnexion Keys gave. One you have changed in Alibre since is left alone.",
                               Text, MessageBoxButtons.YesNo, MessageBoxIcon.Question) <> DialogResult.Yes Then Return
            Cursor = Cursors.WaitCursor
            Dim n = AlibreShortcuts.RemoveGiven()
            Cursor = Cursors.Default
            MessageBox.Show(Me, n & " shortcut(s) removed from Alibre.", Text, MessageBoxButtons.OK, MessageBoxIcon.Information)
            DialogResult = DialogResult.OK
            Close()
        End Sub

        Private Sub OnSave(sender As Object, e As EventArgs)
            If _chosen.Count = 0 Then
                Close()
                Return
            End If
            Cursor = Cursors.WaitCursor
            Dim done = 0
            For Each x In _chosen
                Try
                    Dim n = AlibreShortcuts.Assign(x.Id, x.Keys, False)
                    If n > 0 Then AlibreShortcuts.RememberGiven(x.Id, x.Keys)
                    AlibreShortcuts.Log("Alibre shortcuts: " & x.Id & " ('" & x.Name & "') -> " & KeyStroke.FromKeys(x.Keys) & " in " & n & " editor(s)")
                    If n > 0 Then done += 1
                Catch ex As Exception
                    AlibreShortcuts.Log("Alibre shortcuts: " & x.Id & " failed: " & ex.Message)
                End Try
            Next
            If done > 0 Then AlibreShortcuts.Save()
            Cursor = Cursors.Default
            AssignedCount = done
            MessageBox.Show(Me, If(done = 0, "Nothing could be assigned - see the add-on log.",
                                   done & " command(s) now have a keyboard shortcut in Alibre."),
                            Text, MessageBoxButtons.OK, If(done = 0, MessageBoxIcon.Warning, MessageBoxIcon.Information))
            DialogResult = DialogResult.OK
            Close()
        End Sub

    End Class

End Namespace
