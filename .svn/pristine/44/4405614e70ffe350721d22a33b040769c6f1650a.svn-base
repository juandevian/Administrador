Imports OPT.OrionP.PanL.clsAdministrador
Public Class FrmPerfiles
#Region "Definiciones"
    ' Herencia e interfaz
    Inherits OPT.OrionP.PanIU.FrmFormInterface
    Implements IPanoramaIU
    'Enumeradores
    Private Enum EnuValidEntrada As Integer
        enuPermisos = 0
        enuNombrePer
    End Enum

    Private Enum EnuTipoChequeo As Integer
        None
        enuTotal
        enuMedio
        enuNada
    End Enum

    ' Variables
    Private MobjAplicacion As Aplicacion.clsAplicacion = Nothing
    ' 
    Private ReadOnly MobjObjetoForma As ClsPerfil = Nothing
    Private MblnMostrandoPermisos As Boolean = False
    Private MblnChequiandoHijos As Boolean = False
    Private mblnCargandoFrm As Boolean = False
    Private MtrnRaiz As TreeNode = Nothing
    Private MtrnNodoInicial As TreeNode = Nothing
    Private ReadOnly MclrColorMedio As Color = Color.Pink
    '
#End Region
#Region "Constructores"
    Public Sub New(ByVal aobjPerfil As clsPerfil)
        InitializeComponent()
        henuIdFormulario = enuIdFormularios.enuPerfiles
        MobjObjetoForma = aobjPerfil
        sAdicioneCtlRestringido(trvPermisos)
    End Sub
#End Region
#Region "Implementa interfaz Panorama"
    Protected Overrides Sub SLoad() Implements IPanoramaIU.SLoad
        mblnCargandoFrm = True
        SCargueForma(EnuEstForDesGrabar.enuPermanezca,
                EnuBBHABotBHAdicionales.None, 2,
                Nothing, txtNombrePerfil)
        SCargueMenuForma()
        mblnCargandoFrm = False
        SMuestreDatos()
    End Sub

    Protected Overrides Sub SInicialiceObjeto() Implements IPanoramaIU.sInicialiceObjeto
        objObjetoFrm = MobjObjetoForma
        mobjAplicacion = MobjObjetoForma.objPadre
    End Sub

    Protected Overrides Sub SInicialiceControles() Implements IPanoramaIU.SInicialiceControles
        MyBase.SInicialiceControles()
        trvPermisos.CheckBoxes = True
        StcValidaControl(enuValidEntrada.enuPermisos) = lblPermisos
        StcValidaControl(enuValidEntrada.enuNombrePer) = lblNombrePerfil
        '
        bttAceptar.TabIndex = 10
        bttCancelar.TabIndex = 11
    End Sub

    Protected Overrides Sub SVacie() Implements IPanoramaIU.sVacie
        trvPermisos.Nodes.Clear()
    End Sub

    Protected Overrides Sub SMuestreDatos() Implements IPanoramaIU.SMuestreDatos
        txtAplicacion.Text = MobjObjetoForma.ObjIdAppPerfilShr.ToString
        txtIdPerfil.Text = MobjObjetoForma.ObjIdPerfilShr.ToString
        txtNombrePerfil.Text = MobjObjetoForma.ObjNombrePerfilStr.ToString
        If HenuOperacionEnForma = EnuOpeEnFor.enuConsultando AndAlso Not mblnCargandoFrm Then
            SGenereArbol()
            MblnMostrandoPermisos = True
            SMuestrePermisos(MtrnRaiz)
            MblnMostrandoPermisos = False
        End If
        Me.Text = My.Resources.Perfil
        If Not String.IsNullOrEmpty(txtNombrePerfil.Text) Then
            Me.Text &= My.Resources.DosPuntosEspacio & txtIdPerfil.Text & My.Resources.Espacio & txtNombrePerfil.Text
        End If
        SValide()
    End Sub

    Protected Overrides Sub SValide() Implements IPanoramaIU.sValide
        With MobjObjetoForma
            If henuOperacionEnForma <> enuOpeEnFor.enuCreando Then
                StcValidValido(enuValidEntrada.enuPermisos) = Not _
                            (IsNothing(MobjObjetoForma.colPermisosAcciones(True)))
            Else
                StcValidValido(enuValidEntrada.enuPermisos) = True
            End If
            StcValidValido(enuValidEntrada.enuNombrePer) = .objNombrePerfilStr.blnEsValido
        End With
        sHabiliteBotones()
        fblnEstanTodosBien()
    End Sub

    Protected Overrides Sub SRegistre() Implements IPanoramaIU.SRegistre
        MblnMostrandoPermisos = True
        SActualicePermisos(MtrnRaiz)
        MblnMostrandoPermisos = False
        MobjObjetoForma.ObjNombrePerfilStr.ObjValorPro = txtNombrePerfil.Text
        ObjObjetoFrm = MobjObjetoForma
    End Sub
