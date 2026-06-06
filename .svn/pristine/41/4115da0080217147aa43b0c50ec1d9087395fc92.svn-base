Imports OPT.OrionP.PanL.clsAdministrador
Public Class FrmAsignarPerfiles
#Region "Definiciones"
    Private ReadOnly McolAplicacionesInstaladas As Collection = Nothing
    Private MtrnRaiz As TreeNode = Nothing
    Private ReadOnly MobjUsuario As ClsUsuario = Nothing
    Private MobjApp As Aplicacion.clsAplicacion = Nothing
    Private ReadOnly McolPerfilesUsuario As Collection = Nothing
    Private MstrPerfilesUsuario As String() = Nothing
    Private MstrAppsConPerfil As String() = Nothing
    Private MblnAsignando As Boolean = False
    Private MblnOk As Boolean = False
#End Region
#Region "Constructores"
    Public Sub New(ByVal acolAppsInstaladas As Collection, ByVal aobjUsuario As clsUsuario)
        If aobjUsuario Is Nothing Then
            Throw New ArgumentNullException(NameOf(aobjUsuario))
        End If
        InitializeComponent()
        Me.Text = "Perfiles de: " & aobjUsuario.objIdUsuarioStr.objValorPro
        mcolAplicacionesInstaladas = acolAppsInstaladas
        mobjUsuario = aobjUsuario
        McolPerfilesUsuario = aobjUsuario.FcolPerfilesUsuario()
    End Sub
#End Region
#Region "Propiedades"
    Public ReadOnly Property BlnOk As Boolean
        Get
            Return mblnOk
        End Get
    End Property
#End Region
#Region "Captura eventos controles"
    Private Sub ELoad(sender As Object, e As EventArgs) Handles Me.Load
        sPuebleTrvAsinarPerfiles()
    End Sub

    Private Sub Trv_BeforeCheck(sender As Object, e As TreeViewCancelEventArgs) Handles _
            trvAsignarPefiles.BeforeCheck
        If e.Node.Level = 0 OrElse e.Node.Level = 1 Then
            If Not mblnAsignando Then
                e.Cancel = True
            End If
        End If
    End Sub

    Private Sub Trv_AfterCheck(sender As Object, e As TreeViewEventArgs) Handles _
            trvAsignarPefiles.AfterCheck
        If e.Node.Level = 2 Then
            If e.Action <> TreeViewAction.Unknown Then
                sCambieCheckNodos(e.Node, e.Node.Checked)
            End If
        End If
    End Sub

    Private Sub BttAceptarClick(sender As Object, e As EventArgs) Handles bttAceptar.Click
        mblnOk = True
        sAsignePerfiles()
        Me.Close()
    End Sub

    Private Sub BttCancelarClick(sender As Object, e As EventArgs) Handles bttCancelar.Click
        mstrPerfilesUsuario = Nothing
        mstrAppsConPerfil = Nothing
        mblnOk = False
        Me.Close()
    End Sub
