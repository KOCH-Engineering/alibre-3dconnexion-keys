' KOCH 3Dconnexion Keys - keeps addon.log small (Henrik 2026-12-12: "en FIFO ting for at begrænse størrelse")
' (c) 2026 KOCH Engineering - MIT License

Imports System.IO

Namespace Koch3DconnexionKeys

    ''' <summary>
    ''' The log has no size limit of its own (the loader appends a line at a time). When the core starts and the log
    ''' is over 1 MB, it becomes addon.old.log (replacing an older one) and a new addon.log starts - at most about
    ''' 2 MB in all, and always the last weeks of history. A problem report includes both files.
    ''' </summary>
    Friend Module LogFile
        Private Const MaxBytes As Long = 1024L * 1024L

        Public ReadOnly Property CurrentPath As String
            Get
                Return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                                    "Alibre AddOns", "Koch3DconnexionKeys", "addon.log")
            End Get
        End Property

        Public ReadOnly Property OldPath As String
            Get
                Return Path.Combine(Path.GetDirectoryName(CurrentPath), "addon.old.log")
            End Get
        End Property

        ''' <returns>A line for the log when the log was moved aside, otherwise "".</returns>
        Public Function KeepSmall() As String
            Try
                Dim f As New FileInfo(CurrentPath)
                If Not f.Exists OrElse f.Length <= MaxBytes Then Return ""
                If File.Exists(OldPath) Then File.Delete(OldPath)
                File.Move(CurrentPath, OldPath)
                Return "Log was " & (f.Length \ 1024) & " KB - the earlier part is now addon.old.log"
            Catch ex As Exception
                Return "Log could not be moved aside: " & ex.Message
            End Try
        End Function
    End Module
End Namespace
