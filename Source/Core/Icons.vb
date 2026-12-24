' KOCH 3Dconnexion Keys - icons: user PNGs, or a generated initials icon coloured by category
' (c) 2026 KOCH Engineering - MIT License

Imports System.Collections.Generic
Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Drawing.Imaging
Imports System.Drawing.Text
Imports System.IO
Imports System.Linq

Namespace Koch3DconnexionKeys

    Public Module Icons

        Public Const LcdSize As Integer = 24

        Public Function CategoryColor(category As String) As Color
            Select Case category
                Case "Part" : Return Color.FromArgb(&H37, &H8A, &HDD)
                Case "Assembly" : Return Color.FromArgb(&H7F, &H77, &HDD)
                Case "Sketch" : Return Color.FromArgb(&H63, &H99, &H22)
                Case "Drawing" : Return Color.FromArgb(&HBA, &H75, &H17)
                Case Else : Return Color.FromArgb(&H5F, &H5E, &H5A)
            End Select
        End Function

        Public Function Initials(name As String) As String
            Dim words = name.Split(New Char() {" "c, "-"c, "_"c, "/"c}, StringSplitOptions.RemoveEmptyEntries)
            If words.Length = 0 Then Return "?"
            If words.Length = 1 Then
                Dim w = words(0)
                Return If(w.Length >= 2, w.Substring(0, 1).ToUpperInvariant() & w.Substring(1, 1).ToLowerInvariant(), w.ToUpperInvariant())
            End If
            Return (words(0).Substring(0, 1) & words(1).Substring(0, 1)).ToUpperInvariant()
        End Function

        ''' <summary>The function's icon at the given size: its PNG if it has one, otherwise generated.</summary>
        Public Function Render(f As KeyFunction, size As Integer) As Bitmap
            Dim bmp As New Bitmap(size, size, PixelFormat.Format32bppArgb)
            Using g = Graphics.FromImage(bmp)
                g.SmoothingMode = SmoothingMode.AntiAlias
                g.InterpolationMode = InterpolationMode.HighQualityBicubic
                g.PixelOffsetMode = PixelOffsetMode.HighQuality
                g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit
                Dim src = LoadUserIcon(f)
                If src IsNot Nothing Then
                    Using src
                        g.DrawImage(src, New Rectangle(0, 0, size, size))
                    End Using
                Else
                    Dim r As New RectangleF(0.5F, 0.5F, size - 1.0F, size - 1.0F)
                    Using path = RoundRect(r, size * 0.18F), brush As New SolidBrush(CategoryColor(f.Category))
                        g.FillPath(brush, path)
                    End Using
                    Dim glyph = StandardGlyph(f)
                    If glyph <> "" Then
                        DrawGlyph(g, glyph, size)
                    Else
                        Dim text = Initials(f.Name)
                        Using font As New Font("Segoe UI", size * 0.38F, FontStyle.Bold, GraphicsUnit.Pixel),
                              sf As New StringFormat With {.Alignment = StringAlignment.Center, .LineAlignment = StringAlignment.Center}
                            g.DrawString(text, font, Brushes.White, New RectangleF(0, 0, size, size + 1), sf)
                        End Using
                    End If
                End If
            End Using
            Return bmp
        End Function

        ''' <summary>24x24 PNG bytes for the 3DxWare profile.</summary>
        Public Function LcdPng(f As KeyFunction) As Byte()
            If Greeting.IsGreeting(f) Then
                Dim g = Greeting.Png(f)
                If g IsNot Nothing Then Return g
            End If
            Using bmp = Render(f, LcdSize), ms As New MemoryStream()
                bmp.Save(ms, ImageFormat.Png)
                Return ms.ToArray()
            End Using
        End Function

        Private Function LoadUserIcon(f As KeyFunction) As Image
            If String.IsNullOrEmpty(f.Icon) Then Return Nothing
            Dim p = Path.Combine(Settings.IconFolder, f.Icon)
            If Not File.Exists(p) Then Return Nothing
            Try
                ' load without locking the file
                Return Image.FromStream(New MemoryStream(File.ReadAllBytes(p)))
            Catch
                Return Nothing
            End Try
        End Function

        ''' <summary>Copies a PNG/JPG/BMP chosen by the user into the icon folder; returns the stored file name.</summary>
        Public Function ImportIcon(sourceFile As String, f As KeyFunction) As String
            Directory.CreateDirectory(Settings.IconFolder)
            Dim name = f.Id & ".png"
            Using img = Image.FromStream(New MemoryStream(File.ReadAllBytes(sourceFile))),
                  bmp As New Bitmap(64, 64, PixelFormat.Format32bppArgb)
                Using g = Graphics.FromImage(bmp)
                    g.InterpolationMode = InterpolationMode.HighQualityBicubic
                    g.DrawImage(img, New Rectangle(0, 0, 64, 64))
                End Using
                bmp.Save(Path.Combine(Settings.IconFolder, name), ImageFormat.Png)
            End Using
            Return name
        End Function

        ' Built-in functions such as Undo and Save have no Alibre icon - draw a symbol instead of initials.
        ' Recognised by the keyboard shortcut (Windows' standard ones), so a renamed function keeps its symbol.
        Private ReadOnly _glyphByShortcut As New Dictionary(Of String, String)(StringComparer.OrdinalIgnoreCase) From {
            {"CTRL+Z", "undo"}, {"CTRL+Y", "redo"}, {"CTRL+S", "save"}, {"CTRL+C", "copy"}, {"CTRL+V", "paste"},
            {"CTRL+A", "selectall"}, {"DELETE", "delete"}, {"DEL", "delete"}, {"ESC", "escape"}, {"ESCAPE", "escape"},
            {"ENTER", "enter"}, {"RETURN", "enter"}}

        Friend Function StandardGlyph(f As KeyFunction) As String
            If f Is Nothing Then Return ""
            ' functions the add-on runs itself are written to 3DxWare with an invisible key - the symbol follows the real shortcut
            Dim sc = If(String.IsNullOrWhiteSpace(f.RealShortcut), f.Shortcut, f.RealShortcut)
            If String.IsNullOrWhiteSpace(sc) Then Return ""
            Dim key = sc.Replace(" ", "")
            Dim glyph As String = Nothing
            Return If(_glyphByShortcut.TryGetValue(key, glyph), glyph, "")
        End Function

        ' white symbol on the coloured tile, drawn for any size (24 px on the LCD, 20/48 px in the dialog)
        Private Sub DrawGlyph(g As Graphics, glyph As String, size As Integer)
            Dim s = CSng(size)
            Dim w = Math.Max(1.6F, s * 0.1F)
            Using pen As New Pen(Color.White, w) With {.StartCap = LineCap.Round, .EndCap = LineCap.Round, .LineJoin = LineJoin.Round},
                  thin As New Pen(Color.White, Math.Max(1.2F, s * 0.075F)) With {.LineJoin = LineJoin.Round}
                Select Case glyph
                    Case "undo", "redo"
                        Dim st = g.Save()
                        If glyph = "redo" Then
                            g.TranslateTransform(s, 0)
                            g.ScaleTransform(-1, 1)
                        End If
                        ' a hook from the right side over the top to the left, arrow head at its left end pointing down-left
                        Dim r = s * 0.24F
                        Dim cx = s * 0.52F, cy = s * 0.56F
                        g.DrawArc(pen, cx - r, cy - r, 2 * r, 2 * r, 200.0F, 210.0F)
                        Dim tip As New PointF(cx - r * 1.02F, cy + r * 0.55F)
                        Dim head = s * 0.2F
                        Using b As New SolidBrush(Color.White)
                            g.FillPolygon(b, {tip, New PointF(tip.X - head * 0.55F, tip.Y - head * 0.85F),
                                              New PointF(tip.X + head * 0.75F, tip.Y - head * 0.55F)})
                        End Using
                        g.Restore(st)
                    Case "save"
                        ' floppy disk: body, shutter at the top, label at the bottom
                        Dim body As New RectangleF(s * 0.24F, s * 0.24F, s * 0.52F, s * 0.52F)
                        g.DrawRectangle(thin, body.X, body.Y, body.Width, body.Height)
                        Using b As New SolidBrush(Color.White)
                            g.FillRectangle(b, s * 0.36F, s * 0.24F, s * 0.26F, s * 0.15F)
                        End Using
                        g.DrawRectangle(thin, s * 0.34F, s * 0.52F, s * 0.32F, s * 0.24F)
                    Case "copy"
                        g.DrawRectangle(thin, s * 0.24F, s * 0.22F, s * 0.36F, s * 0.4F)
                        Using b As New SolidBrush(Color.White)
                            g.FillRectangle(b, s * 0.4F, s * 0.38F, s * 0.36F, s * 0.4F)
                        End Using
                    Case "paste"
                        ' clipboard with its clip
                        g.DrawRectangle(thin, s * 0.27F, s * 0.25F, s * 0.46F, s * 0.52F)
                        Using b As New SolidBrush(Color.White)
                            g.FillRectangle(b, s * 0.39F, s * 0.19F, s * 0.22F, s * 0.12F)
                            g.FillRectangle(b, s * 0.36F, s * 0.45F, s * 0.28F, s * 0.06F)
                            g.FillRectangle(b, s * 0.36F, s * 0.58F, s * 0.28F, s * 0.06F)
                        End Using
                    Case "selectall"
                        Using dash As New Pen(Color.White, Math.Max(1.2F, s * 0.075F)) With {.DashStyle = DashStyle.Dash}
                            g.DrawRectangle(dash, s * 0.24F, s * 0.24F, s * 0.52F, s * 0.52F)
                        End Using
                        Using b As New SolidBrush(Color.White)
                            g.FillRectangle(b, s * 0.38F, s * 0.38F, s * 0.24F, s * 0.24F)
                        End Using
                    Case "delete"
                        g.DrawLine(pen, s * 0.32F, s * 0.32F, s * 0.68F, s * 0.68F)
                        g.DrawLine(pen, s * 0.68F, s * 0.32F, s * 0.32F, s * 0.68F)
                    Case "enter"
                        ' return arrow: down the right side, then left with an arrow head
                        g.DrawLines(pen, {New PointF(s * 0.7F, s * 0.26F), New PointF(s * 0.7F, s * 0.58F), New PointF(s * 0.38F, s * 0.58F)})
                        Dim head = s * 0.17F
                        Using b As New SolidBrush(Color.White)
                            g.FillPolygon(b, {New PointF(s * 0.24F, s * 0.58F), New PointF(s * 0.24F + head, s * 0.58F - head * 0.75F),
                                              New PointF(s * 0.24F + head, s * 0.58F + head * 0.75F)})
                        End Using
                    Case "escape"
                        Using font As New Font("Segoe UI", s * 0.32F, FontStyle.Bold, GraphicsUnit.Pixel),
                              sf As New StringFormat With {.Alignment = StringAlignment.Center, .LineAlignment = StringAlignment.Center}
                            g.DrawString("Esc", font, Brushes.White, New RectangleF(-2, 0, s + 4, s + 1), sf)
                        End Using
                End Select
            End Using
        End Sub

        Private Function RoundRect(r As RectangleF, radius As Single) As GraphicsPath
            Dim d = radius * 2
            Dim p As New GraphicsPath()
            p.AddArc(r.X, r.Y, d, d, 180, 90)
            p.AddArc(r.Right - d, r.Y, d, d, 270, 90)
            p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90)
            p.AddArc(r.X, r.Bottom - d, d, d, 90, 90)
            p.CloseFigure()
            Return p
        End Function
    End Module

End Namespace