#End Region
#Region "Procedimientos propios"
    Public Function FstrPerfilesusuario() As String()
        Return mstrPerfilesUsuario
    End Function

    Public Function FstrAppsConPerfil() As String()
        Return mstrAppsConPerfil
    End Function

    Private Sub SPuebleTrvAsinarPerfiles()
        trvAsignarPefiles.Nodes.Add("Usuario", mobjUsuario.objIdUsuarioStr.objValorPro)
        mtrnRaiz = trvAsignarPefiles.Nodes("Usuario")
        If Not IsNothing(mcolAplicacionesInstaladas) AndAlso mcolAplicacionesInstaladas.Count > 0 Then
            For Each lobjApp As Aplicacion.clsAplicacion In mcolAplicacionesInstaladas
                mobjApp = lobjApp
                mtrnRaiz.Nodes.Add(mobjApp.objIdAppShr.ToString, mobjApp.strNombreCompleto)
                Dim ltrnApp As TreeNode = mtrnRaiz.Nodes(mobjApp.objIdAppShr.ToString)
                ltrnApp.Tag = mobjApp.objIdAppShr.objValorPro
                sPueblePerfilesDisponibles(ltrnApp)
            Next
            sMarquePerfilesUsuario()
            mtrnRaiz.ExpandAll()
        End If
    End Sub

    Private Sub SPueblePerfilesDisponibles(ByVal atrnNodoApp As TreeNode)
        Dim lcolPerfilesApp As Collection
        Dim lstrKey As String
        Dim ltrnPerfil As TreeNode
        If Not IsNothing(mobjApp) Then
            lcolPerfilesApp = mobjApp.colPerfiles(False)
            If Not IsNothing(lcolPerfilesApp) AndAlso lcolPerfilesApp.Count > 0 Then
                For Each lobjPer As clsPerfil In lcolPerfilesApp
                    lstrKey = lobjPer.objIdAppPerfilShr.ToString & lobjPer.objIdPerfilShr.ToString
                    atrnNodoApp.Nodes.Add(lstrKey, lobjPer.objNombrePerfilStr.objValorPro)
                    ltrnPerfil = atrnNodoApp.Nodes(lstrKey)
                    ltrnPerfil.Tag = lstrKey
                Next
            End If
        End If
    End Sub

    Private Sub SMarquePerfilesUsuario()
        If Not IsNothing(mcolPerfilesUsuario) AndAlso mcolPerfilesUsuario.Count > 0 Then
            Dim lstrKey As String
            For Each lobjPerUsu As ClsPerfilUsuario In mcolPerfilesUsuario
                lstrKey = lobjPerUsu.ObjIdAppPerfilUsuarioShr.ToString &
                        lobjPerUsu.ObjIdPerfilUsuarioShr.ToString
                sMarquePerfilAsignado(lstrKey)
            Next
        End If
    End Sub

    Private Sub SMarquePerfilAsignado(ByVal astrKey As String)
        Dim i As UShort
        Dim ltrnRaiz As TreeNode = trvAsignarPefiles.Nodes(0)
        Dim ltrnApp As TreeNode = Nothing
        For i = 0 To ltrnRaiz.Nodes.Count - 1
            ltrnApp = ltrnRaiz.Nodes(i)
            For Each ltrnPerf As TreeNode In ltrnApp.Nodes
                If ltrnPerf.Tag = astrKey Then
                    ltrnPerf.Checked = True
                    sCambieCheckPadres(ltrnApp)
                End If
            Next
        Next
    End Sub

    Private Sub SCambieCheckNodos(ByVal atrnNodo As TreeNode, ByVal ablnChequiado As Boolean)
        Dim ltrnPadre As TreeNode = atrnNodo.Parent
        For Each ltrNodo As TreeNode In ltrnPadre.Nodes
            If ablnChequiado Then
                If Not ltrNodo.Equals(atrnNodo) Then
                    If ltrNodo.Checked Then
                        ltrNodo.Checked = False
                    End If
                End If
            End If
        Next
        sCambieCheckPadres(ltrnPadre)
    End Sub

    Private Sub SCambieCheckPadres(ByRef atrnNodoPadre As TreeNode)
        Dim lblnChequiar As Boolean = False
        mblnAsignando = True
        For Each ltrnNodo As TreeNode In atrnNodoPadre.Nodes
            If ltrnNodo.Checked Then
                lblnChequiar = True
                Exit For
            End If
        Next
        atrnNodoPadre.Checked = lblnChequiar
        atrnNodoPadre.Parent.Checked = lblnChequiar
        mblnAsignando = False
    End Sub

    Private Sub SAsignePerfiles()
        Dim ltrnApp As TreeNode
        Dim lblnAppConPerfil As Boolean = False
        Dim i As UShort = 0
        Dim k As UShort = 0
        mstrPerfilesUsuario = Nothing
        mstrAppsConPerfil = Nothing
        For j As UShort = 0 To mtrnRaiz.Nodes.Count - 1
            ltrnApp = mtrnRaiz.Nodes(j)
            For Each ltrnPerfil As TreeNode In ltrnApp.Nodes
                If ltrnPerfil.Checked Then
                    ReDim Preserve mstrPerfilesUsuario(i)
                    mstrPerfilesUsuario(i) = ltrnPerfil.Tag
                    i += 1
                    lblnAppConPerfil = True
                    Exit For
                End If
            Next
            If lblnAppConPerfil Then
                ReDim Preserve mstrAppsConPerfil(k)
                mstrAppsConPerfil(k) = ltrnApp.Tag
                k += 1
            End If
        Next
    End Sub
#End Region
End Class