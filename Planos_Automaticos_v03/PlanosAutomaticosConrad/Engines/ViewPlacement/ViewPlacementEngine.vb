Public Class ViewPlacementEngine
    Private ReadOnly _logger As AppLogger

    Public Sub New()
        Me.New(Nothing)
    End Sub

    Public Sub New(logger As AppLogger)
        _logger = If(logger, New AppLogger())
    End Sub

    ' TODO: Migrar aqui la logica real de creacion y colocacion de vistas en Solid Edge.
    Public Function GenerateDraftViewsOnly(options As ViewPlacementOptions) As ViewPlacementResult
        Dim result As New ViewPlacementResult()
        result.Success = False

        If options Is Nothing Then
            AddError(result, "Las opciones del motor de vistas no pueden ser Nothing.")
            Return result
        End If

        result.ModelPath = options.ModelPath
        result.UsedTemplatePath = options.MainTemplateDftPath
        result.UsedCleanTemplatePath = options.CleanTemplateDftPath

        ValidateOptions(options, result)
        If result.Errors.Count > 0 Then
            Return result
        End If

        AddMessage(result, "Motor de vistas pendiente de implementación COM Solid Edge")

        Return result
    End Function

    Private Sub ValidateOptions(options As ViewPlacementOptions, result As ViewPlacementResult)
        If String.IsNullOrWhiteSpace(options.ModelPath) Then
            AddError(result, "ModelPath es obligatorio.")
        End If

        If String.IsNullOrWhiteSpace(options.MainTemplateDftPath) Then
            AddError(result, "MainTemplateDftPath es obligatorio.")
        End If

        If String.IsNullOrWhiteSpace(options.OutputFolder) Then
            AddError(result, "OutputFolder es obligatorio.")
        End If
    End Sub

    Private Sub AddMessage(result As ViewPlacementResult, message As String)
        result.Messages.Add(message)
        _logger.Log(message)
    End Sub

    Private Sub AddError(result As ViewPlacementResult, message As String)
        result.Errors.Add(message)
        _logger.Error(message)
    End Sub
End Class
