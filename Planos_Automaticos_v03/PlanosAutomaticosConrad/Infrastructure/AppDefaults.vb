Imports System.IO

Public NotInheritable Class AppDefaults
    Private Sub New()
    End Sub

    Public Const TemplateRoot As String = "C:\Program Files\Siemens\Solid Edge 2026\Template\Conrad\"
    Public Const DefaultOutputFolderName As String = "OUT_DFT"

    Public Shared ReadOnly Property DefaultA3Template As String
        Get
            Return Path.Combine(TemplateRoot, "A3 Plantilla.dft")
        End Get
    End Property

    Public Shared ReadOnly Property DefaultA4Template As String
        Get
            Return Path.Combine(TemplateRoot, "A4 Plantilla.dft")
        End Get
    End Property

    Public Shared ReadOnly Property DefaultA2Template As String
        Get
            Return Path.Combine(TemplateRoot, "A2 Plantilla.dft")
        End Get
    End Property

    Public Shared ReadOnly Property DefaultA1Template As String
        Get
            Return Path.Combine(TemplateRoot, "A1 Plantilla.dft")
        End Get
    End Property

    Public Shared ReadOnly Property DefaultCleanTemplate As String
        Get
            Return Path.Combine(TemplateRoot, "DXF_LIMPIO.dft")
        End Get
    End Property
End Class
