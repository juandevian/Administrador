Public Class FrmCuentasContabilidad
#Region "Definiciones"
    ' Herencia e interfaz
    Inherits OPT.OrionP.PanIU.FrmFormInterface
    Implements IPanoramaIU
    ' Enumeradores
    Private Enum EnuValidEntrada As Integer
        enuIdCuenta = 0
        enuNombre
    End Enum
    ' Variables
    Private MobjObjetoForma As ClsCuentaContabilidad = Nothing
    Private ReadOnly MobjCarpeta As ClsCarpeta = Nothing
    Private McolCuentasCont As Collection = Nothing
    Private MintSelectedRow As Integer = 0
    Private MblnLlenandoDataGrid As Boolean = False
    Private MblnRefrescandoDataGrid As Boolean = False
#End Region
#Region "Constructores"
    Friend Sub New(ByVal aobjCarpeta As ClsCarpeta)
        InitializeComponent()
        HenuIdFormulario = EnuIdFormularios.enuCuentasContabilidad
        SAdicioneCtlRestringido(dgvCuentasCont)
        MobjCarpeta = aobjCarpeta
    End Sub
#End Region
#Region "Implementa interfaz Panorama"
    Protected Overrides Sub SLoad() Implements IPanoramaIU.SLoad
        Dim lcolCamposLlave As New Collection From {
            txtIdCuenta
        }
        SCargueForma(EnuEstForDesGrabar.enuPermanezca,
                EnuBBHABotBHAdicionales.enuBBHABuscar, 2,
                lcolCamposLlave, txtNombreCta)
        tsbBuscar.Enabled = True
    End Sub

    Protected Overrides Sub SInicialiceObjeto() Implements IPanoramaIU.SInicialiceObjeto
        If IsNothing(ObjObjetoFrm) Then
            McolCuentasCont = MobjCarpeta.ColCuentasContabilidad
            If Not IsNothing(McolCuentasCont) AndAlso McolCuentasCont.Count > 0 Then
                MobjObjetoForma = McolCuentasCont(1)
            Else
                Dim lobjValorLlave As Object() = {0, 0}
                MobjObjetoForma = New ClsCuentaContabilidad(MobjCarpeta, EnuModoInstanciaObjDef.enuUnico)
                MobjObjetoForma.SAbra(lobjValorLlave)
            End If
            ObjObjetoFrm = MobjObjetoForma
        End If
    End Sub

    Protected Overrides Sub SInicialiceControles() Implements IPanoramaIU.SInicialiceControles
        MyBase.SInicialiceControles()
        StcValidaControl(EnuValidEntrada.enuIdCuenta) = lblIdCuenta
        StcValidaControl(EnuValidEntrada.enuNombre) = lblNombre
        '
        SConfigureDataGrid()
        If Not IsNothing(ObjObjetoFrm) Then
            SPuebleGridCuentas()
        End If
        '
        bttAceptar.TabIndex = 8
        bttCancelar.TabIndex = 9
        lblMensajes.TabIndex = 10
    End Sub

    Protected Overrides Sub SMuestreDatos() Implements IPanoramaIU.SMuestreDatos
        If Not IsNothing(MobjObjetoForma) Then
            For Each lobjPropiedad As ClsCBPropiedad In MobjObjetoForma.ColPropiedades
                Select Case lobjPropiedad.StrNombre
                    Case "IdCarpeta"
                        txtCarpeta.Text = lobjPropiedad.ObjValorPro & " - " &
                                MobjCarpeta.ObjNombreStr.ObjValorPro
                    Case "IdCuentaCont"
                        txtIdCuenta.Text = lobjPropiedad.ObjValorPro
                    Case "Nombre"
                        txtNombreCta.Text = lobjPropiedad.ObjValorPro
                End Select
            Next
        End If
        Me.Text = My.Resources.CtaContabilidad
        If Not String.IsNullOrEmpty(txtCarpeta.Text) Then
            Me.Text &= txtNombreCta.Text
        End If
        SValide()
    End Sub

    Protected Overrides Sub SRegistre() Implements IPanoramaIU.SRegistre
        With MobjObjetoForma
            .ObjIdCuentaContStr.ObjValorPro = txtIdCuenta.Text
            .ObjNombreCuentaStr.ObjValorPro = txtNombreCta.Text
        End With
    End Sub

    Protected Overrides Sub SValide() Implements IPanoramaIU.SValide
        If Not IsNothing(MobjObjetoForma) Then
            With MobjObjetoForma
                StcValidValido(EnuValidEntrada.enuIdCuenta) = .ObjIdCuentaContStr.BlnEsValido
                StcValidValido(EnuValidEntrada.enuNombre) = .ObjNombreCuentaStr.BlnEsValido
            End With
            If HenuOperacionEnForma = EnuOpeEnFor.enuConsultando Then
                tsbBuscar.Enabled = True
            End If
            SHabiliteBotones()
            FblnEstanTodosBien()
        End If
    End Sub

    Protected Overrides Sub SVacie() Implements IPanoramaIU.SVacie
        '
    End Sub
