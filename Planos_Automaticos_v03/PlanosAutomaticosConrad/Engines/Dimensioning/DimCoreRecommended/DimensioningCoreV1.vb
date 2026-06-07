Option Strict Off

Imports System.Globalization
Imports System.Linq
Imports SolidEdgeDraft
Imports SolidEdgeFrameworkSupport

Namespace DimensioningCore
    Public NotInheritable Class DimensioningCoreV1
        Private Const OffsetSheet As Double = 0.02R
        Private Const WindowMargin As Double = 0.025R
        Private Const LaneSpacing As Double = 0.008R
        Private Const FirstOffset As Double = 0.012R
        Private Const MaxOffset As Double = 0.05R
        Private Const MinLengthSheet As Double = 0.004R
        Private Const MinLengthRaw As Double = 0.005R
        Private Const DuplicateCoordTolerance As Double = 0.001R
        Private Const DuplicateLengthTolerance As Double = 0.001R
        Private Const MaxHorizontalDimsPerView As Integer = 8
        Private Const MaxVerticalDimsPerView As Integer = 8
        Private Const MaxTotalDimsPerView As Integer = 16
        Private Const MinTotalRatio As Double = 0.85R
        Private Const MaxInclinedRatio As Double = 0.2R
        Private Const Tol As Double = 0.0000001R
        Private Const ValueTolerance As Double = 0.0005R
        Private ReadOnly _log As Action(Of String)

        Public Sub New(Optional log As Action(Of String) = Nothing)
            _log = log
        End Sub

        Public Function RunDimCoreV1(draftDoc As DraftDocument,
                                     snapshot As DimensioningLab.DVGeom2Snapshot,
                                     mode As DimCoreMode) As DimCoreResult
            Dim result As New DimCoreResult()
            Log("[DIMCORE][ENTER]")
            Log("[DIMCORE][MODE] mode=" & mode.ToString())
            Log("[DIMCORE][DOC] path=" & If(snapshot Is Nothing, "", snapshot.DftPath))

            If draftDoc Is Nothing Then
                result.Success = False
                result.Reason = "draft_missing"
                Finish(result)
                Return result
            End If

            If snapshot Is Nothing Then
                result.Success = False
                result.Reason = "dvgeom2_snapshot_missing"
                Finish(result)
                Return result
            End If

            Log("[DIMCORE][SOURCE] source=DVGEOM2 lines=" & snapshot.Summary.LineCount.ToString(CultureInfo.InvariantCulture) &
                " usable=" & snapshot.Summary.UsableLineCount.ToString(CultureInfo.InvariantCulture) &
                " comErrors=" & snapshot.Summary.ComErrorCount.ToString(CultureInfo.InvariantCulture))

            Dim candidates = BuildCandidatesFromDvGeom2(snapshot, result)
            If candidates.Count = 0 Then
                result.Success = False
                result.Reason = "no_orthogonal_view_candidates"
                Finish(result)
                Return result
            End If

            If mode = DimCoreMode.MultiViewWindowAll Then
                Return RunMultiViewWindowAll(draftDoc, candidates, result)
            End If

            Dim toProcess As IEnumerable(Of DimCoreViewCandidate) = candidates
            If mode = DimCoreMode.TestOneView Then toProcess = candidates.Take(1)

            For Each vc As DimCoreViewCandidate In toProcess
                Dim sheet As Sheet = TryCast(vc.View.SheetObject, Sheet)
                If sheet Is Nothing Then
                    Log("[DIMCORE][VIEW][SKIP] view=" & vc.Name & " reason=sheet_object_missing")
                    Continue For
                End If

                Dim dims As Dimensions = Nothing
                If mode <> DimCoreMode.Preview Then
                    Try
                        Try
                            sheet.Activate()
                        Catch
                        End Try
                        dims = CType(sheet.Dimensions, Dimensions)
                    Catch ex As Exception
                        result.Success = False
                        result.Reason = "sheet_dimensions_unavailable"
                        Log("[DIMCORE][DIM][FAIL] method=Sheet.Dimensions message=" & OneLine(ex.Message))
                        Continue For
                    End Try
                End If

                Dim sheetArea As BoundingBox2D = DimCoreSheetAreaService.TryGetSheetWorkArea(sheet, Sub(m) Log(m))
                LogUsableArea(sheetArea)
                LogExistingDimensions(sheet)
                Dim h = SelectHorizontalTotal(vc)
                Dim v = SelectVerticalTotal(vc)
                If h Is Nothing OrElse v Is Nothing Then Continue For

                Dim hp = ComputeHorizontalPlacement(vc, h, sheetArea)
                Dim vp = ComputeVerticalPlacement(vc, v, sheetArea)
                Log("[DIMCORE][PLACEMENT][H] view=" & vc.Name & " side=" & hp.Side & " x=" & Fmt(hp.X) & " y=" & Fmt(hp.Y) & " offset=" & Fmt(hp.Offset))
                Log("[DIMCORE][PLACEMENT][V] view=" & vc.Name & " side=" & vp.Side & " x=" & Fmt(vp.X) & " y=" & Fmt(vp.Y) & " offset=" & Fmt(vp.Offset))

                If mode = DimCoreMode.Preview Then Continue For

                CreateDimension(draftDoc, dims, h, hp, vc, "H", result)
                CreateDimension(draftDoc, dims, v, vp, vc, "V", result)

                Try
                    draftDoc.UpdateAll(True)
                Catch
                End Try
            Next

            If mode = DimCoreMode.Preview Then
                result.Success = True
                result.Reason = "preview_completed"
            ElseIf result.DimsOk >= 2 AndAlso result.ValuesOk >= 2 AndAlso result.PlacementsOk >= 2 Then
                result.Success = True
                result.Reason = "dimension_value_and_placement_ok"
            ElseIf result.DimsOk >= 2 AndAlso result.ValuesOk >= 2 Then
                result.Success = False
                result.Reason = "dimension_value_ok_placement_failed"
            ElseIf result.ViewsAccepted > 0 Then
                result.Success = False
                result.Reason = "geometry_ok_dimension_method_failed"
            Else
                result.Success = False
                result.Reason = "no_dimensions_created"
            End If
            Finish(result)
            Return result
        End Function

        Private Function RunMultiViewWindowAll(draftDoc As DraftDocument,
                                               candidates As List(Of DimCoreViewCandidate),
                                               result As DimCoreResult) As DimCoreResult
            Log("[DIMCORE][MULTI][ENTER]")
            Dim allViewBoxes As New List(Of BoundingBox2D)()
            For Each candidate In candidates
                allViewBoxes.Add(New BoundingBox2D With {
                    .MinX = candidate.View.SheetMinX.Value,
                    .MinY = candidate.View.SheetMinY.Value,
                    .MaxX = candidate.View.SheetMaxX.Value,
                    .MaxY = candidate.View.SheetMaxY.Value
                })
            Next

            For Each vc As DimCoreViewCandidate In candidates
                Log("[DIMCORE][MULTI][VIEW] view=" & vc.Name)
                Dim sheet As Sheet = TryCast(vc.View.SheetObject, Sheet)
                If sheet Is Nothing Then
                    Log("[DIMCORE][VIEW][SKIP] view=" & vc.Name & " reason=sheet_object_missing")
                    Continue For
                End If

                Dim dims As Dimensions = Nothing
                Try
                    Try
                        sheet.Activate()
                    Catch
                    End Try
                    dims = CType(sheet.Dimensions, Dimensions)
                Catch ex As Exception
                    result.DimsFail += 1
                    Log("[DIMCORE][DIM][FAIL] method=Sheet.Dimensions message=" & OneLine(ex.Message))
                    Continue For
                End Try

                Dim sheetArea As BoundingBox2D = DimCoreSheetAreaService.TryGetSheetWorkArea(sheet, Sub(m) Log(m))
                Dim dimWindow As DimCoreWindow = BuildDimWindow(vc, sheetArea)
                Dim blockedZones As List(Of BoundingBox2D) = BuildBlockedZones(sheetArea, vc, allViewBoxes)
                Log("[DIMCORE][WINDOW][BBOX] view=" & vc.Name &
                    " minX=" & Fmt(vc.View.SheetMinX.Value) &
                    " minY=" & Fmt(vc.View.SheetMinY.Value) &
                    " maxX=" & Fmt(vc.View.SheetMaxX.Value) &
                    " maxY=" & Fmt(vc.View.SheetMaxY.Value))
                Log("[DIMCORE][WINDOW][CREATE] view=" & vc.Name &
                    " minX=" & Fmt(dimWindow.MinX) &
                    " minY=" & Fmt(dimWindow.MinY) &
                    " maxX=" & Fmt(dimWindow.MaxX) &
                    " maxY=" & Fmt(dimWindow.MaxY))

                Dim horizontalCandidates = SelectHorizontalCandidates(vc)
                Dim verticalCandidates = SelectVerticalCandidates(vc)
                Dim viewDimsTriedBefore As Integer = result.DimsTried
                Dim viewDimsOkBefore As Integer = result.DimsOk
                Dim viewDimsRejectedBefore As Integer = result.DimsRejected
                Dim viewDimsKeptBefore As Integer = result.DimsKept

                ProcessWindowedCandidates(draftDoc, dims, vc, horizontalCandidates, "H", dimWindow, sheetArea, blockedZones, result)
                ProcessWindowedCandidates(draftDoc, dims, vc, verticalCandidates, "V", dimWindow, sheetArea, blockedZones, result)

                Log("[DIMCORE][SUMMARY][VIEW] view=" & vc.Name &
                    " bbox=" & Fmt(vc.View.SheetMinX.Value) & "," & Fmt(vc.View.SheetMinY.Value) & "," & Fmt(vc.View.SheetMaxX.Value) & "," & Fmt(vc.View.SheetMaxY.Value) &
                    " window=" & Fmt(dimWindow.MinX) & "," & Fmt(dimWindow.MinY) & "," & Fmt(dimWindow.MaxX) & "," & Fmt(dimWindow.MaxY) &
                    " horizontalCandidates=" & horizontalCandidates.Count.ToString(CultureInfo.InvariantCulture) &
                    " verticalCandidates=" & verticalCandidates.Count.ToString(CultureInfo.InvariantCulture) &
                    " dimsTried=" & (result.DimsTried - viewDimsTriedBefore).ToString(CultureInfo.InvariantCulture) &
                    " dimsOk=" & (result.DimsOk - viewDimsOkBefore).ToString(CultureInfo.InvariantCulture) &
                    " dimsRejected=" & (result.DimsRejected - viewDimsRejectedBefore).ToString(CultureInfo.InvariantCulture) &
                    " dimsKept=" & (result.DimsKept - viewDimsKeptBefore).ToString(CultureInfo.InvariantCulture))

                Try
                    draftDoc.UpdateAll(True)
                Catch
                End Try
            Next

            result.Success = result.DimsKept > 0
            result.Reason = If(result.Success, "windowed_multiview_dimensions_kept", "windowed_multiview_no_dimensions_kept")
            Finish(result)
            Return result
        End Function

        Private Function BuildCandidatesFromDvGeom2(snapshot As DimensioningLab.DVGeom2Snapshot, result As DimCoreResult) As List(Of DimCoreViewCandidate)
            Dim out As New List(Of DimCoreViewCandidate)()
            For Each v As DimensioningLab.DVGeom2ViewInfo In snapshot.Views
                If v Is Nothing Then Continue For
                result.ViewsEvaluated += 1
                Dim total As Integer = Math.Max(v.TotalLines, 1)
                Dim ratio As Double = CDbl(v.InclinedLines) / CDbl(total)
                Log("[DIMCORE][VIEW][EVAL] view=" & v.ViewName &
                    " total=" & v.TotalLines.ToString(CultureInfo.InvariantCulture) &
                    " usable=" & v.UsableLines.ToString(CultureInfo.InvariantCulture) &
                    " horizontal=" & v.HorizontalLines.ToString(CultureInfo.InvariantCulture) &
                    " vertical=" & v.VerticalLines.ToString(CultureInfo.InvariantCulture) &
                    " inclined=" & v.InclinedLines.ToString(CultureInfo.InvariantCulture) &
                    " inclinedRatio=" & Fmt(ratio))

                If ratio > MaxInclinedRatio Then
                    result.ViewsSkippedIso += 1
                    Log("[DIMCORE][VIEW][SKIP] view=" & v.ViewName & " reason=probably_isometric_or_inclined")
                    Continue For
                End If
                If v.UsableLines <= 0 OrElse v.HorizontalLines <= 0 OrElse v.VerticalLines <= 0 Then
                    Log("[DIMCORE][VIEW][SKIP] view=" & v.ViewName & " reason=missing_horizontal_or_vertical_lines")
                    Continue For
                End If
                If Not v.SheetMinX.HasValue OrElse Not v.SheetMaxX.HasValue OrElse Not v.SheetMinY.HasValue OrElse Not v.SheetMaxY.HasValue Then
                    Log("[DIMCORE][VIEW][SKIP] view=" & v.ViewName & " reason=missing_bbox")
                    Continue For
                End If

                Dim vc As New DimCoreViewCandidate With {.View = v, .InclinedRatio = ratio}
                vc.Lines.AddRange(snapshot.Lines.Where(Function(l) l IsNot Nothing AndAlso l.Usable AndAlso
                                                               String.Equals(l.ViewName, v.ViewName, StringComparison.OrdinalIgnoreCase) AndAlso
                                                               String.Equals(l.SheetName, v.SheetName, StringComparison.OrdinalIgnoreCase)))
                out.Add(vc)
                result.ViewsAccepted += 1
                Log("[DIMCORE][VIEW][ACCEPT] view=" & v.ViewName & " reason=orthogonal")
            Next
            Return out
        End Function

        Private Function SelectHorizontalTotal(vc As DimCoreViewCandidate) As DimCoreLineCandidate
            Dim width As Double = Math.Max(Tol, vc.View.SheetMaxX.Value - vc.View.SheetMinX.Value)
            Dim candidates = vc.Lines.Where(Function(l) String.Equals(l.Orientation, "horizontal", StringComparison.OrdinalIgnoreCase) AndAlso l.SheetLength > Tol).
                Select(Function(l) New DimCoreLineCandidate With {.Line = l, .Ratio = l.SheetLength / width, .Coordinate = (l.SheetStartY + l.SheetEndY) / 2.0R}).
                OrderByDescending(Function(c) c.Ratio >= MinTotalRatio).
                ThenByDescending(Function(c) c.Line.SheetLength).
                ThenByDescending(Function(c) c.Coordinate).
                ToList()
            If candidates.Count = 0 Then Return Nothing
            Dim best = candidates(0)
            Log("[DIMCORE][H_TOTAL][SELECT] view=" & vc.Name & " idx=" & best.Line.LineIndex.ToString(CultureInfo.InvariantCulture) &
                " reason=longest_horizontal_near_bbox_width")
            Return best
        End Function

        Private Function SelectVerticalTotal(vc As DimCoreViewCandidate) As DimCoreLineCandidate
            Dim height As Double = Math.Max(Tol, vc.View.SheetMaxY.Value - vc.View.SheetMinY.Value)
            Dim candidates = vc.Lines.Where(Function(l) String.Equals(l.Orientation, "vertical", StringComparison.OrdinalIgnoreCase) AndAlso l.SheetLength > Tol).
                Select(Function(l) New DimCoreLineCandidate With {.Line = l, .Ratio = l.SheetLength / height, .Coordinate = (l.SheetStartX + l.SheetEndX) / 2.0R}).
                OrderByDescending(Function(c) c.Ratio >= MinTotalRatio).
                ThenByDescending(Function(c) c.Line.SheetLength).
                ThenBy(Function(c) c.Coordinate).
                ToList()
            If candidates.Count = 0 Then Return Nothing
            Dim best = candidates(0)
            Log("[DIMCORE][V_TOTAL][SELECT] view=" & vc.Name & " idx=" & best.Line.LineIndex.ToString(CultureInfo.InvariantCulture) &
                " reason=longest_vertical_near_bbox_height")
            Return best
        End Function

        Private Function SelectHorizontalCandidates(vc As DimCoreViewCandidate) As List(Of DimCoreLineCandidate)
            Dim width As Double = Math.Max(Tol, vc.View.SheetMaxX.Value - vc.View.SheetMinX.Value)
            Dim candidates = vc.Lines.
                Where(Function(l) String.Equals(l.Orientation, "horizontal", StringComparison.OrdinalIgnoreCase) AndAlso
                                       l.RawLength >= MinLengthRaw AndAlso l.SheetLength >= MinLengthSheet).
                Select(Function(l) New DimCoreLineCandidate With {.Line = l, .Ratio = l.SheetLength / width, .Coordinate = (l.SheetStartY + l.SheetEndY) / 2.0R}).
                OrderByDescending(Function(c) c.Ratio).
                ThenByDescending(Function(c) c.Line.SheetLength).
                ToList()
            Return DeduplicateCandidates(vc, candidates, "H", MaxHorizontalDimsPerView)
        End Function

        Private Function SelectVerticalCandidates(vc As DimCoreViewCandidate) As List(Of DimCoreLineCandidate)
            Dim height As Double = Math.Max(Tol, vc.View.SheetMaxY.Value - vc.View.SheetMinY.Value)
            Dim candidates = vc.Lines.
                Where(Function(l) String.Equals(l.Orientation, "vertical", StringComparison.OrdinalIgnoreCase) AndAlso
                                       l.RawLength >= MinLengthRaw AndAlso l.SheetLength >= MinLengthSheet).
                Select(Function(l) New DimCoreLineCandidate With {.Line = l, .Ratio = l.SheetLength / height, .Coordinate = (l.SheetStartX + l.SheetEndX) / 2.0R}).
                OrderByDescending(Function(c) c.Ratio).
                ThenByDescending(Function(c) c.Line.SheetLength).
                ToList()
            Return DeduplicateCandidates(vc, candidates, "V", MaxVerticalDimsPerView)
        End Function

        Private Function DeduplicateCandidates(vc As DimCoreViewCandidate,
                                               source As List(Of DimCoreLineCandidate),
                                               axis As String,
                                               limit As Integer) As List(Of DimCoreLineCandidate)
            Dim out As New List(Of DimCoreLineCandidate)()
            For Each candidate In source
                Dim duplicate = out.Any(Function(existing) Math.Abs(existing.Coordinate - candidate.Coordinate) <= DuplicateCoordTolerance AndAlso
                                                          Math.Abs(existing.Line.SheetLength - candidate.Line.SheetLength) <= DuplicateLengthTolerance)
                If duplicate Then
                    Log("[DIMCORE][CAND][DUP_SKIP] view=" & vc.Name &
                        " axis=" & axis &
                        " lineIdx=" & candidate.Line.LineIndex.ToString(CultureInfo.InvariantCulture))
                    Continue For
                End If
                If axis = "H" Then
                    Log("[DIMCORE][CAND][H_LINE] view=" & vc.Name &
                        " idx=" & candidate.Line.LineIndex.ToString(CultureInfo.InvariantCulture) &
                        " lenSheet=" & Fmt(candidate.Line.SheetLength) &
                        " y=" & Fmt(candidate.Coordinate))
                Else
                    Log("[DIMCORE][CAND][V_LINE] view=" & vc.Name &
                        " idx=" & candidate.Line.LineIndex.ToString(CultureInfo.InvariantCulture) &
                        " lenSheet=" & Fmt(candidate.Line.SheetLength) &
                        " x=" & Fmt(candidate.Coordinate))
                End If
                out.Add(candidate)
                If out.Count >= limit Then
                    Log("[DIMCORE][LIMIT][SKIP] view=" & vc.Name &
                        " axis=" & axis &
                        " max=" & limit.ToString(CultureInfo.InvariantCulture))
                    Exit For
                End If
            Next
            Return out
        End Function

        Private Function ComputeHorizontalPlacement(vc As DimCoreViewCandidate, line As DimCoreLineCandidate, sheetArea As BoundingBox2D) As DimCorePlacementResult
            Dim topY = vc.View.SheetMaxY.Value + OffsetSheet
            Dim bottomY = vc.View.SheetMinY.Value - OffsetSheet
            Dim centerX As Double = (line.Line.SheetStartX + line.Line.SheetEndX) / 2.0R
            Dim topInside As Boolean = IsInsideUsable(centerX, topY, sheetArea)
            Dim bottomInside As Boolean = IsInsideUsable(centerX, bottomY, sheetArea)
            Dim useTop As Boolean = topInside OrElse Not bottomInside
            Dim lineY As Double = (line.Line.SheetStartY + line.Line.SheetEndY) / 2.0R
            Dim y As Double = If(useTop, topY, bottomY)
            Dim outside = IsPlacementOutsideBBox("H", If(useTop, "top", "bottom"), centerX, y, vc.View)
            Dim absTrack = Math.Max(0.001R, Math.Abs(y - lineY))
            Dim preferred = If(useTop, absTrack, -absTrack)
            Return New DimCorePlacementResult With {
                .Orientation = "H",
                .Side = If(useTop, "top", "bottom"),
                .X = centerX,
                .Y = y,
                .Offset = OffsetSheet,
                .TrackDistance = preferred,
                .PreferredTrackDistance = preferred,
                .AlternateTrackDistance = -preferred,
                .OutsideBBox = outside,
                .InsideUsable = IsInsideUsable(centerX, y, sheetArea)
            }
        End Function

        Private Function ComputeVerticalPlacement(vc As DimCoreViewCandidate, line As DimCoreLineCandidate, sheetArea As BoundingBox2D) As DimCorePlacementResult
            Dim leftX = vc.View.SheetMinX.Value - OffsetSheet
            Dim rightX = vc.View.SheetMaxX.Value + OffsetSheet
            Dim centerY As Double = (line.Line.SheetStartY + line.Line.SheetEndY) / 2.0R
            Dim leftInside As Boolean = IsInsideUsable(leftX, centerY, sheetArea)
            Dim rightInside As Boolean = IsInsideUsable(rightX, centerY, sheetArea)
            Dim useLeft As Boolean = leftInside OrElse Not rightInside
            Dim lineX As Double = (line.Line.SheetStartX + line.Line.SheetEndX) / 2.0R
            Dim x As Double = If(useLeft, leftX, rightX)
            Dim outside = IsPlacementOutsideBBox("V", If(useLeft, "left", "right"), x, centerY, vc.View)
            Dim absTrack = Math.Max(0.001R, Math.Abs(x - lineX))
            Dim preferred = If(useLeft, -absTrack, absTrack)
            Return New DimCorePlacementResult With {
                .Orientation = "V",
                .Side = If(useLeft, "left", "right"),
                .X = x,
                .Y = centerY,
                .Offset = OffsetSheet,
                .TrackDistance = preferred,
                .PreferredTrackDistance = preferred,
                .AlternateTrackDistance = -preferred,
                .OutsideBBox = outside,
                .InsideUsable = IsInsideUsable(x, centerY, sheetArea)
            }
        End Function

        Private Function BuildDimWindow(vc As DimCoreViewCandidate, sheetArea As BoundingBox2D) As DimCoreWindow
            Dim minX = Math.Max(sheetArea.MinX, vc.View.SheetMinX.Value - WindowMargin)
            Dim minY = Math.Max(sheetArea.MinY, vc.View.SheetMinY.Value - WindowMargin)
            Dim maxX = Math.Min(sheetArea.MaxX, vc.View.SheetMaxX.Value + WindowMargin)
            Dim maxY = Math.Min(sheetArea.MaxY, vc.View.SheetMaxY.Value + WindowMargin)
            Return New DimCoreWindow With {.MinX = minX, .MinY = minY, .MaxX = maxX, .MaxY = maxY}
        End Function

        Private Function BuildBlockedZones(sheetArea As BoundingBox2D,
                                           currentView As DimCoreViewCandidate,
                                           allViewBoxes As IEnumerable(Of BoundingBox2D)) As List(Of BoundingBox2D)
            Dim zones As New List(Of BoundingBox2D)()
            If sheetArea IsNot Nothing Then
                Dim titleBlockWidth As Double = Math.Min(0.17R, Math.Max(0.08R, sheetArea.Width * 0.4R))
                Dim titleBlockHeight As Double = Math.Min(0.055R, Math.Max(0.03R, sheetArea.Height * 0.25R))
                zones.Add(New BoundingBox2D With {
                    .MinX = sheetArea.MaxX - titleBlockWidth,
                    .MinY = sheetArea.MinY,
                    .MaxX = sheetArea.MaxX,
                    .MaxY = sheetArea.MinY + titleBlockHeight
                })
                zones.Add(New BoundingBox2D With {
                    .MinX = sheetArea.MinX,
                    .MinY = sheetArea.MaxY - 0.016R,
                    .MaxX = sheetArea.MaxX,
                    .MaxY = sheetArea.MaxY
                })
            End If

            For Each box In allViewBoxes
                If box Is Nothing Then Continue For
                If Math.Abs(box.MinX - currentView.View.SheetMinX.Value) <= Tol AndAlso
                   Math.Abs(box.MaxX - currentView.View.SheetMaxX.Value) <= Tol AndAlso
                   Math.Abs(box.MinY - currentView.View.SheetMinY.Value) <= Tol AndAlso
                   Math.Abs(box.MaxY - currentView.View.SheetMaxY.Value) <= Tol Then
                    Continue For
                End If
                zones.Add(box)
            Next
            Return zones
        End Function

        Private Sub ProcessWindowedCandidates(draftDoc As DraftDocument,
                                              dims As Dimensions,
                                              vc As DimCoreViewCandidate,
                                              candidates As List(Of DimCoreLineCandidate),
                                              axis As String,
                                              dimWindow As DimCoreWindow,
                                              sheetArea As BoundingBox2D,
                                              blockedZones As List(Of BoundingBox2D),
                                              result As DimCoreResult)
            Dim maxForAxis As Integer = If(axis = "H", MaxHorizontalDimsPerView, MaxVerticalDimsPerView)
            Dim keptForAxis As Integer = 0
            For index As Integer = 0 To candidates.Count - 1
                If keptForAxis >= maxForAxis OrElse result.DimsKept >= MaxTotalDimsPerView * Math.Max(1, result.ViewsAccepted) Then Exit For
                Dim candidate = candidates(index)
                Dim featureKind As String = If(index = 0, axis & "_TOTAL", axis & "_PARTIAL")
                Dim placements = BuildLanePlacements(vc, candidate, axis, index, sheetArea)
                Dim accepted As Boolean = False

                For Each placement In placements
                    Log("[DIMCORE][LANE][TRY] view=" & vc.Name &
                        " feature=" & featureKind &
                        " side=" & placement.Side &
                        " lane=" & placement.LaneIndex.ToString(CultureInfo.InvariantCulture) &
                        " x=" & Fmt(placement.X) &
                        " y=" & Fmt(placement.Y))
                    Dim created = TryCreateAndValidateWindowedDimension(draftDoc, dims, candidate, placement, vc, axis, featureKind, dimWindow, blockedZones, result)
                    If created Then
                        keptForAxis += 1
                        accepted = True
                        Log("[DIMCORE][LANE][OK] view=" & vc.Name &
                            " feature=" & featureKind &
                            " side=" & placement.Side &
                            " lane=" & placement.LaneIndex.ToString(CultureInfo.InvariantCulture))
                        Exit For
                    End If
                    Log("[DIMCORE][LANE][FAIL] view=" & vc.Name &
                        " feature=" & featureKind &
                        " side=" & placement.Side &
                        " lane=" & placement.LaneIndex.ToString(CultureInfo.InvariantCulture))
                Next

                If Not accepted Then
                    result.DimsRejected += 1
                    Log("[DIMCORE][WINDOW][REJECT] reason=no_safe_lane view=" & vc.Name &
                        " feature=" & featureKind &
                        " lineIdx=" & candidate.Line.LineIndex.ToString(CultureInfo.InvariantCulture))
                End If
            Next
        End Sub

        Private Function BuildLanePlacements(vc As DimCoreViewCandidate,
                                             line As DimCoreLineCandidate,
                                             axis As String,
                                             featureIndex As Integer,
                                             sheetArea As BoundingBox2D) As List(Of DimCorePlacementResult)
            Dim placements As New List(Of DimCorePlacementResult)()
            Dim maxLane As Integer = Math.Max(1, CInt(Math.Floor((MaxOffset - FirstOffset) / LaneSpacing)) + 1)
            Dim lineY As Double = (line.Line.SheetStartY + line.Line.SheetEndY) / 2.0R
            Dim lineX As Double = (line.Line.SheetStartX + line.Line.SheetEndX) / 2.0R
            Dim centerX As Double = (line.Line.SheetStartX + line.Line.SheetEndX) / 2.0R
            Dim centerY As Double = (line.Line.SheetStartY + line.Line.SheetEndY) / 2.0R

            For lane As Integer = 0 To maxLane - 1
                Dim offset = FirstOffset + lane * LaneSpacing
                If axis = "H" Then
                    Dim topY = vc.View.SheetMaxY.Value + offset
                    Dim bottomY = vc.View.SheetMinY.Value - offset
                    placements.Add(New DimCorePlacementResult With {
                        .Orientation = "H",
                        .Side = "top",
                        .LaneIndex = lane + 1,
                        .X = centerX,
                        .Y = topY,
                        .Offset = offset,
                        .TrackDistance = Math.Max(0.001R, Math.Abs(topY - lineY)),
                        .PreferredTrackDistance = Math.Max(0.001R, Math.Abs(topY - lineY)),
                        .AlternateTrackDistance = -Math.Max(0.001R, Math.Abs(topY - lineY)),
                        .OutsideBBox = True,
                        .InsideUsable = IsInsideUsable(centerX, topY, sheetArea)
                    })
                Else
                    Dim leftX = vc.View.SheetMinX.Value - offset
                    Dim rightX = vc.View.SheetMaxX.Value + offset
                    placements.Add(New DimCorePlacementResult With {
                        .Orientation = "V",
                        .Side = "left",
                        .LaneIndex = lane + 1,
                        .X = leftX,
                        .Y = centerY,
                        .Offset = offset,
                        .TrackDistance = -Math.Max(0.001R, Math.Abs(leftX - lineX)),
                        .PreferredTrackDistance = -Math.Max(0.001R, Math.Abs(leftX - lineX)),
                        .AlternateTrackDistance = Math.Max(0.001R, Math.Abs(leftX - lineX)),
                        .OutsideBBox = True,
                        .InsideUsable = IsInsideUsable(leftX, centerY, sheetArea)
                    })
                End If
            Next

            For lane As Integer = 0 To maxLane - 1
                Dim offset = FirstOffset + lane * LaneSpacing
                If axis = "H" Then
                    Dim bottomY = vc.View.SheetMinY.Value - offset
                    placements.Add(New DimCorePlacementResult With {
                        .Orientation = "H",
                        .Side = "bottom",
                        .LaneIndex = lane + 1,
                        .X = centerX,
                        .Y = bottomY,
                        .Offset = offset,
                        .TrackDistance = -Math.Max(0.001R, Math.Abs(bottomY - lineY)),
                        .PreferredTrackDistance = -Math.Max(0.001R, Math.Abs(bottomY - lineY)),
                        .AlternateTrackDistance = Math.Max(0.001R, Math.Abs(bottomY - lineY)),
                        .OutsideBBox = True,
                        .InsideUsable = IsInsideUsable(centerX, bottomY, sheetArea)
                    })
                Else
                    Dim rightX = vc.View.SheetMaxX.Value + offset
                    placements.Add(New DimCorePlacementResult With {
                        .Orientation = "V",
                        .Side = "right",
                        .LaneIndex = lane + 1,
                        .X = rightX,
                        .Y = centerY,
                        .Offset = offset,
                        .TrackDistance = Math.Max(0.001R, Math.Abs(rightX - lineX)),
                        .PreferredTrackDistance = Math.Max(0.001R, Math.Abs(rightX - lineX)),
                        .AlternateTrackDistance = -Math.Max(0.001R, Math.Abs(rightX - lineX)),
                        .OutsideBBox = True,
                        .InsideUsable = IsInsideUsable(rightX, centerY, sheetArea)
                    })
                End If
            Next
            Return placements
        End Function

        Private Function TryCreateAndValidateWindowedDimension(draftDoc As DraftDocument,
                                                               dims As Dimensions,
                                                               line As DimCoreLineCandidate,
                                                               placement As DimCorePlacementResult,
                                                               vc As DimCoreViewCandidate,
                                                               axis As String,
                                                               featureKind As String,
                                                               dimWindow As DimCoreWindow,
                                                               blockedZones As List(Of BoundingBox2D),
                                                               result As DimCoreResult) As Boolean
            If Not placement.InsideUsable Then Return False
            result.DimsTried += 1
            Log("[DIMCORE][DIM][TRY] view=" & vc.Name &
                " feature=" & featureKind &
                " axis=" & axis &
                " lineIdx=" & line.Line.LineIndex.ToString(CultureInfo.InvariantCulture) &
                " method=AddLength")
            Dim dimObj As Dimension = Nothing
            Try
                Dim source As Object = line.Line.SourceLineObject
                If source Is Nothing Then Throw New InvalidOperationException("DVGEOM2 line has no SourceLineObject")
                Dim refObj As Object = ResolveLengthReference(source)

                dimObj = dims.AddLength(refObj)
                If dimObj Is Nothing Then Throw New InvalidOperationException("AddLength returned Nothing")
                Log("[DIMCORE][CREATE][TEMP] view=" & vc.Name & " feature=" & featureKind)

                TryCenterDimensionText(dimObj, axis)
                Dim placementOk = MoveDimensionExterior(draftDoc, dimObj, placement, vc, axis)
                If Not placementOk Then
                    Log("[DIMCORE][VERIFY][WINDOW] ok=False reason=trackdistance_failed")
                    DeleteDimension(dimObj)
                    result.DimsFail += 1
                    Return False
                End If

                Dim value As Double = ReadDimensionValue(dimObj)
                Dim diff As Double = If(Double.IsNaN(value), Double.NaN, Math.Abs(value - line.Line.RawLength))
                Dim valueOk As Boolean = Not Double.IsNaN(diff) AndAlso diff <= ValueTolerance
                Log("[DIMCORE][VERIFY][VALUE] view=" & vc.Name &
                    " feature=" & featureKind &
                    " value=" & Fmt(value) &
                    " expectedRaw=" & Fmt(line.Line.RawLength) &
                    " diff=" & Fmt(diff) &
                    " ok=" & valueOk.ToString())
                If valueOk Then result.ValuesOk += 1

                Dim rx1 As Double = 0.0R, ry1 As Double = 0.0R, rx2 As Double = 0.0R, ry2 As Double = 0.0R
                Dim rangeOk As Boolean = TryReadDimensionRange(dimObj, rx1, ry1, rx2, ry2)
                Log("[DIMCORE][VERIFY][RANGE] ok=" & rangeOk.ToString() &
                    " minX=" & Fmt(Math.Min(rx1, rx2)) &
                    " minY=" & Fmt(Math.Min(ry1, ry2)) &
                    " maxX=" & Fmt(Math.Max(rx1, rx2)) &
                    " maxY=" & Fmt(Math.Max(ry1, ry2)))
                Dim windowOk As Boolean = rangeOk AndAlso IsRangeInsideWindow(rx1, ry1, rx2, ry2, dimWindow) AndAlso Not IntersectsAny(rx1, ry1, rx2, ry2, blockedZones)
                Log("[DIMCORE][VERIFY][WINDOW] ok=" & windowOk.ToString())

                If valueOk AndAlso windowOk Then
                    result.DimsOk += 1
                    result.DimsKept += 1
                    result.PlacementsOk += 1
                    Log("[DIMCORE][DIM][OK] view=" & vc.Name &
                        " feature=" & featureKind &
                        " axis=" & axis &
                        " method=AddLength")
                    Log("[DIMCORE][KEEP] view=" & vc.Name &
                        " feature=" & featureKind &
                        " side=" & placement.Side &
                        " lane=" & placement.LaneIndex.ToString(CultureInfo.InvariantCulture))
                    Return True
                End If

                If Not windowOk Then result.PlacementsFail += 1
                result.DimsRejected += 1
                DeleteDimension(dimObj)
                result.DimsFail += 1
                Return False
            Catch ex As Exception
                result.DimsFail += 1
                Log("[DIMCORE][DIM][FAIL] method=AddLength message=" & OneLine(ex.Message))
                If dimObj IsNot Nothing Then DeleteDimension(dimObj)
                Return False
            End Try
        End Function

        Private Sub DeleteDimension(dimObj As Dimension)
            Try
                Log("[DIMCORE][CLEANUP][DIM_DELETE]")
                dimObj.Delete()
            Catch ex As Exception
                Log("[DIMCORE][CLEANUP][FAIL] message=" & OneLine(ex.Message))
            End Try
        End Sub

        Private Function ResolveLengthReference(source As Object) As Object
            If source Is Nothing Then Return Nothing

            Try
                Dim referenceCandidate As Object = CallByName(source, "Reference", CallType.Get)
                If referenceCandidate IsNot Nothing Then
                    Return referenceCandidate
                End If
            Catch ex As Exception
                Log("[DIMCORE][REF][WARN] method=Reference message=" & OneLine(ex.Message))
            End Try

            Return source
        End Function

        Private Sub CreateDimension(draftDoc As DraftDocument, dims As Dimensions, line As DimCoreLineCandidate, placement As DimCorePlacementResult, vc As DimCoreViewCandidate, axis As String, result As DimCoreResult)
            result.DimsTried += 1
            Log("[DIMCORE][DIM][" & axis & "][TRY] method=AddLength view=" & line.Line.ViewName & " lineIdx=" & line.Line.LineIndex.ToString(CultureInfo.InvariantCulture) &
                " placeX=" & Fmt(placement.X) & " placeY=" & Fmt(placement.Y))
            Try
                Dim source As Object = line.Line.SourceLineObject
                If source Is Nothing Then Throw New InvalidOperationException("DVGEOM2 line has no SourceLineObject")
                Dim refObj As Object = source
                Try
                    refObj = CallByName(source, "Reference", CallType.Get)
                Catch
                End Try

                Dim dimObj As Dimension = dims.AddLength(refObj)
                If dimObj Is Nothing Then Throw New InvalidOperationException("AddLength returned Nothing")

                TryCenterDimensionText(dimObj, axis)
                Dim placementOk = MoveDimensionExterior(draftDoc, dimObj, placement, vc, axis)

                Dim value As Double = ReadDimensionValue(dimObj)
                Dim status As String = ReadDimensionStatus(dimObj)
                Dim diff As Double = If(Double.IsNaN(value), Double.NaN, Math.Abs(value - line.Line.RawLength))
                Dim valueOk As Boolean = Not Double.IsNaN(diff) AndAlso diff <= ValueTolerance
                If valueOk Then result.ValuesOk += 1
                If placementOk Then
                    result.PlacementsOk += 1
                Else
                    result.PlacementsFail += 1
                End If
                result.DimsOk += 1
                Log("[DIMCORE][DIM][" & axis & "][OK] method=AddLength value=" & Fmt(value) & " status=" & status)
                Log("[DIMCORE][VERIFY][" & axis & "] value=" & Fmt(value) & " expectedRaw=" & Fmt(line.Line.RawLength) & " diff=" & Fmt(diff) & " ok=" & valueOk.ToString())
            Catch ex As Exception
                result.DimsFail += 1
                Log("[DIMCORE][DIM][" & axis & "][FAIL] method=AddLength message=" & OneLine(ex.Message))
            End Try
        End Sub

        Private Function MoveDimensionExterior(draftDoc As DraftDocument, dimObj As Dimension, placement As DimCorePlacementResult, vc As DimCoreViewCandidate, axis As String) As Boolean
            Dim tracks As Double() = {placement.PreferredTrackDistance, placement.AlternateTrackDistance}
            For i As Integer = 0 To tracks.Length - 1
                Dim td = tracks(i)
                Log("[DIMCORE][MOVE][" & axis & "][TRY] method=TrackDistance trackDistance=" & Fmt(td) & " x=" & Fmt(placement.X) & " y=" & Fmt(placement.Y))
                Try
                    dimObj.TrackDistance = td
                    Dim outside As Boolean = VerifyActualDimensionOutsideBBox(dimObj, placement, vc, axis)
                    Log("[DIMCORE][MOVE][" & axis & "][OK] method=TrackDistance x=" & Fmt(placement.X) & " y=" & Fmt(placement.Y))
                    If outside Then Return True
                Catch ex As Exception
                    Log("[DIMCORE][MOVE][" & axis & "][FAIL] method=TrackDistance message=" & OneLine(ex.Message))
                End Try
            Next
            Return False
        End Function

        Private Sub TryCenterDimensionText(dimObj As Dimension, axis As String)
            If dimObj Is Nothing Then Return
            Try : CallByName(dimObj, "CoordinateTextPosition", CallType.Let, 1) : Catch : End Try
            Try : CallByName(dimObj, "TextPosition", CallType.Let, 1) : Catch : End Try
            Try : dimObj.SetTextOffsets(0.0R, 0.0R) : Catch : End Try
            Log("[DIMCORE][TEXT][" & axis & "][CENTER] method=TextPosition/SetTextOffsets")
        End Sub

        Private Function VerifyActualDimensionOutsideBBox(dimObj As Dimension, placement As DimCorePlacementResult, vc As DimCoreViewCandidate, axis As String) As Boolean
            Dim desiredOutside As Boolean = IsPlacementOutsideBBox(axis, placement.Side, placement.X, placement.Y, vc.View)
            Dim rx1 As Double = 0.0R, ry1 As Double = 0.0R, rx2 As Double = 0.0R, ry2 As Double = 0.0R
            If TryReadDimensionRange(dimObj, rx1, ry1, rx2, ry2) Then
                Dim centerX = (Math.Min(rx1, rx2) + Math.Max(rx1, rx2)) / 2.0R
                Dim centerY = (Math.Min(ry1, ry2) + Math.Max(ry1, ry2)) / 2.0R
                Dim rangeOutside = IsPlacementOutsideBBox(axis, placement.Side, centerX, centerY, vc.View)
                Return desiredOutside AndAlso rangeOutside
            End If
            Return desiredOutside
        End Function

        Private Shared Function TryReadDimensionRange(d As Dimension, ByRef x1 As Double, ByRef y1 As Double, ByRef x2 As Double, ByRef y2 As Double) As Boolean
            x1 = 0R : y1 = 0R : x2 = 0R : y2 = 0R
            Try
                d.Range(x1, y1, x2, y2)
                Return True
            Catch
                Return False
            End Try
        End Function

        Private Sub LogExistingDimensions(sheet As Sheet)
            Dim n As Integer = 0
            Try
                If sheet IsNot Nothing AndAlso sheet.Dimensions IsNot Nothing Then n = CInt(sheet.Dimensions.Count)
            Catch
                n = -1
            End Try
            Log("[DIMCORE][EXISTING_DIMS] count=" & n.ToString(CultureInfo.InvariantCulture))
            Log("[DIMCORE][CLEANUP][SKIP] reason=no_safe_dim_identification")
        End Sub

        Private Sub LogUsableArea(sheetArea As BoundingBox2D)
            If sheetArea Is Nothing Then
                Log("[DIMCORE][USABLE_AREA] minX=0 minY=0 maxX=0 maxY=0 source=none")
                Return
            End If
            Log("[DIMCORE][USABLE_AREA] minX=" & Fmt(sheetArea.MinX) &
                " minY=" & Fmt(sheetArea.MinY) &
                " maxX=" & Fmt(sheetArea.MaxX) &
                " maxY=" & Fmt(sheetArea.MaxY) &
                " source=currentSheet")
        End Sub

        Private Shared Function IsInsideUsable(x As Double, y As Double, sheetArea As BoundingBox2D) As Boolean
            If sheetArea Is Nothing Then Return x >= 0.0R AndAlso y >= 0.0R
            Return x >= sheetArea.MinX AndAlso x <= sheetArea.MaxX AndAlso y >= sheetArea.MinY AndAlso y <= sheetArea.MaxY
        End Function

        Private Shared Function IsPlacementOutsideBBox(axis As String, side As String, x As Double, y As Double, v As DimensioningLab.DVGeom2ViewInfo) As Boolean
            If v Is Nothing OrElse Not v.SheetMinX.HasValue OrElse Not v.SheetMaxX.HasValue OrElse Not v.SheetMinY.HasValue OrElse Not v.SheetMaxY.HasValue Then Return False
            If String.Equals(axis, "H", StringComparison.OrdinalIgnoreCase) Then
                If String.Equals(side, "top", StringComparison.OrdinalIgnoreCase) Then Return y > v.SheetMaxY.Value + Tol
                If String.Equals(side, "bottom", StringComparison.OrdinalIgnoreCase) Then Return y < v.SheetMinY.Value - Tol
            Else
                If String.Equals(side, "left", StringComparison.OrdinalIgnoreCase) Then Return x < v.SheetMinX.Value - Tol
                If String.Equals(side, "right", StringComparison.OrdinalIgnoreCase) Then Return x > v.SheetMaxX.Value + Tol
            End If
            Return False
        End Function

        Private Shared Function IsRangeInsideWindow(x1 As Double, y1 As Double, x2 As Double, y2 As Double, window As DimCoreWindow) As Boolean
            Dim minX = Math.Min(x1, x2)
            Dim minY = Math.Min(y1, y2)
            Dim maxX = Math.Max(x1, x2)
            Dim maxY = Math.Max(y1, y2)
            Return minX >= window.MinX - Tol AndAlso maxX <= window.MaxX + Tol AndAlso
                   minY >= window.MinY - Tol AndAlso maxY <= window.MaxY + Tol
        End Function

        Private Shared Function IntersectsAny(x1 As Double, y1 As Double, x2 As Double, y2 As Double, zones As IEnumerable(Of BoundingBox2D)) As Boolean
            Dim minX = Math.Min(x1, x2)
            Dim minY = Math.Min(y1, y2)
            Dim maxX = Math.Max(x1, x2)
            Dim maxY = Math.Max(y1, y2)
            For Each zone In zones
                If zone Is Nothing Then Continue For
                If maxX < zone.MinX OrElse minX > zone.MaxX OrElse maxY < zone.MinY OrElse minY > zone.MaxY Then
                    Continue For
                End If
                Return True
            Next
            Return False
        End Function

        Private Sub Finish(result As DimCoreResult)
            Log("[DIMCORE][SUMMARY][DOC] viewsEvaluated=" & result.ViewsEvaluated.ToString(CultureInfo.InvariantCulture) &
                " viewsAccepted=" & result.ViewsAccepted.ToString(CultureInfo.InvariantCulture) &
                " viewsSkippedIso=" & result.ViewsSkippedIso.ToString(CultureInfo.InvariantCulture) &
                " dimsTried=" & result.DimsTried.ToString(CultureInfo.InvariantCulture) &
                " dimsOk=" & result.DimsOk.ToString(CultureInfo.InvariantCulture) &
                " dimsKept=" & result.DimsKept.ToString(CultureInfo.InvariantCulture) &
                " dimsRejected=" & result.DimsRejected.ToString(CultureInfo.InvariantCulture) &
                " dimsFail=" & result.DimsFail.ToString(CultureInfo.InvariantCulture) &
                " valuesOk=" & result.ValuesOk.ToString(CultureInfo.InvariantCulture) &
                " placementsOk=" & result.PlacementsOk.ToString(CultureInfo.InvariantCulture) &
                " placementsFail=" & result.PlacementsFail.ToString(CultureInfo.InvariantCulture))
            Log("[DIMCORE][RESULT] " & If(result.Success, "OK", "FAIL") & " reason=" & result.Reason)
            Log("[DIMCORE][END]")
        End Sub

        Private Shared Function ReadDimensionValue(d As Dimension) As Double
            Try : Return CDbl(d.Value) : Catch : Return Double.NaN : End Try
        End Function

        Private Shared Function ReadDimensionStatus(d As Dimension) As String
            Try : Return Convert.ToString(d.StatusOfDimension, CultureInfo.InvariantCulture) : Catch : Return "" : End Try
        End Function

        Private Sub Log(message As String)
            Try
                If _log IsNot Nothing Then _log(message)
            Catch
            End Try
        End Sub

        Private Shared Function Fmt(v As Double) As String
            If Double.IsNaN(v) OrElse Double.IsInfinity(v) Then Return "NaN"
            Return v.ToString("0.############", CultureInfo.InvariantCulture)
        End Function

        Private Shared Function OneLine(value As String) As String
            Return If(value, "").Replace(vbCr, " ").Replace(vbLf, " ")
        End Function
    End Class
End Namespace
