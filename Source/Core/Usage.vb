' KOCH 3Dconnexion Keys - how often each function is used, per mode (Henrik 2026-12-19)
' (c) 2026 KOCH Engineering - MIT License
'
' Counted when a key or radial menu slot runs a function. Kept only on this PC, in usage.txt next to the settings;
' the add-on sends nothing anywhere - it is in a problem report zip the user chooses to send (Henrik 2026-12-19). Shown as a small number on the keys in the preview ("Show use count") and in
' the Usage window, which can also reset it.

Imports System.Collections.Generic
Imports System.IO
Imports System.Linq

Namespace Koch3DconnexionKeys

    Public Module Usage

        ' "mode|function id" -> presses
        Private ReadOnly _counts As New Dictionary(Of String, Integer)(StringComparer.OrdinalIgnoreCase)
        Private _loaded As Boolean
        Private _dirty As Boolean
        Private _lastSave As DateTime = DateTime.Now

        Private ReadOnly Property FilePath As String
            Get
                Return Path.Combine(Settings.Folder, "usage.txt")
            End Get
        End Property

        Private Sub EnsureLoaded()
            If _loaded Then Return
            _loaded = True
            Try
                If Not File.Exists(FilePath) Then Return
                For Each line In File.ReadAllLines(FilePath)
                    Dim p = line.Split(ControlChars.Tab)
                    Dim n As Integer
                    If p.Length = 3 AndAlso Integer.TryParse(p(2), n) Then _counts(p(0) & "|" & p(1)) = n
                Next
            Catch
            End Try
        End Sub

        Public Sub Add(mode As String, functionId As String)
            If String.IsNullOrEmpty(mode) OrElse String.IsNullOrEmpty(functionId) Then Return
            EnsureLoaded()
            Dim k = mode & "|" & functionId
            Dim n As Integer
            _counts.TryGetValue(k, n)
            _counts(k) = n + 1
            _dirty = True
        End Sub

        Public Function Count(mode As String, functionId As String) As Integer
            EnsureLoaded()
            Dim n As Integer
            _counts.TryGetValue(mode & "|" & functionId, n)
            Return n
        End Function

        ''' <summary>(mode, function id, presses) for everything counted.</summary>
        Public Function All() As List(Of Tuple(Of String, String, Integer))
            EnsureLoaded()
            Return _counts.Select(Function(kv)
                                      Dim cut = kv.Key.IndexOf("|"c)
                                      Return Tuple.Create(kv.Key.Substring(0, cut), kv.Key.Substring(cut + 1), kv.Value)
                                  End Function).ToList()
        End Function

        Public Sub Reset()
            EnsureLoaded()
            _counts.Clear()
            _dirty = True
            Save()
        End Sub

        ''' <summary>Written at most every 30 s while keys are pressed, and when the add-on closes.</summary>
        Public Sub SaveSometimes()
            If _dirty AndAlso (DateTime.Now - _lastSave).TotalSeconds >= 30 Then Save()
        End Sub

        Public Sub Save()
            If Not _dirty Then Return
            Try
                Directory.CreateDirectory(Settings.Folder)
                File.WriteAllLines(FilePath, _counts.OrderBy(Function(kv) kv.Key, StringComparer.OrdinalIgnoreCase).
                                   Select(Function(kv) kv.Key.Replace("|", ControlChars.Tab) & ControlChars.Tab & kv.Value))
                _dirty = False
                _lastSave = DateTime.Now
            Catch
            End Try
        End Sub

    End Module

End Namespace
