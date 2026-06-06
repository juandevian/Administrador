Imports System.IO
Public Class MDIAdministrador
#Region "Definiciones"
    ' Herencia e interfaz
    Inherits FrmFormInterface
    Implements IPanoramaIU
    ' Enumeradores
    Private Enum EnuTNTipoNodo As Integer
        enuTNNinguno
        enuTNAplicacion
        enuTNPerfil
        enuTNUsuarios
        enuTNUsuario
        enuTNCarpetas
        enuTNCarpeta
        enuTNCentroUtilidad
        enuTNHabilitar
    End Enum
    Private Enum EnuFColecionFormaDel As Integer
        enuFApps = 0
        enuFUsuarios
        enuFCarpetas
        enuFPerfiles
        enuFCentUtil
        enuFOrigenes
    End Enum
    Private Enum EnuFIdAccionForma As Integer
        enuFAplicacion = 1
        enuFPerfil
        enuFOrigen
        enuFUsuario
        enuFCarpeta
        enuFCentroutilidad
        enuFAgrupadorCos
        enuFDocumentoCont
        enuFCuentaCont
        enuFTablasAuxi
        enuFUbicaciones
        enuFTercero
    End Enum
    'Variables
    Dim WithEvents MfrmGeneral As FrmFormInterface = Nothing
    Dim WithEvents MfrmLogOn As FrmFormInterface = Nothing
    Dim WithEvents MfrmAsignarPerfiles As FrmAsignarPerfiles = Nothing
    Dim WithEvents MfrmAsignarCarpetas As FrmAsignarCarpetas = Nothing
    '
    Dim mtrnPanorama As TreeNode = Nothing
    Dim mtrnUsuarios As TreeNode = Nothing
    Dim mtrnCarpetas As TreeNode = Nothing
    Dim mtrnCarpeta As TreeNode = Nothing
    Dim mtrnAplicaciones As TreeNode = Nothing
    'Dim mtrnOrigenes As TreeNode = Nothing
    ' 
    Private MobjObjetoForma As ClsAdministrador = Nothing
    Private McolApps As Collection = Nothing
    Private MblnAppsMostradas As Boolean = False
    Private McolUsuarios As Collection = Nothing
    Private McolCarpetas As Collection = Nothing
    Private MblnCarpetaMostrada As Boolean = False
    Private McolPerfiles As Collection = Nothing
    Private MblnPerfilesAppMostrados = False
    Private McolCentrosUtilidad As Collection = Nothing
    Private MblnCenUtiCarpetaMostrados = False
    Private McolOrigenesInstancias As Collection = Nothing
    Private MblnLogOnRegistrado As Boolean = False
    '
    Private MobjApp As Aplicacion.ClsAplicacion = Nothing
    Private MobjPerfil As ClsPerfil = Nothing
    Private MobjUsuario As ClsUsuario = Nothing
    Private MobjCarpeta As ClsCarpeta = Nothing
    Private MobjCentroUtilidad As ClsCentroUtilidad = Nothing
#End Region
#Region "Constructores"
    Public Sub New()
        InitializeComponent()
        HenuIdFormulario = EnuIdFormularios.enuMdiAdministrador
        GstrNombreMdi = Me.Name
        SLeaArchivoAdminIni(True)
        SCargueMenuForma(True)
    End Sub
#End Region
#Region "Implementa interfaz Panorama"
    Protected Overrides Sub SLoad() Implements IPanoramaIU.SLoad
        Me.Visible = False
        MobjObjetoForma = GobjAdministrador
        SCargueForma(EnuEstForDesGrabar.enuPermanezca,
                            EnuBBHABotBHAdicionales.None, 0,
                            Nothing, trvAdmin)
        Me.lblMensajes.Height = 24
        SLogOn()
        If GblnOK Then
            SCargueMenuForma(False)
            If Not GobjMensaje.BlnHayMensajeErr Then
                SRegistreLogOn()
            End If
            If Not GobjMensaje.BlnHayMensajeErr Then
                SPuebleBarraEstado()
            End If
            If Not GobjMensaje.BlnHayMensajeErr Then
                SHabiliteMenues()
            End If
            If Not GobjMensaje.BlnHayMensajeErr Then
                trvAdmin.SelectedNode = mtrnPanorama
                trvAdmin.Focus()
            End If
            If Not GobjMensaje.BlnHayMensajeErr Then
                GobjPanDat.SControleProcesoObj(False)
                Me.Visible = True
            Else
                SProceseErrorLogOn()
                ESalirClick(Me, Nothing)
            End If
        Else
            If GobjMensaje.BlnHayMensaje Then
                SProceseErrorLogOn()
            End If
            ESalirClick(Me, Nothing)
        End If
    End Sub
    Protected Overrides Sub SInicialiceObjeto() Implements IPanoramaIU.SInicialiceObjeto
        ObjObjetoFrm = Nothing
    End Sub
    Protected Overrides Sub SInicialiceControles() Implements IPanoramaIU.SInicialiceControles
        MyBase.SInicialiceControles()
        trvAdmin.ImageList = imlPanorama
        SIniciliceNodos()
        '
        trvAdmin.Nodes.Add(mtrnPanorama)
        mtrnPanorama.Nodes.Add(mtrnAplicaciones)
        mtrnPanorama.Nodes.Add(mtrnUsuarios)
        mtrnPanorama.Nodes.Add(mtrnCarpetas)
    End Sub
    Protected Overrides Sub SMuestreDatos() Implements IPanoramaIU.SMuestreDatos
        '
    End Sub
    Protected Overrides Sub SRegistre() Implements IPanoramaIU.SRegistre
        '
    End Sub
    Protected Overrides Sub SValide() Implements IPanoramaIU.SValide
        '
    End Sub
    Protected Overrides Sub SVacie() Implements IPanoramaIU.SVacie
        '
    End Sub
