Imports System.Collections.Generic

Public Class ViewPlacementResult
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
    Public Property PartsListCreated As Boolean
    Public Property PartsListUpdated As Boolean
    Public Property PartsListMethodUsed As String
    Public Property PartsListTableStyle As String
    Public Property PartsListSavedSettings As String
    Public Property PartsListRows As Integer
    Public Property PartsListColumns As Integer
    Public Property PartsListZone As ReservedZone
    Public Property Messages As List(Of String)
    Public Property Warnings As List(Of String)
    Public Property Errors As List(Of String)
    Public Property PlacedViews As List(Of PlacedViewInfo)
    Public Property ReservedZones As List(Of ReservedZone)

    Public Sub New()
        Messages = New List(Of String)()
        Warnings = New List(Of String)()
        Errors = New List(Of String)()
        PlacedViews = New List(Of PlacedViewInfo)()
        ReservedZones = New List(Of ReservedZone)()
    End Sub
End Class
