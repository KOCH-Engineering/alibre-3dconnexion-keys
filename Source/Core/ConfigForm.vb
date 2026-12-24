' KOCH 3Dconnexion Keys - the "3Dconnexion Keys" dialog
' (c) 2026 KOCH Engineering - MIT License

Imports System.Collections.Generic
Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Drawing.Text
Imports System.Linq
Imports System.Windows.Forms

Namespace Koch3DconnexionKeys

    Partial Public Class ConfigForm
        Inherits Form

        Private ReadOnly _settings As Settings
        Private _context As String
        Private _selected As Integer = 0
        Private _device As Integer            ' 0 = SpaceMouse Enterprise LCD keys, 1 = Keyboard Pro, 2 = radial menu
        Private _rowsLabel As Label
        Private _modeHint As Label
        Private ReadOnly _hintTip As New ToolTip() With {.ShowAlways = True}
        Private ReadOnly _previewLabel As Label
        Private ReadOnly _previewTip As New ToolTip() With {.ShowAlways = True}

        Private ReadOnly _tabs As New List(Of ContextTab)
        Private ReadOnly _groupTabs As New List(Of ContextTab)
        Private ReadOnly _devices As New List(Of Button)
        Private ReadOnly _sizes As New List(Of Button)
        Private ReadOnly _lcd As LcdPreview
        Private ReadOnly _combos(Contexts.KeyCount - 1) As FunctionPicker
        Private ReadOnly _rows(Contexts.KeyCount - 1) As Panel
        Private ReadOnly _auto As CheckBox
        Private ReadOnly _radial2 As CheckBox
        Private ReadOnly _click As CheckBox
        Private _useCount As CheckBox

        ''' <summary>The mode the tabs show ("Part", "SheetMetalSketch" …) - for the use count.</summary>
        Friend ReadOnly Property ModeShown As String
            Get
                Return _context
            End Get
        End Property
        Private _radial2Button As Button
        Private _now As NowLink          ' only while another mode than Alibre's is shown
        Private ReadOnly _showAll As CheckBox
        Private _loading As Boolean
        ' Alibre commands found in its ribbons that are not (yet) in the catalog
        Private ReadOnly _alibre As New List(Of KeyFunction)
        Private ReadOnly _alibreImages As New Dictionary(Of KeyFunction, FoundCommand)

        Private Shared ReadOnly DefaultItem As String = "(3DxWare default)"
        Private Shared ReadOnly Red As Color = Color.FromArgb(&HC6, &H28, &H28)
        Private Shared ReadOnly Accent As Color = Color.FromArgb(&H18, &H5F, &HA5)
        Private _alibreMode As String
                ' the mode Alibre is in now ("" = no design window)
        Private Shared ReadOnly NowGreen As Color = Color.FromArgb(&H2E, &H9E, &H4F)
        Private Shared ReadOnly AccentBg As Color = Color.FromArgb(&HE6, &HF1, &HFB)

        ''' <summary>Twice a second while this window (or one of its own dialogs) is in front: the mode tab shown, so the
        ''' SpaceMouse can show that layout before it is saved (Henrik 2026-12-12).</summary>
        Public Event PreviewTick(context As String)
        Private ReadOnly _previewTimer As New Timer With {.Interval = 500}

        Friend ReadOnly Property ShownContext As String
            Get
                Return _context
            End Get
        End Property

        Public Sub New(settings As Settings, startContext As String)
            AddHandler _previewTimer.Tick, Sub()
                                                Dim a = Form.ActiveForm
                                                If a IsNot Nothing AndAlso a.GetType().Assembly Is GetType(ConfigForm).Assembly AndAlso
                                                   Not TypeOf a Is Toast Then RaiseEvent PreviewTick(_context)
                                            End Sub
            AddHandler FormClosed, Sub()
                                       _previewTimer.Stop()
                                       _previewTimer.Dispose()
                                   End Sub
            _previewTimer.Start()
            Ui.Refresh(714)       ' Windows' scale now; the window's height at 100 %
            _settings = settings
            _context = If(Contexts.All.Contains(startContext), startContext, "Part")
            _alibreMode = If(Contexts.All.Contains(startContext), startContext, "")

            Text = "3Dconnexion Keys"
            Font = Ui.F(9.0F)
            FormBorderStyle = FormBorderStyle.FixedDialog
            MaximizeBox = False
            MinimizeBox = False
            ' not modal: Alibre can be used (and screenshots taken) while this window is open; it has its own taskbar button
            StartPosition = FormStartPosition.CenterScreen
            ShowInTaskbar = True
            AutoScaleMode = AutoScaleMode.None
            ClientSize = New Size(Ui.Px(760), Ui.Px(714))
            BackColor = Color.White

            ' header
            Dim title As New Label With {.Text = "3Dconnexion Keys", .Font = Ui.F(12.0F, FontStyle.Bold),
                                         .Location = New Point(Ui.Px(20), Ui.Px(14)), .AutoSize = True}
            ' credits block, always visible (top right, against the same right edge as "4 slots" and "Save to devices")
            Dim edge = Ui.Px(740)
            Dim textPad = Ui.Px(3)      ' the empty space a label keeps after its text
            Dim by = Ui.Px(4)
            Dim brandTip As New ToolTip() With {.ShowAlways = True}
            Dim openLinkedIn As LinkLabelLinkClickedEventHandler =
                Sub(snd, ev)
                    Try
                        Diagnostics.Process.Start("https://www.linkedin.com/in/henrikjkoch/")
                    Catch
                    End Try
                End Sub
            Dim logo As New LogoBox()
            logo.Location = New Point(edge - logo.Width, by)
            AddHandler logo.Click, Sub()
                                       Using ab As New AboutForm()
                                           ab.ShowDialog(Me)
                                       End Using
                                   End Sub
            brandTip.SetToolTip(logo, "About KOCH 3Dconnexion Keys")
            Controls.Add(logo)
            by = logo.Bottom + Ui.Px(1)
            For Each ln In {"Henrik J. Koch", "Denmark © " & Ui.Years(Date.Now)}
                Dim f = Ui.F(8.25F)
                Dim lk As New LinkLabel With {.Text = ln, .Font = f, .AutoSize = True,
                                              .LinkBehavior = LinkBehavior.HoverUnderline,
                                              .LinkColor = Accent, .ActiveLinkColor = Accent,
                                              .ForeColor = Color.Gray}
                Dim right = edge
                Select Case ln
                    Case "Henrik J. Koch"
                        AddHandler lk.LinkClicked, openLinkedIn
                        brandTip.SetToolTip(lk, "Open LinkedIn")
                        ' small icon right of the name: linkedin.png in the add-on folder if present, else a generic "open link" glyph
                        Dim isz = Ui.Px(14)
                        right = edge - isz - Ui.Px(4)
                        Dim pic As New PictureBox With {.Size = New Size(isz, isz), .Cursor = Cursors.Hand,
                                                        .Location = New Point(edge - isz, by + (lk.GetPreferredSize(Size.Empty).Height - isz) \ 2),
                                                        .Image = LinkIcon(Ui.Px(14)), .SizeMode = PictureBoxSizeMode.Zoom}
                        AddHandler pic.Click, Sub() openLinkedIn(pic, Nothing)
                        brandTip.SetToolTip(pic, "Open LinkedIn")
                        Controls.Add(pic)
                    Case Else
                        lk.LinkArea = New LinkArea(0, 0)
                End Select
                lk.Location = New Point(right + textPad - lk.PreferredWidth, by)
                Controls.Add(lk)
                ' under the label's real height: Windows makes it higher than the text, and it covered the top of the next line
                by = Math.Max(lk.Bottom, by + lk.GetPreferredSize(Size.Empty).Height)
            Next
            Controls.Add(title)

            ' 0.13: top-level tabs for Alibre's document kinds (Part & Assembly = the window as before, Sheet Metal, Weldment)
            Dim gx = Ui.Px(20)
            For Each grp In Contexts.Groups
                Dim gt As New ContextTab With {.Text = grp, .Size = New Size(If(grp = "Part & Assembly", Ui.Px(190), Ui.Px(160)), Ui.Px(34)),
                                               .Location = New Point(gx, Ui.Px(45)), .Tag = grp, .Icon = If(grp = "Part & Assembly", "Part", Contexts.All.First(Function(c) Contexts.GroupOf(c) = grp))}
                AddHandler gt.Click, AddressOf OnGroup
                _groupTabs.Add(gt)
                Controls.Add(gt)
                gx += gt.Width + Ui.Px(2)
            Next
            Controls.Add(New Label With {.BackColor = Color.Gainsboro, .Location = New Point(Ui.Px(20), Ui.Px(45) + Ui.Px(34)), .Size = New Size(Ui.Px(720), 1)})
            ' context: tabs with a blue bar under the chosen one (what Alibre window the layout is for)
            For Each c In Contexts.All
                Dim tab As New ContextTab With {.Text = Contexts.ModeTab(c), .Icon = If(c.EndsWith("Sketch"), "Sketch", c),
                                                .Size = New Size(Ui.Px(128), Ui.Px(34)), .Location = New Point(Ui.Px(20), Ui.Px(83)), .Tag = c,
                                                .IsAlibreMode = (c = _alibreMode)}
                AddHandler tab.Click, AddressOf OnTab
                _tabs.Add(tab)
                Controls.Add(tab)
            Next
            Controls.Add(New Label With {.BackColor = Color.Gainsboro, .Location = New Point(Ui.Px(20), Ui.Px(83) + Ui.Px(34)), .Size = New Size(Ui.Px(720), 1)})
            _now = New NowLink With {.Visible = False}
            AddHandler _now.Click, Sub()
                                       Dim m = _alibreMode
                                       Dim target = _tabs.FirstOrDefault(Function(t) CStr(t.Tag) = m)
                                       If target IsNot Nothing Then OnTab(target, EventArgs.Empty)
                                   End Sub
            Controls.Add(_now)
            ShowGroup()
            SetAlibreMode(_alibreMode)

            ' device: small segmented buttons (what the layout is written to)
            Dim hasMouse, hasKeyboard As Boolean
            DxWareProfile.DetectDevices(hasMouse, hasKeyboard)
            Dim unknown = Not hasMouse AndAlso Not hasKeyboard
            If unknown Then hasMouse = True : hasKeyboard = True
            _device = If(unknown, 2, If(hasMouse, 0, 1))
            Dim devTip As New ToolTip() With {.ShowAlways = True}
            Controls.Add(New Label With {.Text = "Device", .ForeColor = Color.DimGray, .AutoSize = True, .Location = New Point(Ui.Px(20), Ui.Px(133))})
            Dim dx = Ui.Px(68)
            For d = 0 To 3
                If (d = 0 AndAlso Not hasMouse) OrElse (d = 1 AndAlso Not hasKeyboard) Then Continue For
                Dim devFont As Font = Ui.F(8.5F)
                Dim devText = {"SpaceMouse Enterprise", "Keyboard Pro", "Radial menu", "Radial menu 2"}(d)
                ' sized from the text: with larger text scaling a fixed width cut it off ("SpaceMouse Enterpr")
                Dim devSize = TextRenderer.MeasureText(devText, devFont)
                Dim b As New Button With {.Text = devText,
                                          .FlatStyle = FlatStyle.Flat, .Size = New Size(DeviceIconSize(d).Width + Ui.Px(6) + devSize.Width + Ui.Px(12), Ui.Px(32)),
                                          .Location = New Point(dx, Ui.Px(125)),
                                          .Tag = d, .Font = devFont, .Cursor = Cursors.Hand, .TabStop = False}
                b.FlatAppearance.BorderColor = Color.Silver
                AddHandler b.Click, AddressOf OnDevice
                ' icon and text drawn here, each centred on its own: the button's own image placement put the icon low and
                ' against the text (Henrik's screenshot 2026-12-15)
                b.AccessibleName = devText
                b.Text = ""
                Dim label = devText
                AddHandler b.Paint, Sub(sender, pe)
                                        Dim btn = CType(sender, Button)
                                        Dim tw = TextRenderer.MeasureText(pe.Graphics, label, btn.Font, Size.Empty, TextFormatFlags.NoPadding).Width
                                        Dim isz = DeviceIconSize(CInt(btn.Tag)), gap = Ui.Px(6)
                                        Dim x0 = (btn.Width - (isz.Width + gap + tw)) \ 2
                                        DrawDevice(pe.Graphics, CInt(btn.Tag), New Rectangle(x0, (btn.Height - isz.Height) \ 2, isz.Width, isz.Height))
                                        TextRenderer.DrawText(pe.Graphics, label, btn.Font, New Rectangle(x0 + isz.Width + gap, 0, tw + 2, btn.Height), btn.ForeColor,
                                                              TextFormatFlags.VerticalCenter Or TextFormatFlags.Left Or TextFormatFlags.NoPadding Or TextFormatFlags.SingleLine)
                                    End Sub
                If d = 2 Then devTip.SetToolTip(b, "8 functions around the cursor, opened with the MENU button of any SpaceMouse" & vbCrLf &
                                                   "(left button on the SpaceMouse Compact, MENU key on Pro and Enterprise)")
                If d = 3 Then
                    devTip.SetToolTip(b, "A second radial menu on the right button of a SpaceMouse Compact or Wireless" & vbCrLf &
                                         "(instead of Fit) - turn it on with the tick box at the bottom")
                    b.Visible = _settings.Radial2
                    _radial2Button = b
                End If
                _devices.Add(b)
                Controls.Add(b)
                dx += b.Width - 1     ' borders overlap: one segmented control
            Next
            ' radial menu only: 8 slots or 4 bigger ones
            ' placed from the right edge, so they are always inside the window (they used to follow the device buttons, also the
            ' hidden "Radial menu 2", and left the window with larger text - seen in the forum, 0.13.0)
            Dim sx = Ui.Px(740)
            For Each n In {4, 8}
                Dim szFont As Font = Ui.F(8.5F)
                Dim szSize = TextRenderer.MeasureText(n & " slots", szFont)
                Dim b As New Button With {.Text = n & " slots", .FlatStyle = FlatStyle.Flat,
                                          .Size = New Size(szSize.Width + Ui.Px(10), Ui.Px(32)),
                                          .Location = New Point(sx, Ui.Px(125)), .Tag = n, .Font = szFont,
                                          .Cursor = Cursors.Hand, .TabStop = False, .Visible = False}
                sx -= b.Width
                b.Left = sx
                sx += 1               ' borders overlap
                b.FlatAppearance.BorderColor = Color.Silver
                AddHandler b.Click, AddressOf OnRadialSize
                devTip.SetToolTip(b, If(n = 8, "8 slots in this mode: more functions", "4 slots in this mode: bigger targets, easier to choose by tilting the cap"))
                _sizes.Insert(0, b)
                Controls.Add(b)
            Next
            StyleSelectors()

            ' key preview
            _previewLabel = New Label With {.ForeColor = Color.DimGray, .Location = New Point(Ui.Px(20), Ui.Px(164)), .AutoSize = True,
                                            .MaximumSize = New Size(Ui.Px(500), Ui.Px(17)), .AutoEllipsis = True}  ' one line: a 2nd line covered slot 1's name in the radial (forum 2026-12-19)
            Controls.Add(_previewLabel)
            ' use count: a small grey number on each key, and the Usage window (Henrik 2026-12-19: "not too prominent")
            _useCount = New CheckBox With {.Text = "Show use count", .AutoSize = True, .Checked = _settings.ShowUseCount,
                                           .Location = New Point(Ui.Px(530), Ui.Px(162)), .ForeColor = BadgeText}
            AddHandler _useCount.CheckedChanged, Sub()
                                                     _settings.ShowUseCount = _useCount.Checked
                                                     _lcd.Invalidate()
                                                 End Sub
            Controls.Add(_useCount)
            ' the tick box in the badge's own colours - it belongs to the badges on the keys, without a number that makes
            ' you wonder what it counts (Henrik 2026-12-19)
            _useCount.BackColor = BadgeBack
            _useCount.Padding = New Padding(Ui.Px(4), Ui.Px(1), Ui.Px(4), Ui.Px(1))
            AddHandler _useCount.Paint, Sub(snd, pe)
                                            Using pen As New Pen(BadgeBorder)
                                                pe.Graphics.DrawRectangle(pen, 0, 0, _useCount.Width - 1, _useCount.Height - 1)
                                            End Using
                                        End Sub
            Dim usageLink As New LinkLabel With {.Text = "Usage…", .AutoSize = True, .Location = New Point(Ui.Px(672), Ui.Px(164))}
            AddHandler usageLink.LinkClicked, Sub()
                                                  Using dlg As New UsageForm(_settings)
                                                      dlg.ShowDialog(Me)
                                                  End Using
                                                  _lcd.Invalidate()
                                              End Sub
            Controls.Add(usageLink)
            _lcd = New LcdPreview(Me) With {.Location = New Point(Ui.Px(20), Ui.Px(184)), .Size = New Size(Ui.Px(720), Ui.Px(150))}
            Controls.Add(_lcd)

            ' 12 rows in two columns: keys 1-6 left, 7-12 right
            _rowsLabel = New Label With {.Text = "Function per key", .ForeColor = Color.DimGray,
                                         .Location = New Point(Ui.Px(20), Ui.Px(346)), .AutoSize = True}
            Controls.Add(_rowsLabel)
            _modeHint = New Label With {.ForeColor = Color.FromArgb(&HB4, &H5F, &H6), .AutoSize = True, .Visible = False}
            Controls.Add(_modeHint)
            ' the lists show only functions for this mode (and general ones); tick to see the other modes' too
            _showAll = New CheckBox With {.Text = "Show all functions", .ForeColor = Color.DimGray, .AutoSize = True,
                                          .Location = New Point(Ui.Px(540), Ui.Px(344)), .TabStop = False}
            AddHandler _showAll.CheckedChanged, Sub(s, e) LoadContext()
            Dim allTip As New ToolTip() With {.ShowAlways = True}
            allTip.SetToolTip(_showAll, "Off: only functions that work in this mode, plus your own and general ones." & vbCrLf &
                                        "On: all functions; those that don't work in this mode are marked (they give a warning if used here).")
            Controls.Add(_showAll)
            For i = 0 To Contexts.KeyCount - 1
                Dim row As New Panel With {.Size = New Size(Ui.Px(356), Ui.Px(36))}
                Dim lbl As New Label With {.Text = "Key", .Location = New Point(Ui.Px(4), Ui.Px(10)), .AutoSize = True, .ForeColor = Color.DimGray}
                Dim num As New Label With {.Text = CStr(i + 1), .Location = New Point(Ui.Px(30), Ui.Px(10)), .AutoSize = True,
                                           .ForeColor = Red, .Font = New Font(Font, FontStyle.Bold)}
                Dim keyIx = i
                Dim cb As New FunctionPicker With {.Location = New Point(Ui.Px(54), Ui.Px(6)), .Size = New Size(Ui.Px(230), Ui.Px(24)), .Tag = i}
                cb.Drawer = Sub(g, r, item, sel, inList, fnt) DrawChoice(g, r, item, sel, inList, fnt, keyIx)
                AddHandler cb.SelectionChanged, AddressOf OnCombo
                AddHandler cb.Enter, Sub(s, e) SelectKey(CInt(CType(s, Control).Tag), False)
                Dim icon As New Button With {.Text = "", .Size = New Size(Ui.Px(32), Ui.Px(26)), .Location = New Point(Ui.Px(318), Ui.Px(5)), .Tag = i,
                                             .FlatStyle = FlatStyle.Flat}
                icon.FlatAppearance.BorderColor = Color.Silver
                AddHandler icon.Click, AddressOf OnPickIcon
                Dim tip As New ToolTip() With {.ShowAlways = True}
                tip.SetToolTip(icon, "Pick an icon for this function")
                ' clear this key/slot (back to 3DxWare's default, or an empty radial slot)
                Dim clr As New Button With {.Text = "✕", .Size = New Size(Ui.Px(26), Ui.Px(26)), .Location = New Point(Ui.Px(288), Ui.Px(5)), .Tag = i,
                                            .FlatStyle = FlatStyle.Flat, .ForeColor = Color.Gray, .Font = Ui.F(8.0F),
                                            .TabStop = False, .Cursor = Cursors.Hand}
                clr.FlatAppearance.BorderSize = 0
                clr.FlatAppearance.MouseOverBackColor = Color.FromArgb(&HFB, &HE4, &HE4)
                AddHandler clr.Click, Sub(s, e) ClearKey(CInt(CType(s, Control).Tag))
                tip.SetToolTip(clr, "Clear this key (Delete)")
                row.Controls.Add(lbl) : row.Controls.Add(num) : row.Controls.Add(cb) : row.Controls.Add(clr) : row.Controls.Add(icon)
                _combos(i) = cb
                _rows(i) = row
                Controls.Add(row)
            Next

            _auto = New CheckBox With {.Text = "Switch layout automatically with the active Alibre window",
                                       .Location = New Point(Ui.Px(22), Ui.Px(600)), .AutoSize = True, .Checked = _settings.AutoSwitch}
            Controls.Add(_auto)
            _radial2 = New CheckBox With {.Text = "Radial menu 2 on the right button", .Location = New Point(Ui.Px(380), Ui.Px(600)),
                                          .AutoSize = True, .Checked = _settings.Radial2}
            Dim r2Tip As New ToolTip() With {.ShowAlways = True}
            r2Tip.SetToolTip(_radial2, "SpaceMouse Compact and Wireless: the right button opens a second radial menu" & vbCrLf &
                                       "(one per mode) instead of Fit. Off: the right button is Fit as before.")
            AddHandler _radial2.CheckedChanged, AddressOf OnRadial2
            Controls.Add(_radial2)
            ' a click when a key is pressed - ticking it plays one, so you hear what you get (Henrik 2026-12-19)
            _click = New CheckBox With {.Text = "Click sound", .Location = New Point(Ui.Px(620), Ui.Px(600)),
                                        .AutoSize = True, .Checked = _settings.ClickSound}
            r2Tip.SetToolTip(_click, "A short click each time a SpaceMouse key or radial menu slot is pressed")
            AddHandler _click.CheckedChanged, Sub()
                                                  If _click.Checked Then
                                                      Dim was = KeySound.Enabled
                                                      KeySound.Enabled = True
                                                      KeySound.Play()
                                                      KeySound.Enabled = was
                                                  End If
                                              End Sub
            Controls.Add(_click)

            Dim profile As New Label With {.Text = "3DxWare profile: " & DxWareProfile.FindProfile(), .ForeColor = Color.Gray,
                                           .Location = New Point(Ui.Px(22), Ui.Px(626)), .Size = New Size(Ui.Px(720), Ui.Px(18)), .AutoEllipsis = True}
            Controls.Add(profile)

            ' the season greeting (Greeting.vb) - only 1 December to 6 January; the keys play the tunes, not this list
            If Greeting.InSeason(Date.Today) Then
                profile.Width = Ui.Px(430)
                Dim gl As New Label With {.Text = "Greeting:", .AutoSize = True, .Location = New Point(Ui.Px(470), Ui.Px(626))}
                Controls.Add(gl)
                _greeting = New ComboBox With {.DropDownStyle = ComboBoxStyle.DropDownList, .Location = New Point(Ui.Px(530), Ui.Px(622)), .Width = Ui.Px(100)}
                _greeting.Items.AddRange({"Off", "Christmas", "New Year"})
                _greeting.SelectedIndex = If(_settings.Greeting = Greeting.Christmas, 1, If(_settings.Greeting = Greeting.NewYear, 2, 0))
                r2Tip.SetToolTip(_greeting, "A Christmas or New Year greeting on the SpaceMouse until 6 January:" & vbCrLf &
                                            "twelve small pictures on the Enterprise's keys (or eight in the radial menu)," & vbCrLf &
                                            "each key plays a tune; Sound off stops it, Back to work brings your own keys back." & vbCrLf & "Christmas turns into New Year on 30 December." & vbCrLf & "Off: your own keys are back.")
                Controls.Add(_greeting)
                ' the invitation again, for whoever wants it (Henrik 2026-12-24)
                Dim again As New LinkLabel With {.Text = "Show greeting", .AutoSize = True, .Location = New Point(Ui.Px(638), Ui.Px(626))}
                r2Tip.SetToolTip(again, "Show the season greeting's speech bubble again")
                AddHandler again.LinkClicked, Sub() Greeting.ShowBubbleAgain?.Invoke(Nothing)
                AddHandler Greeting.Changed, AddressOf OnGreetingChanged
                AddHandler FormClosed, Sub() RemoveHandler Greeting.Changed, AddressOf OnGreetingChanged
                Controls.Add(again)
            End If

            ' bottom buttons
            Dim sep As New Label With {.BorderStyle = BorderStyle.Fixed3D, .Location = New Point(Ui.Px(20), Ui.Px(652)), .Size = New Size(Ui.Px(720), Ui.Px(2))}
            Controls.Add(sep)
            Dim edit = MakeButton("Edit functions…", Ui.Px(20), Ui.Px(666), Ui.Px(120))
            Dim imp = MakeButton("Import layout…", Ui.Px(146), Ui.Px(666), Ui.Px(112))
            Dim exp = MakeButton("Export layout…", Ui.Px(264), Ui.Px(666), Ui.Px(112))
            ' commands only in a right-click menu get a free shortcut in Alibre, so a key can press it (Henrik 2026-12-18)
            Dim asc = MakeButton("Alibre shortcuts…", Ui.Px(382), Ui.Px(666), Ui.Px(112))
            AddHandler asc.Click, AddressOf OnAlibreShortcuts
            Dim cancel = MakeButton("Cancel", Ui.Px(500), Ui.Px(666), Ui.Px(90))
            Dim save = MakeButton("Save to devices", Ui.Px(596), Ui.Px(666), Ui.Px(144))
            ' the one action that saves: solid blue - the same blue as the chosen tab and device, at full strength
            ' (Henrik 2026-12-15: the chosen device and Save to devices belong together)
            save.BackColor = Accent
            save.ForeColor = Color.White
            save.FlatStyle = FlatStyle.Flat
            save.FlatAppearance.BorderColor = Accent
            save.FlatAppearance.MouseOverBackColor = ControlPaint.Dark(Accent, 0.1F)
            AddHandler edit.Click, AddressOf OnEditFunctions
            AddHandler imp.Click, AddressOf OnImport
            AddHandler exp.Click, AddressOf OnExport
            AddHandler cancel.Click, Sub()
                                         DialogResult = DialogResult.Cancel
                                         Close()
                                     End Sub
            AddHandler save.Click, AddressOf OnSave
            CancelButton = cancel

            ScanAlibre()
            LoadContext()
        End Sub

        ' ribbon place of each Alibre command: caption or command name -> "Tab / Group"
        Private ReadOnly _placeOf As New Dictionary(Of String, String)(StringComparer.OrdinalIgnoreCase)        ' by ribbon name
        Private ReadOnly _placeOfCommand As New Dictionary(Of String, String)(StringComparer.Ordinal)        ' by Alibre's command

        Private Function PlaceOf(f As KeyFunction) As String()
            Dim p As String = Nothing
            If Not String.IsNullOrEmpty(f.Command) Then
                ' by Alibre's command only: several commands share a name on the ribbon ("Fillet" on Model and on
                ' 2D Sketch), so a menu item called "Fillet" must not borrow the sketch Fillet's place
                If _placeOfCommand.TryGetValue(f.Command, p) Then Return p.Split(New String() {" / "}, 2, StringSplitOptions.None)
                Return {"", ""}
            End If
            If _placeOf.TryGetValue(f.Name.Trim(), p) Then Return p.Split(New String() {" / "}, 2, StringSplitOptions.None)
            Return {"", ""}
        End Function

        Private Sub ScanAlibre()
            Try
                Cursor = Cursors.WaitCursor
                Dim found = AlibreCommands.ScanCached()
                For Each line In AlibreCommands.LastReport
                    Diag.Log("Scan: " & line)
                Next
                For Each c In found
                    If c.Page <> "" Then
                        If Not _placeOf.ContainsKey(c.Caption) Then _placeOf(c.Caption) = c.Page
                        If c.Id <> "" AndAlso Not _placeOfCommand.ContainsKey(c.Id) Then _placeOfCommand(c.Id) = c.Page
                    End If
                Next
                BuiltInNames.TieToAlibre(_settings, found)     ' built-in functions tied to their Alibre command: listed once
                BuiltInNames.MergeCopies(_settings)
                ' the same command under another name - e.g. the built-in "Boss Extrude" (Ctrl+Alt+B) is Alibre's
                ' "Extrude Boss": keep one, and tie the built-in one to Alibre's command (its ribbon place and icon)
                Dim byShortcut As New Dictionary(Of String, KeyFunction)(StringComparer.OrdinalIgnoreCase)
                For Each f In _settings.Functions
                    If Not String.IsNullOrWhiteSpace(f.Shortcut) AndAlso Not byShortcut.ContainsKey(f.Shortcut.Trim()) Then byShortcut(f.Shortcut.Trim()) = f
                Next
                ' functions already in the user's catalog, by Alibre's command: one entry, with the ribbon's name
                Dim byCommand As New Dictionary(Of String, KeyFunction)(StringComparer.OrdinalIgnoreCase)
                For Each f In _settings.Functions
                    If Not String.IsNullOrWhiteSpace(f.Command) AndAlso Not byCommand.ContainsKey(f.Command) Then byCommand(f.Command) = f
                Next
                Dim renamed = 0
                For Each c In found
                    Dim mine As KeyFunction = Nothing
                    If c.Id <> "" AndAlso byCommand.TryGetValue(c.Id, mine) Then
                        If c.Page <> "" AndAlso mine.Id.StartsWith("alibre_") AndAlso mine.Name <> c.Caption Then
                            mine.Name = c.Caption ' e.g. "Sketch Fillet" -> "Fillet", "Deactivate Sketch Mode" -> "Deactivate Sketch"
                            renamed += 1
                        End If
                        Continue For
                    End If
                    ' Alibre's hidden copies (never visible to the user) are not offered at all - a ribbon button does the same
                    ' ... unless Alibre can give it a keyboard shortcut (a right-click menu command such as Edit Part/Subassembly):
                    ' with a shortcut a key can run it. Shown normally once it has one, else under "Show all" (Henrik 2026-12-18)
                    If AlibreCommands.HiddenOnly(c) AndAlso AlibreShortcuts.Resolve(c.Id, c.Caption) = "" Then Continue For
                    ' (no longer skipped by name: with the ribbon's names, different commands can share one - "Fillet")
                    Dim same As KeyFunction = Nothing
                    If c.Shortcut <> "" AndAlso byShortcut.TryGetValue(c.Shortcut.Trim(), same) Then
                        If String.IsNullOrWhiteSpace(same.Command) Then same.Command = c.Id
                        Continue For
                    End If
                    Dim kf As New KeyFunction With {
                        .Id = "alibre_" & System.Text.RegularExpressions.Regex.Replace(c.Id, "[^A-Za-z0-9_]", "_"),
                        .Name = c.Caption, .Shortcut = c.Shortcut, .Category = AlibreCommands.GuessCategory(c), .Command = c.Id}
                    _alibre.Add(kf)
                    _alibreImages(kf) = c
                Next
                renamed += BuiltInNames.Localize(_settings, found)
                If renamed > 0 Then Diag.Log("Names: " & renamed & " of your functions now use the name on Alibre's ribbon")
            Catch ex As Exception
                Diag.Log("Scan failed: " & ex.ToString())
            Finally
                Cursor = Cursors.Default
            End Try
        End Sub

        ''' <summary>Icon for a catalog function or a not-yet-imported Alibre command.</summary>
        Friend Function IconFor(f As KeyFunction, size As Integer) As Bitmap
            Dim fc As FoundCommand = Nothing
            Dim img As Bitmap = Nothing
            If _alibreImages.TryGetValue(f, fc) Then img = fc.Image
            If img IsNot Nothing Then
                Dim b As New Bitmap(size, size)
                Using g = Graphics.FromImage(b)
                    g.InterpolationMode = InterpolationMode.HighQualityBicubic
                    g.DrawImage(img, New Rectangle(0, 0, size, size))
                End Using
                Return b
            End If
            Return Icons.Render(f, size)
        End Function

        ' Moves an Alibre command into the catalog (with its icon) when it is chosen
        Private Sub Adopt(f As KeyFunction)
            If Not _alibre.Contains(f) Then Return
            _alibre.Remove(f)
            Dim fc As FoundCommand = Nothing
            If _alibreImages.TryGetValue(f, fc) AndAlso fc.Image IsNot Nothing Then
                Dim img = fc.Image
                Try
                    IO.Directory.CreateDirectory(Settings.IconFolder)
                    img.Save(IO.Path.Combine(Settings.IconFolder, f.Id & ".png"), Imaging.ImageFormat.Png)
                    f.Icon = f.Id & ".png"
                Catch
                End Try
                _alibreImages.Remove(f)
            End If
            If _settings.Find(f.Id) Is Nothing Then _settings.Functions.Add(f)
        End Sub

        ''' <summary>Right-click menu commands that run by their Alibre shortcut (teal: neither the blue nor the amber in use).</summary>
        Friend Shared ReadOnly MenuKeysColor As Color = Color.FromArgb(&HF, &H7B, &H6C)

        Private Sub DrawChoice(g As Graphics, r As Rectangle, item As Object, selected As Boolean, inList As Boolean, fnt As Font, keyIx As Integer)
            If TypeOf item Is PickerHeader Then
                Using bg As New SolidBrush(Color.FromArgb(&HF0, &HF3, &HF7))
                    g.FillRectangle(bg, r)
                End Using
                Using hf As New Font(fnt, FontStyle.Bold)
                    TextRenderer.DrawText(g, item.ToString(), hf, New Rectangle(r.X + Ui.Px(6), r.Y, r.Width - Ui.Px(8), r.Height), Accent,
                                          TextFormatFlags.VerticalCenter Or TextFormatFlags.Left Or TextFormatFlags.EndEllipsis)
                End Using
                Return
            End If
            Dim f = TryCast(item, KeyFunction)
            Dim fore = If(selected, SystemColors.HighlightText, SystemColors.WindowText)
            Dim dim_ = If(selected, SystemColors.HighlightText, Color.Gray)
            ' in the list, functions already on another key in this layout get a light amber background and the key number
            Dim usedOn = -1
            If f IsNot Nothing AndAlso inList Then
                Dim l = CurrentLayout
                For k = 0 To SlotCount - 1
                    If k <> keyIx AndAlso l(k) = f.Id Then
                        usedOn = k
                        Exit For
                    End If
                Next
            End If
            If usedOn >= 0 AndAlso Not selected Then
                Using bg As New SolidBrush(Color.FromArgb(&HFA, &HEE, &HDA))
                    g.FillRectangle(bg, r)
                End Using
            End If
            If f Is Nothing Then
                ' in the open list the first line says what picking it does; in the closed box it shows the state
                Dim txt = If(inList, If(RadialMode, "✕  Clear this slot (empty)", "✕  Clear this key (3DxWare default)"),
                             If(RadialMode, "(empty)", item.ToString()))
                TextRenderer.DrawText(g, txt, fnt, New Rectangle(r.X + Ui.Px(26), r.Y, r.Width - Ui.Px(26), r.Height), dim_,
                                      TextFormatFlags.VerticalCenter Or TextFormatFlags.Left)
                Return
            End If
            Using icon = IconFor(f, Ui.Px(18))
                g.DrawImage(icon, New Rectangle(r.X + Ui.Px(3), r.Y + (r.Height - icon.Height) \ 2, icon.Width, icon.Height))
            End Using
            Dim noKey = String.IsNullOrWhiteSpace(f.Shortcut)
            Dim right = If(noKey, If(Runnable(f), "run by add-on", "(not found)"), f.Shortcut)
            ' a right-click menu command run by its shortcut in Alibre's table: its own colour (Henrik 2026-12-18)
            Dim viaAlibre = noKey AndAlso MenuWithKeys(f)
            If viaAlibre Then
                right = AlibreKeysOf(f.Command) & " in Alibre"
                If Not selected Then
                    fore = MenuKeysColor
                    dim_ = MenuKeysColor
                End If
            End If
            If OtherContext(f) Then right = "(" & If(Contexts.All.Contains(f.Category) AndAlso f.Category <> Contexts.Base(_context), f.Category, "not in " & Contexts.Title(_context)) & ")  ·  " & right
            ' the ribbon tab it sits on: two commands can have the same name on the ribbon ("Fillet" on Model and on 2D Sketch)
            Dim tabName = PlaceOf(f)(0)
            If inList AndAlso tabName <> "" Then right = tabName & "  ·  " & right
            If usedOn >= 0 Then right = If(RadialMode, "slot ", "key ") & (usedOn + 1) & "  ·  " & right
            Dim rw = TextRenderer.MeasureText(right, fnt).Width + Ui.Px(6)
            ' in the closed box a long note ("(not in Part)") must not cover the icon: at least the icon and a little of the name stay
            rw = Math.Min(rw, r.Width - Ui.Px(26 + 24))
            TextRenderer.DrawText(g, f.Name, fnt, New Rectangle(r.X + Ui.Px(26), r.Y, r.Width - Ui.Px(26) - rw, r.Height),
                                  If(noKey AndAlso Not Runnable(f), dim_, fore), TextFormatFlags.VerticalCenter Or TextFormatFlags.Left Or TextFormatFlags.EndEllipsis)
            TextRenderer.DrawText(g, right, fnt, New Rectangle(r.Right - rw, r.Y, rw - 2, r.Height), dim_,
                                  TextFormatFlags.VerticalCenter Or TextFormatFlags.Right Or TextFormatFlags.EndEllipsis)
        End Sub

        ' A Part command in the Assembly list etc. - still allowed (e.g. editing a part inside an assembly), only marked
        ' learned from Alibre when the mode has been seen, else guessed from the function's category
        Friend Function OtherContext(f As KeyFunction) As Boolean
            Dim w = ModeMemory.Works(_context, f)
            If w.HasValue Then Return Not w.Value
            Return f.Category <> "General" AndAlso f.Category <> "" AndAlso f.Category <> Contexts.Base(_context)
        End Function

        ''' <summary>One of Alibre's commands that is only in its hidden menus (not on a ribbon tab) - usually a duplicate.</summary>
        Private Function HiddenMenuOnly(f As KeyFunction) As Boolean
            Return _alibre.Contains(f) AndAlso PlaceOf(f)(0) = "" AndAlso AlibreKeysOf(f.Command) = ""
        End Function

        Private ReadOnly _alibreKeys As New Dictionary(Of String, String)(StringComparer.OrdinalIgnoreCase)

        ''' <summary>The shortcut Alibre's Keyboard Shortcuts table has for one of its commands (item id), or "".</summary>
        Friend Function AlibreKeysOf(commandId As String) As String
            If String.IsNullOrWhiteSpace(commandId) Then Return ""
            Dim sc As String = Nothing
            If Not _alibreKeys.TryGetValue(commandId, sc) Then
                sc = ""
                Try
                    sc = AlibreShortcuts.Lookup(AlibreShortcuts.Resolve(commandId, commandId))
                Catch
                End Try
                _alibreKeys(commandId) = sc
            End If
            Return sc
        End Function

        ''' <summary>A command from an Alibre right-click menu (on no ribbon tab) that has a shortcut in Alibre.</summary>
        Private Function MenuWithKeys(f As KeyFunction) As Boolean
            Return f.Id.StartsWith("alibre_") AndAlso PlaceOf(f)(0) = "" AndAlso AlibreKeysOf(f.Command) <> ""
        End Function

        Private _captions As HashSet(Of String)

        ''' <summary>A function without a shortcut can be run by the add-on if it is one of Alibre's ribbon commands.</summary>
        Friend Function Runnable(f As KeyFunction) As Boolean
            If Not String.IsNullOrWhiteSpace(f.Command) Then Return True
            If _captions Is Nothing Then
                _captions = New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)
                Try
                    For Each c In AlibreCommands.ScanCached()
                        _captions.Add(c.Caption)
                    Next
                Catch
                End Try
            End If
            Return _captions.Contains(f.Name.Trim())
        End Function

        Private Function MakeButton(text As String, x As Integer, y As Integer, w As Integer) As Button
            Dim b As New Button With {.Text = text, .Location = New Point(x, y), .Size = New Size(w, Ui.Px(30))}
            Controls.Add(b)
            Return b
        End Function

        ' ---------------------------------------------------------------- state

        Private Shared Function LinkIcon(size As Integer) As Image
            Try
                Dim own = IO.Path.Combine(Settings.Folder, "linkedin.png")
                If Not IO.File.Exists(own) Then own = IO.Path.Combine(Plugin.AddOnFolder, "defaults", "linkedin.png")
                If IO.File.Exists(own) Then
                    Using src = Image.FromFile(own)
                        Return New Bitmap(src)      ' the PictureBox zooms it and keeps the aspect ratio
                    End Using
                End If
            Catch
            End Try
            ' generic "open in browser" glyph: square with an arrow out of the corner
            Dim b As New Bitmap(size * 4, size * 4)
            Using g = Graphics.FromImage(b), p As New Pen(Accent, size * 0.5F)
                g.SmoothingMode = SmoothingMode.AntiAlias
                Dim s = size * 4
                g.DrawLines(p, {New PointF(s * 0.45F, s * 0.18F), New PointF(s * 0.15F, s * 0.18F), New PointF(s * 0.15F, s * 0.85F),
                                New PointF(s * 0.82F, s * 0.85F), New PointF(s * 0.82F, s * 0.55F)})
                g.DrawLine(p, s * 0.45F, s * 0.55F, s * 0.85F, s * 0.15F)
                g.DrawLines(p, {New PointF(s * 0.58F, s * 0.15F), New PointF(s * 0.85F, s * 0.15F), New PointF(s * 0.85F, s * 0.42F)})
            End Using
            Return New Bitmap(b, size, size)
        End Function

        Friend ReadOnly Property CurrentLayout As String()
            Get
                Return _settings.Layout(_context & {"", Contexts.KeyboardSuffix, Contexts.RadialSuffix, Contexts.Radial2Suffix}(_device))
            End Get
        End Property

        Friend ReadOnly Property KeyboardMode As Boolean
            Get
                Return _device = 1
            End Get
        End Property

        Friend ReadOnly Property RadialMode As Boolean
            Get
                Return _device >= 2
            End Get
        End Property

        ' radial menu 1 or 2 of this mode: the key its 4/8 choice is kept under
        Private ReadOnly Property SizeKey As String
            Get
                Return If(_device = 3, _context & Contexts.Radial2Suffix, _context)
            End Get
        End Property

        Private Sub OnRadial2(sender As Object, e As EventArgs)
            _settings.Radial2 = _radial2.Checked
            _radial2Button.Visible = _radial2.Checked
            If _radial2.Checked Then
                OnDevice(_radial2Button, EventArgs.Empty)
            ElseIf _device = 3 Then
                _device = 2
                _selected = 0
                StyleSelectors()
                LoadContext()
            End If
        End Sub

        ''' <summary>12 keys, or 8 slots for the radial menu.</summary>
        Friend ReadOnly Property SlotCount As Integer
            Get
                Return If(RadialMode, _settings.RadialSizeFor(SizeKey), Contexts.KeyCount)
            End Get
        End Property

        Private Sub OnRadialSize(sender As Object, e As EventArgs)
            Dim n = CInt(CType(sender, Control).Tag)
            If n = _settings.RadialSizeFor(SizeKey) Then Return
            _settings.SetRadialSize(SizeKey, n)
            If _selected >= n Then _selected = 0
            StyleSelectors()
            LoadContext()
        End Sub

        Private Sub OnDevice(sender As Object, e As EventArgs)
            Dim d = CInt(CType(sender, Control).Tag)
            If d = _device Then Return
            _device = d
            _selected = 0
            StyleSelectors()
            LoadContext()
        End Sub

        ' chosen tab: bold, blue, bar underneath - chosen device and slot count: light blue with blue text
        Private Shared ReadOnly _deviceImages As New Dictionary(Of String, Image)

        ' the device pictures are in the DLL (KOCH Engineering's own drawings, not 3Dconnexion's product pictures)
        Private Shared Function DeviceImage(name As String) As Image
            Dim img As Image = Nothing
            If Not _deviceImages.TryGetValue(name, img) Then
                Using st = GetType(ConfigForm).Assembly.GetManifestResourceStream(name), src = Image.FromStream(st)
                    img = New Bitmap(src)
                End Using
                _deviceImages(name) = img
            End If
            Return img
        End Function

        Private Shared Function DeviceIconSize(device As Integer) As Size
            Select Case device
                Case 0 : Return New Size(Ui.Px(19), Ui.Px(26))
                Case 1 : Return New Size(Ui.Px(41), Ui.Px(16))
                Case Else : Return New Size(Ui.Px(22), Ui.Px(22))
            End Select
        End Function

        ''' <summary>Device row: 0 SpaceMouse Enterprise and 1 Keyboard Pro as small pictures; 2 and 3 the radial menus, drawn
        ''' here in the same style (a wheel with a blue ring; 3 has a dot: the second menu, on the right button).</summary>
        Private Shared Sub DrawDevice(g As Graphics, device As Integer, r As Rectangle)
            Dim st = g.Save()
            g.SmoothingMode = SmoothingMode.AntiAlias
            g.InterpolationMode = InterpolationMode.HighQualityBicubic
            g.PixelOffsetMode = PixelOffsetMode.HighQuality
            If device <= 1 Then
                g.DrawImage(DeviceImage(If(device = 0, "device-enterprise.png", "device-keyboardpro.png")), r)
            Else
                Dim u = r.Width / 22.0F, cx = r.X + r.Width / 2.0F, cy = r.Y + r.Height / 2.0F
                Dim ink = Color.FromArgb(&H1F, &H29, &H37)
                Using line As New Pen(ink, 1.2F * u), ring As New Pen(Color.FromArgb(&H1F, &H6F, &HE0), 2.0F * u),
                      face As New SolidBrush(Color.FromArgb(&HE9, &HEC, &HF1))
                    g.FillEllipse(face, cx - 10 * u, cy - 10 * u, 20 * u, 20 * u)
                    For i = 0 To 7
                        Dim a = (22.5 + i * 45) * Math.PI / 180
                        g.DrawLine(line, cx + CSng(5 * u * Math.Cos(a)), cy + CSng(5 * u * Math.Sin(a)),
                                         cx + CSng(10 * u * Math.Cos(a)), cy + CSng(10 * u * Math.Sin(a)))
                    Next
                    g.DrawEllipse(line, cx - 10 * u, cy - 10 * u, 20 * u, 20 * u)
                    g.FillEllipse(Brushes.White, cx - 4.5F * u, cy - 4.5F * u, 9 * u, 9 * u)
                    g.DrawEllipse(ring, cx - 4.5F * u, cy - 4.5F * u, 9 * u, 9 * u)
                    If device = 3 Then
                        Using dot As New SolidBrush(Color.FromArgb(&H1F, &H6F, &HE0))
                            g.FillEllipse(Brushes.White, r.Right - 9 * u, r.Y - 0.5F * u, 9 * u, 9 * u)
                            g.FillEllipse(dot, r.Right - 8 * u, r.Y + 0.5F * u, 7 * u, 7 * u)
                        End Using
                    End If
                End Using
            End If
            g.Restore(st)
        End Sub

        Private Sub StyleSelectors()
            For Each t In _tabs
                t.Selected = (CStr(t.Tag) = _context)
            Next
            For Each b In _sizes
                Dim sel = (CInt(b.Tag) = _settings.RadialSizeFor(SizeKey))
                b.Visible = RadialMode
                b.BackColor = If(sel, AccentBg, Color.White)
                b.ForeColor = If(sel, Accent, Color.FromArgb(&H55, &H55, &H55))
                b.FlatAppearance.BorderColor = If(sel, Accent, Color.Silver)
            Next
            For Each b In _devices
                Dim sel = (CInt(b.Tag) = _device)
                ' chosen device: light blue like the chosen tab and "8 slots"; Save to devices is the same blue, solid - the one
                ' action that saves (Henrik 2026-12-15)
                b.BackColor = If(sel, AccentBg, Color.White)
                b.ForeColor = If(sel, Accent, Color.FromArgb(&H33, &H33, &H33))
                b.FlatAppearance.BorderColor = If(sel, Accent, Color.Silver)
                b.FlatAppearance.MouseOverBackColor = AccentBg
                b.Invalidate()
            Next
        End Sub

        ' the radial menu has 8 rows (4 + 4) and a taller preview; the keys have 12 rows (6 + 6)
        Private Sub ArrangeRows()
            Dim perCol = SlotCount \ 2
            Dim extra = If(RadialMode, Ui.Px(76), 0)
            _lcd.Height = Ui.Px(150) + extra
            _rowsLabel.Top = Ui.Px(346) + extra
            _showAll.Top = Ui.Px(344) + extra
            _rowsLabel.Text = If(RadialMode, "Function per slot (1 = top, then clockwise)", "Function per key")
            ' until the add-on has seen Alibre in this mode, the list is a guess - say so
            Dim unknown = Not ModeMemory.Knows(_context)
            _modeHint.Visible = unknown
            If unknown Then
                _modeHint.Text = "⚠ " & Contexts.Title(_context) & " mode not seen yet - list is a guess"
                _modeHint.Location = New Point(_rowsLabel.Right + Ui.Px(14), _rowsLabel.Top)
                _hintTip.SetToolTip(_modeHint, "The add-on learns which functions work in each mode by watching Alibre's ribbon." & vbCrLf &
                                               "Use Alibre in " & Contexts.Title(_context) & " mode for a few seconds and open this window again:" & vbCrLf &
                                               "then the list shows exactly what can be run there.")
            End If
            For i = 0 To Contexts.KeyCount - 1
                Dim col = i \ perCol
                _rows(i).Location = New Point(Ui.Px(20) + col * Ui.Px(364), Ui.Px(366) + extra + (i Mod perCol) * Ui.Px(38))
                _rows(i).Visible = i < SlotCount
                _rows(i).Controls(0).Text = If(RadialMode, "Slot", "Key")
                PlaceRowLabels(_rows(i))
            Next
        End Sub

        ' "Key"/"Slot", its number and the function list side by side, measured: with larger text scaling the
        ' word "Slot" is wider than the fixed gap and covered the left half of the red number (bolsover: 6 looked like 5, 8 like 3)
        Private Sub PlaceRowLabels(row As Panel)
            Dim lbl = row.Controls(0), num = row.Controls(1), cb = row.Controls(2), clr = row.Controls(3)
            ' the label is on top of the number (added first), so the number must start after the label's whole width
            ' (the order of the row's controls is used elsewhere - don't change it)
            Dim lw = CType(lbl, Label).PreferredWidth
            Dim nw = TextRenderer.MeasureText("12", num.Font).Width
            lbl.Left = Ui.Px(4)
            num.Left = lbl.Left + lw
            Dim cbLeft = Math.Max(Ui.Px(54), num.Left + nw + Ui.Px(2))
            cb.SetBounds(cbLeft, cb.Top, Math.Max(Ui.Px(120), clr.Left - Ui.Px(4) - cbLeft), cb.Height)
        End Sub

        Friend ReadOnly Property Settings As Settings
            Get
                Return _settings
            End Get
        End Property

        Friend ReadOnly Property SelectedKey As Integer
            Get
                Return _selected
            End Get
        End Property

        Private Sub LoadContext()
            _loading = True
            Dim items As New List(Of Object) From {DefaultItem}
            Dim all As New List(Of KeyFunction)(_settings.Functions)
            all.AddRange(_alibre)
            Dim own = ModeMemory.OwnPages(_context)
            If own.Count = 0 Then
                ' mode not seen yet: functions for this context (and general ones) first, then the rest
                ' Alibre's hidden menu entries (no ribbon button, e.g. "Sketch Rectangle Threepoint" = the ribbon's
                ' "Rectangle by 3 Corners") are duplicates - offered only with "Show all functions", as when the mode is known
                items.AddRange(all.Where(Function(f) _showAll.Checked OrElse (Not OtherContext(f) AndAlso Not HiddenMenuOnly(f))) _
                                  .OrderBy(Function(f) If(OtherContext(f), 1, 0)) _
                                  .ThenBy(Function(f) f.Name, StringComparer.CurrentCultureIgnoreCase))
            Else
                items.AddRange(GroupedItems(all, own))
            End If
            _previewLabel.Text = {"LCD preview - click a key to edit it, right-click for more",
                                  "Keyboard Pro - click a key to edit it, right-click for more",
                                  "Radial menu (MENU button) - click a slot to edit it, right-click for more",
                                  "Radial menu 2 (right button) - click a slot to edit it, right-click for more"}(_device)
            _previewTip.SetToolTip(_previewLabel, {"The 12 LCD keys of the SpaceMouse Enterprise. Click a key to edit it.",
                                                   "The Keyboard Pro has no display - the icons are for your overview. Click a key to edit it.",
                                                   "Opens with the MENU button on any SpaceMouse (left button on the Compact)." & vbCrLf &
                                                   "Click a slot to edit it.",
                                                   "Opens with the right button of a SpaceMouse Compact or Wireless (instead of Fit)." & vbCrLf &
                                                   "Click a slot to edit it."}(_device))
            ArrangeRows()
            Dim layout = CurrentLayout
            For i = 0 To Contexts.KeyCount - 1
                Dim cb = _combos(i)
                cb.Items = New List(Of Object)(items)
                Dim f = _settings.Find(layout(i))
                ' a key already set to another mode's function keeps it (shown with its mode) until changed or cleared
                If f IsNot Nothing AndAlso Not cb.Items.Contains(f) Then cb.Items.Insert(1, f)
                cb.SelectedItem = If(f Is Nothing, CObj(DefaultItem), CObj(f))
                UpdateIconButton(i)
            Next
            _loading = False
            SelectKey(_selected, False)
            _lcd.Invalidate()
        End Sub

        ' The list like the ribbon: this mode's own tab first, grouped as in Alibre (e.g. "2D Sketch › Sketch Figures"),
        ' then your own functions; with "Show all functions" also the other tabs, menus and the other modes' functions.
        Private Function GroupedItems(all As List(Of KeyFunction), own As List(Of String)) As List(Of Object)
            Dim byName = StringComparer.CurrentCultureIgnoreCase
            Dim result As New List(Of Object)
            Dim used As New HashSet(Of KeyFunction)
            Dim fits = all.Where(Function(f) Not OtherContext(f)).ToList()
            Dim addGroup = Sub(title As String, fs As IEnumerable(Of KeyFunction))
                               Dim list = fs.Where(Function(f) Not used.Contains(f)).OrderBy(Function(f) f.Name, byName).ToList()
                               If list.Count = 0 Then Return
                               result.Add(New PickerHeader With {.Text = title})
                               For Each f In list
                                   result.Add(f)
                                   used.Add(f)
                               Next
                           End Sub
            Dim tabGroups = Sub(tabName As String, fs As IEnumerable(Of KeyFunction))
                                For Each grp In fs.Where(Function(f) PlaceOf(f)(0) = tabName).GroupBy(Function(f) PlaceOf(f)(1)).OrderBy(Function(g) g.Key, byName)
                                    addGroup(tabName & If(grp.Key <> "", "  ›  " & grp.Key, ""), grp)
                                Next
                            End Sub
            For Each tabName In own
                tabGroups(tabName, fits)
            Next
            ' your own functions - but not Alibre commands picked earlier that sit on no ribbon tab of this mode (e.g. the
            ' Part's "Add Fillet" in Sketch): those only under "Show all functions", unless one is on a key of this layout
            Dim layout = CurrentLayout
            ' a function of yours that sits on another tab (the Part's "Fillet" on Model, in the Sketch list) neither
            ' right-click menu commands that have a shortcut in Alibre - a key can run them now (Henrik 2026-12-18)
            addGroup("Right-click menu – run by its Alibre shortcut", fits.Where(Function(f) MenuWithKeys(f)))
            addGroup("Your functions", fits.Where(Function(f) _settings.Functions.Contains(f) AndAlso
                         (layout.Contains(f.Id) OrElse (Not f.Id.StartsWith("alibre_") AndAlso PlaceOf(f)(0) = ""))))
            If _showAll.Checked Then
                Dim tabs = fits.Select(Function(f) PlaceOf(f)(0)).Where(Function(t) t <> "" AndAlso Not own.Contains(t)).Distinct().OrderBy(Function(t) t, byName).ToList()
                For Each tabName In tabs
                    tabGroups(tabName, fits)
                Next
                addGroup("Other Alibre commands (menus)", fits)
                addGroup("Not available in " & Contexts.Title(_context) & " mode", all)
            End If
            Return result
        End Function

        ''' <summary>Shows which mode Alibre is in (the window stays open while you work in Alibre).</summary>
        Friend Sub SetAlibreMode(mode As String)
            If Not Contexts.All.Contains(mode) Then mode = ""
            _alibreMode = mode
            ' the green dot on the tab says it (a text under the company name looked like part of the byline)
            For Each t In _tabs
                t.IsAlibreMode = (CStr(t.Tag) = mode)
                _hintTip.SetToolTip(t, If(t.IsAlibreMode, "Alibre is in " & Contexts.Title(mode) & " mode – the keys use this layout now",
                                          "Layout for " & Contexts.Title(CStr(t.Tag)) & " mode"))
                t.Invalidate()
            Next
            For Each g In _groupTabs
                g.IsAlibreMode = mode <> "" AndAlso Contexts.GroupOf(mode) = CStr(g.Tag)
                _hintTip.SetToolTip(g, If(g.IsAlibreMode, "Alibre is in a " & CStr(g.Tag) & " window now", "Layouts for " & CStr(g.Tag) & " windows"))
                g.Invalidate()
            Next
            UpdateNow()
        End Sub

        ' says what the green dot means, and goes to Alibre's mode with one click; gone when that mode is already shown
        Private Sub UpdateNow()
            If _now Is Nothing Then Return
            Dim show = _alibreMode <> "" AndAlso _alibreMode <> _context
            If show Then
                _now.Text = "Alibre is in " & Contexts.Title(_alibreMode)
                Dim left = _tabs.Where(Function(t) Contexts.GroupOf(CStr(t.Tag)) = Contexts.GroupOf(_context)).Max(Function(t) t.Right) + Ui.Px(4)
                Dim w = Math.Min(_now.WantedWidth, Ui.Px(740) - left)
                _now.SetBounds(Ui.Px(740) - w, Ui.Px(88), w, Ui.Px(24))
                _now.Invalidate()
            End If
            _now.Visible = show
        End Sub

        Private Sub UpdateIconButton(i As Integer)
            Dim btn = CType(_rows(i).Controls(4), Button)    ' 0 label, 1 number, 2 picker, 3 clear (✕), 4 icon
            Dim f = _settings.Find(CurrentLayout(i))
            _rows(i).Controls(3).Visible = f IsNot Nothing    ' ✕ only where there is something to clear
            Dim old = btn.Image
            btn.Image = If(f Is Nothing, Nothing, Icons.Render(f, Ui.Px(20)))
            btn.Enabled = f IsNot Nothing
            If old IsNot Nothing Then old.Dispose()
        End Sub

        Friend Sub SelectKey(i As Integer, focusCombo As Boolean)
            _selected = i
            For k = 0 To Contexts.KeyCount - 1
                _rows(k).BackColor = If(k = i, AccentBg, Color.White)
            Next
            _lcd.Invalidate()
            If focusCombo Then
                _combos(i).Focus()
                _combos(i).OpenPopup("")
            End If
        End Sub

        ' ---------------------------------------------------------------- events

        ' a top-level tab: its first mode, or the mode Alibre is in when that is in this group
        Private Sub OnGroup(sender As Object, e As EventArgs)
            Dim grp = CStr(CType(sender, Control).Tag)
            If grp = Contexts.GroupOf(_context) Then Return
            Dim target = If(_alibreMode <> "" AndAlso Contexts.GroupOf(_alibreMode) = grp, _alibreMode, Contexts.InGroup(grp)(0))
            OnTab(_tabs.First(Function(t) CStr(t.Tag) = target), EventArgs.Empty)
        End Sub

        ' only the mode tabs of the chosen top-level tab, side by side
        Private Sub ShowGroup()
            Dim grp = Contexts.GroupOf(_context)
            Dim x = Ui.Px(20)
            For Each t In _tabs
                Dim mine = Contexts.GroupOf(CStr(t.Tag)) = grp
                t.Visible = mine
                If mine Then
                    t.Left = x
                    x += t.Width + Ui.Px(2)
                End If
            Next
            For Each g In _groupTabs
                g.Selected = (CStr(g.Tag) = grp)
                g.IsAlibreMode = _alibreMode <> "" AndAlso Contexts.GroupOf(_alibreMode) = CStr(g.Tag)
                g.Invalidate()
            Next
            UpdateNow()
        End Sub

        Private Sub OnTab(sender As Object, e As EventArgs)
            Dim c = CStr(CType(sender, Control).Tag)
            If c = _context Then Return
            _context = c
            ShowGroup()
            If _selected >= SlotCount Then _selected = 0   ' the radial menu can have 4 slots in this mode and 8 in the other
            StyleSelectors()
            LoadContext()
        End Sub

        Private Sub OnCombo(sender As Object, e As EventArgs)
            If _loading Then Return
            Dim cb = CType(sender, FunctionPicker)
            Dim i = CInt(cb.Tag)
            Dim f = TryCast(cb.SelectedItem, KeyFunction)
            If f IsNot Nothing Then Adopt(f)
            CurrentLayout(i) = If(f Is Nothing, "", f.Id)
            UpdateIconButton(i)
            SelectKey(i, False)
        End Sub

        ' ✕ button or the Delete key: remove the function from this key / slot
        Friend Sub ClearKey(i As Integer)
            If i < 0 OrElse i >= SlotCount Then Return
            If CurrentLayout(i) = "" Then Return
            CurrentLayout(i) = ""
            _selected = i
            LoadContext()
        End Sub

        Protected Overrides Function ProcessCmdKey(ByRef msg As Message, keyData As Keys) As Boolean
            ' Ctrl+Shift+L: layout check (LayoutCheck.vb) - not on any menu, for testing before a release
            If keyData = (Keys.Control Or Keys.Shift Or Keys.L) Then
                RunLayoutCheck()
                Return True
            End If
            ' Delete clears the selected key - unless a text box is being edited
            If keyData = Keys.Delete AndAlso Not (TypeOf ActiveControl Is TextBoxBase) Then
                ClearKey(_selected)      ' the picker's search list is its own window, so typing there is not affected
                Return True
            End If
            Return MyBase.ProcessCmdKey(msg, keyData)
        End Function

        Private Sub OnPickIcon(sender As Object, e As EventArgs)
            Dim i = CInt(CType(sender, Control).Tag)
            Dim f = _settings.Find(CurrentLayout(i))
            If f Is Nothing Then Return
            If PickIcon(Me, f) Then
                For k = 0 To Contexts.KeyCount - 1
                    UpdateIconButton(k)
                Next
                _lcd.Invalidate()
            End If
        End Sub

        Friend Shared Function PickIcon(owner As IWin32Window, f As KeyFunction) As Boolean
            Using dlg As New OpenFileDialog With {.Title = "Pick an icon for " & f.Name,
                                                  .Filter = "Images (*.png;*.jpg;*.bmp)|*.png;*.jpg;*.jpeg;*.bmp"}
                If dlg.ShowDialog(owner) <> DialogResult.OK Then Return False
                Try
                    f.Icon = Icons.ImportIcon(dlg.FileName, f)
                    Return True
                Catch ex As Exception
                    MessageBox.Show(owner, "Could not use that image: " & ex.Message, "3Dconnexion Keys")
                    Return False
                End Try
            End Using
        End Function

        ''' <summary>"Alibre shortcuts…": commands on your keys that are only in an Alibre right-click menu and have no
        ''' keyboard shortcut get a free one (Ctrl+Alt+Shift+letter) in Alibre's own Keyboard Shortcuts table. Empty ones
        ''' only - nobody has a preference for a shortcut that isn't there (Henrik 2026-12-18).</summary>
        Private Sub OnAlibreShortcuts(sender As Object, e As EventArgs)
            AssignAlibreShortcuts(False)
        End Sub

        ''' <summary>onSave: asked only when something is missing, and nothing is said otherwise.</summary>
        Private Sub AssignAlibreShortcuts(onSave As Boolean)
            Const title = "3Dconnexion Keys - Alibre shortcuts"
            If Not AlibreShortcuts.Available() Then
                If onSave Then Return
                MessageBox.Show(Me, "Alibre's keyboard shortcut table could not be read.", title, MessageBoxButtons.OK, MessageBoxIcon.Information)
                Return
            End If
            Dim found = AlibreCommands.ScanCached()
            Dim taken As New HashSet(Of String)(found.Where(Function(c) c.Shortcut <> "").Select(Function(c) c.Shortcut), StringComparer.OrdinalIgnoreCase)
            Dim plan As New List(Of Tuple(Of String, String, Keys))   ' name, table id, keys
            Dim already As New List(Of String)
            Dim seenIds As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)
            Dim pool = AlibreShortcuts.Pool().GetEnumerator()
            For Each ctx In Contexts.AllLayoutKeys()
                For Each id In _settings.Layout(ctx)
                    Dim f = _settings.Find(id)
                    If f Is Nothing OrElse Not String.IsNullOrWhiteSpace(f.Shortcut) Then Continue For
                    Dim nm = If(String.IsNullOrWhiteSpace(f.Command), f.Name, f.Command).Trim()
                    Dim c = found.FirstOrDefault(Function(x) Not String.IsNullOrWhiteSpace(f.Command) AndAlso String.Equals(x.Id, f.Command, StringComparison.OrdinalIgnoreCase))
                    If c Is Nothing Then c = found.FirstOrDefault(Function(x) String.Equals(x.Caption, nm, StringComparison.OrdinalIgnoreCase) OrElse
                                                                      String.Equals(x.Caption, f.Name.Trim(), StringComparison.OrdinalIgnoreCase))
                    If c Is Nothing OrElse c.Page <> "" OrElse c.Shortcut <> "" Then Continue For   ' on the ribbon / has keys: runs already
                    If ModeMemory.SeenAnywhere(f.Name) OrElse ModeMemory.SeenAnywhere(c.Caption) Then Continue For   ' a ribbon button in another mode
                    Dim tid = AlibreShortcuts.Resolve(c.Id, c.Caption)
                    If tid = "" Then
                        For Each it In c.Items
                            tid = AlibreShortcuts.TableId(AlibreCommands.TagOf(it))
                            If tid <> "" Then Exit For
                        Next
                    End If
                    If tid = "" OrElse Not seenIds.Add(tid) Then Continue For
                    Dim have = AlibreShortcuts.Lookup(tid)
                    If have <> "" Then
                        already.Add(f.Name & "  –  " & have)
                        Continue For
                    End If
                    Dim k As Keys = Keys.None
                    While pool.MoveNext()
                        Dim cand = pool.Current
                        If Not AlibreShortcuts.InUse(cand) AndAlso Not taken.Contains(KeyStroke.FromKeys(cand)) Then
                            k = cand
                            Exit While
                        End If
                    End While
                    If k = Keys.None Then Exit For
                    plan.Add(Tuple.Create(f.Name, tid, k))
                Next
            Next
            If Not onSave Then
                ' the full window: every command without a shortcut, those on your keys already proposed (Henrik 2026-12-18)
                ' ShortcutsTabsForm: tabs with tick boxes (try-out 2026-12-19); ShortcutsForm: the left/right window, kept to go back to
                Using dlg As New ShortcutsTabsForm(plan.Select(Function(p) p.Item2))
                    dlg.ShowDialog(Me)
                End Using
                _alibreKeys.Clear()
                Invalidate(True)
                Return
            End If
            Dim alreadyText = If(already.Count = 0, "", vbCrLf & vbCrLf & "Already have a shortcut in Alibre (used as it is):" & vbCrLf & "   " & String.Join(vbCrLf & "   ", already))
            If plan.Count = 0 Then
                If onSave Then Return
                MessageBox.Show(Me, "All commands on your keys can be run - nothing to assign." & alreadyText, title, MessageBoxButtons.OK, MessageBoxIcon.Information)
                Return
            End If
            Dim r = MessageBox.Show(Me, "These commands on your keys have no button on Alibre's ribbon. To run them, a key needs a keyboard shortcut in Alibre:" &
                                    vbCrLf & vbCrLf & "   " & String.Join(vbCrLf & "   ", plan.Select(Function(p) p.Item1 & "  –  " & KeyStroke.FromKeys(p.Item3))) &
                                    alreadyText & vbCrLf & vbCrLf &
                                    "Give them these shortcuts now? (You can take them away again in Alibre shortcuts.)",
                                    title, MessageBoxButtons.YesNo, MessageBoxIcon.Question)
            If r <> DialogResult.Yes Then Return
            Dim done As New List(Of String)
            For Each p In plan
                Try
                    Dim n = AlibreShortcuts.Assign(p.Item2, p.Item3)
                    If n > 0 Then AlibreShortcuts.RememberGiven(p.Item2, p.Item3)
                    AlibreShortcuts.Log("Alibre shortcuts: " & p.Item2 & " ('" & p.Item1 & "') -> " & KeyStroke.FromKeys(p.Item3) & " in " & n & " editor(s)")
                    If n > 0 Then done.Add(p.Item1 & "  –  " & KeyStroke.FromKeys(p.Item3))
                Catch ex As Exception
                    AlibreShortcuts.Log("Alibre shortcuts: " & p.Item2 & " failed: " & ex.Message)
                End Try
            Next
            _alibreKeys.Clear()
            MessageBox.Show(Me, If(done.Count = 0, "Nothing could be assigned - see the add-on log.",
                                   "Assigned in Alibre:" & vbCrLf & vbCrLf & "   " & String.Join(vbCrLf & "   ", done)),
                            title, MessageBoxButtons.OK, If(done.Count = 0, MessageBoxIcon.Warning, MessageBoxIcon.Information))
        End Sub

        Private Sub OnEditFunctions(sender As Object, e As EventArgs)
            Using ed As New FunctionEditor(_settings)
                ed.ShowDialog(Me)
            End Using
            LoadContext()
        End Sub

        Private Sub OnImport(sender As Object, e As EventArgs)
            Using dlg As New OpenFileDialog With {.Title = "Import 3Dconnexion layout", .Filter = "3Dconnexion layout (*.xml)|*.xml"}
                If dlg.ShowDialog(Me) <> DialogResult.OK Then Return
                Try
                    _settings.ImportLayout(dlg.FileName)
                    LoadContext()
                Catch ex As Exception
                    MessageBox.Show(Me, "Could not import: " & ex.Message, "3Dconnexion Keys")
                End Try
            End Using
        End Sub

        Private Sub OnExport(sender As Object, e As EventArgs)
            Using dlg As New SaveFileDialog With {.Title = "Export 3Dconnexion layout", .Filter = "3Dconnexion layout (*.xml)|*.xml",
                                                  .FileName = "3Dconnexion layout.xml"}
                If dlg.ShowDialog(Me) <> DialogResult.OK Then Return
                Try
                    _settings.ExportLayout(dlg.FileName)
                Catch ex As Exception
                    MessageBox.Show(Me, "Could not export: " & ex.Message, "3Dconnexion Keys")
                End Try
            End Using
        End Sub

        Private _greeting As ComboBox

        Private Sub OnGreetingChanged(kind As String)
            If _greeting Is Nothing OrElse _greeting.IsDisposed Then Return
            _greeting.SelectedIndex = If(kind = Greeting.NewYear, 2, If(kind = Greeting.Christmas, 1, 0))
            _settings.Greeting = kind           ' this window's copy too - its preview and its Save follow
        End Sub

        Private Function GreetingChoice() As String
            If _greeting Is Nothing Then Return ""
            Select Case _greeting.SelectedIndex
                Case 1 : Return Greeting.Christmas
                Case 2 : Return Greeting.NewYear
            End Select
            Return ""
        End Function

        Private Sub OnSave(sender As Object, e As EventArgs)
            _settings.AutoSwitch = _auto.Checked
            _settings.ClickSound = _click.Checked
            If _greeting IsNot Nothing Then _settings.Greeting = GreetingChoice()
            ' warn about functions without a shortcut
            Dim missing As New List(Of String)
            For Each c In Contexts.AllLayoutKeys()
                For Each id In _settings.Layout(c)
                    Dim f = _settings.Find(id)
                    If f IsNot Nothing AndAlso String.IsNullOrWhiteSpace(f.Shortcut) AndAlso Not Runnable(f) AndAlso Not missing.Contains(f.Name) Then missing.Add(f.Name)
                Next
            Next
            If missing.Count > 0 Then
                Dim r = MessageBox.Show(Me, "These functions have no keyboard shortcut and are not in Alibre's ribbon, so their keys will show the name and icon but do nothing:" &
                                        vbCrLf & vbCrLf & String.Join(vbCrLf, missing) & vbCrLf & vbCrLf &
                                        "Give them a shortcut in 'Edit functions…' (the same as in Alibre). Save anyway?",
                                        "3Dconnexion Keys", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)
                If r <> DialogResult.Yes Then Return
            End If
            ' keys with a right-click menu command that has no shortcut yet: offer to give them one now
            Try
                AssignAlibreShortcuts(True)
            Catch ex As Exception
                Diag.Log("Alibre shortcuts on save failed: " & ex.Message)
            End Try
            DialogResult = DialogResult.OK
            Close()
        End Sub

        ' ---------------------------------------------------------------- LCD preview

        ' A context tab: small drawn icon + name; the chosen one has a light blue face, bold blue text and a blue bar
        Friend Class ContextTab
            Inherits Control

            Private _selected As Boolean
            Private _hover As Boolean

            Public Sub New()
                DoubleBuffered = True
                Cursor = Cursors.Hand
                SetStyle(ControlStyles.SupportsTransparentBackColor Or ControlStyles.ResizeRedraw, True)
                BackColor = Color.White
            End Sub

            ''' <summary>The mode Alibre is in right now: a small green dot after the name.</summary>
            Public Property IsAlibreMode As Boolean
            ''' <summary>Which line icon: Part, Assembly, Sketch, Drawing, SheetMetal, Weldment.</summary>
            Public Property Icon As String = ""

            Public Property Selected As Boolean
                Get
                    Return _selected
                End Get
                Set(v As Boolean)
                    _selected = v
                    Invalidate()
                End Set
            End Property

            Protected Overrides Sub OnMouseEnter(e As EventArgs)
                _hover = True : Invalidate() : MyBase.OnMouseEnter(e)
            End Sub

            Protected Overrides Sub OnMouseLeave(e As EventArgs)
                _hover = False : Invalidate() : MyBase.OnMouseLeave(e)
            End Sub

            Protected Overrides Sub OnPaint(e As PaintEventArgs)
                Dim g = e.Graphics
                g.SmoothingMode = SmoothingMode.AntiAlias
                g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit
                Dim face = If(_selected, AccentBg, If(_hover, Color.FromArgb(&HF3, &HF5, &HF8), Color.White))
                Using b As New SolidBrush(face), path = TopRounded(New Rectangle(0, 0, Width - 1, Height), Ui.Px(6))
                    g.FillPath(b, path)
                End Using
                Dim col = If(_selected, Accent, Color.FromArgb(&H6B, &H6B, &H6B))
                Using fnt As Font = Ui.F(10.0F, If(_selected, FontStyle.Bold, FontStyle.Regular))
                    Dim tw = TextRenderer.MeasureText(Text, fnt, Size.Empty, TextFormatFlags.NoPrefix).Width   ' "Part & Assembly": no mnemonic
                    Dim isz = Ui.Px(16), gap = Ui.Px(6), barH = Ui.Px(3)
                    Dim total = isz + gap + tw
                    Dim x0 = (Width - total) \ 2
                    Dim iy = (Height - barH - isz) \ 2
                    ' the icons are drawn on a 16 x 16 grid
                    Dim st = g.Save()
                    g.TranslateTransform(x0, iy)
                    g.ScaleTransform(isz / 16.0F, isz / 16.0F)
                    DrawIcon(g, If(Icon <> "", Icon, Text), New RectangleF(0, 0, 16, 16), col)
                    g.Restore(st)
                    TextRenderer.DrawText(g, Text, fnt, New Rectangle(x0 + isz + gap, 0, tw + Ui.Px(4), Height - barH), col,
                                          TextFormatFlags.VerticalCenter Or TextFormatFlags.Left Or TextFormatFlags.NoPadding Or TextFormatFlags.NoPrefix)
                    If IsAlibreMode Then
                        ' a clear green dot after the name: Alibre is in this mode now
                        Dim d = Ui.Px(10)
                        Using dot As New SolidBrush(NowGreen)
                            g.FillEllipse(dot, x0 + isz + gap + tw + Ui.Px(2), (Height - barH - d) \ 2, d, d)
                        End Using
                    End If
                End Using
                If _selected Then
                    Using bar As New SolidBrush(Accent)
                        g.FillRectangle(bar, 0, Height - Ui.Px(3), Width, Ui.Px(3))
                    End Using
                End If
            End Sub

            Private Shared Function TopRounded(r As Rectangle, rad As Integer) As GraphicsPath
                Dim p As New GraphicsPath()
                p.AddArc(r.X, r.Y, rad * 2, rad * 2, 180, 90)
                p.AddArc(r.Right - rad * 2, r.Y, rad * 2, rad * 2, 270, 90)
                p.AddLine(r.Right, r.Bottom, r.X, r.Bottom)
                p.CloseFigure()
                Return p
            End Function

            ' simple line icons: Part = cube, Assembly = two cubes, Sketch = pencil on a line, Drawing = sheet with a view
            Private Shared Sub DrawIcon(g As Graphics, kind As String, r As RectangleF, col As Color)
                Using pen As New Pen(col, 1.5F) With {.LineJoin = LineJoin.Round, .StartCap = LineCap.Round, .EndCap = LineCap.Round}
                    Select Case kind
                        Case "Part"
                            Cube(g, pen, r.X + 1, r.Y + 1, r.Width - 2)
                        Case "Assembly"
                            Cube(g, pen, r.X, r.Y + 5, 9)
                            Cube(g, pen, r.X + 6, r.Y, 9)
                        Case "Sketch"
                            g.DrawLine(pen, r.X + 1, r.Bottom - 1, r.Right - 1, r.Bottom - 1)
                            Dim tip = New PointF(r.X + 3, r.Bottom - 4)
                            g.DrawPolygon(pen, {tip, New PointF(r.X + 5, r.Bottom - 8), New PointF(r.Right - 3, r.Y + 1),
                                                New PointF(r.Right - 1, r.Y + 3), New PointF(r.X + 7, r.Bottom - 6)})
                        Case "SheetMetal"
                            ' a bent sheet: flat, a bend, a flange going up
                            g.DrawLines(pen, {New PointF(r.X + 1, r.Bottom - 2), New PointF(r.Right - 6, r.Bottom - 2),
                                              New PointF(r.Right - 2, r.Bottom - 6), New PointF(r.Right - 2, r.Y + 2)})
                            g.DrawLines(pen, {New PointF(r.X + 1, r.Bottom - 6), New PointF(r.Right - 7, r.Bottom - 6),
                                              New PointF(r.Right - 6, r.Bottom - 7), New PointF(r.Right - 6, r.Y + 2)})
                        Case "Weldment"
                            ' an I-beam end
                            g.DrawLine(pen, r.X + 2, r.Y + 2, r.Right - 2, r.Y + 2)
                            g.DrawLine(pen, r.X + 2, r.Bottom - 2, r.Right - 2, r.Bottom - 2)
                            g.DrawLine(pen, r.X + r.Width / 2, r.Y + 2, r.X + r.Width / 2, r.Bottom - 2)
                        Case "Drawing"
                            g.DrawPolygon(pen, {New PointF(r.X + 2, r.Y + 1), New PointF(r.Right - 5, r.Y + 1), New PointF(r.Right - 2, r.Y + 4),
                                                New PointF(r.Right - 2, r.Bottom - 1), New PointF(r.X + 2, r.Bottom - 1)})
                            g.DrawRectangle(pen, r.X + 5, r.Y + 6, 6, 5)
                    End Select
                End Using
            End Sub

            Private Shared Sub Cube(g As Graphics, pen As Pen, x As Single, y As Single, s As Single)
                Dim d = s * 0.35F
                Dim f = s - d
                g.DrawRectangle(pen, x, y + d, f, f)
                g.DrawLines(pen, {New PointF(x, y + d), New PointF(x + d, y), New PointF(x + s, y), New PointF(x + s, y + f), New PointF(x + f, y + s)})
                g.DrawLine(pen, x + f, y + d, x + s, y)
            End Sub
        End Class

        ''' <summary>The use-count badge style, also drawn beside "Show use count".</summary>
        Friend Shared ReadOnly BadgeBack As Color = Color.FromArgb(&HE6, &HEE, &HF7)
        Friend Shared ReadOnly BadgeText As Color = Color.FromArgb(&H4A, &H64, &H82)

        Friend Shared ReadOnly BadgeBorder As Color = Color.FromArgb(&H9F, &HB4, &HCC)

        ' a small box with a thin border in the key's top right corner: "12×", or empty while the key is unused - so
        ' every key shows where its count goes (Henrik 2026-12-19: "indikere med firkanter")
        Friend Shared Function DrawBadge(g As Graphics, t As String, right As Integer, top As Integer) As Rectangle
            Using small As Font = Ui.F(7.0F)
                Dim sz = TextRenderer.MeasureText(g, If(t = "", "00×", t), small, Size.Empty, TextFormatFlags.NoPadding)
                Dim w = Math.Max(sz.Width + Ui.Px(8), Ui.Px(24)), h = sz.Height + Ui.Px(2)
                Dim box As New Rectangle(right - w, top, w, h)
                Dim unused = (t = "" OrElse t.StartsWith("0"))
                Using bg As New SolidBrush(If(unused, Color.White, BadgeBack)), pen As New Pen(BadgeBorder)
                    g.FillRectangle(bg, box)
                    g.DrawRectangle(pen, box)
                End Using
                If t <> "" Then
                    TextRenderer.DrawText(g, t, small, box, If(unused, BadgeBorder, BadgeText),
                                          TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter Or TextFormatFlags.NoPadding)
                End If
                Return box
            End Using
        End Function

        Private Class BadgeSample
            Inherits Control
            Public Sub New()
                DoubleBuffered = True
                Cursor = Cursors.Hand
            End Sub
            Protected Overrides Sub OnPaint(e As PaintEventArgs)
                e.Graphics.Clear(If(Parent IsNot Nothing, Parent.BackColor, Color.White))
                DrawBadge(e.Graphics, "3×", Width, 0)
            End Sub
        End Class

        Private Class LcdPreview
            Inherits Control
            ' A long name ("Deactivate Sketch Mode") must never show a half-cut line: try a smaller font, then show only the
            ' lines that fit whole, the last one ending in "…"
            ' the use count as a small pale badge ("12×") in the key's top right corner - a different look from the red key
            ' number, and nothing at all for a key not used yet (Henrik 2026-12-19: "skal skilles meget bedre ad")
            Private Sub DrawUseCount(g As Graphics, f As KeyFunction, r As Rectangle)
                If f Is Nothing OrElse Not _owner.Settings.ShowUseCount Then Return
                Note("badge", DrawBadge(g, UseCountText(f), r.Right - Ui.Px(4), r.Y + Ui.Px(4)))
            End Sub

            Private Shared Function RoundRect(r As Rectangle, radius As Integer) As GraphicsPath
                Dim p As New GraphicsPath()
                Dim d = Math.Max(1, radius * 2)
                p.AddArc(r.X, r.Y, d, d, 180, 90)
                p.AddArc(r.Right - d, r.Y, d, d, 270, 90)
                p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90)
                p.AddArc(r.X, r.Bottom - d, d, d, 90, 90)
                p.CloseFigure()
                Return p
            End Function

            Private Function UseCountText(f As KeyFunction) As String
                If f Is Nothing OrElse Not _owner.Settings.ShowUseCount Then Return ""
                Return Usage.Count(_owner.ModeShown, f.Id) & "×"      ' also 0× - like the Usage window (Henrik 2026-12-19)
            End Function

            ''' <summary>Returns True when the name had to be cut.</summary>
            Private Shared Function DrawFittedName(g As Graphics, name As String, baseFont As Font, tr As Rectangle) As Boolean
                Const flags = TextFormatFlags.HorizontalCenter Or TextFormatFlags.Top Or TextFormatFlags.WordBreak
                Dim size = baseFont.Size           ' pixels, like all fonts from Ui.F
                Dim minSize = size * 7.0F / 8.0F
                Do
                    Using f As New Font(baseFont.FontFamily, size, baseFont.Style, GraphicsUnit.Pixel)
                        Dim need = TextRenderer.MeasureText(g, name, f, New Size(tr.Width, Integer.MaxValue), flags)
                        If need.Height <= tr.Height OrElse size <= minSize Then
                            Dim lineH = TextRenderer.MeasureText(g, "Ag", f).Height
                            Dim lines = Math.Max(1, tr.Height \ Math.Max(1, lineH))
                            Dim fit As New Rectangle(tr.X, tr.Y, tr.Width, Math.Min(tr.Height, lines * lineH))
                            TextRenderer.DrawText(g, name, f, fit, Color.Black, flags Or TextFormatFlags.EndEllipsis)
                            Return need.Height > fit.Height
                        End If
                    End Using
                    size -= 0.5F
                Loop
            End Function

            Private ReadOnly _owner As ConfigForm

            ' what the last paint drew, for the layout check (LayoutCheck.vb): kind|slot -> rectangle
            Friend ReadOnly Drawn As New List(Of KeyValuePair(Of String, RectangleF))
            Friend CircleCenter As PointF, CircleOuter As Single, CircleInner As Single
            Private _slot As Integer
            Private Sub Note(kind As String, r As RectangleF)
                Drawn.Add(New KeyValuePair(Of String, RectangleF)(kind & " " & (_slot + 1), r))
            End Sub

            Public Sub New(owner As ConfigForm)
                _owner = owner
                DoubleBuffered = True
                SetStyle(ControlStyles.ResizeRedraw Or ControlStyles.Selectable, True)
                Cursor = Cursors.Hand
            End Sub

            Private Function KeyRect(i As Integer) As Rectangle
                Dim pad = Ui.Px(10), gap = Ui.Px(6), groupGap = Ui.Px(18)
                If _owner.KeyboardMode Then
                    ' Keyboard Pro: one row of 12 keys in three groups of 4
                    Dim kw = (Width - 2 * pad - 9 * gap - 2 * groupGap) \ 12
                    Dim kh = Math.Min(Height - 2 * pad, kw + Ui.Px(32))     ' room for two lines of name under the icon and the use count box
                    Dim grp = i \ 4
                    Dim kx = pad + i * (kw + gap) + grp * (groupGap - gap)
                    Return New Rectangle(kx, (Height - kh) \ 2, kw, kh)
                End If
                Dim w = (Width - 2 * pad - 4 * gap - groupGap) \ 6
                Dim h = (Height - 2 * pad - gap) \ 2
                Dim col = i Mod 6
                Dim row = i \ 6
                Dim x = pad + col * (w + gap) + If(col >= 3, groupGap - gap, 0)
                Return New Rectangle(x, pad + row * (h + gap), w, h)
            End Function

            Protected Overrides Sub OnPaint(e As PaintEventArgs)
                Dim g = e.Graphics
                g.SmoothingMode = SmoothingMode.AntiAlias
                g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit
                Drawn.Clear()
                CircleOuter = 0
                Using bg As New SolidBrush(AccentBg)
                    g.FillRectangle(bg, ClientRectangle)
                End Using
                If _owner.RadialMode Then
                    PaintRadial(g)
                    Return
                End If
                Dim layout = _owner.CurrentLayout
                Using numFont As Font = Ui.F(8.0F, FontStyle.Bold),
                      nameFont As Font = Ui.F(8.0F),
                      redBrush As New SolidBrush(Red),
                      selPen As New Pen(Accent, 2)
                    For i = 0 To Contexts.KeyCount - 1
                        Dim r = KeyRect(i)
                        _slot = i
                        Note("key", r)
                        g.FillRectangle(Brushes.White, r)
                        If i = _owner.SelectedKey Then g.DrawRectangle(selPen, r.X + 1, r.Y + 1, r.Width - 2, r.Height - 2)
                        g.DrawString(CStr(i + 1), numFont, redBrush, r.X + Ui.Px(3), r.Y + Ui.Px(2))
                        Note("number", New RectangleF(New PointF(r.X + Ui.Px(3), r.Y + Ui.Px(2)), g.MeasureString(CStr(i + 1), numFont)))
                        Dim f = _owner.Settings.Find(layout(i))
                        If f Is Nothing Then
                            TextRenderer.DrawText(g, "default", nameFont, r, Color.Gray,
                                                  TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter)
                        Else
                            Dim isz = Ui.Px(If(_owner.KeyboardMode, 22, 28))
                            ' the Keyboard Pro keys are narrow: the top line is kept for the number and the use count box, the
                            ' icon always below it - the same place with or without the count, nothing jumps when it is
                            ' turned on (Henrik 2026-12-19: "amatøragtigt")
                            Dim iy = r.Y + Ui.Px(If(_owner.KeyboardMode, 19, 12))
                            Dim ir As New Rectangle(r.X + (r.Width - isz) \ 2, iy, isz, isz)
                            Using icon = _owner.IconFor(f, isz)
                                g.DrawImage(icon, ir)
                            End Using
                            Note("icon", ir)
                            Dim tr As New Rectangle(r.X + 2, ir.Bottom + Ui.Px(2), r.Width - 4, r.Bottom - ir.Bottom - Ui.Px(4))
                            ' a short name (one or two words) must never be cut - the layout check reports it
                            If DrawFittedName(g, f.Name, nameFont, tr) AndAlso f.Name.Trim().Split(" "c).Length <= 2 Then Note("cut name '" & f.Name & "' on key", tr)
                            DrawUseCount(g, f, r)
                        End If
                    Next
                End Using
            End Sub

            ' ---- radial menu: slot 1 at the top, then clockwise (3DxWare's MenuButton_1..8)
            Private ReadOnly Property Center As PointF
                Get
                    Return New PointF(Width / 2.0F, Height / 2.0F)
                End Get
            End Property

            Private ReadOnly Property Outer As Single
                Get
                    Return Height / 2.0F - Ui.Px(24)
                End Get
            End Property

            Private ReadOnly Property Slots As Integer
                Get
                    Return _owner.SlotCount
                End Get
            End Property

            Private ReadOnly Property SlotStep As Single
                Get
                    Return 360.0F / Slots
                End Get
            End Property

            Private Function SlotAngle(i As Integer) As Single
                Return -90.0F + i * SlotStep          ' degrees, GDI+ (0 = right, clockwise)
            End Function

            Private Function SlotAt(p As Point) As Integer
                Dim c = Center
                Dim dx = p.X - c.X, dy = p.Y - c.Y
                Dim r = Math.Sqrt(dx * dx + dy * dy)
                If r < Outer * 0.3 OrElse r > Outer + Ui.Px(22) Then Return -1
                Dim a = Math.Atan2(dy, dx) * 180 / Math.PI + 90 + SlotStep / 2   ' 0 at the top, clockwise
                If a < 0 Then a += 360
                If a >= 360 Then a -= 360
                Return CInt(Math.Floor(a / SlotStep)) Mod Slots
            End Function

            Private Sub PaintRadial(g As Graphics)
                Dim layout = _owner.CurrentLayout
                Dim c = Center
                Dim ro = Outer, ri = Outer * 0.3F
                CircleCenter = c : CircleOuter = ro : CircleInner = ri
                Using numFont As Font = Ui.F(8.0F, FontStyle.Bold),
                      nameFont As Font = Ui.F(8.25F),
                      redBrush As New SolidBrush(Red),
                      linePen As New Pen(Color.FromArgb(&HD0, &HDC, &HE8), 1.5F),
                      selBrush As New SolidBrush(Color.FromArgb(&HC8, &HDF, &HF5)),
                      selPen As New Pen(Accent, 2)
                    g.FillEllipse(Brushes.White, c.X - ro, c.Y - ro, 2 * ro, 2 * ro)
                    For i = 0 To Slots - 1
                        Dim a0 = SlotAngle(i) - SlotStep / 2
                        If i = _owner.SelectedKey Then
                            Using path As New GraphicsPath()
                                path.AddArc(c.X - ro, c.Y - ro, 2 * ro, 2 * ro, a0, SlotStep)
                                path.AddArc(c.X - ri, c.Y - ri, 2 * ri, 2 * ri, a0 + SlotStep, -SlotStep)
                                path.CloseFigure()
                                g.FillPath(selBrush, path)
                                g.DrawPath(selPen, path)
                            End Using
                        End If
                        Dim rad = a0 * Math.PI / 180
                        g.DrawLine(linePen, c.X + ri * CSng(Math.Cos(rad)), c.Y + ri * CSng(Math.Sin(rad)),
                                   c.X + ro * CSng(Math.Cos(rad)), c.Y + ro * CSng(Math.Sin(rad)))
                    Next
                    g.DrawEllipse(linePen, c.X - ro, c.Y - ro, 2 * ro, 2 * ro)
                    g.FillEllipse(New SolidBrush(AccentBg), c.X - ri, c.Y - ri, 2 * ri, 2 * ri)
                    g.DrawEllipse(linePen, c.X - ri, c.Y - ri, 2 * ri, 2 * ri)
                    TextRenderer.DrawText(g, "MENU", numFont, New Rectangle(CInt(c.X - ri), CInt(c.Y) - Ui.Px(8), CInt(2 * ri), Ui.Px(16)), Color.Gray,
                                          TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter)

                    For i = 0 To Slots - 1
                        _slot = i
                        Dim rad = SlotAngle(i) * Math.PI / 180
                        Dim cos = CSng(Math.Cos(rad)), sin = CSng(Math.Sin(rad))
                        Dim f = _owner.Settings.Find(layout(i))
                        Dim isz = Ui.Px(26)
                        ' slot number near the MENU circle, icon further out - both on the slot's centre line
                        Dim rn = ri + Ui.Px(11)
                        Dim nx = c.X + rn * cos, ny = c.Y + rn * sin
                        TextRenderer.DrawText(g, CStr(i + 1), numFont, New Rectangle(CInt(nx) - Ui.Px(12), CInt(ny) - Ui.Px(9), Ui.Px(24), Ui.Px(18)), Red,
                                              TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter)
                        If f IsNot Nothing Then
                            Dim ri2 = ro - isz / 2.0F - Ui.Px(6)
                            Dim ix = c.X + ri2 * cos, iy = c.Y + ri2 * sin
                            Using icon = _owner.IconFor(f, isz)
                                g.DrawImage(icon, New Rectangle(CInt(ix - isz / 2), CInt(iy - isz / 2), isz, isz))
                            End Using
                        End If
                        ' name outside the circle, pointing away from the centre
                        Dim name = If(f Is Nothing, "empty", f.Name)
                        Dim lx = c.X + (ro + Ui.Px(8)) * cos, ly = c.Y + (ro + Ui.Px(8)) * sin
                        Dim sz = TextRenderer.MeasureText(name, nameFont)
                        Dim tx As Single
                        If Math.Abs(cos) < 0.2 Then
                            tx = lx - sz.Width / 2.0F
                        ElseIf cos > 0 Then
                            tx = lx
                        Else
                            tx = lx - sz.Width
                        End If
                        Dim ty = If(Math.Abs(sin) < 0.2, ly - sz.Height / 2.0F, If(sin > 0, ly - Ui.Px(2), ly - sz.Height + Ui.Px(2)))
                        TextRenderer.DrawText(g, name, nameFont, New Point(CInt(tx), CInt(ty)), If(f Is Nothing, Color.Gray, Color.Black))
                        Note("name", New RectangleF(CInt(tx), CInt(ty), sz.Width, sz.Height))
                        Dim uc = UseCountText(f)
                        If uc <> "" Then
                            Using small As Font = Ui.F(7.0F)
                                ' outside the name, away from the circle: left of it on the left side (it ran into the circle there)
                                Dim us = TextRenderer.MeasureText(uc, small)
                                Dim ux = If(cos < -0.2, tx - us.Width - Ui.Px(1), tx + sz.Width + Ui.Px(1))
                                Dim uy = ty + (sz.Height - us.Height) / 2.0F
                                TextRenderer.DrawText(g, uc, small, New Point(CInt(ux), CInt(uy)), Color.FromArgb(&H4A, &H64, &H82))
                                Note("count", New RectangleF(CInt(ux), CInt(uy), us.Width, us.Height))
                            End Using
                        End If
                    Next
                End Using
            End Sub

            Protected Overrides Sub OnMouseClick(e As MouseEventArgs)
                MyBase.OnMouseClick(e)
                Dim hit = -1
                If _owner.RadialMode Then
                    hit = SlotAt(e.Location)
                Else
                    For i = 0 To Contexts.KeyCount - 1
                        If KeyRect(i).Contains(e.Location) Then hit = i : Exit For
                    Next
                End If
                If hit < 0 Then Return
                If e.Button = MouseButtons.Right Then
                    _owner.SelectKey(hit, False)
                    ShowKeyMenu(hit, e.Location)
                Else
                    _owner.SelectKey(hit, True)
                End If
            End Sub

            ' right-click on a key or slot: choose, icon, clear - right where you see it (Henrik 2026-12-18)
            Private Sub ShowKeyMenu(i As Integer, at As Point)
                Dim f = _owner.Settings.Find(_owner.CurrentLayout(i))
                Dim menu As New ContextMenuStrip()
                menu.Items.Add("Choose function…", Nothing, Sub() _owner.SelectKey(i, True))
                Dim icon = menu.Items.Add("Choose icon…", Nothing, Sub()
                                                                      If f IsNot Nothing AndAlso PickIcon(_owner, f) Then _owner.LoadContextPublic()
                                                                  End Sub)
                icon.Enabled = f IsNot Nothing
                menu.Items.Add(New ToolStripSeparator())
                Dim clr = menu.Items.Add("Clear", Nothing, Sub() _owner.ClearKey(i))
                clr.Enabled = f IsNot Nothing
                clr.ToolTipText = "Takes the function off this " & If(_owner.RadialMode, "slot", "key") & " - it stays in the list"
                AddHandler menu.Closed, Sub() BeginInvoke(New MethodInvoker(AddressOf menu.Dispose))
                menu.Show(Me, at)
            End Sub
        End Class

        Friend Sub LoadContextPublic()
            LoadContext()
        End Sub
    End Class

End Namespace