#End Region
#Region "Procedimientos sobreescritos"
    Protected Overrides Sub SCambieTamanoImagenes(ByVal aintLado As Integer)
        Dim limgImagenesAdmin As Image()
        Dim i As UShort
        Dim lbytTmañoFuente As Byte = 0
        Dim lushCanIma As UShort = imlPanorama.Images.Count
        ReDim limgImagenesAdmin(imlPanorama.Images.Count)
        For i = 0 To lushCanIma - 1
            limgImagenesAdmin(i) = imlPanorama.Images(i)
        Next
        imlPanorama.Images.Clear()
        imlPanorama.ImageSize = New System.Drawing.Size(aintLado, aintLado)
        For i = 0 To lushCanIma - 1
            imlPanorama.Images.Add(limgImagenesAdmin(i))
        Next
        Select Case aintLado
            Case HCSHRICONOPEQUENO
                lbytTmañoFuente = 10
            Case HCSHRICONOMEDIANO
                lbytTmañoFuente = 12
            Case HCSHRICONOGRANDE
                lbytTmañoFuente = 14
        End Select
        trvAdmin.Font = New Font(trvAdmin.Font.Name, lbytTmañoFuente, trvAdmin.Font.Style)
        lsvAdmin.Font = New Font(lsvAdmin.Font.Name, lbytTmañoFuente, lsvAdmin.Font.Style)
        txtTrayectoria.Font = New Font(txtTrayectoria.Font.Name, lbytTmañoFuente, txtTrayectoria.Font.Style)
    End Sub
    Protected Overrides Sub SHabiliteMenues()
        MyBase.SHabiliteMenues()
        cmsAcciones.Enabled = tsmiAcciones.Enabled
        tsmiCrearPerfil.Enabled = GobjPanorama.ObjUsuarioActual.FblnTienePermiso(
                CType(EnuIdClasesPanDef.enuPerfil, Integer),
                CType(EnuIdAccionDef.enuCrear, Integer))
        tsmiCrearPerfilC.Enabled = tsmiCrearPerfil.Enabled
        '
        tsmiAbrirPerfil.Enabled = GobjPanorama.ObjUsuarioActual.FblnTienePermiso(
                CType(EnuIdClasesPanDef.enuPerfil, Integer),
                CType(EnuIdAccionDef.enuConsultar, Integer))
        tsmiAbrirPerfilC.Enabled = tsmiAbrirPerfil.Enabled
        tsmiSuprimirPerfil.Enabled = GobjPanorama.ObjUsuarioActual.FblnTienePermiso(
                CType(EnuIdClasesPanDef.enuPerfil, Integer),
                CType(EnuIdAccionDef.enuSuprimir, Integer))
        tsmiSuprimirPerfilC.Enabled = tsmiSuprimirPerfil.Enabled
        '
        cmsUsuario.Enabled = tsmiUsuario.Enabled
        tsmiAbrirUsuario.Enabled = GobjPanorama.ObjUsuarioActual.FblnTienePermiso(
                CType(EnuIdClasesPanDef.enuUsuario, Integer),
                CType(EnuIdAccionDef.enuConsultar, Integer))
        tsmiAbrirUsuarioC.Enabled = tsmiAbrirUsuario.Enabled
        tsmiCrearUsuario.Enabled = GobjPanorama.ObjUsuarioActual.FblnTienePermiso(
                CType(EnuIdClasesPanDef.enuUsuario, Integer),
                CType(EnuIdAccionDef.enuCrear, Integer))
        tsmiCrearUsuarioC.Enabled = tsmiCrearUsuario.Enabled
        tsmiSuprimirUsuario.Enabled = GobjPanorama.ObjUsuarioActual.FblnTienePermiso(
                CType(EnuIdClasesPanDef.enuUsuario, Integer),
                CType(EnuIdAccionDef.enuSuprimir, Integer))
        tsmiSuprimirUsuarioC.Enabled = tsmiSuprimirUsuario.Enabled
        tsmiAsignarPerfil.Enabled = GobjPanorama.ObjUsuarioActual.FblnTienePermiso(
                CType(EnuIdClasesPanDef.enuPerfilUsuario, Integer),
                CType(EnuIdAccionDef.enuCrear, Integer))
        tsmiAsignarPerfilC.Enabled = tsmiAsignarPerfil.Enabled
        tsmiAsignarCarpeta.Enabled = GobjPanorama.ObjUsuarioActual.FblnTienePermiso(
                CType(EnuIdClasesPanDef.enuCarpetaUsuario, Integer),
                CType(EnuIdAccionDef.enuCrear, Integer))
        tsmiAsignarCarpetaC.Enabled = tsmiAsignarCarpeta.Enabled
        '
        cmsCarpeta.Enabled = tsmiCarpeta.Enabled
        tsmiAbrirCarpeta.Enabled = GobjPanorama.ObjUsuarioActual.FblnTienePermiso(
                CType(EnuIdClasesPanDef.enuCarpeta, Integer),
                CType(EnuIdAccionDef.enuConsultar, Integer))
        tsmiAbrirCarpetaC.Enabled = tsmiAbrirCarpeta.Enabled
        tsmiCrearCarpeta.Enabled = GobjPanorama.ObjUsuarioActual.FblnTienePermiso(
                CType(EnuIdClasesPanDef.enuCarpeta, Integer),
                CType(EnuIdAccionDef.enuCrear, Integer))
        tsmiCrearCarpetaC.Enabled = tsmiCrearCarpeta.Enabled
        tsmiSuprimirCarpeta.Enabled = GobjPanorama.ObjUsuarioActual.FblnTienePermiso(
                CType(EnuIdClasesPanDef.enuCarpeta, Integer),
                CType(EnuIdAccionDef.enuSuprimir, Integer))
        tsmiSuprimirCarpetaC.Enabled = tsmiSuprimirCarpeta.Enabled
        tsmiAbrirCuentasCont.Enabled = GobjPanorama.ObjUsuarioActual.FblnTienePermiso(
                CType(EnuIdClasesPanDef.enuCuentaContabilidad, Integer),
                CType(EnuIdAccionDef.enuConsultar, Integer))
        tsmiAbrirCuentasContC.Enabled = tsmiAbrirCuentasCont.Enabled

        tsmiAbrirCentroUtilidad.Enabled = GobjPanorama.ObjUsuarioActual.FblnTienePermiso(
                CType(EnuIdClasesPanDef.enuCentroUtilidad, Integer),
                CType(EnuIdAccionDef.enuConsultar, Integer))
        tsmiAbrirCentroUtilidadC.Enabled = tsmiAbrirCentroUtilidad.Enabled
        tsmiCrearCentroUtilidad.Enabled = GobjPanorama.ObjUsuarioActual.FblnTienePermiso(
                CType(EnuIdClasesPanDef.enuCentroUtilidad, Integer),
                CType(EnuIdAccionDef.enuCrear, Integer))
        tsmiCrearCentroUtilidadC.Enabled = tsmiCrearCentroUtilidad.Enabled
        tsmiSuprimirCentroUtilidad.Enabled = GobjPanorama.ObjUsuarioActual.FblnTienePermiso(
                CType(EnuIdClasesPanDef.enuCentroUtilidad, Integer),
                CType(EnuIdAccionDef.enuSuprimir, Integer))
        tsmiSuprimirCentroUtilidadC.Enabled = tsmiSuprimirCentroUtilidad.Enabled
        tsmiAbrirDocumentosCont.Enabled = GobjPanorama.ObjUsuarioActual.FblnTienePermiso(
                CType(EnuIdClasesPanDef.enuDocumentoContabilidad, Integer),
                CType(EnuIdAccionDef.enuConsultar, Integer))
        tsmiAbrirDocumentosContC.Enabled = tsmiAbrirDocumentosCont.Enabled
    End Sub
    Protected Overrides Sub SRefresqueFrm()
        Me.Cursor = Cursors.WaitCursor
        mtrnPanorama = Nothing
        mtrnAplicaciones = Nothing
        mtrnUsuarios = Nothing
        mtrnCarpetas = Nothing
        mtrnCarpeta = Nothing
        SIniciliceNodos()
        trvAdmin.Nodes.Clear()
        trvAdmin.Nodes.Add(mtrnPanorama)
        trvAdmin.SelectedNode = mtrnPanorama
        trvAdmin.Focus()
        MobjObjetoForma.SRefresque()
        MblnAppsMostradas = False
        MblnCarpetaMostrada = False
        MblnCenUtiCarpetaMostrados = False
        MblnPerfilesAppMostrados = False
        BlnSinConexion = (GobjMensaje.EntNumeroError = 6)
        mtrnPanorama.Nodes.Add(mtrnAplicaciones)
        mtrnPanorama.Nodes.Add(mtrnUsuarios)
        mtrnPanorama.Nodes.Add(mtrnCarpetas)
        Me.Cursor = Cursors.Default
    End Sub
#End Region
#Region "Manejo Menú"
    Private Sub SCargueMenuForma(ByVal ablnInicio As Boolean)
        If ablnInicio Then
            Me.msPrincipal.Items.AddRange(New System.Windows.Forms.ToolStripItem() {tsmiAcciones,
                        tsmiTablasAuxiliares})
            tsmiTablasAuxiliares.DropDownItems.Remove(tsmiRegiDeLaAplicación)
            Me.tsmiAcciones.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() _
                        {Me.tsmiExpandirTodo, Me.tsmiExpandirRama, Me.tsmiContraerTodo, Me.tsmiContraerRama,
                         Me.tssSeparador21, Me.tsmiCambioContrasena, Me.tssSeparador20, Me.tsmiSalir})
        Else
            Me.tsmiTablasAuxiliares.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() _
                    {Me.tsmiUbicaciones, Me.tssSeparador2, Me.tsmiTerceros})
            If GstrIdUsuario = GCSTRUSUARIOU Then
                Me.tsmiTablasAuxiliares.DropDownItems.Insert(2, Me.tsmiDefApps)
            End If
        End If
    End Sub
    Private Sub SCargueMenues(ByVal aenuTipoNodo As EnuTNTipoNodo)
        Me.msPrincipal.Items.Clear()
        Select Case aenuTipoNodo
            Case EnuTNTipoNodo.enuTNNinguno
                Me.msPrincipal.Items.AddRange(New System.Windows.Forms.ToolStripItem() {tsmiAcciones,
                        tsmiTablasAuxiliares, tsmiHerramientas, tsmiAyuda})
            Case EnuTNTipoNodo.enuTNAplicacion
                Me.msPrincipal.Items.AddRange(New System.Windows.Forms.ToolStripItem() {tsmiAcciones,
                       tsmiAplicacion, tsmiTablasAuxiliares, tsmiHerramientas, tsmiAyuda})
            Case EnuTNTipoNodo.enuTNPerfil
                Me.msPrincipal.Items.AddRange(New System.Windows.Forms.ToolStripItem() {tsmiAcciones,
                        tsmiPerfil, tsmiTablasAuxiliares, tsmiHerramientas, tsmiAyuda})
            Case EnuTNTipoNodo.enuTNUsuarios
                Me.msPrincipal.Items.AddRange(New System.Windows.Forms.ToolStripItem() {tsmiAcciones,
                        tsmiUsuarios, tsmiTablasAuxiliares, tsmiHerramientas, tsmiAyuda})
            Case EnuTNTipoNodo.enuTNUsuario
                Me.msPrincipal.Items.AddRange(New System.Windows.Forms.ToolStripItem() {tsmiAcciones,
                        tsmiUsuario, tsmiTablasAuxiliares, tsmiHerramientas, tsmiAyuda})
            Case EnuTNTipoNodo.enuTNCarpetas
                Me.msPrincipal.Items.AddRange(New System.Windows.Forms.ToolStripItem() {tsmiAcciones,
                        tsmiCarpetas, tsmiTablasAuxiliares, tsmiHerramientas, tsmiAyuda})
            Case EnuTNTipoNodo.enuTNCarpeta
                Me.msPrincipal.Items.AddRange(New System.Windows.Forms.ToolStripItem() {tsmiAcciones,
                        tsmiCarpeta, tsmiTablasAuxiliares, tsmiHerramientas, tsmiAyuda})
            Case EnuTNTipoNodo.enuTNCentroUtilidad
                Me.msPrincipal.Items.AddRange(New System.Windows.Forms.ToolStripItem() {tsmiAcciones,
                        tsmiCentroUtilidad, tsmiTablasAuxiliares, tsmiHerramientas, tsmiAyuda})
            Case EnuTNTipoNodo.enuTNHabilitar
                Me.msPrincipal.Items.AddRange(New System.Windows.Forms.ToolStripItem() {tsmiAcciones,
                        tsmiTablasAuxiliares, tsmiHerramientas, tsmiAyuda})
        End Select
    End Sub