#End Region
#Region "Procedimientos invalidantes"
    Protected Overrides Function FblnCrear() As Boolean
        Dim lblnNoHayError = False
        Try
            dgvCuentasCont.Rows(MintSelectedRow).Selected = False
            dgvCuentasCont.Rows(dgvCuentasCont.Rows.Count - 1).Selected = True
            MintSelectedRow = dgvCuentasCont.Rows.Count - 1
            txtIdCuenta.Text = String.Empty
            MobjObjetoForma = MobjCarpeta.ObjNuevaCuentaContabilidad
            ObjObjetoFrm = MobjObjetoForma
            HenuOperacionEnForma = EnuOpeEnFor.enuCreando
            SMuestreDatos()
            SVacie()
            SRegistre()
            SValide()
            SFrmAdicione()
            dgvCuentasCont.Enabled = False
            lblnNoHayError = True
        Catch ex As PanLException
            ClsPanorama.SProceseExcepcion(ex, ex.NumeroErr)
        Catch ex As PanDatException
            ClsPanorama.SProceseExcepcion(ex, ex.NumeroErr)
        Catch ex As Exception
            ClsPanorama.SProceseExcepcion(ex)
            Throw
        End Try
        Return lblnNoHayError
    End Function

    Protected Overrides Function FblnDefinioBusqueda() As Boolean
        Dim lblnDefBus = (HenuOperacionEnForma = EnuOpeEnFor.enuConsultando)
        If lblnDefBus Then
            With MobjObjetoForma
                Dim lstrCamposMostrar() As String = {ClsIdCuentaContStr.SstrNombreCampoBd,
                        ClsNombreCuentaStr.SstrNombreCampoBd}
                Dim lstrCampoBusqueda As String = ClsNombreCuentaStr.SstrNombreCampoBd
                Dim lstrCampoRetornar As String = ClsIdCuentaContStr.SstrNombreCampoBd
                Dim lstrTabla As String = ClsCuentaContabilidad.SstrNombreTabla
                HfrmBusqueda.SDefinaBusqueda("Cuenta Contabilidad", lstrTabla, lstrCamposMostrar, lstrCampoBusqueda,
                        lstrCampoRetornar, "")
            End With
        End If
        Return lblnDefBus
    End Function

    Protected Overrides Sub SGuarde()
        SRegistre()
        SValide()
        If FblnEstanTodosBien() Then
            If ObjObjetoFrm.BlnTengoCambios Then
                If HenuOperacionEnForma = EnuOpeEnFor.enuCreando Then
                    MobjCarpeta.SAdicioneCuentaContabilidad(MobjObjetoForma)
                Else
                    MobjObjetoForma.SActualice(True)
                End If
            End If
            SFinaliceOperacion()
            SPuebleGridCuentas()
            txtIdCuenta.Enabled = True
            dgvCuentasCont.Enabled = True
        End If
    End Sub

    Protected Overrides Sub SSeleccioneBotones()
        MyBase.SSeleccioneBotones()
        If Not HenuBotones And EnuBBHBotBarHer.enuBBHNuevo Then
            HenuBotones += EnuBBHBotBarHer.enuBBHNuevo
        End If
        If Not HenuBotones And EnuBBHBotBarHer.enuBBHModificar Then
            HenuBotones += EnuBBHBotBarHer.enuBBHModificar
        End If
        If Not HenuBotones And EnuBBHBotBarHer.enuBBHSuprimir Then
            HenuBotones += EnuBBHBotBarHer.enuBBHSuprimir
        End If
    End Sub

    Protected Overrides Sub SCargueBotones()
        MyBase.SCargueBotones()
        Me.tsmiImportar.Text = My.Resources.ImpoCtasContMnu
        Me.tsmiAcciones.DropDownItems.Insert(5, tsmiImportar)
    End Sub

    Protected Overrides Sub SSuprimir()
        If ObjObjetoFrm.FblnEsEliminable Then
            If MsgBox("Esta seguro de suprimir la presente " & ObjObjetoFrm.StrNombreClase & "?",
                          MsgBoxStyle.Question + MsgBoxStyle.YesNo, "Eliminación") = MsgBoxResult.Yes Then
                ClsCarpeta.SSuprimaCuentaContabilidad(MobjObjetoForma)
                SRefresqueFrm()
            End If
        Else
            Dim lstrMensaje As String = "El Objeto " & ObjObjetoFrm.StrNombreClase & " no es eliminable!"
            GobjMensaje.SRegistreMensaje(lstrMensaje,
                    EnuSeveridadMen.enuInformacion)
        End If
        SProceseMensaje()
    End Sub

    Protected Overrides Sub SRefresqueFrm()
        Me.Cursor = Cursors.WaitCursor
        McolCuentasCont = MobjCarpeta.ColCuentasContabilidad(True)
        HenuOperacionEnForma = EnuOpeEnFor.enuConsultando
        If McolCuentasCont.Count = 0 Then
            Dim lobjValorLlave As Object() = {0, 0}
            MobjObjetoForma = New ClsCuentaContabilidad(MobjCarpeta, EnuModoInstanciaObjDef.enuUnico)
            MobjObjetoForma.SAbra(lobjValorLlave)
            ObjObjetoFrm = MobjObjetoForma
        End If
        SVacie()
        SPuebleGridCuentas()
        Me.Cursor = Cursors.Default
    End Sub
