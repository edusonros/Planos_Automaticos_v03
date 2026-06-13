Imports System
Imports System.Collections.Generic
Imports System.Globalization

Public NotInheritable Class DimensionPlacementService
    Public Class RectangleZoneInfo
        Public Property Name As String
        Public Property MinX As Double
        Public Property MinY As Double
        Public Property MaxX As Double
        Public Property MaxY As Double
        Public Property IsProtectedForDimensions As Boolean = True
    End Class

    Private Sub New()
    End Sub

    Public Shared Function TryAddDistanceBetweenObjectsGeneric(
        dims As Object,
        object1 As Object,
        object2 As Object,
        x1 As Double,
        y1 As Double,
        x2 As Double,
        y2 As Double,
        logger As AppLogger,
        candidateLabel As String,
        preferKeyPoints As Boolean,
        ByRef createdDimension As Object,
        ByRef methodUsed As String) As Boolean

        createdDimension = Nothing
        methodUsed = String.Empty
        logger?.Log("[ADBO][CREATE][TRY] candidate=" & candidateLabel & " preferKeyPoints=" & preferKeyPoints.ToString())
        logger?.Log(String.Format(CultureInfo.InvariantCulture,
                                  "[ADBO_ARGS] candidate={0} object1={1} object2={2} p1=({3:0.############},{4:0.############}) p2=({5:0.############},{6:0.############})",
                                  candidateLabel,
                                  If(object1 Is Nothing, "Nothing", TypeName(object1)),
                                  If(object2 Is Nothing, "Nothing", TypeName(object2)),
                                  x1,
                                  y1,
                                  x2,
                                  y2))
        Dim keyPointPairs As New List(Of KeyValuePair(Of Boolean, Boolean))()

        If preferKeyPoints Then
            keyPointPairs.Add(New KeyValuePair(Of Boolean, Boolean)(True, True))
            keyPointPairs.Add(New KeyValuePair(Of Boolean, Boolean)(True, False))
            keyPointPairs.Add(New KeyValuePair(Of Boolean, Boolean)(False, True))
            keyPointPairs.Add(New KeyValuePair(Of Boolean, Boolean)(False, False))
        Else
            keyPointPairs.Add(New KeyValuePair(Of Boolean, Boolean)(False, False))
            keyPointPairs.Add(New KeyValuePair(Of Boolean, Boolean)(True, True))
            keyPointPairs.Add(New KeyValuePair(Of Boolean, Boolean)(True, False))
            keyPointPairs.Add(New KeyValuePair(Of Boolean, Boolean)(False, True))
        End If

        For Each pair In keyPointPairs
            Try
                logger?.Log(String.Format(CultureInfo.InvariantCulture,
                                          "[ADBO][CREATE][TRY] candidate={0} method=AddDistanceBetweenObjects kp1={1} kp2={2} p1=({3:0.######},{4:0.######}) p2=({5:0.######},{6:0.######})",
                                          candidateLabel, pair.Key, pair.Value, x1, y1, x2, y2))
                logger?.Log("[DIM][CREATE][ADBO][TRY] candidate=" & candidateLabel & " kp1=" & pair.Key.ToString() & " kp2=" & pair.Value.ToString())
                Dim d As Object = CallByName(dims, "AddDistanceBetweenObjects", CallType.Method,
                                             object1, x1, y1, 0.0R, pair.Key,
                                             object2, x2, y2, 0.0R, pair.Value)
                If d IsNot Nothing Then
                    TrySetConstraintFalse(d)
                    createdDimension = d
                    methodUsed = "AddDistanceBetweenObjects"
                    logger?.Log("[ADBO][CREATE][OK] candidate=" & candidateLabel & " method=" & methodUsed)
                    logger?.Log("[DIM][CREATE][ADBO][OK] candidate=" & candidateLabel & " method=" & methodUsed)
                    Return True
                End If
            Catch ex As Exception
                logger?.Warn("[ADBO][CREATE][FAIL] candidate=" & candidateLabel & " method=AddDistanceBetweenObjects hresult=" & ex.HResult.ToString(CultureInfo.InvariantCulture) & " error=" & ex.Message)
                logger?.Warn("[DIM][CREATE][ADBO][FAIL] candidate=" & candidateLabel & " method=AddDistanceBetweenObjects hresult=" & ex.HResult.ToString(CultureInfo.InvariantCulture) & " error=" & ex.Message)
            End Try
        Next

        For Each pair In keyPointPairs
            Try
                logger?.Log(String.Format(CultureInfo.InvariantCulture,
                                          "[ADBO][CREATE][TRY] candidate={0} method=AddDistanceBetweenObjectsEX kp1={1} kp2={2} p1=({3:0.######},{4:0.######}) p2=({5:0.######},{6:0.######})",
                                          candidateLabel, pair.Key, pair.Value, x1, y1, x2, y2))
                logger?.Log("[DIM][CREATE][ADBO][TRY] candidate=" & candidateLabel & " method=AddDistanceBetweenObjectsEX kp1=" & pair.Key.ToString() & " kp2=" & pair.Value.ToString())
                Dim d As Object = CallByName(dims, "AddDistanceBetweenObjectsEX", CallType.Method,
                                             object1, x1, y1, 0.0R, pair.Key, False,
                                             object2, x2, y2, 0.0R, pair.Value, False)
                If d IsNot Nothing Then
                    TrySetConstraintFalse(d)
                    createdDimension = d
                    methodUsed = "AddDistanceBetweenObjectsEX"
                    logger?.Log("[ADBO][CREATE][OK] candidate=" & candidateLabel & " method=" & methodUsed)
                    logger?.Log("[DIM][CREATE][ADBO][OK] candidate=" & candidateLabel & " method=" & methodUsed)
                    Return True
                End If
            Catch ex As Exception
                logger?.Warn("[ADBO][CREATE][FAIL] candidate=" & candidateLabel & " method=AddDistanceBetweenObjectsEX hresult=" & ex.HResult.ToString(CultureInfo.InvariantCulture) & " error=" & ex.Message)
                logger?.Warn("[DIM][CREATE][ADBO][FAIL] candidate=" & candidateLabel & " method=AddDistanceBetweenObjectsEX hresult=" & ex.HResult.ToString(CultureInfo.InvariantCulture) & " error=" & ex.Message)
            End Try
        Next

        Dim ref1 As Object = TryGetReference(object1)
        Dim ref2 As Object = TryGetReference(object2)
        If ref1 IsNot Nothing AndAlso ref2 IsNot Nothing Then
            logger?.Log("[ADBO][CREATE][TRY] candidate=" & candidateLabel & " phase=reference_fallback")
            For Each pair In keyPointPairs
                Try
                    Dim d As Object = CallByName(dims, "AddDistanceBetweenObjects", CallType.Method,
                                                 ref1, x1, y1, 0.0R, pair.Key,
                                                 ref2, x2, y2, 0.0R, pair.Value)
                    If d IsNot Nothing Then
                        TrySetConstraintFalse(d)
                        createdDimension = d
                        methodUsed = "AddDistanceBetweenObjects(Reference)"
                        logger?.Log("[ADBO][CREATE][OK] candidate=" & candidateLabel & " method=" & methodUsed)
                        Return True
                    End If
                Catch ex As Exception
                    logger?.Warn("[ADBO][CREATE][FAIL] candidate=" & candidateLabel & " method=AddDistanceBetweenObjects(Reference) hresult=" & ex.HResult.ToString(CultureInfo.InvariantCulture) & " error=" & ex.Message)
                End Try
            Next
        End If

        Return False
    End Function

    Public Shared Function TryCreateDiameter(
        dims As Object,
        circleObj As Object,
        anchorX As Double,
        anchorY As Double,
        logger As AppLogger,
        candidateLabel As String,
        ByRef createdDimension As Object,
        ByRef methodUsed As String) As Boolean

        createdDimension = Nothing
        methodUsed = String.Empty

        Dim refObj As Object = TryGetReference(circleObj)
        Dim referenceMethods As String() = {"AddCircularDiameter", "AddRadialDiameter", "AddRadius"}
        For Each methodName In referenceMethods
            If refObj Is Nothing Then Exit For
            Try
                logger?.Log("[DIM][CREATE][TRY] candidate=" & candidateLabel & " method=" & methodName & " ref=True")
                Dim d As Object = CallByName(dims, methodName, CallType.Method, refObj)
                If d IsNot Nothing Then
                    TrySetConstraintFalse(d)
                    createdDimension = d
                    methodUsed = methodName & "(Reference)"
                    logger?.Log("[DIM][CREATE][OK] candidate=" & candidateLabel & " method=" & methodUsed)
                    Return True
                End If
            Catch ex As Exception
                logger?.Warn("[DIM][CREATE][FAIL] candidate=" & candidateLabel & " method=" & methodName & "(Reference) error=" & ex.Message)
            End Try
        Next

        Dim methods As String() = {"AddDiameter", "AddRadialDiameter", "AddCircularDiameter"}
        For Each methodName In methods
            Try
                logger?.Log("[DIM][CREATE][TRY] candidate=" & candidateLabel & " method=" & methodName)
                Dim d As Object = CallByName(dims, methodName, CallType.Method, circleObj, anchorX, anchorY, 0.0R, False)
                If d IsNot Nothing Then
                    TrySetConstraintFalse(d)
                    createdDimension = d
                    methodUsed = methodName
                    logger?.Log("[DIM][CREATE][OK] candidate=" & candidateLabel & " method=" & methodName)
                    Return True
                End If
            Catch ex As Exception
                logger?.Warn("[DIM][CREATE][FAIL] candidate=" & candidateLabel & " method=" & methodName & " error=" & ex.Message)
            End Try
        Next

        Return False
    End Function

    Public Shared Function TryCreateRadius(
        dims As Object,
        arcObj As Object,
        anchorX As Double,
        anchorY As Double,
        logger As AppLogger,
        candidateLabel As String,
        ByRef createdDimension As Object,
        ByRef methodUsed As String) As Boolean

        createdDimension = Nothing
        methodUsed = String.Empty

        Dim refObj As Object = TryGetReference(arcObj)
        Dim methods As String() = {"AddRadius", "AddRadialDiameter", "AddCircularDiameter"}

        For Each methodName In methods
            If refObj IsNot Nothing Then
                Try
                    logger?.Log("[DIM][CREATE][TRY] candidate=" & candidateLabel & " method=" & methodName & " ref=True")
                    Dim d As Object = CallByName(dims, methodName, CallType.Method, refObj)
                    If d IsNot Nothing Then
                        TrySetConstraintFalse(d)
                        createdDimension = d
                        methodUsed = methodName & "(Reference)"
                        logger?.Log("[DIM][CREATE][OK] candidate=" & candidateLabel & " method=" & methodUsed)
                        Return True
                    End If
                Catch ex As Exception
                    logger?.Warn("[DIM][CREATE][FAIL] candidate=" & candidateLabel & " method=" & methodName & "(Reference) error=" & ex.Message)
                End Try
            End If

            Try
                logger?.Log("[DIM][CREATE][TRY] candidate=" & candidateLabel & " method=" & methodName)
                Dim d As Object = CallByName(dims, methodName, CallType.Method, arcObj, anchorX, anchorY, 0.0R, False)
                If d IsNot Nothing Then
                    TrySetConstraintFalse(d)
                    createdDimension = d
                    methodUsed = methodName
                    logger?.Log("[DIM][CREATE][OK] candidate=" & candidateLabel & " method=" & methodUsed)
                    Return True
                End If
            Catch
            End Try
        Next

        Return False
    End Function

    Public Shared Function DiagnoseCreatedDimensionState(dimensionObj As Object) As DimensionCreationState
        If dimensionObj Is Nothing Then Return DimensionCreationState.Failed

        Dim status As Integer = TryReadDimensionStatus(dimensionObj)
        Dim relatedCount As Integer = TryReadRelatedCount(dimensionObj)

        If relatedCount > 0 Then
            If status = 1 OrElse status = 5 Then
                Return DimensionCreationState.FloatingButVisible
            End If
            Return DimensionCreationState.Connected
        End If

        If status = 2 Then
            Return DimensionCreationState.Failed
        End If

        If status = 3 OrElse status = 4 Then
            Return DimensionCreationState.Connected
        End If

        Try
            Dim relatedCountLegacy As Integer = Convert.ToInt32(CallByName(dimensionObj, "GetRelatedCount", CallType.Method), CultureInfo.InvariantCulture)
            If relatedCountLegacy > 0 Then Return DimensionCreationState.Connected
        Catch
        End Try

        If TryReadDimensionRange(dimensionObj) Then
            Return DimensionCreationState.FloatingButVisible
        End If

        Return DimensionCreationState.Failed
    End Function

    Public Shared Function TryReadDimensionRange(dimensionObj As Object) As Boolean
        Try
            Dim x1 As Double = 0, y1 As Double = 0, x2 As Double = 0, y2 As Double = 0
            CallByName(dimensionObj, "Range", CallType.Method, x1, y1, x2, y2)
            Return True
        Catch
            Return False
        End Try
    End Function

    Public Shared Function TryReadDimensionRangeValues(dimensionObj As Object, ByRef minX As Double, ByRef minY As Double, ByRef maxX As Double, ByRef maxY As Double) As Boolean
        minX = 0R : minY = 0R : maxX = 0R : maxY = 0R
        Try
            Dim x1 As Double = 0, y1 As Double = 0, x2 As Double = 0, y2 As Double = 0
            CallByName(dimensionObj, "Range", CallType.Method, x1, y1, x2, y2)
            minX = Math.Min(x1, x2)
            minY = Math.Min(y1, y2)
            maxX = Math.Max(x1, x2)
            maxY = Math.Max(y1, y2)
            Return AreFinite(minX, minY, maxX, maxY)
        Catch
            Return False
        End Try
    End Function

    Public Shared Function TryReadTrackDistance(dimensionObj As Object) As Double
        If dimensionObj Is Nothing Then Return 0R
        Try
            Return Convert.ToDouble(CallByName(dimensionObj, "TrackDistance", CallType.Get), CultureInfo.InvariantCulture)
        Catch
            Return 0R
        End Try
    End Function

    Public Shared Function TryReadDisplayDataCounts(dimensionObj As Object, ByRef lineCount As Integer, ByRef arcCount As Integer, ByRef textCount As Integer) As Boolean
        lineCount = 0 : arcCount = 0 : textCount = 0
        If dimensionObj Is Nothing Then Return False
        Try
            Dim dd As Object = CallByName(dimensionObj, "GetDisplayData", CallType.Method)
            If dd Is Nothing Then Return False

            Try
                lineCount = Convert.ToInt32(CallByName(dd, "GetLineCount", CallType.Method), CultureInfo.InvariantCulture)
            Catch
                lineCount = 0
            End Try

            Try
                arcCount = Convert.ToInt32(CallByName(dd, "GetArcCount", CallType.Method), CultureInfo.InvariantCulture)
            Catch
                arcCount = 0
            End Try

            Try
                textCount = Convert.ToInt32(CallByName(dd, "GetTextCount", CallType.Method), CultureInfo.InvariantCulture)
            Catch
                textCount = 0
            End Try

            Return True
        Catch
            Return False
        End Try
    End Function

    Public Shared Function TryRelocateDimension(dimensionObj As Object, candidate As DimensionCandidate, viewInfo As DrawingViewGeometryInfo, logger As AppLogger) As Boolean
        If dimensionObj Is Nothing OrElse candidate Is Nothing OrElse viewInfo Is Nothing Then Return False
        Try
            Dim offset As Double = Math.Max(Math.Max(viewInfo.Width, viewInfo.Height) * 0.18R, 0.012R)
            Dim targetX As Double = If(Math.Abs(candidate.AnchorX) > 0.0000001R, candidate.AnchorX, viewInfo.CenterX)
            Dim targetY As Double = If(Math.Abs(candidate.AnchorY) > 0.0000001R, candidate.AnchorY, viewInfo.CenterY)

            If Math.Abs(candidate.AnchorX) <= 0.0000001R AndAlso Math.Abs(candidate.AnchorY) <= 0.0000001R Then
                Select Case candidate.PlacementSide
                    Case DimensionPlacementSide.Top
                        targetX = SelectMidpointX(candidate, viewInfo)
                        targetY = viewInfo.MaxY + offset
                    Case DimensionPlacementSide.Bottom
                        targetX = SelectMidpointX(candidate, viewInfo)
                        targetY = viewInfo.MinY - offset
                    Case DimensionPlacementSide.Left
                        targetX = viewInfo.MinX - offset
                        targetY = SelectMidpointY(candidate, viewInfo)
                    Case Else
                        targetX = viewInfo.MaxX + offset
                        targetY = SelectMidpointY(candidate, viewInfo)
                End Select
            End If

            Dim minX As Double = 0R, minY As Double = 0R, maxX As Double = 0R, maxY As Double = 0R
            Dim hasRange As Boolean = TryReadDimensionRangeValues(dimensionObj, minX, minY, maxX, maxY)
            Dim currentTrack As Double = TryReadTrackDistance(dimensionObj)
            Dim targetTrack As Double = Math.Max(offset, Math.Abs(currentTrack))

            If hasRange Then
                If candidate.PlacementSide = DimensionPlacementSide.Top OrElse candidate.PlacementSide = DimensionPlacementSide.Bottom Then
                    Dim currentLineY As Double = (minY + maxY) * 0.5R
                    targetTrack = currentTrack + (targetY - currentLineY)
                Else
                    Dim currentLineX As Double = (minX + maxX) * 0.5R
                    targetTrack = currentTrack + (targetX - currentLineX)
                End If
            ElseIf currentTrack = 0R Then
                targetTrack = offset
            End If

            CallByName(dimensionObj, "TrackDistance", CallType.Let, targetTrack)

            Try
                CallByName(dimensionObj, "UpdateStatus", CallType.Method)
            Catch
            End Try

            logger?.Log(String.Format(CultureInfo.InvariantCulture,
                                      "[DIMV2][PLACE][POINT] candidate={0} x={1:0.######} y={2:0.######} track={3:0.######}",
                                      candidate.Label,
                                      targetX,
                                      targetY,
                                      targetTrack))
            Return True
        Catch ex As Exception
            logger?.Warn("[DIMV2][RELOCATE][FAIL] candidate=" & candidate.Label & " error=" & ex.Message)
            Return False
        End Try
    End Function

    Public Shared Sub TryDeleteDimension(dimensionObj As Object)
        If dimensionObj Is Nothing Then Return
        Try
            CallByName(dimensionObj, "Delete", CallType.Method)
        Catch
        End Try
    End Sub

    Public Shared Sub TryApplyStyle(dimensionObj As Object, styleObj As Object, logger As AppLogger)
        If dimensionObj Is Nothing OrElse styleObj Is Nothing Then Return
        Try
            logger?.Log("[DIM][STYLE][APPLY][TRY] " & SafeString(CallByName(styleObj, "Name", CallType.Get)))
            CallByName(dimensionObj, "Style", CallType.Let, styleObj)
            logger?.Log("[DIM][STYLE][APPLY][OK] " & SafeString(CallByName(styleObj, "Name", CallType.Get)))
        Catch ex As Exception
            logger?.Warn("[DIM][STYLE][APPLY][WARN] " & ex.Message)
        End Try
    End Sub

    Private Shared Sub TrySetConstraintFalse(dimensionObj As Object)
        If dimensionObj Is Nothing Then Return
        Try
            CallByName(dimensionObj, "Constraint", CallType.Let, False)
        Catch
        End Try
    End Sub

    Private Shared Function TryGetReference(srcObj As Object) As Object
        If srcObj Is Nothing Then Return Nothing
        Try
            Return CallByName(srcObj, "Reference", CallType.Get)
        Catch
            Return Nothing
        End Try
    End Function

    Private Shared Function TryReadDimensionStatus(dimensionObj As Object) As Integer
        If dimensionObj Is Nothing Then Return 0
        Try
            Return Convert.ToInt32(CallByName(dimensionObj, "StatusOfDimension", CallType.Get), CultureInfo.InvariantCulture)
        Catch
            Return 0
        End Try
    End Function

    Private Shared Function TryReadRelatedCount(dimensionObj As Object) As Integer
        If dimensionObj Is Nothing Then Return 0
        Try
            Return Convert.ToInt32(CallByName(dimensionObj, "GetRelatedCount", CallType.Method), CultureInfo.InvariantCulture)
        Catch
        End Try

        Try
            Dim count As Integer = 0
            CallByName(dimensionObj, "GetRelatedCount", CallType.Method, count)
            Return count
        Catch
        End Try

        Return 0
    End Function

    Private Shared Function SafeString(value As Object) As String
        If value Is Nothing Then Return String.Empty
        Try
            Return Convert.ToString(value, CultureInfo.InvariantCulture)
        Catch
            Return String.Empty
        End Try
    End Function

    Private Shared Function SelectMidpointX(candidate As DimensionCandidate, viewInfo As DrawingViewGeometryInfo) As Double
        If candidate IsNot Nothing AndAlso candidate.PickPoint1 IsNot Nothing AndAlso candidate.PickPoint2 IsNot Nothing Then
            Return (candidate.PickPoint1.X + candidate.PickPoint2.X) * 0.5R
        End If
        Return viewInfo.CenterX
    End Function

    Private Shared Function SelectMidpointY(candidate As DimensionCandidate, viewInfo As DrawingViewGeometryInfo) As Double
        If candidate IsNot Nothing AndAlso candidate.PickPoint1 IsNot Nothing AndAlso candidate.PickPoint2 IsNot Nothing Then
            Return (candidate.PickPoint1.Y + candidate.PickPoint2.Y) * 0.5R
        End If
        Return viewInfo.CenterY
    End Function

    Private Shared Function AreFinite(ParamArray values As Double()) As Boolean
        For Each value In values
            If Double.IsNaN(value) OrElse Double.IsInfinity(value) Then Return False
        Next
        Return True
    End Function
End Class