#End Region
#Region "Procedimientos Propios"
    Public Property BlnDebeCambiarContrasena As Boolean = True
    Private Sub SLogOn()
        Do While True
            MfrmLogOn = New FrmLogOn With {
                .FrmPadre = Me
            }
            MfrmLogOn.ShowDialog()
            If GblnOK Then
                If BlnDebeCambiarContrasena Then
                    SCambioConstrasena()
                    If Not GblnOK Then Exit Do
                Else
                    Exit Do
                End If
            Else
                Exit Do
            End If
        Loop
    End Sub
    Private Sub SCambioConstrasena()
        MfrmGeneral = New FrmCambioContrasena With {
            .ObjObjetoFrm = GobjPanorama.ObjUsuarioActual,
            .FrmPadre = Me
        }
        MfrmGeneral.ShowDialog()
    End Sub
    Private Sub SProceseErrorLogOn()
        Dim lstrMens = GobjMensaje.StrMensaje
        ObjObjetoFrm = Nothing
        lstrMens &= vbCrLf & " La Aplicación no puede ejecutarse!"
        GobjMensaje.SRegistreMensaje(lstrMens, EnuSeveridadMen.enuError)
        SProceseMensaje()
    End Sub
    Private Sub SRegistreLogOn()
        Dim lstrMens = String.Empty
        GobjPanorama.ObjAppActual.SRegistreLogOnOrigen(My.Computer.Name,
                EnuOrigenInstanciamientoDef.enuEstacionTrabajo, lstrMens)
        If GobjMensaje.BlnHayMensaje Then
            If GobjMensaje.EnuSeveridad = EnuSeveridadMen.enuInformacion Then
                MsgBox(GobjMensaje.StrMensaje, MsgBoxStyle.Information + vbOKOnly, "Información")
                GobjMensaje.SInicialiceMensaje()
                ESalirClick(Me, Nothing)
            ElseIf GobjMensaje.EnuSeveridad = EnuSeveridadMen.enuAdvertencia Then
                MsgBox(GobjMensaje.StrMensaje, MsgBoxStyle.Exclamation + vbOKOnly, "Advertencia")
                GobjMensaje.SInicialiceMensaje()
                MblnLogOnRegistrado = True
            End If
        Else
            MblnLogOnRegistrado = True
        End If
        If MblnLogOnRegistrado Then
            GstrOrigenActual = My.Computer.Name
        End If
        If Not String.IsNullOrEmpty(lstrMens) Then
            'SLevanteEveNoti(lstrMens, "", 0, EnuSeveridadNot.EnuAdvertencia)
            MsgBox(lstrMens, vbOKOnly, "Información")
        End If
    End Sub
    Private Sub SPuebleBarraEstado()
        tsslAppVer.Text = My.Application.Info.Title & My.Resources.Ver & My.Resources.DosPuntosEspacio &
                GstrVersionApp & Space(10)
        tsslEstacion.Text = My.Resources.Estacion & My.Computer.Name & Space(10)
        tsslFecha.Text = My.Resources.Fecha & Date.Today.ToShortDateString & Space(10)
        tsslUsuario.Text = My.Resources.Usuario & My.Resources.DosPuntosEspacio & GstrIdUsuario & Space(10)
    End Sub
    Private Shared Sub SEscribaArchivoIni()
        Dim lswArchivoIni As StreamWriter
        Dim lstrLinea As String = Nothing
        Dim lstrArchivoIni As String = GstrTrayDatPrg & "Panorama.ini"
        lswArchivoIni = ClsPanorama.FswStreamWriter(lstrArchivoIni)
        If GobjMensaje.BlnHayMensaje Then
            MsgBox(GobjMensaje.StrMensaje, vbOKOnly, "Error")
            Exit Sub
        End If
        Select Case GenuTamanoIcono
            Case EnuTamanoIconos.EnuGrande
                lstrLinea = "TamanoIcono=L"
            Case EnuTamanoIconos.enuMediano
                lstrLinea = "TamanoIcono=M"
            Case EnuTamanoIconos.enuPequeño
                lstrLinea = "TamanoIcono=S"
        End Select
        lswArchivoIni.WriteLine(lstrLinea)
        Select Case GenuTipoNomTer
            Case EnuTipoNomTercero.EnuMaySostenida
                lstrLinea = "TipoNomTer=1"
            Case EnuTipoNomTercero.EnuMayInicial
                lstrLinea = "TipoNomTer=2"
            Case EnuTipoNomTercero.EnuComoIngreso
                lstrLinea = "TipoNomTer=3"
            Case Else
                lstrLinea = "TipoNomTer=0"
        End Select
        lswArchivoIni.WriteLine(lstrLinea)
        If GblnMostrandoTitulos Then
            lstrLinea = "TitulosMenu=S"
        Else
            lstrLinea = "TitulosMenu=N"
        End If
        lswArchivoIni.WriteLine(lstrLinea)
        lstrLinea = "Usuario=" & GstrIdUsuario
        lswArchivoIni.WriteLine(lstrLinea)
        lswArchivoIni.Close()
    End Sub
    Private Sub SIniciliceNodos()
        If IsNothing(mtrnAplicaciones) Then
            mtrnAplicaciones = New TreeNode(My.Resources.Apps) With {
                .ImageIndex = 1,
                .SelectedImageIndex = 1
            }
        End If
        If IsNothing(mtrnPanorama) Then
            mtrnPanorama = New TreeNode(My.Resources.Panorama) With {
                .ImageIndex = 0,
                .SelectedImageIndex = 0
            }
        End If
        If IsNothing(mtrnUsuarios) Then
            mtrnUsuarios = New TreeNode(My.Resources.Usuarios) With {
                .ImageIndex = 4,
                .SelectedImageIndex = 4,
                .ContextMenuStrip = cmsUsuarios
            }
        End If
        If IsNothing(mtrnCarpetas) Then
            mtrnCarpetas = New TreeNode(My.Resources.Carpetas) With {
                .ImageIndex = 6,
                .SelectedImageIndex = 6,
                .ContextMenuStrip = cmsCarpetas
            }
        End If
    End Sub
    Private Sub SConigureListView()
        With lsvAdmin
            .View = View.Details
            .Items.Clear()
            .Columns.Clear()
            .Columns.Add(My.Resources.Propiedad, 300)
            .Columns.Add(My.Resources.Valor, 350)
        End With
    End Sub
    Private Sub SMuestreAppsInstaladas()
        If Not MblnAppsMostradas Then
            SPuebleColeccion(EnuFColecionFormaDel.enuFApps, True)
            If Not IsNothing(McolApps) Then
                trvAdmin.BeginUpdate()
                mtrnAplicaciones.Nodes.Clear()
                For Each lobjApp As Aplicacion.ClsAplicacion In McolApps
                    mtrnAplicaciones.Nodes.Add(lobjApp.ObjIdAppShr.ToString, lobjApp.StrNombreCompleto)
                    Dim ltndApp As TreeNode = mtrnAplicaciones.Nodes(lobjApp.ObjIdAppShr.ToString)
                    ltndApp.Tag = lobjApp.ObjIdAppShr.ToString
                    If ltndApp.Tag = EnuListaAplicaciones.EnuAdministrador Then
                        ltndApp.ImageIndex = 9
                        ltndApp.SelectedImageIndex = 9
                    Else
                        ltndApp.ImageIndex = 2
                        ltndApp.SelectedImageIndex = 2
                    End If
                Next
                trvAdmin.EndUpdate()
                MblnAppsMostradas = True
            End If
        End If
    End Sub
    Private Sub SMuestreUsuarios(ByVal ablnSoloActivos As Boolean)
        SPuebleColeccion(EnuFColecionFormaDel.enuFUsuarios, ablnSoloActivos)
        If Not IsNothing(McolUsuarios) Then
            trvAdmin.BeginUpdate()
            mtrnUsuarios.Nodes.Clear()
            If Not IsNothing(McolUsuarios) AndAlso McolUsuarios.Count > 0 Then
                For Each lobjUsuario As ClsUsuario In McolUsuarios
                    mtrnUsuarios.Nodes.Add(lobjUsuario.ObjIdUsuarioStr.ToString,
                            lobjUsuario.ObjIdUsuarioStr.ObjValorPro)
                    Dim ltndUsuario As TreeNode = mtrnUsuarios.Nodes(lobjUsuario.ObjIdUsuarioStr.ToString)
                    ltndUsuario.Tag = lobjUsuario.ObjIdUsuarioStr.ToString
                    ltndUsuario.ImageIndex = 5
                    ltndUsuario.SelectedImageIndex = 5
                Next
            End If
            trvAdmin.EndUpdate()
        End If
    End Sub
    Private Sub SMuestreCarpetas(ByVal ablnActivas As Boolean)
        SPuebleColeccion(EnuFColecionFormaDel.enuFCarpetas, ablnActivas)
        If Not IsNothing(McolCarpetas) Then
            trvAdmin.BeginUpdate()
            mtrnCarpetas.Nodes.Clear()
            For Each lobjCarpeta As ClsCarpeta In McolCarpetas
                mtrnCarpetas.Nodes.Add(lobjCarpeta.ObjIdCarpetaShr.ToString,
                            lobjCarpeta.ObjNombreStr.ObjValorPro)
                Dim ltndCarpeta As TreeNode = mtrnCarpetas.Nodes(lobjCarpeta.ObjIdCarpetaShr.ToString)
                ltndCarpeta.Tag = lobjCarpeta.ObjIdCarpetaShr.ObjValorPro
                ltndCarpeta.ImageIndex = 7
                ltndCarpeta.SelectedImageIndex = 7
            Next
            trvAdmin.EndUpdate()
        End If
    End Sub
    Private Sub SMuestrePerfilesApp(ByVal atrnAplicacion As TreeNode, ByVal ablnRefresque As Boolean)
        If Not MblnPerfilesAppMostrados Then
            SPuebleColeccion(EnuFColecionFormaDel.enuFPerfiles, ablnRefresque)
            If Not IsNothing(McolPerfiles) Then
                trvAdmin.BeginUpdate()
                atrnAplicacion.Nodes.Clear()
                If McolPerfiles.Count > 0 Then
                    For Each lobjPerfil As ClsPerfil In McolPerfiles
                        atrnAplicacion.Nodes.Add(lobjPerfil.ObjIdPerfilShr.ToString,
                                "Perfil: " & lobjPerfil.ObjNombrePerfilStr.ObjValorPro)
                        Dim ltrnPerfil As TreeNode = atrnAplicacion.Nodes(lobjPerfil.ObjIdPerfilShr.ToString)
                        ltrnPerfil.Tag = lobjPerfil.ObjIdPerfilShr.ObjValorPro
                        ltrnPerfil.ImageIndex = 3
                        ltrnPerfil.SelectedImageIndex = 3
                    Next
                    atrnAplicacion.Nodes.Add(My.Resources.Origenes, My.Resources.Origenes)
                    Dim ltrnOrigenes As TreeNode = atrnAplicacion.Nodes(My.Resources.Origenes)
                    ltrnOrigenes.ImageIndex = 10
                    ltrnOrigenes.SelectedImageIndex = 10
                End If
                trvAdmin.EndUpdate()
                MblnPerfilesAppMostrados = True
            End If
        End If
        SProceseMensaje()
    End Sub
    Private Sub SMuestreOrigenes(ByVal ablnRefrescar As Boolean)
        lsvAdmin.Clear()
        Dim ltrnOrigenes As TreeNode = trvAdmin.SelectedNode
        If ltrnOrigenes.Text = My.Resources.Origenes AndAlso ltrnOrigenes.Nodes.Count = 0 Then
            SPuebleColeccion(EnuFColecionFormaDel.enuFOrigenes, ablnRefrescar)
            Dim lstrKey As String = String.Empty
            If Not IsNothing(McolOrigenesInstancias) AndAlso McolOrigenesInstancias.Count > 0 Then
                trvAdmin.BeginUpdate()
                ltrnOrigenes.Nodes.Clear()
                For Each lobjOrigen As ClsOrigenInstancia In McolOrigenesInstancias
                    lstrKey = lobjOrigen.ObjNombreOrigenStr.ObjValorPro
                    ltrnOrigenes.Nodes.Add(lstrKey, lobjOrigen.ObjNombreOrigenStr.ObjValorPro)
                    Dim ltrnOrigen As TreeNode = ltrnOrigenes.Nodes(lstrKey)
                    ltrnOrigen.Tag = lstrKey
                    If lobjOrigen.ObjEstaOrigenActivoBln.ObjValorPro Then
                        ltrnOrigen.ImageIndex = 11
                        ltrnOrigen.SelectedImageIndex = 11
                    Else
                        ltrnOrigen.ImageIndex = 12
                        ltrnOrigen.SelectedImageIndex = 12
                    End If
                Next
            End If
            trvAdmin.EndUpdate()
        End If
    End Sub
    Private Sub SMuestreCenUtilidadCarpeta(ByVal atrnCarpeta As TreeNode)
        If Not MblnCenUtiCarpetaMostrados Then
            SPuebleColeccion(EnuFColecionFormaDel.enuFCentUtil, False)
            If Not IsNothing(McolCentrosUtilidad) Then
                Dim ltrnCarpeta = atrnCarpeta
                trvAdmin.BeginUpdate()
                atrnCarpeta.Nodes.Clear()
                For Each lobjCenUtil As ClsCentroUtilidad In McolCentrosUtilidad
                    Dim lstrKey As String = lobjCenUtil.ObjIdCarpetaCenUtilShr.ToString &
                            lobjCenUtil.ObjIdCentroUtilShr.ToString
                    ltrnCarpeta.Nodes.Add(lstrKey, lobjCenUtil.ObjNombreCentroUtilStr.ObjValorPro)
                    Dim ltndCenUtil As TreeNode = ltrnCarpeta.Nodes(lobjCenUtil.ObjIdCarpetaCenUtilShr.ToString &
                            lobjCenUtil.ObjIdCentroUtilShr.ToString)
                    ltndCenUtil.Tag = lobjCenUtil.ObjIdCarpetaCenUtilShr.ToString &
                            lobjCenUtil.ObjIdCentroUtilShr.ToString
                    ltndCenUtil.ImageIndex = 8
                    ltndCenUtil.SelectedImageIndex = 8
                Next
                trvAdmin.EndUpdate()
                MblnCenUtiCarpetaMostrados = True
            End If
        End If
        SProceseMensaje()
    End Sub
    Private Sub SAsigneApp(ByVal atrnNodoApp As TreeNode)
        Dim lstrIdApp = atrnNodoApp.Tag.ToString
        If McolApps.Contains(lstrIdApp) Then
            MobjApp = McolApps(lstrIdApp)
        End If
    End Sub
    Private Sub SAsigneUsuario(ByVal atrnNodoUsuario As TreeNode)
        Dim lstrIdUsuario = atrnNodoUsuario.Tag.ToString
        If McolUsuarios.Contains(lstrIdUsuario) Then
            MobjUsuario = McolUsuarios(lstrIdUsuario)
        End If
    End Sub
    Private Sub SAsigneCarpeta(ByVal atrnNodoCarpeta As TreeNode)
        Dim lstrIdCarpeta = atrnNodoCarpeta.Tag.ToString
        If McolCarpetas.Contains(lstrIdCarpeta) Then
            MobjCarpeta = McolCarpetas(lstrIdCarpeta)
        End If
    End Sub
    Private Sub SMuestreAplicacion()
        SConigureListView()
        If Not IsNothing(MobjApp) Then
            With MobjApp
                Dim llviIdApp As New ListViewItem(My.Resources.IdApp)
                llviIdApp.SubItems.Add(.ObjIdAppShr.ToString)
                lsvAdmin.Items.Add(llviIdApp)
                Dim llviNombreApp As New ListViewItem(My.Resources.NomApp)
                llviNombreApp.SubItems.Add(.StrNombreCompleto)
                lsvAdmin.Items.Add(llviNombreApp)

                Dim llviVersion As New ListViewItem(My.Resources.Ver)
                llviVersion.SubItems.Add(.ObjVersionStr.ToString)
                lsvAdmin.Items.Add(llviVersion)

                If MobjApp.ObjIdAppShr.ObjValorPro <> CType(GenuIdAplicacion, Byte) Then
                    Dim llviEspacio1 As New ListViewItem("")
                    lsvAdmin.Items.Add(llviEspacio1)

                    Dim llviLicencia As New ListViewItem(My.Resources.Licencia)
                    llviLicencia.SubItems.Add(.StrNombreLicencia)
                    lsvAdmin.Items.Add(llviLicencia)

                    Dim llviTipoLicencia As New ListViewItem(My.Resources.TipoLicenciamiento)
                    llviTipoLicencia.SubItems.Add(.ObjDefApp.StrNombreTipoLicenciamiento)
                    lsvAdmin.Items.Add(llviTipoLicencia)

                    Dim llviCantidadLicenciada As New ListViewItem(My.Resources.CantLicenciada)
                    llviCantidadLicenciada.SubItems.Add(.ObjCantidadLicenciadaShr.ObjValorPro)
                    lsvAdmin.Items.Add(llviCantidadLicenciada)
                End If

                Dim llviEspacio2 As New ListViewItem("")
                lsvAdmin.Items.Add(llviEspacio2)

                Dim llviFechaInstalacion As New ListViewItem(My.Resources.FechaInstalacion)
                llviFechaInstalacion.SubItems.Add(.ObjFechaInstalacionDtm.ObjValorPro)
                lsvAdmin.Items.Add(llviFechaInstalacion)

                Dim llviFechaActualizacion As New ListViewItem(My.Resources.FechaActualizacion)
                llviFechaActualizacion.SubItems.Add(.ObjFechaActualizacionDtm.ObjValorPro)
                lsvAdmin.Items.Add(llviFechaActualizacion)

                If MobjApp.ObjIdAppShr.ObjValorPro <> CType(GenuIdAplicacion, Byte) Then
                    Dim llviFechaLicencia As New ListViewItem(My.Resources.FechaLicenciamiento)
                    llviFechaLicencia.SubItems.Add(.ObjFechaLicenciamientoDtm.ToString)
                    lsvAdmin.Items.Add(llviFechaLicencia)
                End If
            End With
        End If
        SProceseMensaje()
    End Sub
    Private Sub SMuestrePerfil(ByVal aushIdPerfil As UShort)
        SConigureListView()
        Dim lstrKey As String = MobjApp.ObjIdAppShr.ToString & aushIdPerfil.ToString
        Dim lcolPerfilesApp As Collection = MobjApp.ColPerfiles(True)
        MobjPerfil = lcolPerfilesApp(lstrKey)
        Dim llviIdPerfil As New ListViewItem(My.Resources.IdPerfil)
        llviIdPerfil.SubItems.Add(MobjPerfil.ObjIdPerfilShr.ToString)
        lsvAdmin.Items.Add(llviIdPerfil)
        Dim llviNombrePerfil As New ListViewItem(My.Resources.NomPerfil)
        llviNombrePerfil.SubItems.Add(MobjPerfil.ObjNombrePerfilStr.ToString)
        lsvAdmin.Items.Add(llviNombrePerfil)

        Dim llviTienePermitidos As New ListViewItem(My.Resources.TieneAccionesPermitidas)
        Dim lblTienePer As Boolean = MobjPerfil.BlnTienePermitidos
        Dim lstrTienPer As String = My.Resources.Si
        If Not lblTienePer Then
            lstrTienPer = My.Resources.No
        End If
        llviTienePermitidos.SubItems.Add(lstrTienPer)
        lsvAdmin.Items.Add(llviTienePermitidos)
    End Sub
    Private Sub SMuestreUsuario()
        SConigureListView()
        If Not IsNothing(MobjUsuario) Then
            Dim llviIdUsuario As New ListViewItem(My.Resources.IdUsuario)
            llviIdUsuario.SubItems.Add(MobjUsuario.ObjIdUsuarioStr.ToString)
            lsvAdmin.Items.Add(llviIdUsuario)
            Dim llviNombreUsuario As New ListViewItem(My.Resources.NomUsuario)
            llviNombreUsuario.SubItems.Add(MobjUsuario.ObjNombreUsuarioStr.ToString)
            lsvAdmin.Items.Add(llviNombreUsuario)
        End If
    End Sub
    Private Sub SMuestreCarpeta()
        SConigureListView()
        If Not IsNothing(MobjCarpeta) Then
            Dim llviIdCarpeta As New ListViewItem(My.Resources.IdCarpeta)
            llviIdCarpeta.SubItems.Add(MobjCarpeta.ObjIdCarpetaShr.ToString)
            lsvAdmin.Items.Add(llviIdCarpeta)

            Dim llviNombreCarpeta As New ListViewItem(My.Resources.NomCarpeta)
            llviNombreCarpeta.SubItems.Add(MobjCarpeta.ObjNombreStr.ToString)
            lsvAdmin.Items.Add(llviNombreCarpeta)

            Dim llviFechaCreacion As New ListViewItem(My.Resources.FechaCrea)
            llviFechaCreacion.SubItems.Add(MobjCarpeta.ObjFechaCreacionDtm.ToString)
            lsvAdmin.Items.Add(llviFechaCreacion)

            Dim llviActiva As New ListViewItem(My.Resources.EstaActivaInterr)
            Dim lstrEstaAct As String
            If MobjCarpeta.ObjEstaActivaBln.ObjValorPro Then
                lstrEstaAct = "Si"
            Else
                lstrEstaAct = "No"
            End If
            llviActiva.SubItems.Add(lstrEstaAct)
            lsvAdmin.Items.Add(llviActiva)
        End If
    End Sub
    Private Sub SMuestreCentroUtilidad()
        SConigureListView()
        If Not IsNothing(MobjCentroUtilidad) AndAlso Not BlnSinConexion Then
            Dim llviIdCarpeta As New ListViewItem(My.Resources.IdCarpeta)
            llviIdCarpeta.SubItems.Add(MobjCentroUtilidad.ObjIdCarpetaCenUtilShr.ToString)
            lsvAdmin.Items.Add(llviIdCarpeta)

            Dim llviNombreCarpeta As New ListViewItem(My.Resources.NomCarpeta)
            llviNombreCarpeta.SubItems.Add(MobjCarpeta.ObjNombreStr.ToString)
            lsvAdmin.Items.Add(llviNombreCarpeta)

            Dim llviIdCenUti As New ListViewItem(My.Resources.IdCentroUtil)
            llviIdCenUti.SubItems.Add(MobjCentroUtilidad.ObjIdCentroUtilShr.ToString)
            lsvAdmin.Items.Add(llviIdCenUti)

            Dim llviIdNomCenUti As New ListViewItem(My.Resources.NomCentroUtil)
            llviIdNomCenUti.SubItems.Add(MobjCentroUtilidad.ObjNombreCentroUtilStr.ToString)
            lsvAdmin.Items.Add(llviIdNomCenUti)

            Dim llviIdTerCenutil As New ListViewItem(My.Resources.IdTerceroCentroUtil)
            llviIdTerCenutil.SubItems.Add(MobjCentroUtilidad.ObjIdTerceroCentroUtilDbl.ToString)
            lsvAdmin.Items.Add(llviIdTerCenutil)

            Dim llviNombreTerCenutil As New ListViewItem(My.Resources.NomTerceroCentroUtil)
            llviNombreTerCenutil.SubItems.Add(MobjCentroUtilidad.ObjTerceroCentroUtilidad.FstrNombreCompleto)
            lsvAdmin.Items.Add(llviNombreTerCenutil)

            Dim llviIdTerRepLegal As New ListViewItem(My.Resources.IdTerceroRepLegal)
            llviIdTerRepLegal.SubItems.Add(MobjCentroUtilidad.ObjIdTerceroRepLegalDbl.ToString)
            lsvAdmin.Items.Add(llviIdTerRepLegal)

            Dim llviNombreRepLegal As New ListViewItem(My.Resources.NomTerceroRepLegal)
            llviNombreRepLegal.SubItems.Add(MobjCentroUtilidad.ObjIdTerceroRepLegalDbl.StrNombreRepLegal)
            lsvAdmin.Items.Add(llviNombreRepLegal)

        End If
        SProceseMensaje()
    End Sub
    Private Sub SMuestreOrigen()
        Dim lstrKey As String = trvAdmin.SelectedNode.Tag
        Dim lcolOrigenesInstancia As Collection = MobjApp.ColOrigenesInstancia(True)
        Dim lobjOrigenInstancia As ClsOrigenInstancia = lcolOrigenesInstancia(lstrKey)
        SConigureListView()
        Dim llviIdNombreOrigen As New ListViewItem(My.Resources.NomOrigen)
        llviIdNombreOrigen.SubItems.Add(lobjOrigenInstancia.ObjNombreOrigenStr.ObjValorPro)
        lsvAdmin.Items.Add(llviIdNombreOrigen)

        Dim llviFechaCreacion As New ListViewItem(My.Resources.FechaCreacion)
        llviFechaCreacion.SubItems.Add(lobjOrigenInstancia.ObjFechaCreacionDtm.ToString)
        lsvAdmin.Items.Add(llviFechaCreacion)

        Dim llviActuInterner As New ListViewItem(My.Resources.ActualizaDesdeInternet)
        llviActuInterner.SubItems.Add(My.Resources.Si)
        lsvAdmin.Items.Add(llviActuInterner)

        Dim llviOrigenInstancia As New ListViewItem(My.Resources.TipoOrigenInstancia)
        llviOrigenInstancia.SubItems.Add(lobjOrigenInstancia.StrNombreTipoOrigen)
        lsvAdmin.Items.Add(llviOrigenInstancia)

        Dim llviEstaHabilitada As New ListViewItem(My.Resources.EstaHabilitada)
        llviEstaHabilitada.SubItems.Add(My.Resources.Si)
        lsvAdmin.Items.Add(llviEstaHabilitada)

        Dim llviEstaActiva As New ListViewItem(My.Resources.EstaActivaInterr)
        If lobjOrigenInstancia.ObjEstaOrigenActivoBln.ObjValorPro Then
            llviEstaActiva.SubItems.Add(My.Resources.Si)
        Else
            llviEstaActiva.SubItems.Add(My.Resources.No)
        End If
        llviEstaActiva.SubItems.Add(lobjOrigenInstancia.ObjEstaOrigenActivoBln.ToString)
        lsvAdmin.Items.Add(llviEstaActiva)

        If lobjOrigenInstancia.ObjEstaOrigenActivoBln.ObjValorPro Then
            Dim llviUsuario As New ListViewItem(My.Resources.Usuario)
            llviUsuario.SubItems.Add(lobjOrigenInstancia.ObjIdUsuarioActivoStr.ObjValorPro)
            lsvAdmin.Items.Add(llviUsuario)

            Dim llviFechactiva As New ListViewItem(My.Resources.FechaActivacion)
            llviFechactiva.SubItems.Add(lobjOrigenInstancia.ObjFechaActivacionDtm.ObjValorPro)
            lsvAdmin.Items.Add(llviFechactiva)
        End If
        SProceseMensaje()
    End Sub
    Private Sub SPuebleColeccion(ByVal aenuColeccionForma As EnuFColecionFormaDel,
            ByVal ablnOpcionVerdadera As Boolean)
        Try
            Select Case aenuColeccionForma
                Case EnuFColecionFormaDel.enuFApps
                    McolApps = MobjObjetoForma.FcolAppsInstaladas()
                Case EnuFColecionFormaDel.enuFUsuarios
                    McolUsuarios = MobjObjetoForma.FcolUsuarios(ablnOpcionVerdadera)
                Case EnuFColecionFormaDel.enuFCarpetas
                    McolCarpetas = MobjObjetoForma.FcolCarpetas(ablnOpcionVerdadera)
                Case EnuFColecionFormaDel.enuFPerfiles
                    McolPerfiles = MobjApp.ColPerfiles(ablnOpcionVerdadera)
                Case EnuFColecionFormaDel.enuFCentUtil
                    McolCentrosUtilidad = MobjCarpeta.FcolCentrosUtilidad
                Case EnuFColecionFormaDel.enuFOrigenes
                    McolOrigenesInstancias = MobjApp.ColOrigenesInstancia(ablnOpcionVerdadera)
            End Select
        Catch ex As PanLException
            ClsPanorama.SProceseExcepcion(ex, ex.NumeroErr)
        Catch ex As PanDatException
            ClsPanorama.SProceseExcepcion(ex, ex.NumeroErr)
        Catch ex As Exception
            ClsPanorama.SProceseExcepcion(ex)
        End Try
        If GobjMensaje.BlnHayMensajeErr Then
            Select Case aenuColeccionForma
                Case EnuFColecionFormaDel.enuFApps
                    McolApps = Nothing
                Case EnuFColecionFormaDel.enuFUsuarios
                    McolUsuarios = Nothing
                Case EnuFColecionFormaDel.enuFCarpetas
                    McolCarpetas = Nothing
                Case EnuFColecionFormaDel.enuFPerfiles
                    McolPerfiles = Nothing
                Case EnuFColecionFormaDel.enuFCentUtil
                    McolCentrosUtilidad = Nothing
            End Select
        End If
    End Sub
    Private Shared Sub SAbraCopiaSeg()
        If GstrIdUsuario = GCSTRUSUARIOU Then
            Dim lfrmCopiaSeg As Form = New FrmCopiaSeg
            lfrmCopiaSeg.ShowDialog()
        Else
            GobjMensaje.SRegistreMensaje("El Usuario actual no tiene Permiso para esta Opción",
                    EnuSeveridadMen.enuInformacion)
        End If
    End Sub