#End Region
#Region "Captura eventos Menues"
    Private Sub TsmiClick(ByVal sender As Object, ByVal e As EventArgs) Handles tsmiImportar.Click
        Select Case True
            Case sender.Equals(tsmiImportar)
                SImporteCuentasCont()
        End Select
    End Sub
#End Region
#Region "Captura Eventos Controles"
    Private Sub ELoad(sender As Object, e As System.EventArgs) Handles Me.Load
        SLoad()
    End Sub

    Private Sub Ectl_Validating(ByVal sender As Object, e As System.ComponentModel.CancelEventArgs) _
            Handles txtIdCuenta.Validating, txtNombreCta.Validating
        Try
            With MobjObjetoForma
                Select Case True
                    Case sender.Equals(txtIdCuenta)
                        If HenuOperacionEnForma = EnuOpeEnFor.enuCreando Then
                            If Not bttCancelar.Focused Then
                                .ObjIdCuentaContStr.ObjValorPro = txtIdCuenta.Text
                            End If
                        Else
                            MobjObjetoForma = MobjCarpeta.FobjCuentaContabilidad(txtIdCuenta.Text)
                            ObjObjetoFrm = MobjObjetoForma
                        End If
                    Case sender.Equals(txtNombreCta)
                        .ObjNombreCuentaStr.ObjValorPro = txtNombreCta.Text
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
                    MblnRefrescandoDataGrid = True
                    SRefresqueFrm()
                    MblnRefrescandoDataGrid = False
                End If
            End If
        End If
    End Sub

    Private Sub Etxt_Focus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtIdCuenta.GotFocus,
        txtNombreCta.GotFocus
        sender.SelectAll()
    End Sub

    Private Sub Etxt_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles _
            txtIdCuenta.LostFocus
        Dim ldgvrCelda As DataGridViewCell
        Dim lbytIndice As Byte
        Select Case True
            Case sender.Equals(txtIdCuenta)
                If Not bttCancelar.Focused Then
                    If Not IsNothing(MobjObjetoForma) AndAlso
                            MobjObjetoForma.ObjIdCuentaContStr.BlnEsValido AndAlso
                            HenuOperacionEnForma <> EnuOpeEnFor.enuCreando AndAlso
                            Not String.IsNullOrEmpty(txtIdCuenta.Text) Then
                        If dgvCuentasCont.Rows.Count > 0 Then
                            lbytIndice = FentIndiceFilaDataGrid(dgvCuentasCont.Rows, 0, txtIdCuenta.Text)
                            dgvCuentasCont.Rows(MintSelectedRow).Selected = False
                            dgvCuentasCont.Rows(lbytIndice).Selected = True
                            ldgvrCelda = dgvCuentasCont.SelectedCells(0)
                            dgvCuentasCont.CurrentCell = ldgvrCelda
                            MintSelectedRow = lbytIndice
                        End If
                    End If
                End If
        End Select
    End Sub

    Private Sub Edgv_CurrentCellChanged() Handles dgvCuentasCont.CurrentCellChanged
        Dim ldgvrFila As DataGridViewRow
        Dim lstrIdCuentaCont As String
        If dgvCuentasCont.SelectedRows.Count > 0 AndAlso (Not MblnLlenandoDataGrid) AndAlso
                (Not MblnRefrescandoDataGrid) Then
            ldgvrFila = dgvCuentasCont.SelectedRows(0)
            If CStr(ldgvrFila.Cells(0).Value) <> "<N>" Then
                lstrIdCuentaCont = ldgvrFila.Cells(0).Value
                MobjObjetoForma = McolCuentasCont(lstrIdCuentaCont)
                ObjObjetoFrm = MobjObjetoForma
            End If
            MintSelectedRow = ldgvrFila.Index
            SMuestreDatos()
        End If
    End Sub

    Private Sub Edgv_DoubleClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles _
            dgvCuentasCont.DoubleClick
        Dim ldgvrFila As DataGridViewRow
        If dgvCuentasCont.SelectedRows.Count > 0 AndAlso (Not MblnLlenandoDataGrid) Then
            ldgvrFila = dgvCuentasCont.SelectedRows(0)
            If CStr(ldgvrFila.Cells(0).Value) = "<N>" Then
                ECrearClick(Me, e)
            End If
        End If
    End Sub

    Private Sub Ectl_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) _
            Handles txtIdCuenta.KeyDown, dgvCuentasCont.KeyDown
        If HenuOperacionEnForma = EnuOpeEnFor.enuConsultando Then
            Select Case True
                Case sender.Equals(txtIdCuenta)
                    If e.KeyCode = Keys.Enter Then
                        SendKeys.Send("{TAB}")
                    ElseIf e.Modifiers = Keys.Control Then
                        If e.KeyCode = Keys.B Then
                            EBuscarClick(Me, Nothing)
                        End If
                    End If
                Case sender.Equals(dgvCuentasCont)
                    If e.KeyCode = Keys.B Then
                        EBuscarClick(Me, Nothing)
                    End If
            End Select
        End If
    End Sub

    Private Sub Efrm_Unload() Handles HfrmBusqueda.FormClosed
        If gblnOK Then
            txtIdCuenta.Text = HfrmBusqueda.StrResultadoBusqueda
            Ectl_Validating(txtIdCuenta, Nothing)
            Etxt_LostFocus(txtIdCuenta, Nothing)
        End If
        HfrmBusqueda = Nothing
    End Sub
