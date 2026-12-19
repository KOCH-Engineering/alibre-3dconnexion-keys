' KOCH 3Dconnexion Keys - the Usage window: how often each function on your keys is used, per mode
' (c) 2026 KOCH Engineering - MIT License
' Most used first; functions on your keys that were never used last (grey). Reset starts over. Only on this PC.

Imports System.Collections.Generic
Imports System.Drawing
Imports System.Linq
Imports System.Windows.Forms

Namespace Koch3DconnexionKeys

    Public Class UsageForm
        Inherits Form

        Private ReadOnly _settings As Settings
        Private ReadOnly _list As ListView
        Private ReadOnly _total As Label

        Public Sub New(settings As Settings)
            _settings = settings
            Text = "Usage - how often your keys are used"
            Font = Ui.F(9.0F)
            FormBorderStyle = FormBorderStyle.Sizable
            MinimizeBox = False
            StartPosition = FormStartPosition.CenterParent
            ShowInTaskbar = False
            AutoScaleMode = AutoScaleMode.None
            ClientSize = New Size(Ui.Px(560), Ui.Px(520))
            MinimumSize = New Size(Ui.Px(420), Ui.Px(320))
            BackColor = Color.White

            Controls.Add(New Label With {.Location = New Point(Ui.Px(12), Ui.Px(10)), .AutoSize = True,
                .Text = "Presses of each function on your keys and radial menus, per mode." & vbCrLf &
                        "Counted only on this PC - nothing is sent anywhere."})
            _list = New ListView With {.View = View.Details, .FullRowSelect = True, .HeaderStyle = ColumnHeaderStyle.Nonclickable,
                                       .Location = New Point(Ui.Px(12), Ui.Px(52)), .Size = New Size(Ui.Px(536), Ui.Px(412)),
                                       .Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right}
            _list.Columns.Add("Function", Ui.Px(260))
            _list.Columns.Add("Mode", Ui.Px(150))
            _list.Columns.Add("Presses", Ui.Px(100), HorizontalAlignment.Right)
            Controls.Add(_list)

            _total = New Label With {.Location = New Point(Ui.Px(12), Ui.Px(480)), .AutoSize = True, .ForeColor = Color.DimGray,
                                     .Anchor = AnchorStyles.Bottom Or AnchorStyles.Left}
            Controls.Add(_total)
            Dim reset As New Button With {.Text = "Reset…", .Size = New Size(Ui.Px(90), Ui.Px(30)),
                                          .Location = New Point(Ui.Px(362), Ui.Px(476)), .Anchor = AnchorStyles.Bottom Or AnchorStyles.Right}
            AddHandler reset.Click, AddressOf OnReset
            Controls.Add(reset)
            Dim closeBtn As New Button With {.Text = "Close", .Size = New Size(Ui.Px(90), Ui.Px(30)),
                                          .Location = New Point(Ui.Px(458), Ui.Px(476)), .Anchor = AnchorStyles.Bottom Or AnchorStyles.Right}
            AddHandler closeBtn.Click, Sub() Me.Close()
            Controls.Add(closeBtn)
            CancelButton = closeBtn
            Fill()
        End Sub

        Private Sub Fill()
            _list.BeginUpdate()
            _list.Items.Clear()
            Dim counted = Usage.All().Where(Function(t) t.Item3 > 0).ToList()
            Dim seen As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)
            For Each t In counted.OrderByDescending(Function(x) x.Item3).ThenBy(Function(x) x.Item2)
                Dim f = _settings.Find(t.Item2)
                Dim li As New ListViewItem(If(f IsNot Nothing, f.Name, t.Item2))
                li.SubItems.Add(Contexts.Title(t.Item1))
                li.SubItems.Add(CStr(t.Item3))
                _list.Items.Add(li)
                seen.Add(t.Item1 & "|" & t.Item2)
            Next
            ' never used: on a key or radial slot of that mode, but not pressed yet
            For Each mode In Contexts.All
                Dim ids = {"", Contexts.KeyboardSuffix, Contexts.RadialSuffix, Contexts.Radial2Suffix}.
                          SelectMany(Function(sfx)
                                         Dim l As String() = Nothing
                                         Return If(_settings.Layouts.TryGetValue(mode & sfx, l) AndAlso l IsNot Nothing, l, New String() {})
                                     End Function).Where(Function(id) Not String.IsNullOrEmpty(id)).Distinct()
                For Each id In ids
                    If seen.Contains(mode & "|" & id) Then Continue For
                    Dim f = _settings.Find(id)
                    If f Is Nothing Then Continue For
                    Dim li As New ListViewItem(f.Name) With {.ForeColor = Color.Gray}
                    li.SubItems.Add(Contexts.Title(mode))
                    li.SubItems.Add("never")
                    _list.Items.Add(li)
                Next
            Next
            _list.EndUpdate()
            Dim total = counted.Sum(Function(t) t.Item3)
            _total.Text = total & " presses counted"
        End Sub

        Private Sub OnReset(sender As Object, e As EventArgs)
            If MessageBox.Show(Me, "Set all counts back to zero?", Text, MessageBoxButtons.YesNo, MessageBoxIcon.Question) <> DialogResult.Yes Then Return
            Usage.Reset()
            Fill()
        End Sub

    End Class

End Namespace