#End Region
#Region "Captura eventos Menues"
#Region "Menues generales"
    Private Sub TsmiAcciones_click(ByVal sender As Object, ByVal e As EventArgs) Handles _
            tsmiExpandirRama.Click, tsmiContraerRama.Click, tsmiExpandirTodo.Click, tsmiContraerTodo.Click,
            tsmiExpandirRamaC.Click, tsmiContraerRamaC.Click, tsmiExpandirTodoC.Click, tsmiContraerTodoC.Click,
            tsmiCambioContrasena.Click
        Select Case True
            Case sender.Equals(tsmiExpandirRama) OrElse sender.Equals(tsmiExpandirRamaC)
                trvAdmin.SelectedNode.Expand()
            Case sender.Equals(tsmiContraerRama) OrElse sender.Equals(tsmiContraerRamaC)
                trvAdmin.SelectedNode.Collapse()
            Case sender.Equals(tsmiExpandirTodo) OrElse sender.Equals(tsmiExpandirTodoC)
                trvAdmin.ExpandAll()
            Case sender.Equals(tsmiContraerTodo) OrElse sender.Equals(tsmiContraerTodoC)
                trvAdmin.SelectedNode = mtrnPanorama
                trvAdmin.SelectedNode.Collapse()
            Case sender.Equals(tsmiCambioContrasena)
                If GstrIdUsuario <> GCSTRUSUARIOU Then
                    MfrmGeneral = New FrmCambioContrasena
                    MfrmGeneral.ShowDialog()
                Else
                    GobjMensaje.SRegistreMensaje("No esta permitido el cambio de contaseña al Funcionario OPT",
                            EnuSeveridadMen.enuInformacion)
                    SProceseMensaje()
                End If
        End Select
    End Sub
    ' Tablas auxiliares
    Private Sub TsmiTablasAuxiliares_Click(ByVal sender As Object, ByVal e As EventArgs) Handles _
            tsmiUbicaciones.Click, tsmiDefApps.Click, tsmiTerceros.Click
        Select Case True
            Case sender.Equals(tsmiUbicaciones)
                MfrmGeneral = New FrmUbicaciones()
            Case sender.Equals(tsmiDefApps)
                MfrmGeneral = New FrmDefAplicaciones
            Case sender.Equals(tsmiTerceros)
                MfrmGeneral = New FrmTerceros()
        End Select
        MfrmGeneral.FrmPadre = Me
        MfrmGeneral.ShowDialog()
        SProceseMensaje()
    End Sub
    Private Sub TsmiHerramientas_Click(ByVal sender As Object, ByVal e As EventArgs) Handles tsmiConsultasSQL.Click,
            tsmiLogDeLaAplicación.Click, tsmiCopiaDeSeguridad.Click
        Select Case True
            Case sender.Equals(tsmiConsultasSQL)
                MfrmGeneral = New FrmConsultasSql(GstrIdUsuario = GCSTRUSUARIOU)
            Case sender.Equals(tsmiLogDeLaAplicación)
                MfrmGeneral = New FrmLogApp
            Case sender.Equals(tsmiCopiaDeSeguridad)
                MfrmGeneral = Nothing
                SAbraCopiaSeg()
        End Select
        If Not IsNothing(MfrmGeneral) Then
            MfrmGeneral.Show()
        End If
        SProceseMensaje()
    End Sub
    ' Ayuda
    Private Sub TsmiAyudaClick(ByVal sender As Object, ByVal e As EventArgs) Handles tsmiAcercaDe.Click,
            tsmiBasesDeDatos.Click
        Select Case True
            Case sender.Equals(tsmiAcercaDe)
                MfrmGeneral = New FrmAcercaDe With {
                    .FrmPadre = Me
                }
                MfrmGeneral.ShowDialog()
            Case sender.Equals(tsmiBasesDeDatos)
                MfrmGeneral = New FrmBaseDatos With {
                    .FrmPadre = Me
                }
                MfrmGeneral.Show()
        End Select
        If Not GblnOK Then
            SProceseMensaje()
        End If
    End Sub
