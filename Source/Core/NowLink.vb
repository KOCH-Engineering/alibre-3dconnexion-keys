' KOCH 3Dconnexion Keys - "● Alibre is in Part" beside the mode tabs
' (c) 2026 KOCH Engineering - MIT License

Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Windows.Forms

Namespace Koch3DconnexionKeys

    ''' <summary>A green dot and an underlined text, e.g. "Alibre is in Part".</summary>
    Friend Class NowLink
        Inherits Control
        Private ReadOnly _font As Font = Ui.F(8.5F, FontStyle.Underline)

        Public Sub New()
            DoubleBuffered = True
            Cursor = Cursors.Hand
            BackColor = Color.White
        End Sub

        Public ReadOnly Property WantedWidth As Integer
            Get
                Return Ui.Px(14) + TextRenderer.MeasureText(Text, _font).Width + Ui.Px(2)
            End Get
        End Property

        Protected Overrides Sub OnPaint(e As PaintEventArgs)
            Dim g = e.Graphics
            g.SmoothingMode = SmoothingMode.AntiAlias
            Dim d = Ui.Px(8)
            Using dot As New SolidBrush(Color.FromArgb(&H2E, &H9E, &H4F))
                g.FillEllipse(dot, 1, (Height - d) \ 2 + 1, d, d)
            End Using
            TextRenderer.DrawText(g, Text, _font, New Rectangle(Ui.Px(12), 0, Width - Ui.Px(12), Height), Color.FromArgb(&H18, &H5F, &HA5),
                                  TextFormatFlags.VerticalCenter Or TextFormatFlags.Left Or TextFormatFlags.EndEllipsis)
        End Sub
    End Class

End Namespace
