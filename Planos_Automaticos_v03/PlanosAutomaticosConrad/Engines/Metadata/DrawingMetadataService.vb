Option Strict Off

Imports System.Globalization
Imports System.IO
Imports System.Runtime.InteropServices
Imports System.Text.RegularExpressions

Public NotInheritable Class DrawingMetadataService
    Private Sub New()
    End Sub

    Public Shared Function TryLoadMetadataFromModelFile(modelPath As String,
                                                        showSe As Boolean,
                                                        logger As AppLogger,
                                                        ByRef data As DrawingMetadataInput) As Boolean
        data = New DrawingMetadataInput()
        If String.IsNullOrWhiteSpace(modelPath) OrElse Not File.Exists(modelPath) Then Return False

        Dim session As New SolidEdgeSession(logger)
        Dim doc As Object = Nothing

        Try
            OleMessageFilter.Register()
            If Not session.Connect(showSe) Then Return False

            logger.Log("[METADATA][MODEL][OPEN][TRY] " & modelPath)
            doc = CallByName(CallByName(session.ApplicationObject, "Documents", CallType.Get), "Open", CallType.Method, modelPath)
            logger.Log("[METADATA][MODEL][OPEN][OK]")

            Dim ext As String = Path.GetExtension(modelPath).ToLowerInvariant()
            PopulateCommonTitleBlockFields(doc, modelPath, data, logger, "modelo")

            If ext = ".asm" Then
                ClearPartListFields(data)
            Else
                PopulatePartListFieldsFromDocument(doc, modelPath, data, logger, "modelo")
            End If

            Return True
        Catch ex As Exception
            logger.Error("[METADATA][MODEL][FAIL] " & ex.Message)
            Return False
        Finally
            TryCloseDocument(doc, False, logger)
            session.Disconnect()
            Try
                OleMessageFilter.Revoke()
            Catch
            End Try
        End Try
    End Function

    Public Shared Function TryLoadMetadataFromDraftPath(dftPath As String,
                                                        showSe As Boolean,
                                                        logger As AppLogger,
                                                        ByRef data As DrawingMetadataInput) As Boolean
        data = New DrawingMetadataInput()
        If String.IsNullOrWhiteSpace(dftPath) OrElse Not File.Exists(dftPath) Then Return False
        If Not String.Equals(Path.GetExtension(dftPath), ".dft", StringComparison.OrdinalIgnoreCase) Then Return False

        Dim session As New SolidEdgeSession(logger)
        Dim draftDoc As Object = Nothing

        Try
            OleMessageFilter.Register()
            If Not session.Connect(showSe) Then Return False

            logger.Log("[METADATA][DFT][OPEN][TRY] " & dftPath)
            draftDoc = CallByName(CallByName(session.ApplicationObject, "Documents", CallType.Get), "Open", CallType.Method, dftPath)
            logger.Log("[METADATA][DFT][OPEN][OK]")

            PopulateCommonTitleBlockFields(draftDoc, dftPath, data, logger, "DFT")
            PopulatePartListFieldsFromDocument(draftDoc, dftPath, data, logger, "DFT")

            Dim linkedModelPath As String = TryGetPrimaryLinkedModelFullPath(draftDoc)
            data.LinkedModelPath = linkedModelPath
            If Not String.IsNullOrWhiteSpace(linkedModelPath) AndAlso File.Exists(linkedModelPath) Then
                Dim linkedData As DrawingMetadataInput = Nothing
                If TryLoadMetadataFromModelFile(linkedModelPath, showSe, logger, linkedData) AndAlso linkedData IsNot Nothing Then
                    FillEmptyFieldsFromModel(data, linkedData)
                End If
            End If

            Return True
        Catch ex As Exception
            logger.Error("[METADATA][DFT][FAIL] " & ex.Message)
            Return False
        Finally
            TryCloseDocument(draftDoc, False, logger)
            session.Disconnect()
            Try
                OleMessageFilter.Revoke()
            Catch
            End Try
        End Try
    End Function

    Public Shared Function ApplyMetadataToDraftAndLinkedModel(dftPath As String,
                                                              metadata As DrawingMetadataInput,
                                                              fallbackModelPath As String,
                                                              showSe As Boolean,
                                                              logger As AppLogger) As Boolean
        If String.IsNullOrWhiteSpace(dftPath) OrElse Not File.Exists(dftPath) OrElse metadata Is Nothing Then Return False

        Dim session As New SolidEdgeSession(logger)
        Dim draftDoc As Object = Nothing
        Dim modelDoc As Object = Nothing

        Try
            OleMessageFilter.Register()
            If Not session.Connect(showSe) Then Return False

            draftDoc = CallByName(CallByName(session.ApplicationObject, "Documents", CallType.Get), "Open", CallType.Method, dftPath)
            logger.Log("[METADATA][APPLY][DFT_OPEN][OK] " & dftPath)

            Dim modelPath As String = TryGetPrimaryLinkedModelFullPath(draftDoc)
            If String.IsNullOrWhiteSpace(modelPath) Then modelPath = fallbackModelPath

            If Not String.IsNullOrWhiteSpace(modelPath) AndAlso File.Exists(modelPath) Then
                Try
                    modelDoc = CallByName(CallByName(session.ApplicationObject, "Documents", CallType.Get), "Open", CallType.Method, modelPath)
                    logger.Log("[METADATA][APPLY][MODEL_OPEN][OK] " & modelPath)
                Catch exOpenModel As Exception
                    logger.Warn("[METADATA][APPLY][MODEL_OPEN][WARN] " & exOpenModel.Message)
                    modelDoc = Nothing
                End Try
            End If

            ApplyTitleBlockProperties(draftDoc, metadata, logger)
            ApplyPartListProperties(draftDoc, metadata, logger)

            If modelDoc IsNot Nothing Then
                ApplyModelProperties(modelDoc, metadata, logger)
                TrySaveDocument(modelDoc, logger)
            End If

            TrySaveDocument(draftDoc, logger)
            logger.Log("[METADATA][APPLY][OK]")
            Return True
        Catch ex As Exception
            logger.Error("[METADATA][APPLY][FAIL] " & ex.Message)
            Return False
        Finally
            TryCloseDocument(modelDoc, True, logger)
            TryCloseDocument(draftDoc, True, logger)
            session.Disconnect()
            Try
                OleMessageFilter.Revoke()
            Catch
            End Try
        End Try
    End Function

    Public Shared Function InferPedidoFromPath(inputPath As String, logger As AppLogger) As String
        If String.IsNullOrWhiteSpace(inputPath) Then Return String.Empty

        Dim folder As String = String.Empty
        Try
            folder = Path.GetFileName(Path.GetDirectoryName(inputPath))
        Catch
            folder = String.Empty
        End Try

        Dim candidates As String() = {folder, Path.GetFileNameWithoutExtension(inputPath)}
        For Each candidate In candidates
            If String.IsNullOrWhiteSpace(candidate) Then Continue For
            If Regex.IsMatch(candidate, "\d{3,}[-_]\d{2,}[-_]\d{2,}", RegexOptions.IgnoreCase) Then
                If logger IsNot Nothing Then logger.Log("[METADATA][PEDIDO][INFERRED] " & candidate)
                Return candidate
            End If
        Next

        Return String.Empty
    End Function

    Public Shared Function InferPlanoFromFileName(filePath As String) As String
        If String.IsNullOrWhiteSpace(filePath) Then Return String.Empty

        Dim name As String = String.Empty
        Try
            name = Path.GetFileNameWithoutExtension(filePath).Trim()
        Catch
            Return String.Empty
        End Try

        If name.Length = 0 Then Return String.Empty
        Dim sp As Integer = name.IndexOfAny(New Char() {" "c, ControlChars.Tab})
        If sp > 0 Then Return name.Substring(0, sp).TrimEnd()
        Return name
    End Function

    Public Shared Function InferDenominacionListaFromFileName(filePath As String) As String
        If String.IsNullOrWhiteSpace(filePath) Then Return String.Empty

        Dim name As String = String.Empty
        Try
            name = Path.GetFileNameWithoutExtension(filePath).Trim()
        Catch
            Return String.Empty
        End Try

        If name.Length = 0 Then Return String.Empty
        Dim sp As Integer = name.IndexOfAny(New Char() {" "c, ControlChars.Tab})
        If sp < 0 OrElse sp >= name.Length - 1 Then Return String.Empty
        Return name.Substring(sp + 1).Trim()
    End Function

    Private Shared Sub PopulateCommonTitleBlockFields(doc As Object,
                                                      sourcePath As String,
                                                      data As DrawingMetadataInput,
                                                      logger As AppLogger,
                                                      sourceTag As String)
        data.Cliente = FirstNonEmpty(
            GetDocumentProperty(doc, "DocumentSummaryInformation", {"Company", "Empresa"}),
            GetDocumentProperty(doc, "Custom", {"Cliente", "Client", "Empresa"}))
        data.ClienteSource = If(String.IsNullOrWhiteSpace(data.Cliente), "vacío", sourceTag)

        data.Proyecto = FirstNonEmpty(
            GetDocumentProperty(doc, "ProjectInformation", {"Project Name", "Project", "Nombre de proyecto"}),
            GetDocumentProperty(doc, "Custom", {"Proyecto", "PROYECTO"}))
        data.ProyectoSource = If(String.IsNullOrWhiteSpace(data.Proyecto), "vacío", sourceTag)

        data.Pedido = FirstNonEmpty(
            GetDocumentProperty(doc, "Custom", {"Pedido", "PEDIDO", "Order", "ORDER"}))
        If String.IsNullOrWhiteSpace(data.Pedido) Then
            data.Pedido = InferPedidoFromPath(sourcePath, logger)
            data.PedidoSource = If(String.IsNullOrWhiteSpace(data.Pedido), "vacío", "Inferido (carpeta o nombre de archivo)")
        Else
            data.PedidoSource = sourceTag
        End If

        data.Plano = FirstNonEmpty(
            GetDocumentProperty(doc, "ProjectInformation", {"Document Number", "Número de documento", "Part Number", "Número de pieza"}),
            GetDocumentProperty(doc, "Custom", {"Plano", "CODIGO", "Codigo", "Numero de plano", "Número de plano"}))
        If String.IsNullOrWhiteSpace(data.Plano) Then
            data.Plano = InferPlanoFromFileName(sourcePath)
            data.PlanoSource = If(String.IsNullOrWhiteSpace(data.Plano), "vacío", "calculado (nombre fichero)")
        Else
            data.PlanoSource = sourceTag
        End If

        data.Titulo = FirstNonEmpty(
            GetDocumentProperty(doc, "SummaryInformation", {"Subject", "Title", "Document Title", "Título", "Titulo"}),
            GetDocumentProperty(doc, "Custom", {"Titulo", "Título"}))
        data.TituloSource = If(String.IsNullOrWhiteSpace(data.Titulo), "vacío", sourceTag)

        data.Revision = FirstNonEmpty(
            GetDocumentProperty(doc, "SummaryInformation", {"Número de revisión", "Revision Number", "Revision", "Revisión"}),
            GetDocumentProperty(doc, "ProjectInformation", {"Revision", "Revision Number", "Revisión"}),
            GetDocumentProperty(doc, "Custom", {"Revision", "Revisión"}))
        data.RevisionSource = If(String.IsNullOrWhiteSpace(data.Revision), "vacío", sourceTag)

        data.Autor = FirstNonEmpty(
            GetDocumentProperty(doc, "SummaryInformation", {"Author", "Autor"}),
            GetDocumentProperty(doc, "Custom", {"Autor"}))
        data.AutorSource = If(String.IsNullOrWhiteSpace(data.Autor), "vacío", sourceTag)

        Dim fechaTxt As String = FirstNonEmpty(
            GetDocumentProperty(doc, "Custom", {"FechaPlano", "Fecha"}),
            GetDocumentProperty(doc, "SummaryInformation", {"Creation Date"}))
        Dim parsed As Date
        If Not String.IsNullOrWhiteSpace(fechaTxt) AndAlso Date.TryParse(fechaTxt, parsed) Then
            data.Fecha = parsed.Date
            data.FechaSource = sourceTag
        Else
            data.Fecha = Date.Today
            data.FechaSource = "vacío"
        End If
    End Sub

    Private Shared Sub PopulatePartListFieldsFromDocument(doc As Object,
                                                          sourcePath As String,
                                                          data As DrawingMetadataInput,
                                                          logger As AppLogger,
                                                          sourceTag As String)
        data.Numero = FirstNonEmpty(GetDocumentProperty(doc, "Custom", {"Numero", "Número", "ItemNumber", "NumeroPartList"}), "1")
        data.NumeroSource = If(String.IsNullOrWhiteSpace(data.Numero), "vacío", sourceTag)

        data.Cantidad = FirstNonEmpty(GetDocumentProperty(doc, "Custom", {"Cantidad", "Quantity"}), "1")
        data.CantidadSource = If(String.IsNullOrWhiteSpace(data.Cantidad), "vacío", sourceTag)

        data.NombreArchivo = FirstNonEmpty(GetDocumentProperty(doc, "Custom", {"NombreArchivo", "FileName"}), Path.GetFileName(sourcePath))
        data.NombreArchivoSource = If(String.IsNullOrWhiteSpace(data.NombreArchivo), "vacío", "calculado (nombre fichero)")

        data.Denominacion = FirstNonEmpty(
            GetDocumentProperty(doc, "Custom", {"Denominacion", "Denominación"}),
            data.Titulo,
            InferDenominacionListaFromFileName(sourcePath))
        data.DenominacionSource = If(String.IsNullOrWhiteSpace(data.Denominacion), "vacío", sourceTag)

        data.Material = FirstNonEmpty(
            GetDocumentProperty(doc, "MechanicalModeling", {"Material"}),
            GetDocumentProperty(doc, "ProjectInformation", {"Material"}),
            GetDocumentProperty(doc, "Custom", {"Material"}),
            GetDocumentProperty(doc, "SummaryInformation", {"Comments", "Comentarios"}))
        data.MaterialSource = If(String.IsNullOrWhiteSpace(data.Material), "vacío", sourceTag)

        data.Espesor = FirstNonEmpty(
            GetDocumentProperty(doc, "Custom", {"Espesor", "Thickness", "Espesor del material"}),
            GetDocumentProperty(doc, "MechanicalModeling", {"Sheet Metal Gauge", "Thickness"}))
        data.EspesorSource = If(String.IsNullOrWhiteSpace(data.Espesor), "vacío", sourceTag)

        data.LargoL = FirstNonEmpty(GetDocumentProperty(doc, "Custom", {"L", "Largo", "Longitud"}))
        data.AltoH = FirstNonEmpty(GetDocumentProperty(doc, "Custom", {"H", "Alto", "Altura"}))
        data.DatoD = FirstNonEmpty(GetDocumentProperty(doc, "Custom", {"D", "Profundidad", "Fondo"}))
        data.LHDSource = If(String.IsNullOrWhiteSpace(data.LargoL) AndAlso String.IsNullOrWhiteSpace(data.AltoH) AndAlso String.IsNullOrWhiteSpace(data.DatoD),
                            "vacío",
                            sourceTag)

        data.Peso = FirstNonEmpty(GetDocumentProperty(doc, "Custom", {"Peso", "Weight", "Mass"}))
        data.PesoSource = If(String.IsNullOrWhiteSpace(data.Peso), "vacío", sourceTag)
    End Sub

    Private Shared Sub ApplyTitleBlockProperties(doc As Object, data As DrawingMetadataInput, logger As AppLogger)
        SetStandardAndCustomProperty(doc, "DocumentSummaryInformation", "Company", data.Cliente, "Custom", {"Cliente", "Client", "Empresa"}, logger)
        SetStandardAndCustomProperty(doc, "ProjectInformation", "Project Name", data.Proyecto, "Custom", {"Proyecto", "PROYECTO"}, logger)
        SetCustomPropertyAliases(doc, {"Pedido", "PEDIDO", "Order", "ORDER"}, data.Pedido, logger)
        SetStandardAndCustomProperty(doc, "ProjectInformation", "Document Number", data.Plano, "Custom", {"Plano", "CODIGO", "Codigo", "Numero de plano"}, logger)
        SetStandardAndCustomProperty(doc, "SummaryInformation", "Title", data.Titulo, "Custom", {"Titulo", "Título"}, logger)
        SetStandardAndCustomProperty(doc, "SummaryInformation", "Revision Number", data.Revision, "Custom", {"Revision", "Revisión"}, logger)
        SetStandardAndCustomProperty(doc, "SummaryInformation", "Author", data.Autor, "Custom", {"Autor"}, logger)
        SetCustomPropertyAliases(doc, {"FechaPlano", "Fecha"}, data.Fecha.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture), logger)
    End Sub

    Private Shared Sub ApplyPartListProperties(doc As Object, data As DrawingMetadataInput, logger As AppLogger)
        SetCustomPropertyAliases(doc, {"Numero", "Número", "ItemNumber", "NumeroPartList"}, data.Numero, logger)
        SetCustomPropertyAliases(doc, {"Cantidad", "Quantity"}, data.Cantidad, logger)
        SetCustomPropertyAliases(doc, {"NombreArchivo", "FileName"}, data.NombreArchivo, logger)
        SetCustomPropertyAliases(doc, {"Denominacion", "Denominación"}, data.Denominacion, logger)
        SetCustomPropertyAliases(doc, {"Material"}, data.Material, logger)
        SetCustomPropertyAliases(doc, {"Espesor", "Thickness", "Espesor del material"}, data.Espesor, logger)
        SetCustomPropertyAliases(doc, {"L", "Largo", "Longitud"}, data.LargoL, logger)
        SetCustomPropertyAliases(doc, {"H", "Alto", "Altura"}, data.AltoH, logger)
        SetCustomPropertyAliases(doc, {"D", "Profundidad", "Fondo"}, data.DatoD, logger)
        SetCustomPropertyAliases(doc, {"Peso", "Weight", "Mass"}, data.Peso, logger)
    End Sub

    Private Shared Sub ApplyModelProperties(doc As Object, data As DrawingMetadataInput, logger As AppLogger)
        ApplyTitleBlockProperties(doc, data, logger)
        ApplyPartListProperties(doc, data, logger)
        SetStandardAndCustomProperty(doc, "SummaryInformation", "Comments", data.Material, "Custom", {"Material"}, logger)
    End Sub

    Private Shared Sub FillEmptyFieldsFromModel(target As DrawingMetadataInput, source As DrawingMetadataInput)
        If target Is Nothing OrElse source Is Nothing Then Return

        If String.IsNullOrWhiteSpace(target.Material) AndAlso Not String.IsNullOrWhiteSpace(source.Material) Then
            target.Material = source.Material
            target.MaterialSource = "modelo enlazado"
        End If
        If String.IsNullOrWhiteSpace(target.Espesor) AndAlso Not String.IsNullOrWhiteSpace(source.Espesor) Then
            target.Espesor = source.Espesor
            target.EspesorSource = "modelo enlazado"
        End If
        If String.IsNullOrWhiteSpace(target.Peso) AndAlso Not String.IsNullOrWhiteSpace(source.Peso) Then
            target.Peso = source.Peso
            target.PesoSource = "modelo enlazado"
        End If
        If String.IsNullOrWhiteSpace(target.LargoL) AndAlso Not String.IsNullOrWhiteSpace(source.LargoL) Then
            target.LargoL = source.LargoL
        End If
        If String.IsNullOrWhiteSpace(target.AltoH) AndAlso Not String.IsNullOrWhiteSpace(source.AltoH) Then
            target.AltoH = source.AltoH
        End If
        If String.IsNullOrWhiteSpace(target.DatoD) AndAlso Not String.IsNullOrWhiteSpace(source.DatoD) Then
            target.DatoD = source.DatoD
        End If
        If target.LHDSource = "vacío" AndAlso (Not String.IsNullOrWhiteSpace(target.LargoL) OrElse Not String.IsNullOrWhiteSpace(target.AltoH) OrElse Not String.IsNullOrWhiteSpace(target.DatoD)) Then
            target.LHDSource = "modelo enlazado"
        End If
        If String.IsNullOrWhiteSpace(target.NombreArchivo) AndAlso Not String.IsNullOrWhiteSpace(source.NombreArchivo) Then
            target.NombreArchivo = source.NombreArchivo
            target.NombreArchivoSource = "modelo enlazado"
        End If
        If String.IsNullOrWhiteSpace(target.Denominacion) AndAlso Not String.IsNullOrWhiteSpace(source.Denominacion) Then
            target.Denominacion = source.Denominacion
            target.DenominacionSource = "modelo enlazado"
        End If
    End Sub

    Private Shared Sub ClearPartListFields(data As DrawingMetadataInput)
        data.Numero = String.Empty
        data.Cantidad = String.Empty
        data.NombreArchivo = String.Empty
        data.Denominacion = String.Empty
        data.Material = String.Empty
        data.Espesor = String.Empty
        data.LargoL = String.Empty
        data.AltoH = String.Empty
        data.DatoD = String.Empty
        data.Peso = String.Empty
        data.NumeroSource = "vacío"
        data.CantidadSource = "vacío"
        data.NombreArchivoSource = "vacío"
        data.DenominacionSource = "vacío"
        data.MaterialSource = "vacío"
        data.EspesorSource = "vacío"
        data.LHDSource = "vacío"
        data.PesoSource = "vacío"
    End Sub

    Private Shared Function GetDocumentProperty(doc As Object, setName As String, propNames As IEnumerable(Of String)) As String
        If doc Is Nothing OrElse propNames Is Nothing Then Return String.Empty

        Dim propSet As Object = TryGetPropertySet(doc, setName)
        If propSet Is Nothing Then Return String.Empty

        For Each propName In propNames
            Dim value As String = TryReadPropertyValue(propSet, propName)
            If Not String.IsNullOrWhiteSpace(value) Then Return value.Trim()
        Next

        Return String.Empty
    End Function

    Private Shared Function TryGetPropertySet(doc As Object, setName As String) As Object
        If doc Is Nothing OrElse String.IsNullOrWhiteSpace(setName) Then Return Nothing

        Try
            Dim propertySets As Object = CallByName(doc, "Properties", CallType.Get)
            If propertySets Is Nothing Then Return Nothing

            Try
                Return CallByName(propertySets, "Item", CallType.Get, setName)
            Catch
                Return CallByName(propertySets, "Item", CallType.Method, setName)
            End Try
        Catch
            Return Nothing
        End Try
    End Function

    Private Shared Function TryReadPropertyValue(propSet As Object, propName As String) As String
        If propSet Is Nothing OrElse String.IsNullOrWhiteSpace(propName) Then Return String.Empty

        Try
            Dim prop As Object = Nothing
            Try
                prop = CallByName(propSet, "Item", CallType.Get, propName)
            Catch
                prop = CallByName(propSet, "Item", CallType.Method, propName)
            End Try

            If prop Is Nothing Then Return String.Empty
            Dim value As Object = CallByName(prop, "Value", CallType.Get)
            Return If(value, String.Empty).ToString()
        Catch
            Return String.Empty
        End Try
    End Function

    Private Shared Sub SetStandardAndCustomProperty(doc As Object,
                                                    standardSetName As String,
                                                    standardPropertyName As String,
                                                    value As String,
                                                    customSetName As String,
                                                    customPropertyNames As IEnumerable(Of String),
                                                    logger As AppLogger)
        If String.IsNullOrWhiteSpace(value) Then Return
        TrySetProperty(doc, standardSetName, standardPropertyName, value, logger)
        SetCustomPropertyAliases(doc, customPropertyNames, value, logger)
    End Sub

    Private Shared Sub SetCustomPropertyAliases(doc As Object,
                                                propertyNames As IEnumerable(Of String),
                                                value As String,
                                                logger As AppLogger)
        If propertyNames Is Nothing OrElse String.IsNullOrWhiteSpace(value) Then Return

        For Each propertyName In propertyNames
            TrySetProperty(doc, "Custom", propertyName, value, logger)
        Next
    End Sub

    Private Shared Function TrySetProperty(doc As Object,
                                           setName As String,
                                           propertyName As String,
                                           value As String,
                                           logger As AppLogger) As Boolean
        If doc Is Nothing OrElse String.IsNullOrWhiteSpace(setName) OrElse String.IsNullOrWhiteSpace(propertyName) Then Return False

        Try
            Dim propSet As Object = TryGetPropertySet(doc, setName)
            If propSet Is Nothing Then Return False

            Try
                Dim prop As Object = Nothing
                Try
                    prop = CallByName(propSet, "Item", CallType.Get, propertyName)
                Catch
                    prop = CallByName(propSet, "Item", CallType.Method, propertyName)
                End Try

                If prop IsNot Nothing Then
                    CallByName(prop, "Value", CallType.Let, value)
                    Return True
                End If
            Catch
            End Try

            Try
                CallByName(propSet, "Add", CallType.Method, value, propertyName)
                Return True
            Catch exAdd As Exception
                If logger IsNot Nothing Then logger.Warn("[METADATA][PROP][WARN] " & setName & "." & propertyName & " -> " & exAdd.Message)
            End Try
        Catch ex As Exception
            If logger IsNot Nothing Then logger.Warn("[METADATA][PROP][WARN] " & setName & "." & propertyName & " -> " & ex.Message)
        End Try

        Return False
    End Function

    Private Shared Function TryGetPrimaryLinkedModelFullPath(draftDoc As Object) As String
        If draftDoc Is Nothing Then Return String.Empty

        Try
            Dim modelLinks As Object = CallByName(draftDoc, "ModelLinks", CallType.Get)
            If modelLinks Is Nothing Then Return String.Empty

            Dim count As Integer = SafeInt(CallByName(modelLinks, "Count", CallType.Get))
            For index As Integer = 1 To count
                Dim modelLink As Object = Nothing
                Try
                    modelLink = CallByName(modelLinks, "Item", CallType.Get, index)
                Catch
                    modelLink = CallByName(modelLinks, "Item", CallType.Method, index)
                End Try
                If modelLink Is Nothing Then Continue For

                Dim candidates As String() = {
                    TryReadStringMember(modelLink, "FileName"),
                    TryReadStringMember(modelLink, "FullName")
                }

                For Each candidate In candidates
                    If String.IsNullOrWhiteSpace(candidate) Then Continue For
                    Dim ext As String = Path.GetExtension(candidate).ToLowerInvariant()
                    If ext = ".par" OrElse ext = ".psm" OrElse ext = ".asm" Then Return candidate
                Next
            Next
        Catch
        End Try

        Return String.Empty
    End Function

    Private Shared Function TryReadStringMember(target As Object, memberName As String) As String
        If target Is Nothing OrElse String.IsNullOrWhiteSpace(memberName) Then Return String.Empty
        Try
            Return Convert.ToString(CallByName(target, memberName, CallType.Get))
        Catch
            Return String.Empty
        End Try
    End Function

    Private Shared Sub TrySaveDocument(doc As Object, logger As AppLogger)
        If doc Is Nothing Then Return
        Try
            CallByName(doc, "Save", CallType.Method)
            logger.Log("[METADATA][SAVE][OK]")
        Catch ex As Exception
            logger.Warn("[METADATA][SAVE][WARN] " & ex.Message)
        End Try
    End Sub

    Private Shared Sub TryCloseDocument(doc As Object, saveChanges As Boolean, logger As AppLogger)
        If doc Is Nothing Then Return
        Try
            CallByName(doc, "Close", CallType.Method, saveChanges)
        Catch ex As Exception
            If logger IsNot Nothing Then logger.Warn("[METADATA][CLOSE][WARN] " & ex.Message)
        End Try
    End Sub

    Private Shared Function FirstNonEmpty(ParamArray values() As String) As String
        If values Is Nothing Then Return String.Empty
        For Each value In values
            If Not String.IsNullOrWhiteSpace(value) Then Return value.Trim()
        Next
        Return String.Empty
    End Function

    Private Shared Function SafeInt(value As Object) As Integer
        Try
            Return Convert.ToInt32(value, CultureInfo.InvariantCulture)
        Catch
            Return 0
        End Try
    End Function
End Class
