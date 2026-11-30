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
            Font = New Font("Segoe UI", 9.0F)
            ClientSize = New Size(360, 330)

            Dim y = 18
            Try
                Dim ico = IO.Path.Combine(Plugin.AddOnFolder, "Koch3DconnexionKeys.ico")
                If IO.File.Exists(ico) Then
                    Using i As New Icon(ico, 64, 64)
                        Dim pb As New PictureBox With {.Image = i.ToBitmap(), .SizeMode = PictureBoxSizeMode.CenterImage,
                                                       .Size = New Size(64, 64), .Location = New Point((ClientSize.Width - 64) \ 2, y)}
                        Controls.Add(pb)
                    End Using
                    y += 72
                End If
            Catch
            End Try

            y = Centered("3Dconnexion Keys", New Font("Segoe UI", 12.0F, FontStyle.Bold), Color.Black, y) + 2
            y = Centered("for Alibre Design · version " & Plugin.Version, Font, Color.Gray, y)
            Dim upd As New LinkLabel With {.Text = "Check for updates", .Font = New Font("Segoe UI", 8.25F), .AutoSize = False,
                                           .LinkBehavior = LinkBehavior.HoverUnderline, .TextAlign = ContentAlignment.MiddleCenter,
                                           .Location = New Point(0, y), .Size = New Size(ClientSize.Width, 18)}
            AddHandler upd.LinkClicked, Sub() Updater.CheckNow(Me)
            Controls.Add(upd)
            y = upd.Bottom
            ' the daily check can be switched off here at any time
            Dim auto As New CheckBox With {.Text = "Check automatically once a day", .Font = New Font("Segoe UI", 8.0F),
                                           .ForeColor = Color.Gray, .AutoSize = True, .Checked = Updater.AutoCheck}
            auto.Location = New Point((ClientSize.Width - auto.PreferredSize.Width) \ 2, y)
            AddHandler auto.CheckedChanged, Sub() Updater.AutoCheck = auto.Checked
            Controls.Add(auto)
            y = auto.Bottom + 2
            ' the user packs log and settings into a zip and mails it - nothing is sent by the add-on itself
            Dim rep As New LinkLabel With {.Text = "Report a problem…", .Font = New Font("Segoe UI", 8.25F), .AutoSize = False,
                                           .LinkBehavior = LinkBehavior.HoverUnderline, .TextAlign = ContentAlignment.MiddleCenter,
                                           .Location = New Point(0, y), .Size = New Size(ClientSize.Width, 18)}
            AddHandler rep.LinkClicked, Sub() ProblemReport.ShowFor(Me, "3Dconnexion Keys", Plugin.Version, ReportFiles())
            Controls.Add(rep)
            y = rep.Bottom + 12
            y = CenteredLink("KOCH Engineering", New Font("Segoe UI", 11.0F, FontStyle.Bold), LinkedIn, y)
            y = CenteredLink("Henrik J. Koch", New Font("Segoe UI", 10.0F), LinkedIn, y)
            y = Centered("Denmark", New Font("Segoe UI", 10.0F), Color.DimGray, y)
            y = Centered("© 2026 KOCH Engineering", Font, Color.DimGray, y + 6) + 10
            y = CenteredLink("Source code and user guide on GitHub", Font, GitHub, y)
            y = Centered("Built with Claude (Anthropic)", New Font("Segoe UI", 8.0F, FontStyle.Italic), Color.Gray, y + 4)
            y = CenteredLink("Find it useful?  ☕ Buy me a coffee", New Font("Segoe UI", 8.25F), "https://buymeacoffee.com/henrikkoch", y + 6)

            Dim ok As New Button With {.Text = "Close", .Size = New Size(84, 28), .DialogResult = DialogResult.OK}
            ok.Location = New Point((ClientSize.Width - ok.Width) \ 2, y + 12)
            Controls.Add(ok)
            AcceptButton = ok : CancelButton = ok
            ClientSize = New Size(ClientSize.Width, ok.Bottom + 14)
        End Sub

        Private Shared Function AppData(rel As String) As String
            Return IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "KOCH Engineering", rel)
        End Function

        ' what goes into a problem report
        Private Shared Function ReportFiles() As String()
            Return New String() {IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Alibre AddOns", "Koch3DconnexionKeys", "addon.log"),
                                            Settings.FilePath,
                                            IO.Path.Combine(Settings.Folder, "modes2.txt"),
                                            DxWareProfile.FindProfile(),
                                            AppData("updates-alibre-3dconnexion-keys.ini")}
        End Function

        Private Function Centered(text As String, f As Font, c As Color, y As Integer) As Integer
            Dim l As New Label With {.Text = text, .Font = f, .ForeColor = c, .AutoSize = False,
                                     .TextAlign = ContentAlignment.MiddleCenter, .Location = New Point(0, y),
                                     .Size = New Size(ClientSize.Width, TextRenderer.MeasureText(text, f).Height + 2)}
            Controls.Add(l)
            Return l.Bottom
        End Function

        Private Function CenteredLink(text As String, f As Font, url As String, y As Integer) As Integer
            Dim l As New LinkLabel With {.Text = text, .Font = f, .AutoSize = False, .LinkBehavior = LinkBehavior.HoverUnderline,
                                         .LinkColor = Color.FromArgb(&H18, &H5F, &HA5), .TextAlign = ContentAlignment.MiddleCenter,
                                         .Location = New Point(0, y), .Size = New Size(ClientSize.Width, TextRenderer.MeasureText(text, f).Height + 2)}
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