#End Region
#Region "Procedimientos invalidantes"
    Protected Overrides Sub SFinaliceOperacion()
        MyBase.SFinaliceOperacion()
        SGenereArbol()
        MblnMostrandoPermisos = True
        SMuestrePermisos(MtrnRaiz)
        MblnMostrandoPermisos = False
    End Sub
#End Region
#Region "Manejo Menú"
    Private Sub SCargueMenuForma()
        Me.tsmiAcciones.DropDownItems.Remove(tsmiCerrar)
        Me.tsmiAcciones.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() _
                {Me.tssSeparador21, Me.tsmiExpandirTodo, Me.tsmiExpandirRama, Me.tsmiContraerTodo,
                Me.tsmiContraerRama, Me.tssSeparador22, Me.tsmiCerrar})
    End Sub
#End Region
#Region "Captura eventos Menues"
    ' Expandir contraer arbol
    Private Sub TsmiTrvClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles _
            tsmiExpandirRama.Click, tsmiContraerRama.Click, tsmiExpandirTodo.Click, tsmiExpandirRamaC.Click,
            tsmiContraerRamaC.Click, tsmiExpandirTodoC.Click, tsmiContraerTodo.Click,
            tsmiContraerTodoC.Click
        Select Case True
            Case sender.Equals(tsmiExpandirRama) OrElse sender.Equals(tsmiExpandirRamaC)
                trvPermisos.SelectedNode.Expand()
            Case sender.Equals(tsmiContraerRama) OrElse sender.Equals(tsmiContraerRamaC)
                trvPermisos.SelectedNode.Collapse()
            Case sender.Equals(tsmiExpandirTodo) OrElse sender.Equals(tsmiExpandirTodoC)
                trvPermisos.ExpandAll()
            Case sender.Equals(tsmiContraerTodo) OrElse sender.Equals(tsmiContraerTodoC)
                trvPermisos.SelectedNode = mtrnRaiz
                trvPermisos.SelectedNode.Collapse()
        End Select
    End Sub
