Imports System.Collections.Generic

Public Class ViewPlacementResult
    ' TODO: Ampliar el resultado con informacion real devuelta por el motor de vistas.
    Public Property Success As Boolean
    Public Property OutputDftPath As String
    Public Property ModelPath As String
    Public Property UsedTemplatePath As String
    Public Property UsedCleanTemplatePath As String
    Public Property SelectedBaseOrientation As String
    Public Property SelectedScale As Double
    Public Property BaseVisibleArea As Double
    Public Property BaseRotationDegrees As Double
    Public Property BaseSelectionReason As String
    Public Property Messages As List(Of String)
    Public Property Warnings As List(Of String)
    Public Property Errors As List(Of String)
    Public Property PlacedViews As List(Of PlacedViewInfo)

    Public Sub New()
        Messages = New List(Of String)()
        Warnings = New List(Of String)()
        Errors = New List(Of String)()
        PlacedViews = New List(Of PlacedViewInfo)()
    End Sub
End Class
