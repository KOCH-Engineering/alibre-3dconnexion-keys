Imports System.IO
Imports System.Linq

Namespace KochSpaceMouse

    ''' <summary>
    ''' Which Alibre commands were clickable in each mode (Part, Assembly, Sketch, Drawing), as seen while the user works.
    ''' Learned from the ribbon itself - the same check the add-on makes before it runs a command - so it matches
    ''' the user's Alibre version. Kept in modes.txt next to settings.xml: "Mode<TAB>name" per line.
    ''' </summary>
    Public Module ModeMemory
        Private ReadOnly _seen As New Dictionary(Of String, HashSet(Of String))(StringComparer.OrdinalIgnoreCase)
        Private ReadOnly _everywhere As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)
        Private _loaded As Boolean

        Private ReadOnly Property FilePath As String
            Get
                Return Path.Combine(Settings.Folder, "modes.txt")
            End Get
        End Property

        Private Sub EnsureLoaded()
            If _loaded Then Return
            _loaded = True
            Try
                If Not File.Exists(FilePath) Then Return
                For Each line In File.ReadAllLines(FilePath)
                    Dim p = line.Split(ControlChars.Tab)
                    If p.Length = 2 AndAlso p(1) <> "" Then AddName(p(0), p(1))
                Next
            Catch
            End Try
        End Sub

        Private Function AddName(mode As String, name As String) As Boolean
            Dim s As HashSet(Of String) = Nothing
            If Not _seen.TryGetValue(mode, s) Then
                s = New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)
                _seen(mode) = s
            End If
            _everywhere.Add(name)
            Return s.Add(name)
        End Function

        ''' <summary>Has the add-on seen Alibre in this mode yet?</summary>
        Public Function Knows(mode As String) As Boolean
            EnsureLoaded()
            Return _seen.ContainsKey(mode)
        End Function

        ''' <summary>Adds what was clickable now; returns how many were new.</summary>
        Public Function Learn(mode As String, names As IEnumerable(Of String)) As Integer
            EnsureLoaded()
            Dim added = 0
            Dim first = Not _seen.ContainsKey(mode)
            For Each n In names
                If Not String.IsNullOrWhiteSpace(n) AndAlso AddName(mode, n.Trim()) Then added += 1
            Next
            If added > 0 OrElse first Then
                Try
                    Directory.CreateDirectory(Settings.Folder)
                    File.WriteAllLines(FilePath, _seen.SelectMany(Function(kv) kv.Value.OrderBy(Function(x) x).Select(Function(x) kv.Key & ControlChars.Tab & x)))
                Catch
                End Try
            End If
            Return added
        End Function

        ''' <summary>True/False if this mode is known and the function is an Alibre command seen in some mode;
        ''' Nothing if it can't tell (mode not seen yet, or not an Alibre ribbon command - e.g. your own macro).</summary>
        Public Function Works(mode As String, f As KeyFunction) As Boolean?
            EnsureLoaded()
            Dim s As HashSet(Of String) = Nothing
            If Not _seen.TryGetValue(mode, s) Then Return Nothing
            Dim keys = {f.Command, f.Name}.Where(Function(k) Not String.IsNullOrWhiteSpace(k)).Select(Function(k) k.Trim()).ToList()
            If Not keys.Any(Function(k) _everywhere.Contains(k)) Then Return Nothing
            Return keys.Any(Function(k) s.Contains(k))
        End Function
    End Module

End Namespace
