Option Strict Off

Imports System.Collections.Generic
Imports System.Globalization
Imports SolidEdgeDraft
Imports SolidEdgeFrameworkSupport

Friend NotInheritable Class DimensionStyleResolver
    Private Sub New()
    End Sub

    Public Shared Function ResolveDimensionStyle(draft As DraftDocument, styleName As String, log As Object) As Object
        If draft Is Nothing OrElse String.IsNullOrWhiteSpace(styleName) Then Return Nothing

        Dim styles As Object = Nothing
        Try
            styles = CallByName(draft, "DimensionStyles", CallType.Get)
        Catch
            styles = Nothing
        End Try
        If styles Is Nothing Then Return Nothing

        Return FindStyleByName(styles, styleName)
    End Function

    Public Shared Function ApplyDimensionStyle(dimObj As Dimension, resolvedStyle As Object, log As Object) As Boolean
        If dimObj Is Nothing OrElse resolvedStyle Is Nothing Then Return False

        Dim styleName As String = ""
        Try
            styleName = Convert.ToString(CallByName(resolvedStyle, "Name", CallType.Get), CultureInfo.InvariantCulture)
        Catch
            styleName = ""
        End Try

        Try
            CallByName(dimObj, "Style", CallType.Let, resolvedStyle)
            Return True
        Catch
        End Try

        If String.IsNullOrWhiteSpace(styleName) Then Return False

        Try
            CallByName(dimObj, "StyleName", CallType.Let, styleName)
            Return True
        Catch
            Return False
        End Try
    End Function

    Private Shared Function FindStyleByName(styles As Object, styleName As String) As Object
        If styles Is Nothing OrElse String.IsNullOrWhiteSpace(styleName) Then Return Nothing

        Try
            Dim n As Integer = CInt(CallByName(styles, "Count", CallType.Get))
            For i As Integer = 1 To n
                Try
                    Dim it As Object = CallByName(styles, "Item", CallType.Method, i)
                    Dim nm As String = Convert.ToString(CallByName(it, "Name", CallType.Get), CultureInfo.InvariantCulture)
                    If String.Equals(NormalizeStyleName(nm), NormalizeStyleName(styleName), StringComparison.OrdinalIgnoreCase) Then
                        Return it
                    End If
                Catch
                End Try
            Next
        Catch
        End Try

        Return Nothing
    End Function

    Private Shared Function NormalizeStyleName(value As String) As String
        If String.IsNullOrWhiteSpace(value) Then Return ""
        Dim text As String = value.Trim().Replace(ChrW(&HA0), " ")
        Do While text.Contains("  ")
            text = text.Replace("  ", " ")
        Loop
        Return text
    End Function
End Class
