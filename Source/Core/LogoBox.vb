' KOCH 3Dconnexion Keys - the KOCH Engineering logo in the windows
' (c) 2026 KOCH Engineering - MIT License

Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Windows.Forms

Namespace Koch3DconnexionKeys

    ''' <summary>The logo (images\koch-logo.png, in the DLL), 34 pixels high at 100 % unless another height is given.
    ''' The picture is five times bigger, so it is sharp at 125 % and 150 % too.</summary>
    Friend Class LogoBox
        Inherits Control
        Private Shared _logo As Bitmap

        Private Shared ReadOnly Property Logo As Bitmap
            Get
                If _logo Is Nothing Then
                    Using st = GetType(LogoBox).Assembly.GetManifestResourceStream("koch-logo.png"), src = Image.FromStream(st)
                        _logo = New Bitmap(src)
                    End Using
                End If
                Return _logo
            End Get
        End Property

        Public Sub New(Optional height As Integer = 34)
            DoubleBuffered = True
            Cursor = Cursors.Hand
            BackColor = Color.White
            AccessibleName = "KOCH Engineering"
            TabStop = False
            Dim h = Ui.Px(height)
            Size = New Size(CInt(h * Logo.Width / Logo.Height), h)
        End Sub

        Protected Overrides Sub OnPaint(e As PaintEventArgs)
            Dim g = e.Graphics
            If Width <> Logo.Width Then
                g.InterpolationMode = InterpolationMode.HighQualityBicubic
                g.PixelOffsetMode = PixelOffsetMode.HighQuality
            End If
            Using at As New Imaging.ImageAttributes()
                at.SetWrapMode(WrapMode.TileFlipXY)      ' no pale edge when it is scaled
                g.DrawImage(Logo, New Rectangle(0, 0, Width, Height), 0, 0, Logo.Width, Logo.Height, GraphicsUnit.Pixel, at)
            End Using
        End Sub
    End Class

End Namespace