#End Region
#Region "Procedimientos invalidantes"
    Protected Overrides Function FblnModificar() As Boolean
        Dim lblnModificar = MyBase.fblnModificar()
        If lblnModificar Then
            txtNombrePerfil.Enabled = Not (henuOperacionEnForma = enuOpeEnFor.enuModificando)
        End If
        Return lblnModificar
    End Function

    Protected Overrides Sub SCancele()
        If henuOperacionEnForma <> enuOpeEnFor.enuConsultando Then
            With MobjObjetoForma
                If .enuEstadoActualizacion <> enuEstadoObjetoDef.enuConsultando Then
                    If fblnEstanTodosBien() AndAlso .blnTengoCambios Then
                        Dim lstrMensaje As String = "Los datos del Perfil han cambiado!" & vbCrLf &
                                "Desea guardar los cambios?"
                        If MsgBox(lstrMensaje, vbYesNo, "Aceptar Cambios") = vbYes Then
                            If .enuEstadoActualizacion = enuEstadoObjetoDef.enuCreando Then
                                mobjAplicacion.sAdicionePerfil(MobjObjetoForma)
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
#End Region
#Region "Procedimientos Propios"
    Private Sub SGenereArbol()
        Dim lbytCanNiveles As Byte = MobjObjetoForma.BytCantidadNivelesPermisos
        Dim ltrnNivel(lbytCanNiveles) As TreeNode
        Dim lstrNombreRaiz As String = MobjAplicacion.ObjDefApp.StrNombreCompleto
        Dim lstrIdPerfil = MobjObjetoForma.ObjIdPerfilShr.ToString
        Dim lstrKey = lstrIdPerfil & "0"
        Dim lcolPermAcc = MobjObjetoForma.ColPermisosAcciones(True)
        If Not IsNothing(lcolPermAcc) Then
            Dim lentNivel As Integer, lstrNombreAcc As String
            With trvPermisos
                .Nodes.Clear()
                .Nodes.Add(lstrKey, lstrNombreRaiz)
                MtrnRaiz = .Nodes(lstrKey)
                MtrnRaiz.Tag = lstrKey
                For Each lobjPerAcc As ClsPermisoAccion In lcolPermAcc
                    lstrNombreAcc = lobjPerAcc.ObjNombreAccionPermisoAccionStr.ObjValorPro
                    lstrKey = lstrIdPerfil & lobjPerAcc.ObjOrdinalPermisoAccionShr.ToString
                    lentNivel = lobjPerAcc.ObjNivelPermisoAccionByt.ObjValorNuevo
                    If lentNivel = 1 Then
                        MtrnRaiz.Nodes.Add(lstrKey, lstrNombreAcc)
                        ltrnNivel(lentNivel) = MtrnRaiz.Nodes(lstrKey)
                    Else
                        ltrnNivel(lentNivel - 1).Nodes.Add(lstrKey, lstrNombreAcc)
                        ltrnNivel(lentNivel) = ltrnNivel(lentNivel - 1).Nodes(lstrKey)
                    End If
                    ltrnNivel(lentNivel).Tag = lstrKey
                Next
            End With
        End If
    End Sub

    Private Sub SMuestrePermisos(atrnNodoInicio As TreeNode)
        Dim lcolPerAcci = MobjObjetoForma.ColPermisosAcciones(True)
        If Not IsNothing(lcolPerAcci) Then
            Dim lobjPerAcc As ClsPermisoAccion
            For Each ltrnNodo As TreeNode In atrnNodoInicio.Nodes
                lobjPerAcc = lcolPerAcci(ltrnNodo.Tag)
                ltrnNodo.Checked = lobjPerAcc.ObjAccionPermitidaBln.ObjValorPro
                SCambieCheckNodosHijos(ltrnNodo)
                If ltrnNodo.Nodes.Count > 0 Then
                    SMuestrePermisos(ltrnNodo)
                End If
            Next
        End If
        MtrnRaiz.Expand()
    End Sub

    Private Sub SActualicePermisos(ByVal atrnNodo As TreeNode)
        If Not IsNothing(atrnNodo) AndAlso Not MblnMostrandoPermisos Then
            For Each ltrnNodo As TreeNode In atrnNodo.Nodes
                MobjObjetoForma.SAsignePermiso(ltrnNodo.Tag, ltrnNodo.Checked)
                If ltrnNodo.Nodes.Count > 0 Then
                    SActualicePermisos(ltrnNodo)
                End If
            Next
        End If
    End Sub

    Private Sub SCambieCheckNodosHijos(ByVal atrnNodo As TreeNode)
        If Not mblnChequiandoHijos Then
            mtrnNodoInicial = atrnNodo
            mblnChequiandoHijos = True
        End If
        If atrnNodo.Nodes.Count > 0 Then
            atrnNodo.BackColor = trvPermisos.BackColor
        End If
        For Each ltrnNodo As TreeNode In atrnNodo.Nodes
            ltrnNodo.Checked = atrnNodo.Checked
            If ltrnNodo.Nodes.Count > 0 Then
                sCambieCheckNodosHijos(ltrnNodo)
            End If
        Next
        mblnChequiandoHijos = Not (atrnNodo.Equals(mtrnNodoInicial))
        If Not mblnChequiandoHijos Then
            If atrnNodo.Level > 0 Then
                SChequieNodoPadre(atrnNodo)
            End If
        End If
    End Sub

    Private Sub SChequieNodoPadre(ByVal atrnNodo As TreeNode)
        Dim lclrColoNodo As Color = Nothing
        Dim ltrnNodoPadre As TreeNode = atrnNodo.Parent
        Dim lenuTipoChequeoNodo As EnuTipoChequeo
        Dim lenuTipoChequeoNodoPadre As enuTipoChequeo = enuTipoChequeo.None
        If Not IsNothing(atrnNodo.Parent) Then
            For Each ltrnNodo As TreeNode In ltrnNodoPadre.Nodes
                lenuTipoChequeoNodo = fenuTipoChequeoNodo(ltrnNodo)
                If lenuTipoChequeoNodo = enuTipoChequeo.enuMedio Then
                    lenuTipoChequeoNodoPadre = lenuTipoChequeoNodo
                    Exit For
                End If
                Select Case lenuTipoChequeoNodoPadre
                    Case enuTipoChequeo.None
                        lenuTipoChequeoNodoPadre = lenuTipoChequeoNodo
                        If lenuTipoChequeoNodoPadre = enuTipoChequeo.enuMedio Then
                            Exit For
                        End If
                    Case enuTipoChequeo.enuMedio
                        lenuTipoChequeoNodoPadre = enuTipoChequeo.enuMedio
                        Exit For
                    Case enuTipoChequeo.enuNada
                        If lenuTipoChequeoNodo = enuTipoChequeo.enuTotal Then
                            lenuTipoChequeoNodoPadre = enuTipoChequeo.enuMedio
                            Exit For
                        End If
                    Case enuTipoChequeo.enuTotal
                        If lenuTipoChequeoNodo = enuTipoChequeo.enuNada Then
                            lenuTipoChequeoNodoPadre = enuTipoChequeo.enuMedio
                            Exit For
                        End If
                End Select
            Next
            Select Case lenuTipoChequeoNodoPadre
                Case enuTipoChequeo.enuTotal
                    lclrColoNodo = trvPermisos.BackColor
                    ltrnNodoPadre.Checked = True
                Case enuTipoChequeo.enuMedio
                    lclrColoNodo = mclrColorMedio
                    ltrnNodoPadre.Checked = True
                Case enuTipoChequeo.enuNada
                    lclrColoNodo = trvPermisos.BackColor
                    ltrnNodoPadre.Checked = False
            End Select
            ltrnNodoPadre.BackColor = lclrColoNodo
            If ltrnNodoPadre.Level > 0 Then
                sChequieNodoPadre(ltrnNodoPadre)
            End If
        End If
    End Sub

    Private Function FenuTipoChequeoNodo(ByVal atrnNodo As TreeNode) As EnuTipoChequeo
        Dim lenuTipoChequeo As EnuTipoChequeo
        If atrnNodo.BackColor <> mclrColorMedio Then
            If atrnNodo.Checked Then
                lenuTipoChequeo = enuTipoChequeo.enuTotal
            Else
                lenuTipoChequeo = enuTipoChequeo.enuNada
            End If
        Else
            lenuTipoChequeo = enuTipoChequeo.enuMedio
        End If
        Return lenuTipoChequeo
    End Function
