Imports OPT.OrionP.PanL.clsAdministrador
Public Class FrmDefAplicaciones
#Region "Definiciones"
    ' Herencia e interfaz
    Inherits OPT.OrionP.PanIU.FrmFormInterface
    Implements IPanoramaIU
    ' Enumeradores
    Private Enum EnuValidEntrada As Integer
        enuIdAplicacion = 0
        enuNombre
        enuEdicion
        enuTipoLicen
        enuPreApp
        enuPreEdicion
        enuPreTablas
    End Enum
    ' Variables
    Private MdrwTipoLicencia() As DataRow = Nothing
    Private MobjObjetoForma As clsDefAplicacion
#End Region
#Region "Constructores"
    Public Sub New()
        InitializeComponent()
        henuIdFormulario = enuIdFormularios.enuDefAplicaciones
    End Sub
#End Region
#Region "Implementa interfaz Panorama"
    Protected Overrides Sub SLoad() Implements IPanoramaIU.sLoad
        Dim lcolCamposLlave As New Collection From {
            txtIdAplicacion
        }
        sCargueForma(enuEstForDesGrabar.enuPermanezca,
                enuBBHABotBHAdicionales.None, 7,
                lcolCamposLlave, txtNombre)
    End Sub

    Protected Overrides Sub SInicialiceObjeto() Implements IPanoramaIU.sInicialiceObjeto
        If IsNothing(objObjetoFrm) Then
            objObjetoFrm = New clsDefAplicacion(enuModoInstanciaObjDef.enuNavegable)
            objObjetoFrm.sVayaAlPrimero()
        End If
        MobjObjetoForma = objObjetoFrm
    End Sub

    Protected Overrides Sub SInicialiceControles() Implements IPanoramaIU.SInicialiceControles
        MyBase.SInicialiceControles()
        MdrwTipoLicencia = ClsAdministrador.FdrwConstantesPan(
                EnuGrupoConstantesPanDef.enuTipoLicenciamiento)
        '
        StcValidaControl(enuValidEntrada.enuIdAplicacion) = lblIdAplicacion
        StcValidaControl(enuValidEntrada.enuNombre) = lblNombre
        StcValidaControl(enuValidEntrada.enuEdicion) = lblEdicion
        StcValidaControl(enuValidEntrada.enuTipoLicen) = lblTipoLicenciamiento
        StcValidaControl(enuValidEntrada.enuPreApp) = lblPrefijoApp
        StcValidaControl(enuValidEntrada.enuPreEdicion) = lblPrefijoEdicion
        StcValidaControl(enuValidEntrada.enuPreTablas) = lblPrefijoTablas
        '
        sLleneComboTipoLicenciamiento()
        '
        bttAceptar.TabIndex = 16
        bttCancelar.TabIndex = 17
    End Sub

    Protected Overrides Sub SMuestreDatos() Implements IPanoramaIU.sMuestreDatos
        For Each lobjPropiedad As clsCBPropiedad In MobjObjetoForma.colPropiedades
            Select Case lobjPropiedad.strNombre
                Case "IdApp"
                    txtIdAplicacion.Text = lobjPropiedad.objValorPro
                Case "Nombre"
                    txtNombre.Text = lobjPropiedad.objValorPro
                Case "Edicion"
                    txtEdicion.Text = lobjPropiedad.objValorPro
                Case "PrefijoApp"
                    TxtPrefijoApp.Text = lobjPropiedad.objValorPro
                Case "PrefijoEdicion"
                    txtPrefijoEdicion.Text = lobjPropiedad.objValorPro
                Case "PrefijoTablas"
                    txtPrefijoTablas.Text = lobjPropiedad.objValorPro
                Case "TipoLicenciamiento"
                    cboTipoLicenciamiento.SelectedIndex = lobjPropiedad.objValorPro
                Case "UsaCarpetas"
                    chkUsaCarpetas.Checked = lobjPropiedad.objValorPro
            End Select
        Next
        Me.Text = My.Resources.App & My.Resources.DosPuntosEspacio
        If Not String.IsNullOrEmpty(txtIdAplicacion.Text) Then
            Me.Text &= MobjObjetoForma.StrNombreCompleto
        End If
        SValide()
    End Sub

    Protected Overrides Sub SRegistre() Implements IPanoramaIU.sRegistre
        With MobjObjetoForma
            .objIdAppDefShr.objValorPro = txtIdAplicacion.Text
            .objNombreAppStr.objValorPro = txtNombre.Text
            .objEdicionStr.objValorPro = txtEdicion.Text
            .objPrefijoAppStr.objValorPro = TxtPrefijoApp.Text
            .objPrefijoEdicionStr.objValorPro = txtPrefijoEdicion.Text
            .objTipoLicenciamientoByt.objValorPro = cboTipoLicenciamiento.SelectedIndex
            .objUsaCarpetasBln.objValorPro = chkUsaCarpetas.Checked
        End With
    End Sub

    Protected Overrides Sub SValide() Implements IPanoramaIU.sValide
        With MobjObjetoForma
            StcValidValido(enuValidEntrada.enuIdAplicacion) = .objIdAppDefShr.blnEsValido
            StcValidValido(enuValidEntrada.enuNombre) = .objNombreAppStr.blnEsValido
            StcValidValido(enuValidEntrada.enuEdicion) = .objEdicionStr.blnEsValido
            StcValidValido(enuValidEntrada.enuPreApp) = .objPrefijoAppStr.blnEsValido
            StcValidValido(enuValidEntrada.enuPreEdicion) = .objPrefijoEdicionStr.blnEsValido
            StcValidValido(enuValidEntrada.enuPreTablas) = .objPrefijoTablasStr.blnEsValido
            StcValidValido(enuValidEntrada.enuTipoLicen) = .objTipoLicenciamientoByt.blnEsValido
        End With
        If enuEstiloEdicion <> enuEstilosEdicion.enuSiempreConsultando Then
            sHabiliteBotones()
        End If
        fblnEstanTodosBien()
    End Sub

    Protected Overrides Sub SVacie() Implements IPanoramaIU.sVacie
        '
    End Sub
