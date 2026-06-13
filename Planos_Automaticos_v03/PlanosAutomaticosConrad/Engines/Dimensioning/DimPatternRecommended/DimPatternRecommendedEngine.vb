Option Strict Off

Imports System.IO
Imports SolidEdgeDraft

Public Class DimPatternRecommendedEngine
    Private ReadOnly _logger As AppLogger

    Public Sub New(logger As AppLogger)
        _logger = If(logger, New AppLogger())
    End Sub

    Public Function Run(dftPath As String,
                        Optional mode As DimensioningCore.DimPatternMode = DimensioningCore.DimPatternMode.TestCreatePatternCurrentView) As DimensioningCore.DimPatternResult
        Dim controller As New DimensioningLab.DVGeometryAuditController(AddressOf _logger.Log)
        Dim draftDoc As DraftDocument = controller.LoadDft(dftPath)
        Dim logsFolder As String = DimensioningLab.DVGeometryAuditController.GetLogsFolder(dftPath)
        Dim extractor As New DimensioningLab.DVGeom2Extractor(AddressOf _logger.Log)

        _logger.Log("[DIMPATTERN_UI][START] path=" & dftPath)
        Dim lineSnapshotCurrent As DimensioningLab.DVGeom2Snapshot = extractor.ExtractDvLinesTypedFromDraft(draftDoc, logsFolder, False)
        Dim candidateViews = SelectDimPatternCandidateViews(lineSnapshotCurrent)
        If candidateViews.Count = 0 Then
            Throw New InvalidOperationException("DIMPATTERN no encuentra vistas ortogonales aceptadas por DVGEOM2.")
        End If

        Dim selectedView As DimensioningLab.DVGeom2ViewInfo = Nothing
        Dim circleSnapshotCurrent As DimensioningLab.DVGeom2CircleSnapshot = Nothing

        For Each candidateView In candidateViews
            _logger.Log("[DIMPATTERN_UI][VIEW][TRY] name=" & candidateView.ViewName)
            Dim candidateCircles = extractor.ExtractDVCirclesTypedFromView(candidateView, logsFolder)
            _logger.Log("[DIMPATTERN_UI][VIEW][CIRCLES] name=" & candidateView.ViewName &
                        " total=" & candidateCircles.TotalCircles.ToString() &
                        " usable=" & candidateCircles.UsableCircles.ToString())
            If candidateCircles.UsableCircles > 0 Then
                selectedView = candidateView
                circleSnapshotCurrent = candidateCircles
                Exit For
            End If
        Next

        If selectedView Is Nothing OrElse circleSnapshotCurrent Is Nothing Then
            _logger.Warn("[DIMPATTERN_UI][VIEW][WARN] Ninguna vista ortogonal candidata contiene círculos utilizables.")
            Throw New InvalidOperationException("DIMPATTERN no encuentra una vista ortogonal con agujeros utilizables.")
        End If

        _logger.Log("[DIMPATTERN_UI][VIEW] name=" & selectedView.ViewName)
        Dim lineSnapshotCompat = MapLineSnapshot(lineSnapshotCurrent)
        Dim circleSnapshotCompat = MapCircleSnapshot(circleSnapshotCurrent)

        Dim core As New DimensioningCore.DimensioningHolePatternCoreV21(AddressOf _logger.Log)
        Dim result As DimensioningCore.DimPatternResult = core.Run(draftDoc, lineSnapshotCompat, circleSnapshotCompat, mode)

        Try
            draftDoc.Save()
        Catch ex As Exception
            _logger.Warn("[DIMPATTERN_UI][SAVE][WARN] " & ex.Message)
        End Try

        _logger.Log("[DIMPATTERN_UI][RESULT] success=" & result.Success.ToString() & " reason=" & result.Reason)
        Return result
    End Function

    Private Shared Function SelectDimPatternCandidateViews(snapshot As DimensioningLab.DVGeom2Snapshot) As List(Of DimensioningLab.DVGeom2ViewInfo)
        If snapshot Is Nothing Then Return New List(Of DimensioningLab.DVGeom2ViewInfo)()

        Return snapshot.Views.
            Where(Function(v) v IsNot Nothing AndAlso
                              v.UsableLines > 0 AndAlso
                              v.HorizontalLines > 0 AndAlso
                              v.VerticalLines > 0 AndAlso
                              v.SheetMinX.HasValue AndAlso v.SheetMaxX.HasValue AndAlso
                              v.SheetMinY.HasValue AndAlso v.SheetMaxY.HasValue AndAlso
                              (CDbl(v.InclinedLines) / CDbl(Math.Max(1, v.TotalLines))) <= 0.2R).
            OrderBy(Function(v) v.SheetName).
            ThenBy(Function(v) v.ViewName).
            ToList()
    End Function

    Private Shared Function MapLineSnapshot(source As DimensioningLab.DVGeom2Snapshot) As Extraer_dft_dxf_flatdxf.DimensioningLab.DVGeom2Snapshot
        Dim target As New Extraer_dft_dxf_flatdxf.DimensioningLab.DVGeom2Snapshot()
        If source Is Nothing Then Return target

        target.DftPath = source.DftPath
        target.CapturedAt = source.CapturedAt
        target.LogsFolder = source.LogsFolder
        target.LinesCsvPath = source.LinesCsvPath
        target.SummaryPath = source.SummaryPath
        target.Summary = New Extraer_dft_dxf_flatdxf.DimensioningLab.DVGeom2DocSummary With {
            .SheetCount = source.Summary.SheetCount,
            .ViewCount = source.Summary.ViewCount,
            .LineCount = source.Summary.LineCount,
            .UsableLineCount = source.Summary.UsableLineCount,
            .ComErrorCount = source.Summary.ComErrorCount
        }

        For Each viewInfo In source.Views
            target.Views.Add(New Extraer_dft_dxf_flatdxf.DimensioningLab.DVGeom2ViewInfo With {
                .SheetName = viewInfo.SheetName,
                .ViewName = viewInfo.ViewName,
                .SheetObject = viewInfo.SheetObject,
                .ViewObject = viewInfo.ViewObject,
                .ScaleFactor = viewInfo.ScaleFactor,
                .RotationAngle = viewInfo.RotationAngle,
                .TotalLines = viewInfo.TotalLines,
                .UsableLines = viewInfo.UsableLines,
                .HorizontalLines = viewInfo.HorizontalLines,
                .VerticalLines = viewInfo.VerticalLines,
                .InclinedLines = viewInfo.InclinedLines,
                .DegenerateLines = viewInfo.DegenerateLines,
                .ErrorCount = viewInfo.ErrorCount,
                .RawMinX = viewInfo.RawMinX,
                .RawMinY = viewInfo.RawMinY,
                .RawMaxX = viewInfo.RawMaxX,
                .RawMaxY = viewInfo.RawMaxY,
                .SheetMinX = viewInfo.SheetMinX,
                .SheetMinY = viewInfo.SheetMinY,
                .SheetMaxX = viewInfo.SheetMaxX,
                .SheetMaxY = viewInfo.SheetMaxY
            })
        Next

        For Each lineInfo In source.Lines
            target.Lines.Add(New Extraer_dft_dxf_flatdxf.DimensioningLab.DVGeom2LineInfo With {
                .SheetName = lineInfo.SheetName,
                .ViewName = lineInfo.ViewName,
                .SourceLineObject = lineInfo.SourceLineObject,
                .SourceViewObject = lineInfo.SourceViewObject,
                .LineIndex = lineInfo.LineIndex,
                .Orientation = lineInfo.Orientation,
                .RawStartX = lineInfo.RawStartX,
                .RawStartY = lineInfo.RawStartY,
                .RawEndX = lineInfo.RawEndX,
                .RawEndY = lineInfo.RawEndY,
                .RawDx = lineInfo.RawDx,
                .RawDy = lineInfo.RawDy,
                .RawLength = lineInfo.RawLength,
                .SheetStartX = lineInfo.SheetStartX,
                .SheetStartY = lineInfo.SheetStartY,
                .SheetEndX = lineInfo.SheetEndX,
                .SheetEndY = lineInfo.SheetEndY,
                .SheetDx = lineInfo.SheetDx,
                .SheetDy = lineInfo.SheetDy,
                .SheetLength = lineInfo.SheetLength,
                .RawRangeMinX = lineInfo.RawRangeMinX,
                .RawRangeMinY = lineInfo.RawRangeMinY,
                .RawRangeMaxX = lineInfo.RawRangeMaxX,
                .RawRangeMaxY = lineInfo.RawRangeMaxY,
                .SheetRangeMinX = lineInfo.SheetRangeMinX,
                .SheetRangeMinY = lineInfo.SheetRangeMinY,
                .SheetRangeMaxX = lineInfo.SheetRangeMaxX,
                .SheetRangeMaxY = lineInfo.SheetRangeMaxY,
                .Usable = lineInfo.Usable,
                .ErrorMessage = lineInfo.ErrorMessage
            })
        Next

        Return target
    End Function

    Private Shared Function MapCircleSnapshot(source As DimensioningLab.DVGeom2CircleSnapshot) As Extraer_dft_dxf_flatdxf.DimensioningLab.DVGeom2CircleSnapshot
        Dim target As New Extraer_dft_dxf_flatdxf.DimensioningLab.DVGeom2CircleSnapshot()
        If source Is Nothing Then Return target

        target.SheetName = source.SheetName
        target.ViewName = source.ViewName
        target.TotalCircles = source.TotalCircles
        target.UsableCircles = source.UsableCircles
        target.ErrorCount = source.ErrorCount
        target.LogsFolder = source.LogsFolder
        target.CirclesCsvPath = source.CirclesCsvPath

        For Each circleInfo In source.Circles
            target.Circles.Add(New Extraer_dft_dxf_flatdxf.DimensioningLab.DVGeom2CircleInfo With {
                .SheetName = circleInfo.SheetName,
                .ViewName = circleInfo.ViewName,
                .SourceCircleObject = circleInfo.SourceCircleObject,
                .SourceViewObject = circleInfo.SourceViewObject,
                .CircleIndex = circleInfo.CircleIndex,
                .RawCenterX = circleInfo.RawCenterX,
                .RawCenterY = circleInfo.RawCenterY,
                .SheetCenterX = circleInfo.SheetCenterX,
                .SheetCenterY = circleInfo.SheetCenterY,
                .RawRadius = circleInfo.RawRadius,
                .RawDiameter = circleInfo.RawDiameter,
                .SheetRadius = circleInfo.SheetRadius,
                .SheetDiameter = circleInfo.SheetDiameter,
                .RawRangeMinX = circleInfo.RawRangeMinX,
                .RawRangeMinY = circleInfo.RawRangeMinY,
                .RawRangeMaxX = circleInfo.RawRangeMaxX,
                .RawRangeMaxY = circleInfo.RawRangeMaxY,
                .SheetRangeMinX = circleInfo.SheetRangeMinX,
                .SheetRangeMinY = circleInfo.SheetRangeMinY,
                .SheetRangeMaxX = circleInfo.SheetRangeMaxX,
                .SheetRangeMaxY = circleInfo.SheetRangeMaxY,
                .DiameterSource = circleInfo.DiameterSource,
                .Usable = circleInfo.Usable,
                .ErrorMessage = circleInfo.ErrorMessage
            })
        Next

        Return target
    End Function
End Class
