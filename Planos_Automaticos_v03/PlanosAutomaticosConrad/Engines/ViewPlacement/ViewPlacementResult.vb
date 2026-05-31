Imports System.Collections.Generic

Public Class ViewPlacementResult
    ' TODO: Ampliar el resultado con informacion real devuelta por el motor de vistas.
    Public Property Success As Boolean
    Public Property OutputDftPath As String
    Public Property Messages As List(Of String)
    Public Property Errors As List(Of String)
    Public Property PlacedViews As List(Of PlacedViewInfo)

    Public Sub New()
        Messages = New List(Of String)()
        Errors = New List(Of String)()
        PlacedViews = New List(Of PlacedViewInfo)()
    End Sub
End Class
