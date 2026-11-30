' KOCH Engineering - moves an add-on's files from its old name to its new one (shared by all KOCH add-ons)
' (c) 2026 KOCH Engineering (Henrik J. Koch, Denmark) - MIT License
'
' Since autumn 2026 every add-on uses one internal name everywhere (e.g. KochExportParts). The installer
' moves the add-on itself; this runs in the add-on, for the current Windows user, the first time it starts:
'   %APPDATA%\Koch Engineering\<old settings> -> %APPDATA%\KOCH Engineering\<new>   (settings)
'   %LOCALAPPDATA%\Alibre AddOns\<old log>    -> %LOCALAPPDATA%\Alibre AddOns\<new>  (the log, kept in front of the new one)
'   %TEMP%\<old temp folders>                 -> deleted
' Nothing is overwritten: a file that already exists in the new place is kept.
Imports System.IO

Namespace Koch3DconnexionKeys

    Friend Module Migration

        Public Sub Run(oldSettingsName As String, oldLogName As String, newName As String, oldTempFolders As String(), log As Action(Of String))
            Try
                If Not String.Equals(oldSettingsName, newName, StringComparison.OrdinalIgnoreCase) Then
                    Dim roaming = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData)
                    Dim n = MoveFolder(Path.Combine(roaming, "Koch Engineering", oldSettingsName), Path.Combine(roaming, "KOCH Engineering", newName))
                    If n > 0 Then log("Moved " & n & " settings files from %APPDATA%\Koch Engineering\" & oldSettingsName & " to " & newName)
                End If
            Catch ex As Exception
                log("Moving the settings failed: " & ex.Message)
            End Try
            Try
                Dim local = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData)
                Dim oldDir = Path.Combine(local, "Alibre AddOns", oldLogName)
                Dim newDir = Path.Combine(local, "Alibre AddOns", newName)
                If Not String.Equals(oldLogName, newName, StringComparison.OrdinalIgnoreCase) AndAlso Directory.Exists(oldDir) Then
                    Directory.CreateDirectory(newDir)
                    For Each f In Directory.GetFiles(oldDir)
                        Dim target = Path.Combine(newDir, Path.GetFileName(f))
                        If Path.GetExtension(f).Equals(".log", StringComparison.OrdinalIgnoreCase) AndAlso File.Exists(target) Then
                            ' the old log first, then what the new version has written so far
                            File.WriteAllText(target, File.ReadAllText(f) & File.ReadAllText(target))
                            File.Delete(f)
                        ElseIf Not File.Exists(target) Then
                            File.Move(f, target)
                        End If
                    Next
                    TryDelete(oldDir)
                    log("Moved the log from %LOCALAPPDATA%\Alibre AddOns\" & oldLogName)
                End If
            Catch ex As Exception
                log("Moving the log failed: " & ex.Message)
            End Try
            If oldTempFolders IsNot Nothing Then
                For Each t In oldTempFolders
                    Try
                        Dim d = Path.Combine(Path.GetTempPath(), t)
                        If Directory.Exists(d) Then
                            Directory.Delete(d, True)
                            log("Removed the old temporary folder %TEMP%\" & t)
                        End If
                    Catch
                    End Try
                Next
            End If
        End Sub

        ' moves every file that is not in the new place yet; returns how many
        Private Function MoveFolder(src As String, dst As String) As Integer
            If Not Directory.Exists(src) Then Return 0
            Dim n = 0
            For Each f In Directory.GetFiles(src, "*", SearchOption.AllDirectories)
                Dim rel = f.Substring(src.Length).TrimStart(Path.DirectorySeparatorChar)
                Dim target = Path.Combine(dst, rel)
                If File.Exists(target) Then Continue For
                Directory.CreateDirectory(Path.GetDirectoryName(target))
                File.Move(f, target)
                n += 1
            Next
            TryDelete(src)
            Return n
        End Function

        Private Sub TryDelete(dir As String)
            Try
                Directory.Delete(dir, True)
            Catch
            End Try
        End Sub
    End Module

End Namespace
