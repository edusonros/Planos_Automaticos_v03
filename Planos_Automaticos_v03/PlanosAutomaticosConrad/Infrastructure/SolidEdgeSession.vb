Public Class SolidEdgeSession
    Private ReadOnly _logger As AppLogger

    Public Sub New()
        Me.New(Nothing)
    End Sub

    Public Sub New(logger As AppLogger)
        _logger = If(logger, New AppLogger())
    End Sub

    Public Property IsConnected As Boolean

    Public Function Connect(visible As Boolean) As Boolean
        ' TODO: En fase COM, intentar primero Marshal.GetActiveObject("SolidEdge.Application").
        ' TODO: Si no hay instancia activa, crear una con CreateObject("SolidEdge.Application").
        ' TODO: Aplicar la visibilidad solicitada y guardar la referencia COM de la aplicacion.
        IsConnected = False
        _logger.Warn("TODO: conexion COM con Solid Edge pendiente de implementacion.")
        Return False
    End Function

    Public Sub Disconnect()
        ' TODO: En fase COM, liberar referencias con Marshal.ReleaseComObject cuando corresponda.
        IsConnected = False
    End Sub
End Class