#End Region
#Region "Menues Perfiles" 'Ok
    Private Sub TsmiCrearPerfilClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles _
            tsmiCrearPerfil.Click, tsmiCrearPerfilC.Click 'Ok
        Dim ltrnSelectNode As TreeNode = mtrnAplicaciones.Nodes(MobjApp.ObjIdAppShr.ToString)
        Dim lobjPerfil As ClsPerfil = Nothing
        Try
            lobjPerfil = MobjApp.FobjNuevoPerfil
        Catch ex As PanLException
            ClsPanorama.SProceseExcepcion(ex, ex.NumeroErr)
        Catch ex As PanDatException
            ClsPanorama.SProceseExcepcion(ex, ex.NumeroErr)
        Catch ex As Exception
            ClsPanorama.SProceseExcepcion(ex)
        End Try
        If Not GobjMensaje.BlnHayMensaje Then
            MfrmGeneral = New FrmPerfiles(lobjPerfil) With {
                .FrmPadre = Me,
                .EnuEstiloEdicion = EnuEstilosEdicion.enuCreando
            }
            MfrmGeneral.ShowDialog()
            If Not GobjMensaje.BlnHayMensaje Then
                MblnPerfilesAppMostrados = False
                SMuestrePerfilesApp(ltrnSelectNode, True)
                trvAdmin.SelectedNode = ltrnSelectNode
                ltrnSelectNode.Expand()
            End If
        End If
        SProceseMensaje()
    End Sub

    Private Sub TsmiAbrirPerfilClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles _
            tsmiAbrirPerfil.Click, tsmiAbrirPerfilC.Click 'OK
        MfrmGeneral = New FrmPerfiles(MobjPerfil) With {
            .FrmPadre = Me
        }
        MfrmGeneral.ShowDialog()
        If Not GobjMensaje.BlnHayMensaje Then
            SMuestrePerfil(MobjPerfil.ObjIdPerfilShr.ObjValorPro)
        End If
        SProceseMensaje()
    End Sub

    Private Sub TsmiSuprimirPerfilClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles _
            tsmiSuprimirPerfil.Click, tsmiSuprimirPerfilC.Click 'Ok
        GobjPanDat.SControleProcesoObj(True)
        Try
            If MobjPerfil.FblnEsSuprimible() Then
                If MsgBox("Esta seguro de suprimir el Perfil '" & MobjPerfil.ObjNombrePerfilStr.ObjValorPro & "'?",
                            MsgBoxStyle.Question + MsgBoxStyle.YesNo, "Eliminación") = MsgBoxResult.Yes Then
                    Dim ltrnPadre As TreeNode = trvAdmin.SelectedNode.Parent
                    MobjPerfil.FblnSuprimio()
                    If Not GobjMensaje.BlnHayMensaje Then
                        MobjPerfil = Nothing
                    End If
                    MblnPerfilesAppMostrados = False
                    trvAdmin.SelectedNode = ltrnPadre
                    SMuestrePerfilesApp(ltrnPadre, False)
                End If
            End If
        Catch ex As PanLException
            ClsPanorama.SProceseExcepcion(ex, ex.NumeroErr)
        Catch ex As PanDatException
            ClsPanorama.SProceseExcepcion(ex, ex.NumeroErr)
        Catch ex As Exception
            ClsPanorama.SProceseExcepcion(ex)
        Finally
            GobjPanDat.SControleProcesoObj(False)
            SRefresqueFrm()
        End Try
    End Sub

    Private Sub TsmiAsignarPerfilClick(sender As Object, e As EventArgs) Handles tsmiAsignarPerfil.Click,
            tsmiAsignarPerfilC.Click 'Ok
        If IsNothing(McolApps) Then
            Try
                McolApps = MobjObjetoForma.FcolAppsInstaladas()
            Catch ex As PanLException
                ClsPanorama.SProceseExcepcion(ex, ex.NumeroErr)
            Catch ex As PanDatException
                ClsPanorama.SProceseExcepcion(ex, ex.NumeroErr)
            Catch ex As Exception
                ClsPanorama.SProceseExcepcion(ex)
            End Try
        End If
        If Not GobjMensaje.BlnHayMensaje Then
            MfrmAsignarPerfiles = New FrmAsignarPerfiles(McolApps, MobjUsuario)
            MfrmAsignarPerfiles.ShowDialog()
        End If
        SProceseMensaje()
    End Sub
