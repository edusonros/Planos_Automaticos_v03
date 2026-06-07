Imports System.IO
Imports System.Globalization
Imports System.Diagnostics
Imports System.Linq
Imports PlanosAutomaticosConrad.DimensioningCore

Public Class Form1
    Private _outputFolderSelectedManually As Boolean
    Private _updatingOutputFolder As Boolean
    Private _selectedModelPaths As New List(Of String)()

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        txtTemplateDftPath.Text = AppDefaults.DefaultA3Template
        txtCleanTemplateDftPath.Text = AppDefaults.DefaultCleanTemplate
        txtMinimumVisualAreaRatio.Text = "0,10"

        WarnIfMissingDefaultTemplate("Plantilla A3", AppDefaults.DefaultA3Template)
        WarnIfMissingDefaultTemplate("Plantilla A4", AppDefaults.DefaultA4Template)
        WarnIfMissingDefaultTemplate("Plantilla A2", AppDefaults.DefaultA2Template)
        WarnIfMissingDefaultTemplate("Plantilla A1", AppDefaults.DefaultA1Template)
        WarnIfMissingDefaultTemplate("Plantilla limpia", AppDefaults.DefaultCleanTemplate)
    End Sub

    Private Sub btnTestSolidEdgeConnection_Click(sender As Object, e As EventArgs) Handles btnTestSolidEdgeConnection.Click
        ResetProgress()
        txtConnectionLog.Clear()
        SetProgress(10, "Iniciando conexión con Solid Edge...")

        Dim logger As New AppLogger()
        Dim session As New SolidEdgeSession(logger)
        Dim ok As Boolean = False

        Try
            AppendLog("Iniciando prueba de conexion con Solid Edge...")
            SetProgress(40, "Conectando...")
            ok = session.Connect(True)
            SetProgress(80, "Leyendo versión de Solid Edge...")

            AppendLog("ok=" & ok.ToString())
            AppendLog("session.IsConnected=" & session.IsConnected.ToString())
            AppendLog("session.ApplicationVersion=" & If(String.IsNullOrWhiteSpace(session.ApplicationVersion), "(sin version)", session.ApplicationVersion))
        Catch ex As Exception
            AppendLog("ERROR no esperado: " & ex.Message)
        Finally
            session.Disconnect()
            AppendLog("Disconnect ejecutado.")
            AppendLog("session.IsConnected=" & session.IsConnected.ToString())
        End Try

        If ok Then
            SetProgress(100, "Prueba de conexión finalizada")
        Else
            SetProgress(100, "Prueba de conexión finalizada con errores")
        End If

        AppendLog("")
        AppendLog("Messages:")
        AppendLines(logger.Messages)

        AppendLog("")
        AppendLog("Warnings:")
        AppendLines(logger.Warnings)

        AppendLog("")
        AppendLog("Errors:")
        AppendLines(logger.Errors)
    End Sub

    Private Sub btnSelectModel_Click(sender As Object, e As EventArgs) Handles btnSelectModel.Click
        Using dialog As New OpenFileDialog()
            dialog.Filter = "Solid Edge (*.par;*.psm;*.asm)|*.par;*.psm;*.asm|Todos (*.*)|*.*"
            dialog.CheckFileExists = True
            dialog.Multiselect = True

            If dialog.ShowDialog(Me) = DialogResult.OK Then
                _selectedModelPaths = dialog.FileNames.
                    Where(Function(path) IsValidSolidEdgeModelPath(path)).
                    Distinct(StringComparer.OrdinalIgnoreCase).
                    ToList()

                txtModelPath.Text = BuildModelSelectionSummary(_selectedModelPaths)
                RefreshSelectedModelsList()
                RecalculateOutputPaths(forceOutputFolder:=True)
            End If
        End Using
    End Sub

    Private Sub btnSelectTemplate_Click(sender As Object, e As EventArgs) Handles btnSelectTemplate.Click
        Using dialog As New OpenFileDialog()
            dialog.Filter = "Draft (*.dft)|*.dft|Todos (*.*)|*.*"
            dialog.InitialDirectory = If(Directory.Exists(AppDefaults.TemplateRoot), AppDefaults.TemplateRoot, Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles))
            dialog.CheckFileExists = True

            If dialog.ShowDialog(Me) = DialogResult.OK Then
                txtTemplateDftPath.Text = dialog.FileName
            End If
        End Using
    End Sub

    Private Sub btnSelectDimensionDft_Click(sender As Object, e As EventArgs) Handles btnSelectDimensionDft.Click
        Using dialog As New OpenFileDialog()
            dialog.Filter = "Draft (*.dft)|*.dft|Todos (*.*)|*.*"
            dialog.CheckFileExists = True
            If File.Exists(txtDraftOutputPreview.Text.Trim()) Then
                dialog.InitialDirectory = Path.GetDirectoryName(txtDraftOutputPreview.Text.Trim())
                dialog.FileName = Path.GetFileName(txtDraftOutputPreview.Text.Trim())
            ElseIf Directory.Exists(txtOutputFolder.Text.Trim()) Then
                dialog.InitialDirectory = txtOutputFolder.Text.Trim()
            End If

            If dialog.ShowDialog(Me) = DialogResult.OK Then
                txtDimensionDftPath.Text = dialog.FileName
            End If
        End Using
    End Sub

    Private Sub btnSelectOutputFolder_Click(sender As Object, e As EventArgs) Handles btnSelectOutputFolder.Click
        Using dialog As New FolderBrowserDialog()
            dialog.Description = "Seleccionar carpeta de salida"
            dialog.SelectedPath = If(Directory.Exists(txtOutputFolder.Text), txtOutputFolder.Text, Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments))

            If dialog.ShowDialog(Me) = DialogResult.OK Then
                _outputFolderSelectedManually = True
                txtOutputFolder.Text = dialog.SelectedPath
                RecalculateDraftPreview()
            End If
        End Using
    End Sub

    Private Sub txtModelPath_TextChanged(sender As Object, e As EventArgs) Handles txtModelPath.TextChanged
        If Not String.Equals(txtModelPath.Text.Trim(), BuildModelSelectionSummary(_selectedModelPaths), StringComparison.Ordinal) Then
            _selectedModelPaths = New List(Of String)()
        End If
        RefreshSelectedModelsList()
        RecalculateOutputPaths(forceOutputFolder:=False)
    End Sub

    Private Sub txtOutputFolder_TextChanged(sender As Object, e As EventArgs) Handles txtOutputFolder.TextChanged
        If Not _updatingOutputFolder Then
            _outputFolderSelectedManually = True
        End If

        RecalculateDraftPreview()
    End Sub

    Private Sub btnCreateEmptyDft_Click(sender As Object, e As EventArgs) Handles btnCreateEmptyDft.Click
        ResetProgress()
        txtConnectionLog.Clear()

        SetProgress(10, "Validando rutas")
        RecalculateOutputPaths(forceOutputFolder:=False)

        SetProgress(25, "Preparando carpeta de salida")
        RecalculateDraftPreview()

        Dim logger As New AppLogger()
        AddHandler logger.MessageLogged, AddressOf HandleViewCreationLogProgress
        Dim engine As New ViewPlacementEngine(logger)
        Dim modelPaths As List(Of String) = GetSelectedModelPaths()
        If modelPaths.Count = 0 Then
            RemoveHandler logger.MessageLogged, AddressOf HandleViewCreationLogProgress
            AppendLog("[UI][BATCH][WARN] No hay modelos válidos seleccionados.")
            SetProgress(100, "Proceso terminado con errores")
            Return
        End If

        Dim minimumVisualAreaRatio As Double = ReadMinimumVisualAreaRatio()
        Dim commonOutputFolder As String = txtOutputFolder.Text.Trim()
        Dim useCommonOutputFolder As Boolean = Not String.IsNullOrWhiteSpace(commonOutputFolder)
        Dim lastSuccessfulOutputPath As String = String.Empty
        Dim successCount As Integer = 0

        For index As Integer = 0 To modelPaths.Count - 1
            Dim modelPath As String = modelPaths(index)
            Dim outputFolder As String = If(useCommonOutputFolder, commonOutputFolder, OutputPathService.BuildDefaultOutputFolder(modelPath))
            Dim logStartIndex As Integer = txtConnectionLog.TextLength
            Dim options As New ViewPlacementOptions() With {
                .ModelPath = modelPath,
                .MainTemplateDftPath = txtTemplateDftPath.Text.Trim(),
                .CleanTemplateDftPath = txtCleanTemplateDftPath.Text.Trim(),
                .OutputFolder = outputFolder,
                .CreateIsometricView = True,
                .CreateFlatPatternView = True,
                .CreateMissingFlatPattern = False,
                .ContinueWithoutFlatPattern = True,
                .MinimumVisualAreaRatio = minimumVisualAreaRatio,
                .LockPreferredTemplate = True,
                .AllowOverwrite = False,
                .AskBeforeOverwrite = True,
                .SaveDraft = True,
                .KeepDraftOpen = True,
                .OpenSolidEdgeVisible = True
            }

            AppendLog("============================================================")
            AppendLog(String.Format(CultureInfo.InvariantCulture, "[UI][BATCH] Archivo {0}/{1}", index + 1, modelPaths.Count))
            AppendLog("Creando DFT con vistas optimizadas...")
            AppendLog("Modelo=" & options.ModelPath)
            AppendLog("Plantilla DFT=" & options.MainTemplateDftPath)
            AppendLog("Plantilla limpia=" & options.CleanTemplateDftPath)
            AppendLog("Carpeta salida=" & options.OutputFolder)
            AppendLog("MinVisualAreaRatio=" & options.MinimumVisualAreaRatio.ToString(CultureInfo.InvariantCulture))
            AppendLog("LockPreferredTemplate=" & options.LockPreferredTemplate.ToString())
            AppendLog("AllowOverwrite=False")
            AppendLog("AskBeforeOverwrite=True")
            AppendLog("KeepDraftOpen=True")
            AppendLog("")

            SetProgress(Math.Min(95, 30 + CInt(((index + 1) / Math.Max(1.0, CDbl(modelPaths.Count))) * 60.0)), String.Format(CultureInfo.InvariantCulture, "Procesando archivo {0}/{1}", index + 1, modelPaths.Count))
            Dim result As ViewPlacementResult = engine.GenerateDraftViewsOnly(options)

            If index = modelPaths.Count - 1 AndAlso Not String.IsNullOrWhiteSpace(result.OutputDftPath) Then
                txtDraftOutputPreview.Text = result.OutputDftPath
            End If

            AppendResultToLog(result)
            SavePerFileCreationLog(modelPath, outputFolder, result, ExtractLogSegment(logStartIndex))

            If result.Success Then
                successCount += 1
                If Not String.IsNullOrWhiteSpace(result.OutputDftPath) Then
                    lastSuccessfulOutputPath = result.OutputDftPath
                End If
            End If
        Next

        RemoveHandler logger.MessageLogged, AddressOf HandleViewCreationLogProgress

        AppendLog("============================================================")
        AppendLog(String.Format(CultureInfo.InvariantCulture, "[UI][BATCH][SUMMARY] OK={0} TOTAL={1}", successCount, modelPaths.Count))

        If successCount > 0 Then
            SetProgress(100, "Proceso por lote terminado")
            If Not String.IsNullOrWhiteSpace(lastSuccessfulOutputPath) Then
                OpenOutputLocation(lastSuccessfulOutputPath)
            End If
        Else
            SetProgress(100, "Proceso por lote terminado con errores")
        End If
    End Sub

    Private Sub btnRunDimensioningV2_Click(sender As Object, e As EventArgs) Handles btnRunDimensioningV2.Click
        txtDimensionLog.Clear()

        Dim dftPath As String = txtDimensionDftPath.Text.Trim()
        If String.IsNullOrWhiteSpace(dftPath) AndAlso File.Exists(txtDraftOutputPreview.Text.Trim()) Then
            dftPath = txtDraftOutputPreview.Text.Trim()
            txtDimensionDftPath.Text = dftPath
        End If

        If String.IsNullOrWhiteSpace(dftPath) OrElse Not File.Exists(dftPath) Then
            AppendDimensionLog("[DIM][V2][WARN] Selecciona un DFT válido para acotar.")
            Return
        End If

        AppendDimensionLog("[DIMV2][START] " & dftPath)
        Dim logger As New AppLogger(AddressOf AppendDimensionLog)
        Dim engine As New DimensioningV2ValidatedEngine(logger) With {
            .AutoDimPragmaticVisibleFirst = True
        }

        Dim result As DimensionResult = engine.AutoDimensionDraft(dftPath, openSolidEdgeVisible:=True)
        AppendDimensionSummary(result)
        Dim dimensionLogPath As String = SaveDimensionOperationLog(dftPath, txtDimensionLog.Text)
        If Not String.IsNullOrWhiteSpace(dimensionLogPath) Then
            OpenOutputLocation(dimensionLogPath, AddressOf AppendDimensionLog)
        Else
            OpenOutputLocation(dftPath, AddressOf AppendDimensionLog)
        End If
    End Sub

    Private Sub btnRunDimensioningV2Recovered_Click(sender As Object, e As EventArgs) Handles btnRunDimensioningV2Recovered.Click
        txtDimensionLog.Clear()

        Dim dftPath As String = txtDimensionDftPath.Text.Trim()
        If String.IsNullOrWhiteSpace(dftPath) AndAlso File.Exists(txtDraftOutputPreview.Text.Trim()) Then
            dftPath = txtDraftOutputPreview.Text.Trim()
            txtDimensionDftPath.Text = dftPath
        End If

        If String.IsNullOrWhiteSpace(dftPath) OrElse Not File.Exists(dftPath) Then
            AppendDimensionLog("[DIMV2REC][WARN] Selecciona un DFT válido para acotar.")
            Return
        End If

        AppendDimensionLog("[DIMV2REC][START] " & dftPath)
        Dim logger As New AppLogger(AddressOf AppendDimensionLog)
        Dim engine As New AutoDimEngineV2Recovered(logger)
        Dim result As AutoDimV2RecoveredResult = engine.AutoDimensionDraft(dftPath, openSolidEdgeVisible:=True)

        AppendDimensionLog("")
        AppendDimensionLog("[DIMV2REC][FINAL]")
        AppendDimensionLog("DFT=" & result.DftPath)
        AppendDimensionLog("ViewsVisited=" & result.ViewsVisited.ToString(CultureInfo.InvariantCulture))
        AppendDimensionLog("ViewsUsed=" & result.ViewsUsed.ToString(CultureInfo.InvariantCulture))
        AppendDimensionLog("ExteriorCreated=" & result.ExteriorCreated.ToString(CultureInfo.InvariantCulture))
        AppendDimensionLog("HoleAuxCreated=" & result.HoleAuxCreated.ToString(CultureInfo.InvariantCulture))
        AppendDimensionLog("Created=" & result.Created.ToString(CultureInfo.InvariantCulture))
        AppendDimensionLog("Kept=" & result.Kept.ToString(CultureInfo.InvariantCulture))
        AppendDimensionLog("RejectedWrongValue=" & result.RejectedWrongValue.ToString(CultureInfo.InvariantCulture))
        AppendDimensionLog("RejectedComError=" & result.RejectedComError.ToString(CultureInfo.InvariantCulture))
        AppendDimensionLog("RejectedNoDisplayData=" & result.RejectedNoDisplayData.ToString(CultureInfo.InvariantCulture))
        AppendDimensionLog("RejectedNoKeyPoints=" & result.RejectedNoKeyPoints.ToString(CultureInfo.InvariantCulture))
        AppendDimensionLog("RejectedInvalidGeometry=" & result.RejectedInvalidGeometry.ToString(CultureInfo.InvariantCulture))
        AppendDimensionLog("DrivenButRelatedCountZero=" & result.DrivenButRelatedCountZero.ToString(CultureInfo.InvariantCulture))
        AppendDimensionLog("AuxDrivenDimension=" & result.AuxDrivenDimension.ToString(CultureInfo.InvariantCulture))
        AppendDimensionLog("Success=" & result.Success.ToString())

        Dim logPath As String = SaveLogNearDft(dftPath, "_v2recovered.txt", txtDimensionLog.Text, "[DIMV2REC][SAVE_LOG]")
        If Not String.IsNullOrWhiteSpace(logPath) Then
            OpenOutputLocation(logPath, AddressOf AppendDimensionLog)
        Else
            OpenOutputLocation(dftPath, AddressOf AppendDimensionLog)
        End If
    End Sub

    Private Sub btnRunDimCoreRecommended_Click(sender As Object, e As EventArgs) Handles btnRunDimCoreRecommended.Click
        txtDimensionLog.Clear()

        Dim dftPath As String = txtDimensionDftPath.Text.Trim()
        If String.IsNullOrWhiteSpace(dftPath) AndAlso File.Exists(txtDraftOutputPreview.Text.Trim()) Then
            dftPath = txtDraftOutputPreview.Text.Trim()
            txtDimensionDftPath.Text = dftPath
        End If

        If String.IsNullOrWhiteSpace(dftPath) OrElse Not File.Exists(dftPath) Then
            AppendDimensionLog("[DIMCORE_UI][WARN] Selecciona un DFT válido para acotar.")
            Return
        End If

        AppendDimensionLog("[DIMCORE_UI][START] " & dftPath)
        Dim logger As New AppLogger(AddressOf AppendDimensionLog)

        Try
            Dim engine As New DimCoreRecommendedEngine(logger)
            Dim result As DimCoreResult = engine.Run(dftPath)

            AppendDimensionLog("")
            AppendDimensionLog("[DIMCORE_UI][SUMMARY]")
            AppendDimensionLog("DFT=" & dftPath)
            AppendDimensionLog("ViewsEvaluated=" & result.ViewsEvaluated.ToString(CultureInfo.InvariantCulture))
            AppendDimensionLog("ViewsAccepted=" & result.ViewsAccepted.ToString(CultureInfo.InvariantCulture))
            AppendDimensionLog("DimsTried=" & result.DimsTried.ToString(CultureInfo.InvariantCulture))
            AppendDimensionLog("DimsOk=" & result.DimsOk.ToString(CultureInfo.InvariantCulture))
            AppendDimensionLog("DimsFail=" & result.DimsFail.ToString(CultureInfo.InvariantCulture))
            AppendDimensionLog("ValuesOk=" & result.ValuesOk.ToString(CultureInfo.InvariantCulture))
            AppendDimensionLog("PlacementsOk=" & result.PlacementsOk.ToString(CultureInfo.InvariantCulture))
            AppendDimensionLog("PlacementsFail=" & result.PlacementsFail.ToString(CultureInfo.InvariantCulture))
            AppendDimensionLog("Success=" & result.Success.ToString())
            AppendDimensionLog("Reason=" & result.Reason)
        Catch ex As Exception
            AppendDimensionLog("[DIMCORE_UI][FAIL] " & ex.Message)
        End Try

        Dim logPath As String = SaveLogNearDft(dftPath, "_dimcore_v3.txt", txtDimensionLog.Text, "[DIMCORE_UI][SAVE_LOG]")
        If Not String.IsNullOrWhiteSpace(logPath) Then
            OpenOutputLocation(logPath, AddressOf AppendDimensionLog)
        Else
            OpenOutputLocation(dftPath, AddressOf AppendDimensionLog)
        End If
    End Sub

    Private Sub btnRunDimCoreMultiWindow_Click(sender As Object, e As EventArgs) Handles btnRunDimCoreMultiWindow.Click
        txtDimensionLog.Clear()

        Dim dftPath As String = txtDimensionDftPath.Text.Trim()
        If String.IsNullOrWhiteSpace(dftPath) AndAlso File.Exists(txtDraftOutputPreview.Text.Trim()) Then
            dftPath = txtDraftOutputPreview.Text.Trim()
            txtDimensionDftPath.Text = dftPath
        End If

        If String.IsNullOrWhiteSpace(dftPath) OrElse Not File.Exists(dftPath) Then
            AppendDimensionLog("[DIMCORE_MULTI_UI][WARN] Selecciona un DFT válido para acotar.")
            Return
        End If

        AppendDimensionLog("[DIMCORE_MULTI_UI][START] " & dftPath)
        Dim logger As New AppLogger(AddressOf AppendDimensionLog)

        Try
            Dim engine As New DimCoreRecommendedEngine(logger)
            Dim result As DimCoreResult = engine.Run(dftPath, DimCoreMode.MultiViewWindowAll)

            AppendDimensionLog("")
            AppendDimensionLog("[DIMCORE_MULTI_UI][SUMMARY]")
            AppendDimensionLog("DFT=" & dftPath)
            AppendDimensionLog("ViewsEvaluated=" & result.ViewsEvaluated.ToString(CultureInfo.InvariantCulture))
            AppendDimensionLog("ViewsAccepted=" & result.ViewsAccepted.ToString(CultureInfo.InvariantCulture))
            AppendDimensionLog("ViewsSkippedIso=" & result.ViewsSkippedIso.ToString(CultureInfo.InvariantCulture))
            AppendDimensionLog("DimsTried=" & result.DimsTried.ToString(CultureInfo.InvariantCulture))
            AppendDimensionLog("DimsOk=" & result.DimsOk.ToString(CultureInfo.InvariantCulture))
            AppendDimensionLog("DimsKept=" & result.DimsKept.ToString(CultureInfo.InvariantCulture))
            AppendDimensionLog("DimsRejected=" & result.DimsRejected.ToString(CultureInfo.InvariantCulture))
            AppendDimensionLog("DimsFail=" & result.DimsFail.ToString(CultureInfo.InvariantCulture))
            AppendDimensionLog("ValuesOk=" & result.ValuesOk.ToString(CultureInfo.InvariantCulture))
            AppendDimensionLog("PlacementsOk=" & result.PlacementsOk.ToString(CultureInfo.InvariantCulture))
            AppendDimensionLog("PlacementsFail=" & result.PlacementsFail.ToString(CultureInfo.InvariantCulture))
            AppendDimensionLog("Success=" & result.Success.ToString())
            AppendDimensionLog("Reason=" & result.Reason)
        Catch ex As Exception
            AppendDimensionLog("[DIMCORE_MULTI_UI][FAIL] " & ex.Message)
        End Try

        Dim logPath As String = SaveLogNearDft(dftPath, "_dimcore_windowed.txt", txtDimensionLog.Text, "[DIMCORE_MULTI_UI][SAVE_LOG]")
        If Not String.IsNullOrWhiteSpace(logPath) Then
            OpenOutputLocation(logPath, AddressOf AppendDimensionLog)
        Else
            OpenOutputLocation(dftPath, AddressOf AppendDimensionLog)
        End If
    End Sub

    Private Sub btnRunAdboProbe_Click(sender As Object, e As EventArgs) Handles btnRunAdboProbe.Click
        txtDimensionLog.Clear()

        Dim dftPath As String = txtDimensionDftPath.Text.Trim()
        If String.IsNullOrWhiteSpace(dftPath) AndAlso File.Exists(txtDraftOutputPreview.Text.Trim()) Then
            dftPath = txtDraftOutputPreview.Text.Trim()
            txtDimensionDftPath.Text = dftPath
        End If

        If String.IsNullOrWhiteSpace(dftPath) OrElse Not File.Exists(dftPath) Then
            AppendDimensionLog("[ADBO-PROBE][WARN] Selecciona un DFT valido para ejecutar la sonda.")
            Return
        End If

        AppendDimensionLog("[ADBO-PROBE][START] " & dftPath)
        Dim logger As New AppLogger(AddressOf AppendDimensionLog)
        Dim engine As New ADBOForensicProbeEngine(logger)
        Dim result As ADBOForensicProbeResult = engine.RunProbe(dftPath, openSolidEdgeVisible:=True)

        AppendDimensionLog("")
        AppendDimensionLog("[ADBO-PROBE][FINAL]")
        AppendDimensionLog("DFT=" & result.DftPath)
        AppendDimensionLog("ViewsVisited=" & result.ViewsVisited.ToString(CultureInfo.InvariantCulture))
        AppendDimensionLog("ViewsUsable=" & result.ViewsUsable.ToString(CultureInfo.InvariantCulture))
        AppendDimensionLog("Lines=" & result.LinesFound.ToString(CultureInfo.InvariantCulture))
        AppendDimensionLog("Circles=" & result.CirclesFound.ToString(CultureInfo.InvariantCulture))
        AppendDimensionLog("Arcs=" & result.ArcsFound.ToString(CultureInfo.InvariantCulture))
        AppendDimensionLog("Attempts=" & result.PairAttempts.ToString(CultureInfo.InvariantCulture))
        AppendDimensionLog("Successes=" & result.PairSuccesses.ToString(CultureInfo.InvariantCulture))
        AppendDimensionLog("Success=" & result.Success.ToString())

        Dim probeLogPath As String = SaveLogNearDft(dftPath, "_adbo_probe.txt", txtDimensionLog.Text, "[ADBO-PROBE][SAVE_LOG]")
        If Not String.IsNullOrWhiteSpace(probeLogPath) Then
            OpenOutputLocation(probeLogPath, AddressOf AppendDimensionLog)
        Else
            OpenOutputLocation(dftPath, AddressOf AppendDimensionLog)
        End If
    End Sub

    Private Sub btnRunAnchorPointLab_Click(sender As Object, e As EventArgs) Handles btnRunAnchorPointLab.Click
        txtDimensionLog.Clear()

        Dim dftPath As String = txtDimensionDftPath.Text.Trim()
        If String.IsNullOrWhiteSpace(dftPath) AndAlso File.Exists(txtDraftOutputPreview.Text.Trim()) Then
            dftPath = txtDraftOutputPreview.Text.Trim()
            txtDimensionDftPath.Text = dftPath
        End If

        If String.IsNullOrWhiteSpace(dftPath) OrElse Not File.Exists(dftPath) Then
            AppendDimensionLog("[ANCHOR-LAB][WARN] Selecciona un DFT valido para ejecutar el laboratorio.")
            Return
        End If

        AppendDimensionLog("[ANCHOR-LAB][START] " & dftPath)
        Dim logger As New AppLogger(AddressOf AppendDimensionLog)
        Dim engine As New DimensionAnchorPointLabEngine(logger)
        Dim result As DimensionAnchorPointLabResult = engine.RunLab(dftPath, openSolidEdgeVisible:=True)

        AppendDimensionLog("")
        AppendDimensionLog("[ANCHOR-LAB][FINAL]")
        AppendDimensionLog("DFT=" & result.DftPath)
        AppendDimensionLog("SdkFound=" & result.SdkMethodsFound.ToString(CultureInfo.InvariantCulture))
        AppendDimensionLog("SdkMissing=" & result.SdkMethodsMissing.ToString(CultureInfo.InvariantCulture))
        AppendDimensionLog("ViewsVisited=" & result.ViewsVisited.ToString(CultureInfo.InvariantCulture))
        AppendDimensionLog("ViewsWithGeometry=" & result.ViewsWithGeometry.ToString(CultureInfo.InvariantCulture))
        AppendDimensionLog("ViewsUsable=" & result.ViewsUsable.ToString(CultureInfo.InvariantCulture))
        AppendDimensionLog("FramesValid=" & result.FramesValid.ToString(CultureInfo.InvariantCulture))
        AppendDimensionLog("FramesInvalid=" & result.FramesInvalid.ToString(CultureInfo.InvariantCulture))
        AppendDimensionLog("ExtractedLines=" & result.LinesFound.ToString(CultureInfo.InvariantCulture))
        AppendDimensionLog("ExtractedCircles=" & result.CirclesFound.ToString(CultureInfo.InvariantCulture))
        AppendDimensionLog("ExtractedArcs=" & result.ArcsFound.ToString(CultureInfo.InvariantCulture))
        AppendDimensionLog("UsableLines=" & result.UsableLines.ToString(CultureInfo.InvariantCulture))
        AppendDimensionLog("UsableCircles=" & result.UsableCircles.ToString(CultureInfo.InvariantCulture))
        AppendDimensionLog("UsableArcs=" & result.UsableArcs.ToString(CultureInfo.InvariantCulture))
        AppendDimensionLog("AnchorPointsRaw=" & result.AnchorPointsRaw.ToString(CultureInfo.InvariantCulture))
        AppendDimensionLog("AnchorPointsUsable=" & result.AnchorPointsUsable.ToString(CultureInfo.InvariantCulture))
        AppendDimensionLog("AnchorPoints=" & result.AnchorPointsGenerated.ToString(CultureInfo.InvariantCulture))
        AppendDimensionLog("Attempts=" & result.TrialAttempts.ToString(CultureInfo.InvariantCulture))
        AppendDimensionLog("Created=" & result.TrialCreated.ToString(CultureInfo.InvariantCulture))
        AppendDimensionLog("DisplayDataOK=" & result.TrialDisplayDataOk.ToString(CultureInfo.InvariantCulture))
        AppendDimensionLog("RelatedCountPositive=" & result.TrialRelatedCountPositive.ToString(CultureInfo.InvariantCulture))
        AppendDimensionLog("ConnectionVerified=" & result.TrialConnectionVerified.ToString(CultureInfo.InvariantCulture))
        AppendDimensionLog("Connected=" & result.TrialConnected.ToString(CultureInfo.InvariantCulture))
        AppendDimensionLog("FloatingVisible=" & result.TrialFloatingVisible.ToString(CultureInfo.InvariantCulture))
        AppendDimensionLog("Deleted=" & result.TrialDeleted.ToString(CultureInfo.InvariantCulture))
        AppendDimensionLog("Success=" & result.Success.ToString())

        Dim labLogPath As String = SaveLogNearDft(dftPath, "_anchor_lab.txt", txtDimensionLog.Text, "[ANCHOR-LAB][SAVE_LOG]")
        If Not String.IsNullOrWhiteSpace(labLogPath) Then
            OpenOutputLocation(labLogPath, AddressOf AppendDimensionLog)
        Else
            OpenOutputLocation(dftPath, AddressOf AppendDimensionLog)
        End If
    End Sub

    Private Function GetSelectedModelPaths() As List(Of String)
        If _selectedModelPaths IsNot Nothing AndAlso _selectedModelPaths.Count > 0 Then
            Return _selectedModelPaths.Where(Function(path) IsValidSolidEdgeModelPath(path)).ToList()
        End If

        Dim singlePath As String = txtModelPath.Text.Trim()
        If IsValidSolidEdgeModelPath(singlePath) Then
            Return New List(Of String) From {singlePath}
        End If

        Return New List(Of String)()
    End Function

    Private Function BuildModelSelectionSummary(modelPaths As IList(Of String)) As String
        If modelPaths Is Nothing OrElse modelPaths.Count = 0 Then
            Return String.Empty
        End If

        If modelPaths.Count = 1 Then
            Return Path.GetFileName(modelPaths(0))
        End If

        Return String.Format(CultureInfo.InvariantCulture, "{0} archivos seleccionados", modelPaths.Count)
    End Function

    Private Sub RefreshSelectedModelsList()
        lstSelectedModels.Items.Clear()

        For Each modelPath In GetSelectedModelPaths()
            lstSelectedModels.Items.Add(Path.GetFileName(modelPath))
        Next
    End Sub

    Private Function ExtractLogSegment(startIndex As Integer) As String
        Dim safeStartIndex As Integer = Math.Max(0, Math.Min(startIndex, txtConnectionLog.TextLength))
        Return txtConnectionLog.Text.Substring(safeStartIndex)
    End Function

    Private Sub SavePerFileCreationLog(modelPath As String, outputFolder As String, result As ViewPlacementResult, logText As String)
        Try
            Dim targetFolder As String = String.Empty
            Dim logBaseName As String = Path.GetFileNameWithoutExtension(modelPath)

            If Not String.IsNullOrWhiteSpace(result.OutputDftPath) Then
                targetFolder = Path.GetDirectoryName(result.OutputDftPath)
                logBaseName = Path.GetFileNameWithoutExtension(result.OutputDftPath)
            ElseIf Not String.IsNullOrWhiteSpace(outputFolder) Then
                targetFolder = outputFolder
            End If

            If String.IsNullOrWhiteSpace(targetFolder) Then
                AppendLog("[UI][SAVE_LOG][WARN] No se pudo resolver carpeta para guardar el log de: " & Path.GetFileName(modelPath))
                Return
            End If

            Directory.CreateDirectory(targetFolder)

            Dim logPath As String = Path.Combine(targetFolder, logBaseName & ".txt")
            File.WriteAllText(logPath, logText)
            AppendLog("[UI][SAVE_LOG][OK] Log guardado: " & logPath)
        Catch ex As Exception
            AppendLog("[UI][SAVE_LOG][WARN] No se pudo guardar el log de " & Path.GetFileName(modelPath) & ": " & ex.Message)
        End Try
    End Sub

    Private Function SaveDimensionOperationLog(dftPath As String, logText As String) As String
        Return SaveLogNearDft(dftPath, "_dimensioning.txt", logText, "[DIMV2][SAVE_LOG]")
    End Function

    Private Function SaveLogNearDft(dftPath As String, suffix As String, logText As String, logPrefix As String) As String
        Try
            If String.IsNullOrWhiteSpace(dftPath) Then
                AppendDimensionLog(logPrefix & "[WARN] Ruta DFT vacia. No se guarda log.")
                Return String.Empty
            End If

            Dim targetFolder As String = Path.GetDirectoryName(dftPath)
            If String.IsNullOrWhiteSpace(targetFolder) Then
                AppendDimensionLog(logPrefix & "[WARN] No se pudo resolver carpeta para guardar el log.")
                Return String.Empty
            End If

            Directory.CreateDirectory(targetFolder)

            Dim logPath As String = Path.Combine(targetFolder, Path.GetFileNameWithoutExtension(dftPath) & suffix)
            File.WriteAllText(logPath, logText)
            AppendDimensionLog(logPrefix & "[OK] " & logPath)
            Return logPath
        Catch ex As Exception
            AppendDimensionLog(logPrefix & "[WARN] " & ex.Message)
            Return String.Empty
        End Try
    End Function

    Private Sub AppendResultToLog(result As ViewPlacementResult)
        AppendLog("Success=" & result.Success.ToString())
        AppendLog("OutputDftPath=" & If(String.IsNullOrWhiteSpace(result.OutputDftPath), "(sin ruta)", result.OutputDftPath))
        AppendLog("SelectedBaseOrientation=" & If(String.IsNullOrWhiteSpace(result.SelectedBaseOrientation), "(sin orientacion)", result.SelectedBaseOrientation))
        AppendLog("TemplateUsed=" & If(String.IsNullOrWhiteSpace(result.UsedTemplatePath), "(sin template)", result.UsedTemplatePath))
        AppendLog("TemplateFormat=" & If(String.IsNullOrWhiteSpace(result.SelectedTemplateFormat), "(sin formato)", result.SelectedTemplateFormat))
        AppendLog("TemplateReason=" & If(String.IsNullOrWhiteSpace(result.SelectedTemplateReason), "(sin motivo)", result.SelectedTemplateReason))
        AppendLog("LongAsmDetected=" & result.LongAsmDetected.ToString())
        AppendLog("LongAsmRatio=" & result.LongAsmRatio.ToString(CultureInfo.InvariantCulture))
        AppendLog("BaseCandidateScale=" & result.BaseCandidateScale.ToString(CultureInfo.InvariantCulture))
        AppendLog("SelectedScale=" & result.SelectedScale.ToString(CultureInfo.InvariantCulture))
        AppendLog("PromotionApplied=" & result.PromotionApplied.ToString())
        AppendLog("PromotionRejected=" & result.PromotionRejected.ToString())
        AppendLog("PromotionFromScale=" & result.PromotionFromScale.ToString(CultureInfo.InvariantCulture))
        AppendLog("LayoutWinner=" & If(String.IsNullOrWhiteSpace(result.LayoutWinnerName), "(sin layout)", result.LayoutWinnerName))
        AppendLog("FallbackLayoutUsed=" & result.FallbackLayoutUsed.ToString())
        AppendLog("FallbackLayoutReason=" & If(String.IsNullOrWhiteSpace(result.FallbackLayoutReason), "(sin motivo)", result.FallbackLayoutReason))
        AppendLog("SelectedScaleRaw=" & result.SelectedScaleRaw.ToString(CultureInfo.InvariantCulture))
        AppendLog("LayoutVisibleArea=" & result.LayoutVisibleArea.ToString(CultureInfo.InvariantCulture))
        AppendLog("InsideFreeArea Main=" & result.LayoutInsideFreeAreaMain.ToString() & " Right=" & result.LayoutInsideFreeAreaRight.ToString() & " Below=" & result.LayoutInsideFreeAreaBelow.ToString())
        AppendLog("BorderClear=" & result.LayoutBorderClear.ToString())
        AppendLog("ReservedZonesClear=" & result.LayoutReservedZonesClear.ToString())
        AppendLog("OverlapClear=" & result.LayoutOverlapClear.ToString())
        AppendLog("PartsListCreated=" & result.PartsListCreated.ToString())
        AppendLog("PartsListUpdated=" & result.PartsListUpdated.ToString())
        AppendLog("PartsListMethodUsed=" & If(String.IsNullOrWhiteSpace(result.PartsListMethodUsed), "(sin metodo)", result.PartsListMethodUsed))
        AppendLog("PartsListTableStyle=" & If(String.IsNullOrWhiteSpace(result.PartsListTableStyle), "(sin estilo)", result.PartsListTableStyle))
        AppendLog("PartsListSavedSettings=" & If(String.IsNullOrWhiteSpace(result.PartsListSavedSettings), "(sin settings)", result.PartsListSavedSettings))
        AppendLog("PartsListRows=" & result.PartsListRows.ToString(CultureInfo.InvariantCulture))
        AppendLog("PartsListColumns=" & result.PartsListColumns.ToString(CultureInfo.InvariantCulture))
        AppendLog("FlatPatternRequested=" & result.FlatPatternRequested.ToString())
        AppendLog("FlatPatternInserted=" & result.FlatPatternInserted.ToString())
        AppendLog("FlatPatternMissing=" & result.FlatPatternMissing.ToString())
        AppendLog("FlatPatternMessage=" & If(String.IsNullOrWhiteSpace(result.FlatPatternMessage), "(sin mensaje)", result.FlatPatternMessage))
        AppendLog("FlatPatternScale=" & result.FlatPatternScale.ToString(CultureInfo.InvariantCulture))
        AppendLog("FlatPatternRange=(" & result.FlatPatternRangeMinX.ToString(CultureInfo.InvariantCulture) &
                  "," & result.FlatPatternRangeMinY.ToString(CultureInfo.InvariantCulture) &
                  ")-(" & result.FlatPatternRangeMaxX.ToString(CultureInfo.InvariantCulture) &
                  "," & result.FlatPatternRangeMaxY.ToString(CultureInfo.InvariantCulture) & ")")

        AppendLog("")
        AppendLog("TemplateEvaluations:")
        AppendLines(result.TemplateEvaluations)

        AppendLog("")
        AppendLog("PlacedViews:")
        For Each placedView In result.PlacedViews
            AppendLog(String.Format(CultureInfo.InvariantCulture,
                                    "{0} {1} Scale={2:0.######} X={3:0.######} Y={4:0.######} Range=({5:0.######},{6:0.######})-({7:0.######},{8:0.######}) W={9:0.######} H={10:0.######}",
                                    placedView.ViewRole,
                                    placedView.OrientationName,
                                    placedView.Scale,
                                    placedView.X,
                                    placedView.Y,
                                    placedView.RangeMinX,
                                    placedView.RangeMinY,
                                    placedView.RangeMaxX,
                                    placedView.RangeMaxY,
                                    placedView.Width,
                                    placedView.Height))
        Next

        AppendLog("")
        AppendLog("ReservedZones:")
        For Each zone In result.ReservedZones
            AppendLog(zone.ZoneName & " " & zone.ToLogString() & If(String.IsNullOrWhiteSpace(zone.Notes), "", " notes=" & zone.Notes))
        Next

        AppendLog("")
        AppendLog("Messages:")
        AppendLines(result.Messages)

        AppendLog("")
        AppendLog("Warnings:")
        AppendLines(result.Warnings)

        AppendLog("")
        AppendLog("Errors:")
        AppendLines(result.Errors)
    End Sub

    Private Function ReadMinimumVisualAreaRatio() As Double
        Dim raw As String = If(txtMinimumVisualAreaRatio.Text, String.Empty).Trim()
        If String.IsNullOrWhiteSpace(raw) Then
            Return 0.1
        End If

        Dim parsed As Double
        If Double.TryParse(raw, NumberStyles.Float, CultureInfo.CurrentCulture, parsed) OrElse
           Double.TryParse(raw, NumberStyles.Float, CultureInfo.InvariantCulture, parsed) Then
            parsed = Math.Max(0.01, Math.Min(0.95, parsed))
            txtMinimumVisualAreaRatio.Text = parsed.ToString("0.##", CultureInfo.CurrentCulture)
            Return parsed
        End If

        txtMinimumVisualAreaRatio.Text = "0,10"
        AppendLog("[UI][MIN_VISUAL_AREA_RATIO][WARN] Valor no válido. Se usa 0,10.")
        Return 0.1
    End Function

    Private Sub HandleViewCreationLogProgress(message As String)
        If String.IsNullOrWhiteSpace(message) Then Return

        If message.StartsWith("[SE][CONNECT][TRY]", StringComparison.OrdinalIgnoreCase) Then
            SetProgress(40, "Conectando Solid Edge")
        ElseIf message.StartsWith("[DFT][CREATE_FROM_TEMPLATE][TRY]", StringComparison.OrdinalIgnoreCase) Then
            SetProgress(50, "Creando DFT")
        ElseIf message.StartsWith("[VIEW][BASE][TRY]", StringComparison.OrdinalIgnoreCase) OrElse
               message.StartsWith("[VIEW][FOLD][ENTER]", StringComparison.OrdinalIgnoreCase) Then
            SetProgress(60, "Insertando vistas")
        ElseIf message.StartsWith("[PARTSLIST][ENTER]", StringComparison.OrdinalIgnoreCase) Then
            SetProgress(70, "Insertando Part List / zonas")
        ElseIf message.StartsWith("[VIEWLAYOUT][ENTER] Optimize layout in free template area", StringComparison.OrdinalIgnoreCase) Then
            SetProgress(80, "Optimizando layout en área libre")
        ElseIf message.StartsWith("[DFT][SAVE][TRY]", StringComparison.OrdinalIgnoreCase) Then
            SetProgress(90, "Guardando DFT")
        End If
    End Sub

    Private Sub RecalculateOutputPaths(forceOutputFolder As Boolean)
        Dim modelPaths As List(Of String) = GetSelectedModelPaths()
        Dim modelPath As String = If(modelPaths.Count > 0, modelPaths(0), txtModelPath.Text.Trim())
        If Not IsValidSolidEdgeModelPath(modelPath) Then
            txtDraftOutputPreview.Text = String.Empty
            Return
        End If

        If forceOutputFolder OrElse Not _outputFolderSelectedManually Then
            _updatingOutputFolder = True
            txtOutputFolder.Text = OutputPathService.BuildDefaultOutputFolder(modelPath)
            _updatingOutputFolder = False
            _outputFolderSelectedManually = False
        End If

        RecalculateDraftPreview()
    End Sub

    Private Sub RecalculateDraftPreview()
        Dim modelPaths As List(Of String) = GetSelectedModelPaths()
        Dim modelPath As String = If(modelPaths.Count > 0, modelPaths(0), txtModelPath.Text.Trim())
        txtDraftOutputPreview.Text = OutputPathService.BuildDraftOutputPath(modelPath, txtOutputFolder.Text.Trim())
    End Sub

    Private Function IsValidSolidEdgeModelPath(modelPath As String) As Boolean
        If String.IsNullOrWhiteSpace(modelPath) OrElse Not File.Exists(modelPath) Then Return False

        Dim extension As String = Path.GetExtension(modelPath).ToLowerInvariant()
        Return extension = ".par" OrElse extension = ".psm" OrElse extension = ".asm"
    End Function

    Private Sub OpenOutputLocation(outputFilePath As String, Optional logAction As Action(Of String) = Nothing)
        Dim logger As Action(Of String) = If(logAction, AddressOf AppendLog)
        If String.IsNullOrWhiteSpace(outputFilePath) Then
            logger("[UI][OPEN_OUTPUT_FOLDER][WARN] Ruta de salida vacia. No se abre Explorer.")
            Return
        End If

        Dim directoryPath As String = String.Empty

        Try
            directoryPath = Path.GetDirectoryName(outputFilePath)
        Catch ex As Exception
            logger("[UI][OPEN_OUTPUT_FOLDER][WARN] No se pudo resolver la carpeta de salida: " & ex.Message)
            Return
        End Try

        If File.Exists(outputFilePath) Then
            Try
                logger("[UI][OPEN_OUTPUT_FOLDER][TRY] Seleccionando archivo en Explorer: " & outputFilePath)
                Process.Start(New ProcessStartInfo("explorer.exe", "/select,""" & outputFilePath & """") With {
                    .UseShellExecute = True
                })
                logger("[UI][OPEN_OUTPUT_FOLDER][OK] Archivo seleccionado en Explorer: " & outputFilePath)
                Return
            Catch ex As Exception
                logger("[UI][OPEN_OUTPUT_FOLDER][WARN] No se pudo seleccionar el archivo. Se intentara abrir la carpeta: " & ex.Message)
            End Try
        End If

        If Not String.IsNullOrWhiteSpace(directoryPath) AndAlso Directory.Exists(directoryPath) Then
            Try
                logger("[UI][OPEN_OUTPUT_FOLDER][TRY] Abriendo carpeta en Explorer: " & directoryPath)
                Process.Start(New ProcessStartInfo("explorer.exe", """" & directoryPath & """") With {
                    .UseShellExecute = True
                })
                logger("[UI][OPEN_OUTPUT_FOLDER][OK] Carpeta abierta en Explorer: " & directoryPath)
            Catch ex As Exception
                logger("[UI][OPEN_OUTPUT_FOLDER][WARN] No se pudo abrir la carpeta de salida: " & ex.Message)
            End Try
        Else
            logger("[UI][OPEN_OUTPUT_FOLDER][WARN] No existe el archivo ni la carpeta de salida: " & outputFilePath)
        End If
    End Sub

    Private Sub WarnIfMissingDefaultTemplate(label As String, path As String)
        If Not File.Exists(path) Then
            AppendLog("[WARN] " & label & " no existe: " & path)
        End If
    End Sub

    Private Sub AppendLines(lines As IEnumerable(Of String))
        For Each line In lines
            AppendLog(line)
        Next
    End Sub

    Private Sub AppendLog(message As String)
        txtConnectionLog.AppendText(message & Environment.NewLine)
    End Sub

    Private Sub AppendDimensionLog(message As String)
        txtDimensionLog.AppendText(message & Environment.NewLine)
    End Sub

    Private Sub AppendDimensionSummary(result As DimensionResult)
        If result Is Nothing Then Return

        AppendDimensionLog("")
        AppendDimensionLog("[DIMV2][SUMMARY]")
        AppendDimensionLog("DFT=" & result.DftPath)
        AppendDimensionLog("ViewsProcessed=" & String.Join(" | ", result.ViewsProcessed))
        AppendDimensionLog("FramesValid=" & result.FramesValid.ToString(CultureInfo.InvariantCulture))
        AppendDimensionLog("Lines=" & result.TotalLines.ToString(CultureInfo.InvariantCulture))
        AppendDimensionLog("Circles=" & result.TotalCircles.ToString(CultureInfo.InvariantCulture))
        AppendDimensionLog("Arcs=" & result.TotalArcs.ToString(CultureInfo.InvariantCulture))
        AppendDimensionLog("Candidates=" & result.CandidatesGenerated.ToString(CultureInfo.InvariantCulture))
        AppendDimensionLog("Created=" & result.DimensionsCreated.ToString(CultureInfo.InvariantCulture))
        AppendDimensionLog("Validated=" & result.DimensionsValidated.ToString(CultureInfo.InvariantCulture))
        AppendDimensionLog("Connected=" & result.DimensionsConnected.ToString(CultureInfo.InvariantCulture))
        AppendDimensionLog("FloatingVisible=" & result.DimensionsFloatingVisible.ToString(CultureInfo.InvariantCulture))
        AppendDimensionLog("GhostDeleted=" & result.DimensionsGhostDeleted.ToString(CultureInfo.InvariantCulture))
        AppendDimensionLog("DuplicateDeleted=" & result.DimensionsDuplicateDeleted.ToString(CultureInfo.InvariantCulture))
        AppendDimensionLog("Repositioned=" & result.DimensionsRepositioned.ToString(CultureInfo.InvariantCulture))
        AppendDimensionLog("Deleted=" & result.DimensionsDeleted.ToString(CultureInfo.InvariantCulture))
        AppendDimensionLog("Failed=" & result.DimensionsFailed.ToString(CultureInfo.InvariantCulture))
        AppendDimensionLog("Success=" & result.Success.ToString())
    End Sub

    Private Sub ResetProgress()
        progressMain.Value = 0
        lblProgressStatus.Text = "Preparado"
        Application.DoEvents()
    End Sub

    Private Sub SetProgress(value As Integer, statusText As String)
        Dim safeValue As Integer = Math.Max(progressMain.Minimum, Math.Min(progressMain.Maximum, value))
        progressMain.Value = safeValue
        lblProgressStatus.Text = statusText
        Application.DoEvents()
    End Sub
End Class
