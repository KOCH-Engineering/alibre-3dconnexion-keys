' KOCH 3Dconnexion Keys - About window (KOCH Engineering, Henrik J. Koch, Denmark) - common to all KOCH add-ons
Imports System.Drawing
Imports System.Windows.Forms

Namespace Koch3DconnexionKeys

    Friend Class AboutForm
        Inherits Form

        Private Const LinkedIn As String = "https://www.linkedin.com/in/henrikjkoch/"
        Private Const GitHub As String = "https://github.com/KOCH-Engineering/alibre-3dconnexion-keys"

        Public Sub New()
            Text = "About"
            FormBorderStyle = FormBorderStyle.FixedDialog
            MaximizeBox = False : MinimizeBox = False : ShowInTaskbar = False
            StartPosition = FormStartPosition.CenterParent
            BackColor = Color.White
            Font = Ui.F(9.0F)
            ClientSize = New Size(Ui.Px(360), Ui.Px(330))

            Dim y = Ui.Px(18)
            Try
                Dim ico = IO.Path.Combine(Plugin.AddOnFolder, "Koch3DconnexionKeys.ico")
                If IO.File.Exists(ico) Then
                    Using i As New Icon(ico, 64, 64)
                        Dim pb As New PictureBox With {.Image = i.ToBitmap(), .SizeMode = PictureBoxSizeMode.Zoom,
                                                       .Size = New Size(Ui.Px(64), Ui.Px(64)), .Location = New Point((ClientSize.Width - Ui.Px(64)) \ 2, y)}
                        Controls.Add(pb)
                    End Using
                    y += Ui.Px(72)
                End If
            Catch
            End Try

            y = Centered("3Dconnexion Keys", Ui.F(12.0F, FontStyle.Bold), Color.Black, y) + 2
            y = Centered("for Alibre Design · version " & Plugin.Version, Font, Color.Gray, y)
            Dim upd As New LinkLabel With {.Text = "Check for updates", .Font = Ui.F(8.25F), .AutoSize = False,
                                           .LinkBehavior = LinkBehavior.HoverUnderline, .TextAlign = ContentAlignment.MiddleCenter,
                                           .Location = New Point(0, y), .Size = New Size(ClientSize.Width, Ui.Px(18))}
            AddHandler upd.LinkClicked, Sub() Updater.CheckNow(Me)
            Controls.Add(upd)
            y = upd.Bottom
            ' the daily check can be switched off here at any time
            Dim auto As New CheckBox With {.Text = "Check automatically once a day", .Font = Ui.F(8.0F),
                                           .ForeColor = Color.Gray, .AutoSize = True, .Checked = Updater.AutoCheck}
            auto.Location = New Point((ClientSize.Width - auto.PreferredSize.Width) \ 2, y)
            AddHandler auto.CheckedChanged, Sub() Updater.AutoCheck = auto.Checked
            Controls.Add(auto)
            y = auto.Bottom + 2
            ' the user packs log and settings into a zip and mails it - nothing is sent by the add-on itself
            Dim rep As New LinkLabel With {.Text = "Report a problem…", .Font = Ui.F(8.25F), .AutoSize = False,
                                           .LinkBehavior = LinkBehavior.HoverUnderline, .TextAlign = ContentAlignment.MiddleCenter,
                                           .Location = New Point(0, y), .Size = New Size(ClientSize.Width, Ui.Px(18))}
            AddHandler rep.LinkClicked, Sub() ProblemReport.ShowFor(Me, "3Dconnexion Keys", Plugin.Version, ReportFiles())
            Controls.Add(rep)
            y = rep.Bottom + 12
            Dim logo As New LogoBox(48)
            logo.Location = New Point((ClientSize.Width - logo.Width) \ 2, y)
            AddHandler logo.Click, Sub()
                                       Try
                                           Diagnostics.Process.Start(LinkedIn)
                                       Catch
                                       End Try
                                   End Sub
            Controls.Add(logo)
            y = logo.Bottom + Ui.Px(6)
            y = CenteredLink("Henrik J. Koch", Ui.F(10.0F), LinkedIn, y)
            y = Centered("Denmark", Ui.F(10.0F), Color.DimGray, y)
            y = Centered("© " & Ui.Years(Date.Now) & " KOCH Engineering", Font, Color.DimGray, y + 6) + 10
            y = CenteredLink("Source code and user guide on GitHub", Font, GitHub, y)
            y = Centered("Designed and engineered by KOCH Engineering", Ui.F(8.0F, FontStyle.Italic), Color.Gray, y + 4)
            y = Centered("coded with help from Claude (Anthropic)", Ui.F(8.0F, FontStyle.Italic), Color.Gray, y)
            y = CenteredLink("Project page: see what it does", Ui.F(8.25F), "https://koch-engineering.github.io/alibre-3dconnexion-keys/", y + 6)
            y = CenteredLink("Find it useful?  ♥ Sponsor KOCH Engineering", Ui.F(8.25F), "https://github.com/sponsors/KOCH-Engineering?frequency=one-time", y + 2)

            Dim ok As New Button With {.Text = "Close", .Size = New Size(Ui.Px(84), Ui.Px(28)), .DialogResult = DialogResult.OK}
            ok.Location = New Point((ClientSize.Width - ok.Width) \ 2, y + Ui.Px(12))
            Controls.Add(ok)
            AcceptButton = ok : CancelButton = ok
            ClientSize = New Size(ClientSize.Width, ok.Bottom + Ui.Px(14))
        End Sub

        Private Shared Function AppData(rel As String) As String
            Return IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "KOCH Engineering", rel)
        End Function

        ' what goes into a problem report
        Private Shared Function ReportFiles() As String()
            Usage.Save()            ' the latest counts in the report
            Return New String() {LogFile.CurrentPath, LogFile.OldPath,
                                            Settings.FilePath,
                                            IO.Path.Combine(Settings.Folder, "modes2.txt"),
                                            IO.Path.Combine(Settings.Folder, "usage.txt"),
                                            IO.Path.Combine(Settings.Folder, "alibre-shortcuts.txt"),
                                            DxWareProfile.FindProfile(),
                                            AppData("updates-alibre-3dconnexion-keys.ini")}
        End Function

        Private Function Centered(text As String, f As Font, c As Color, y As Integer) As Integer
            Dim l As New Label With {.Text = text, .Font = f, .ForeColor = c, .AutoSize = False,
                                     .TextAlign = ContentAlignment.MiddleCenter, .Location = New Point(0, y),
                                     .Size = New Size(ClientSize.Width, TextRenderer.MeasureText(text, f).Height + Ui.Px(2))}
            Controls.Add(l)
            Return l.Bottom
        End Function

        Private Function CenteredLink(text As String, f As Font, url As String, y As Integer) As Integer
            Dim l As New LinkLabel With {.Text = text, .Font = f, .AutoSize = False, .LinkBehavior = LinkBehavior.HoverUnderline,
                                         .LinkColor = Color.FromArgb(&H18, &H5F, &HA5), .TextAlign = ContentAlignment.MiddleCenter,
                                         .Location = New Point(0, y), .Size = New Size(ClientSize.Width, TextRenderer.MeasureText(text, f).Height + Ui.Px(2))}
            AddHandler l.LinkClicked, Sub()
                                          Try
                                              Diagnostics.Process.Start(url)
                                          Catch
                                          End Try
                                      End Sub
            Controls.Add(l)
            Return l.Bottom
        End Function
    End Class

End Namespace
