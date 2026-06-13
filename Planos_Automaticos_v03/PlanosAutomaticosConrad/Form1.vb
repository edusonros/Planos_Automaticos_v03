Imports System.IO
Imports System.Globalization
Imports System.Diagnostics
Imports System.Linq
Imports PlanosAutomaticosConrad.DimensioningCore

Public Class Form1
    Private _outputFolderSelectedManually As Boolean
    Private _updatingOutputFolder As Boolean
    Private _selectedModelPaths As New List(Of String)()
    Private ReadOnly _progressUiTimer As New System.Windows.Forms.Timer() With {.Interval = 1000}
    Private _progressOperationStopwatch As Stopwatch
    Private _progressItemStopwatch As Stopwatch
    Private _progressStatusBaseText As String = "Preparado"
    Private _progressCurrentItemIndex As Integer
    Private _progressTotalItems As Integer
    Private _progressCurrentItemName As String = String.Empty
    Private _welcomePanel As Panel
    Private _welcomeLogoPath As String = String.Empty
    Private _welcomeHeroPath As String = String.Empty
    Private _assemblyOutputFolderSelectedManually As Boolean
    Private _assemblyComponents As New List(Of AssemblyComponentItem)()
    Private ReadOnly _assemblyBatchUiTimer As New System.Windows.Forms.Timer() With {.Interval = 1000}
    Private _assemblyBatchOperationStopwatch As Stopwatch
    Private _assemblyBatchItemStopwatch As Stopwatch
    Private _assemblyBatchCurrentIndex As Integer
    Private _assemblyBatchTotalItems As Integer
    Private _assemblyBatchCurrentItemName As String = String.Empty
    Private _assemblyBatchStatusBaseText As String = "Preparado"
    Private ReadOnly _defaultAssemblyExcludeKeywords As String() = {
        "skf", "nut", "2026", "2026_02", "screw", "duin", "iso", "bolt", "whaser", "washer",
        "snl", "sleeve", "22210", "22211", "22212", "fnl", "motor", "prensa", "estopada", "tornillo",
        "tuerca", "arandela", "fag"
    }
    Private txtAssemblyInputPath As TextBox
    Private btnSelectAssemblyInput As Button
    Private txtAssemblyOutputFolder As TextBox
    Private btnSelectAssemblyOutput As Button
    Private chkAssemblyUniqueOnly As CheckBox
    Private txtAssemblyKeywords As TextBox
    Private btnAssemblyManageKeywords As Button
    Private btnScanAssembly As Button
    Private btnAssemblyApplyKeywords As Button
    Private btnAssemblyCheckAll As Button
    Private btnAssemblyUncheckAll As Button
    Private btnAssemblyCreateSelected As Button
    Private dgvAssemblyComponents As DataGridView
    Private txtAssemblyBatchLog As RichTextBox
    Private progressAssemblyBatch As ProgressBar
    Private lblAssemblyBatchStatus As Label
    Private lblAssemblyBatchSummary As Label
    Private txtMetadataCliente As TextBox
    Private txtMetadataProyecto As TextBox
    Private txtMetadataPedido As TextBox
    Private txtMetadataPlano As TextBox
    Private txtMetadataTitulo As TextBox
    Private txtMetadataRevision As TextBox
    Private txtMetadataAutor As TextBox
    Private dtpMetadataFecha As DateTimePicker
    Private txtMetadataMaterial As TextBox
    Private txtMetadataEspesor As TextBox
    Private txtMetadataNumero As TextBox
    Private txtMetadataCantidad As TextBox
    Private txtMetadataNombreArchivo As TextBox
    Private txtMetadataDenominacion As TextBox
    Private txtMetadataL As TextBox
    Private txtMetadataH As TextBox
    Private txtMetadataD As TextBox
    Private txtMetadataPeso As TextBox
    Private lblMetadataClienteSource As Label
    Private lblMetadataProyectoSource As Label
    Private lblMetadataPedidoSource As Label
    Private lblMetadataPlanoSource As Label
    Private lblMetadataTituloSource As Label
    Private lblMetadataRevisionSource As Label
    Private lblMetadataAutorSource As Label
    Private lblMetadataFechaSource As Label
    Private lblMetadataMaterialSource As Label
    Private lblMetadataEspesorSource As Label
    Private lblMetadataNumeroSource As Label
    Private lblMetadataCantidadSource As Label
    Private lblMetadataNombreArchivoSource As Label
    Private lblMetadataDenominacionSource As Label
    Private lblMetadataLhdSource As Label
    Private lblMetadataHSource As Label
    Private lblMetadataDSource As Label
    Private lblMetadataPesoSource As Label
    Private btnMetadataReadCurrentModel As Button
    Private btnMetadataReadModelData As Button
    Private btnMetadataFillEmpty As Button
    Private btnMetadataChooseDft As Button
    Private btnMetadataApply As Button
    Private txtMetadataDftPath As TextBox
    Private txtMetadataLog As RichTextBox
    Private picMetadataTitleBlockPreview As PictureBox
    Private picMetadataPartListPreview As PictureBox
    Private progressMetadata As ProgressBar
    Private lblMetadataStatus As Label
    Private _loadedMetadataDftPath As String = String.Empty
    Private _loadedMetadataLinkedModelPath As String = String.Empty
    Private _loadingMetadataProgrammatically As Boolean
    Private _tabLaserCut As TabPage
    Private _laserPieces As New List(Of LaserCutPieceInfo)()
    Private _laserHardware As New List(Of AssemblyHardwareItem)()
    Private ReadOnly _laserUiTimer As New System.Windows.Forms.Timer() With {.Interval = 1000}
    Private _laserOperationStopwatch As Stopwatch
    Private _laserItemStopwatch As Stopwatch
    Private _laserStatusBaseText As String = "Preparado"
    Private _laserCurrentItemIndex As Integer
    Private _laserTotalItems As Integer
    Private _laserCurrentItemName As String = String.Empty
    Private txtLaserInputPath As TextBox
    Private btnLaserSelectInput As Button
    Private lblLaserInputTypeValue As Label
    Private txtLaserOutputFolder As TextBox
    Private btnLaserSelectOutput As Button
    Private btnLaserScanInput As Button
    Private btnLaserPrepareDocs As Button
    Private btnLaserFillMaterial As Button
    Private dgvLaserPieces As DataGridView
    Private progressLaser As ProgressBar
    Private lblLaserStatus As Label
    Private lblLaserSummary As Label
    Private lblLaserClock As Label
    Private lblLaserTimePiece As Label
    Private lblLaserTimeTotal As Label
    Private txtLaserLog As RichTextBox
    Private txtConfigAssemblyKeywords As TextBox
    Private btnConfigSaveKeywords As Button
    Private _tabEspira As TabPage
    Private btnEspiraOpenProject As Button
    Private btnEspiraOpenFolder As Button
    Private txtEspiraInfo As RichTextBox

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        txtTemplateDftPath.Text = AppDefaults.DefaultA3Template
        txtCleanTemplateDftPath.Text = AppDefaults.DefaultCleanTemplate
        txtMinimumVisualAreaRatio.Text = "0,10"
        AddHandler _progressUiTimer.Tick, AddressOf HandleProgressUiTimerTick
        AddHandler _assemblyBatchUiTimer.Tick, AddressOf HandleAssemblyBatchUiTimerTick
        InitializeAssemblyBatchTab()
        InitializeLaserCutTab()
        InitializeMetadataTabVisual()
        InitializeConfigurationExtensions()
        InitializeEspiraTab()
        InitializeWelcomeScreen()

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
        EndProgressOperation()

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

        Dim modelPaths As List(Of String) = GetSelectedModelPaths()
        If modelPaths.Count = 0 Then
            AppendLog("[UI][BATCH][WARN] No hay modelos válidos seleccionados.")
            SetProgress(100, "Proceso terminado con errores")
            Return
        End If

        BeginProgressOperation(modelPaths.Count)

        SetProgress(10, "Validando rutas")
        RecalculateOutputPaths(forceOutputFolder:=False)

        SetProgress(25, "Preparando carpeta de salida")
        RecalculateDraftPreview()

        Dim logger As New AppLogger()
        AddHandler logger.MessageLogged, AddressOf HandleViewCreationLogProgress
        Dim engine As New ViewPlacementEngine(logger)
        If modelPaths.Count = 0 Then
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
            BeginProgressItem(index + 1, modelPaths.Count, modelPath)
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
            CompleteProgressItem(result.Success, result.OutputDftPath)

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
        AppendLog(String.Format(CultureInfo.InvariantCulture, "[UI][BATCH][TIME] Total={0}", GetOperationElapsedText()))

        If successCount > 0 Then
            SetProgress(100, "Proceso por lote terminado")
            If Not String.IsNullOrWhiteSpace(lastSuccessfulOutputPath) Then
                OpenOutputLocation(lastSuccessfulOutputPath)
            End If
        Else
            SetProgress(100, "Proceso por lote terminado con errores")
        End If

        EndProgressOperation()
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
            AppendDimensionLog("DimsKept=" & result.DimsKept.ToString(CultureInfo.InvariantCulture))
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
            Dim result As DimCoreResult = engine.Run(dftPath, DimCoreMode.MultiViewTotalsOnly)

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
            AppendDimensionLog("RefInvalid=" & result.RefInvalid.ToString(CultureInfo.InvariantCulture))
            AppendDimensionLog("CreationFailed=" & result.CreationFailed.ToString(CultureInfo.InvariantCulture))
            AppendDimensionLog("PlacementFailed=" & result.PlacementFailed.ToString(CultureInfo.InvariantCulture))
            AppendDimensionLog("NoSafeLane=" & result.NoSafeLane.ToString(CultureInfo.InvariantCulture))
            AppendDimensionLog("AddLengthKept=" & result.AddLengthKept.ToString(CultureInfo.InvariantCulture))
            AppendDimensionLog("AdboFallbackTried=" & result.AdboFallbackTried.ToString(CultureInfo.InvariantCulture))
            AppendDimensionLog("AdboFallbackKept=" & result.AdboFallbackKept.ToString(CultureInfo.InvariantCulture))
            AppendDimensionLog("AdboFallbackRejected=" & result.AdboFallbackRejected.ToString(CultureInfo.InvariantCulture))
            AppendDimensionLog("ViewsSkippedNoReference=" & result.ViewsSkippedNoReference.ToString(CultureInfo.InvariantCulture))
            AppendDimensionLog("ViewsSkippedFallbackFailed=" & result.ViewsSkippedFallbackFailed.ToString(CultureInfo.InvariantCulture))
            AppendDimensionLog("Success=" & result.Success.ToString())
            AppendDimensionLog("Reason=" & result.Reason)
        Catch ex As Exception
            AppendDimensionLog("[DIMCORE_MULTI_UI][FAIL] " & ex.Message)
        End Try

        Dim logPath As String = SaveLogNearDft(dftPath, "_dimcore_multiview_totals.txt", txtDimensionLog.Text, "[DIMCORE_MULTI_UI][SAVE_LOG]")
        If Not String.IsNullOrWhiteSpace(logPath) Then
            OpenOutputLocation(logPath, AddressOf AppendDimensionLog)
        Else
            OpenOutputLocation(dftPath, AddressOf AppendDimensionLog)
        End If
    End Sub

    Private Sub btnRunDimPatternRecommended_Click(sender As Object, e As EventArgs) Handles btnRunDimPatternRecommended.Click
        txtDimensionLog.Clear()

        Dim dftPath As String = txtDimensionDftPath.Text.Trim()
        If String.IsNullOrWhiteSpace(dftPath) AndAlso File.Exists(txtDraftOutputPreview.Text.Trim()) Then
            dftPath = txtDraftOutputPreview.Text.Trim()
            txtDimensionDftPath.Text = dftPath
        End If

        If String.IsNullOrWhiteSpace(dftPath) OrElse Not File.Exists(dftPath) Then
            AppendDimensionLog("[DIMPATTERN_UI][WARN] Selecciona un DFT válido para acotar.")
            Return
        End If

        AppendDimensionLog("[DIMPATTERN_UI][START] " & dftPath)
        Dim logger As New AppLogger(AddressOf AppendDimensionLog)

        Try
            Dim engine As New DimPatternRecommendedEngine(logger)
            Dim result As DimPatternResult = engine.Run(dftPath, DimPatternMode.TestCreatePatternCurrentView)

            AppendDimensionLog("")
            AppendDimensionLog("[DIMPATTERN_UI][SUMMARY]")
            AppendDimensionLog("DFT=" & dftPath)
            AppendDimensionLog("Success=" & result.Success.ToString())
            AppendDimensionLog("Reason=" & result.Reason)
            AppendDimensionLog("ChainOk=" & result.ChainOk.ToString(CultureInfo.InvariantCulture))
            AppendDimensionLog("NoteOk=" & result.NoteOk.ToString())
            AppendDimensionLog("AxisOk=" & result.AxisOk.ToString())
            AppendDimensionLog("YOk=" & result.YOk.ToString())
            AppendDimensionLog("FailedCount=" & result.FailedCount.ToString(CultureInfo.InvariantCulture))
            If result.Plan IsNot Nothing Then
                AppendDimensionLog("PatternType=" & result.Plan.PatternType.ToString())
                AppendDimensionLog("PlannedChainDims=" & result.Plan.ChainDimensionCount.ToString(CultureInfo.InvariantCulture))
                AppendDimensionLog("PlannedYDims=" & result.Plan.YDimensionCount.ToString(CultureInfo.InvariantCulture))
                AppendDimensionLog("PlannedAnnotations=" & result.Plan.PlannedAnnotations.Count.ToString(CultureInfo.InvariantCulture))
            End If
        Catch ex As Exception
            AppendDimensionLog("[DIMPATTERN_UI][FAIL] " & ex.Message)
        End Try

        Dim logPath As String = SaveLogNearDft(dftPath, "_dimpattern_v3.txt", txtDimensionLog.Text, "[DIMPATTERN_UI][SAVE_LOG]")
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

    Private Sub SavePerFileCreationLog(modelPath As String,
                                       outputFolder As String,
                                       result As ViewPlacementResult,
                                       logText As String,
                                       Optional logAction As Action(Of String) = Nothing)
        Dim writer As Action(Of String) = If(logAction, AddressOf AppendLog)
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
                writer.Invoke("[UI][SAVE_LOG][WARN] No se pudo resolver carpeta para guardar el log de: " & Path.GetFileName(modelPath))
                Return
            End If

            Directory.CreateDirectory(targetFolder)

            Dim logPath As String = Path.Combine(targetFolder, logBaseName & ".txt")
            File.WriteAllText(logPath, logText)
            writer.Invoke("[UI][SAVE_LOG][OK] Log guardado: " & logPath)
        Catch ex As Exception
            writer.Invoke("[UI][SAVE_LOG][WARN] No se pudo guardar el log de " & Path.GetFileName(modelPath) & ": " & ex.Message)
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

    Private Sub AppendResultToLog(result As ViewPlacementResult, Optional logAction As Action(Of String) = Nothing)
        Dim writer As Action(Of String) = If(logAction, AddressOf AppendLog)

        writer.Invoke("Success=" & result.Success.ToString())
        writer.Invoke("OutputDftPath=" & If(String.IsNullOrWhiteSpace(result.OutputDftPath), "(sin ruta)", result.OutputDftPath))
        writer.Invoke("SelectedBaseOrientation=" & If(String.IsNullOrWhiteSpace(result.SelectedBaseOrientation), "(sin orientacion)", result.SelectedBaseOrientation))
        writer.Invoke("TemplateUsed=" & If(String.IsNullOrWhiteSpace(result.UsedTemplatePath), "(sin template)", result.UsedTemplatePath))
        writer.Invoke("TemplateFormat=" & If(String.IsNullOrWhiteSpace(result.SelectedTemplateFormat), "(sin formato)", result.SelectedTemplateFormat))
        writer.Invoke("TemplateReason=" & If(String.IsNullOrWhiteSpace(result.SelectedTemplateReason), "(sin motivo)", result.SelectedTemplateReason))
        writer.Invoke("LongAsmDetected=" & result.LongAsmDetected.ToString())
        writer.Invoke("LongAsmRatio=" & result.LongAsmRatio.ToString(CultureInfo.InvariantCulture))
        writer.Invoke("BaseCandidateScale=" & result.BaseCandidateScale.ToString(CultureInfo.InvariantCulture))
        writer.Invoke("SelectedScale=" & result.SelectedScale.ToString(CultureInfo.InvariantCulture))
        writer.Invoke("PromotionApplied=" & result.PromotionApplied.ToString())
        writer.Invoke("PromotionRejected=" & result.PromotionRejected.ToString())
        writer.Invoke("PromotionFromScale=" & result.PromotionFromScale.ToString(CultureInfo.InvariantCulture))
        writer.Invoke("LayoutWinner=" & If(String.IsNullOrWhiteSpace(result.LayoutWinnerName), "(sin layout)", result.LayoutWinnerName))
        writer.Invoke("FallbackLayoutUsed=" & result.FallbackLayoutUsed.ToString())
        writer.Invoke("FallbackLayoutReason=" & If(String.IsNullOrWhiteSpace(result.FallbackLayoutReason), "(sin motivo)", result.FallbackLayoutReason))
        writer.Invoke("SelectedScaleRaw=" & result.SelectedScaleRaw.ToString(CultureInfo.InvariantCulture))
        writer.Invoke("LayoutVisibleArea=" & result.LayoutVisibleArea.ToString(CultureInfo.InvariantCulture))
        writer.Invoke("InsideFreeArea Main=" & result.LayoutInsideFreeAreaMain.ToString() & " Right=" & result.LayoutInsideFreeAreaRight.ToString() & " Below=" & result.LayoutInsideFreeAreaBelow.ToString())
        writer.Invoke("BorderClear=" & result.LayoutBorderClear.ToString())
        writer.Invoke("ReservedZonesClear=" & result.LayoutReservedZonesClear.ToString())
        writer.Invoke("OverlapClear=" & result.LayoutOverlapClear.ToString())
        writer.Invoke("PartsListCreated=" & result.PartsListCreated.ToString())
        writer.Invoke("PartsListUpdated=" & result.PartsListUpdated.ToString())
        writer.Invoke("PartsListMethodUsed=" & If(String.IsNullOrWhiteSpace(result.PartsListMethodUsed), "(sin metodo)", result.PartsListMethodUsed))
        writer.Invoke("PartsListTableStyle=" & If(String.IsNullOrWhiteSpace(result.PartsListTableStyle), "(sin estilo)", result.PartsListTableStyle))
        writer.Invoke("PartsListSavedSettings=" & If(String.IsNullOrWhiteSpace(result.PartsListSavedSettings), "(sin settings)", result.PartsListSavedSettings))
        writer.Invoke("PartsListRows=" & result.PartsListRows.ToString(CultureInfo.InvariantCulture))
        writer.Invoke("PartsListColumns=" & result.PartsListColumns.ToString(CultureInfo.InvariantCulture))
        writer.Invoke("FlatPatternRequested=" & result.FlatPatternRequested.ToString())
        writer.Invoke("FlatPatternInserted=" & result.FlatPatternInserted.ToString())
        writer.Invoke("FlatPatternMissing=" & result.FlatPatternMissing.ToString())
        writer.Invoke("FlatPatternMessage=" & If(String.IsNullOrWhiteSpace(result.FlatPatternMessage), "(sin mensaje)", result.FlatPatternMessage))
        writer.Invoke("FlatPatternScale=" & result.FlatPatternScale.ToString(CultureInfo.InvariantCulture))
        writer.Invoke("FlatPatternRange=(" & result.FlatPatternRangeMinX.ToString(CultureInfo.InvariantCulture) &
                  "," & result.FlatPatternRangeMinY.ToString(CultureInfo.InvariantCulture) &
                  ")-(" & result.FlatPatternRangeMaxX.ToString(CultureInfo.InvariantCulture) &
                  "," & result.FlatPatternRangeMaxY.ToString(CultureInfo.InvariantCulture) & ")")

        writer.Invoke("")
        writer.Invoke("TemplateEvaluations:")
        AppendLines(result.TemplateEvaluations, writer)

        writer.Invoke("")
        writer.Invoke("PlacedViews:")
        For Each placedView In result.PlacedViews
            writer.Invoke(String.Format(CultureInfo.InvariantCulture,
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

        writer.Invoke("")
        writer.Invoke("ReservedZones:")
        For Each zone In result.ReservedZones
            writer.Invoke(zone.ZoneName & " " & zone.ToLogString() & If(String.IsNullOrWhiteSpace(zone.Notes), "", " notes=" & zone.Notes))
        Next

        writer.Invoke("")
        writer.Invoke("Messages:")
        AppendLines(result.Messages, writer)

        writer.Invoke("")
        writer.Invoke("Warnings:")
        AppendLines(result.Warnings, writer)

        writer.Invoke("")
        writer.Invoke("Errors:")
        AppendLines(result.Errors, writer)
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

    Private Sub InitializeAssemblyBatchTab()
        If txtAssemblyInputPath IsNot Nothing Then Return

        Dim rootLayout As New TableLayoutPanel() With {
            .Dock = DockStyle.Fill,
            .ColumnCount = 3,
            .RowCount = 8,
            .Padding = New Padding(12),
            .AutoSize = False
        }
        rootLayout.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 140.0F))
        rootLayout.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
        rootLayout.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 110.0F))
        rootLayout.RowStyles.Add(New RowStyle(SizeType.Absolute, 30.0F))
        rootLayout.RowStyles.Add(New RowStyle(SizeType.Absolute, 30.0F))
        rootLayout.RowStyles.Add(New RowStyle(SizeType.Absolute, 36.0F))
        rootLayout.RowStyles.Add(New RowStyle(SizeType.Absolute, 38.0F))
        rootLayout.RowStyles.Add(New RowStyle(SizeType.Absolute, 24.0F))
        rootLayout.RowStyles.Add(New RowStyle(SizeType.Absolute, 280.0F))
        rootLayout.RowStyles.Add(New RowStyle(SizeType.Absolute, 44.0F))
        rootLayout.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))

        txtAssemblyInputPath = New TextBox() With {.Dock = DockStyle.Fill}
        btnSelectAssemblyInput = New Button() With {.Text = "Seleccionar", .Dock = DockStyle.Fill}
        txtAssemblyOutputFolder = New TextBox() With {.Dock = DockStyle.Fill}
        btnSelectAssemblyOutput = New Button() With {.Text = "Seleccionar", .Dock = DockStyle.Fill}
        chkAssemblyUniqueOnly = New CheckBox() With {
            .Text = "Agrupar repetidos por ruta",
            .AutoSize = True,
            .Checked = True,
            .Margin = New Padding(0, 8, 12, 0)
        }
        txtAssemblyKeywords = New TextBox() With {
            .Dock = DockStyle.Fill,
            .Multiline = True,
            .ScrollBars = ScrollBars.Vertical,
            .Visible = False
        }
        btnScanAssembly = New Button() With {.Text = "Escanear ASM", .AutoSize = True}
        btnAssemblyApplyKeywords = New Button() With {.Text = "Aplicar palabras tabu", .AutoSize = True}
        btnAssemblyManageKeywords = New Button() With {.Text = "Consultar / modificar palabras tabu", .AutoSize = True}
        btnAssemblyCheckAll = New Button() With {.Text = "Marcar todo", .AutoSize = True}
        btnAssemblyUncheckAll = New Button() With {.Text = "Desmarcar todo", .AutoSize = True}
        btnAssemblyCreateSelected = New Button() With {.Text = "Crear DFT de seleccionados", .AutoSize = True}
        lblAssemblyBatchSummary = New Label() With {.Dock = DockStyle.Fill, .Text = "Preparado"}
        lblAssemblyBatchStatus = New Label() With {.Dock = DockStyle.Fill, .Text = "Preparado"}
        progressAssemblyBatch = New ProgressBar() With {.Dock = DockStyle.Fill, .Minimum = 0, .Maximum = 100}
        txtAssemblyBatchLog = New RichTextBox() With {
            .Dock = DockStyle.Fill,
            .ReadOnly = True,
            .ScrollBars = RichTextBoxScrollBars.Vertical
        }
        dgvAssemblyComponents = New DataGridView() With {
            .Dock = DockStyle.Fill,
            .AllowUserToAddRows = False,
            .AllowUserToDeleteRows = False,
            .AllowUserToResizeRows = False,
            .MultiSelect = True,
            .SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            .RowHeadersVisible = False,
            .AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        }

        dgvAssemblyComponents.Columns.Add(New DataGridViewCheckBoxColumn() With {.Name = "colInclude", .HeaderText = "Incluir", .FillWeight = 18.0F})
        dgvAssemblyComponents.Columns.Add(New DataGridViewTextBoxColumn() With {.Name = "colKind", .HeaderText = "Tipo", .FillWeight = 14.0F})
        dgvAssemblyComponents.Columns.Add(New DataGridViewTextBoxColumn() With {.Name = "colName", .HeaderText = "Nombre", .FillWeight = 42.0F})
        dgvAssemblyComponents.Columns.Add(New DataGridViewTextBoxColumn() With {.Name = "colLevel", .HeaderText = "Nivel", .FillWeight = 12.0F})
        dgvAssemblyComponents.Columns.Add(New DataGridViewTextBoxColumn() With {.Name = "colOccurrences", .HeaderText = "Ocurr.", .FillWeight = 14.0F})
        dgvAssemblyComponents.Columns.Add(New DataGridViewTextBoxColumn() With {.Name = "colPath", .HeaderText = "Ruta completa", .FillWeight = 60.0F})

        Dim actionsPanel As New FlowLayoutPanel() With {
            .Dock = DockStyle.Fill,
            .FlowDirection = FlowDirection.LeftToRight,
            .WrapContents = True,
            .AutoSize = True
        }
        actionsPanel.Controls.Add(chkAssemblyUniqueOnly)
        actionsPanel.Controls.Add(btnScanAssembly)
        actionsPanel.Controls.Add(btnAssemblyApplyKeywords)
        actionsPanel.Controls.Add(btnAssemblyManageKeywords)
        actionsPanel.Controls.Add(btnAssemblyCheckAll)
        actionsPanel.Controls.Add(btnAssemblyUncheckAll)
        actionsPanel.Controls.Add(btnAssemblyCreateSelected)

        rootLayout.Controls.Add(New Label() With {.Text = "Conjunto ASM", .AutoSize = True, .Anchor = AnchorStyles.Left}, 0, 0)
        rootLayout.Controls.Add(txtAssemblyInputPath, 1, 0)
        rootLayout.Controls.Add(btnSelectAssemblyInput, 2, 0)
        rootLayout.Controls.Add(New Label() With {.Text = "Carpeta de salida", .AutoSize = True, .Anchor = AnchorStyles.Left}, 0, 1)
        rootLayout.Controls.Add(txtAssemblyOutputFolder, 1, 1)
        rootLayout.Controls.Add(btnSelectAssemblyOutput, 2, 1)
        rootLayout.Controls.Add(actionsPanel, 0, 2)
        rootLayout.SetColumnSpan(actionsPanel, 3)
        rootLayout.Controls.Add(New Label() With {
            .Text = "Las palabras tabu se configuran en la pestaña de configuración.",
            .AutoSize = True,
            .Anchor = AnchorStyles.Left
        }, 0, 3)
        rootLayout.SetColumnSpan(rootLayout.GetControlFromPosition(0, 3), 3)
        rootLayout.Controls.Add(lblAssemblyBatchSummary, 0, 4)
        rootLayout.SetColumnSpan(lblAssemblyBatchSummary, 3)
        rootLayout.Controls.Add(dgvAssemblyComponents, 0, 5)
        rootLayout.SetColumnSpan(dgvAssemblyComponents, 3)

        Dim progressPanel As New TableLayoutPanel() With {.Dock = DockStyle.Fill, .ColumnCount = 1, .RowCount = 2}
        progressPanel.RowStyles.Add(New RowStyle(SizeType.Absolute, 18.0F))
        progressPanel.RowStyles.Add(New RowStyle(SizeType.Absolute, 22.0F))
        progressPanel.Controls.Add(lblAssemblyBatchStatus, 0, 0)
        progressPanel.Controls.Add(progressAssemblyBatch, 0, 1)
        rootLayout.Controls.Add(progressPanel, 0, 6)
        rootLayout.SetColumnSpan(progressPanel, 3)
        rootLayout.Controls.Add(txtAssemblyBatchLog, 0, 7)
        rootLayout.SetColumnSpan(txtAssemblyBatchLog, 3)

        tabAssemblyBatch.Controls.Clear()
        tabAssemblyBatch.Controls.Add(rootLayout)

        txtAssemblyKeywords.Text = String.Join(Environment.NewLine, _defaultAssemblyExcludeKeywords)

        AddHandler btnSelectAssemblyInput.Click, AddressOf btnSelectAssemblyInput_Click
        AddHandler btnSelectAssemblyOutput.Click, AddressOf btnSelectAssemblyOutput_Click
        AddHandler btnScanAssembly.Click, AddressOf btnScanAssembly_Click
        AddHandler btnAssemblyApplyKeywords.Click, AddressOf btnAssemblyApplyKeywords_Click
        AddHandler btnAssemblyManageKeywords.Click, AddressOf btnAssemblyManageKeywords_Click
        AddHandler btnAssemblyCheckAll.Click, AddressOf btnAssemblyCheckAll_Click
        AddHandler btnAssemblyUncheckAll.Click, AddressOf btnAssemblyUncheckAll_Click
        AddHandler btnAssemblyCreateSelected.Click, AddressOf btnAssemblyCreateSelected_Click
        AddHandler txtAssemblyInputPath.TextChanged, AddressOf txtAssemblyInputPath_TextChanged
        AddHandler txtAssemblyOutputFolder.TextChanged, AddressOf txtAssemblyOutputFolder_TextChanged
        AddHandler dgvAssemblyComponents.CurrentCellDirtyStateChanged, AddressOf dgvAssemblyComponents_CurrentCellDirtyStateChanged
        AddHandler dgvAssemblyComponents.CellValueChanged, AddressOf dgvAssemblyComponents_CellValueChanged
    End Sub

    Private Sub btnSelectAssemblyInput_Click(sender As Object, e As EventArgs)
        Using dialog As New OpenFileDialog()
            dialog.Filter = "Assemblies (*.asm)|*.asm|Todos (*.*)|*.*"
            dialog.CheckFileExists = True
            If dialog.ShowDialog(Me) <> DialogResult.OK Then Return

            txtAssemblyInputPath.Text = dialog.FileName
        End Using
    End Sub

    Private Sub btnSelectAssemblyOutput_Click(sender As Object, e As EventArgs)
        Using dialog As New FolderBrowserDialog()
            dialog.Description = "Seleccionar carpeta de salida para DFT del ASM"
            dialog.SelectedPath = If(Directory.Exists(txtAssemblyOutputFolder.Text.Trim()),
                                     txtAssemblyOutputFolder.Text.Trim(),
                                     Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments))
            If dialog.ShowDialog(Me) <> DialogResult.OK Then Return

            _assemblyOutputFolderSelectedManually = True
            txtAssemblyOutputFolder.Text = dialog.SelectedPath
        End Using
    End Sub

    Private Sub txtAssemblyInputPath_TextChanged(sender As Object, e As EventArgs)
        If Not _assemblyOutputFolderSelectedManually Then
            txtAssemblyOutputFolder.Text = OutputPathService.BuildDefaultOutputFolder(txtAssemblyInputPath.Text.Trim())
        End If
    End Sub

    Private Sub txtAssemblyOutputFolder_TextChanged(sender As Object, e As EventArgs)
        If txtAssemblyOutputFolder.Focused Then
            _assemblyOutputFolderSelectedManually = True
        End If
    End Sub

    Private Async Sub btnScanAssembly_Click(sender As Object, e As EventArgs)
        Dim asmPath As String = txtAssemblyInputPath.Text.Trim()
        If String.IsNullOrWhiteSpace(asmPath) OrElse Not File.Exists(asmPath) Then
            AppendAssemblyLog("[ASM][UI][WARN] Selecciona un ASM valido antes de escanear.")
            Return
        End If

        txtAssemblyBatchLog.Clear()
        dgvAssemblyComponents.Rows.Clear()
        _assemblyComponents.Clear()
        SetAssemblyBatchBusy(True)
        progressAssemblyBatch.Style = ProgressBarStyle.Marquee
        SetAssemblyBatchStatus("Escaneando ASM...", 5)
        AppendAssemblyLog("[ASM][UI][SCAN][TRY] " & asmPath)

        Dim logger As New AppLogger()

        Try
            Dim items As List(Of AssemblyComponentItem) =
                Await StaComInvoker.Run(Function() AssemblyComponentService.LoadAssemblyComponentItems(
                    asmPath,
                    chkAssemblyUniqueOnly.Checked,
                    False,
                    logger))

            AppendLines(logger.Messages, AddressOf AppendAssemblyLog)
            AppendLines(logger.Warnings, AddressOf AppendAssemblyLog)
            AppendLines(logger.Errors, AddressOf AppendAssemblyLog)

            _assemblyComponents = If(items, New List(Of AssemblyComponentItem)())
            _assemblyComponents.Insert(0, New AssemblyComponentItem With {
                .FullPath = asmPath,
                .Kind = "ASM",
                .DisplayName = "[ASM RAIZ] " & Path.GetFileName(asmPath),
                .Level = -1,
                .OccurrenceCount = 1
            })

            RebuildAssemblyComponentGrid()
            SetAssemblyBatchStatus("Escaneo completado", 100)
            AppendAssemblyLog("[ASM][UI][SCAN][OK] Componentes cargados: " & _assemblyComponents.Count.ToString(CultureInfo.InvariantCulture))
        Catch ex As Exception
            SetAssemblyBatchStatus("Escaneo con errores", 100)
            AppendAssemblyLog("[ASM][UI][SCAN][FAIL] " & ex.Message)
        Finally
            progressAssemblyBatch.Style = ProgressBarStyle.Blocks
            SetAssemblyBatchBusy(False)
        End Try
    End Sub

    Private Sub btnAssemblyApplyKeywords_Click(sender As Object, e As EventArgs)
        If _assemblyComponents.Count = 0 Then Return

        For rowIndex As Integer = 0 To dgvAssemblyComponents.Rows.Count - 1
            Dim row As DataGridViewRow = dgvAssemblyComponents.Rows(rowIndex)
            Dim item As AssemblyComponentItem = TryCast(row.Tag, AssemblyComponentItem)
            row.Cells("colInclude").Value = Not ShouldAutoUncheckAssemblyItem(item)
        Next

        UpdateAssemblyBatchSummary()
        AppendAssemblyLog("[ASM][UI][KEYWORDS][APPLY] Filtro aplicado sobre " & dgvAssemblyComponents.Rows.Count.ToString(CultureInfo.InvariantCulture) & " filas.")
    End Sub

    Private Sub btnAssemblyManageKeywords_Click(sender As Object, e As EventArgs)
        tabMain.SelectedTab = tabConfiguration
        If txtConfigAssemblyKeywords IsNot Nothing Then
            txtConfigAssemblyKeywords.Focus()
            txtConfigAssemblyKeywords.SelectAll()
        End If
    End Sub

    Private Sub btnAssemblyCheckAll_Click(sender As Object, e As EventArgs)
        SetAssemblyRowsChecked(True)
    End Sub

    Private Sub btnAssemblyUncheckAll_Click(sender As Object, e As EventArgs)
        SetAssemblyRowsChecked(False)
    End Sub

    Private Sub btnAssemblyCreateSelected_Click(sender As Object, e As EventArgs)
        Dim selectedPaths As List(Of String) = GetSelectedAssemblyComponentPaths()
        If selectedPaths.Count = 0 Then
            AppendAssemblyLog("[ASM][UI][WARN] No hay filas marcadas para generar.")
            Return
        End If

        Dim outputFolder As String = txtAssemblyOutputFolder.Text.Trim()
        If String.IsNullOrWhiteSpace(outputFolder) Then
            AppendAssemblyLog("[ASM][UI][WARN] La carpeta de salida del ASM es obligatoria.")
            Return
        End If

        txtAssemblyBatchLog.Clear()
        ResetAssemblyBatchProgress()
        BeginAssemblyBatchOperation(selectedPaths.Count)
        SetAssemblyBatchBusy(True)

        Dim logger As New AppLogger()
        AddHandler logger.MessageLogged, AddressOf HandleAssemblyViewCreationLogProgress

        Try
            Dim engine As New ViewPlacementEngine(logger)
            Dim minimumVisualAreaRatio As Double = ReadMinimumVisualAreaRatio()
            Dim successCount As Integer = 0
            Dim lastSuccessfulOutputPath As String = String.Empty

            For index As Integer = 0 To selectedPaths.Count - 1
                Dim modelPath As String = selectedPaths(index)
                Dim logStartIndex As Integer = txtAssemblyBatchLog.TextLength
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

                BeginAssemblyBatchItem(index + 1, selectedPaths.Count, modelPath)
                AppendAssemblyLog("============================================================")
                AppendAssemblyLog(String.Format(CultureInfo.InvariantCulture, "[ASM][BATCH] Archivo {0}/{1}", index + 1, selectedPaths.Count))
                AppendAssemblyLog("Modelo=" & modelPath)
                AppendAssemblyLog("Carpeta salida=" & outputFolder)
                AppendAssemblyLog("Plantilla DFT=" & options.MainTemplateDftPath)
                AppendAssemblyLog("Plantilla limpia=" & options.CleanTemplateDftPath)
                AppendAssemblyLog("")

                Dim result As ViewPlacementResult = engine.GenerateDraftViewsOnly(options)
                AppendResultToLog(result, AddressOf AppendAssemblyLog)
                SavePerFileCreationLog(modelPath, outputFolder, result, ExtractAssemblyLogSegment(logStartIndex), AddressOf AppendAssemblyLog)
                CompleteAssemblyBatchItem(result.Success, result.OutputDftPath)

                If result.Success Then
                    successCount += 1
                    If Not String.IsNullOrWhiteSpace(result.OutputDftPath) Then
                        lastSuccessfulOutputPath = result.OutputDftPath
                    End If
                End If
            Next

            AppendAssemblyLog("============================================================")
            AppendAssemblyLog(String.Format(CultureInfo.InvariantCulture, "[ASM][BATCH][SUMMARY] OK={0} TOTAL={1}", successCount, selectedPaths.Count))
            AppendAssemblyLog(String.Format(CultureInfo.InvariantCulture, "[ASM][BATCH][TIME] Total={0}", GetAssemblyBatchElapsedText()))

            If successCount > 0 Then
                SetAssemblyBatchStatus("Proceso ASM terminado", 100)
                If Not String.IsNullOrWhiteSpace(lastSuccessfulOutputPath) Then
                    OpenOutputLocation(lastSuccessfulOutputPath, AddressOf AppendAssemblyLog)
                End If
            Else
                SetAssemblyBatchStatus("Proceso ASM terminado con errores", 100)
            End If
        Catch ex As Exception
            SetAssemblyBatchStatus("Proceso ASM terminado con errores", 100)
            AppendAssemblyLog("[ASM][BATCH][FAIL] " & ex.Message)
        Finally
            RemoveHandler logger.MessageLogged, AddressOf HandleAssemblyViewCreationLogProgress
            EndAssemblyBatchOperation()
            SetAssemblyBatchBusy(False)
        End Try
    End Sub

    Private Sub RebuildAssemblyComponentGrid()
        dgvAssemblyComponents.Rows.Clear()

        For Each item In _assemblyComponents
            Dim rowIndex As Integer = dgvAssemblyComponents.Rows.Add(
                Not ShouldAutoUncheckAssemblyItem(item),
                item.Kind,
                If(item.Level < 0, item.DisplayName, Path.GetFileName(item.FullPath)),
                item.Level.ToString(CultureInfo.InvariantCulture),
                item.OccurrenceCount.ToString(CultureInfo.InvariantCulture),
                item.FullPath)

            Dim row As DataGridViewRow = dgvAssemblyComponents.Rows(rowIndex)
            row.Tag = item

            If item.Level < 0 Then
                row.DefaultCellStyle.Font = New Font(dgvAssemblyComponents.Font, FontStyle.Bold)
            End If
        Next

        UpdateAssemblyBatchSummary()
    End Sub

    Private Function GetSelectedAssemblyComponentPaths() As List(Of String)
        Dim selected As New List(Of String)()

        For Each row As DataGridViewRow In dgvAssemblyComponents.Rows
            If row.IsNewRow Then Continue For
            If Not Convert.ToBoolean(If(row.Cells("colInclude").Value, False)) Then Continue For

            Dim item As AssemblyComponentItem = TryCast(row.Tag, AssemblyComponentItem)
            If item Is Nothing OrElse String.IsNullOrWhiteSpace(item.FullPath) Then Continue For

            If Not selected.Contains(item.FullPath, StringComparer.OrdinalIgnoreCase) Then
                selected.Add(item.FullPath)
            End If
        Next

        Return selected
    End Function

    Private Function ShouldAutoUncheckAssemblyItem(item As AssemblyComponentItem) As Boolean
        If item Is Nothing Then Return False
        If item.Level < 0 Then Return False

        Dim fileName As String = Path.GetFileNameWithoutExtension(item.FullPath)
        If String.IsNullOrWhiteSpace(fileName) Then fileName = item.DisplayName

        Dim normalized As String = fileName.ToLowerInvariant()
        For Each keyword In ReadAssemblyExcludeKeywords()
            If normalized.Contains(keyword) Then Return True
        Next

        Return False
    End Function

    Private Function ReadAssemblyExcludeKeywords() As List(Of String)
        Dim raw As String = If(txtAssemblyKeywords.Text, String.Empty)
        Dim separators As Char() = {ControlChars.Cr, ControlChars.Lf, ";"c, ","c, "|"c, ControlChars.Tab}

        Return raw.Split(separators, StringSplitOptions.RemoveEmptyEntries).
            Select(Function(token) token.Trim().ToLowerInvariant()).
            Where(Function(token) token.Length > 0).
            Distinct().
            ToList()
    End Function

    Private Sub SetAssemblyRowsChecked(isChecked As Boolean)
        For Each row As DataGridViewRow In dgvAssemblyComponents.Rows
            If row.IsNewRow Then Continue For
            row.Cells("colInclude").Value = isChecked
        Next

        UpdateAssemblyBatchSummary()
    End Sub

    Private Sub UpdateAssemblyBatchSummary()
        Dim total As Integer = _assemblyComponents.Count
        Dim asmCount As Integer = _assemblyComponents.Where(Function(item) String.Equals(item.Kind, "ASM", StringComparison.OrdinalIgnoreCase)).Count()
        Dim parCount As Integer = _assemblyComponents.Where(Function(item) String.Equals(item.Kind, "PAR", StringComparison.OrdinalIgnoreCase)).Count()
        Dim psmCount As Integer = _assemblyComponents.Where(Function(item) String.Equals(item.Kind, "PSM", StringComparison.OrdinalIgnoreCase)).Count()
        Dim selectedCount As Integer = 0

        For Each row As DataGridViewRow In dgvAssemblyComponents.Rows
            If row.IsNewRow Then Continue For
            If Convert.ToBoolean(If(row.Cells("colInclude").Value, False)) Then
                selectedCount += 1
            End If
        Next

        lblAssemblyBatchSummary.Text = String.Format(CultureInfo.InvariantCulture,
                                                     "Total={0} | Seleccionados={1} | ASM={2} | PAR={3} | PSM={4}",
                                                     total,
                                                     selectedCount,
                                                     asmCount,
                                                     parCount,
                                                     psmCount)
    End Sub

    Private Sub dgvAssemblyComponents_CurrentCellDirtyStateChanged(sender As Object, e As EventArgs)
        If dgvAssemblyComponents.IsCurrentCellDirty Then
            dgvAssemblyComponents.CommitEdit(DataGridViewDataErrorContexts.Commit)
        End If
    End Sub

    Private Sub dgvAssemblyComponents_CellValueChanged(sender As Object, e As DataGridViewCellEventArgs)
        If e.RowIndex < 0 OrElse e.ColumnIndex < 0 Then Return
        If dgvAssemblyComponents.Columns(e.ColumnIndex).Name <> "colInclude" Then Return

        Dim row As DataGridViewRow = dgvAssemblyComponents.Rows(e.RowIndex)
        Dim item As AssemblyComponentItem = TryCast(row.Tag, AssemblyComponentItem)
        If item IsNot Nothing AndAlso item.Level < 0 Then
            Dim newValue As Boolean = Convert.ToBoolean(If(row.Cells("colInclude").Value, False))
            For Each childRow As DataGridViewRow In dgvAssemblyComponents.Rows
                If childRow.Index = row.Index OrElse childRow.IsNewRow Then Continue For
                childRow.Cells("colInclude").Value = newValue
            Next
        End If

        UpdateAssemblyBatchSummary()
    End Sub

    Private Sub AppendAssemblyLog(message As String)
        txtAssemblyBatchLog.AppendText(message & Environment.NewLine)
    End Sub

    Private Function ExtractAssemblyLogSegment(startIndex As Integer) As String
        Dim safeStartIndex As Integer = Math.Max(0, Math.Min(startIndex, txtAssemblyBatchLog.TextLength))
        Return txtAssemblyBatchLog.Text.Substring(safeStartIndex)
    End Function

    Private Sub SetAssemblyBatchBusy(isBusy As Boolean)
        btnSelectAssemblyInput.Enabled = Not isBusy
        btnSelectAssemblyOutput.Enabled = Not isBusy
        btnScanAssembly.Enabled = Not isBusy
        btnAssemblyApplyKeywords.Enabled = Not isBusy
        btnAssemblyCheckAll.Enabled = Not isBusy
        btnAssemblyUncheckAll.Enabled = Not isBusy
        btnAssemblyCreateSelected.Enabled = Not isBusy
        chkAssemblyUniqueOnly.Enabled = Not isBusy
        txtAssemblyInputPath.Enabled = Not isBusy
        txtAssemblyOutputFolder.Enabled = Not isBusy
        txtAssemblyKeywords.Enabled = Not isBusy
        dgvAssemblyComponents.Enabled = Not isBusy
    End Sub

    Private Sub ResetAssemblyBatchProgress()
        _assemblyBatchUiTimer.Stop()
        _assemblyBatchOperationStopwatch = Nothing
        _assemblyBatchItemStopwatch = Nothing
        _assemblyBatchCurrentIndex = 0
        _assemblyBatchTotalItems = 0
        _assemblyBatchCurrentItemName = String.Empty
        _assemblyBatchStatusBaseText = "Preparado"
        progressAssemblyBatch.Value = 0
        lblAssemblyBatchStatus.Text = "Preparado"
    End Sub

    Private Sub BeginAssemblyBatchOperation(totalItems As Integer)
        _assemblyBatchCurrentIndex = 0
        _assemblyBatchTotalItems = Math.Max(0, totalItems)
        _assemblyBatchCurrentItemName = String.Empty
        _assemblyBatchOperationStopwatch = Stopwatch.StartNew()
        _assemblyBatchItemStopwatch = Nothing
        _assemblyBatchUiTimer.Start()
        _assemblyBatchStatusBaseText = "Preparando lote ASM"
        UpdateAssemblyBatchStatusLabel()
    End Sub

    Private Sub BeginAssemblyBatchItem(currentIndex As Integer, totalItems As Integer, modelPath As String)
        _assemblyBatchCurrentIndex = Math.Max(0, currentIndex)
        _assemblyBatchTotalItems = Math.Max(_assemblyBatchTotalItems, totalItems)
        _assemblyBatchCurrentItemName = Path.GetFileName(modelPath)
        If _assemblyBatchItemStopwatch Is Nothing Then
            _assemblyBatchItemStopwatch = Stopwatch.StartNew()
        Else
            _assemblyBatchItemStopwatch.Restart()
        End If

        SetAssemblyBatchStatus(String.Format(CultureInfo.InvariantCulture, "Procesando ASM {0}/{1}", _assemblyBatchCurrentIndex, _assemblyBatchTotalItems),
                               Math.Min(95, 10 + CInt((_assemblyBatchCurrentIndex / Math.Max(1.0, CDbl(_assemblyBatchTotalItems))) * 80.0)))
        AppendAssemblyLog(String.Format(CultureInfo.InvariantCulture,
                                        "[ASM][BATCH][START] Pieza {0}/{1} Nombre={2}",
                                        _assemblyBatchCurrentIndex,
                                        Math.Max(1, _assemblyBatchTotalItems),
                                        _assemblyBatchCurrentItemName))
    End Sub

    Private Sub CompleteAssemblyBatchItem(success As Boolean, outputDftPath As String)
        If _assemblyBatchItemStopwatch Is Nothing Then Return

        _assemblyBatchItemStopwatch.Stop()
        AppendAssemblyLog(String.Format(CultureInfo.InvariantCulture,
                                        "[ASM][BATCH][END] Pieza {0}/{1} OK={2} Tiempo={3} DFT={4}",
                                        Math.Max(0, _assemblyBatchCurrentIndex),
                                        Math.Max(1, _assemblyBatchTotalItems),
                                        success.ToString(),
                                        FormatElapsed(_assemblyBatchItemStopwatch.Elapsed),
                                        If(String.IsNullOrWhiteSpace(outputDftPath), "(sin ruta)", outputDftPath)))
        UpdateAssemblyBatchStatusLabel()
    End Sub

    Private Sub EndAssemblyBatchOperation()
        If _assemblyBatchItemStopwatch IsNot Nothing AndAlso _assemblyBatchItemStopwatch.IsRunning Then
            _assemblyBatchItemStopwatch.Stop()
        End If

        If _assemblyBatchOperationStopwatch IsNot Nothing AndAlso _assemblyBatchOperationStopwatch.IsRunning Then
            _assemblyBatchOperationStopwatch.Stop()
        End If

        _assemblyBatchUiTimer.Stop()
        UpdateAssemblyBatchStatusLabel()
    End Sub

    Private Sub HandleAssemblyBatchUiTimerTick(sender As Object, e As EventArgs)
        UpdateAssemblyBatchStatusLabel()
    End Sub

    Private Sub SetAssemblyBatchStatus(statusText As String, progressValue As Integer)
        progressAssemblyBatch.Value = Math.Max(progressAssemblyBatch.Minimum, Math.Min(progressAssemblyBatch.Maximum, progressValue))
        _assemblyBatchStatusBaseText = statusText
        UpdateAssemblyBatchStatusLabel()
    End Sub

    Private Sub UpdateAssemblyBatchStatusLabel()
        Dim parts As New List(Of String)()
        If Not String.IsNullOrWhiteSpace(_assemblyBatchStatusBaseText) Then parts.Add(_assemblyBatchStatusBaseText)

        If _assemblyBatchTotalItems > 0 Then
            parts.Add(String.Format(CultureInfo.InvariantCulture, "Piezas {0}/{1}", Math.Min(_assemblyBatchCurrentIndex, _assemblyBatchTotalItems), _assemblyBatchTotalItems))
        End If

        If _assemblyBatchItemStopwatch IsNot Nothing Then
            parts.Add("Actual " & FormatElapsed(_assemblyBatchItemStopwatch.Elapsed))
        End If

        If _assemblyBatchOperationStopwatch IsNot Nothing Then
            parts.Add("Total " & FormatElapsed(_assemblyBatchOperationStopwatch.Elapsed))
        End If

        If Not String.IsNullOrWhiteSpace(_assemblyBatchCurrentItemName) Then
            parts.Add(_assemblyBatchCurrentItemName)
        End If

        lblAssemblyBatchStatus.Text = String.Join(" | ", parts)
    End Sub

    Private Function GetAssemblyBatchElapsedText() As String
        If _assemblyBatchOperationStopwatch Is Nothing Then Return "00:00"
        Return FormatElapsed(_assemblyBatchOperationStopwatch.Elapsed)
    End Function

    Private Sub HandleAssemblyViewCreationLogProgress(message As String)
        If String.IsNullOrWhiteSpace(message) Then Return

        If message.StartsWith("[SE][CONNECT][TRY]", StringComparison.OrdinalIgnoreCase) Then
            SetAssemblyBatchStatus("Conectando Solid Edge", Math.Max(progressAssemblyBatch.Value, 40))
        ElseIf message.StartsWith("[DFT][CREATE_FROM_TEMPLATE][TRY]", StringComparison.OrdinalIgnoreCase) Then
            SetAssemblyBatchStatus("Creando DFT", Math.Max(progressAssemblyBatch.Value, 55))
        ElseIf message.StartsWith("[VIEW][BASE][TRY]", StringComparison.OrdinalIgnoreCase) OrElse
               message.StartsWith("[VIEW][FOLD][ENTER]", StringComparison.OrdinalIgnoreCase) Then
            SetAssemblyBatchStatus("Insertando vistas", Math.Max(progressAssemblyBatch.Value, 65))
        ElseIf message.StartsWith("[PARTSLIST][ENTER]", StringComparison.OrdinalIgnoreCase) Then
            SetAssemblyBatchStatus("Insertando Part List / zonas", Math.Max(progressAssemblyBatch.Value, 75))
        ElseIf message.StartsWith("[VIEWLAYOUT][ENTER] Optimize layout in free template area", StringComparison.OrdinalIgnoreCase) Then
            SetAssemblyBatchStatus("Optimizando layout", Math.Max(progressAssemblyBatch.Value, 85))
        ElseIf message.StartsWith("[DFT][SAVE][TRY]", StringComparison.OrdinalIgnoreCase) Then
            SetAssemblyBatchStatus("Guardando DFT", Math.Max(progressAssemblyBatch.Value, 92))
        End If
    End Sub

    Private Sub InitializeMetadataTabVisual()
        If txtMetadataDftPath IsNot Nothing Then Return

        Dim rootLayout As New TableLayoutPanel() With {
            .Dock = DockStyle.Fill,
            .ColumnCount = 1,
            .RowCount = 4,
            .Padding = New Padding(12)
        }
        rootLayout.RowStyles.Add(New RowStyle(SizeType.Absolute, 82.0F))
        rootLayout.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))
        rootLayout.RowStyles.Add(New RowStyle(SizeType.Absolute, 44.0F))
        rootLayout.RowStyles.Add(New RowStyle(SizeType.Absolute, 130.0F))

        Dim topLayout As New TableLayoutPanel() With {
            .Dock = DockStyle.Fill,
            .ColumnCount = 7,
            .RowCount = 2
        }
        topLayout.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 120.0F))
        topLayout.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
        topLayout.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 140.0F))
        topLayout.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 160.0F))
        topLayout.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 140.0F))
        topLayout.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 170.0F))
        topLayout.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 210.0F))
        topLayout.RowStyles.Add(New RowStyle(SizeType.Absolute, 30.0F))
        topLayout.RowStyles.Add(New RowStyle(SizeType.Absolute, 42.0F))

        txtMetadataDftPath = New TextBox() With {
            .Dock = DockStyle.Fill,
            .ReadOnly = True,
            .BackColor = SystemColors.ControlLightLight
        }
        btnMetadataReadCurrentModel = New Button() With {.Text = "Cargar todo modelo", .Dock = DockStyle.Fill}
        btnMetadataReadModelData = New Button() With {.Text = "Rellenar datos modelo", .Dock = DockStyle.Fill}
        btnMetadataFillEmpty = New Button() With {.Text = "Rellenar vacios", .Dock = DockStyle.Fill}
        btnMetadataChooseDft = New Button() With {.Text = "Elegir DFT y cargar...", .Dock = DockStyle.Fill}
        btnMetadataApply = New Button() With {.Text = "Aplicar cajetin + PART_LIST al DFT", .Dock = DockStyle.Fill}

        topLayout.Controls.Add(New Label() With {.Text = "DFT cargado", .AutoSize = True, .Anchor = AnchorStyles.Left}, 0, 0)
        topLayout.Controls.Add(txtMetadataDftPath, 1, 0)
        topLayout.Controls.Add(btnMetadataReadCurrentModel, 2, 0)
        topLayout.Controls.Add(btnMetadataReadModelData, 3, 0)
        topLayout.Controls.Add(btnMetadataFillEmpty, 4, 0)
        topLayout.Controls.Add(btnMetadataChooseDft, 5, 0)
        topLayout.Controls.Add(btnMetadataApply, 6, 0)
        topLayout.Controls.Add(New Label() With {
            .Text = "El modelo actual se toma de la pestana de DFT individual, del DFT cargado o del ASM activo.",
            .Dock = DockStyle.Fill,
            .ForeColor = Color.FromArgb(90, 90, 90),
            .TextAlign = ContentAlignment.TopLeft
        }, 1, 1)
        topLayout.SetColumnSpan(topLayout.GetControlFromPosition(1, 1), 6)

        lblMetadataClienteSource = CreateMetadataSourceLabel()
        lblMetadataProyectoSource = CreateMetadataSourceLabel()
        lblMetadataPedidoSource = CreateMetadataSourceLabel()
        lblMetadataPlanoSource = CreateMetadataSourceLabel()
        lblMetadataTituloSource = CreateMetadataSourceLabel()
        lblMetadataRevisionSource = CreateMetadataSourceLabel()
        lblMetadataAutorSource = CreateMetadataSourceLabel()
        lblMetadataFechaSource = CreateMetadataSourceLabel()
        lblMetadataNumeroSource = CreateMetadataSourceLabel()
        lblMetadataCantidadSource = CreateMetadataSourceLabel()
        lblMetadataNombreArchivoSource = CreateMetadataSourceLabel()
        lblMetadataDenominacionSource = CreateMetadataSourceLabel()
        lblMetadataMaterialSource = CreateMetadataSourceLabel()
        lblMetadataEspesorSource = CreateMetadataSourceLabel()
        lblMetadataLhdSource = CreateMetadataSourceLabel()
        lblMetadataHSource = CreateMetadataSourceLabel()
        lblMetadataDSource = CreateMetadataSourceLabel()
        lblMetadataPesoSource = CreateMetadataSourceLabel()

        txtMetadataCliente = CreateMetadataTextBox(lblMetadataClienteSource)
        txtMetadataProyecto = CreateMetadataTextBox(lblMetadataProyectoSource)
        txtMetadataPedido = CreateMetadataTextBox(lblMetadataPedidoSource)
        txtMetadataPlano = CreateMetadataTextBox(lblMetadataPlanoSource)
        txtMetadataTitulo = CreateMetadataTextBox(lblMetadataTituloSource)
        txtMetadataRevision = CreateMetadataTextBox(lblMetadataRevisionSource)
        txtMetadataAutor = CreateMetadataTextBox(lblMetadataAutorSource)
        dtpMetadataFecha = CreateMetadataDatePicker(lblMetadataFechaSource)

        txtMetadataNumero = CreateMetadataTextBox(lblMetadataNumeroSource)
        txtMetadataCantidad = CreateMetadataTextBox(lblMetadataCantidadSource)
        txtMetadataNombreArchivo = CreateMetadataTextBox(lblMetadataNombreArchivoSource)
        txtMetadataDenominacion = CreateMetadataTextBox(lblMetadataDenominacionSource)
        txtMetadataMaterial = CreateMetadataTextBox(lblMetadataMaterialSource)
        txtMetadataEspesor = CreateMetadataTextBox(lblMetadataEspesorSource)
        txtMetadataL = CreateMetadataTextBox(lblMetadataLhdSource)
        txtMetadataH = CreateMetadataTextBox(lblMetadataHSource)
        txtMetadataD = CreateMetadataTextBox(lblMetadataDSource)
        txtMetadataPeso = CreateMetadataTextBox(lblMetadataPesoSource)

        Dim titleFieldsLayout As New TableLayoutPanel() With {
            .Dock = DockStyle.Top,
            .ColumnCount = 1,
            .RowCount = 8,
            .Padding = New Padding(0, 4, 0, 0)
        }
        For index As Integer = 0 To 7
            titleFieldsLayout.RowStyles.Add(New RowStyle(SizeType.Absolute, 26.0F))
        Next
        titleFieldsLayout.Controls.Add(CreateMetadataFieldRow("Titulo", txtMetadataTitulo, lblMetadataTituloSource), 0, 0)
        titleFieldsLayout.Controls.Add(CreateMetadataFieldRow("Proyecto", txtMetadataProyecto, lblMetadataProyectoSource), 0, 1)
        titleFieldsLayout.Controls.Add(CreateMetadataFieldRow("Cliente", txtMetadataCliente, lblMetadataClienteSource), 0, 2)
        titleFieldsLayout.Controls.Add(CreateMetadataFieldRow("Plano", txtMetadataPlano, lblMetadataPlanoSource), 0, 3)
        titleFieldsLayout.Controls.Add(CreateMetadataFieldRow("Revision", txtMetadataRevision, lblMetadataRevisionSource), 0, 4)
        titleFieldsLayout.Controls.Add(CreateMetadataFieldRow("Autor", txtMetadataAutor, lblMetadataAutorSource), 0, 5)
        titleFieldsLayout.Controls.Add(CreateMetadataFieldRow("Pedido", txtMetadataPedido, lblMetadataPedidoSource), 0, 6)
        titleFieldsLayout.Controls.Add(CreateMetadataFieldRow("Fecha plano", dtpMetadataFecha, lblMetadataFechaSource), 0, 7)

        picMetadataTitleBlockPreview = New PictureBox() With {
            .Dock = DockStyle.Fill,
            .SizeMode = PictureBoxSizeMode.Zoom,
            .BackColor = Color.White,
            .BorderStyle = BorderStyle.FixedSingle
        }
        LoadMetadataPreviewImage(picMetadataTitleBlockPreview, ResolveMetadataAssetPath("titleblock_reference.jpg"), "Cajetin")
        AddHandler picMetadataTitleBlockPreview.Paint, AddressOf picMetadataTitleBlockPreview_Paint

        Dim separatorPanel As New Panel() With {
            .Dock = DockStyle.Fill,
            .BackColor = Color.FromArgb(230, 232, 236)
        }

        Dim partFieldsLayout As New TableLayoutPanel() With {
            .Dock = DockStyle.Top,
            .ColumnCount = 1,
            .RowCount = 10,
            .Padding = New Padding(0, 4, 0, 0)
        }
        For index As Integer = 0 To 9
            partFieldsLayout.RowStyles.Add(New RowStyle(SizeType.Absolute, 24.0F))
        Next
        partFieldsLayout.Controls.Add(CreateMetadataFieldRow("Nº", txtMetadataNumero, lblMetadataNumeroSource), 0, 0)
        partFieldsLayout.Controls.Add(CreateMetadataFieldRow("Cantidad", txtMetadataCantidad, lblMetadataCantidadSource), 0, 1)
        partFieldsLayout.Controls.Add(CreateMetadataFieldRow("Nombre archivo", txtMetadataNombreArchivo, lblMetadataNombreArchivoSource), 0, 2)
        partFieldsLayout.Controls.Add(CreateMetadataFieldRow("Denominacion", txtMetadataDenominacion, lblMetadataDenominacionSource), 0, 3)
        partFieldsLayout.Controls.Add(CreateMetadataFieldRow("Material", txtMetadataMaterial, lblMetadataMaterialSource), 0, 4)
        partFieldsLayout.Controls.Add(CreateMetadataFieldRow("Espesor", txtMetadataEspesor, lblMetadataEspesorSource), 0, 5)
        partFieldsLayout.Controls.Add(CreateMetadataFieldRow("L", txtMetadataL, lblMetadataLhdSource), 0, 6)
        partFieldsLayout.Controls.Add(CreateMetadataFieldRow("H", txtMetadataH, lblMetadataHSource), 0, 7)
        partFieldsLayout.Controls.Add(CreateMetadataFieldRow("D", txtMetadataD, lblMetadataDSource), 0, 8)
        partFieldsLayout.Controls.Add(CreateMetadataFieldRow("Peso", txtMetadataPeso, lblMetadataPesoSource), 0, 9)

        picMetadataPartListPreview = New PictureBox() With {
            .Dock = DockStyle.Fill,
            .SizeMode = PictureBoxSizeMode.Zoom,
            .BackColor = Color.White,
            .BorderStyle = BorderStyle.FixedSingle
        }
        LoadMetadataPreviewImage(picMetadataPartListPreview, ResolveMetadataAssetPath("partlist_reference.jpg"), "Part List")
        AddHandler picMetadataPartListPreview.Paint, AddressOf picMetadataPartListPreview_Paint

        Dim metadataProgressLayout As New TableLayoutPanel() With {
            .Dock = DockStyle.Fill,
            .ColumnCount = 1,
            .RowCount = 2
        }
        metadataProgressLayout.RowStyles.Add(New RowStyle(SizeType.Absolute, 18.0F))
        metadataProgressLayout.RowStyles.Add(New RowStyle(SizeType.Absolute, 22.0F))
        lblMetadataStatus = New Label() With {.Dock = DockStyle.Fill, .Text = "Preparado"}
        progressMetadata = New ProgressBar() With {.Dock = DockStyle.Fill, .Minimum = 0, .Maximum = 100}
        metadataProgressLayout.Controls.Add(lblMetadataStatus, 0, 0)
        metadataProgressLayout.Controls.Add(progressMetadata, 0, 1)

        Dim centerFieldsLayout As New TableLayoutPanel() With {
            .Dock = DockStyle.Fill,
            .ColumnCount = 2,
            .RowCount = 1,
            .Padding = New Padding(0),
            .Margin = New Padding(0)
        }
        centerFieldsLayout.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50.0F))
        centerFieldsLayout.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50.0F))
        centerFieldsLayout.Controls.Add(WrapMetadataSection("Campos del cajetin", titleFieldsLayout), 0, 0)
        centerFieldsLayout.Controls.Add(WrapMetadataSection("Campos del PART LIST", partFieldsLayout), 1, 0)

        Dim mainVerticalLayout As New TableLayoutPanel() With {
            .Dock = DockStyle.Fill,
            .ColumnCount = 1,
            .RowCount = 3,
            .AutoScroll = True,
            .Margin = New Padding(0)
        }
        mainVerticalLayout.RowStyles.Add(New RowStyle(SizeType.Percent, 24.0F))
        mainVerticalLayout.RowStyles.Add(New RowStyle(SizeType.Percent, 48.0F))
        mainVerticalLayout.RowStyles.Add(New RowStyle(SizeType.Percent, 28.0F))

        Dim topPartListSection As Control = WrapMetadataSection("Previsualizacion del PART LIST", picMetadataPartListPreview)
        Dim middleFieldsSection As Control = WrapMetadataSection("Campos de metadatos", centerFieldsLayout)
        Dim bottomTitleBlockSection As Control = WrapMetadataSection("Previsualizacion del cajetin", picMetadataTitleBlockPreview)

        mainVerticalLayout.Controls.Add(topPartListSection, 0, 0)
        mainVerticalLayout.Controls.Add(middleFieldsSection, 0, 1)
        mainVerticalLayout.Controls.Add(bottomTitleBlockSection, 0, 2)

        txtMetadataLog = New RichTextBox() With {
            .Dock = DockStyle.Fill,
            .ReadOnly = True,
            .ScrollBars = RichTextBoxScrollBars.Vertical
        }

        rootLayout.Controls.Add(topLayout, 0, 0)
        rootLayout.Controls.Add(mainVerticalLayout, 0, 1)
        rootLayout.Controls.Add(metadataProgressLayout, 0, 2)
        rootLayout.Controls.Add(txtMetadataLog, 0, 3)

        tabMetadata.Controls.Clear()
        tabMetadata.Controls.Add(rootLayout)

        AddHandler btnMetadataReadCurrentModel.Click, AddressOf btnMetadataReadCurrentModel_Click
        AddHandler btnMetadataReadModelData.Click, AddressOf btnMetadataReadModelData_Click
        AddHandler btnMetadataFillEmpty.Click, AddressOf btnMetadataFillEmpty_Click
        AddHandler btnMetadataChooseDft.Click, AddressOf btnMetadataChooseDft_Click
        AddHandler btnMetadataApply.Click, AddressOf btnMetadataApply_Click

        ClearMetadataUi()
        RefreshMetadataPreviews()
    End Sub

    Private Sub InitializeMetadataTabCompact()
        If txtMetadataDftPath IsNot Nothing Then Return

        Dim rootLayout As New TableLayoutPanel() With {
            .Dock = DockStyle.Fill,
            .ColumnCount = 1,
            .RowCount = 4,
            .Padding = New Padding(12)
        }
        rootLayout.RowStyles.Add(New RowStyle(SizeType.Absolute, 84.0F))
        rootLayout.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))
        rootLayout.RowStyles.Add(New RowStyle(SizeType.Absolute, 44.0F))
        rootLayout.RowStyles.Add(New RowStyle(SizeType.Absolute, 130.0F))

        Dim topLayout As New TableLayoutPanel() With {
            .Dock = DockStyle.Fill,
            .ColumnCount = 6,
            .RowCount = 2
        }
        topLayout.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 120.0F))
        topLayout.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
        topLayout.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 150.0F))
        topLayout.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 165.0F))
        topLayout.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 145.0F))
        topLayout.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 170.0F))
        topLayout.RowStyles.Add(New RowStyle(SizeType.Absolute, 30.0F))
        topLayout.RowStyles.Add(New RowStyle(SizeType.Absolute, 42.0F))

        txtMetadataDftPath = New TextBox() With {
            .Dock = DockStyle.Fill,
            .ReadOnly = True,
            .BackColor = SystemColors.ControlLightLight
        }
        btnMetadataReadCurrentModel = New Button() With {.Text = "Cargar todo modelo", .Dock = DockStyle.Fill}
        btnMetadataReadModelData = New Button() With {.Text = "Rellenar datos modelo", .Dock = DockStyle.Fill}
        btnMetadataFillEmpty = New Button() With {.Text = "Rellenar vacios", .Dock = DockStyle.Fill}
        btnMetadataChooseDft = New Button() With {.Text = "Elegir DFT y cargar...", .Dock = DockStyle.Fill}
        btnMetadataApply = New Button() With {.Text = "Aplicar cajetin + PART_LIST al DFT", .Dock = DockStyle.Fill}

        Dim sourceHint As New Label() With {
            .Dock = DockStyle.Fill,
            .Text = "El modelo actual se toma de la pestana de DFT individual, del DFT cargado o del ASM activo.",
            .ForeColor = Color.FromArgb(90, 90, 90),
            .TextAlign = ContentAlignment.TopLeft
        }

        topLayout.Controls.Add(New Label() With {.Text = "DFT cargado", .AutoSize = True, .Anchor = AnchorStyles.Left}, 0, 0)
        topLayout.Controls.Add(txtMetadataDftPath, 1, 0)
        topLayout.Controls.Add(btnMetadataReadCurrentModel, 2, 0)
        topLayout.Controls.Add(btnMetadataReadModelData, 3, 0)
        topLayout.Controls.Add(btnMetadataFillEmpty, 4, 0)
        topLayout.Controls.Add(btnMetadataChooseDft, 5, 0)
        topLayout.Controls.Add(sourceHint, 1, 1)
        topLayout.SetColumnSpan(sourceHint, 5)

        lblMetadataClienteSource = CreateMetadataSourceLabel()
        lblMetadataProyectoSource = CreateMetadataSourceLabel()
        lblMetadataPedidoSource = CreateMetadataSourceLabel()
        lblMetadataPlanoSource = CreateMetadataSourceLabel()
        lblMetadataTituloSource = CreateMetadataSourceLabel()
        lblMetadataRevisionSource = CreateMetadataSourceLabel()
        lblMetadataAutorSource = CreateMetadataSourceLabel()
        lblMetadataFechaSource = CreateMetadataSourceLabel()
        lblMetadataNumeroSource = CreateMetadataSourceLabel()
        lblMetadataCantidadSource = CreateMetadataSourceLabel()
        lblMetadataNombreArchivoSource = CreateMetadataSourceLabel()
        lblMetadataMaterialSource = CreateMetadataSourceLabel()
        lblMetadataEspesorSource = CreateMetadataSourceLabel()
        lblMetadataLhdSource = CreateMetadataSourceLabel()
        lblMetadataHSource = CreateMetadataSourceLabel()
        lblMetadataDSource = CreateMetadataSourceLabel()
        lblMetadataPesoSource = CreateMetadataSourceLabel()

        txtMetadataCliente = CreateMetadataTextBox(lblMetadataClienteSource)
        txtMetadataProyecto = CreateMetadataTextBox(lblMetadataProyectoSource)
        txtMetadataPedido = CreateMetadataTextBox(lblMetadataPedidoSource)
        txtMetadataPlano = CreateMetadataTextBox(lblMetadataPlanoSource)
        txtMetadataTitulo = CreateMetadataTextBox(lblMetadataTituloSource)
        txtMetadataRevision = CreateMetadataTextBox(lblMetadataRevisionSource)
        txtMetadataAutor = CreateMetadataTextBox(lblMetadataAutorSource)
        dtpMetadataFecha = CreateMetadataDatePicker(lblMetadataFechaSource)

        txtMetadataNumero = CreateMetadataTextBox(lblMetadataNumeroSource)
        txtMetadataCantidad = CreateMetadataTextBox(lblMetadataCantidadSource)
        txtMetadataNombreArchivo = CreateMetadataTextBox(lblMetadataNombreArchivoSource)
        txtMetadataMaterial = CreateMetadataTextBox(lblMetadataMaterialSource)
        txtMetadataEspesor = CreateMetadataTextBox(lblMetadataEspesorSource)
        txtMetadataL = CreateMetadataTextBox(lblMetadataLhdSource)
        txtMetadataH = CreateMetadataTextBox(lblMetadataHSource)
        txtMetadataD = CreateMetadataTextBox(lblMetadataDSource)
        txtMetadataPeso = CreateMetadataTextBox(lblMetadataPesoSource)

        Dim mainLayout As New TableLayoutPanel() With {
            .Dock = DockStyle.Fill,
            .ColumnCount = 2
        }
        mainLayout.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 63.0F))
        mainLayout.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 37.0F))

        Dim grpTitleBlock As New GroupBox() With {.Dock = DockStyle.Fill, .Text = "Datos del plano (CAJETIN)"}
        Dim grpPartList As New GroupBox() With {.Dock = DockStyle.Fill, .Text = "Datos de pieza (PART LIST)"}

        Dim titleGroupLayout As New TableLayoutPanel() With {
            .Dock = DockStyle.Fill,
            .ColumnCount = 2,
            .Padding = New Padding(8)
        }
        titleGroupLayout.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 360.0F))
        titleGroupLayout.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))

        Dim partGroupLayout As New TableLayoutPanel() With {
            .Dock = DockStyle.Fill,
            .ColumnCount = 2,
            .Padding = New Padding(8)
        }
        partGroupLayout.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 250.0F))
        partGroupLayout.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))

        Dim titleFieldsLayout As New TableLayoutPanel() With {
            .Dock = DockStyle.Top,
            .ColumnCount = 1,
            .RowCount = 8,
            .AutoSize = True
        }
        For index As Integer = 0 To 7
            titleFieldsLayout.RowStyles.Add(New RowStyle(SizeType.Absolute, 32.0F))
        Next

        Dim partFieldsLayout As New TableLayoutPanel() With {
            .Dock = DockStyle.Top,
            .ColumnCount = 1,
            .RowCount = 9,
            .AutoSize = True
        }
        For index As Integer = 0 To 8
            partFieldsLayout.RowStyles.Add(New RowStyle(SizeType.Absolute, 32.0F))
        Next

        titleFieldsLayout.Controls.Add(CreateMetadataFieldRow("Titulo", txtMetadataTitulo, lblMetadataTituloSource), 0, 0)
        titleFieldsLayout.Controls.Add(CreateMetadataFieldRow("Proyecto", txtMetadataProyecto, lblMetadataProyectoSource), 0, 1)
        titleFieldsLayout.Controls.Add(CreateMetadataFieldRow("Cliente", txtMetadataCliente, lblMetadataClienteSource), 0, 2)
        titleFieldsLayout.Controls.Add(CreateMetadataFieldRow("Plano", txtMetadataPlano, lblMetadataPlanoSource), 0, 3)
        titleFieldsLayout.Controls.Add(CreateMetadataFieldRow("Revision", txtMetadataRevision, lblMetadataRevisionSource), 0, 4)
        titleFieldsLayout.Controls.Add(CreateMetadataFieldRow("Autor", txtMetadataAutor, lblMetadataAutorSource), 0, 5)
        titleFieldsLayout.Controls.Add(CreateMetadataFieldRow("Pedido", txtMetadataPedido, lblMetadataPedidoSource), 0, 6)
        titleFieldsLayout.Controls.Add(CreateMetadataFieldRow("Fecha plano", dtpMetadataFecha, lblMetadataFechaSource), 0, 7)

        partFieldsLayout.Controls.Add(CreateMetadataFieldRow("Nº", txtMetadataNumero, lblMetadataNumeroSource), 0, 0)
        partFieldsLayout.Controls.Add(CreateMetadataFieldRow("Cantidad", txtMetadataCantidad, lblMetadataCantidadSource), 0, 1)
        partFieldsLayout.Controls.Add(CreateMetadataFieldRow("Nombre archivo", txtMetadataNombreArchivo, lblMetadataNombreArchivoSource), 0, 2)
        partFieldsLayout.Controls.Add(CreateMetadataFieldRow("Material", txtMetadataMaterial, lblMetadataMaterialSource), 0, 3)
        partFieldsLayout.Controls.Add(CreateMetadataFieldRow("Espesor", txtMetadataEspesor, lblMetadataEspesorSource), 0, 4)
        partFieldsLayout.Controls.Add(CreateMetadataFieldRow("L", txtMetadataL, lblMetadataLhdSource), 0, 5)
        partFieldsLayout.Controls.Add(CreateMetadataFieldRow("H", txtMetadataH, lblMetadataHSource), 0, 6)
        partFieldsLayout.Controls.Add(CreateMetadataFieldRow("D", txtMetadataD, lblMetadataDSource), 0, 7)
        partFieldsLayout.Controls.Add(CreateMetadataFieldRow("Peso", txtMetadataPeso, lblMetadataPesoSource), 0, 8)

        titleGroupLayout.Controls.Add(CreateMetadataReferencePanel(
            "Referencia visual del cajetin",
            ResolveMetadataAssetPath("titleblock_reference.jpg"),
            "Pon aqui el JPG/PNG del cajetin en Assets\\Metadata\\titleblock_reference.jpg"), 0, 0)
        titleGroupLayout.Controls.Add(titleFieldsLayout, 1, 0)

        partGroupLayout.Controls.Add(CreateMetadataReferencePanel(
            "Referencia visual del PART LIST",
            ResolveMetadataAssetPath("partlist_reference.jpg"),
            "Pon aqui el JPG/PNG del part list en Assets\\Metadata\\partlist_reference.jpg"), 0, 0)
        partGroupLayout.Controls.Add(partFieldsLayout, 1, 0)

        grpTitleBlock.Controls.Add(titleGroupLayout)
        grpPartList.Controls.Add(partGroupLayout)
        mainLayout.Controls.Add(grpTitleBlock, 0, 0)
        mainLayout.Controls.Add(grpPartList, 1, 0)

        Dim actionsPanel As New FlowLayoutPanel() With {
            .Dock = DockStyle.Fill,
            .FlowDirection = FlowDirection.LeftToRight,
            .WrapContents = False
        }
        btnMetadataChooseDft.AutoSize = True
        btnMetadataApply.AutoSize = True
        btnMetadataChooseDft.Height = 32
        btnMetadataApply.Height = 32
        actionsPanel.Controls.Add(btnMetadataChooseDft)
        actionsPanel.Controls.Add(btnMetadataApply)

        txtMetadataLog = New RichTextBox() With {
            .Dock = DockStyle.Fill,
            .ReadOnly = True,
            .ScrollBars = RichTextBoxScrollBars.Vertical
        }

        rootLayout.Controls.Add(topLayout, 0, 0)
        rootLayout.Controls.Add(mainLayout, 0, 1)
        rootLayout.Controls.Add(actionsPanel, 0, 2)
        rootLayout.Controls.Add(txtMetadataLog, 0, 3)

        tabMetadata.Controls.Clear()
        tabMetadata.Controls.Add(rootLayout)

        AddHandler btnMetadataReadCurrentModel.Click, AddressOf btnMetadataReadCurrentModel_Click
        AddHandler btnMetadataReadModelData.Click, AddressOf btnMetadataReadModelData_Click
        AddHandler btnMetadataFillEmpty.Click, AddressOf btnMetadataFillEmpty_Click
        AddHandler btnMetadataChooseDft.Click, AddressOf btnMetadataChooseDft_Click
        AddHandler btnMetadataApply.Click, AddressOf btnMetadataApply_Click

        ClearMetadataUi()
    End Sub

    Private Sub InitializeMetadataTab()
        If txtMetadataDftPath IsNot Nothing Then Return

        Dim rootLayout As New TableLayoutPanel() With {
            .Dock = DockStyle.Fill,
            .ColumnCount = 1,
            .RowCount = 4,
            .Padding = New Padding(12)
        }
        rootLayout.RowStyles.Add(New RowStyle(SizeType.Absolute, 74.0F))
        rootLayout.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))
        rootLayout.RowStyles.Add(New RowStyle(SizeType.Absolute, 46.0F))
        rootLayout.RowStyles.Add(New RowStyle(SizeType.Absolute, 170.0F))

        Dim topLayout As New TableLayoutPanel() With {
            .Dock = DockStyle.Fill,
            .ColumnCount = 5,
            .RowCount = 2
        }
        topLayout.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 120.0F))
        topLayout.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
        topLayout.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 150.0F))
        topLayout.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 150.0F))
        topLayout.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 170.0F))
        topLayout.RowStyles.Add(New RowStyle(SizeType.Absolute, 30.0F))
        topLayout.RowStyles.Add(New RowStyle(SizeType.Absolute, 30.0F))

        txtMetadataDftPath = New TextBox() With {
            .Dock = DockStyle.Fill,
            .ReadOnly = True,
            .BackColor = SystemColors.ControlLightLight
        }
        btnMetadataReadCurrentModel = New Button() With {.Text = "Leer modelo actual", .Dock = DockStyle.Fill}
        btnMetadataFillEmpty = New Button() With {.Text = "Rellenar vacios", .Dock = DockStyle.Fill}
        btnMetadataChooseDft = New Button() With {.Text = "Elegir DFT y cargar...", .Dock = DockStyle.Fill}
        btnMetadataApply = New Button() With {.Text = "Aplicar cajetin + PART_LIST al DFT", .Dock = DockStyle.Fill}

        Dim sourceHint As New Label() With {
            .Dock = DockStyle.Fill,
            .Text = "El modelo actual se toma de la pestana de DFT individual o del ASM activo.",
            .ForeColor = Color.FromArgb(90, 90, 90),
            .TextAlign = ContentAlignment.MiddleLeft
        }

        topLayout.Controls.Add(New Label() With {.Text = "DFT cargado", .AutoSize = True, .Anchor = AnchorStyles.Left}, 0, 0)
        topLayout.Controls.Add(txtMetadataDftPath, 1, 0)
        topLayout.Controls.Add(btnMetadataReadCurrentModel, 2, 0)
        topLayout.Controls.Add(btnMetadataFillEmpty, 3, 0)
        topLayout.Controls.Add(New Label() With {
            .Text = "Carga manual desde el boton inferior",
            .Dock = DockStyle.Fill,
            .ForeColor = Color.FromArgb(90, 90, 90),
            .TextAlign = ContentAlignment.MiddleLeft
        }, 4, 0)
        topLayout.Controls.Add(sourceHint, 1, 1)
        topLayout.SetColumnSpan(sourceHint, 4)

        Dim split As New SplitContainer() With {
            .Dock = DockStyle.Fill,
            .Orientation = Orientation.Vertical,
            .SplitterDistance = Math.Max(520, tabMetadata.Width \ 2)
        }

        Dim grpTitleBlock As New GroupBox() With {
            .Dock = DockStyle.Fill,
            .Text = "Datos del plano (CAJETIN)"
        }
        Dim grpPartList As New GroupBox() With {
            .Dock = DockStyle.Fill,
            .Text = "Datos de pieza (PART LIST)"
        }

        Dim titleLayout As New TableLayoutPanel() With {
            .Dock = DockStyle.Fill,
            .ColumnCount = 1,
            .RowCount = 8,
            .Padding = New Padding(8)
        }
        For index As Integer = 0 To 7
            titleLayout.RowStyles.Add(New RowStyle(SizeType.Absolute, 34.0F))
        Next

        Dim partLayout As New TableLayoutPanel() With {
            .Dock = DockStyle.Fill,
            .ColumnCount = 1,
            .RowCount = 9,
            .Padding = New Padding(8)
        }
        For index As Integer = 0 To 8
            partLayout.RowStyles.Add(New RowStyle(SizeType.Absolute, 34.0F))
        Next

        lblMetadataClienteSource = CreateMetadataSourceLabel()
        lblMetadataProyectoSource = CreateMetadataSourceLabel()
        lblMetadataPedidoSource = CreateMetadataSourceLabel()
        lblMetadataPlanoSource = CreateMetadataSourceLabel()
        lblMetadataTituloSource = CreateMetadataSourceLabel()
        lblMetadataRevisionSource = CreateMetadataSourceLabel()
        lblMetadataAutorSource = CreateMetadataSourceLabel()
        lblMetadataFechaSource = CreateMetadataSourceLabel()
        lblMetadataNumeroSource = CreateMetadataSourceLabel()
        lblMetadataCantidadSource = CreateMetadataSourceLabel()
        lblMetadataNombreArchivoSource = CreateMetadataSourceLabel()
        lblMetadataMaterialSource = CreateMetadataSourceLabel()
        lblMetadataEspesorSource = CreateMetadataSourceLabel()
        lblMetadataLhdSource = CreateMetadataSourceLabel()
        lblMetadataHSource = CreateMetadataSourceLabel()
        lblMetadataDSource = CreateMetadataSourceLabel()
        lblMetadataPesoSource = CreateMetadataSourceLabel()

        txtMetadataCliente = CreateMetadataTextBox(lblMetadataClienteSource)
        txtMetadataProyecto = CreateMetadataTextBox(lblMetadataProyectoSource)
        txtMetadataPedido = CreateMetadataTextBox(lblMetadataPedidoSource)
        txtMetadataPlano = CreateMetadataTextBox(lblMetadataPlanoSource)
        txtMetadataTitulo = CreateMetadataTextBox(lblMetadataTituloSource)
        txtMetadataRevision = CreateMetadataTextBox(lblMetadataRevisionSource)
        txtMetadataAutor = CreateMetadataTextBox(lblMetadataAutorSource)
        dtpMetadataFecha = CreateMetadataDatePicker(lblMetadataFechaSource)

        txtMetadataNumero = CreateMetadataTextBox(lblMetadataNumeroSource)
        txtMetadataCantidad = CreateMetadataTextBox(lblMetadataCantidadSource)
        txtMetadataNombreArchivo = CreateMetadataTextBox(lblMetadataNombreArchivoSource)
        txtMetadataMaterial = CreateMetadataTextBox(lblMetadataMaterialSource)
        txtMetadataEspesor = CreateMetadataTextBox(lblMetadataEspesorSource)
        txtMetadataL = CreateMetadataTextBox(lblMetadataLhdSource)
        txtMetadataH = CreateMetadataTextBox(lblMetadataHSource)
        txtMetadataD = CreateMetadataTextBox(lblMetadataDSource)
        txtMetadataPeso = CreateMetadataTextBox(lblMetadataPesoSource)

        titleLayout.Controls.Add(CreateMetadataFieldRow("Titulo", txtMetadataTitulo, lblMetadataTituloSource), 0, 0)
        titleLayout.Controls.Add(CreateMetadataFieldRow("Proyecto", txtMetadataProyecto, lblMetadataProyectoSource), 0, 1)
        titleLayout.Controls.Add(CreateMetadataFieldRow("Cliente", txtMetadataCliente, lblMetadataClienteSource), 0, 2)
        titleLayout.Controls.Add(CreateMetadataFieldRow("Plano", txtMetadataPlano, lblMetadataPlanoSource), 0, 3)
        titleLayout.Controls.Add(CreateMetadataFieldRow("Revision", txtMetadataRevision, lblMetadataRevisionSource), 0, 4)
        titleLayout.Controls.Add(CreateMetadataFieldRow("Autor", txtMetadataAutor, lblMetadataAutorSource), 0, 5)
        titleLayout.Controls.Add(CreateMetadataFieldRow("Pedido", txtMetadataPedido, lblMetadataPedidoSource), 0, 6)
        titleLayout.Controls.Add(CreateMetadataFieldRow("Fecha plano", dtpMetadataFecha, lblMetadataFechaSource), 0, 7)

        partLayout.Controls.Add(CreateMetadataFieldRow("Nº", txtMetadataNumero, lblMetadataNumeroSource), 0, 0)
        partLayout.Controls.Add(CreateMetadataFieldRow("Cantidad", txtMetadataCantidad, lblMetadataCantidadSource), 0, 1)
        partLayout.Controls.Add(CreateMetadataFieldRow("Nombre archivo", txtMetadataNombreArchivo, lblMetadataNombreArchivoSource), 0, 2)
        partLayout.Controls.Add(CreateMetadataFieldRow("Material", txtMetadataMaterial, lblMetadataMaterialSource), 0, 3)
        partLayout.Controls.Add(CreateMetadataFieldRow("Espesor", txtMetadataEspesor, lblMetadataEspesorSource), 0, 4)
        partLayout.Controls.Add(CreateMetadataFieldRow("L", txtMetadataL, lblMetadataLhdSource), 0, 5)
        partLayout.Controls.Add(CreateMetadataFieldRow("H", txtMetadataH, lblMetadataHSource), 0, 6)
        partLayout.Controls.Add(CreateMetadataFieldRow("D", txtMetadataD, lblMetadataDSource), 0, 7)
        partLayout.Controls.Add(CreateMetadataFieldRow("Peso", txtMetadataPeso, lblMetadataPesoSource), 0, 8)

        grpTitleBlock.Controls.Add(titleLayout)
        grpPartList.Controls.Add(partLayout)
        split.Panel1.Controls.Add(grpTitleBlock)
        split.Panel2.Controls.Add(grpPartList)

        Dim actionsPanel As New FlowLayoutPanel() With {
            .Dock = DockStyle.Fill,
            .FlowDirection = FlowDirection.LeftToRight,
            .WrapContents = False
        }
        btnMetadataChooseDft.AutoSize = True
        btnMetadataApply.AutoSize = True
        btnMetadataChooseDft.Height = 32
        btnMetadataApply.Height = 32
        actionsPanel.Controls.Add(btnMetadataChooseDft)
        actionsPanel.Controls.Add(btnMetadataApply)

        txtMetadataLog = New RichTextBox() With {
            .Dock = DockStyle.Fill,
            .ReadOnly = True,
            .ScrollBars = RichTextBoxScrollBars.Vertical
        }

        rootLayout.Controls.Add(topLayout, 0, 0)
        rootLayout.Controls.Add(split, 0, 1)
        rootLayout.Controls.Add(actionsPanel, 0, 2)
        rootLayout.Controls.Add(txtMetadataLog, 0, 3)

        tabMetadata.Controls.Clear()
        tabMetadata.Controls.Add(rootLayout)

        AddHandler btnMetadataReadCurrentModel.Click, AddressOf btnMetadataReadCurrentModel_Click
        AddHandler btnMetadataFillEmpty.Click, AddressOf btnMetadataFillEmpty_Click
        AddHandler btnMetadataChooseDft.Click, AddressOf btnMetadataChooseDft_Click
        AddHandler btnMetadataApply.Click, AddressOf btnMetadataApply_Click

        ClearMetadataUi()
    End Sub

    Private Function CreateMetadataFieldRow(caption As String, editor As Control, sourceLabel As Label) As Control
        Dim layout As New TableLayoutPanel() With {
            .Dock = DockStyle.Fill,
            .ColumnCount = 3,
            .Margin = New Padding(0)
        }
        layout.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 120.0F))
        layout.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
        layout.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 120.0F))

        Dim captionLabel As New Label() With {
            .Text = caption,
            .AutoSize = True,
            .Anchor = AnchorStyles.Left,
            .Margin = New Padding(0, 7, 6, 0)
        }

        editor.Dock = DockStyle.Fill
        sourceLabel.Dock = DockStyle.Fill
        sourceLabel.TextAlign = ContentAlignment.MiddleLeft

        layout.Controls.Add(captionLabel, 0, 0)
        layout.Controls.Add(editor, 1, 0)
        layout.Controls.Add(sourceLabel, 2, 0)

        Return layout
    End Function

    Private Function WrapMetadataSection(title As String, content As Control) As Control
        Dim group As New GroupBox() With {
            .Dock = DockStyle.Fill,
            .Text = title
        }
        content.Dock = DockStyle.Fill
        group.Controls.Add(content)
        Return group
    End Function

    Private Sub LoadMetadataPreviewImage(pictureBox As PictureBox, imagePath As String, placeholderKind As String)
        If pictureBox Is Nothing Then Return
        LoadWelcomeImageOrPlaceholder(pictureBox, imagePath, "Pon aqui la imagen de " & placeholderKind & " en " & imagePath)
    End Sub

    Private Sub RefreshMetadataPreviews()
        If picMetadataTitleBlockPreview IsNot Nothing Then picMetadataTitleBlockPreview.Invalidate()
        If picMetadataPartListPreview IsNot Nothing Then picMetadataPartListPreview.Invalidate()
    End Sub

    Private Sub picMetadataTitleBlockPreview_Paint(sender As Object, e As PaintEventArgs)
        Dim pictureBox As PictureBox = TryCast(sender, PictureBox)
        If pictureBox Is Nothing OrElse pictureBox.Image Is Nothing Then Return

        Dim imageRect As RectangleF = GetZoomImageRectangle(pictureBox)
        If imageRect.Width <= 0 OrElse imageRect.Height <= 0 Then Return

        Dim scaleX As Single = imageRect.Width / pictureBox.Image.Width
        Dim scaleY As Single = imageRect.Height / pictureBox.Image.Height

        DrawPreviewText(e.Graphics, imageRect, scaleX, scaleY, 84, 3, 92, 26, txtMetadataAutor.Text, 18.0F, Color.FromArgb(58, 139, 150))
        DrawPreviewText(e.Graphics, imageRect, scaleX, scaleY, 83, 34, 94, 28, dtpMetadataFecha.Value.ToString("dd.MM.yyyy"), 18.0F, Color.FromArgb(58, 139, 150))
        DrawPreviewText(e.Graphics, imageRect, scaleX, scaleY, 6, 61, 405, 33, txtMetadataProyecto.Text, 25.0F, Color.FromArgb(0, 0, 0))
        DrawPreviewText(e.Graphics, imageRect, scaleX, scaleY, 7, 108, 404, 36, txtMetadataTitulo.Text, 25.0F, Color.FromArgb(58, 139, 150))
        DrawPreviewText(e.Graphics, imageRect, scaleX, scaleY, 548, 2, 296, 24, txtMetadataCliente.Text, 17.0F, Color.FromArgb(0, 0, 0))
        DrawPreviewText(e.Graphics, imageRect, scaleX, scaleY, 548, 31, 242, 28, txtMetadataPedido.Text, 19.0F, Color.FromArgb(0, 0, 0))
        DrawPreviewText(e.Graphics, imageRect, scaleX, scaleY, 673, 61, 177, 22, txtMetadataPeso.Text, 16.0F, Color.FromArgb(58, 139, 150))
        DrawPreviewText(e.Graphics, imageRect, scaleX, scaleY, 669, 125, 145, 22, txtMetadataPlano.Text, 16.0F, Color.FromArgb(0, 0, 0))
        DrawPreviewText(e.Graphics, imageRect, scaleX, scaleY, 900, 95, 42, 23, txtMetadataRevision.Text, 12.0F, Color.FromArgb(58, 139, 150))
    End Sub

    Private Sub picMetadataPartListPreview_Paint(sender As Object, e As PaintEventArgs)
        Dim pictureBox As PictureBox = TryCast(sender, PictureBox)
        If pictureBox Is Nothing OrElse pictureBox.Image Is Nothing Then Return

        Dim imageRect As RectangleF = GetZoomImageRectangle(pictureBox)
        If imageRect.Width <= 0 OrElse imageRect.Height <= 0 Then Return

        Dim scaleX As Single = imageRect.Width / pictureBox.Image.Width
        Dim scaleY As Single = imageRect.Height / pictureBox.Image.Height

        DrawPreviewText(e.Graphics, imageRect, scaleX, scaleY, 6, 37, 28, 24, txtMetadataNumero.Text, 14.0F, Color.Black)
        DrawPreviewText(e.Graphics, imageRect, scaleX, scaleY, 41, 37, 34, 24, txtMetadataCantidad.Text, 14.0F, Color.Black)
        DrawPreviewText(e.Graphics, imageRect, scaleX, scaleY, 84, 37, 228, 24, txtMetadataNombreArchivo.Text, 13.0F, Color.Black)
        DrawPreviewText(e.Graphics, imageRect, scaleX, scaleY, 320, 37, 315, 24, txtMetadataDenominacion.Text, 13.0F, Color.Black)
        DrawPreviewText(e.Graphics, imageRect, scaleX, scaleY, 644, 37, 383, 24, txtMetadataMaterial.Text, 13.0F, Color.Black)
        DrawPreviewText(e.Graphics, imageRect, scaleX, scaleY, 1034, 37, 67, 24, txtMetadataEspesor.Text, 13.0F, Color.Black)
        DrawPreviewText(e.Graphics, imageRect, scaleX, scaleY, 1106, 37, 77, 24, txtMetadataL.Text, 13.0F, Color.Black)
        DrawPreviewText(e.Graphics, imageRect, scaleX, scaleY, 1187, 37, 79, 24, txtMetadataH.Text, 13.0F, Color.Black)
        DrawPreviewText(e.Graphics, imageRect, scaleX, scaleY, 1267, 37, 79, 24, txtMetadataD.Text, 13.0F, Color.Black)
        DrawPreviewText(e.Graphics, imageRect, scaleX, scaleY, 1350, 37, 77, 24, txtMetadataPeso.Text, 13.0F, Color.Black)
    End Sub

    Private Function GetZoomImageRectangle(pictureBox As PictureBox) As RectangleF
        If pictureBox Is Nothing OrElse pictureBox.Image Is Nothing Then Return RectangleF.Empty

        Dim imageWidth As Single = pictureBox.Image.Width
        Dim imageHeight As Single = pictureBox.Image.Height
        Dim boxWidth As Single = pictureBox.ClientSize.Width
        Dim boxHeight As Single = pictureBox.ClientSize.Height
        If imageWidth <= 0 OrElse imageHeight <= 0 OrElse boxWidth <= 0 OrElse boxHeight <= 0 Then Return RectangleF.Empty

        Dim imageRatio As Single = imageWidth / imageHeight
        Dim boxRatio As Single = boxWidth / boxHeight

        Dim drawWidth As Single
        Dim drawHeight As Single
        If imageRatio > boxRatio Then
            drawWidth = boxWidth
            drawHeight = boxWidth / imageRatio
        Else
            drawHeight = boxHeight
            drawWidth = boxHeight * imageRatio
        End If

        Dim offsetX As Single = (boxWidth - drawWidth) / 2.0F
        Dim offsetY As Single = (boxHeight - drawHeight) / 2.0F
        Return New RectangleF(offsetX, offsetY, drawWidth, drawHeight)
    End Function

    Private Sub DrawPreviewText(g As Graphics,
                                imageRect As RectangleF,
                                scaleX As Single,
                                scaleY As Single,
                                x As Single,
                                y As Single,
                                width As Single,
                                height As Single,
                                text As String,
                                baseFontSize As Single,
                                foreColor As Color)
        If g Is Nothing OrElse String.IsNullOrWhiteSpace(text) Then Return

        Dim target As New RectangleF(
            imageRect.Left + x * scaleX,
            imageRect.Top + y * scaleY,
            Math.Max(2.0F, width * scaleX),
            Math.Max(2.0F, height * scaleY))

        Using font As New Font("Segoe UI", Math.Max(7.0F, baseFontSize * Math.Min(scaleX, scaleY)), FontStyle.Regular, GraphicsUnit.Pixel)
            Using brush As New SolidBrush(foreColor)
                Dim format As New StringFormat() With {
                    .Alignment = StringAlignment.Near,
                    .LineAlignment = StringAlignment.Center,
                    .Trimming = StringTrimming.EllipsisCharacter,
                    .FormatFlags = StringFormatFlags.NoWrap
                }
                g.DrawString(text, font, brush, target, format)
            End Using
        End Using
    End Sub

    Private Function CreateMetadataReferencePanel(title As String, imagePath As String, placeholderText As String) As Control
        Dim panel As New Panel() With {
            .Dock = DockStyle.Fill,
            .Padding = New Padding(0, 4, 8, 0)
        }

        Dim titleLabel As New Label() With {
            .Dock = DockStyle.Top,
            .Height = 20,
            .Text = title,
            .Font = New Font("Segoe UI", 9.0F, FontStyle.Bold),
            .ForeColor = Color.FromArgb(70, 70, 70)
        }

        Dim imageBox As New PictureBox() With {
            .Dock = DockStyle.Fill,
            .SizeMode = PictureBoxSizeMode.Zoom,
            .BackColor = Color.FromArgb(248, 249, 251),
            .BorderStyle = BorderStyle.FixedSingle
        }

        Dim hintLabel As New Label() With {
            .Dock = DockStyle.Bottom,
            .Height = 38,
            .Text = imagePath,
            .ForeColor = Color.FromArgb(110, 110, 110),
            .Font = New Font("Consolas", 8.5F, FontStyle.Regular)
        }

        LoadWelcomeImageOrPlaceholder(imageBox, imagePath, placeholderText)
        panel.Controls.Add(imageBox)
        panel.Controls.Add(hintLabel)
        panel.Controls.Add(titleLabel)

        Return panel
    End Function

    Private Function CreateMetadataTextBox(sourceLabel As Label) As TextBox
        Dim textBox As New TextBox()
        textBox.Tag = sourceLabel
        AddHandler textBox.TextChanged, AddressOf MetadataTextEdited
        Return textBox
    End Function

    Private Function CreateMetadataDatePicker(sourceLabel As Label) As DateTimePicker
        Dim picker As New DateTimePicker() With {
            .Format = DateTimePickerFormat.Custom,
            .CustomFormat = "dd/MM/yyyy"
        }
        picker.Tag = sourceLabel
        AddHandler picker.ValueChanged, AddressOf MetadataDateEdited
        Return picker
    End Function

    Private Function CreateMetadataSourceLabel() As Label
        Return New Label() With {
            .Text = "vacio",
            .AutoEllipsis = True,
            .ForeColor = Color.FromArgb(90, 90, 90)
        }
    End Function

    Private Sub MetadataTextEdited(sender As Object, e As EventArgs)
        If _loadingMetadataProgrammatically Then Return

        Dim editor As Control = TryCast(sender, Control)
        Dim sourceLabel As Label = TryCast(If(editor Is Nothing, Nothing, editor.Tag), Label)
        If sourceLabel IsNot Nothing Then
            sourceLabel.Text = "manual"
        End If
        RefreshMetadataPreviews()
    End Sub

    Private Sub MetadataDateEdited(sender As Object, e As EventArgs)
        If _loadingMetadataProgrammatically Then Return

        Dim picker As DateTimePicker = TryCast(sender, DateTimePicker)
        Dim sourceLabel As Label = TryCast(If(picker Is Nothing, Nothing, picker.Tag), Label)
        If sourceLabel IsNot Nothing Then
            sourceLabel.Text = "manual"
        End If
        RefreshMetadataPreviews()
    End Sub

    Private Sub ClearMetadataUi()
        _loadingMetadataProgrammatically = True
        Try
            txtMetadataDftPath.Text = String.Empty
            txtMetadataCliente.Text = String.Empty
            txtMetadataProyecto.Text = String.Empty
            txtMetadataPedido.Text = String.Empty
            txtMetadataPlano.Text = String.Empty
            txtMetadataTitulo.Text = String.Empty
            txtMetadataRevision.Text = String.Empty
            txtMetadataAutor.Text = String.Empty
            dtpMetadataFecha.Value = Date.Today
            txtMetadataNumero.Text = "1"
            txtMetadataCantidad.Text = "1"
            txtMetadataNombreArchivo.Text = String.Empty
            txtMetadataDenominacion.Text = String.Empty
            txtMetadataMaterial.Text = String.Empty
            txtMetadataEspesor.Text = String.Empty
            txtMetadataL.Text = String.Empty
            txtMetadataH.Text = String.Empty
            txtMetadataD.Text = String.Empty
            txtMetadataPeso.Text = String.Empty

            For Each labelControl In GetMetadataSourceLabels()
                labelControl.Text = "vacio"
            Next

            _loadedMetadataDftPath = String.Empty
            _loadedMetadataLinkedModelPath = String.Empty
        Finally
            _loadingMetadataProgrammatically = False
        End Try
        SetMetadataStatus("Preparado", 0, False)
        RefreshMetadataPreviews()
    End Sub

    Private Function GetMetadataSourceLabels() As IEnumerable(Of Label)
        Return New Label() {
            lblMetadataClienteSource,
            lblMetadataProyectoSource,
            lblMetadataPedidoSource,
            lblMetadataPlanoSource,
            lblMetadataTituloSource,
            lblMetadataRevisionSource,
            lblMetadataAutorSource,
            lblMetadataFechaSource,
            lblMetadataNumeroSource,
            lblMetadataCantidadSource,
            lblMetadataNombreArchivoSource,
            lblMetadataDenominacionSource,
            lblMetadataMaterialSource,
            lblMetadataEspesorSource,
            lblMetadataLhdSource,
            lblMetadataHSource,
            lblMetadataDSource,
            lblMetadataPesoSource
        }.Where(Function(item) item IsNot Nothing)
    End Function

    Private Sub ApplyMetadataToUi(data As DrawingMetadataInput)
        If data Is Nothing Then Return

        _loadingMetadataProgrammatically = True
        Try
            txtMetadataCliente.Text = If(data.Cliente, String.Empty)
            txtMetadataProyecto.Text = If(data.Proyecto, String.Empty)
            txtMetadataPedido.Text = If(data.Pedido, String.Empty)
            txtMetadataPlano.Text = If(data.Plano, String.Empty)
            txtMetadataTitulo.Text = If(data.Titulo, String.Empty)
            txtMetadataRevision.Text = If(data.Revision, String.Empty)
            txtMetadataAutor.Text = If(data.Autor, String.Empty)
            dtpMetadataFecha.Value = If(data.Fecha = Date.MinValue, Date.Today, data.Fecha)
            txtMetadataNumero.Text = If(String.IsNullOrWhiteSpace(data.Numero), "1", data.Numero)
            txtMetadataCantidad.Text = If(String.IsNullOrWhiteSpace(data.Cantidad), "1", data.Cantidad)
            txtMetadataNombreArchivo.Text = If(data.NombreArchivo, String.Empty)
            txtMetadataDenominacion.Text = If(data.Denominacion, String.Empty)
            txtMetadataMaterial.Text = If(data.Material, String.Empty)
            txtMetadataEspesor.Text = If(data.Espesor, String.Empty)
            txtMetadataL.Text = If(data.LargoL, String.Empty)
            txtMetadataH.Text = If(data.AltoH, String.Empty)
            txtMetadataD.Text = If(data.DatoD, String.Empty)
            txtMetadataPeso.Text = If(data.Peso, String.Empty)

            lblMetadataClienteSource.Text = NormalizeMetadataSource(data.ClienteSource)
            lblMetadataProyectoSource.Text = NormalizeMetadataSource(data.ProyectoSource)
            lblMetadataPedidoSource.Text = NormalizeMetadataSource(data.PedidoSource)
            lblMetadataPlanoSource.Text = NormalizeMetadataSource(data.PlanoSource)
            lblMetadataTituloSource.Text = NormalizeMetadataSource(data.TituloSource)
            lblMetadataRevisionSource.Text = NormalizeMetadataSource(data.RevisionSource)
            lblMetadataAutorSource.Text = NormalizeMetadataSource(data.AutorSource)
            lblMetadataFechaSource.Text = NormalizeMetadataSource(data.FechaSource)
            lblMetadataNumeroSource.Text = NormalizeMetadataSource(data.NumeroSource)
            lblMetadataCantidadSource.Text = NormalizeMetadataSource(data.CantidadSource)
            lblMetadataNombreArchivoSource.Text = NormalizeMetadataSource(data.NombreArchivoSource)
            lblMetadataDenominacionSource.Text = NormalizeMetadataSource(data.DenominacionSource)
            lblMetadataMaterialSource.Text = NormalizeMetadataSource(data.MaterialSource)
            lblMetadataEspesorSource.Text = NormalizeMetadataSource(data.EspesorSource)
            lblMetadataLhdSource.Text = NormalizeMetadataSource(data.LHDSource)
            lblMetadataHSource.Text = NormalizeMetadataSource(data.LHDSource)
            lblMetadataDSource.Text = NormalizeMetadataSource(data.LHDSource)
            lblMetadataPesoSource.Text = NormalizeMetadataSource(data.PesoSource)
        Finally
            _loadingMetadataProgrammatically = False
        End Try
        RefreshMetadataPreviews()
    End Sub

    Private Sub FillEmptyMetadataUiFields(data As DrawingMetadataInput)
        If data Is Nothing Then Return

        _loadingMetadataProgrammatically = True
        Try
            FillEmptyMetadataTextBox(txtMetadataCliente, data.Cliente, lblMetadataClienteSource, data.ClienteSource)
            FillEmptyMetadataTextBox(txtMetadataProyecto, data.Proyecto, lblMetadataProyectoSource, data.ProyectoSource)
            FillEmptyMetadataTextBox(txtMetadataPedido, data.Pedido, lblMetadataPedidoSource, data.PedidoSource)
            FillEmptyMetadataTextBox(txtMetadataPlano, data.Plano, lblMetadataPlanoSource, data.PlanoSource)
            FillEmptyMetadataTextBox(txtMetadataTitulo, data.Titulo, lblMetadataTituloSource, data.TituloSource)
            FillEmptyMetadataTextBox(txtMetadataRevision, data.Revision, lblMetadataRevisionSource, data.RevisionSource)
            FillEmptyMetadataTextBox(txtMetadataAutor, data.Autor, lblMetadataAutorSource, data.AutorSource)
            If String.IsNullOrWhiteSpace(lblMetadataFechaSource.Text) OrElse
               String.Equals(lblMetadataFechaSource.Text, "vacio", StringComparison.OrdinalIgnoreCase) OrElse
               dtpMetadataFecha.Value.Date = Date.Today.Date Then
                dtpMetadataFecha.Value = If(data.Fecha = Date.MinValue, Date.Today, data.Fecha)
                lblMetadataFechaSource.Text = NormalizeMetadataSource(data.FechaSource)
            End If

            FillEmptyMetadataTextBox(txtMetadataNumero, data.Numero, lblMetadataNumeroSource, data.NumeroSource)
            FillEmptyMetadataTextBox(txtMetadataCantidad, data.Cantidad, lblMetadataCantidadSource, data.CantidadSource)
            FillEmptyMetadataTextBox(txtMetadataNombreArchivo, data.NombreArchivo, lblMetadataNombreArchivoSource, data.NombreArchivoSource)
            FillEmptyMetadataTextBox(txtMetadataDenominacion, data.Denominacion, lblMetadataDenominacionSource, data.DenominacionSource)
            FillEmptyMetadataTextBox(txtMetadataMaterial, data.Material, lblMetadataMaterialSource, data.MaterialSource)
            FillEmptyMetadataTextBox(txtMetadataEspesor, data.Espesor, lblMetadataEspesorSource, data.EspesorSource)
            FillEmptyMetadataTextBox(txtMetadataL, data.LargoL, lblMetadataLhdSource, data.LHDSource)
            FillEmptyMetadataTextBox(txtMetadataH, data.AltoH, lblMetadataHSource, data.LHDSource)
            FillEmptyMetadataTextBox(txtMetadataD, data.DatoD, lblMetadataDSource, data.LHDSource)
            FillEmptyMetadataTextBox(txtMetadataPeso, data.Peso, lblMetadataPesoSource, data.PesoSource)
        Finally
            _loadingMetadataProgrammatically = False
        End Try
        RefreshMetadataPreviews()
    End Sub

    Private Sub ApplyModelDataMetadataUiFields(data As DrawingMetadataInput)
        If data Is Nothing Then Return

        _loadingMetadataProgrammatically = True
        Try
            If Not String.IsNullOrWhiteSpace(data.NombreArchivo) Then
                txtMetadataNombreArchivo.Text = data.NombreArchivo
                lblMetadataNombreArchivoSource.Text = NormalizeMetadataSource(data.NombreArchivoSource)
            End If
            If Not String.IsNullOrWhiteSpace(data.Material) Then
                txtMetadataMaterial.Text = data.Material
                lblMetadataMaterialSource.Text = NormalizeMetadataSource(data.MaterialSource)
            End If
            If Not String.IsNullOrWhiteSpace(data.Denominacion) Then
                txtMetadataDenominacion.Text = data.Denominacion
                lblMetadataDenominacionSource.Text = NormalizeMetadataSource(data.DenominacionSource)
            End If
            If Not String.IsNullOrWhiteSpace(data.Espesor) Then
                txtMetadataEspesor.Text = data.Espesor
                lblMetadataEspesorSource.Text = NormalizeMetadataSource(data.EspesorSource)
            End If
            If Not String.IsNullOrWhiteSpace(data.LargoL) Then
                txtMetadataL.Text = data.LargoL
                lblMetadataLhdSource.Text = NormalizeMetadataSource(data.LHDSource)
            End If
            If Not String.IsNullOrWhiteSpace(data.AltoH) Then
                txtMetadataH.Text = data.AltoH
                lblMetadataHSource.Text = NormalizeMetadataSource(data.LHDSource)
            End If
            If Not String.IsNullOrWhiteSpace(data.DatoD) Then
                txtMetadataD.Text = data.DatoD
                lblMetadataDSource.Text = NormalizeMetadataSource(data.LHDSource)
            End If
            If Not String.IsNullOrWhiteSpace(data.Peso) Then
                txtMetadataPeso.Text = data.Peso
                lblMetadataPesoSource.Text = NormalizeMetadataSource(data.PesoSource)
            End If
        Finally
            _loadingMetadataProgrammatically = False
        End Try
        RefreshMetadataPreviews()
    End Sub

    Private Sub FillEmptyMetadataTextBox(textBox As TextBox, value As String, sourceLabel As Label, sourceText As String)
        If textBox Is Nothing Then Return
        If Not String.IsNullOrWhiteSpace(textBox.Text) Then Return
        If String.IsNullOrWhiteSpace(value) Then Return

        textBox.Text = value
        If sourceLabel IsNot Nothing Then
            sourceLabel.Text = NormalizeMetadataSource(sourceText)
        End If
    End Sub

    Private Function BuildMetadataFromUi() As DrawingMetadataInput
        Return New DrawingMetadataInput() With {
            .Cliente = txtMetadataCliente.Text.Trim(),
            .Proyecto = txtMetadataProyecto.Text.Trim(),
            .Pedido = txtMetadataPedido.Text.Trim(),
            .Plano = txtMetadataPlano.Text.Trim(),
            .Titulo = txtMetadataTitulo.Text.Trim(),
            .Revision = txtMetadataRevision.Text.Trim(),
            .Autor = txtMetadataAutor.Text.Trim(),
            .Fecha = dtpMetadataFecha.Value.Date,
            .Numero = txtMetadataNumero.Text.Trim(),
            .Cantidad = txtMetadataCantidad.Text.Trim(),
            .NombreArchivo = txtMetadataNombreArchivo.Text.Trim(),
            .Denominacion = txtMetadataDenominacion.Text.Trim(),
            .Material = txtMetadataMaterial.Text.Trim(),
            .Espesor = txtMetadataEspesor.Text.Trim(),
            .LargoL = txtMetadataL.Text.Trim(),
            .AltoH = txtMetadataH.Text.Trim(),
            .DatoD = txtMetadataD.Text.Trim(),
            .Peso = txtMetadataPeso.Text.Trim()
        }
    End Function

    Private Function NormalizeMetadataSource(sourceText As String) As String
        If String.IsNullOrWhiteSpace(sourceText) Then Return "vacio"
        Return sourceText.Trim()
    End Function

    Private Sub AppendMetadataLog(message As String)
        If txtMetadataLog Is Nothing Then Return
        txtMetadataLog.AppendText(message & Environment.NewLine)
        txtMetadataLog.SelectionStart = txtMetadataLog.TextLength
        txtMetadataLog.ScrollToCaret()
    End Sub

    Private Sub FlushMetadataLogger(logger As AppLogger)
        If logger Is Nothing Then Return
        AppendLines(logger.Messages, AddressOf AppendMetadataLog)
        AppendLines(logger.Warnings, AddressOf AppendMetadataLog)
        AppendLines(logger.Errors, AddressOf AppendMetadataLog)
    End Sub

    Private Function GetPreferredMetadataModelPath() As String
        If IsValidSolidEdgeModelPath(_loadedMetadataLinkedModelPath) Then
            Return _loadedMetadataLinkedModelPath
        End If

        Dim selectedPaths As List(Of String) = GetSelectedModelPaths()
        If selectedPaths.Count > 0 AndAlso File.Exists(selectedPaths(0)) Then
            Return selectedPaths(0)
        End If

        Dim asmPath As String = If(txtAssemblyInputPath Is Nothing, String.Empty, txtAssemblyInputPath.Text.Trim())
        If IsValidSolidEdgeModelPath(asmPath) Then
            Return asmPath
        End If

        Dim singlePath As String = txtModelPath.Text.Trim()
        If IsValidSolidEdgeModelPath(singlePath) Then
            Return singlePath
        End If

        Return String.Empty
    End Function

    Private Function ResolveMetadataAssetPath(fileName As String) As String
        Dim candidateRoots As New List(Of String) From {
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", ".."),
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", ".."),
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "..", ".."),
            "C:\CONRAD\Planos_Automaticos_v03"
        }

        For Each root In candidateRoots
            Try
                Dim normalizedRoot As String = Path.GetFullPath(root)
                Dim candidatePath As String = Path.Combine(normalizedRoot, "Assets", "Metadata", fileName)
                If File.Exists(candidatePath) Then
                    Return candidatePath
                End If
            Catch
            End Try
        Next

        Return Path.Combine("C:\CONRAD\Planos_Automaticos_v03", "Assets", "Metadata", fileName)
    End Function

    Private Sub SetMetadataBusy(isBusy As Boolean, statusText As String, progressValue As Integer, useMarquee As Boolean)
        If btnMetadataReadCurrentModel IsNot Nothing Then btnMetadataReadCurrentModel.Enabled = Not isBusy
        If btnMetadataReadModelData IsNot Nothing Then btnMetadataReadModelData.Enabled = Not isBusy
        If btnMetadataFillEmpty IsNot Nothing Then btnMetadataFillEmpty.Enabled = Not isBusy
        If btnMetadataChooseDft IsNot Nothing Then btnMetadataChooseDft.Enabled = Not isBusy
        If btnMetadataApply IsNot Nothing Then btnMetadataApply.Enabled = Not isBusy

        If progressMetadata IsNot Nothing Then
            progressMetadata.Style = If(useMarquee, ProgressBarStyle.Marquee, ProgressBarStyle.Blocks)
            If Not useMarquee Then
                progressMetadata.Value = Math.Max(progressMetadata.Minimum, Math.Min(progressMetadata.Maximum, progressValue))
            End If
        End If

        SetMetadataStatus(statusText, progressValue, useMarquee)
    End Sub

    Private Sub SetMetadataStatus(statusText As String, progressValue As Integer, useMarquee As Boolean)
        If lblMetadataStatus IsNot Nothing Then
            lblMetadataStatus.Text = statusText
        End If

        If progressMetadata IsNot Nothing AndAlso Not useMarquee Then
            progressMetadata.Value = Math.Max(progressMetadata.Minimum, Math.Min(progressMetadata.Maximum, progressValue))
        End If
    End Sub

    Private Function ResolveMetadataTargetDftPath() As String
        Dim candidates As String() = {
            _loadedMetadataDftPath,
            If(txtMetadataDftPath Is Nothing, String.Empty, txtMetadataDftPath.Text.Trim()),
            txtDraftOutputPreview.Text.Trim(),
            txtDimensionDftPath.Text.Trim()
        }

        For Each candidate In candidates
            If String.IsNullOrWhiteSpace(candidate) Then Continue For
            If File.Exists(candidate) AndAlso String.Equals(Path.GetExtension(candidate), ".dft", StringComparison.OrdinalIgnoreCase) Then
                Return candidate
            End If
        Next

        Return String.Empty
    End Function

    Private Async Sub btnMetadataReadCurrentModel_Click(sender As Object, e As EventArgs)
        Dim modelPath As String = GetPreferredMetadataModelPath()
        If Not IsValidSolidEdgeModelPath(modelPath) Then
            AppendMetadataLog("[METADATA][UI][WARN] No hay modelo actual valido para leer metadatos.")
            Return
        End If

        SetMetadataBusy(True, "Leyendo todos los datos del modelo...", 25, True)
        Cursor = Cursors.WaitCursor
        AppendMetadataLog("[METADATA][MODEL][TRY] " & modelPath)

        Dim logger As New AppLogger()
        Try
            Dim data As DrawingMetadataInput = Nothing
            Dim ok As Boolean = Await StaComInvoker.Run(Function() DrawingMetadataService.TryLoadMetadataFromModelFile(modelPath, True, logger, data))
            FlushMetadataLogger(logger)

            If Not ok OrElse data Is Nothing Then
                AppendMetadataLog("[METADATA][MODEL][WARN] No se pudo cargar informacion del modelo.")
                Return
            End If

            ApplyMetadataToUi(data)
            _loadedMetadataLinkedModelPath = modelPath
            AppendMetadataLog("[METADATA][MODEL][OK] Datos cargados en la pestaña.")
            SetMetadataStatus("Modelo cargado en metadatos", 100, False)
        Catch ex As Exception
            AppendMetadataLog("[METADATA][MODEL][FAIL] " & ex.Message)
            SetMetadataStatus("Error al leer el modelo", 100, False)
        Finally
            Cursor = Cursors.Default
            SetMetadataBusy(False, If(lblMetadataStatus Is Nothing, "Preparado", lblMetadataStatus.Text), If(progressMetadata Is Nothing, 0, progressMetadata.Value), False)
        End Try
    End Sub

    Private Async Sub btnMetadataReadModelData_Click(sender As Object, e As EventArgs)
        Dim modelPath As String = GetPreferredMetadataModelPath()
        If Not IsValidSolidEdgeModelPath(modelPath) Then
            AppendMetadataLog("[METADATA][MODEL_DATA][WARN] No hay PAR/PSM/modelo valido para leer peso y dimensiones.")
            Return
        End If

        SetMetadataBusy(True, "Leyendo peso y dimensiones del modelo...", 35, True)
        Cursor = Cursors.WaitCursor
        AppendMetadataLog("[METADATA][MODEL_DATA][TRY] " & modelPath)

        Dim logger As New AppLogger()
        Try
            Dim data As DrawingMetadataInput = Nothing
            Dim ok As Boolean = Await StaComInvoker.Run(Function() DrawingMetadataService.TryLoadMetadataFromModelFile(modelPath, True, logger, data))
            FlushMetadataLogger(logger)

            If Not ok OrElse data Is Nothing Then
                AppendMetadataLog("[METADATA][MODEL_DATA][WARN] No se pudo leer el modelo relacionado.")
                Return
            End If

            ApplyModelDataMetadataUiFields(data)
            _loadedMetadataLinkedModelPath = modelPath
            AppendMetadataLog("[METADATA][MODEL_DATA][OK] Peso, material, espesor y dimensiones actualizados desde el modelo.")
            SetMetadataStatus("Datos fisicos del modelo cargados", 100, False)
        Catch ex As Exception
            AppendMetadataLog("[METADATA][MODEL_DATA][FAIL] " & ex.Message)
            SetMetadataStatus("Error al leer datos fisicos", 100, False)
        Finally
            Cursor = Cursors.Default
            SetMetadataBusy(False, If(lblMetadataStatus Is Nothing, "Preparado", lblMetadataStatus.Text), If(progressMetadata Is Nothing, 0, progressMetadata.Value), False)
        End Try
    End Sub

    Private Async Sub btnMetadataFillEmpty_Click(sender As Object, e As EventArgs)
        Dim modelPath As String = GetPreferredMetadataModelPath()
        If Not IsValidSolidEdgeModelPath(modelPath) Then
            AppendMetadataLog("[METADATA][FILL][WARN] No hay modelo actual valido para completar vacios.")
            Return
        End If

        SetMetadataBusy(True, "Completando campos vacios...", 45, True)
        Cursor = Cursors.WaitCursor
        AppendMetadataLog("[METADATA][FILL][TRY] " & modelPath)

        Dim logger As New AppLogger()
        Try
            Dim data As DrawingMetadataInput = Nothing
            Dim ok As Boolean = Await StaComInvoker.Run(Function() DrawingMetadataService.TryLoadMetadataFromModelFile(modelPath, True, logger, data))
            FlushMetadataLogger(logger)

            If Not ok OrElse data Is Nothing Then
                AppendMetadataLog("[METADATA][FILL][WARN] No se pudo leer el modelo para completar vacios.")
                Return
            End If

            FillEmptyMetadataUiFields(data)
            _loadedMetadataLinkedModelPath = modelPath
            AppendMetadataLog("[METADATA][FILL][OK] Campos vacios completados.")
            SetMetadataStatus("Campos vacios completados", 100, False)
        Catch ex As Exception
            AppendMetadataLog("[METADATA][FILL][FAIL] " & ex.Message)
            SetMetadataStatus("Error al completar vacios", 100, False)
        Finally
            Cursor = Cursors.Default
            SetMetadataBusy(False, If(lblMetadataStatus Is Nothing, "Preparado", lblMetadataStatus.Text), If(progressMetadata Is Nothing, 0, progressMetadata.Value), False)
        End Try
    End Sub

    Private Async Sub btnMetadataChooseDft_Click(sender As Object, e As EventArgs)
        Using dialog As New OpenFileDialog()
            dialog.Filter = "Draft (*.dft)|*.dft|Todos (*.*)|*.*"
            dialog.CheckFileExists = True
            dialog.InitialDirectory = If(Directory.Exists(txtOutputFolder.Text.Trim()), txtOutputFolder.Text.Trim(), Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments))

            If dialog.ShowDialog(Me) <> DialogResult.OK Then Return

            txtMetadataLog.Clear()
            txtMetadataDftPath.Text = dialog.FileName
            _loadedMetadataDftPath = dialog.FileName
            SetMetadataBusy(True, "Cargando DFT y metadatos...", 55, True)
            Cursor = Cursors.WaitCursor
            AppendMetadataLog("[METADATA][DFT][TRY] " & dialog.FileName)

            Dim logger As New AppLogger()
            Try
                Dim data As DrawingMetadataInput = Nothing
                Dim ok As Boolean = Await StaComInvoker.Run(Function() DrawingMetadataService.TryLoadMetadataFromDraftPath(dialog.FileName, True, logger, data))
                FlushMetadataLogger(logger)

                If Not ok OrElse data Is Nothing Then
                    AppendMetadataLog("[METADATA][DFT][WARN] No se pudo cargar el DFT.")
                    Return
                End If

                ApplyMetadataToUi(data)
                txtMetadataDftPath.Text = dialog.FileName
                _loadedMetadataDftPath = dialog.FileName
                _loadedMetadataLinkedModelPath = If(data.LinkedModelPath, String.Empty)
                AppendMetadataLog("[METADATA][DFT][OK] Cajetin y PART_LIST cargados.")
                SetMetadataStatus("DFT cargado en metadatos", 100, False)
            Catch ex As Exception
                AppendMetadataLog("[METADATA][DFT][FAIL] " & ex.Message)
                SetMetadataStatus("Error al cargar DFT", 100, False)
            Finally
                Cursor = Cursors.Default
                SetMetadataBusy(False, If(lblMetadataStatus Is Nothing, "Preparado", lblMetadataStatus.Text), If(progressMetadata Is Nothing, 0, progressMetadata.Value), False)
            End Try
        End Using
    End Sub

    Private Async Sub btnMetadataApply_Click(sender As Object, e As EventArgs)
        Dim dftPath As String = ResolveMetadataTargetDftPath()
        If String.IsNullOrWhiteSpace(dftPath) Then
            AppendMetadataLog("[METADATA][APPLY][WARN] No hay DFT valido cargado para aplicar cambios.")
            Return
        End If

        Dim metadata As DrawingMetadataInput = BuildMetadataFromUi()
        Dim fallbackModelPath As String = _loadedMetadataLinkedModelPath
        If String.IsNullOrWhiteSpace(fallbackModelPath) Then
            fallbackModelPath = GetPreferredMetadataModelPath()
        End If

        SetMetadataBusy(True, "Aplicando metadatos al DFT...", 70, True)
        Cursor = Cursors.WaitCursor
        AppendMetadataLog("[METADATA][APPLY][TRY] DFT=" & dftPath)

        Dim logger As New AppLogger()
        Try
            Dim ok As Boolean = Await StaComInvoker.Run(Function() DrawingMetadataService.ApplyMetadataToDraftAndLinkedModel(
                dftPath,
                metadata,
                fallbackModelPath,
                True,
                logger))
            FlushMetadataLogger(logger)

            If Not ok Then
                AppendMetadataLog("[METADATA][APPLY][WARN] La aplicacion de metadatos no termino correctamente.")
                Return
            End If

            _loadedMetadataDftPath = dftPath
            txtMetadataDftPath.Text = dftPath
            AppendMetadataLog("[METADATA][APPLY][OK] Metadatos aplicados al DFT.")
            OpenOutputLocation(dftPath, AddressOf AppendMetadataLog)
            SetMetadataStatus("Metadatos aplicados correctamente", 100, False)
        Catch ex As Exception
            AppendMetadataLog("[METADATA][APPLY][FAIL] " & ex.Message)
            SetMetadataStatus("Error al aplicar metadatos", 100, False)
        Finally
            Cursor = Cursors.Default
            SetMetadataBusy(False, If(lblMetadataStatus Is Nothing, "Preparado", lblMetadataStatus.Text), If(progressMetadata Is Nothing, 0, progressMetadata.Value), False)
        End Try
    End Sub

    Private Sub InitializeWelcomeScreen()
        _welcomeLogoPath = ResolveWelcomeAssetPath("conrad_logo.jpg")
        _welcomeHeroPath = ResolveWelcomeAssetPath("welcome_hero.jpg")

        Dim welcomePanel As New Panel() With {
            .Dock = DockStyle.Fill,
            .BackColor = Color.FromArgb(245, 246, 248),
            .Visible = True
        }

        Dim mainLayout As New TableLayoutPanel() With {
            .Dock = DockStyle.Fill,
            .ColumnCount = 2,
            .RowCount = 1,
            .Padding = New Padding(30, 24, 30, 24)
        }
        mainLayout.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 38.0F))
        mainLayout.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 62.0F))

        Dim leftPanel As New Panel() With {
            .Dock = DockStyle.Fill,
            .BackColor = Color.FromArgb(255, 255, 255),
            .Padding = New Padding(20),
            .Margin = New Padding(0, 0, 16, 0)
        }

        Dim brandLabel As New Label() With {
            .AutoSize = False,
            .Text = "",
            .Font = New Font("Segoe UI Semibold", 28.0F, FontStyle.Bold),
            .ForeColor = Color.FromArgb(10, 71, 143),
            .Dock = DockStyle.Top,
            .Height = 0
        }

        Dim titleLabel As New Label() With {
            .AutoSize = False,
            .Text = "Planos automáticos para Solid Edge",
            .Font = New Font("Segoe UI", 21.0F, FontStyle.Bold),
            .ForeColor = Color.FromArgb(31, 31, 31),
            .Dock = DockStyle.Top,
            .Height = 92
        }

        Dim subtitleLabel As New Label() With {
            .AutoSize = False,
            .Text = "Bienvenido. Desde aquí iremos concentrando la creación de DFT, metadatos, acotación, espiras y documentación de corte en una única interfaz de trabajo.",
            .Font = New Font("Segoe UI", 11.0F, FontStyle.Regular),
            .ForeColor = Color.FromArgb(85, 85, 85),
            .Dock = DockStyle.Top,
            .Height = 78
        }

        Dim logoCaption As New Label() With {
            .AutoSize = False,
            .Text = "",
            .Font = New Font("Segoe UI", 10.0F, FontStyle.Bold),
            .ForeColor = Color.FromArgb(60, 60, 60),
            .Dock = DockStyle.Top,
            .Height = 0
        }

        Dim logoBox As New PictureBox() With {
            .Dock = DockStyle.Top,
            .Height = 210,
            .SizeMode = PictureBoxSizeMode.Zoom,
            .BackColor = Color.FromArgb(248, 249, 251),
            .BorderStyle = BorderStyle.None
        }

        Dim logoHint As New Label() With {
            .AutoSize = False,
            .Text = "Logo: " & _welcomeLogoPath,
            .Font = New Font("Consolas", 9.0F, FontStyle.Regular),
            .ForeColor = Color.FromArgb(110, 110, 110),
            .Dock = DockStyle.Top,
            .Height = 30
        }

        Dim continueButton As New Button() With {
            .Text = "Entrar en la aplicación",
            .Height = 46,
            .Dock = DockStyle.Top,
            .FlatStyle = FlatStyle.Standard
        }
        AddHandler continueButton.Click, Sub(sender, e) ShowMainWorkspace()

        LoadWelcomeImageOrPlaceholder(logoBox, _welcomeLogoPath, "Pon aquí el JPG/PNG del logo de Conrad")

        leftPanel.Controls.Add(continueButton)
        leftPanel.Controls.Add(logoHint)
        leftPanel.Controls.Add(logoBox)
        leftPanel.Controls.Add(logoCaption)
        leftPanel.Controls.Add(subtitleLabel)
        leftPanel.Controls.Add(titleLabel)
        leftPanel.Controls.Add(brandLabel)

        Dim rightPanel As New Panel() With {
            .Dock = DockStyle.Fill,
            .BackColor = Color.FromArgb(255, 255, 255),
            .Padding = New Padding(18),
            .Margin = New Padding(16, 0, 0, 0)
        }

        Dim heroTitle As New Label() With {
            .AutoSize = False,
            .Text = "Imagen de bienvenida: plano / espira / sinfín",
            .Font = New Font("Segoe UI", 11.0F, FontStyle.Bold),
            .ForeColor = Color.FromArgb(60, 60, 60),
            .Dock = DockStyle.Top,
            .Height = 24
        }

        Dim heroBox As New PictureBox() With {
            .Dock = DockStyle.Fill,
            .SizeMode = PictureBoxSizeMode.Zoom,
            .BackColor = Color.FromArgb(248, 249, 251),
            .BorderStyle = BorderStyle.FixedSingle
        }

        Dim heroHint As New Label() With {
            .AutoSize = False,
            .Text = "Pon aquí tu imagen principal en: " & _welcomeHeroPath,
            .Font = New Font("Consolas", 9.0F, FontStyle.Regular),
            .ForeColor = Color.FromArgb(110, 110, 110),
            .Dock = DockStyle.Bottom,
            .Height = 34
        }

        LoadWelcomeImageOrPlaceholder(heroBox, _welcomeHeroPath, "Pon aquí el JPG del plano/espira/sinfín que quieres usar en la bienvenida")

        rightPanel.Controls.Add(heroBox)
        rightPanel.Controls.Add(heroHint)
        rightPanel.Controls.Add(heroTitle)

        mainLayout.Controls.Add(leftPanel, 0, 0)
        mainLayout.Controls.Add(rightPanel, 1, 0)
        welcomePanel.Controls.Add(mainLayout)

        tabMain.Visible = False
        Controls.Add(welcomePanel)
        welcomePanel.BringToFront()

        _welcomePanel = welcomePanel
    End Sub

    Private Sub ShowMainWorkspace()
        If _welcomePanel IsNot Nothing Then
            _welcomePanel.Visible = False
        End If

        tabMain.Visible = True
        tabMain.BringToFront()
    End Sub

    Private Function ResolveWelcomeAssetPath(fileName As String) As String
        Dim candidateRoots As New List(Of String) From {
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", ".."),
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", ".."),
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "..", ".."),
            "C:\CONRAD\Planos_Automaticos_v03"
        }

        For Each root In candidateRoots
            Try
                Dim normalizedRoot As String = Path.GetFullPath(root)
                Dim candidatePath As String = Path.Combine(normalizedRoot, "Assets", "Welcome", fileName)
                If File.Exists(candidatePath) Then
                    Return candidatePath
                End If
            Catch
            End Try
        Next

        Return Path.Combine("C:\CONRAD\Planos_Automaticos_v03", "Assets", "Welcome", fileName)
    End Function

    Private Sub LoadWelcomeImageOrPlaceholder(pictureBox As PictureBox, imagePath As String, placeholderText As String)
        If File.Exists(imagePath) Then
            Using stream As New FileStream(imagePath, FileMode.Open, FileAccess.Read)
                Using loadedImage As Image = Image.FromStream(stream)
                    pictureBox.Image = New Bitmap(loadedImage)
                End Using
            End Using
            Return
        End If

        Dim placeholder As New Bitmap(Math.Max(640, pictureBox.Width), Math.Max(360, pictureBox.Height))
        Using g As Graphics = Graphics.FromImage(placeholder)
            g.Clear(Color.FromArgb(248, 249, 251))
            Using borderPen As New Pen(Color.FromArgb(205, 210, 219), 2.0F)
                g.DrawRectangle(borderPen, 1, 1, placeholder.Width - 3, placeholder.Height - 3)
            End Using
            Using titleBrush As New SolidBrush(Color.FromArgb(85, 85, 85))
                Using titleFont As New Font("Segoe UI", 13.0F, FontStyle.Bold)
                    Dim rect As New RectangleF(24, 28, placeholder.Width - 48, 90)
                    g.DrawString("Imagen pendiente", titleFont, titleBrush, rect)
                End Using
            End Using
            Using textBrush As New SolidBrush(Color.FromArgb(120, 120, 120))
                Using textFont As New Font("Segoe UI", 10.0F, FontStyle.Regular)
                    Dim rect As New RectangleF(24, 92, placeholder.Width - 48, placeholder.Height - 120)
                    g.DrawString(placeholderText, textFont, textBrush, rect)
                End Using
            End Using
        End Using
        pictureBox.Image = placeholder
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

    Private Sub AppendLines(lines As IEnumerable(Of String), Optional logAction As Action(Of String) = Nothing)
        Dim writer As Action(Of String) = If(logAction, AddressOf AppendLog)
        For Each line In lines
            writer.Invoke(line)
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
        _progressUiTimer.Stop()
        _progressOperationStopwatch = Nothing
        _progressItemStopwatch = Nothing
        _progressStatusBaseText = "Preparado"
        _progressCurrentItemIndex = 0
        _progressTotalItems = 0
        _progressCurrentItemName = String.Empty
        progressMain.Value = 0
        lblProgressStatus.Text = "Preparado"
        Application.DoEvents()
    End Sub

    Private Sub SetProgress(value As Integer, statusText As String)
        Dim safeValue As Integer = Math.Max(progressMain.Minimum, Math.Min(progressMain.Maximum, value))
        progressMain.Value = safeValue
        _progressStatusBaseText = statusText
        RefreshProgressStatus()
        Application.DoEvents()
    End Sub

    Private Sub BeginProgressOperation(totalItems As Integer)
        _progressTotalItems = Math.Max(0, totalItems)
        _progressCurrentItemIndex = 0
        _progressCurrentItemName = String.Empty
        _progressOperationStopwatch = Stopwatch.StartNew()
        _progressItemStopwatch = Nothing
        _progressUiTimer.Start()
        RefreshProgressStatus()
    End Sub

    Private Sub BeginProgressItem(currentItemIndex As Integer, totalItems As Integer, modelPath As String)
        _progressCurrentItemIndex = Math.Max(0, currentItemIndex)
        _progressTotalItems = Math.Max(_progressTotalItems, totalItems)
        _progressCurrentItemName = Path.GetFileName(modelPath)

        If _progressItemStopwatch Is Nothing Then
            _progressItemStopwatch = Stopwatch.StartNew()
        Else
            _progressItemStopwatch.Restart()
        End If

        AppendLog(String.Format(CultureInfo.InvariantCulture,
                                "[UI][BATCH][START] Pieza {0}/{1} Nombre={2}",
                                _progressCurrentItemIndex,
                                Math.Max(1, _progressTotalItems),
                                _progressCurrentItemName))
        RefreshProgressStatus()
    End Sub

    Private Sub CompleteProgressItem(success As Boolean, outputDftPath As String)
        If _progressItemStopwatch Is Nothing Then Return

        _progressItemStopwatch.Stop()
        AppendLog(String.Format(CultureInfo.InvariantCulture,
                                "[UI][BATCH][END] Pieza {0}/{1} OK={2} Tiempo={3} DFT={4}",
                                Math.Max(0, _progressCurrentItemIndex),
                                Math.Max(1, _progressTotalItems),
                                success.ToString(),
                                FormatElapsed(_progressItemStopwatch.Elapsed),
                                If(String.IsNullOrWhiteSpace(outputDftPath), "(sin ruta)", outputDftPath)))
        RefreshProgressStatus()
    End Sub

    Private Sub EndProgressOperation()
        If _progressItemStopwatch IsNot Nothing AndAlso _progressItemStopwatch.IsRunning Then
            _progressItemStopwatch.Stop()
        End If

        If _progressOperationStopwatch IsNot Nothing AndAlso _progressOperationStopwatch.IsRunning Then
            _progressOperationStopwatch.Stop()
        End If

        RefreshProgressStatus()
        _progressUiTimer.Stop()
    End Sub

    Private Sub HandleProgressUiTimerTick(sender As Object, e As EventArgs)
        RefreshProgressStatus()
    End Sub

    Private Sub RefreshProgressStatus()
        Dim parts As New List(Of String)()

        If Not String.IsNullOrWhiteSpace(_progressStatusBaseText) Then
            parts.Add(_progressStatusBaseText)
        End If

        If _progressTotalItems > 0 Then
            Dim currentToken As Integer = Math.Min(Math.Max(0, _progressCurrentItemIndex), _progressTotalItems)
            parts.Add(String.Format(CultureInfo.InvariantCulture, "Piezas {0}/{1}", currentToken, _progressTotalItems))
        End If

        If _progressItemStopwatch IsNot Nothing Then
            parts.Add("Actual " & FormatElapsed(_progressItemStopwatch.Elapsed))
        End If

        If _progressOperationStopwatch IsNot Nothing Then
            parts.Add("Total " & FormatElapsed(_progressOperationStopwatch.Elapsed))
        End If

        If Not String.IsNullOrWhiteSpace(_progressCurrentItemName) Then
            parts.Add(_progressCurrentItemName)
        End If

        lblProgressStatus.Text = String.Join(" | ", parts)
    End Sub

    Private Function FormatElapsed(elapsed As TimeSpan) As String
        If elapsed.TotalHours >= 1 Then
            Return elapsed.ToString("hh\:mm\:ss", CultureInfo.InvariantCulture)
        End If

        Return elapsed.ToString("mm\:ss", CultureInfo.InvariantCulture)
    End Function

    Private Function GetOperationElapsedText() As String
        If _progressOperationStopwatch Is Nothing Then
            Return "00:00"
        End If

        Return FormatElapsed(_progressOperationStopwatch.Elapsed)
    End Function

    Private Sub InitializeLaserCutTab()
        If _tabLaserCut IsNot Nothing Then Return

        _tabLaserCut = New TabPage("Piezas a Corte Laser") With {
            .UseVisualStyleBackColor = True
        }

        Dim rootLayout As New TableLayoutPanel() With {
            .Dock = DockStyle.Fill,
            .ColumnCount = 1,
            .RowCount = 4,
            .Padding = New Padding(12)
        }
        rootLayout.RowStyles.Add(New RowStyle(SizeType.Absolute, 94.0F))
        rootLayout.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))
        rootLayout.RowStyles.Add(New RowStyle(SizeType.Absolute, 104.0F))
        rootLayout.RowStyles.Add(New RowStyle(SizeType.Absolute, 104.0F))

        Dim inputGroup As New GroupBox() With {.Text = "Archivo de entrada", .Dock = DockStyle.Fill}
        Dim inputLayout As New TableLayoutPanel() With {
            .Dock = DockStyle.Fill,
            .ColumnCount = 3,
            .RowCount = 3,
            .Padding = New Padding(8, 6, 8, 6)
        }
        inputLayout.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 90.0F))
        inputLayout.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
        inputLayout.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 110.0F))
        inputLayout.RowStyles.Add(New RowStyle(SizeType.Absolute, 28.0F))
        inputLayout.RowStyles.Add(New RowStyle(SizeType.Absolute, 28.0F))
        inputLayout.RowStyles.Add(New RowStyle(SizeType.Absolute, 28.0F))

        txtLaserInputPath = New TextBox() With {.Dock = DockStyle.Fill}
        btnLaserSelectInput = New Button() With {.Text = "Examinar...", .Dock = DockStyle.Fill}
        lblLaserInputTypeValue = New Label() With {.Text = "-", .AutoSize = True, .Anchor = AnchorStyles.Left}
        txtLaserOutputFolder = New TextBox() With {.Dock = DockStyle.Fill}
        btnLaserSelectOutput = New Button() With {.Text = "Examinar...", .Dock = DockStyle.Fill}

        inputLayout.Controls.Add(New Label() With {.Text = "Archivo", .AutoSize = True, .Anchor = AnchorStyles.Left}, 0, 0)
        inputLayout.Controls.Add(txtLaserInputPath, 1, 0)
        inputLayout.Controls.Add(btnLaserSelectInput, 2, 0)
        inputLayout.Controls.Add(New Label() With {.Text = "Tipo", .AutoSize = True, .Anchor = AnchorStyles.Left}, 0, 1)
        inputLayout.Controls.Add(lblLaserInputTypeValue, 1, 1)
        inputLayout.Controls.Add(New Label() With {.Text = "Carpeta salida", .AutoSize = True, .Anchor = AnchorStyles.Left}, 0, 2)
        inputLayout.Controls.Add(txtLaserOutputFolder, 1, 2)
        inputLayout.Controls.Add(btnLaserSelectOutput, 2, 2)
        inputGroup.Controls.Add(inputLayout)

        Dim piecesGroup As New GroupBox() With {.Text = "Piezas para corte láser (editar antes de generar)", .Dock = DockStyle.Fill}
        Dim piecesLayout As New TableLayoutPanel() With {
            .Dock = DockStyle.Fill,
            .ColumnCount = 1,
            .RowCount = 3,
            .Padding = New Padding(6)
        }
        piecesLayout.RowStyles.Add(New RowStyle(SizeType.Absolute, 34.0F))
        piecesLayout.RowStyles.Add(New RowStyle(SizeType.Absolute, 26.0F))
        piecesLayout.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))

        Dim actionPanel As New FlowLayoutPanel() With {
            .Dock = DockStyle.Fill,
            .FlowDirection = FlowDirection.LeftToRight,
            .WrapContents = False,
            .Margin = New Padding(0),
            .Padding = New Padding(0)
        }
        btnLaserScanInput = New Button() With {.Text = "Escanear ASM", .AutoSize = True}
        btnLaserPrepareDocs = New Button() With {.Text = "Generar DFT/DXF corte", .AutoSize = True}
        btnLaserFillMaterial = New Button() With {.Text = "Rellenar material", .AutoSize = True}
        actionPanel.Controls.Add(btnLaserScanInput)
        actionPanel.Controls.Add(btnLaserPrepareDocs)
        actionPanel.Controls.Add(btnLaserFillMaterial)

        lblLaserSummary = New Label() With {
            .Text = "Escanee un ASM para cargar la tabla.",
            .Dock = DockStyle.Fill,
            .AutoEllipsis = True,
            .TextAlign = ContentAlignment.MiddleLeft
        }

        dgvLaserPieces = New DataGridView() With {
            .Dock = DockStyle.Fill,
            .AllowUserToAddRows = False,
            .AllowUserToDeleteRows = False,
            .RowHeadersVisible = False,
            .SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            .AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        }

        piecesLayout.Controls.Add(actionPanel, 0, 0)
        piecesLayout.Controls.Add(lblLaserSummary, 0, 1)
        piecesLayout.Controls.Add(dgvLaserPieces, 0, 2)
        piecesGroup.Controls.Add(piecesLayout)

        Dim progressGroup As New GroupBox() With {.Text = "Progreso y estado de la generación", .Dock = DockStyle.Fill}
        Dim progressLayout As New TableLayoutPanel() With {
            .Dock = DockStyle.Fill,
            .ColumnCount = 3,
            .RowCount = 4,
            .Padding = New Padding(8, 6, 8, 6)
        }
        progressLayout.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 110.0F))
        progressLayout.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 80.0F))
        progressLayout.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
        progressLayout.RowStyles.Add(New RowStyle(SizeType.Absolute, 24.0F))
        progressLayout.RowStyles.Add(New RowStyle(SizeType.Absolute, 24.0F))
        progressLayout.RowStyles.Add(New RowStyle(SizeType.Absolute, 24.0F))
        progressLayout.RowStyles.Add(New RowStyle(SizeType.Absolute, 24.0F))

        progressLaser = New ProgressBar() With {.Dock = DockStyle.Fill}
        lblLaserStatus = New Label() With {.Text = "Preparado", .AutoSize = True, .Anchor = AnchorStyles.Left}
        lblLaserClock = New Label() With {.Text = Date.Now.ToString("HH:mm:ss", CultureInfo.InvariantCulture), .AutoSize = True, .Anchor = AnchorStyles.Left}
        lblLaserTimePiece = New Label() With {.Text = "00:00", .AutoSize = True, .Anchor = AnchorStyles.Left}
        lblLaserTimeTotal = New Label() With {.Text = "00:00", .AutoSize = True, .Anchor = AnchorStyles.Left}

        progressLayout.Controls.Add(New Label() With {.Text = "Hora actual:", .AutoSize = True, .Anchor = AnchorStyles.Left}, 0, 0)
        progressLayout.Controls.Add(lblLaserClock, 1, 0)
        progressLayout.Controls.Add(progressLaser, 2, 0)
        progressLayout.Controls.Add(New Label() With {.Text = "Tiempo pieza:", .AutoSize = True, .Anchor = AnchorStyles.Left}, 0, 1)
        progressLayout.Controls.Add(lblLaserTimePiece, 1, 1)
        progressLayout.SetColumnSpan(lblLaserTimePiece, 2)
        progressLayout.Controls.Add(New Label() With {.Text = "Tiempo total:", .AutoSize = True, .Anchor = AnchorStyles.Left}, 0, 2)
        progressLayout.Controls.Add(lblLaserTimeTotal, 1, 2)
        progressLayout.SetColumnSpan(lblLaserTimeTotal, 2)
        progressLayout.Controls.Add(New Label() With {.Text = "Estado:", .AutoSize = True, .Anchor = AnchorStyles.Left}, 0, 3)
        progressLayout.Controls.Add(New Label() With {.Text = "", .AutoSize = True}, 1, 3)
        progressLayout.Controls.Add(lblLaserStatus, 2, 3)
        progressGroup.Controls.Add(progressLayout)

        Dim logGroup As New GroupBox() With {.Text = "Log", .Dock = DockStyle.Fill}
        txtLaserLog = New RichTextBox() With {.Dock = DockStyle.Fill, .ReadOnly = True}
        logGroup.Controls.Add(txtLaserLog)

        rootLayout.Controls.Add(inputGroup, 0, 0)
        rootLayout.Controls.Add(piecesGroup, 0, 1)
        rootLayout.Controls.Add(progressGroup, 0, 2)
        rootLayout.Controls.Add(logGroup, 0, 3)

        _tabLaserCut.Controls.Add(rootLayout)
        SetupLaserGrid()
        AddHandler _laserUiTimer.Tick, AddressOf HandleLaserUiTimerTick
        AddHandler btnLaserSelectInput.Click, AddressOf btnLaserSelectInput_Click
        AddHandler btnLaserSelectOutput.Click, AddressOf btnLaserSelectOutput_Click
        AddHandler btnLaserScanInput.Click, AddressOf btnLaserScanInput_Click
        AddHandler btnLaserFillMaterial.Click, AddressOf btnLaserFillMaterial_Click
        AddHandler btnLaserPrepareDocs.Click, AddressOf btnLaserPrepareDocs_Click

        Dim insertIndex As Integer = Math.Min(2, tabMain.TabPages.Count)
        tabMain.TabPages.Insert(insertIndex, _tabLaserCut)
    End Sub

    Private Sub SetupLaserGrid()
        If dgvLaserPieces Is Nothing Then Return

        dgvLaserPieces.Columns.Clear()
        dgvLaserPieces.AutoGenerateColumns = False
        dgvLaserPieces.Columns.Add(New DataGridViewCheckBoxColumn() With {.Name = "colLaserInclude", .HeaderText = "Incluir", .Width = 60, .FillWeight = 40.0F})
        dgvLaserPieces.Columns.Add(New DataGridViewTextBoxColumn() With {.Name = "colLaserName", .HeaderText = "Nombre pieza", .ReadOnly = True, .FillWeight = 120.0F})
        dgvLaserPieces.Columns.Add(New DataGridViewTextBoxColumn() With {.Name = "colLaserPath", .HeaderText = "Ruta fichero", .ReadOnly = True, .FillWeight = 180.0F})
        dgvLaserPieces.Columns.Add(New DataGridViewTextBoxColumn() With {.Name = "colLaserType", .HeaderText = "Tipo", .ReadOnly = True, .FillWeight = 40.0F})
        dgvLaserPieces.Columns.Add(New DataGridViewTextBoxColumn() With {.Name = "colLaserThickness", .HeaderText = "Espesor", .FillWeight = 55.0F})
        dgvLaserPieces.Columns.Add(New DataGridViewTextBoxColumn() With {.Name = "colLaserMaterial", .HeaderText = "Material", .FillWeight = 70.0F})
        dgvLaserPieces.Columns.Add(New DataGridViewComboBoxColumn() With {.Name = "colLaserBent", .HeaderText = "Va plegada", .FillWeight = 60.0F})
        CType(dgvLaserPieces.Columns("colLaserBent"), DataGridViewComboBoxColumn).Items.AddRange("Sí", "No", "?")
        dgvLaserPieces.Columns.Add(New DataGridViewTextBoxColumn() With {.Name = "colLaserFlat", .HeaderText = "Tiene flat", .ReadOnly = True, .FillWeight = 60.0F})
        dgvLaserPieces.Columns.Add(New DataGridViewTextBoxColumn() With {.Name = "colLaserQty", .HeaderText = "Cantidad", .FillWeight = 50.0F})
        dgvLaserPieces.Columns.Add(New DataGridViewTextBoxColumn() With {.Name = "colLaserStatus", .HeaderText = "Estado", .ReadOnly = True, .FillWeight = 70.0F})
        dgvLaserPieces.Columns.Add(New DataGridViewTextBoxColumn() With {.Name = "colLaserNotes", .HeaderText = "Observaciones", .FillWeight = 120.0F})
    End Sub

    Private Sub btnLaserSelectInput_Click(sender As Object, e As EventArgs)
        Using dlg As New OpenFileDialog()
            dlg.Filter = "Modelos Solid Edge|*.asm;*.par;*.psm|ASM|*.asm|PAR|*.par|PSM|*.psm"
            dlg.Title = "Seleccionar archivo para corte láser"
            If dlg.ShowDialog(Me) <> DialogResult.OK Then Return
            txtLaserInputPath.Text = dlg.FileName
            lblLaserInputTypeValue.Text = Path.GetExtension(dlg.FileName).TrimStart("."c).ToUpperInvariant()
            If String.IsNullOrWhiteSpace(txtLaserOutputFolder.Text) Then
                txtLaserOutputFolder.Text = OutputPathService.BuildDefaultOutputFolder(dlg.FileName)
            End If
            AppendLaserLog("[LASER][UI][INPUT] " & dlg.FileName)
        End Using
    End Sub

    Private Sub btnLaserSelectOutput_Click(sender As Object, e As EventArgs)
        Using dlg As New FolderBrowserDialog()
            dlg.Description = "Seleccione la carpeta de salida para la documentación de corte láser"
            If Not String.IsNullOrWhiteSpace(txtLaserOutputFolder.Text) AndAlso Directory.Exists(txtLaserOutputFolder.Text) Then
                dlg.SelectedPath = txtLaserOutputFolder.Text
            End If
            If dlg.ShowDialog(Me) <> DialogResult.OK Then Return
            txtLaserOutputFolder.Text = dlg.SelectedPath
            AppendLaserLog("[LASER][UI][OUTPUT] " & dlg.SelectedPath)
        End Using
    End Sub

    Private Async Sub btnLaserScanInput_Click(sender As Object, e As EventArgs)
        Dim inputPath As String = If(txtLaserInputPath Is Nothing, "", txtLaserInputPath.Text).Trim()
        If String.IsNullOrWhiteSpace(inputPath) OrElse Not File.Exists(inputPath) Then
            MessageBox.Show(Me, "Seleccione un archivo ASM, PAR o PSM válido.", "Corte láser", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        If String.IsNullOrWhiteSpace(txtLaserOutputFolder.Text) Then
            txtLaserOutputFolder.Text = OutputPathService.BuildDefaultOutputFolder(inputPath)
        End If

        Dim logger As New AppLogger(AddressOf AppendLaserLog)
        Dim service As New LaserCutPreparationService(logger)
        Dim ext As String = Path.GetExtension(inputPath).ToLowerInvariant()

        Try
            txtLaserLog.Clear()
            ResetLaserProgress()
            SetLaserStatus("Escaneando piezas para corte láser...", 10)
            StartLaserOperation(1, "Escaneo")
            lblLaserInputTypeValue.Text = ext.TrimStart("."c).ToUpperInvariant()

            If String.Equals(ext, ".asm", StringComparison.OrdinalIgnoreCase) Then
                Dim items = Await StaComInvoker.Run(Function()
                                                        Return AssemblyComponentService.LoadAssemblyComponentItems(inputPath, True, False, logger)
                                                    End Function).ConfigureAwait(True)
                _laserPieces = service.BuildPieceListFromComponentItems(items, txtLaserOutputFolder.Text.Trim())
                _laserHardware = service.BuildHardwareListFromComponentItems(items)
            Else
                Dim fakeItems As New List(Of AssemblyComponentItem) From {
                    New AssemblyComponentItem With {
                        .FullPath = inputPath,
                        .Kind = If(String.Equals(ext, ".psm", StringComparison.OrdinalIgnoreCase), "PSM", "PAR"),
                        .DisplayName = Path.GetFileName(inputPath),
                        .OccurrenceCount = 1
                    }
                }
                _laserPieces = service.BuildPieceListFromComponentItems(fakeItems, txtLaserOutputFolder.Text.Trim())
                _laserHardware = New List(Of AssemblyHardwareItem)()
            End If

            _laserTotalItems = Math.Max(1, _laserPieces.Count)
            SetLaserStatus("Leyendo espesores y materiales...", 35)

            Await StaComInvoker.Run(Function()
                                        service.FillThicknessesFromDraftsAndModels(_laserPieces, txtLaserOutputFolder.Text.Trim(), False)
                                        Return True
                                    End Function).ConfigureAwait(True)

            For Each piece In _laserPieces
                If piece Is Nothing Then Continue For
                If piece.HasFlatPattern Is Nothing Then
                    piece.HasFlatPattern = If(String.Equals(piece.FileType, "PSM", StringComparison.OrdinalIgnoreCase), True, CType(Nothing, Boolean?))
                End If
                If piece.IsBent Is Nothing AndAlso String.Equals(piece.FileType, "PSM", StringComparison.OrdinalIgnoreCase) Then
                    piece.IsBent = False
                End If
                If piece.ThicknessMm.HasValue AndAlso piece.ThicknessMm.Value > 0 Then
                    If String.IsNullOrWhiteSpace(piece.Status) OrElse String.Equals(piece.Status, "Falta espesor", StringComparison.OrdinalIgnoreCase) Then
                        piece.Status = "Listo"
                    End If
                ElseIf String.IsNullOrWhiteSpace(piece.Status) Then
                    piece.Status = "Falta espesor"
                End If
            Next

            BindLaserGrid()
            SetLaserStatus("Piezas preparadas para revisión.", 100)
            AppendLaserLog("[LASER][SCAN][OK] piezas=" & _laserPieces.Count.ToString(CultureInfo.InvariantCulture) &
                           " hardware=" & _laserHardware.Count.ToString(CultureInfo.InvariantCulture))
        Catch ex As Exception
            SetLaserStatus("Error al escanear piezas.", 0)
            AppendLaserLog("[LASER][SCAN][FAIL] " & ex.Message)
            MessageBox.Show(Me, ex.Message, "Corte láser", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            EndLaserOperation()
        End Try
    End Sub

    Private Sub btnLaserFillMaterial_Click(sender As Object, e As EventArgs)
        If _laserPieces Is Nothing OrElse _laserPieces.Count = 0 Then
            MessageBox.Show(Me, "Primero carga piezas para corte láser.", "Corte láser", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        SyncLaserGridToModel()
        Dim defaultValue As String = "AISI304"
        Dim chosen As String = Microsoft.VisualBasic.Interaction.InputBox(
            "Indica el material a aplicar a las piezas incluidas sin material." & Environment.NewLine &
            "Ejemplos: AISI304, S275JR, S355J2+N, HB400",
            "Rellenar material",
            defaultValue)

        If String.IsNullOrWhiteSpace(chosen) Then Return

        Dim updated As Integer = 0
        For Each piece In _laserPieces
            If piece Is Nothing OrElse Not piece.Include Then Continue For
            If String.IsNullOrWhiteSpace(piece.Material) Then
                piece.Material = chosen.Trim()
                updated += 1
            End If
        Next

        BindLaserGrid()
        AppendLaserLog("[LASER][MATERIAL][FILL] material=" & chosen.Trim() &
                       " piezasActualizadas=" & updated.ToString(CultureInfo.InvariantCulture))
    End Sub

    Private Async Sub btnLaserPrepareDocs_Click(sender As Object, e As EventArgs)
        If _laserPieces Is Nothing OrElse _laserPieces.Count = 0 Then
            MessageBox.Show(Me, "No hay piezas cargadas para preparar la documentación.", "Corte láser", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        SyncLaserGridToModel()

        Dim inputPath As String = If(txtLaserInputPath Is Nothing, "", txtLaserInputPath.Text).Trim()
        Dim outputFolder As String = If(txtLaserOutputFolder Is Nothing, "", txtLaserOutputFolder.Text).Trim()
        If String.IsNullOrWhiteSpace(outputFolder) Then
            outputFolder = OutputPathService.BuildDefaultOutputFolder(inputPath)
            txtLaserOutputFolder.Text = outputFolder
        End If

        If String.IsNullOrWhiteSpace(outputFolder) Then
            MessageBox.Show(Me, "No se ha podido resolver la carpeta de salida.", "Corte láser", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        If Not EnsureLaserThicknesses() Then Return

        Dim logger As New AppLogger(AddressOf AppendLaserLog)
        Dim service As New LaserCutPreparationService(logger)
        Dim includedCount As Integer = _laserPieces.Where(Function(p) p IsNot Nothing AndAlso p.Include).Count()

        Try
            ResetLaserProgress()
            StartLaserOperation(Math.Max(1, includedCount), "Preparando documentación")
            SetLaserStatus("Creando carpeta y listados de corte láser...", 15)

            Dim result = Await Task.Run(Function()
                                            Return service.PrepareLaserDocumentation(_laserPieces, _laserHardware, outputFolder, inputPath)
                                        End Function).ConfigureAwait(True)

            If result Is Nothing OrElse Not result.Success Then
                Throw New InvalidOperationException(If(result Is Nothing, "No se ha generado ningún resultado.", result.ErrorMessage))
            End If

            SetLaserStatus("Documentación generada correctamente.", 100)
            AppendLaserLog("[LASER][GENERATE][OK] carpeta=" & result.OutputFolder)
            If Not String.IsNullOrWhiteSpace(result.ExcelListPath) Then AppendLaserLog("[LASER][LIST][PIECES] " & result.ExcelListPath)
            If Not String.IsNullOrWhiteSpace(result.HardwareListPath) Then AppendLaserLog("[LASER][LIST][HARDWARE] " & result.HardwareListPath)
            If Not String.IsNullOrWhiteSpace(result.BendListPath) Then AppendLaserLog("[LASER][LIST][BEND] " & result.BendListPath)
            OpenOutputLocation(result.OutputFolder, AddressOf AppendLaserLog)
        Catch ex As Exception
            SetLaserStatus("Error al preparar documentación.", 0)
            AppendLaserLog("[LASER][GENERATE][FAIL] " & ex.Message)
            MessageBox.Show(Me, ex.Message, "Corte láser", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            EndLaserOperation()
        End Try
    End Sub

    Private Function EnsureLaserThicknesses() As Boolean
        For Each piece In _laserPieces
            If piece Is Nothing OrElse Not piece.Include Then Continue For
            If piece.ThicknessMm.HasValue AndAlso piece.ThicknessMm.Value > 0 Then Continue For

            Dim proposed As String = If(String.IsNullOrWhiteSpace(piece.ThicknessText), "", piece.ThicknessText)
            Dim answer As String = Microsoft.VisualBasic.Interaction.InputBox(
                "Indica el espesor en mm para la pieza:" & Environment.NewLine & piece.FileNameNoExt,
                "Espesor faltante",
                proposed)
            If String.IsNullOrWhiteSpace(answer) Then
                AppendLaserLog("[LASER][THICKNESS][CANCELLED] file=" & piece.FileName)
                Return False
            End If

            Dim parsed = LaserCutPreparationService.TryParseThicknessMm(answer)
            If Not parsed.HasValue OrElse parsed.Value <= 0 Then
                MessageBox.Show(Me, "Espesor no válido para " & piece.FileNameNoExt, "Corte láser", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return False
            End If

            piece.ThicknessMm = parsed.Value
            piece.ThicknessText = parsed.Value.ToString("0.###", CultureInfo.InvariantCulture)
            If String.IsNullOrWhiteSpace(piece.Status) OrElse String.Equals(piece.Status, "Falta espesor", StringComparison.OrdinalIgnoreCase) Then
                piece.Status = "Listo"
            End If
        Next

        BindLaserGrid()
        Return True
    End Function

    Private Sub BindLaserGrid()
        If dgvLaserPieces Is Nothing Then Return

        dgvLaserPieces.Rows.Clear()
        For index As Integer = 0 To _laserPieces.Count - 1
            Dim piece = _laserPieces(index)
            Dim flatText As String = "?"
            If piece.HasFlatPattern.HasValue Then flatText = If(piece.HasFlatPattern.Value, "Sí", "No")
            Dim bentText As String = "?"
            If piece.IsBent.HasValue Then bentText = If(piece.IsBent.Value, "Sí", "No")
            Dim thicknessText As String = If(piece.ThicknessMm.HasValue,
                                             piece.ThicknessMm.Value.ToString("0.###", CultureInfo.InvariantCulture),
                                             If(piece.ThicknessText, ""))
            Dim rowIndex As Integer = dgvLaserPieces.Rows.Add(
                piece.Include,
                piece.FileNameNoExt,
                piece.FilePath,
                piece.FileType,
                thicknessText,
                If(piece.Material, ""),
                bentText,
                flatText,
                piece.Quantity.ToString(CultureInfo.InvariantCulture),
                piece.Status,
                If(piece.Notes, ""))
            dgvLaserPieces.Rows(rowIndex).Tag = index
        Next

        UpdateLaserSummary()
    End Sub

    Private Sub SyncLaserGridToModel()
        If dgvLaserPieces Is Nothing Then Return

        For Each row As DataGridViewRow In dgvLaserPieces.Rows
            If row Is Nothing OrElse row.IsNewRow OrElse row.Tag Is Nothing Then Continue For
            Dim idx As Integer = CInt(row.Tag)
            If idx < 0 OrElse idx >= _laserPieces.Count Then Continue For

            Dim piece = _laserPieces(idx)
            piece.Include = Convert.ToBoolean(If(row.Cells("colLaserInclude").Value, False))
            piece.ThicknessText = Convert.ToString(row.Cells("colLaserThickness").Value).Trim()
            Dim parsed = LaserCutPreparationService.TryParseThicknessMm(piece.ThicknessText)
            piece.ThicknessMm = If(parsed.HasValue, parsed.Value, CType(Nothing, Double?))
            piece.Material = Convert.ToString(row.Cells("colLaserMaterial").Value).Trim()
            piece.Notes = Convert.ToString(row.Cells("colLaserNotes").Value).Trim()

            Dim qtyText As String = Convert.ToString(row.Cells("colLaserQty").Value).Trim()
            Dim qtyValue As Integer = 0
            If Integer.TryParse(qtyText, qtyValue) AndAlso qtyValue > 0 Then
                piece.Quantity = qtyValue
            End If

            Dim bentValue As String = Convert.ToString(row.Cells("colLaserBent").Value).Trim()
            Select Case bentValue
                Case "Sí"
                    piece.IsBent = True
                Case "No"
                    piece.IsBent = False
                Case Else
                    piece.IsBent = Nothing
            End Select

            If piece.ThicknessMm.HasValue AndAlso piece.ThicknessMm.Value > 0 Then
                If String.IsNullOrWhiteSpace(piece.Status) OrElse String.Equals(piece.Status, "Falta espesor", StringComparison.OrdinalIgnoreCase) Then
                    piece.Status = "Listo"
                End If
            Else
                piece.Status = "Falta espesor"
            End If
        Next

        UpdateLaserSummary()
    End Sub

    Private Sub UpdateLaserSummary()
        If lblLaserSummary Is Nothing Then Return

        Dim included = _laserPieces.Where(Function(p) p IsNot Nothing AndAlso p.Include).ToList()
        Dim totalQty As Integer = included.Sum(Function(p) Math.Max(1, p.Quantity))
        Dim missingThickness As Integer = Enumerable.Count(included, Function(p) Not p.ThicknessMm.HasValue OrElse p.ThicknessMm.Value <= 0)
        Dim psmCount As Integer = Enumerable.Count(included, Function(p) String.Equals(p.FileType, "PSM", StringComparison.OrdinalIgnoreCase))
        Dim parCount As Integer = Enumerable.Count(included, Function(p) String.Equals(p.FileType, "PAR", StringComparison.OrdinalIgnoreCase))

        lblLaserSummary.Text = String.Format(CultureInfo.InvariantCulture,
                                             "Incluidas={0} | Cantidad={1} | PAR={2} | PSM={3} | Espesores pendientes={4} | Hardware/comercial={5}",
                                             included.Count,
                                             totalQty,
                                             parCount,
                                             psmCount,
                                             missingThickness,
                                             _laserHardware.Count)
    End Sub

    Private Sub AppendLaserLog(message As String)
        If txtLaserLog Is Nothing Then Return

        If txtLaserLog.InvokeRequired Then
            txtLaserLog.BeginInvoke(New Action(Of String)(AddressOf AppendLaserLog), message)
            Return
        End If

        txtLaserLog.AppendText(message & Environment.NewLine)
        txtLaserLog.SelectionStart = txtLaserLog.TextLength
        txtLaserLog.ScrollToCaret()
    End Sub

    Private Sub ResetLaserProgress()
        If progressLaser IsNot Nothing Then progressLaser.Value = 0
        _laserCurrentItemIndex = 0
        _laserTotalItems = 0
        _laserCurrentItemName = String.Empty
        _laserStatusBaseText = "Preparado"
        lblLaserTimePiece.Text = "00:00"
        lblLaserTimeTotal.Text = "00:00"
    End Sub

    Private Sub SetLaserStatus(text As String, Optional progressValue As Integer = -1)
        _laserStatusBaseText = If(text, "Preparado")
        If lblLaserStatus IsNot Nothing Then lblLaserStatus.Text = _laserStatusBaseText

        If progressLaser IsNot Nothing AndAlso progressValue >= 0 Then
            Dim normalized As Integer = Math.Max(progressLaser.Minimum, Math.Min(progressLaser.Maximum, progressValue))
            progressLaser.Value = normalized
        End If

        RefreshLaserProgressStatus()
    End Sub

    Private Sub StartLaserOperation(totalItems As Integer, statusBase As String)
        _laserTotalItems = Math.Max(0, totalItems)
        _laserCurrentItemIndex = 0
        _laserCurrentItemName = String.Empty
        _laserStatusBaseText = statusBase
        _laserOperationStopwatch = Stopwatch.StartNew()
        _laserItemStopwatch = Stopwatch.StartNew()
        _laserUiTimer.Start()
        RefreshLaserProgressStatus()
    End Sub

    Private Sub EndLaserOperation()
        If _laserItemStopwatch IsNot Nothing AndAlso _laserItemStopwatch.IsRunning Then _laserItemStopwatch.Stop()
        If _laserOperationStopwatch IsNot Nothing AndAlso _laserOperationStopwatch.IsRunning Then _laserOperationStopwatch.Stop()
        _laserUiTimer.Stop()
        RefreshLaserProgressStatus()
    End Sub

    Private Sub HandleLaserUiTimerTick(sender As Object, e As EventArgs)
        RefreshLaserProgressStatus()
    End Sub

    Private Sub RefreshLaserProgressStatus()
        If lblLaserStatus Is Nothing Then Return

        Dim parts As New List(Of String)()
        If Not String.IsNullOrWhiteSpace(_laserStatusBaseText) Then parts.Add(_laserStatusBaseText)
        If _laserTotalItems > 0 Then
            parts.Add(String.Format(CultureInfo.InvariantCulture, "Piezas {0}/{1}", Math.Min(_laserCurrentItemIndex, _laserTotalItems), _laserTotalItems))
        End If
        If Not String.IsNullOrWhiteSpace(_laserCurrentItemName) Then parts.Add(_laserCurrentItemName)

        lblLaserStatus.Text = String.Join(" | ", parts)
        If lblLaserClock IsNot Nothing Then
            lblLaserClock.Text = Date.Now.ToString("HH:mm:ss", CultureInfo.InvariantCulture)
        End If
        If lblLaserTimePiece IsNot Nothing Then
            lblLaserTimePiece.Text = If(_laserItemStopwatch Is Nothing, "00:00", FormatElapsed(_laserItemStopwatch.Elapsed))
        End If
        If lblLaserTimeTotal IsNot Nothing Then
            lblLaserTimeTotal.Text = If(_laserOperationStopwatch Is Nothing, "00:00", FormatElapsed(_laserOperationStopwatch.Elapsed))
        End If
    End Sub

    Private Sub InitializeConfigurationExtensions()
        If txtConfigAssemblyKeywords IsNot Nothing Then Return

        Dim group As New GroupBox() With {
            .Text = "Palabras tabu para conjuntos / subconjuntos",
            .Left = 12,
            .Top = 140,
            .Width = Math.Max(360, tabConfiguration.ClientSize.Width - 24),
            .Height = 180,
            .Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        }

        txtConfigAssemblyKeywords = New TextBox() With {
            .Multiline = True,
            .ScrollBars = ScrollBars.Vertical,
            .Left = 12,
            .Top = 24,
            .Width = Math.Max(220, group.ClientSize.Width - 124),
            .Height = 112,
            .Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        }
        btnConfigSaveKeywords = New Button() With {
            .Text = "Guardar / aplicar",
            .Left = Math.Max(230, group.ClientSize.Width - 104),
            .Top = 24,
            .Width = 92,
            .Height = 28,
            .Anchor = AnchorStyles.Top Or AnchorStyles.Right
        }
        Dim helpLabel As New Label() With {
            .Text = "Una palabra por línea. Se usan para auto-desmarcar piezas al escanear ASM.",
            .Left = 12,
            .Top = 144,
            .Width = group.ClientSize.Width - 24,
            .Height = 24,
            .Anchor = AnchorStyles.Left Or AnchorStyles.Right Or AnchorStyles.Bottom
        }

        txtConfigAssemblyKeywords.Text = String.Join(Environment.NewLine, _defaultAssemblyExcludeKeywords)
        group.Controls.Add(txtConfigAssemblyKeywords)
        group.Controls.Add(btnConfigSaveKeywords)
        group.Controls.Add(helpLabel)
        tabConfiguration.Controls.Add(group)

        AddHandler btnConfigSaveKeywords.Click,
            Sub()
                If txtAssemblyKeywords IsNot Nothing Then
                    txtAssemblyKeywords.Text = txtConfigAssemblyKeywords.Text
                End If
                AppendAssemblyLog("[ASM][CONFIG][KEYWORDS][SAVE] Lista actualizada desde configuración.")
                MessageBox.Show(Me, "Palabras tabu actualizadas.", "Configuración", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End Sub
    End Sub

    Private Sub InitializeEspiraTab()
        If _tabEspira IsNot Nothing Then Return

        _tabEspira = New TabPage("Espira") With {.UseVisualStyleBackColor = True}
        Dim root As New TableLayoutPanel() With {
            .Dock = DockStyle.Fill,
            .ColumnCount = 1,
            .RowCount = 3,
            .Padding = New Padding(12)
        }
        root.RowStyles.Add(New RowStyle(SizeType.Absolute, 52.0F))
        root.RowStyles.Add(New RowStyle(SizeType.Absolute, 80.0F))
        root.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))

        Dim title As New Label() With {
            .Text = "Integración de EspiraConrad_Automatización",
            .Dock = DockStyle.Fill,
            .Font = New Font(Me.Font, FontStyle.Bold),
            .TextAlign = ContentAlignment.MiddleLeft
        }

        Dim buttons As New FlowLayoutPanel() With {
            .Dock = DockStyle.Fill,
            .FlowDirection = FlowDirection.LeftToRight,
            .WrapContents = False,
            .Padding = New Padding(0, 10, 0, 0)
        }
        btnEspiraOpenProject = New Button() With {.Text = "Abrir proyecto Espira", .AutoSize = True}
        btnEspiraOpenFolder = New Button() With {.Text = "Abrir carpeta Espira", .AutoSize = True}
        buttons.Controls.Add(btnEspiraOpenProject)
        buttons.Controls.Add(btnEspiraOpenFolder)

        txtEspiraInfo = New RichTextBox() With {
            .Dock = DockStyle.Fill,
            .ReadOnly = True,
            .Text = "Ruta del proyecto:" & Environment.NewLine &
                    "C:\Users\eduso\source\repos\EspiraConrad_Automatizacion\EspiraConrad_Automatizacion" & Environment.NewLine & Environment.NewLine &
                    "La pestaña ya queda integrada en la GUI general para continuar el siguiente paso sin perder estructura. " &
                    "Desde aquí dejamos acceso directo al proyecto y a su carpeta para seguir con la migración operativa."
        }

        root.Controls.Add(title, 0, 0)
        root.Controls.Add(buttons, 0, 1)
        root.Controls.Add(txtEspiraInfo, 0, 2)
        _tabEspira.Controls.Add(root)

        AddHandler btnEspiraOpenProject.Click,
            Sub()
                Dim projectPath As String = "C:\Users\eduso\source\repos\EspiraConrad_Automatizacion\EspiraConrad_Automatizacion\EspiraConrad_Automatizacion.slnx"
                Try
                    Process.Start(projectPath)
                Catch ex As Exception
                    MessageBox.Show(Me, ex.Message, "Espira", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                End Try
            End Sub

        AddHandler btnEspiraOpenFolder.Click,
            Sub()
                Dim folderPath As String = "C:\Users\eduso\source\repos\EspiraConrad_Automatizacion\EspiraConrad_Automatizacion"
                Try
                    Process.Start("explorer.exe", """" & folderPath & """")
                Catch ex As Exception
                    MessageBox.Show(Me, ex.Message, "Espira", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                End Try
            End Sub

        tabMain.TabPages.Add(_tabEspira)
    End Sub
End Class