#End Region
#Region "Procedimientos invalidantes"
    Protected Overrides Function FblnDefinioBusqueda() As Boolean
        With MobjObjetoForma
            Dim lstrCamposMostrar() As String = {.objIdAppDefShr.strNombreCampoBD,
                    .objNombreAppStr.strNombreCampoBD, .objEdicionStr.strNombreCampoBD}
            Dim lstrCampoBusqueda As String = .objNombreAppStr.strNombreCampoBD
            Dim lstrCampoRetornar As String = .objIdAppDefShr.strNombreCampoBD
            Dim lstrTabla As String = "PanAplicaciones"
            hfrmBusqueda.sDefinaBusqueda("Nombre Aplicación", lstrTabla, lstrCamposMostrar,
                    lstrCampoBusqueda, lstrCampoRetornar, "")
        End With
        Return True
    End Function
#End Region
#Region "Captura Eventos Controles"
    Private Sub ELoad(sender As Object, e As System.EventArgs) Handles Me.Load
        sLoad()
    End Sub

    Private Sub Ectl_Validating(ByVal sender As Object, e As System.ComponentModel.CancelEventArgs) _
                Handles txtIdAplicacion.Validating, txtNombre.Validating, txtEdicion.Validating,
                cboTipoLicenciamiento.Validating, TxtPrefijoApp.Validating,
                txtPrefijoEdicion.Validating, txtPrefijoTablas.Validating
        Try
            With MobjObjetoForma
                Select Case True
                    Case sender.Equals(txtIdAplicacion)
                        .objIdAppDefShr.objValorPro = txtIdAplicacion.Text
                    Case sender.Equals(txtNombre)
                        .objNombreAppStr.objValorPro = txtNombre.Text
                    Case sender.Equals(txtEdicion)
                        .objEdicionStr.objValorPro = txtEdicion.Text
                    Case sender.Equals(TxtPrefijoApp)
                        .objPrefijoAppStr.objValorPro = TxtPrefijoApp.Text
                    Case sender.Equals(txtPrefijoEdicion)
                        .objPrefijoEdicionStr.objValorPro = txtPrefijoEdicion.Text
                    Case sender.Equals(txtPrefijoTablas)
                        .objPrefijoTablasStr.objValorPro = txtPrefijoTablas.Text
                    Case sender.Equals(cboTipoLicenciamiento)
                        .objTipoLicenciamientoByt.objValorPro = cboTipoLicenciamiento.SelectedIndex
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

    Private Sub Txt_Focus(ByVal sender As Object, ByVal e As System.EventArgs) _
            Handles txtIdAplicacion.GotFocus, txtNombre.GotFocus, txtEdicion.GotFocus,
            TxtPrefijoApp.GotFocus, txtPrefijoEdicion.GotFocus, txtPrefijoTablas.GotFocus
        sender.SelectAll()
    End Sub

    Private Sub Etxt_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles _
            txtIdAplicacion.KeyDown
        If e.KeyCode = Keys.Enter Then
            SendKeys.Send("{TAB}")
        End If
    End Sub

    Private Sub Efrm_Unload() Handles hfrmBusqueda.FormClosed
        If gblnOK Then
            txtIdAplicacion.Text = hfrmBusqueda.StrResultadoBusqueda
            ectl_Validating(txtIdAplicacion, Nothing)
        End If
        hfrmBusqueda = Nothing
    End Sub
#End Region
#Region "Procedimientos Propios"
    Private Sub SLleneComboTipoLicenciamiento()
        Dim i As Integer
        For i = 0 To mdrwTipoLicencia.GetUpperBound(0)
            cboTipoLicenciamiento.Items.Add(mdrwTipoLicencia(i)("Dato"))
        Next
        cboTipoLicenciamiento.SelectedIndex = 0
    End Sub
#End Region
End Class
