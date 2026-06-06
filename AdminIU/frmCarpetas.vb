Imports OPT.OrionP.PanL.clsAdministrador
Imports OPT.OrionP.PanIU
Public Class FrmCarpetas
#Region "Definiciones"
    ' Herencia
    Inherits OPT.OrionP.PanIU.FrmFormInterface
    Implements IPanoramaIU
    ' Enumeradores
    Private Enum EnuValidEntrada As Integer
        enuNombre = 0
    End Enum
    ' 
    Private MobjObjetoForma As clsCarpeta = Nothing
#End Region
#Region "Constructores"
    Public Sub New(ByVal aobjCarpeta As clsCarpeta)
        InitializeComponent()
        henuIdFormulario = enuIdFormularios.enuCarpetas
        MobjObjetoForma = aobjCarpeta
    End Sub
#End Region
#Region "Implementa interfaz Panorama"
    Protected Overrides Sub SLoad() Implements IPanoramaIU.sLoad
        sCargueForma(enuEstForDesGrabar.enuDescargue,
                enuBBHABotBHAdicionales.None, 1,
                Nothing, txtNombreCarpeta)
    End Sub

    Protected Overrides Sub SInicialiceObjeto() Implements IPanoramaIU.sInicialiceObjeto
        If IsNothing(MobjObjetoForma) Then
            If enuEstiloEdicion = enuEstilosEdicion.enuCreando Then
                MobjObjetoForma = gobjAdministrador.fobjNuevaCarpeta
            End If
        End If
        objObjetoFrm = MobjObjetoForma
    End Sub

    Protected Overrides Sub SInicialiceControles() Implements IPanoramaIU.SInicialiceControles
        MyBase.SInicialiceControles()
        StcValidaControl(EnuValidEntrada.enuNombre) = lblNombreCarpeta
        '
        bttAceptar.TabIndex = 9
        bttCancelar.TabIndex = 10
    End Sub

    Protected Overrides Sub SMuestreDatos() Implements IPanoramaIU.sMuestreDatos
        For Each lobjPropiedad As clsCBPropiedad In objObjetoFrm.colPropiedades
            Select Case lobjPropiedad.strNombre
                Case "IdCarpeta"
                    txtIdCarpeta.Text = lobjPropiedad.objValorPro
                Case "Activa"
                    chkActiva.Checked = lobjPropiedad.objValorPro
                Case "Nombre"
                    txtNombreCarpeta.Text = lobjPropiedad.objValorPro
            End Select
        Next
        Me.Text = My.Resources.Carpeta & My.Resources.DosPuntosEspacio
        If Not String.IsNullOrEmpty(txtIdCarpeta.Text) Then
            Me.Text &= txtIdCarpeta.Text & My.Resources.Guion & txtNombreCarpeta.Text
        End If
        SValide()
    End Sub

    Protected Overrides Sub SRegistre() Implements IPanoramaIU.sRegistre
        With MobjObjetoForma
            .objIdCarpetaShr.objValorPro = txtIdCarpeta.Text
            .objNombreStr.objValorPro = txtNombreCarpeta.Text
            .objEstaActivaBln.objValorPro = chkActiva.Checked
        End With
    End Sub

    Protected Overrides Sub SValide() Implements IPanoramaIU.sValide
        With MobjObjetoForma
            StcValidValido(enuValidEntrada.enuNombre) = .objNombreStr.blnEsValido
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
        chkActiva.Checked = True
        Return MyBase.fblnCrear()
    End Function

    Protected Overrides Sub SCancele()
        If henuOperacionEnForma <> enuOpeEnFor.enuConsultando Then
            With MobjObjetoForma
                If .enuEstadoActualizacion <> enuEstadoObjetoDef.enuConsultando Then
                    If fblnEstanTodosBien() AndAlso .blnTengoCambios Then
                        Dim lstrMensaje As String = "Los datos de la Carpeta han cambiado!" & vbCrLf &
                                "Desea guardar los cambios?"
                        If MsgBox(lstrMensaje, vbYesNo, "Aceptar Cambios") = vbYes Then
                            If .enuEstadoActualizacion = enuEstadoObjetoDef.enuCreando Then
                                MobjObjetoForma.objPadre.sAdicioneCarpeta(MobjObjetoForma)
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
                    ClsAdministrador.SAdicioneCarpeta(MobjObjetoForma)
                Else
                    MobjObjetoForma.sActualice(True)
                End If
            End If
            sFinaliceOperacion()
            eCerrarClick(Me, Nothing)
        End If
    End Sub
#End Region
#Region "Procedimientos Propios"

#End Region
#Region "Captura Eventos Controles"
    Private Sub ELoad(sender As Object, e As System.EventArgs) Handles Me.Load
        SLoad()
    End Sub

    Private Sub Ectl_Validating(ByVal sender As Object, e As System.ComponentModel.CancelEventArgs) Handles _
                txtIdCarpeta.Validating, txtNombreCarpeta.Validating,
                chkActiva.Validating
        Try
            With MobjObjetoForma
                Select Case True
                    Case sender.Equals(txtIdCarpeta)
                        .ObjIdCarpetaShr.ObjValorPro = txtIdCarpeta.Text
                    Case sender.Equals(txtNombreCarpeta)
                        .ObjNombreStr.ObjValorPro = txtNombreCarpeta.Text
                    Case sender.Equals(chkActiva)
                        .ObjEstaActivaBln.ObjValorPro = chkActiva.Checked
                End Select
            End With
            SMuestreDatos()
        Catch ex As PanLException
            ClsPanorama.SProceseExcepcion(ex, ex.NumeroErr)
        Catch ex As PanDatException
            ClsPanorama.SProceseExcepcion(ex, ex.NumeroErr)
        Catch ex As Exception
            ClsPanorama.SProceseExcepcion(ex)
            Throw
        End Try
        SProceseMensaje()
        If GobjMensaje.BlnHayMensaje Then
            If Not BlnSinConexion Then
                If HenuOperacionEnForma = EnuOpeEnFor.enuConsultando Then
                    SRefresqueFrm()
                End If
            End If
        End If
    End Sub

    Private Sub Txt_Focus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtIdCarpeta.GotFocus,
            txtNombreCarpeta.GotFocus
        sender.SelectAll()
    End Sub

    Private Sub Txt_LostFocus(sender As Object, e As EventArgs)
        If FblnEstanTodosBien() Then
            bttAceptar.Focus()
        End If
    End Sub

    Private Sub Chk_CheckedChanged() Handles chkActiva.CheckedChanged
        MobjObjetoForma.ObjEstaActivaBln.ObjValorPro = chkActiva.Checked
    End Sub

    Private Sub Efrm_Unload() Handles HfrmBusqueda.FormClosed
        If GblnOK Then
            txtIdCarpeta.Text = HfrmBusqueda.StrResultadoBusqueda
            Ectl_Validating(txtIdCarpeta, Nothing)
        End If
        HfrmBusqueda = Nothing
    End Sub
#End Region
End Class