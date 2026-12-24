' KOCH 3Dconnexion Keys - the season greeting's invitation: Santa (or a firework) with a speech bubble, once a season
' (c) 2026 KOCH Engineering - MIT License
'
' Henrik 2026-12-24: "hvordan får vi lokket folk ind og klikke på den - en taleboble med Merry Christmas - try this!".
' Shown once per greeting (Christmas, then New Year) a little after Alibre has started, at the bottom right of the
' screen like a notification; never takes the focus from Alibre. "Try it!" turns the greeting on at once.
' Part of the season greeting - goes with Greeting.vb (TODO.md).

Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Windows.Forms

Namespace Koch3DconnexionKeys

    Public Class GreetingBubble
        Inherits Form

        Private ReadOnly _kind As String
        Private ReadOnly _picture As Image
        Private ReadOnly _snow As New List(Of PointF)
        Public Event TryIt()

        Private ReadOnly _enterprise As Boolean
        Private _turnedOn As Boolean
        Private ReadOnly _notNow As Button        ' after "Try it!": the bubble tells how to play, the user does it

        Public Sub New(kind As String, near As Form, enterprise As Boolean)
            _kind = kind
            _enterprise = enterprise
            FormBorderStyle = FormBorderStyle.None
            ShowInTaskbar = False
            TopMost = True
            StartPosition = FormStartPosition.Manual
            AutoScaleMode = AutoScaleMode.None
            Font = Ui.F(9.5F)
            DoubleBuffered = True
            ClientSize = New Size(Ui.Px(430), Ui.Px(168))
            Dim res = If(kind = Greeting.NewYear, "greeting-big-ny.png", "greeting-big-xmas.png")
            Using st = GetType(GreetingBubble).Assembly.GetManifestResourceStream(res)
                If st IsNot Nothing Then _picture = Image.FromStream(st)
            End Using
            Dim rnd As New Random(24)
            For i = 0 To 40
                _snow.Add(New PointF(CSng(rnd.NextDouble() * ClientSize.Width), CSng(rnd.NextDouble() * ClientSize.Height)))
            Next

            Dim tryIt As New Button With {.Text = If(kind = Greeting.NewYear, "Try it!", "Try it!"), .FlatStyle = FlatStyle.Flat,
                                          .BackColor = Color.FromArgb(&HC4, &H5A, &H0), .ForeColor = Color.White,
                                          .Font = Ui.F(9.5F, FontStyle.Bold), .Size = New Size(Ui.Px(96), Ui.Px(30)),
                                          .Location = New Point(Ui.Px(128), Ui.Px(122)), .Cursor = Cursors.Hand}
            tryIt.FlatAppearance.BorderSize = 0
            ' "Try it!" turns it on and then shows how to play it - no sound by itself (Henrik 2026-12-24: "det skulle
            ' folk kunne guides til selv at gøre")
            AddHandler tryIt.Click, Sub()
                                        RaiseEvent TryIt()
                                        _turnedOn = True
                                        tryIt.Visible = False
                                        _notNow.Text = "OK"
                                        Invalidate()
                                    End Sub
            _notNow = New Button With {.Text = "Not now", .FlatStyle = FlatStyle.Flat, .BackColor = Color.White, .ForeColor = Color.FromArgb(&H44, &H44, &H44),
                                           .Size = New Size(Ui.Px(84), Ui.Px(30)), .Location = New Point(Ui.Px(232), Ui.Px(122)), .Cursor = Cursors.Hand}
            Dim notNow = _notNow
            notNow.FlatAppearance.BorderColor = Color.FromArgb(&HBB, &HBB, &HBB)
            AddHandler notNow.Click, Sub() Close()
            Controls.Add(tryIt)
            Controls.Add(notNow)

            ' bottom right of the screen Alibre is on, above the taskbar
            Dim scr = If(near IsNot Nothing AndAlso Not near.IsDisposed, Screen.FromControl(near), Screen.PrimaryScreen).WorkingArea
            Location = New Point(scr.Right - Width - Ui.Px(24), scr.Bottom - Height - Ui.Px(24))

            ' it goes by itself after a minute
            Dim t As New Timer With {.Interval = 60000}
            AddHandler t.Tick, Sub()
                                   t.Stop()
                                   If Not IsDisposed Then Close()
                               End Sub
            t.Start()
        End Sub

        Protected Overrides ReadOnly Property ShowWithoutActivation As Boolean
            Get
                Return True     ' never take the focus from Alibre
            End Get
        End Property

        Protected Overrides ReadOnly Property CreateParams As CreateParams
            Get
                Dim cp = MyBase.CreateParams
                cp.ExStyle = cp.ExStyle Or &H8 Or &H80     ' WS_EX_TOPMOST, WS_EX_TOOLWINDOW
                cp.ClassStyle = cp.ClassStyle Or &H20000  ' CS_DROPSHADOW
                Return cp
            End Get
        End Property

        Protected Overrides Sub OnPaint(e As PaintEventArgs)
            Dim g = e.Graphics
            g.SmoothingMode = SmoothingMode.AntiAlias
            g.TextRenderingHint = Drawing.Text.TextRenderingHint.ClearTypeGridFit
            Dim night = If(_kind = Greeting.NewYear, Color.FromArgb(&H2A, &H10, &H4A), Color.FromArgb(&HE, &H1E, &H4A))
            Using bg As New LinearGradientBrush(ClientRectangle, Color.FromArgb(&H6, &HA, &H1E), night, LinearGradientMode.Vertical)
                g.FillRectangle(bg, ClientRectangle)
            End Using
            Using flake As New SolidBrush(Color.FromArgb(150, 255, 255, 255))
                For Each p In _snow
                    g.FillEllipse(flake, p.X, p.Y, Ui.Px(2), Ui.Px(2))
                Next
            End Using
            ' Santa / the firework, who says it
            If _picture IsNot Nothing Then
                g.InterpolationMode = InterpolationMode.HighQualityBicubic
                g.DrawImage(_picture, New Rectangle(Ui.Px(14), Ui.Px(52), Ui.Px(80), Ui.Px(80)))
            End If
            ' the speech bubble, its tail pointing at him
            Dim b As New Rectangle(Ui.Px(110), Ui.Px(12), Ui.Px(306), Ui.Px(100))
            Using path = Bubble(b, Ui.Px(14), New Point(Ui.Px(88), Ui.Px(84))), white As New SolidBrush(Color.White),
                  edge As New Pen(Color.FromArgb(&HF0, &HC0, &H40), Ui.Px(2))
                g.FillPath(white, path)
                g.DrawPath(edge, path)
            End Using
            Dim title = If(_kind = Greeting.NewYear, "Happy New Year!", "Merry Christmas!")
            Dim body = If(_kind = Greeting.NewYear,
                          "Try the New Year greeting on your SpaceMouse: fireworks, champagne and Auld Lang Syne - a sound on every key.",
                          "Try the Christmas greeting on your SpaceMouse: Santa, Rudolph and a tune on every key.")
            If _turnedOn Then
                title = "Now press a key!"
                body = If(_enterprise,
                          "Every key on your SpaceMouse plays a tune. The last key, Sound off, stops it - pressed twice, your own keys are back.",
                          "Press MENU on your SpaceMouse (the left button on a Compact) and pick a slot - each plays a tune. Sound off twice: your own menu is back.")
            End If
            Using tf = Ui.F(13.0F, FontStyle.Bold), bf = Ui.F(9.0F), red As New SolidBrush(Color.FromArgb(&HC0, &H10, &H18)),
                  dark As New SolidBrush(Color.FromArgb(&H30, &H30, &H30))
                g.DrawString(title, tf, red, New RectangleF(b.X + Ui.Px(12), b.Y + Ui.Px(8), b.Width - Ui.Px(24), Ui.Px(26)))
                g.DrawString(body, bf, dark, New RectangleF(b.X + Ui.Px(12), b.Y + Ui.Px(36), b.Width - Ui.Px(24), b.Height - Ui.Px(40)))
            End Using
            ' who it is from, signed at the bottom right of the bubble
            Using sf = Ui.F(8.5F, FontStyle.Italic Or FontStyle.Bold), sb As New SolidBrush(Color.FromArgb(&HC4, &H5A, &H0)),
                  fmt As New StringFormat With {.Alignment = StringAlignment.Far}
                g.DrawString("KOCH Engineering", sf, sb, New RectangleF(b.X, b.Bottom - Ui.Px(22), b.Width - Ui.Px(14), Ui.Px(18)), fmt)
            End Using
            Using small = Ui.F(7.5F), grey As New SolidBrush(Color.FromArgb(&HB8, &HC0, &HD8))
                g.DrawString("Until 6 January · 3Dconnexion Keys › Settings… › Season greeting", small, grey, Ui.Px(110), Ui.Px(154) - Ui.Px(2))
            End Using
        End Sub

        ''' <summary>A rounded rectangle with a tail to the given point.</summary>
        Private Shared Function Bubble(r As Rectangle, radius As Integer, tip As Point) As GraphicsPath
            Dim p As New GraphicsPath()
            Dim d = radius * 2
            p.AddArc(r.X, r.Y, d, d, 180, 90)
            p.AddArc(r.Right - d, r.Y, d, d, 270, 90)
            p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90)
            p.AddArc(r.X, r.Bottom - d, d, d, 90, 90)
            ' the tail, out of the left side near the bottom
            p.AddLine(r.X, r.Bottom - radius - Ui.Px(4), tip.X, tip.Y)
            p.AddLine(tip.X, tip.Y, r.X, r.Bottom - radius - Ui.Px(26))
            p.CloseFigure()
            Return p
        End Function

    End Class

End Namespace
