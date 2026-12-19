' KOCH 3Dconnexion Keys - Alibre shortcuts, one list per kind of window with tick boxes (try-out, 2026-12-19)
' (c) 2026 KOCH Engineering - MIT License
'
' What you see is what Alibre gets: ticked = the command has a keyboard shortcut in Alibre, or gets one when you
' save. Untick one the add-on gave and it is removed when you save. Tabs like the settings window: Part & Assembly,
' Sheet Metal, Weldment, Drawing - a command in several editors is on several tabs with the same tick.
' Henrik 2026-12-19: the left/right window had too much hidden logic. The old window (ShortcutsForm) is kept so
' we can go back to it.

Imports System.Collections.Generic
Imports System.Drawing
Imports System.Linq
Imports System.Windows.Forms

Namespace Koch3DconnexionKeys

    Public Class ShortcutsTabsForm
        Inherits Form

        Private Class Entry
            Public Name As String
            Public Id As String
            Public Editors As New List(Of String)
            Public HasButton As Boolean
            Public GivenKeys As Keys            ' in Alibre now, given by the add-on (None = not given)
            Public Checked As Boolean
            Public Keys As Keys                 ' shown: the given ones, or the ones proposed
        End Class

        ' tab -> the Alibre editors it shows
        Private ReadOnly _tabEditors As New List(Of Tuple(Of String, String()))() From {
            Tuple.Create("Part & Assembly", {"Design Part Browser", "Design Assembly Browser"}),
            Tuple.Create("Sheet Metal", {"Design Sheet Metal Browser"}),
            Tuple.Create("Weldment", {"Weldments Browser"}),
            Tuple.Create("Drawing", {"Drawing Browser"})}

        Private ReadOnly _all As New List(Of Entry)
        Private ReadOnly _taken As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)
        Private ReadOnly _tabs As TabControl
        Private ReadOnly _lists As New List(Of ListView)
        Private ReadOnly _filter As TextBox
        Private ReadOnly _onlyNoButton As CheckBox
        Private ReadOnly _summary As Label
        Private ReadOnly _found As Label
        Private _tickAll As Button
        Private _untickAll As Button
        Private _filling As Boolean

        Private Shared ReadOnly NewColor As Color = Color.FromArgb(&H18, &H5F, &HA5)
        Private Shared ReadOnly RemoveColor As Color = Color.FromArgb(&HB4, &H3C, &H3C)

        Public Sub New(preselect As IEnumerable(Of String))
            Text = "Alibre shortcuts"
            Font = Ui.F(9.0F)
            FormBorderStyle = FormBorderStyle.Sizable
            MinimizeBox = False
            StartPosition = FormStartPosition.CenterParent
            ShowInTaskbar = False
            AutoScaleMode = AutoScaleMode.None
            ClientSize = New Size(Ui.Px(1000), Ui.Px(600))
            MinimumSize = New Size(Ui.Px(600), Ui.Px(420))
            BackColor = Color.White

            Cursor = Cursors.WaitCursor
            Collect()
            Cursor = Cursors.Default

            Controls.Add(New Label With {
                .Location = New Point(Ui.Px(12), Ui.Px(10)), .Size = New Size(Ui.Px(976), Ui.Px(36)),
                .Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right,
                .Text = "Tick a command to give it a keyboard shortcut in Alibre - then a key can run it. A command on several tabs" & vbCrLf &
                        "gets the same shortcut on all of them. Untick to take it away again. Nothing changes in Alibre until you click Save."})
            Controls.Add(New Label With {.Text = "Search", .Location = New Point(Ui.Px(12), Ui.Px(58)), .AutoSize = True})
            _filter = New TextBox With {.Location = New Point(Ui.Px(64), Ui.Px(54)), .Size = New Size(Ui.Px(200), Ui.Px(24))}
            AddHandler _filter.TextChanged, Sub() FillAll()
            Controls.Add(_filter)
            _onlyNoButton = New CheckBox With {.Text = "Only commands without a ribbon button", .Checked = True,
                                               .Location = New Point(Ui.Px(280), Ui.Px(56)), .AutoSize = True}
            AddHandler _onlyNoButton.CheckedChanged, Sub() FillAll()
            Controls.Add(_onlyNoButton)
            ' while searching: where the matches are (Henrik 2026-12-19)
            _found = New Label With {.Location = New Point(Ui.Px(64), Ui.Px(82)), .AutoSize = True, .ForeColor = NewColor,
                                     .Anchor = AnchorStyles.Top Or AnchorStyles.Left}
            Controls.Add(_found)

            _tabs = New TabControl With {.Location = New Point(Ui.Px(12), Ui.Px(104)), .Size = New Size(Ui.Px(976), Ui.Px(434)),
                                         .Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right,
                                         .DrawMode = TabDrawMode.OwnerDrawFixed, .Padding = New Point(Ui.Px(12), Ui.Px(4))}
            AddHandler _tabs.DrawItem, AddressOf DrawTab
            For Each t In _tabEditors
                Dim page As New TabPage(t.Item1) With {.Tag = t.Item2, .BackColor = Color.White}
                Dim lv As New ListView With {.View = View.Details, .CheckBoxes = True, .FullRowSelect = True, .Dock = DockStyle.Fill,
                                             .HeaderStyle = ColumnHeaderStyle.Nonclickable, .MultiSelect = False, .BorderStyle = BorderStyle.None,
                                             .ShowItemToolTips = True}
                lv.Columns.Add("Command", 100)
                lv.Columns.Add("Shortcut", 100)
                lv.Columns.Add("Status", 100)
                lv.Columns.Add("Same shortcut also on", 100)
                AddHandler lv.ItemChecked, AddressOf OnItemChecked
                AddHandler lv.Resize, Sub(s, e) FitColumns(CType(s, ListView))
                page.Controls.Add(lv)
                _tabs.TabPages.Add(page)
                _lists.Add(lv)
            Next
            Controls.Add(_tabs)

            _tickAll = New Button With {.Text = "Tick all on this tab", .Size = New Size(Ui.Px(140), Ui.Px(30)),
                                             .Location = New Point(Ui.Px(12), Ui.Px(548)), .Anchor = AnchorStyles.Bottom Or AnchorStyles.Left}
            AddHandler _tickAll.Click, Sub() SetAllOnTab(True)
            Controls.Add(_tickAll)
            _untickAll = New Button With {.Text = "Untick all on this tab", .Size = New Size(Ui.Px(150), Ui.Px(30)),
                                               .Location = New Point(Ui.Px(158), Ui.Px(548)), .Anchor = AnchorStyles.Bottom Or AnchorStyles.Left}
            AddHandler _untickAll.Click, Sub() SetAllOnTab(False)
            Controls.Add(_untickAll)
            AddHandler _tabs.SelectedIndexChanged, Sub() UpdateButtons()

            _summary = New Label With {.Location = New Point(Ui.Px(12), Ui.Px(582)), .AutoSize = True, .ForeColor = Color.DimGray,
                                       .Anchor = AnchorStyles.Bottom Or AnchorStyles.Left}
            Controls.Add(_summary)

            Dim cancel As New Button With {.Text = "Cancel", .Size = New Size(Ui.Px(90), Ui.Px(30)),
                                           .Location = New Point(Ui.Px(748), Ui.Px(548)), .Anchor = AnchorStyles.Bottom Or AnchorStyles.Right}
            AddHandler cancel.Click, Sub() Close()
            Controls.Add(cancel)
            CancelButton = cancel
            Dim save As New Button With {.Text = "Save", .Size = New Size(Ui.Px(144), Ui.Px(30)),
                                         .Location = New Point(Ui.Px(844), Ui.Px(548)), .Anchor = AnchorStyles.Bottom Or AnchorStyles.Right,
                                         .BackColor = NewColor, .ForeColor = Color.White, .FlatStyle = FlatStyle.Flat}
            save.FlatAppearance.BorderColor = save.BackColor
            AddHandler save.Click, AddressOf OnSave
            Controls.Add(save)
            ClientSize = New Size(ClientSize.Width, Ui.Px(608))

            ' commands on your keys that need a shortcut: ticked straight away
            If preselect IsNot Nothing Then
                For Each id In preselect
                    Dim e = _all.FirstOrDefault(Function(x) String.Equals(x.Id, id, StringComparison.OrdinalIgnoreCase))
                    If e IsNot Nothing AndAlso Not e.Checked Then SetChecked(e, True)
                Next
            End If
            FillAll()
            AddHandler Shown, Sub()
                                  For Each l In _lists
                                      FitColumns(l)
                                  Next
                              End Sub
        End Sub

        ' ---------------------------------------------------------------- what is there

        Private Sub Collect()
            Dim found = AlibreCommands.Scan()
            Dim onRibbon As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)
            Dim hasKeys As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)
            For Each c In found
                If c.Shortcut <> "" Then
                    _taken.Add(c.Shortcut)
                    hasKeys.Add(c.Id)
                    hasKeys.Add(c.Caption)
                End If
                If c.Page = "" Then Continue For
                onRibbon.Add(c.Id)
                onRibbon.Add(c.Caption)
                For Each it In c.Items
                    Dim t = AlibreCommands.TagOf(it)
                    If t <> "" Then onRibbon.Add(t)
                Next
            Next
            Dim given = AlibreShortcuts.Given()
            Dim keyEditors = _tabEditors.SelectMany(Function(t) t.Item2).ToList()
            For Each id In AlibreShortcuts.AllCommandIds()
                Dim eds = AlibreShortcuts.EditorsFor(id).Where(Function(ed) keyEditors.Contains(ed)).ToList()
                If eds.Count = 0 Then Continue For
                Dim name = AlibreShortcuts.CommandName(id)
                If AlibreShortcuts.NotOffered.Contains(name) Then Continue For
                Dim now = AlibreShortcuts.Lookup(id)
                Dim gk As Keys = Keys.None
                Dim isGiven = given.TryGetValue(id, gk) AndAlso now <> "" AndAlso
                              String.Equals(now, KeyStroke.FromKeys(gk), StringComparison.OrdinalIgnoreCase)
                ' a shortcut someone else gave (you, Alibre) - never touched, not shown
                If now <> "" AndAlso Not isGiven Then Continue For
                If Not isGiven AndAlso (hasKeys.Contains(id) OrElse hasKeys.Contains(name)) Then Continue For
                Dim button = onRibbon.Contains(id) OrElse onRibbon.Contains(name) OrElse ModeMemory.SeenAnywhere(name)
                _all.Add(New Entry With {.Name = name, .Id = id, .Editors = eds, .HasButton = button,
                                         .GivenKeys = If(isGiven, gk, Keys.None), .Checked = isGiven, .Keys = If(isGiven, gk, Keys.None)})
            Next
            AlibreShortcuts.Log("Alibre shortcuts window: " & _all.Count & " commands, " & _all.Where(Function(x) Not x.HasButton).Count() &
                                " without a ribbon button, " & _all.Where(Function(x) x.Checked).Count() & " with a shortcut the add-on gave")
        End Sub

        ' ---------------------------------------------------------------- ticking

        ' the next combination free in every editor this command is in: not in Alibre's table there, not on a ribbon,
        ' not chosen here for another command that shares an editor with it. Drawing and Part can use the same keys.
        Private Function NextFree(e As Entry) As Keys
            For Each k In AlibreShortcuts.Pool()
                If _all.Any(Function(x) x IsNot e AndAlso x.Keys = k AndAlso (x.Checked OrElse x.GivenKeys <> Keys.None) AndAlso
                                        x.Editors.Any(Function(ed) e.Editors.Contains(ed))) Then Continue For
                If _taken.Contains(KeyStroke.FromKeys(k)) Then Continue For
                If AlibreShortcuts.InUse(k, e.Editors) AndAlso Not _all.Any(Function(x) x.GivenKeys = k AndAlso
                                                                         x.Editors.Any(Function(ed) e.Editors.Contains(ed))) Then Continue For
                Return k
            Next
            Return Keys.None
        End Function

        Private Function SetChecked(e As Entry, turnOn As Boolean) As Boolean
            If turnOn = e.Checked Then Return True
            If turnOn Then
                If e.Keys = Keys.None Then
                    Dim k = NextFree(e)
                    If k = Keys.None Then Return False
                    e.Keys = k
                End If
                e.Checked = True
            Else
                e.Checked = False
                If e.GivenKeys = Keys.None Then e.Keys = Keys.None      ' a new one: its keys go back to the pool
            End If
            Return True
        End Function

        Private Sub OnItemChecked(sender As Object, ev As ItemCheckedEventArgs)
            If _filling Then Return
            Dim e = CType(ev.Item.Tag, Entry)
            If Not SetChecked(e, ev.Item.Checked) Then
                MessageBox.Show(Me, "No more free shortcuts in the add-on's set. Give this one a shortcut in Alibre's Keyboard Shortcuts.",
                                Text, MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If
            ' not while the list is still inside its own event
            BeginInvoke(New MethodInvoker(AddressOf FillAll))
        End Sub

        Private Sub SetAllOnTab(turnOn As Boolean)
            Dim lv = _lists(_tabs.SelectedIndex)
            Dim full = False
            For Each li As ListViewItem In lv.Items
                If Not SetChecked(CType(li.Tag, Entry), turnOn) Then full = True
            Next
            If full Then MessageBox.Show(Me, "No more free shortcuts in the add-on's set - not all could be ticked.",
                                         Text, MessageBoxButtons.OK, MessageBoxIcon.Information)
            FillAll()
        End Sub

        ' ---------------------------------------------------------------- showing

        Private Sub FillAll()
            _filling = True
            Dim q = _filter.Text.Trim()
            For i = 0 To _lists.Count - 1
                Dim lv = _lists(i)
                Dim eds = _tabEditors(i).Item2
                Dim top = If(lv.TopItem IsNot Nothing, lv.TopItem.Index, 0)
                lv.BeginUpdate()
                lv.Items.Clear()
                Dim shown = _all.Where(Function(x) x.Editors.Any(Function(ed) eds.Contains(ed))) _
                                .Where(Function(x) Not _onlyNoButton.Checked OrElse Not x.HasButton OrElse x.Checked OrElse x.GivenKeys <> Keys.None) _
                                .Where(Function(x) q = "" OrElse x.Name.IndexOf(q, StringComparison.CurrentCultureIgnoreCase) >= 0) _
                                .OrderBy(Function(x) x.Name, StringComparer.CurrentCultureIgnoreCase).ToList()
                For Each e In shown
                    Dim li As New ListViewItem(e.Name) With {.Tag = e, .Checked = e.Checked, .ToolTipText = e.Name}
                    li.SubItems.Add(If(e.Keys <> Keys.None, KeyStroke.FromKeys(e.Keys), "–"))
                    Dim status = ""
                    If e.GivenKeys <> Keys.None Then
                        status = If(e.Checked, "In Alibre", "Removed")
                        If Not e.Checked Then li.ForeColor = RemoveColor
                    ElseIf e.Checked Then
                        status = "New"
                        li.ForeColor = NewColor
                    End If
                    li.UseItemStyleForSubItems = True
                    li.SubItems.Add(status)
                    ' one command, one tick, one shortcut - its own column says where else it applies (Henrik 2026-12-19)
                    Dim others = _tabEditors.Where(Function(t, j) j <> i AndAlso e.Editors.Any(Function(ed) t.Item2.Contains(ed))).Select(Function(t) t.Item1).ToList()
                    ' the three model tabs together are "all model tabs" - short enough to fit (Henrik 2026-12-19)
                    Dim models = {"Part & Assembly", "Sheet Metal", "Weldment"}
                    Dim here = _tabEditors(i).Item1
                    If models.All(Function(m) others.Contains(m) OrElse m = here) AndAlso models.Where(Function(m) others.Contains(m)).Count() >= 2 Then
                        others = others.Where(Function(o) Not models.Contains(o)).ToList()
                        others.Insert(0, If(models.Contains(here), "the other model tabs", "all model tabs"))
                    End If
                    li.SubItems.Add(String.Join(", ", others))
                    lv.Items.Add(li)
                Next
                FitColumns(lv)
                lv.EndUpdate()
                If lv.Items.Count > 0 Then lv.TopItem = lv.Items(Math.Min(top, lv.Items.Count - 1))
                Dim ticked = shown.Where(Function(x) x.Checked).Count()
                _tabs.TabPages(i).Text = _tabEditors(i).Item1 &
                    If(q <> "", " (" & shown.Count & " found)", "")      ' no tick count in the title - it confused (Henrik 2026-12-19)
            Next
            _filling = False
            ' searching: say where the matches are, and go to a tab that has some if this one has none
            If q = "" Then
                _found.Text = ""
            Else
                Dim hits = Enumerable.Range(0, _lists.Count).Where(Function(i) _lists(i).Items.Count > 0).ToList()
                _found.Text = If(hits.Count = 0, "Not found on any tab",
                                 "Found on: " & String.Join(", ", hits.Select(Function(i) _tabEditors(i).Item1 & " (" & _lists(i).Items.Count & ")")))
                If hits.Count > 0 AndAlso Not hits.Contains(_tabs.SelectedIndex) Then _tabs.SelectedIndex = hits(0)
            End If
            Dim adds = _all.Where(Function(x) x.Checked AndAlso x.GivenKeys = Keys.None).Count()
            Dim removes = _all.Where(Function(x) Not x.Checked AndAlso x.GivenKeys <> Keys.None).Count()
            UpdateButtons()
            _tabs.Invalidate()
            _summary.Text = If(adds = 0 AndAlso removes = 0, "Nothing to save yet.",
                               "Save will add " & adds & " (New) and remove " & removes & " (Removed) shortcut" & If(adds + removes = 1, "", "s") & " in Alibre.")
        End Sub

        ' a tab with ticked commands has a blue title, bold when all on it are ticked (Henrik 2026-12-19)
        Private Sub DrawTab(sender As Object, e As DrawItemEventArgs)
            Dim page = _tabs.TabPages(e.Index)
            Dim items = _lists(e.Index).Items.Cast(Of ListViewItem)().ToList()
            Dim ticked = items.Where(Function(li) li.Checked).Count()
            Dim selected = (e.Index = _tabs.SelectedIndex)
            Using bg As New SolidBrush(If(selected, Color.White, Color.FromArgb(&HF0, &HF0, &HF0)))
                e.Graphics.FillRectangle(bg, e.Bounds)
            End Using
            Dim titleColor = If(ticked > 0, NewColor, SystemColors.ControlText)
            Using f As New Font(_tabs.Font, If(ticked > 0 AndAlso ticked = items.Count, FontStyle.Bold, FontStyle.Regular))
                TextRenderer.DrawText(e.Graphics, page.Text, f, e.Bounds, titleColor,
                                      TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter Or TextFormatFlags.SingleLine Or TextFormatFlags.NoPrefix)
            End Using
        End Sub

        ' grey when there is nothing left to tick / untick on this tab (Henrik 2026-12-19)
        Private Sub UpdateButtons()
            If _tickAll Is Nothing OrElse _tabs.SelectedIndex < 0 Then Return
            Dim items = _lists(_tabs.SelectedIndex).Items.Cast(Of ListViewItem)().ToList()
            _tickAll.Enabled = items.Any(Function(li) Not li.Checked)
            _untickAll.Enabled = items.Any(Function(li) li.Checked)
        End Sub

        Private Shared Sub FitColumns(lv As ListView)
            ' never let a column width bring Alibre down - it runs while the window opens and closes (crash 2026-12-19)
            Try
                ' also called while the window closes and the columns are already gone (Henrik 2026-12-19: crash)
                If lv Is Nothing OrElse lv.IsDisposed OrElse lv.Disposing OrElse lv.Columns.Count < 4 Then Return
                Dim w = lv.ClientSize.Width - SystemInformation.VerticalScrollBarWidth - 2
                If w < 150 Then Return
                ' the command column as wide as its longest name (Alibre has some very long ones), the rest share what is left
                Dim shortcutW = TextRenderer.MeasureText("CTRL+ALT+SHIFT+F12", lv.Font).Width + Ui.Px(16)
                Dim statusW = TextRenderer.MeasureText("In Alibre", lv.Font).Width + Ui.Px(16)
                Dim longest = Ui.Px(150)
                For Each li As ListViewItem In lv.Items
                    longest = Math.Max(longest, TextRenderer.MeasureText(li.Text, lv.Font).Width + Ui.Px(36))   ' + tick box
                Next
                Dim alsoMin = Ui.Px(140)
                lv.Columns(0).Width = Math.Max(Ui.Px(150), Math.Min(longest, w - shortcutW - statusW - alsoMin))
                lv.Columns(1).Width = shortcutW
                lv.Columns(2).Width = statusW
                lv.Columns(3).Width = Math.Max(alsoMin, w - lv.Columns(0).Width - shortcutW - statusW)
            Catch
            End Try
        End Sub

        ' ---------------------------------------------------------------- saving

        Private Sub OnSave(sender As Object, ev As EventArgs)
            Dim adds = _all.Where(Function(x) x.Checked AndAlso x.GivenKeys = Keys.None).ToList()
            Dim removes = _all.Where(Function(x) Not x.Checked AndAlso x.GivenKeys <> Keys.None).Select(Function(x) x.Id).ToList()
            If adds.Count = 0 AndAlso removes.Count = 0 Then
                Close()
                Return
            End If
            Cursor = Cursors.WaitCursor
            Dim removed = If(removes.Count > 0, AlibreShortcuts.RemoveGiven(removes), 0)
            Dim added = 0
            For Each x In adds
                Try
                    Dim n = AlibreShortcuts.Assign(x.Id, x.Keys, False)
                    AlibreShortcuts.Log("Alibre shortcuts: " & x.Id & " ('" & x.Name & "') -> " & KeyStroke.FromKeys(x.Keys) & " in " & n & " editor(s)")
                    If n > 0 Then
                        AlibreShortcuts.RememberGiven(x.Id, x.Keys)
                        added += 1
                    End If
                Catch ex As Exception
                    AlibreShortcuts.Log("Alibre shortcuts: " & x.Id & " failed: " & ex.Message)
                End Try
            Next
            If added > 0 Then AlibreShortcuts.Save()
            Cursor = Cursors.Default
            MessageBox.Show(Me, "Saved in Alibre: " & added & " shortcut" & If(added = 1, "", "s") & " added, " & removed & " removed.",
                            Text, MessageBoxButtons.OK, MessageBoxIcon.Information)
            DialogResult = DialogResult.OK
            Close()
        End Sub

    End Class

End Namespace
