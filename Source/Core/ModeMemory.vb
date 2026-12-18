Imports System.IO
Imports System.Linq

Namespace Koch3DconnexionKeys

    ''' <summary>
    ''' Which Alibre commands were clickable in each mode (Part, Assembly, Sketch, Drawing), as seen while the user works.
    ''' Learned from the ribbon itself - the same check the add-on makes before it runs a command - so it matches
    ''' the user's Alibre version. Kept in modes.txt next to settings.xml: "Mode<TAB>name" per line.
    ''' </summary>
    Public Module ModeMemory
        Private ReadOnly _seen As New Dictionary(Of String, HashSet(Of String))(StringComparer.OrdinalIgnoreCase)
        Private ReadOnly _everywhere As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)
        Private ReadOnly _pages As New Dictionary(Of String, List(Of String))(StringComparer.OrdinalIgnoreCase)
        Private _loaded As Boolean

        Private ReadOnly Property FilePath As String
            Get
                Return Path.Combine(Settings.Folder, "modes2.txt")     ' v2: also the contextual tabs (2D Sketch); modes.txt from 0.9.4-0.9.11 missed those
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
                    If p.Length = 3 AndAlso p(1) = "#page" Then
                        If Not _pages.ContainsKey(p(0)) Then _pages(p(0)) = New List(Of String)
                        _pages(p(0)).Add(p(2))
                    End If
                Next
            Catch
            End Try
            ' a mode learned without its ribbon tabs was learned from a dialog - forget it
            For Each m In _seen.Keys.Where(Function(k) Not _pages.ContainsKey(k)).ToList()
                _seen.Remove(m)
            Next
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

        ''' <summary>Was a ribbon command by this name clickable in any mode the add-on has seen (saved between sessions)?</summary>
        Public Function SeenAnywhere(name As String) As Boolean
            EnsureLoaded()
            Return Not String.IsNullOrWhiteSpace(name) AndAlso _everywhere.Contains(name.Trim())
        End Function

        ''' <summary>Has the add-on seen Alibre in this mode yet?</summary>
        Public Function Knows(mode As String) As Boolean
            EnsureLoaded()
            Return _seen.ContainsKey(mode)
        End Function

        ''' <summary>Adds what was clickable now; returns how many were new.</summary>
        Public Function Learn(mode As String, names As IEnumerable(Of String), pages As List(Of String)) As Integer
            EnsureLoaded()
            If pages Is Nothing OrElse pages.Count = 0 Then Return 0      ' not a design window
            Dim added = 0
            Dim first = Not _seen.ContainsKey(mode)
            For Each n In names
                If Not String.IsNullOrWhiteSpace(n) AndAlso AddName(mode, n.Trim()) Then added += 1
            Next
            Dim old As List(Of String) = Nothing
            Dim pagesChanged = pages IsNot Nothing AndAlso pages.Count > 0 AndAlso
                               (Not _pages.TryGetValue(mode, old) OrElse Not old.SequenceEqual(pages))
            If pagesChanged Then _pages(mode) = New List(Of String)(pages)
            If added > 0 OrElse first OrElse pagesChanged Then
                Try
                    Directory.CreateDirectory(Settings.Folder)
                    Dim lines = _pages.SelectMany(Function(kv) kv.Value.Select(Function(x) kv.Key & ControlChars.Tab & "#page" & ControlChars.Tab & x)).ToList()
                    lines.AddRange(_seen.SelectMany(Function(kv) kv.Value.OrderBy(Function(x) x).Select(Function(x) kv.Key & ControlChars.Tab & x)))
                    File.WriteAllLines(FilePath, lines)
                Catch
                End Try
            End If
            Return added
        End Function

        ''' <summary>The ribbon tabs that belong to this mode: those shown in it but hidden in a related mode
        ''' (Sketch: "2D Sketch", which Part does not show); else its first tab. Empty if not known yet.</summary>
        Public Function OwnPages(mode As String) As List(Of String)
            EnsureLoaded()
            Dim mine As List(Of String) = Nothing
            If Not _pages.TryGetValue(mode, mine) OrElse mine.Count = 0 Then Return New List(Of String)
            ' a tab named after the mode ("2D Sketch" for Sketch) is its own tab, whatever else is known
            Dim named = mine.Where(Function(p) p.IndexOf(mode, StringComparison.OrdinalIgnoreCase) >= 0).ToList()
            If named.Count > 0 Then Return named
            Dim own As New List(Of String)
            For Each kv In _pages
                If String.Equals(kv.Key, mode, StringComparison.OrdinalIgnoreCase) Then Continue For
                Dim shared_ = mine.Where(Function(p) kv.Value.Contains(p)).Count()
                If shared_ * 2 < mine.Count Then Continue For          ' another kind of window (assembly vs part)
                For Each p In mine
                    If Not kv.Value.Contains(p) AndAlso Not own.Contains(p) Then own.Add(p)
                Next
            Next
            If own.Count = 0 Then own.Add(mine.First(Function(p) True))
            Return own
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
