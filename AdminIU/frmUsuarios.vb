Imports OPT.OrionP.PanL.clsAdministrador
Public Class FrmUsuarios
#Region "Definiciones"
    ' Herencia
    Inherits OPT.OrionP.PanIU.FrmFormInterface
    Implements IPanoramaIU
    '
    Private Enum EnuValidEntrada As Integer
        enuIDUsuario = 0
        enuNombre
        enuContrasena
        enuTipoCambio
        enuFechaExpiracion
    End Enum
    ' 
    Private MdrwTipoCambio() As DataRow = Nothing
    Private MobjObjetoForma As clsUsuario = Nothing

    Private McolPerfilesUsuario As Collection = Nothing
    Private McolCarpetasUsuario As Collection = Nothing
#End Region
#Region "Constructores"
    Public Sub New(ByVal aobjUsuario As clsUsuario)
        InitializeComponent()
        henuIdFormulario = enuIdFormularios.enuUsuarios
        MobjObjetoForma = aobjUsuario
        sAdicioneCtlRestringido(lsvPerfiles)
        sAdicioneCtlRestringido(lsvCarpetas)
    End Sub
#End Region
#Region "Implementa interfaz Panorama"
    Protected Overrides Sub SLoad() Implements IPanoramaIU.sLoad
        Dim lcolCamposLlave As New Collection From {
            txtIdUsuario
        }
        SCargueForma(EnuEstForDesGrabar.enuPermanezca,
                EnuBBHABotBHAdicionales.None, 5,
                lcolCamposLlave, chkActivo)
    End Sub

    Protected Overrides Sub SInicialiceObjeto() Implements IPanoramaIU.sInicialiceObjeto
        If IsNothing(MobjObjetoForma) Then
            If enuEstiloEdicion = enuEstilosEdicion.enuCreando Then
                MobjObjetoForma = gobjAdministrador.fobjNuevoUsuario
            End If
        End If
        objObjetoFrm = MobjObjetoForma
    End Sub

    Protected Overrides Sub SInicialiceControles() Implements IPanoramaIU.SInicialiceControles
        MyBase.SInicialiceControles()
        MdrwTipoCambio = ClsAdministrador.FdrwConstantesPan(EnuGrupoConstantesPanDef.enuTipoCambioContrasena)
        '
        StcValidaControl(enuValidEntrada.enuIDUsuario) = lblIdUsuario
        StcValidaControl(enuValidEntrada.enuNombre) = lblNombre
        StcValidaControl(enuValidEntrada.enuContrasena) = lblNuevaContrasena
        StcValidaControl(enuValidEntrada.enuFechaExpiracion) = lblProximaExpiracion
        StcValidaControl(enuValidEntrada.enuTipoCambio) = lblTipoCambio
        '
        SPuebleComboBox(MdrwTipoCambio, "Dato", cboTipoCambio)
        cboTipoCambio.SelectedIndex = 1
        '
        bttAceptar.TabIndex = 8
        bttCancelar.TabIndex = 9
    End Sub

    Protected Overrides Sub SMuestreDatos() Implements IPanoramaIU.sMuestreDatos
        For Each lobjPropiedad As clsCBPropiedad In objObjetoFrm.colPropiedades
            Select Case lobjPropiedad.strNombre
                Case "IdUsuario"
                    txtIdUsuario.Text = lobjPropiedad.objValorPro
                Case "Nombre"
                    txtNombre.Text = lobjPropiedad.objValorPro
                Case "TipoCambioContrasena"
                    cboTipoCambio.SelectedIndex = lobjPropiedad.objValorPro
                Case "FechaExpiracion"
                    dtpFechaExpiracion.Value = lobjPropiedad.objValorPro
                Case "FechaCreacion"
                    txtFechaCreacion.Text = CStr(lobjPropiedad.objValorPro)
                Case "FechaCambio"
                    txtUltimoCambio.Text = CStr(lobjPropiedad.objValorPro)
                Case "EstaActivo"
                    chkActivo.Checked = lobjPropiedad.objValorPro
            End Select
        Next
        If henuOperacionEnForma = enuOpeEnFor.enuConsultando Then
            sPueblePerfilesUsuario()
            sPuebleCarpetasUsuario()
            txtConfirmarContrasena.Text = String.Empty
            txtContrasena.Text = String.Empty
        End If
        Me.Text = My.Resources.Usuario & My.Resources.DosPuntosEspacio
        If Not String.IsNullOrEmpty(txtIdUsuario.Text) Then
            Me.Text &= txtIdUsuario.Text
        End If
        SValide()
    End Sub

    Protected Overrides Sub SRegistre() Implements IPanoramaIU.sRegistre
        With MobjObjetoForma
            .objIdUsuarioStr.objValorPro = txtIdUsuario.Text
            .objNombreUsuarioStr.objValorPro = txtNombre.Text
            .objTipoCambioContrasenaByt.objValorPro = cboTipoCambio.SelectedIndex
            .objFechaExpiracionDtm.objValorPro = dtpFechaExpiracion.Value
            .objEstaActivoUsuarioBln.objValorPro = chkActivo.Checked
            .objContrasenaUsuarioStr.sConfirmeContrasena(txtConfirmarContrasena.Text)
        End With
    End Sub

    Protected Overrides Sub SValide() Implements IPanoramaIU.sValide
        With MobjObjetoForma
            StcValidValido(enuValidEntrada.enuIDUsuario) = .objIdUsuarioStr.blnEsValido
            StcValidValido(enuValidEntrada.enuNombre) = .objNombreUsuarioStr.blnEsValido
            If henuOperacionEnForma <> enuOpeEnFor.enuConsultando Then
                StcValidValido(enuValidEntrada.enuContrasena) = .objContrasenaUsuarioStr.blnEsValido
            Else
                StcValidValido(enuValidEntrada.enuContrasena) = True
            End If
            StcValidValido(enuValidEntrada.enuFechaExpiracion) = .objFechaExpiracionDtm.blnEsValido
            StcValidValido(enuValidEntrada.enuTipoCambio) = .objTipoCambioContrasenaByt.blnEsValido
        End With
        ' Para todas las formas
        sHabiliteBotones()
    End Sub

    Protected Overrides Sub SVacie() Implements IPanoramaIU.sVacie
        '
    End Sub
