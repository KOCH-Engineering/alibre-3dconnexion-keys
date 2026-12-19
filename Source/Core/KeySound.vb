' KOCH 3Dconnexion Keys - an optional click when a key is pressed (off by default)
' (c) 2026 KOCH Engineering - MIT License
'
' Feedback that the key was taken, also when Alibre takes a moment to react (Henrik 2026-12-19: "Cherry key").
' The sound is made here, not a recording: two short damped tones - the switch's click and, 12 ms later, a softer
' bottom-out - like a mechanical keyboard key. Every key goes through the add-on, so every key clicks.

Imports System.IO
Imports System.Media

Namespace Koch3DconnexionKeys

    Public Module KeySound

        Private _enabled As Boolean
        ' made ready when turned on, so the first key press doesn't build the sound inside the keyboard hook
        Public Property Enabled As Boolean
            Get
                Return _enabled
            End Get
            Set(value As Boolean)
                _enabled = value
                If value Then Prepare()
            End Set
        End Property

        Private Sub Prepare()
            Try
                If _player Is Nothing Then
                    _player = New SoundPlayer(New MemoryStream(MakeClick()))
                    _player.Load()
                End If
            Catch ex As Exception
                Log("Click sound failed: " & ex.Message)
            End Try
        End Sub

        Private _player As SoundPlayer
        Public Log As Action(Of String) = Sub(x)
                                          End Sub
        Private _logged As Boolean

        Public Sub Play()
            If Not Enabled Then Return
            Try
                If _player Is Nothing Then Prepare()
                If _player Is Nothing Then Return
                _player.Play()          ' async - never holds up the key
                If Not _logged Then
                    _logged = True
                    Log("Click sound played (" & _player.Stream.Length & " bytes)")
                End If
            Catch ex As Exception
                Log("Click sound failed: " & ex.Message)
            End Try
        End Sub

        ' 44.1 kHz, 16-bit mono WAV, ~45 ms
        Private Function MakeClick() As Byte()
            Const rate = 44100
            Dim n = CInt(rate * 0.06)
            Dim samples(n - 1) As Double
            Dim rnd As New Random(7)
            ' the click: bright, very short
            AddHit(samples, rate, 0.0, 1.0, {2900.0, 4600.0, 6800.0}, 0.003, rnd)
            ' the bottom-out: lower, softer
            AddHit(samples, rate, 0.014, 0.6, {1300.0, 2300.0}, 0.0045, rnd)
            Dim peak = 0.0
            For Each v In samples
                peak = Math.Max(peak, Math.Abs(v))
            Next
            Dim scale = If(peak > 0, 0.85 * 32767 / peak, 0)
            Using ms As New MemoryStream(), w As New BinaryWriter(ms)
                Dim dataLen = n * 2
                w.Write(Text.Encoding.ASCII.GetBytes("RIFF")) : w.Write(36 + dataLen)
                w.Write(Text.Encoding.ASCII.GetBytes("WAVEfmt ")) : w.Write(16) : w.Write(CShort(1)) : w.Write(CShort(1))
                w.Write(rate) : w.Write(rate * 2) : w.Write(CShort(2)) : w.Write(CShort(16))
                w.Write(Text.Encoding.ASCII.GetBytes("data")) : w.Write(dataLen)
                For Each v In samples
                    w.Write(CShort(Math.Max(-32767, Math.Min(32767, v * scale))))
                Next
                Return ms.ToArray()
            End Using
        End Function

        Private Sub AddHit(samples As Double(), rate As Integer, at As Double, level As Double, freqs As Double(), tau As Double, rnd As Random)
            Dim start = CInt(at * rate)
            For i = start To samples.Length - 1
                Dim t = (i - start) / CDbl(rate)
                Dim env = Math.Exp(-t / tau)
                If env < 0.0005 Then Exit For
                Dim v = 0.0
                For Each f In freqs
                    v += Math.Sin(2 * Math.PI * f * t)
                Next
                v = v / freqs.Length + (rnd.NextDouble() * 2 - 1) * 0.35 * Math.Exp(-t / (tau * 0.4))   ' a little noise at the start
                samples(i) += level * env * v
            Next
        End Sub

    End Module

End Namespace
