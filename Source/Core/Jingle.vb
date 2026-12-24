' KOCH 3Dconnexion Keys - the season greeting's sounds (Christmas, New Year)
' (c) 2026 KOCH Engineering - MIT License
'
' Made here like the click (KeySound), not recordings: tunes from before 1900 that anyone may use (Jingle Bells
' 1857, We Wish You a Merry Christmas, Deck the Halls, O Tannenbaum, Silent Night 1818, Auld Lang Syne 1788),
' played with a music-box bell, plus a few effects (sleigh bells, fireworks, clock, champagne, glasses).
' Henrik 2026-12-24: "knapper afspiller jule-jingler".

Imports System.IO
Imports System.Media

Namespace Koch3DconnexionKeys

    Public NotInheritable Class Jingle

        Private Const Rate As Integer = 32000
        Private Shared ReadOnly _cache As New Dictionary(Of String, Byte())
        Private Shared _player As SoundPlayer
        Public Shared Log As Action(Of String) = Sub(x)
                                          End Sub

        ''' <summary>Plays the sound for a greeting key ("xmas1" to "xmas12", "ny1" to "ny12"), stopping the one before.
        ''' Made in the background (up to a second the first time), so the key never holds up Alibre.</summary>
        Public Shared Sub Play(id As String)
            Threading.Tasks.Task.Run(Sub()
                                         Try
                                             Dim wav = Wave(id)
                                             If wav Is Nothing Then Return
                                             SyncLock _cache
                                                 _player?.Stop()
                                                 _player = New SoundPlayer(New MemoryStream(wav))
                                                 _player.Play()
                                                 _playingUntil = DateTime.Now.AddSeconds((wav.Length - 44) / (Rate * 2.0))
                                             End SyncLock
                                         Catch ex As Exception
                                             Log("Greeting sound failed: " & ex.Message)
                                         End Try
                                     End Sub)
        End Sub

        Private Shared _playingUntil As DateTime = DateTime.MinValue

        ''' <summary>True while a tune is playing.</summary>
        Public Shared ReadOnly Property IsPlaying As Boolean
            Get
                Return DateTime.Now < _playingUntil
            End Get
        End Property

        ''' <summary>Stops the tune that is playing (the greeting's "Sound off" key).</summary>
        Public Shared Sub StopPlaying()
            Try
                SyncLock _cache
                    _player?.Stop()
                    _playingUntil = DateTime.MinValue
                End SyncLock
            Catch
            End Try
        End Sub

        ''' <summary>The WAV bytes for a greeting key (made once, then kept).</summary>
        Public Shared Function Wave(id As String) As Byte()
            SyncLock _cache
                Dim b As Byte() = Nothing
                If _cache.TryGetValue(id, b) Then Return b
                Dim s = Make(id)
                If s Is Nothing Then Return Nothing
                b = ToWav(s)
                _cache(id) = b
                Return b
            End SyncLock
        End Function

        ' ---------------------------------------------------------------- the twelve keys of each greeting

        ' Jingle Bells, chorus, in G - keys 1-6 one after the other play it through
        Private Const JbChorus1 As String = "B4 B4 B4:2 | B4 B4 B4:2 | B4 D5 G4:1.5 A4:0.5 B4:4"
        Private Const JbChorus2 As String = "C5 C5 C5:1.5 C5:0.5 C5 B4 B4 B4:0.5 B4:0.5 | D5 D5 C5 A4 G4:4"

        Private Shared Function Make(id As String) As Double()
            Select Case id
                ' --- Christmas, top row: Jingle Bells in pieces - pressed 1 to 6 it plays the chorus; each its own sound
                Case "xmas1" : Return Mix(Tune("B4 B4 B4:2", 200), Sleigh(1.6))
                Case "xmas2" : Return Mix(Tune("B4 B4 B4:2", 200, Inst.Marimba), Sleigh(1.6))
                Case "xmas3" : Return Mix(Tune("B4 D5 G4:1.5 A4:0.5 B4:4", 200, Inst.Brass, 0.4), OomPah("G G", 200))
                Case "xmas4" : Return Tune("C5 C5 C5:1.5 C5:0.5 C5 B4 B4 B4:0.5 B4:0.5", 200, Inst.Pluck)
                Case "xmas5" : Return Mix(Tune("B4 A4 A4 B4 A4:2 D5:2", 200, Inst.Flute, 0.5), Sleigh(2.6))
                Case "xmas6" : Return Mix(Tune(JbChorus1 & " | " & JbChorus2, 200, Inst.Brass, 0.38), OomPah("G G G G C G D G", 200), Sleigh(9.8))
                ' --- Christmas, bottom row: one tune each, each on its own instrument
                Case "xmas7" : Return Mix(Tune("D4 B4 A4 G4 D4:3 | D4 B4 A4 G4 E4:3 | E4 C5 B4 A4 F#4:3 | D5 D5 C5 A4 B4:3", 170, Inst.Banjo, 0.6),
                                          OomPah("G G C D", 170))                                                                     ' Dashing through the snow
                Case "xmas8" : Return Tune("D4 | G4 G4:0.5 A4:0.5 G4:0.5 F#4:0.5 E4 E4 | E4 A4 A4:0.5 B4:0.5 A4:0.5 G4:0.5 F#4 D4 | " &
                                           "D4 B4 B4:0.5 C5:0.5 B4:0.5 A4:0.5 G4 E4 | D4:0.5 D4:0.5 E4 A4 F#4 G4:2", 160, Inst.Marimba, 0.7)   ' We Wish You a Merry Christmas
                Case "xmas9" : Return Tune("D5:1.5 C5:0.5 B4 A4 G4 A4 B4 G4 | A4:0.5 B4:0.5 C5:0.5 A4:0.5 B4:1.5 A4:0.5 G4 F#4 G4:2", 150, Inst.Pluck)   ' Deck the Halls
                Case "xmas10" : Return Tune("D4 | G4:0.75 G4:0.25 G4:1.5 A4:0.5 | B4:0.75 B4:0.25 B4:1.5 B4:0.5 | A4:0.5 B4:0.5 C5 F#4 A4 G4:2", 110, Inst.Flute)   ' O Christmas Tree
                Case "xmas11" : Return Tune("G4:1.5 A4:0.5 G4 E4:3 | G4:1.5 A4:0.5 G4 E4:3 | D5:2 D5 B4:3 | C5:2 C5 G4:3", 120, Inst.Organ, 0.45)   ' Silent Night
                Case "xmas12" : Return Mix(Tune(JbChorus1 & " | " & JbChorus2, 220, Inst.Box), OomPah("G G G G C G D G", 220), Sleigh(9.0), Bells(0.0))   ' all of it
                ' --- New Year, top row: the greeting with effects
                Case "ny1" : Return Fireworks(3)
                Case "ny2" : Return Clock(12)
                Case "ny3" : Return Champagne()
                Case "ny4" : Return Glasses()
                Case "ny5" : Return Mix(Tune("G4:0.5 C5:0.5 E5:0.5 G5:1.5 E5:0.5 G5:3", 150, Inst.Brass, 0.45), Fireworks(1, 1.6))   ' fanfare
                Case "ny6" : Return Countdown()
                ' --- New Year, bottom row: Auld Lang Syne (in G), each line on its own instrument
                Case "ny7" : Return Tune("D4 | G4:1.5 G4:0.5 G4 B4 | A4:1.5 G4:0.5 A4 B4:0.5 A4:0.5 | G4:1.5 G4:0.5 B4 D5 | E5:3", 100, Inst.Flute)
                Case "ny8" : Return Tune("E5 | D5:1.5 B4:0.5 B4 G4 | A4:1.5 G4:0.5 A4 B4:0.5 A4:0.5 | G4:1.5 E4:0.5 E4 D4 | G4:3", 100, Inst.Organ, 0.45)
                Case "ny9" : Return Tune("E5 | D5:1.5 B4:0.5 B4 G4 | A4:1.5 G4:0.5 A4 E5 | D5:1.5 B4:0.5 B4 D5 | E5:3", 100, Inst.Pluck)
                Case "ny10" : Return Tune("E5 | D5:1.5 B4:0.5 B4 G4 | A4:1.5 G4:0.5 A4 B4:0.5 A4:0.5 | G4:1.5 E4:0.5 E4 D4 | G4:3", 100)
                Case "ny11" : Return Mix(Tune("D4 | G4:1.5 G4:0.5 G4 B4 | A4:1.5 G4:0.5 A4 B4:0.5 A4:0.5 | G4:1.5 G4:0.5 B4 D5 | E5:3 | " &
                                              "E5 | D5:1.5 B4:0.5 B4 G4 | A4:1.5 G4:0.5 A4 B4:0.5 A4:0.5 | G4:1.5 E4:0.5 E4 D4 | G4:3", 105, Inst.Organ, 0.35),
                                         Tune("D4 | G4:1.5 G4:0.5 G4 B4 | A4:1.5 G4:0.5 A4 B4:0.5 A4:0.5 | G4:1.5 G4:0.5 B4 D5 | E5:3 | " &
                                              "E5 | D5:1.5 B4:0.5 B4 G4 | A4:1.5 G4:0.5 A4 B4:0.5 A4:0.5 | G4:1.5 E4:0.5 E4 D4 | G4:3", 105, Inst.Flute, 0.35))   ' the verse
                Case "ny12" : Return Mix(Tune("E5 | D5:1.5 B4:0.5 B4 G4 | A4:1.5 G4:0.5 A4 E5 | D5:1.5 B4:0.5 B4 D5 | E5:3 | " &
                                              "E5 | D5:1.5 B4:0.5 B4 G4 | A4:1.5 G4:0.5 A4 B4:0.5 A4:0.5 | G4:1.5 E4:0.5 E4 D4 | G4:3", 105, Inst.Brass, 0.4),
                                         Fireworks(2, 17.5))   ' the chorus, fireworks at the end
            End Select
            Return Nothing
        End Function

        ' ---------------------------------------------------------------- the music box

        ''' <summary>An oom-pah bass under a tune: per bar of four beats root - fifth - root - fifth (chords like "G C D G").</summary>
        Private Shared Function OomPah(chords As String, bpm As Double) As Double()
            Dim beat = 60.0 / bpm
            Dim bars = chords.Split({" "c}, StringSplitOptions.RemoveEmptyEntries)
            Dim s(CInt((0.05 + bars.Length * 4 * beat + 1.5) * Rate) - 1) As Double
            For b = 0 To bars.Length - 1
                Dim root = Freq(bars(b) & "2")
                If root < 90 Then root *= 2
                For i = 0 To 3
                    Dim f = If(i Mod 2 = 0, root, root * 1.5)
                    Note(s, Inst.Bass, 0.05 + (b * 4 + i) * beat, f, beat * 0.8, If(i Mod 2 = 0, 0.42, 0.3))
                Next
            Next
            Return s
        End Function

        ''' <summary>"B4 B4 B4:2 | …" - note[octave][:beats], beats default 1, "R" a rest, "|" only for reading.</summary>
        Private Shared Function Tune(notes As String, bpm As Double, Optional inst As Inst = Inst.Box, Optional level As Double = 0.55) As Double()
            Dim beat = 60.0 / bpm
            Dim events As New List(Of Tuple(Of Double, Double, Double))     ' start, frequency, length
            Dim t = 0.05
            For Each tok In notes.Split({" "c}, StringSplitOptions.RemoveEmptyEntries)
                If tok = "|" Then Continue For
                Dim p = tok.Split(":"c)
                Dim beats = If(p.Length > 1, Double.Parse(p(1), Globalization.CultureInfo.InvariantCulture), 1.0)
                If p(0) <> "R" Then events.Add(Tuple.Create(t, Freq(p(0)), beats * beat))
                t += beats * beat
            Next
            Dim s(CInt((t + 1.6) * Rate) - 1) As Double
            For Each e In events
                Note(s, inst, e.Item1, e.Item2, Math.Max(e.Item3, 0.12), level)
            Next
            Return s
        End Function

        Private Shared Function Freq(note As String) As Double
            Dim names = {"C", "C#", "D", "D#", "E", "F", "F#", "G", "G#", "A", "A#", "B"}
            Dim octave = Integer.Parse(note.Substring(note.Length - 1))
            Dim n = Array.IndexOf(names, note.Substring(0, note.Length - 1))
            Return 440.0 * Math.Pow(2, (n - 9 + (octave - 4) * 12) / 12.0)
        End Function

        ''' <summary>A music-box / glockenspiel note: a few partials, quick attack, ringing decay.</summary>
        Private Shared Sub Bell(s As Double(), at As Double, f As Double, length As Double, level As Double)
            Dim partials = {1.0, 2.0, 3.0, 4.2, 5.4}
            Dim amps = {1.0, 0.45, 0.12, 0.18, 0.06}
            Dim decay = {0.9, 0.45, 0.3, 0.2, 0.12}
            Dim start = CInt(at * Rate)
            Dim n = CInt((length + 1.2) * Rate)
            For i = 0 To n - 1
                Dim k = start + i
                If k >= s.Length Then Exit For
                Dim t = i / CDbl(Rate)
                Dim v = 0.0
                For j = 0 To partials.Length - 1
                    Dim fj = f * partials(j)
                    If fj > Rate / 2.2 Then Continue For
                    v += amps(j) * Math.Exp(-t / (decay(j) * Math.Min(1.6, 0.6 + length))) * Math.Sin(2 * Math.PI * fj * t)
                Next
                Dim attack = Math.Min(1.0, t / 0.004)
                Dim release = If(t > length + 0.9, Math.Max(0, 1 - (t - length - 0.9) / 0.3), 1.0)
                s(k) += level * attack * release * v
            Next
        End Sub

        ' ---------------------------------------------------------------- instruments (so the tunes don't all sound alike)

        Private Enum Inst
            Box         ' music box / glockenspiel
            Flute       ' soft, breathy, a little vibrato
            Organ       ' warm and held - Silent Night
            Pluck       ' harpsichord (plucked string)
            Banjo       ' brighter pluck, short
            Marimba     ' wooden mallet
            Brass       ' bright and bold, with a swell
            Bass        ' low plucked bass for the oom-pah
        End Enum

        Private Shared Sub Note(s As Double(), inst As Inst, at As Double, f As Double, length As Double, level As Double)
            Select Case inst
                Case Inst.Box : Bell(s, at, f, length, level)
                Case Inst.Pluck : PluckString(s, at, f, length, level, 0.996, 0.5)
                Case Inst.Banjo : PluckString(s, at, f, length * 0.7, level, 0.99, 0.15)
                Case Inst.Bass : PluckString(s, at, f, length, level * 1.4, 0.997, 0.6)
                Case Else : Additive(s, inst, at, f, length, level)
            End Select
        End Sub

        ''' <summary>Flute, organ, marimba, brass: a few harmonics with their own envelope.</summary>
        Private Shared Sub Additive(s As Double(), inst As Inst, at As Double, f As Double, length As Double, level As Double)
            Dim h As Double(), a As Double(), attack As Double, release As Double, decay As Double, vib As Double
            Select Case inst
                Case Inst.Flute : h = {1, 2, 3} : a = {1, 0.25, 0.08} : attack = 0.05 : release = 0.15 : decay = 0 : vib = 0.006
                Case Inst.Organ : h = {1, 2, 3, 4, 6} : a = {1, 0.6, 0.35, 0.25, 0.12} : attack = 0.06 : release = 0.25 : decay = 0 : vib = 0
                Case Inst.Marimba : h = {1, 3.9, 9.2} : a = {1, 0.35, 0.08} : attack = 0.003 : release = 0.05 : decay = 0.35 : vib = 0
                Case Else : h = {1, 2, 3, 4, 5, 6} : a = {1, 0.8, 0.6, 0.45, 0.3, 0.2} : attack = 0.04 : release = 0.08 : decay = 0 : vib = 0.004   ' brass
            End Select
            Dim start = CInt(at * Rate)
            Dim hold = If(decay > 0, length + 0.6, length * 0.92)
            Dim n = CInt((hold + release) * Rate)
            Dim rnd As New Random(CInt(f))
            Dim phase(h.Length - 1) As Double
            For i = 0 To n - 1
                Dim k = start + i
                If k >= s.Length Then Exit For
                Dim t = i / CDbl(Rate)
                Dim env = Math.Min(1.0, t / attack)
                If decay > 0 Then env *= Math.Exp(-t / decay)
                If t > hold Then env *= Math.Max(0, 1 - (t - hold) / release)
                Dim fv = f * (1 + vib * Math.Sin(2 * Math.PI * 5.2 * t) * Math.Min(1, t / 0.25))
                Dim v = 0.0
                For j = 0 To h.Length - 1
                    Dim fj = fv * h(j)
                    If fj > Rate / 2.2 Then Continue For
                    phase(j) += 2 * Math.PI * fj / Rate
                    Dim aj = a(j)
                    If inst = Inst.Brass Then aj *= Math.Min(1.0, 0.35 + t / 0.12)        ' brightens as it swells
                    v += aj * Math.Sin(phase(j))
                Next
                If inst = Inst.Flute Then v += 0.04 * (rnd.NextDouble() * 2 - 1) * Math.Exp(-t / 0.08)   ' breath
                s(k) += level * 0.55 * env * v
            Next
        End Sub

        ''' <summary>A plucked string (Karplus-Strong): harpsichord, banjo, bass.</summary>
        Private Shared Sub PluckString(s As Double(), at As Double, f As Double, length As Double, level As Double, damping As Double, mellow As Double)
            Dim period = Math.Max(2, CInt(Math.Round(Rate / f + 0.5)))       ' the averaging with the next sample takes half a sample off
            Dim buf(period - 1) As Double
            Dim rnd As New Random(CInt(f * 7))
            Dim prev = 0.0
            For i = 0 To period - 1                       ' the pluck: noise, softened by 'mellow' (0 bright - 1 soft)
                prev = mellow * prev + (1 - mellow) * (rnd.NextDouble() * 2 - 1)
                buf(i) = prev
            Next
            Dim start = CInt(at * Rate)
            Dim n = CInt((length + 0.9) * Rate)
            Dim idx = 0
            For i = 0 To n - 1
                Dim k = start + i
                If k >= s.Length Then Exit For
                Dim nxt = (idx + 1) Mod period
                Dim v = buf(idx)
                buf(idx) = damping * 0.5 * (buf(idx) + buf(nxt))
                Dim t = i / CDbl(Rate)
                Dim rel = If(t > length + 0.6, Math.Max(0, 1 - (t - length - 0.6) / 0.3), 1.0)
                s(k) += level * 0.8 * rel * v
                idx = nxt
            Next
        End Sub

        ' ---------------------------------------------------------------- effects

        Private Shared Function Sleigh(seconds As Double) As Double()
            Dim s(CInt((seconds + 0.5) * Rate) - 1) As Double
            Dim rnd As New Random(11)
            Dim t = 0.05
            While t < seconds
                For Each f In {5200.0, 6150.0, 7300.0}
                    Ping(s, t + rnd.NextDouble() * 0.02, f * (0.97 + rnd.NextDouble() * 0.06), 0.06, 0.05, rnd)
                Next
                t += 0.15 + rnd.NextDouble() * 0.05
            End While
            Return s
        End Function

        Private Shared Function Bells(at As Double) As Double()
            Dim s(CInt((at + 2.5) * Rate) - 1) As Double
            For Each f In {Freq("G5"), Freq("B5"), Freq("D6")}
                Bell(s, at, f, 1.2, 0.2)
            Next
            Return s
        End Function

        ''' <summary>A short metallic ping with a breath of noise (sleigh bells, glasses).</summary>
        Private Shared Sub Ping(s As Double(), at As Double, f As Double, tau As Double, level As Double, rnd As Random)
            Dim start = CInt(at * Rate)
            For i = 0 To CInt(tau * 8 * Rate)
                Dim k = start + i
                If k >= s.Length Then Exit For
                Dim t = i / CDbl(Rate)
                Dim env = Math.Exp(-t / tau)
                s(k) += level * env * (Math.Sin(2 * Math.PI * f * t) + 0.5 * Math.Sin(2 * Math.PI * f * 1.48 * t) +
                                       (rnd.NextDouble() * 2 - 1) * 0.3 * Math.Exp(-t / 0.004))
            Next
        End Sub

        ''' <summary>Rockets: a rising whistle, then a bang and crackle.</summary>
        Private Shared Function Fireworks(count As Integer, Optional at As Double = 0.0) As Double()
            Dim s(CInt((at + count * 1.1 + 1.8) * Rate) - 1) As Double
            Dim rnd As New Random(5 + count)
            For r = 0 To count - 1
                Dim t0 = at + r * 1.0 + rnd.NextDouble() * 0.2
                Dim up = 0.7
                For i = 0 To CInt(up * Rate)          ' whistle
                    Dim t = i / CDbl(Rate)
                    Dim f = 900 + 1500 * t / up
                    Dim k = CInt(t0 * Rate) + i
                    If k >= s.Length Then Exit For
                    s(k) += 0.08 * Math.Sin(2 * Math.PI * (900 * t + 750 * t * t / up)) * Math.Min(1, t / 0.1)
                Next
                Dim b = CInt((t0 + up) * Rate)
                For i = 0 To CInt(1.2 * Rate)          ' bang: low thump + noise
                    Dim k = b + i
                    If k >= s.Length Then Exit For
                    Dim t = i / CDbl(Rate)
                    s(k) += 0.9 * Math.Exp(-t / 0.08) * Math.Sin(2 * Math.PI * 70 * t) + 0.5 * Math.Exp(-t / 0.15) * (rnd.NextDouble() * 2 - 1)
                Next
                For c = 0 To 25                         ' crackle
                    Dim tc = t0 + up + 0.15 + rnd.NextDouble() * 0.9
                    Dim k0 = CInt(tc * Rate)
                    For i = 0 To 120
                        If k0 + i >= s.Length Then Exit For
                        s(k0 + i) += 0.35 * Math.Exp(-i / 25.0) * (rnd.NextDouble() * 2 - 1)
                    Next
                Next
            Next
            Return s
        End Function

        ''' <summary>A clock striking midnight - quickened, it would take half a minute.</summary>
        Private Shared Function Clock(strokes As Integer) As Double()
            Dim gap = 0.42
            Dim s(CInt((strokes * gap + 2.5) * Rate) - 1) As Double
            For i = 0 To strokes - 1
                Bell(s, 0.05 + i * gap, Freq("G3"), 1.4, 0.5)
                Bell(s, 0.05 + i * gap, Freq("D4"), 1.0, 0.15)
            Next
            Return s
        End Function

        Private Shared Function Champagne() As Double()
            Dim s(CInt(3.0 * Rate) - 1) As Double
            Dim rnd As New Random(3)
            For i = 0 To CInt(0.06 * Rate)             ' pop
                Dim t = i / CDbl(Rate)
                s(i + 1600) += Math.Exp(-t / 0.012) * (0.8 * Math.Sin(2 * Math.PI * 320 * t) + 0.6 * (rnd.NextDouble() * 2 - 1))
            Next
            For b = 0 To 260                            ' fizz: many tiny bubbles
                Dim t0 = 0.15 + rnd.NextDouble() * 2.6
                Ping(s, t0, 2500 + rnd.NextDouble() * 4500, 0.006, 0.05 * (1 - t0 / 3.2), rnd)
            Next
            Return s
        End Function

        Private Shared Function Glasses() As Double()
            Dim s(CInt(3.2 * Rate) - 1) As Double
            Dim rnd As New Random(9)
            For Each at In {0.05, 0.9}
                For Each f In {2637.0, 3320.0, 3951.0}
                    Ping(s, at, f, 0.35, 0.12, rnd)
                Next
            Next
            Return s
        End Function

        Private Shared Function Countdown() As Double()
            Dim s(CInt(5.6 * Rate) - 1) As Double
            For i = 0 To 2                              ' 3 - 2 - 1
                Bell(s, 0.05 + i * 0.8, Freq("A5"), 0.15, 0.35)
            Next
            Bell(s, 2.45, Freq("A6"), 0.5, 0.45)        ' zero
            Return Mix(s, Fireworks(2, 2.4))
        End Function

        ' ---------------------------------------------------------------- mixing and WAV

        Private Shared Function Mix(ParamArray parts As Double()()) As Double()
            Dim n = parts.Max(Function(p) p.Length)
            Dim s(n - 1) As Double
            For Each p In parts
                For i = 0 To p.Length - 1
                    s(i) += p(i)
                Next
            Next
            Return s
        End Function

        Private Shared Function ToWav(samples As Double()) As Byte()
            ' trim the silent tail, then scale to a comfortable level
            Dim last = samples.Length - 1
            While last > 0 AndAlso Math.Abs(samples(last)) < 0.0005
                last -= 1
            End While
            Dim n = Math.Min(samples.Length, last + CInt(0.05 * Rate))
            Dim peak = 0.0
            For i = 0 To n - 1
                peak = Math.Max(peak, Math.Abs(samples(i)))
            Next
            Dim scale = If(peak > 0, 0.6 * 32767 / peak, 0)
            Using ms As New MemoryStream(), w As New BinaryWriter(ms)
                Dim dataLen = n * 2
                w.Write(Text.Encoding.ASCII.GetBytes("RIFF")) : w.Write(36 + dataLen)
                w.Write(Text.Encoding.ASCII.GetBytes("WAVEfmt ")) : w.Write(16) : w.Write(CShort(1)) : w.Write(CShort(1))
                w.Write(Rate) : w.Write(Rate * 2) : w.Write(CShort(2)) : w.Write(CShort(16))
                w.Write(Text.Encoding.ASCII.GetBytes("data")) : w.Write(dataLen)
                For i = 0 To n - 1
                    Dim fade = Math.Min(1.0, (n - i) / (0.03 * Rate))   ' no click at the end
                    w.Write(CShort(Math.Max(-32767, Math.Min(32767, samples(i) * scale * fade))))
                Next
                Return ms.ToArray()
            End Using
        End Function

    End Class

End Namespace