#End Region
#Region "Procedimientos Propios"
    Private Sub SConfigureDataGrid()
        SConfigureDataGridView(dgvCuentasCont, 2, True, True)
    End Sub

    Private Sub SPuebleGridCuentas()
        MblnLlenandoDataGrid = True
        dgvCuentasCont.Enabled = True
        If dgvCuentasCont.Rows.Count > 0 Then
            dgvCuentasCont.Rows.Clear()
        End If
        If Not IsNothing(McolCuentasCont) AndAlso McolCuentasCont.Count > 0 Then
            For Each lobjCtaCont As ClsCuentaContabilidad In McolCuentasCont
                With lobjCtaCont
                    dgvCuentasCont.Rows.Add(.ObjIdCuentaContStr.ToString, .ObjNombreCuentaStr.ToString)
                End With
            Next
            dgvCuentasCont.Sort(dgvCuentasCont.Columns(0), System.ComponentModel.ListSortDirection.Ascending)
            For Each ldgvrFila As DataGridViewRow In dgvCuentasCont.SelectedRows
                ldgvrFila.Selected = False
            Next
        End If
        dgvCuentasCont.Rows(dgvCuentasCont.Rows.Count - 1).Cells(0).Value = "<N>"
        dgvCuentasCont.Rows(0).Selected = True
        MintSelectedRow = 0
        MblnLlenandoDataGrid = False
        Edgv_CurrentCellChanged()
    End Sub

    Private Sub SImporteCuentasCont()
        If HenuOperacionEnForma = EnuOpeEnFor.enuConsultando Then
            Using lfrmImportar As New FrmImportar(MobjObjetoForma)
                lfrmImportar.FrmPadre = Me
                lfrmImportar.ShowDialog()
            End Using
            Dim lstrMensaje = GobjMensaje.StrMensaje
            SRefresqueFrm()
            If Not String.IsNullOrEmpty(lstrMensaje) Then
                GobjMensaje.SRegistreMensaje(lstrMensaje, EnuSeveridadMen.enuInformacion)
            End If
            SProceseMensaje()
        End If
    End Sub
#End Region
End Class