#End Region
#Region "Menues Carpetas"
    Private Sub TsmiCrearCarpetaClick(sender As Object, e As EventArgs) Handles tsmiCrearCarpeta.Click,
            tsmiCrearCarpetaC.Click 'Ok
        If Not MobjObjetoForma.FblnPuedeCrearCentroUtilOrión Then
            GobjMensaje.SRegistreMensaje("No tiene Licencia para un nuevo Copropiedad! Por Favor póngase en contacto con su Proveedor.",
                        EnuSeveridadMen.enuInformacion)
        Else
            Dim ltrnSelectNode As TreeNode = trvAdmin.SelectedNode
            MfrmGeneral = New FrmCarpetas(Nothing) With {
                .FrmPadre = Me,
                .EnuEstiloEdicion = EnuEstilosEdicion.enuCreando
            }
            MfrmGeneral.ShowDialog()
            If Not GobjMensaje.BlnHayMensaje Then
                SMuestreCarpetas(tsmiCarpetasActivas.Checked)
                trvAdmin.SelectedNode = ltrnSelectNode
                ltrnSelectNode.Expand()
            End If
        End If
        SProceseMensaje()
    End Sub
    Private Sub TsmiAbrirCarpetaClick(sender As Object, e As EventArgs) Handles tsmiAbrirCarpeta.Click,
            tsmiAbrirCarpetaC.Click 'Ok
        MfrmGeneral = New FrmCarpetas(MobjCarpeta) With {
            .FrmPadre = Me
        }
        MfrmGeneral.ShowDialog()
        If Not GobjMensaje.BlnHayMensaje Then
            SMuestreCarpeta()
        End If
        SProceseMensaje()
    End Sub
    Private Sub TsmiSuprimirCarpetaClick(sender As Object, e As EventArgs) Handles tsmiSuprimirCarpeta.Click,
            tsmiSuprimirCarpetaC.Click 'Ok
        GobjPanDat.SControleProcesoObj(True)
        Try
            If MobjCarpeta.FblnEsSuprimible() Then
                If MsgBox("Esta seguro de suprimir el Carpeta '" &
                        MobjCarpeta.ObjIdCarpetaShr.ObjValorPro & "'?",
                        MsgBoxStyle.Question + MsgBoxStyle.YesNo, "Eliminación") = MsgBoxResult.Yes Then
                    MobjCarpeta.FblnSuprimio()
                    If Not GobjMensaje.BlnHayMensaje Then
                        MobjCarpeta = Nothing
                    End If
                    SMuestreCarpetas(tsmiCarpetasActivas.Checked)
                End If
            End If
        Catch ex As PanLException
            ClsPanorama.SProceseExcepcion(ex, ex.NumeroErr)
        Catch ex As PanDatException
            ClsPanorama.SProceseExcepcion(ex, ex.NumeroErr)
        Catch ex As Exception
            ClsPanorama.SProceseExcepcion(ex)
        Finally
            GobjPanDat.SControleProcesoObj(False)
        End Try
    End Sub
    Private Sub TsmiCarpetasActivasClick(sender As Object, e As EventArgs) Handles tsmiCarpetasActivas.Click,
                tsmiCarpetasActivasC.Click
        Select Case True
            Case sender.Equals(tsmiCarpetasActivas)
                tsmiCarpetasActivasC.CheckState = tsmiCarpetasActivas.CheckState
            Case sender.Equals(tsmiCarpetasActivasC)
                tsmiCarpetasActivas.CheckState = tsmiCarpetasActivasC.CheckState
        End Select
        SMuestreCarpetas(tsmiCarpetasActivas.Checked)
        SProceseMensaje()
    End Sub
    Private Sub TsmiAsignarCarpetaClick(sender As Object, e As EventArgs) Handles tsmiAsignarCarpeta.Click,
            tsmiAsignarCarpetaC.Click
        If IsNothing(McolCarpetas) Then
            Try
                McolCarpetas = MobjObjetoForma.FcolCarpetas(True)
            Catch ex As PanLException
                ClsPanorama.SProceseExcepcion(ex, ex.NumeroErr)
            Catch ex As PanDatException
                ClsPanorama.SProceseExcepcion(ex, ex.NumeroErr)
            Catch ex As Exception
                ClsPanorama.SProceseExcepcion(ex)
            End Try
        End If
        If Not GobjMensaje.BlnHayMensaje Then
            MfrmAsignarCarpetas = New FrmAsignarCarpetas(McolCarpetas, MobjUsuario)
            MfrmAsignarCarpetas.ShowDialog()
        End If
        SProceseMensaje()
    End Sub
