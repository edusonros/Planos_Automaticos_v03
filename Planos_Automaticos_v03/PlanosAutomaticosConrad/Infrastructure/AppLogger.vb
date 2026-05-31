Imports System
Imports System.Collections.Generic

Public Class AppLogger
    Private ReadOnly _messages As New List(Of String)()
    Private ReadOnly _logCallback As Action(Of String)

    Public Sub New()
    End Sub

    Public Sub New(logCallback As Action(Of String))
        _logCallback = logCallback
    End Sub

    Public ReadOnly Property Messages As IReadOnlyList(Of String)
        Get
            Return _messages.AsReadOnly()
        End Get
    End Property

    Public Sub Log(message As String)
        _messages.Add(message)

        If _logCallback IsNot Nothing Then
            _logCallback.Invoke(message)
        End If
    End Sub
End Class