#End Region
#Region "Procedimientos invalidantes"
    Protected Overrides Function FblnCrear() As Boolean
        chkActivo.Checked = True
        Return MyBase.fblnCrear()
    End Function

    Protected Overrides Function FblnModificar() As Boolean
        Dim lblnModificar = MyBase.fblnModificar()
        If lblnModificar Then
            sChequeeDTPEnabled()
        End If
        Return lblnModificar
    End Function

    Protected Overrides Function FblnDefinioBusqueda() As Boolean
        With MobjObjetoForma
            Dim lstrCamposMostrar() As String = {.objIdUsuarioStr.strNombreCampoBD,
                    .objNombreUsuarioStr.strNombreCampoBD}
            Dim lstrCampoBusqueda As String = .objNombreUsuarioStr.strNombreCampoBD
            Dim lstrCampoRetornar As String = .objIdUsuarioStr.strNombreCampoBD
            Dim lstrTabla As String = "PanUsuario"
            Dim lstrFiltro = .objEstaActivoUsuarioBln.strNombreCampoBD & " = True"
            hfrmBusqueda.sDefinaBusqueda("Nombre Usuario", lstrTabla, lstrCamposMostrar, lstrCampoBusqueda,
                    lstrCampoRetornar, lstrFiltro)
        End With
        Return True
    End Function

    Protected Overrides Sub SCancele()
        If henuOperacionEnForma <> enuOpeEnFor.enuConsultando Then
            With MobjObjetoForma
                If .enuEstadoActualizacion <> enuEstadoObjetoDef.enuConsultando Then
                    If fblnEstanTodosBien() AndAlso .blnTengoCambios Then
                        Dim lstrMensaje As String = "Los datos del Usuario han cambiado!" & vbCrLf &
                                "Desea guardar los cambios?"
                        If MsgBox(lstrMensaje, vbYesNo, "Aceptar Cambios") = vbYes Then
                            If .enuEstadoActualizacion = enuEstadoObjetoDef.enuCreando Then
                                ClsAdministrador.SAdicioneUsuario(MobjObjetoForma)
                            ElseIf .enuEstadoActualizacion = enuEstadoObjetoDef.enuModificando Then
                                .sActualice(True)
                            End If
                        Else
                            If .enuEstadoActualizacion = enuEstadoObjetoDef.enuModificando Then
                                .sNormaliceEstado(True)
                            End If
                        End If
                    Else
                        .sNormaliceEstado(True)
                    End If
                End If
            End With
        End If
        MyBase.sCancele()
    End Sub

    Protected Overrides Sub SGuarde()
        sRegistre()
        sValide()
        If fblnEstanTodosBien() Then
            If objObjetoFrm.blnTengoCambios Then
                If henuOperacionEnForma = enuOpeEnFor.enuCreando Then
                    ClsAdministrador.SAdicioneUsuario(MobjObjetoForma)
                Else
                    MobjObjetoForma.sActualice(True)
                End If
            End If
            sFinaliceOperacion()
            eCerrarClick(Me, Nothing)
        End If
    End Sub