#End Region
#Region "Menues Centros utilidad"
    Private Sub TsmiCrearCentroUtilidadClick(sender As Object, e As EventArgs) Handles _
            tsmiCrearCentroUtilidad.Click, tsmiCrearCentroUtilidadC.Click
        If Not MobjObjetoForma.FblnPuedeCrearCentroUtilOrión Then
            GobjMensaje.SRegistreMensaje("No tiene Licencia para un nueva Copropiedad! Por Favor póngase en contacto con su Proveedor.",
                        EnuSeveridadMen.enuInformacion)
        Else
            Dim ltrnSelectNode As TreeNode = trvAdmin.SelectedNode
            Dim lobjNuevoCenUtil As ClsCentroUtilidad = Nothing
            Try
                lobjNuevoCenUtil = MobjCarpeta.ObjNuevoCentroUtilidad
            Catch ex As PanLException
                ClsPanorama.SProceseExcepcion(ex, ex.NumeroErr)
            Catch ex As PanDatException
                ClsPanorama.SProceseExcepcion(ex, ex.NumeroErr)
            Catch ex As Exception
                ClsPanorama.SProceseExcepcion(ex)
            End Try
            If Not GobjMensaje.BlnHayMensaje Then
                MfrmGeneral = New FrmCentrosUtilidad(lobjNuevoCenUtil) With {
                    .FrmPadre = Me,
                    .EnuEstiloEdicion = EnuEstilosEdicion.enuCreando
                }
                MfrmGeneral.ShowDialog()
                If Not GobjMensaje.BlnHayMensaje Then
                    MblnCenUtiCarpetaMostrados = False
                    SMuestreCenUtilidadCarpeta(ltrnSelectNode)
                End If
            End If
        End If
        SProceseMensaje()
    End Sub
    Private Sub TsmiAbrirCentroUtilidadClick(sender As Object, e As EventArgs) Handles _
            tsmiAbrirCentroUtilidad.Click, tsmiAbrirCentroUtilidadC.Click
        Dim lstrKey As String = trvAdmin.SelectedNode.Tag.ToString
        MfrmGeneral = New FrmCentrosUtilidad(MobjCentroUtilidad) With {
            .FrmPadre = Me
        }
        MfrmGeneral.ShowDialog()
        If Not GobjMensaje.BlnHayMensaje Then
            MobjCentroUtilidad = MobjCarpeta.FcolCentrosUtilidad(lstrKey)
            SMuestreCentroUtilidad()
        End If
        SProceseMensaje()
    End Sub
    Private Sub TsmiSuprimirCentroUtilidadClick(sender As Object, e As EventArgs) Handles _
            tsmiSuprimirCentroUtilidad.Click, tsmiSuprimirCentroUtilidadC.Click
        Dim ltrnSelectNode As TreeNode = trvAdmin.SelectedNode
        GobjPanDat.SControleProcesoObj(True)
        Try
            If MobjCentroUtilidad.FblnEsSuprimible() Then
                If MsgBox("Esta seguro de suprimir la Copropiedad '" &
                        MobjCentroUtilidad.ObjIdCentroUtilShr.ObjValorPro & "'?",
                        MsgBoxStyle.Question + MsgBoxStyle.YesNo, "Eliminación") = MsgBoxResult.Yes Then
                    Dim ltrnPadre As TreeNode = trvAdmin.SelectedNode.Parent
                    MobjCentroUtilidad.FblnSuprimio()
                    If Not GobjMensaje.BlnHayMensaje Then
                        MobjCentroUtilidad = Nothing
                    End If
                    MblnCenUtiCarpetaMostrados = False
                    trvAdmin.SelectedNode = ltrnPadre
                    SMuestreCenUtilidadCarpeta(ltrnSelectNode.Parent)
                End If
            End If
        Catch ex As PanLException
            ClsPanorama.SProceseExcepcion(ex, ex.NumeroErr)
        Catch ex As PanDatException
            ClsPanorama.SProceseExcepcion(ex, ex.NumeroErr)
        Catch ex As Exception
            ClsPanorama.SProceseExcepcion(ex)
        Finally
            GobjPanDat.SControleProcesoObj(False)
        End Try
    End Sub
