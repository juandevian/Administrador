Public Class FrmAsignarCarpetas
#Region "Definiciones"
    Private MtrnRaiz As TreeNode = Nothing
    Private ReadOnly MobjUsuario As ClsUsuario = Nothing
    Private ReadOnly McolCarpetas As Collection = Nothing
    Private ReadOnly McolCarpetasAsignadas As Collection = Nothing
    Private MintCarpetasUsuario As Integer() = Nothing
    Private MblnAsignando As Boolean = False
    Private MblnOk As Boolean = False
#End Region
#Region "Constructores"
    Public Sub New(ByVal acolCarpetas As Collection, ByVal aobjUsuario As ClsUsuario)
        If aobjUsuario Is Nothing Then
            Throw New ArgumentNullException(NameOf(aobjUsuario))
        End If
        InitializeComponent()
        Me.Text = "Carpetas asignadas a: " & aobjUsuario.ObjIdUsuarioStr.ObjValorPro
        McolCarpetas = acolCarpetas
        MobjUsuario = aobjUsuario
        McolCarpetasAsignadas = MobjUsuario.FcolCarpetasUsuario()
    End Sub
#End Region
#Region "Propiedades"
    Public ReadOnly Property BlnOk As Boolean
        Get
            Return MblnOk
        End Get
    End Property
#End Region
#Region "Captura eventos controles"
    Private Sub ELoad(sender As Object, e As EventArgs) Handles MyBase.Load
        SPuebleTrvAsignarCarpetas()
    End Sub

    Private Sub Trv_AfterCheck(sender As Object, e As TreeViewEventArgs) Handles _
            trvAsignarCarpetas.AfterCheck
        If e.Action <> TreeViewAction.Unknown Then
            Select Case e.Node.Level
                Case 0
                    If Not MblnAsignando Then
                        SSeleccioneCarpetas(e.Node.Checked)
                    End If
                Case 1
                    If Not MblnAsignando Then
                        SSeleccioneUsuario()
                    End If
            End Select
        End If
    End Sub

    Private Sub BttAceptarClick(sender As Object, e As EventArgs) Handles bttAceptar.Click
        MblnOk = True
        SAsigneCarpetas()
        Me.Close()
    End Sub

    Private Sub BttCancelarClick(sender As Object, e As EventArgs) Handles bttCancelar.Click
        MintCarpetasUsuario = Nothing
        MblnOk = False
        Me.Close()
    End Sub
#End Region
#Region "Procedimientos propios"
    Private Sub SPuebleTrvAsignarCarpetas()
        trvAsignarCarpetas.Nodes.Add("Usuario", MobjUsuario.ObjIdUsuarioStr.ObjValorPro)
        MtrnRaiz = trvAsignarCarpetas.Nodes("Usuario")
        If Not IsNothing(McolCarpetas) AndAlso McolCarpetas.Count > 0 Then
            For Each lobjCarpeta As ClsCarpeta In McolCarpetas
                MtrnRaiz.Nodes.Add(lobjCarpeta.ObjIdCarpetaShr.ToString, lobjCarpeta.ObjNombreStr.ObjValorPro)
                Dim ltrnCarpeta As TreeNode = MtrnRaiz.Nodes(lobjCarpeta.ObjIdCarpetaShr.ToString)
                ltrnCarpeta.Tag = lobjCarpeta.ObjIdCarpetaShr.ObjValorPro
            Next
            SMarqueCarpetas()
            MtrnRaiz.ExpandAll()
        End If
    End Sub

    Private Sub SMarqueCarpetas()
        Dim lblnMarcarRaiz As Boolean = True
        If Not IsNothing(McolCarpetasAsignadas) AndAlso McolCarpetasAsignadas.Count > 0 Then
            For Each ltrnCarpeta As TreeNode In MtrnRaiz.Nodes
                If McolCarpetasAsignadas.Contains(ltrnCarpeta.Tag.ToString) Then
                    ltrnCarpeta.Checked = True
                Else
                    ltrnCarpeta.Checked = False
                    lblnMarcarRaiz = False
                End If
            Next
        End If
        MtrnRaiz.Checked = lblnMarcarRaiz
    End Sub

    Private Sub SSeleccioneCarpetas(ByVal ablnChequiado As Boolean)
        MblnAsignando = True
        For Each ltrnNodo As TreeNode In MtrnRaiz.Nodes
            ltrnNodo.Checked = ablnChequiado
        Next
        MblnAsignando = False
    End Sub

    Private Sub SSeleccioneUsuario()
        Dim lblnSeleccionarUsuario As Boolean = True
        For Each ltrnNodo As TreeNode In MtrnRaiz.Nodes
            If Not ltrnNodo.Checked Then
                lblnSeleccionarUsuario = False
                Exit For
            End If
        Next
        If MtrnRaiz.Checked <> lblnSeleccionarUsuario Then
            MblnAsignando = True
            MtrnRaiz.Checked = lblnSeleccionarUsuario
            MblnAsignando = False
        End If

    End Sub

    Private Sub SAsigneCarpetas()
        MintCarpetasUsuario = Nothing
        Dim i As Short = -1
        For Each ltrnNodo As TreeNode In MtrnRaiz.Nodes
            If ltrnNodo.Checked Then
                i += 1
                ReDim Preserve MintCarpetasUsuario(i)
                MintCarpetasUsuario(i) = ltrnNodo.Tag
            End If
        Next
    End Sub

    Public Function FintCarpetasUsuario() As Integer()
        Return MintCarpetasUsuario
    End Function

#End Region
End Class