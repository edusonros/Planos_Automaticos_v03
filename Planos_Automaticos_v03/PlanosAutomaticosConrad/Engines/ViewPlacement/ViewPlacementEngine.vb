Imports System.IO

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
        AddMessage(result, "[VIEW_ENGINE][ENTER]")

        If options Is Nothing Then
            AddError(result, "Las opciones del motor de vistas no pueden ser Nothing.")
            AddError(result, "[VIEW_ENGINE][VALIDATE][FAIL]")
            AddMessage(result, "[VIEW_ENGINE][SUMMARY]")
            Return result
        End If

        result.ModelPath = options.ModelPath
        result.UsedTemplatePath = options.MainTemplateDftPath
        result.UsedCleanTemplatePath = options.CleanTemplateDftPath

        ValidateOptions(options, result)
        If result.Errors.Count > 0 Then
            AddError(result, "[VIEW_ENGINE][VALIDATE][FAIL]")
            AddMessage(result, "[VIEW_ENGINE][SUMMARY]")
            Return result
        End If

        AddMessage(result, "[VIEW_ENGINE][VALIDATE][OK]")

        Dim session As New SolidEdgeSession(_logger)
        Dim draft As Object = Nothing

        Try
            If Directory.Exists(options.OutputFolder) Then
                AddMessage(result, "[OUT][FOLDER][EXISTS] " & options.OutputFolder)
            Else
                AddMessage(result, "[OUT][FOLDER][CREATE][TRY] " & options.OutputFolder)
                Directory.CreateDirectory(options.OutputFolder)
                AddMessage(result, "[OUT][FOLDER][CREATE][OK] " & options.OutputFolder)
            End If

            Dim outputDftPath As String = OutputPathService.BuildDraftOutputPath(options.ModelPath, options.OutputFolder)
            If Not options.AllowOverwrite Then
                outputDftPath = OutputPathService.GetNextAvailablePath(outputDftPath)
            End If

            If String.IsNullOrWhiteSpace(outputDftPath) Then
                Throw New InvalidOperationException("No se pudo calcular la ruta de salida del DFT.")
            End If

            If Not options.AllowOverwrite AndAlso File.Exists(outputDftPath) Then
                Throw New IOException("La ruta de salida ya existe y AllowOverwrite=False: " & outputDftPath)
            End If

            result.OutputDftPath = outputDftPath
            AddMessage(result, "[OUT][PATH][SAFE] " & outputDftPath)

            If Not session.Connect(options.OpenSolidEdgeVisible) Then
                AddError(result, "No se pudo conectar con Solid Edge.")
                Return result
            End If

            AddMessage(result, "[DFT][CREATE_FROM_TEMPLATE][TRY] " & options.MainTemplateDftPath)
            draft = CreateDraftFromTemplate(session.ApplicationObject, options.MainTemplateDftPath)
            If draft Is Nothing Then
                Throw New InvalidOperationException("Solid Edge no devolvio un DraftDocument.")
            End If
            AddMessage(result, "[DFT][CREATE_FROM_TEMPLATE][OK]")

            AddMessage(result, "[DFT][SAVE][TRY] " & outputDftPath)
            CallByName(draft, "SaveAs", CallType.Method, outputDftPath)
            AddMessage(result, "[DFT][SAVE][OK] " & outputDftPath)

            result.Success = True
        Catch ex As Exception
            result.Success = False
            AddError(result, ex.Message)

            If result.Messages.Any(Function(message) message.StartsWith("[DFT][CREATE_FROM_TEMPLATE][TRY]")) AndAlso draft Is Nothing Then
                AddError(result, "[DFT][CREATE_FROM_TEMPLATE][FAIL] " & ex.Message)
            Else
                AddError(result, "[DFT][SAVE][FAIL] " & ex.Message)
            End If
        Finally
            If draft IsNot Nothing AndAlso Not options.KeepDraftOpen Then
                Try
                    AddMessage(result, "[DFT][CLOSE][TRY]")
                    CallByName(draft, "Close", CallType.Method, False)
                    AddMessage(result, "[DFT][CLOSE][OK]")
                Catch exClose As Exception
                    AddWarning(result, "[DFT][CLOSE][WARN] " & exClose.Message)
                End Try
            End If

            session.Disconnect()
            AddMessage(result, "[VIEW_ENGINE][SUMMARY]")
            SyncLogger(result)
        End Try

        Return result
    End Function

    Private Sub ValidateOptions(options As ViewPlacementOptions, result As ViewPlacementResult)
        If String.IsNullOrWhiteSpace(options.ModelPath) Then
            AddError(result, "ModelPath es obligatorio.")
        ElseIf Not File.Exists(options.ModelPath) Then
            AddError(result, "ModelPath no existe: " & options.ModelPath)
        End If

        If String.IsNullOrWhiteSpace(options.MainTemplateDftPath) Then
            AddError(result, "MainTemplateDftPath es obligatorio.")
        ElseIf Not File.Exists(options.MainTemplateDftPath) Then
            AddError(result, "MainTemplateDftPath no existe: " & options.MainTemplateDftPath)
        End If

        If String.IsNullOrWhiteSpace(options.OutputFolder) Then
            AddError(result, "OutputFolder es obligatorio.")
        End If
    End Sub

    Private Function CreateDraftFromTemplate(app As Object, templatePath As String) As Object
        Dim documents As Object = CallByName(app, "Documents", CallType.Get)

        Try
            Return documents.Add("SolidEdge.DraftDocument", templatePath)
        Catch exPrimary As Exception
            _logger.Warn("[DFT][CREATE_FROM_TEMPLATE][TRY] Variante CallByName: " & exPrimary.Message)
        End Try

        Try
            Return CallByName(documents, "Add", CallType.Method, "SolidEdge.DraftDocument", templatePath)
        Catch exFallback As Exception
            _logger.Error("[DFT][CREATE_FROM_TEMPLATE][FAIL] " & exFallback.Message)
            Throw
        End Try
    End Function

    Private Sub AddMessage(result As ViewPlacementResult, message As String)
        result.Messages.Add(message)
        _logger.Log(message)
    End Sub

    Private Sub AddWarning(result As ViewPlacementResult, message As String)
        result.Warnings.Add(message)
        _logger.Warn(message)
    End Sub

    Private Sub AddError(result As ViewPlacementResult, message As String)
        result.Errors.Add(message)
        _logger.Error(message)
    End Sub

    Private Sub SyncLogger(result As ViewPlacementResult)
        For Each message In _logger.Messages
            If Not result.Messages.Contains(message) Then result.Messages.Add(message)
        Next

        For Each warning In _logger.Warnings
            If Not result.Warnings.Contains(warning) Then result.Warnings.Add(warning)
        Next

        For Each [error] In _logger.Errors
            If Not result.Errors.Contains([error]) Then result.Errors.Add([error])
        Next
    End Sub
End Class
