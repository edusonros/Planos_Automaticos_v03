<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form1
    Inherits System.Windows.Forms.Form

    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    Private components As System.ComponentModel.IContainer

    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.btnTestSolidEdgeConnection = New System.Windows.Forms.Button()
        Me.lblTemplatePath = New System.Windows.Forms.Label()
        Me.txtTemplateDftPath = New System.Windows.Forms.TextBox()
        Me.btnSelectTemplate = New System.Windows.Forms.Button()
        Me.lblCleanTemplate = New System.Windows.Forms.Label()
        Me.txtCleanTemplateDftPath = New System.Windows.Forms.TextBox()
        Me.lblOutputFolder = New System.Windows.Forms.Label()
        Me.txtOutputFolder = New System.Windows.Forms.TextBox()
        Me.btnSelectOutputFolder = New System.Windows.Forms.Button()
        Me.lblModelPath = New System.Windows.Forms.Label()
        Me.txtModelPath = New System.Windows.Forms.TextBox()
        Me.btnSelectModel = New System.Windows.Forms.Button()
        Me.lblDraftPreview = New System.Windows.Forms.Label()
        Me.txtDraftOutputPreview = New System.Windows.Forms.TextBox()
        Me.btnCreateEmptyDft = New System.Windows.Forms.Button()
        Me.lblProgressStatus = New System.Windows.Forms.Label()
        Me.progressMain = New System.Windows.Forms.ProgressBar()
        Me.txtConnectionLog = New System.Windows.Forms.RichTextBox()
        Me.SuspendLayout()
        '
        'btnTestSolidEdgeConnection
        '
        Me.btnTestSolidEdgeConnection.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnTestSolidEdgeConnection.Location = New System.Drawing.Point(12, 12)
        Me.btnTestSolidEdgeConnection.Name = "btnTestSolidEdgeConnection"
        Me.btnTestSolidEdgeConnection.Size = New System.Drawing.Size(860, 30)
        Me.btnTestSolidEdgeConnection.TabIndex = 0
        Me.btnTestSolidEdgeConnection.Text = "Probar conexion Solid Edge"
        Me.btnTestSolidEdgeConnection.UseVisualStyleBackColor = True
        '
        'lblTemplatePath
        '
        Me.lblTemplatePath.AutoSize = True
        Me.lblTemplatePath.Location = New System.Drawing.Point(12, 58)
        Me.lblTemplatePath.Name = "lblTemplatePath"
        Me.lblTemplatePath.Size = New System.Drawing.Size(69, 13)
        Me.lblTemplatePath.TabIndex = 1
        Me.lblTemplatePath.Text = "Plantilla DFT"
        '
        'txtTemplateDftPath
        '
        Me.txtTemplateDftPath.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.txtTemplateDftPath.Location = New System.Drawing.Point(142, 55)
        Me.txtTemplateDftPath.Name = "txtTemplateDftPath"
        Me.txtTemplateDftPath.Size = New System.Drawing.Size(649, 20)
        Me.txtTemplateDftPath.TabIndex = 2
        '
        'btnSelectTemplate
        '
        Me.btnSelectTemplate.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnSelectTemplate.Location = New System.Drawing.Point(797, 53)
        Me.btnSelectTemplate.Name = "btnSelectTemplate"
        Me.btnSelectTemplate.Size = New System.Drawing.Size(75, 23)
        Me.btnSelectTemplate.TabIndex = 3
        Me.btnSelectTemplate.Text = "Seleccionar"
        Me.btnSelectTemplate.UseVisualStyleBackColor = True
        '
        'lblCleanTemplate
        '
        Me.lblCleanTemplate.AutoSize = True
        Me.lblCleanTemplate.Location = New System.Drawing.Point(12, 86)
        Me.lblCleanTemplate.Name = "lblCleanTemplate"
        Me.lblCleanTemplate.Size = New System.Drawing.Size(76, 13)
        Me.lblCleanTemplate.TabIndex = 4
        Me.lblCleanTemplate.Text = "Plantilla limpia"
        '
        'txtCleanTemplateDftPath
        '
        Me.txtCleanTemplateDftPath.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.txtCleanTemplateDftPath.Location = New System.Drawing.Point(142, 83)
        Me.txtCleanTemplateDftPath.Name = "txtCleanTemplateDftPath"
        Me.txtCleanTemplateDftPath.Size = New System.Drawing.Size(730, 20)
        Me.txtCleanTemplateDftPath.TabIndex = 5
        '
        'lblOutputFolder
        '
        Me.lblOutputFolder.AutoSize = True
        Me.lblOutputFolder.Location = New System.Drawing.Point(12, 142)
        Me.lblOutputFolder.Name = "lblOutputFolder"
        Me.lblOutputFolder.Size = New System.Drawing.Size(86, 13)
        Me.lblOutputFolder.TabIndex = 9
        Me.lblOutputFolder.Text = "Carpeta de salida"
        '
        'txtOutputFolder
        '
        Me.txtOutputFolder.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.txtOutputFolder.Location = New System.Drawing.Point(142, 139)
        Me.txtOutputFolder.Name = "txtOutputFolder"
        Me.txtOutputFolder.Size = New System.Drawing.Size(649, 20)
        Me.txtOutputFolder.TabIndex = 10
        '
        'btnSelectOutputFolder
        '
        Me.btnSelectOutputFolder.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnSelectOutputFolder.Location = New System.Drawing.Point(797, 137)
        Me.btnSelectOutputFolder.Name = "btnSelectOutputFolder"
        Me.btnSelectOutputFolder.Size = New System.Drawing.Size(75, 23)
        Me.btnSelectOutputFolder.TabIndex = 11
        Me.btnSelectOutputFolder.Text = "Seleccionar"
        Me.btnSelectOutputFolder.UseVisualStyleBackColor = True
        '
        'lblModelPath
        '
        Me.lblModelPath.AutoSize = True
        Me.lblModelPath.Location = New System.Drawing.Point(12, 114)
        Me.lblModelPath.Name = "lblModelPath"
        Me.lblModelPath.Size = New System.Drawing.Size(64, 13)
        Me.lblModelPath.TabIndex = 6
        Me.lblModelPath.Text = "Modelo SE"
        '
        'txtModelPath
        '
        Me.txtModelPath.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.txtModelPath.Location = New System.Drawing.Point(142, 111)
        Me.txtModelPath.Name = "txtModelPath"
        Me.txtModelPath.Size = New System.Drawing.Size(649, 20)
        Me.txtModelPath.TabIndex = 7
        '
        'btnSelectModel
        '
        Me.btnSelectModel.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnSelectModel.Location = New System.Drawing.Point(797, 109)
        Me.btnSelectModel.Name = "btnSelectModel"
        Me.btnSelectModel.Size = New System.Drawing.Size(75, 23)
        Me.btnSelectModel.TabIndex = 8
        Me.btnSelectModel.Text = "Seleccionar"
        Me.btnSelectModel.UseVisualStyleBackColor = True
        '
        'lblDraftPreview
        '
        Me.lblDraftPreview.AutoSize = True
        Me.lblDraftPreview.Location = New System.Drawing.Point(12, 170)
        Me.lblDraftPreview.Name = "lblDraftPreview"
        Me.lblDraftPreview.Size = New System.Drawing.Size(93, 13)
        Me.lblDraftPreview.TabIndex = 12
        Me.lblDraftPreview.Text = "Futuro DFT seguro"
        '
        'txtDraftOutputPreview
        '
        Me.txtDraftOutputPreview.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.txtDraftOutputPreview.Location = New System.Drawing.Point(142, 167)
        Me.txtDraftOutputPreview.Name = "txtDraftOutputPreview"
        Me.txtDraftOutputPreview.ReadOnly = True
        Me.txtDraftOutputPreview.BackColor = System.Drawing.SystemColors.ControlLight
        Me.txtDraftOutputPreview.Size = New System.Drawing.Size(730, 20)
        Me.txtDraftOutputPreview.TabIndex = 13
        '
        'btnCreateEmptyDft
        '
        Me.btnCreateEmptyDft.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnCreateEmptyDft.Location = New System.Drawing.Point(12, 199)
        Me.btnCreateEmptyDft.Name = "btnCreateEmptyDft"
        Me.btnCreateEmptyDft.Size = New System.Drawing.Size(860, 30)
        Me.btnCreateEmptyDft.TabIndex = 14
        Me.btnCreateEmptyDft.Text = "Crear DFT con vistas y Part List"
        Me.btnCreateEmptyDft.UseVisualStyleBackColor = True
        '
        'lblProgressStatus
        '
        Me.lblProgressStatus.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblProgressStatus.Location = New System.Drawing.Point(12, 239)
        Me.lblProgressStatus.Name = "lblProgressStatus"
        Me.lblProgressStatus.Size = New System.Drawing.Size(860, 18)
        Me.lblProgressStatus.TabIndex = 15
        Me.lblProgressStatus.Text = "Preparado"
        '
        'progressMain
        '
        Me.progressMain.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.progressMain.Location = New System.Drawing.Point(12, 260)
        Me.progressMain.Maximum = 100
        Me.progressMain.Minimum = 0
        Me.progressMain.Name = "progressMain"
        Me.progressMain.Size = New System.Drawing.Size(860, 18)
        Me.progressMain.TabIndex = 16
        Me.progressMain.Value = 0
        '
        'txtConnectionLog
        '
        Me.txtConnectionLog.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.txtConnectionLog.Location = New System.Drawing.Point(12, 290)
        Me.txtConnectionLog.Name = "txtConnectionLog"
        Me.txtConnectionLog.ReadOnly = True
        Me.txtConnectionLog.ScrollBars = System.Windows.Forms.RichTextBoxScrollBars.Vertical
        Me.txtConnectionLog.Size = New System.Drawing.Size(860, 208)
        Me.txtConnectionLog.TabIndex = 17
        Me.txtConnectionLog.Text = ""
        '
        'Form1
        '
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(884, 510)
        Me.Controls.Add(Me.txtConnectionLog)
        Me.Controls.Add(Me.progressMain)
        Me.Controls.Add(Me.lblProgressStatus)
        Me.Controls.Add(Me.btnCreateEmptyDft)
        Me.Controls.Add(Me.txtDraftOutputPreview)
        Me.Controls.Add(Me.lblDraftPreview)
        Me.Controls.Add(Me.btnSelectModel)
        Me.Controls.Add(Me.txtModelPath)
        Me.Controls.Add(Me.lblModelPath)
        Me.Controls.Add(Me.btnSelectOutputFolder)
        Me.Controls.Add(Me.txtOutputFolder)
        Me.Controls.Add(Me.lblOutputFolder)
        Me.Controls.Add(Me.txtCleanTemplateDftPath)
        Me.Controls.Add(Me.lblCleanTemplate)
        Me.Controls.Add(Me.btnSelectTemplate)
        Me.Controls.Add(Me.txtTemplateDftPath)
        Me.Controls.Add(Me.lblTemplatePath)
        Me.Controls.Add(Me.btnTestSolidEdgeConnection)
        Me.MinimumSize = New System.Drawing.Size(760, 500)
        Me.Name = "Form1"
        Me.Text = "Pruebas Solid Edge"
        Me.ResumeLayout(False)
        Me.PerformLayout()
    End Sub

    Friend WithEvents btnTestSolidEdgeConnection As System.Windows.Forms.Button
    Friend WithEvents lblTemplatePath As System.Windows.Forms.Label
    Friend WithEvents txtTemplateDftPath As System.Windows.Forms.TextBox
    Friend WithEvents btnSelectTemplate As System.Windows.Forms.Button
    Friend WithEvents lblCleanTemplate As System.Windows.Forms.Label
    Friend WithEvents txtCleanTemplateDftPath As System.Windows.Forms.TextBox
    Friend WithEvents lblOutputFolder As System.Windows.Forms.Label
    Friend WithEvents txtOutputFolder As System.Windows.Forms.TextBox
    Friend WithEvents btnSelectOutputFolder As System.Windows.Forms.Button
    Friend WithEvents lblModelPath As System.Windows.Forms.Label
    Friend WithEvents txtModelPath As System.Windows.Forms.TextBox
    Friend WithEvents btnSelectModel As System.Windows.Forms.Button
    Friend WithEvents lblDraftPreview As System.Windows.Forms.Label
    Friend WithEvents txtDraftOutputPreview As System.Windows.Forms.TextBox
    Friend WithEvents btnCreateEmptyDft As System.Windows.Forms.Button
    Friend WithEvents lblProgressStatus As System.Windows.Forms.Label
    Friend WithEvents progressMain As System.Windows.Forms.ProgressBar
    Friend WithEvents txtConnectionLog As System.Windows.Forms.RichTextBox
End Class
