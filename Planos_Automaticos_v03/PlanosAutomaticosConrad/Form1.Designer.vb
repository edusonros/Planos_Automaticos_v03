<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form reemplaza a Dispose para limpiar la lista de componentes.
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

    'Requerido por el Diseñador de Windows Forms
    Private components As System.ComponentModel.IContainer

    'NOTA: el Diseñador de Windows Forms necesita el siguiente procedimiento
    'Se puede modificar usando el Diseñador de Windows Forms.
    'No lo modifique con el editor de código.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.btnTestSolidEdgeConnection = New System.Windows.Forms.Button()
        Me.txtConnectionLog = New System.Windows.Forms.RichTextBox()
        Me.SuspendLayout()
        '
        'btnTestSolidEdgeConnection
        '
        Me.btnTestSolidEdgeConnection.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnTestSolidEdgeConnection.Location = New System.Drawing.Point(12, 12)
        Me.btnTestSolidEdgeConnection.Name = "btnTestSolidEdgeConnection"
        Me.btnTestSolidEdgeConnection.Size = New System.Drawing.Size(776, 32)
        Me.btnTestSolidEdgeConnection.TabIndex = 0
        Me.btnTestSolidEdgeConnection.Text = "Probar conexión Solid Edge"
        Me.btnTestSolidEdgeConnection.UseVisualStyleBackColor = True
        '
        'txtConnectionLog
        '
        Me.txtConnectionLog.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.txtConnectionLog.Location = New System.Drawing.Point(12, 56)
        Me.txtConnectionLog.Name = "txtConnectionLog"
        Me.txtConnectionLog.ReadOnly = True
        Me.txtConnectionLog.ScrollBars = System.Windows.Forms.RichTextBoxScrollBars.Vertical
        Me.txtConnectionLog.Size = New System.Drawing.Size(776, 382)
        Me.txtConnectionLog.TabIndex = 1
        Me.txtConnectionLog.Text = ""
        '
        'Form1
        '
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.txtConnectionLog)
        Me.Controls.Add(Me.btnTestSolidEdgeConnection)
        Me.MinimumSize = New System.Drawing.Size(520, 320)
        Me.Name = "Form1"
        Me.Text = "Prueba conexión Solid Edge"
        Me.ResumeLayout(False)
    End Sub

    Friend WithEvents btnTestSolidEdgeConnection As System.Windows.Forms.Button
    Friend WithEvents txtConnectionLog As System.Windows.Forms.RichTextBox
End Class