#End Region
#Region "Captura Eventos Controles"
    Private Sub ELoad(sender As Object, e As System.EventArgs) Handles Me.Load
        sLoad()
    End Sub

    Private Sub Ectl_Validating(ByVal sender As Object, e As System.ComponentModel.CancelEventArgs) Handles _
                txtIdUsuario.Validating, txtNombre.Validating, txtContrasena.Validating, cboTipoCambio.Validating,
                dtpFechaExpiracion.Validating, txtConfirmarContrasena.Validating
        Try
            With MobjObjetoForma
                Select Case True
                    Case sender.Equals(txtIdUsuario)
                        .objIdUsuarioStr.objValorPro = txtIdUsuario.Text
                    Case sender.Equals(txtNombre)
                        .objNombreUsuarioStr.objValorPro = txtNombre.Text
                    Case sender.Equals(txtContrasena)
                        .objContrasenaUsuarioStr.objValorPro = txtContrasena.Text
                    Case sender.Equals(txtConfirmarContrasena)
                        .objContrasenaUsuarioStr.sConfirmeContrasena(txtConfirmarContrasena.Text)
                    Case sender.Equals(cboTipoCambio)
                        .objTipoCambioContrasenaByt.objValorPro = cboTipoCambio.SelectedIndex
                    Case sender.Equals(dtpFechaExpiracion)
                        .objFechaExpiracionDtm.objValorPro = dtpFechaExpiracion.Value
                End Select
            End With
            sMuestreDatos()
        Catch ex As PanLException
            clsPanorama.sProceseExcepcion(ex, ex.NumeroErr)
        Catch ex As PanDatException
            clsPanorama.sProceseExcepcion(ex, ex.NumeroErr)
        Catch ex As Exception
            clsPanorama.sProceseExcepcion(ex)
            Throw
        End Try
        SProceseMensaje()
        If gobjMensaje.blnHayMensaje Then
            If Not blnSinConexion Then
                If henuOperacionEnForma = enuOpeEnFor.enuConsultando Then
                    MobjObjetoForma.sRefresqueObj()
                    sRefresqueFrm()
                End If
            End If
        End If
    End Sub

    Private Sub Txt_Focus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtIdUsuario.GotFocus, _
            txtContrasena.GotFocus, txtConfirmarContrasena.GotFocus
        sender.SelectAll()
    End Sub

    Private Sub CboTipoCambio_SelectedValueChanged() Handles cboTipoCambio.SelectedValueChanged
        sChequeeDTPEnabled()
    End Sub

    Private Sub CboTipoCambio_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles _
            cboTipoCambio.LostFocus
        If fblnEstanTodosBien() Then
            If CByte(cboTipoCambio.SelectedItem.ToString.Substring(0, 2)) = 3 Then
                dtpFechaExpiracion.Focus()
            Else
                bttAceptar.Focus()
            End If
        End If
    End Sub

    Private Sub ChkActicvo_CheckedChanged() Handles chkActivo.CheckedChanged
        MobjObjetoForma.objEstaActivoUsuarioBln.objValorPro = chkActivo.Checked
    End Sub

    Private Sub Etxt_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles _
            txtIdUsuario.KeyDown
        If e.KeyCode = Keys.Enter Then
            SendKeys.Send("{TAB}")
        End If
    End Sub

    Private Sub Efrm_Unload() Handles hfrmBusqueda.FormClosed
        If gblnOK Then
            txtIdUsuario.Text = hfrmBusqueda.StrResultadoBusqueda
            ectl_Validating(txtIdUsuario, Nothing)
        End If
        hfrmBusqueda = Nothing
    End Sub
