Imports System.IO

Public Class Form1
    Private _outputFolderSelectedManually As Boolean
    Private _updatingOutputFolder As Boolean

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        txtTemplateDftPath.Text = AppDefaults.DefaultA3Template
        txtCleanTemplateDftPath.Text = AppDefaults.DefaultCleanTemplate

        WarnIfMissingDefaultTemplate("Plantilla A3", AppDefaults.DefaultA3Template)
        WarnIfMissingDefaultTemplate("Plantilla A4", AppDefaults.DefaultA4Template)
        WarnIfMissingDefaultTemplate("Plantilla A2", AppDefaults.DefaultA2Template)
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

            If dialog.ShowDialog(Me) = DialogResult.OK Then
                txtModelPath.Text = dialog.FileName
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

        SetProgress(10, "Validando modelo seleccionado...")
        Dim hasWarnings As Boolean = False
        If Not IsValidSolidEdgeModelPath(txtModelPath.Text.Trim()) Then
            hasWarnings = True
            AppendLog("[WARN] Selecciona un modelo PAR/PSM/ASM existente.")
        End If

        If String.IsNullOrWhiteSpace(txtTemplateDftPath.Text) OrElse Not File.Exists(txtTemplateDftPath.Text.Trim()) Then
            hasWarnings = True
            AppendLog("[WARN] Selecciona una plantilla DFT existente.")
        End If

        SetProgress(35, "Calculando carpeta de salida...")
        RecalculateOutputPaths(forceOutputFolder:=False)

        SetProgress(60, "Calculando nombre DFT seguro...")
        RecalculateDraftPreview()

        SetProgress(85, "Comprobando numeración disponible...")
        AppendLog("Fase actual: solo previsualizacion de rutas. No se crea ningun DFT.")
        AppendLog("Modelo=" & txtModelPath.Text.Trim())
        AppendLog("Plantilla DFT=" & txtTemplateDftPath.Text.Trim())
        AppendLog("Plantilla limpia=" & txtCleanTemplateDftPath.Text.Trim())
        AppendLog("Carpeta salida=" & txtOutputFolder.Text.Trim())
        AppendLog("Futuro DFT seguro=" & txtDraftOutputPreview.Text.Trim())
        AppendLog("AllowOverwrite=False")
        AppendLog("AskBeforeOverwrite=True")

        If hasWarnings Then
            SetProgress(100, "Previsualización finalizada con avisos")
        Else
            SetProgress(100, "Previsualización de rutas finalizada")
        End If
    End Sub

    Private Sub RecalculateOutputPaths(forceOutputFolder As Boolean)
        Dim modelPath As String = txtModelPath.Text.Trim()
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
        txtDraftOutputPreview.Text = OutputPathService.BuildDraftOutputPath(txtModelPath.Text.Trim(), txtOutputFolder.Text.Trim())
    End Sub

    Private Function IsValidSolidEdgeModelPath(modelPath As String) As Boolean
        If String.IsNullOrWhiteSpace(modelPath) OrElse Not File.Exists(modelPath) Then Return False

        Dim extension As String = Path.GetExtension(modelPath).ToLowerInvariant()
        Return extension = ".par" OrElse extension = ".psm" OrElse extension = ".asm"
    End Function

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
