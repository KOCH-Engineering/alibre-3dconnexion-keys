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

        ''' <summary>The greeting to show now: the setting, if it is in season; else "".</summary>
        Public Shared Function Active(setting As String) As String
            If String.IsNullOrEmpty(setting) OrElse Not InSeason(Date.Today) Then Return ""
            If setting = Christmas OrElse setting = NewYear Then Return setting
            Return ""
        End Function

        Private Shared ReadOnly XmasNames As String() = {"Ho ho ho!", "Sleigh packed", "Rudolph ready", "Over the trees", "Follow the star", "A gift for you",
                                                  "Let it snow", "Stockings hung", "Deck the halls", "Tree trimmed", "Silent night", "Merry Christmas!"}
        Private Shared ReadOnly NyNames As String() = {"Fireworks", "Midnight", "Pop the cork", "Cheers!", "Up we go", "Confetti",
                                                "Auld lang syne", "Sing along", "Old friends", "With love", "A cup of kindness", "Happy New Year!"}
        ' the radial menu's eight slots: which of the twelve, clockwise from the top
        Private Shared ReadOnly XmasRadial As Integer() = {1, 2, 3, 6, 9, 11, 7, 12}
        Private Shared ReadOnly NyRadial As Integer() = {1, 2, 3, 4, 6, 11, 7, 12}

        Private Shared Function Abbrev(kind As String) As String
            Return If(kind = NewYear, "ny", "xmas")
        End Function

        Private Shared Function Make(kind As String, n As Integer) As KeyFunction
            Dim names = If(kind = NewYear, NyNames, XmasNames)
            Dim key = Abbrev(kind) & n
            Return New KeyFunction With {.Id = IdPrefix & key, .Name = names(n - 1), .Category = "General", .Command = CommandPrefix & key}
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

        ''' <summary>A greeting function by its id ("greet_xmas3"), or Nothing.</summary>
        Public Shared Function Find(id As String) As KeyFunction
            If id Is Nothing OrElse Not id.StartsWith(IdPrefix, StringComparison.Ordinal) Then Return Nothing
            Dim key = id.Substring(IdPrefix.Length)
            Dim kind = If(key.StartsWith("ny"), NewYear, Christmas)
            Dim n As Integer
            If Not Integer.TryParse(key.Substring(Abbrev(kind).Length), n) OrElse n < 1 OrElse n > 12 Then Return Nothing
            Return Make(kind, n)
        End Function

        ''' <summary>The ids of the greeting's functions on keys and radial menu (they need invisible keys).</summary>
        Public Shared Function Ids(kind As String) As IEnumerable(Of String)
            Return KeyFunctions(kind).Select(Function(f) f.Id)
        End Function

        ''' <summary>The key picture (24x24 PNG, drawn by tools/greeting_icons.py, in the DLL).</summary>
        Public Shared Function Png(f As KeyFunction) As Byte()
            Try
                Dim name = "greeting-" & f.Command.Substring(CommandPrefix.Length) & ".png"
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

        ''' <summary>A greeting key was pressed: its jingle.</summary>
        Public Shared Sub Press(f As KeyFunction)
            Jingle.Play(f.Command.Substring(CommandPrefix.Length))
        End Sub

        ''' <summary>Makes the greeting's sounds in the background, so the first press plays at once.</summary>
        Public Shared Sub Prepare(kind As String)
            If kind = "" Then Return
            Dim ks = KeyFunctions(kind).Select(Function(f) f.Command.Substring(CommandPrefix.Length)).ToList()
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