#End Region
#Region "Procedimientos Propios"
    Private Sub SConfigureListViewCarpetas()
        With lsvCarpetas
            .Columns.Add(My.Resources.IdCarpeta, 84)
            .Columns.Add(My.Resources.NomCarpeta, 200)
            .View = View.Details
            .AllowColumnReorder = True
            .FullRowSelect = True
            .Sorting = SortOrder.Ascending
        End With
    End Sub

    Private Sub SConfigureListViewPerfiles()
        With lsvPerfiles
            .Columns.Add(My.Resources.App, 180)
            .Columns.Add(My.Resources.Perfil, 104)
            .View = View.Details
            .AllowColumnReorder = True
            .FullRowSelect = True
            .Sorting = SortOrder.Ascending
        End With
    End Sub

    Private Sub SPuebleCarpetasUsuario()
        McolCarpetasUsuario = MobjObjetoForma.FcolCarpetasUsuario()
        lsvCarpetas.Clear()
        sConfigureListViewCarpetas()
        If Not IsNothing(mcolCarpetasUsuario) AndAlso mcolCarpetasUsuario.Count > 0 Then
            For Each lobjCarUsu As clsCarpetaUsuario In mcolCarpetasUsuario
                Dim llviCarpetaUsu As New ListViewItem(lobjCarUsu.objIdCarpetaUsuarioShr.ToString)
                llviCarpetaUsu.SubItems.Add(lobjCarUsu.objNombreCarpetaStr.objValorPro)
                lsvCarpetas.Items.Add(llviCarpetaUsu)
            Next
        End If
    End Sub

    Private Sub SPueblePerfilesUsuario()
        Dim lstrPerfil As String = String.Empty
        Dim lstrApp As String = String.Empty
        McolPerfilesUsuario = MobjObjetoForma.FcolPerfilesUsuario()
        lsvPerfiles.Clear()
        sConfigureListViewPerfiles()
        If Not IsNothing(mcolPerfilesUsuario) AndAlso mcolPerfilesUsuario.Count > 0 Then
            For Each lobjPerUsu As clsPerfilUsuario In mcolPerfilesUsuario
                With lobjPerUsu
                    lstrApp = .objIdAppPerfilUsuarioShr.ToString & Space(1) &
                            .objNombreAppPerfilUsuarioStr.objValorPro
                    lstrPerfil = .objIdPerfilUsuarioShr.ToString & Space(1) &
                            .objNombrePerfilUsuarioStr.objValorPro
                End With
                Dim llviPerfilUsu As New ListViewItem(lstrApp)
                llviPerfilUsu.SubItems.Add(lstrPerfil)
                lsvPerfiles.Items.Add(llviPerfilUsu)
            Next
        End If
    End Sub

    Private Sub SChequeeDTPEnabled()
        If henuOperacionEnForma <> enuOpeEnFor.enuConsultando Then
            If (CByte(cboTipoCambio.Text.Substring(0, 2)) =
                    enuTipoCambioContrasenaDef.enuAlVencimiento) Then
                dtpFechaExpiracion.Enabled = True
            Else
                dtpFechaExpiracion.Enabled = False
            End If
        End If
    End Sub
#End Region
End Class