#End Region
#Region "Menues Usuarios"
    Private Sub TsmiCrearClick(sender As Object, e As EventArgs) Handles tsmiCrearUsuario.Click,
            tsmiCrearUsuarioC.Click
        Dim ltrnSelectNode As TreeNode = trvAdmin.SelectedNode
        trvAdmin.SelectedNode = mtrnUsuarios
        MfrmGeneral = New FrmUsuarios(Nothing) With {
            .FrmPadre = Me,
            .EnuEstiloEdicion = EnuEstilosEdicion.enuCreando
        }
        MfrmGeneral.ShowDialog()
        If Not GobjMensaje.BlnHayMensaje Then
            SMuestreUsuarios(tsmiUsuariosActivos.Checked)
            trvAdmin.SelectedNode = ltrnSelectNode
            ltrnSelectNode.Expand()
        End If
        SProceseMensaje()
    End Sub
    Private Sub TsmiAbrirUsuarioClick(sender As Object, e As EventArgs) Handles tsmiAbrirUsuario.Click,
            tsmiAbrirUsuarioC.Click
        MfrmGeneral = New FrmUsuarios(MobjUsuario) With {
            .FrmPadre = Me
        }
        MfrmGeneral.ShowDialog()
        If Not GobjMensaje.BlnHayMensaje Then
            SMuestreUsuario()
        End If
        SProceseMensaje()
    End Sub
    Private Sub TsmiSuprimirUsuarioClick(sender As Object, e As EventArgs) Handles tsmiSuprimirUsuario.Click,
            tsmiSuprimirUsuarioC.Click, tsmiUsuariosActivos.Click
        GobjPanDat.SControleProcesoObj(True)
        Try
            If MobjUsuario.FblnEsSuprimible() Then
                If MsgBox("Esta seguro de suprimir el Usuario '" &
                        MobjUsuario.ObjIdUsuarioStr.ObjValorPro & "'?",
                        MsgBoxStyle.Question + MsgBoxStyle.YesNo, "Eliminación") = MsgBoxResult.Yes Then
                    Dim ltrnPadre As TreeNode = trvAdmin.SelectedNode.Parent
                    MobjUsuario.FblnSuprimio()
                    MobjUsuario = Nothing
                    trvAdmin.SelectedNode = ltrnPadre
                    SMuestreUsuarios(tsmiUsuariosActivos.Checked)
                End If
            End If
        Catch ex As PanLException
            ClsPanorama.SProceseExcepcion(ex, ex.NumeroErr)
        Catch ex As PanDatException
            ClsPanorama.SProceseExcepcion(ex, ex.NumeroErr)
        Catch ex As Exception
            ClsPanorama.SProceseExcepcion(ex)
        Finally
            GobjPanDat.SControleProcesoObj(False)
            SProceseMensaje()
        End Try
    End Sub
    Private Sub TsmiUsuariosActivosClick(sender As Object, e As EventArgs) Handles tsmiUsuariosActivosC.Click
        Select Case True
            Case sender.Equals(tsmiUsuariosActivos)
                tsmiUsuariosActivosC.CheckState = tsmiUsuariosActivos.CheckState
            Case sender.Equals(tsmiUsuariosActivosC)
                tsmiUsuariosActivos.CheckState = tsmiUsuariosActivosC.CheckState
        End Select
        SMuestreUsuarios(tsmiUsuariosActivos.Checked)
        SProceseMensaje()
    End Sub
#End Region
#Region "Menues Otros"
    Private Sub TsmiAbrirCuentasContClick(sender As Object, e As EventArgs) Handles _
            tsmiAbrirCuentasCont.Click, tsmiAbrirCuentasContC.Click
        MfrmGeneral = New FrmCuentasContabilidad(MobjCarpeta) With {
            .FrmPadre = Me
        }
        MfrmGeneral.ShowDialog()
        SProceseMensaje()
    End Sub
#End Region
#End Region
#Region "Captura Eventos Controles"
    Private Sub MDIAdministrador_Load(sender As Object, e As EventArgs) Handles Me.Load
        SLoad()
    End Sub
    Private Sub MDIAdministrador_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        If MblnLogOnRegistrado Then
            If Not BlnSinConexion Then
                GobjPanDat.SControleProcesoObj(True)
                GobjPanorama.ObjAppActual.SRegistreLogOffOrigen(My.Computer.Name,
                        EnuOrigenInstanciamientoDef.enuEstacionTrabajo)
                GobjPanorama.ObjUsuarioActual.SRegistreLogOff()
                GobjPanDat.SControleProcesoObj(False)
            End If
            SEscribaArchivoIni()
        End If
    End Sub
    Private Sub Frm_FormClosed(ByVal sender As Object, ByVal e As System.Windows.Forms.FormClosedEventArgs) _
            Handles MfrmGeneral.FormClosed, MfrmLogOn.FormClosed, MfrmAsignarPerfiles.FormClosed,
            MfrmAsignarCarpetas.FormClosed
        sender.Dispose()
    End Sub
    Private Sub TrvAdmin_AfterCollapse(sender As Object, e As TreeViewEventArgs) Handles trvAdmin.AfterCollapse
        If Not trvAdmin.CheckBoxes AndAlso Not IsNothing(imlPanorama) AndAlso
                e.Node.ImageIndex >= imlPanorama.Images.Count Then
            trvAdmin.Invalidate(e.Node.Bounds)
        End If
    End Sub
    Private Sub TrvAdmin_AfterExpand(sender As Object, e As TreeViewEventArgs) Handles trvAdmin.AfterExpand
        trvAdmin.SelectedNode = e.Node
    End Sub
    Private Sub TrvAdmin_AfterSelect(sender As Object, e As TreeViewEventArgs) Handles trvAdmin.AfterSelect
        txtTrayectoria.Text = trvAdmin.SelectedNode.FullPath
        Select Case e.Node.Level
            Case 0 ' Administrador
                SCargueMenues(EnuTNTipoNodo.enuTNNinguno)
            Case 1 ' Aplicaciones, Usuarios, Carpetas
                Select Case True
                    Case e.Node.Equals(mtrnAplicaciones)
                        SCargueMenues(EnuTNTipoNodo.enuTNNinguno)
                        SMuestreAppsInstaladas()
                    Case e.Node.Equals(mtrnUsuarios)
                        SCargueMenues(EnuTNTipoNodo.enuTNUsuarios)
                        SMuestreUsuarios(tsmiUsuariosActivos.Checked)
                    Case e.Node.Equals(mtrnCarpetas)
                        SCargueMenues(EnuTNTipoNodo.enuTNCarpetas)
                        SMuestreCarpetas(tsmiCarpetasActivas.Checked)
                End Select
                lsvAdmin.Items.Clear()
            Case 2  ' Aplicacion, Usuario, Carpeta
                Select Case True
                    Case e.Node.Parent.Equals(mtrnAplicaciones)
                        SCargueMenues(EnuTNTipoNodo.enuTNAplicacion)
                        e.Node.ContextMenuStrip = cmsAplicacion
                        SAsigneApp(e.Node)
                        SMuestreAplicacion()
                        MblnPerfilesAppMostrados = False
                        SMuestrePerfilesApp(e.Node, False)
                    Case e.Node.Parent.Equals(mtrnUsuarios)
                        SCargueMenues(EnuTNTipoNodo.enuTNUsuario)
                        e.Node.ContextMenuStrip = cmsUsuario
                        SAsigneUsuario(e.Node)
                        SMuestreUsuario()
                    Case e.Node.Parent.Equals(mtrnCarpetas)
                        SCargueMenues(EnuTNTipoNodo.enuTNCarpeta)
                        e.Node.ContextMenuStrip = cmsCarpeta
                        SAsigneCarpeta(e.Node)
                        SMuestreCarpeta()
                        MblnCarpetaMostrada = (Not IsNothing(mtrnCarpeta) AndAlso mtrnCarpeta.Text = e.Node.Text)
                        If Not MblnCarpetaMostrada Then
                            mtrnCarpeta = e.Node
                            MblnCenUtiCarpetaMostrados = False
                            MblnCarpetaMostrada = True
                            SMuestreCenUtilidadCarpeta(e.Node)
                        End If
                End Select
            Case 3 ' Origenes, Perfil, Copropiedad
                Select Case True
                    Case e.Node.Parent.Parent.Equals(mtrnAplicaciones)
                        SAsigneApp(e.Node.Parent)
                        If e.Node.Text = My.Resources.Origenes Then
                            SMuestreOrigenes(False)
                            SCargueMenues(EnuTNTipoNodo.enuTNNinguno)
                            lsvAdmin.Clear()
                        Else
                            SCargueMenues(EnuTNTipoNodo.enuTNPerfil)
                            e.Node.ContextMenuStrip = cmsPerfil
                            SMuestrePerfil(e.Node.Tag)
                        End If
                    Case e.Node.Parent.Parent.Equals(mtrnCarpetas)
                        SAsigneCarpeta(e.Node.Parent)
                        SCargueMenues(EnuTNTipoNodo.enuTNCentroUtilidad)
                        e.Node.ContextMenuStrip = cmsCentroUtilidad
                        MobjCentroUtilidad = MobjCarpeta.FcolCentrosUtilidad(e.Node.Tag.ToString)
                        SMuestreCentroUtilidad()
                    Case Else
                        Stop
                End Select
            Case 4 ' Origen
                SAsigneApp(e.Node.Parent.Parent)
                SCargueMenues(EnuTNTipoNodo.enuTNHabilitar)
                SMuestreOrigen()
            Case Else
                Stop
        End Select
        If Not e.Node.Equals(mtrnPanorama) Then
            e.Node.Expand()
            SProceseMensaje()
        End If
    End Sub
    Private Sub Frm_FormClosing(sender As Object, e As FormClosingEventArgs) _
            Handles MfrmAsignarPerfiles.FormClosing, MfrmAsignarCarpetas.FormClosing
        Try
            Select Case True
                Case sender.Equals(MfrmAsignarPerfiles)
                    If MfrmAsignarPerfiles.BlnOk Then
                        MobjUsuario.FblnAsignoPerfiles(MfrmAsignarPerfiles.FstrPerfilesusuario)
                    End If
                Case sender.Equals(MfrmAsignarCarpetas)
                    If MfrmAsignarCarpetas.BlnOk Then
                        MobjUsuario.FblnAsignoCarpetas(MfrmAsignarCarpetas.FintCarpetasUsuario)
                    End If
            End Select
        Catch ex As PanLException
            ClsPanorama.SProceseExcepcion(ex, ex.NumeroErr)
        Catch ex As PanDatException
            ClsPanorama.SProceseExcepcion(ex, ex.NumeroErr)
        Catch ex As Exception
            ClsPanorama.SProceseExcepcion(ex)
        End Try
    End Sub
#End Region
End Class