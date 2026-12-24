' KOCH 3Dconnexion Keys - the season greeting (Christmas 2026 / New Year 2027)
' (c) 2026 KOCH Engineering - MIT License
'
' Henrik 2026-12-24: a Christmas and a New Year greeting on the SpaceMouse, turned on in the settings; each key plays
' a jingle. Only for this season: it can be on from 1 December to 6 January, turns itself off after that, and the
' first regular version after 6 January takes it out again (TODO.md).
'
' 3DxWare draws every LCD key itself - a light field with a small icon and the name under it, whatever size the
' picture is (tested on the Enterprise 2026-12-24, also with "Icons only") - so the greeting is a picture story:
' twelve small pictures that read left to right, top to bottom, ending in "Merry Christmas!" / "Happy New Year!".
' With an Enterprise the twelve keys show it and the radial menu stays yours; without one (Compact, Pro, Wireless …)
' the radial menu shows it, eight slots.

Imports System.IO

Namespace Koch3DconnexionKeys

    Public NotInheritable Class Greeting

        Public Const Christmas As String = "Christmas"
        Public Const NewYear As String = "NewYear"
        Private Const IdPrefix As String = "greet_"
        Private Const CommandPrefix As String = "greeting:"

        ''' <summary>One switch for the whole greeting: False = gone everywhere (no setting, no keys, no sounds) -
        ''' to pause it in a version without taking the code out.</summary>
        Public Const Enabled As Boolean = True

        ''' <summary>1 December - 6 January.</summary>
        Public Shared Function InSeason(day As Date) As Boolean
            Return Enabled AndAlso (day.Month = 12 OrElse (day.Month = 1 AndAlso day.Day <= 6))
        End Function

        ''' <summary>From this day in December the New Year takes over (Henrik 2026-12-24: "dagen før"): the day before New Year's Eve.</summary>
        Public Const NewYearFrom As Integer = 30

        ''' <summary>The greeting to show now: the setting, if it is in season; else "". Christmas turns into New Year
        ''' by itself from 30 December.</summary>
        Public Shared Function Active(setting As String) As String
            If String.IsNullOrEmpty(setting) OrElse Not InSeason(Date.Today) Then Return ""
            If setting = Christmas AndAlso IsNewYearTime(Date.Today) Then Return NewYear
            If setting = Christmas OrElse setting = NewYear Then Return setting
            Return ""
        End Function

        Public Shared Function IsNewYearTime(day As Date) As Boolean
            Return day.Month = 1 OrElse (day.Month = 12 AndAlso day.Day >= NewYearFrom)
        End Function

        ' Which sound (and picture) is on which key: the story left to right, top to bottom, and the last key stops the
        ' music, the very last brings your own keys back - one press, the name says it (Henrik 2026-12-24: "sluk lyd";
        ' "det ved folk jo ikke!"). Sounds and pictures are named after Jingle.vb's sounds, "stop" = Sound off,
        ' "mykeys" = My keys.
        Private Shared ReadOnly XmasOrder As String() = {"xmas1", "xmas3", "xmas5", "xmas6", "xmas7", "xmas8",
                                                         "xmas9", "xmas10", "xmas11", "xmas12", "stop", "mykeys"}
        Private Shared ReadOnly NyOrder As String() = {"ny1", "ny2", "ny3", "ny4", "ny6", "ny7",
                                                       "ny8", "ny10", "ny11", "ny12", "stop", "mykeys"}
        Private Shared ReadOnly Names As New Dictionary(Of String, String) From {
            {"xmas1", "Ho ho ho!"}, {"xmas3", "Rudolph ready"}, {"xmas4", "Over the trees"}, {"xmas5", "Follow the star"},
            {"xmas6", "A gift for you"}, {"xmas7", "Let it snow"}, {"xmas8", "Stockings hung"}, {"xmas9", "Deck the halls"},
            {"xmas10", "Tree trimmed"}, {"xmas11", "Silent night"}, {"xmas12", "Merry Christmas!"},
            {"ny1", "Fireworks"}, {"ny2", "Midnight"}, {"ny3", "Pop the cork"}, {"ny4", "Cheers!"}, {"ny6", "Confetti"},
            {"ny7", "Auld lang syne"}, {"ny8", "Sing along"}, {"ny9", "Old friends"}, {"ny10", "With love"},
            {"ny11", "A cup of kindness"}, {"ny12", "Happy New Year!"}, {"stop", "Sound off"}, {"mykeys", "Back to work"}}
        ' the radial menu's eight slots: which keys, clockwise from the top - Sound off and My keys last
        Private Shared ReadOnly XmasRadial As Integer() = {1, 2, 4, 7, 9, 10, 11, 12}
        Private Shared ReadOnly NyRadial As Integer() = {1, 2, 3, 4, 9, 10, 11, 12}

        Private Shared Function Abbrev(kind As String) As String
            Return If(kind = NewYear, "ny", "xmas")
        End Function

        Private Shared Function Make(kind As String, n As Integer) As KeyFunction
            Dim sound = If(kind = NewYear, NyOrder, XmasOrder)(n - 1)
            Return New KeyFunction With {.Id = IdPrefix & Abbrev(kind) & "_" & n, .Name = Names(sound), .Category = "General", .Command = CommandPrefix & sound}
        End Function

        ''' <summary>The twelve keys of a greeting.</summary>
        Public Shared Function KeyFunctions(kind As String) As KeyFunction()
            Return Enumerable.Range(1, 12).Select(Function(n) Make(kind, n)).ToArray()
        End Function

        ''' <summary>The eight radial menu slots of a greeting.</summary>
        Public Shared Function RadialFunctions(kind As String) As KeyFunction()
            Return If(kind = NewYear, NyRadial, XmasRadial).Select(Function(n) Make(kind, n)).ToArray()
        End Function

        Public Shared Function IsGreeting(f As KeyFunction) As Boolean
            Return f IsNot Nothing AndAlso f.Command IsNot Nothing AndAlso f.Command.StartsWith(CommandPrefix, StringComparison.Ordinal)
        End Function

        ''' <summary>A greeting function by its id ("greet_xmas_3"), or Nothing.</summary>
        Public Shared Function Find(id As String) As KeyFunction
            If id Is Nothing OrElse Not id.StartsWith(IdPrefix, StringComparison.Ordinal) Then Return Nothing
            Dim p = id.Substring(IdPrefix.Length).Split("_"c)
            Dim n As Integer
            If p.Length <> 2 OrElse Not Integer.TryParse(p(1), n) OrElse n < 1 OrElse n > 12 Then Return Nothing
            If p(0) = "ny" Then Return Make(NewYear, n)
            If p(0) = "xmas" Then Return Make(Christmas, n)
            Return Nothing
        End Function

        ''' <summary>The ids of the greeting's functions on keys and radial menu (they need invisible keys).</summary>
        Public Shared Function Ids(kind As String) As IEnumerable(Of String)
            Return KeyFunctions(kind).Select(Function(f) f.Id)
        End Function

        ''' <summary>The key picture (24x24 PNG, drawn by tools/greeting_icons.py, in the DLL).</summary>
        Public Shared Function Png(f As KeyFunction) As Byte()
            Try
                Dim sound = f.Command.Substring(CommandPrefix.Length)
                ' "Tree trimmed" shows the Christmas tree - the only tree once "Over the trees" made room for Back to work
                If sound = "xmas10" Then sound = "xmas4"
                Dim name = "greeting-" & sound & ".png"
                Using s = GetType(Greeting).Assembly.GetManifestResourceStream(name)
                    If s Is Nothing Then Return Nothing
                    Using ms As New MemoryStream()
                        s.CopyTo(ms)
                        Return ms.ToArray()
                    End Using
                End Using
            Catch
                Return Nothing
            End Try
        End Function

        ''' <summary>Turns the greeting off and writes your own keys back (set by Plugin).</summary>
        Public Shared EndGreeting As Action
        ''' <summary>The greeting was turned on or off outside the settings window (speech bubble, Back to work) - an
        ''' open settings window shows it, so its Save does not undo it.</summary>
        Public Shared Event Changed(kind As String)
        Public Shared Sub RaiseChanged(kind As String)
            RaiseEvent Changed(kind)
        End Sub
        ''' <summary>Shows the speech bubble again (Settings > "Show greeting"; set by Plugin). The argument is told
        ''' which greeting "Try it!" turned on, so the open settings window shows it too.</summary>
        Public Shared ShowBubbleAgain As Action(Of Action(Of String))
        ''' <summary>A greeting key was pressed: its tune; Sound off stops it; My keys ends the greeting and your own
        ''' keys are back.</summary>
        Public Shared Sub Press(f As KeyFunction)
            Dim sound = f.Command.Substring(CommandPrefix.Length)
            Select Case sound
                Case "stop"
                    Jingle.StopPlaying()
                Case "mykeys"
                    Jingle.StopPlaying()
                    EndGreeting?.Invoke()
                    Toast.Show("Your own keys are back. The greeting can be turned on again in Settings… > Greeting")
                Case Else
                    Jingle.Play(sound)
            End Select
        End Sub

        ''' <summary>Makes the greeting's sounds in the background, so the first press plays at once.</summary>
        Public Shared Sub Prepare(kind As String)
            If kind = "" Then Return
            Dim ks = KeyFunctions(kind).Select(Function(f) f.Command.Substring(CommandPrefix.Length)).Where(Function(k) k <> "stop" AndAlso k <> "mykeys").ToList()
            Threading.Tasks.Task.Run(Sub()
                                         For Each k In ks
                                             Try
                                                 Jingle.Wave(k)
                                             Catch
                                             End Try
                                         Next
                                     End Sub)
        End Sub

    End Class

End Namespace