#End Region
#Region "Captura Eventos Controles"
    Private Sub ELoad(sender As Object, e As System.EventArgs) Handles Me.Load
        SLoad()
    End Sub

    Private Sub Ectl_Validating(ByVal sender As Object, e As System.ComponentModel.CancelEventArgs) Handles _
                txtNombrePerfil.Validating, trvPermisos.Validating
        If Not bttCancelar.Focused Then
            Try
                With MobjObjetoForma
                    If sender.Equals(txtNombrePerfil) Then
                        .ObjNombrePerfilStr.ObjValorPro = txtNombrePerfil.Text
                    End If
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
                        MobjObjetoForma.SRefresqueObj()
                        SRefresqueFrm()
                    End If
                End If
            End If
        End If
    End Sub

    Private Sub Trv_AfterCheck(sender As Object, e As TreeViewEventArgs) Handles _
            trvPermisos.AfterCheck
        If HenuOperacionEnForma = EnuOpeEnFor.enuModificando Then
            If Not MblnMostrandoPermisos Then
                If e.Action <> TreeViewAction.Unknown Then
                    SCambieCheckNodosHijos(e.Node)
                End If
                SActualicePermisos(e.Node)
            End If
        End If
    End Sub

    Private Sub Trv_BeforeCheck(sender As Object, e As TreeViewCancelEventArgs) Handles _
            trvPermisos.BeforeCheck
        If HenuOperacionEnForma = EnuOpeEnFor.enuConsultando Then
            If Not MblnMostrandoPermisos Then
                e.Cancel = True
            End If
        End If
    End Sub
#End Region
End Class