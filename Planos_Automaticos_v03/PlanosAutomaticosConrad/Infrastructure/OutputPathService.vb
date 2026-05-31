Imports System.IO

Public NotInheritable Class OutputPathService
    Private Sub New()
    End Sub

    Public Shared Function BuildDefaultOutputFolder(modelPath As String) As String
        If String.IsNullOrWhiteSpace(modelPath) Then Return String.Empty

        Dim modelFolder As String = System.IO.Path.GetDirectoryName(modelPath)
        If String.IsNullOrWhiteSpace(modelFolder) Then Return String.Empty

        Return System.IO.Path.Combine(modelFolder, AppDefaults.DefaultOutputFolderName)
    End Function

    Public Shared Function BuildBaseOutputName(modelPath As String) As String
        If String.IsNullOrWhiteSpace(modelPath) Then Return String.Empty
        Return System.IO.Path.GetFileNameWithoutExtension(modelPath)
    End Function

    Public Shared Function BuildDraftOutputPath(modelPath As String, outputFolder As String) As String
        Dim baseName As String = BuildBaseOutputName(modelPath)
        If String.IsNullOrWhiteSpace(baseName) OrElse String.IsNullOrWhiteSpace(outputFolder) Then Return String.Empty

        Return GetNextAvailablePath(System.IO.Path.Combine(outputFolder, baseName & ".dft"))
    End Function

    Public Shared Function GetNextAvailablePath(path As String) As String
        If String.IsNullOrWhiteSpace(path) Then Return String.Empty
        If Not FileExists(path) Then Return path

        Dim folder As String = System.IO.Path.GetDirectoryName(path)
        Dim baseName As String = System.IO.Path.GetFileNameWithoutExtension(path)
        Dim extension As String = System.IO.Path.GetExtension(path)

        For index As Integer = 1 To 999
            Dim candidate As String = System.IO.Path.Combine(folder, baseName & "_" & index.ToString("000") & extension)
            If Not FileExists(candidate) Then Return candidate
        Next

        Throw New InvalidOperationException("No hay nombres disponibles para: " & path)
    End Function

    Public Shared Function FileExists(path As String) As Boolean
        Return Not String.IsNullOrWhiteSpace(path) AndAlso File.Exists(path)
    End Function
End Class
