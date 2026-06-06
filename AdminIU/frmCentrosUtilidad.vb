Imports System.Windows.Controls
Imports System.ComponentModel
Public Class WinUbicacion
#Region "Definiciones"
    ' Herencia e Interfaz
    Inherits ClsFormInterface
#Region "Enumeradores"
    Private Enum EnuValidEntrada As Integer
        enuIdPais = 0
        enuNomPais
        enuIdDpto
        enuNomDpto
        enuIdCiudad
        enuNomCiudad
        enuIdBarrio
        enuNomBarrio
    End Enum

    Private Enum EnuTipoObjeto As Integer
        enuNinguno = 0
        enuBarrio
        enuCiudad
        enuDpto
        enuPais
    End Enum
#End Region
    ' Variables
    Private MobjObjetoWin As ClsUbicacion = Nothing
    Private MobjPais As ClsPais = Nothing
    Private MobjDpto As ClsDepartamento = Nothing
    Private MobjCiudad As ClsCiudad = Nothing
    Private MobjBarrio As ClsBarrio = Nothing

    Private MnuAccionesPais As MenuItem = Nothing
    Private MnuCrearPais As MenuItem = Nothing
    Private MnuModificarPais As MenuItem = Nothing
    Private MnuEliminarPais As MenuItem = Nothing
    Private MnuAccionesDpto As MenuItem = Nothing
    Private MnuCrearDpto As MenuItem = Nothing
    Private MnuModificarDpto As MenuItem = Nothing
    Private MnuEliminarDpto As MenuItem = Nothing
    Private MnuAccionesCiudad As MenuItem = Nothing
    Private MnuCrearCiudad As MenuItem = Nothing
    Private MnuModificarCiudad As MenuItem = Nothing
    Private MnuEliminarCiudad As MenuItem = Nothing
    Private MnuAccionesBarrio As MenuItem = Nothing
    Private MnuCrearBarrio As MenuItem = Nothing
    Private MnuModificarBarrio As MenuItem = Nothing
    Private MnuEliminarBarrio As MenuItem = Nothing

    Private MstrIdPais As String = String.Empty, mbytIdDpto As Byte = 0, mshrIdCiudad As Short = 0, mshrIdBarrio As Short = 0
    Private ReadOnly MstrNombreVentana As String = My.Resources.NomUbica
#End Region
#Region "Constructor"
    Public Sub New()
        InitializeComponent()
        HenuIdVentana = EnuIdVentanaDef.enuUbicaciones
    End Sub
#End Region
#Region "Invalida metodos en la calse base que implementan la Interfaz"
    Protected Overrides Sub SLoad()
        SCargueForma(EnuElementosAdicionalesDef.None, 8,
                Nothing, Nothing, False)
    End Sub

    Protected Overrides ReadOnly Property StrNombreVentana As String
        Get
            Return MstrNombreVentana
        End Get
    End Property

    Protected Overrides ReadOnly Property EnuIdVentana As EnuIdVentanaDef
        Get
            Return HenuIdVentana
        End Get
    End Property

    Protected Overrides Sub SInicialiceObjeto()
        If IsNothing(ObjObjetoWin) Then
            ObjObjetoWin = New ClsUbicacion
        End If
        MobjObjetoWin = ObjObjetoWin
        EnuTipoPermisoObj = MobjObjetoWin.EnuTipoPermisoObj
    End Sub

    Protected Overrides Sub SInicialiceControles()
        StcValidaControl(EnuValidEntrada.enuIdPais) = lblIdPais
        StcValidaControl(EnuValidEntrada.enuNomPais) = lblNombrePais
        StcValidaControl(EnuValidEntrada.enuIdDpto) = lblIdDpto
        StcValidaControl(EnuValidEntrada.enuNomDpto) = lblNombreDpto
        StcValidaControl(EnuValidEntrada.enuIdCiudad) = lblIdCiudad
        StcValidaControl(EnuValidEntrada.enuNomCiudad) = lblNombreCiudad
        StcValidaControl(EnuValidEntrada.enuIdBarrio) = lblIdBarrio
        StcValidaControl(EnuValidEntrada.enuNomBarrio) = lblNombreBarrio
        '
        tbiPais.DataContext = MobjObjetoWin.DtbPaises
        SHabiliteDataGrids(True)
        dgrPaises.IsReadOnly = True
        dgrDptos.IsReadOnly = True
        dgrCiudades.IsReadOnly = True
        dgrBarrios.IsReadOnly = True

        HbttAceptar.TabIndex = 44
        HbttCancelar.TabIndex = 45
    End Sub

    Protected Overrides Sub SMuestreDatos()
        Select Case tbcUbicacion.SelectedIndex
            Case 0
                If Not IsNothing(MobjPais) Then
                    txtIdPaisNuevo.Text = MobjPais.ObjIdPaisStr.ToString
                    txtNombrePaisNuevo.Text = MobjPais.ObjNombrePaisStr.ObjValorPro
                Else
                    txtIdPaisNuevo.Text = String.Empty
                    txtNombrePaisNuevo.Text = String.Empty
                End If
            Case 1
                If Not IsNothing(MobjDpto) Then
                    txtIdDptoNuevo.Text = MobjDpto.ObjIdDptoByt.ToString
                    txtNombreDptoNuevo.Text = MobjDpto.ObjNombreDptoStr.ObjValorPro
                Else
                    txtIdDptoNuevo.Text = String.Empty
                    txtNombreDptoNuevo.Text = String.Empty
                End If
            Case 2
                If Not IsNothing(MobjCiudad) Then
                    txtIdCiudadNueva.Text = MobjCiudad.ObjIdCiudadShr.ToString
                    txtNombreCiudadNueva.Text = MobjCiudad.ObjNombreCiudadStr.ObjValorPro
                Else
                    txtIdCiudadNueva.Text = String.Empty
                    txtNombreCiudadNueva.Text = String.Empty
                End If
            Case 3
                If Not IsNothing(MobjBarrio) Then
                    txtIdBarrioNuevo.Text = MobjBarrio.ObjIdBarrioShr.ToString
                    txtNombreBarrioNuevo.Text = MobjBarrio.ObjNombreBarrioStr.ObjValorPro
                Else
                    txtIdBarrioNuevo.Text = String.Empty
                    txtNombreBarrioNuevo.Text = String.Empty
                End If
        End Select
        txtPais.Content = txtIdPais.Text & " - " & txtNombrePais.Text
        txtDpto.Content = txtIdDpto.Text & " - " & txtNombreDpto.Text
        txtCiudad.Content = txtIdCiudad.Text & " - " & txtNombreCiudad.Text
        txtBarrio.Content = txtIdBarrio.Text & " - " & txtNombreBarrio.Text
        SValide()
    End Sub

    Protected Overrides Sub SVacie()
        txtIdPaisNuevo.Text = String.Empty
        txtNombrePaisNuevo.Text = String.Empty
        txtIdDptoNuevo.Text = String.Empty
        txtNombreDptoNuevo.Text = String.Empty
        txtIdCiudadNueva.Text = String.Empty
        txtNombreCiudadNueva.Text = String.Empty
        txtIdBarrioNuevo.Text = String.Empty
        txtNombreBarrioNuevo.Text = String.Empty
        txtPais.Content = String.Empty
        txtDpto.Content = String.Empty
        txtCiudad.Content = String.Empty
        txtBarrio.Content = String.Empty
    End Sub

    Protected Overrides Sub SValide()
        StcValidValido(EnuValidEntrada.enuIdPais) = True
        StcValidValido(EnuValidEntrada.enuNomPais) = True
        StcValidValido(EnuValidEntrada.enuIdDpto) = True
        StcValidValido(EnuValidEntrada.enuNomDpto) = True
        StcValidValido(EnuValidEntrada.enuIdCiudad) = True
        StcValidValido(EnuValidEntrada.enuNomCiudad) = True
        StcValidValido(EnuValidEntrada.enuIdBarrio) = True
        StcValidValido(EnuValidEntrada.enuNomBarrio) = True
        If MobjObjetoWin.EnuTipoAccion <> EnuTipoAccionDef.None Then
            Select Case tbcUbicacion.SelectedIndex
                Case 0
                    With MobjPais
                        StcValidValido(EnuValidEntrada.enuIdPais) = .ObjIdPaisStr.BlnEsValido
                        StcValidValido(EnuValidEntrada.enuNomPais) = .ObjNombrePaisStr.BlnEsValido
                    End With
                Case 1
                    With MobjDpto
                        StcValidValido(EnuValidEntrada.enuIdDpto) = .ObjIdDptoByt.BlnEsValido
                        StcValidValido(EnuValidEntrada.enuNomDpto) = .ObjNombreDptoStr.BlnEsValido
                    End With
                Case 2
                    With MobjCiudad
                        StcValidValido(EnuValidEntrada.enuIdCiudad) = .ObjIdCiudadShr.BlnEsValido
                        StcValidValido(EnuValidEntrada.enuNomCiudad) = .ObjNombreCiudadStr.BlnEsValido
                    End With
                Case 3
                    With MobjBarrio
                        If Not IsNothing(MobjBarrio) Then
                            StcValidValido(EnuValidEntrada.enuIdBarrio) = .ObjIdBarrioShr.BlnEsValido
                            StcValidValido(EnuValidEntrada.enuNomBarrio) = .ObjNombreBarrioStr.BlnEsValido
                        End If
                    End With
            End Select
        End If
        SHabiliteBotonesTlb()
        FblnEstanTodosBien()
    End Sub

    Protected Overrides Sub SRegistre()
        Select Case tbcUbicacion.SelectedIndex
            Case 0
                MobjPais.ObjIdPaisStr.ObjValorPro = txtIdPaisNuevo.Text
                MobjPais.ObjNombrePaisStr.ObjValorPro = txtNombrePaisNuevo.Text
            Case 1
                MobjDpto.ObjIdDptoByt.ObjValorPro = txtIdDptoNuevo.Text
                MobjDpto.ObjNombreDptoStr.ObjValorPro = txtNombreDptoNuevo.Text
            Case 2
                MobjCiudad.ObjIdCiudadShr.ObjValorPro = txtIdCiudadNueva.Text
                MobjCiudad.ObjNombreCiudadStr.ObjValorPro = txtNombreCiudadNueva.Text
            Case 3
                MobjBarrio.ObjNombreBarrioStr.ObjValorPro = txtNombreBarrioNuevo.Text
        End Select
    End Sub

    ''' <summary>
    ''' Adiciona al menu de la ventana (hmnuMiMenu) los items de acuerdo al tipo de ventana y al objeto de la
    ''' ventana "objObjetoWin". 
    ''' </summary>
    ''' <remarks></remarks>
    Protected Overrides Sub SConfigureMenuesPropios()
        For Each lmnuiItem As MenuItem In HmnuMiMenu.Items
            If lmnuiItem.Name = "MnuNavegar" Then
                lmnuiItem.Visibility = Visibility.Collapsed
                Exit For
            End If
        Next
        'Paises
        MnuAccionesPais = FmnuiMenuItem("MnuAccionesPais", "Acciones _Pais", "RecMnuItemPri")
        MnuCrearPais = FmnuiMenuItem("MnuCrearPais", "_Crear País", "RecMnuItemSec")
        MnuModificarPais = FmnuiMenuItem("MnuModificarPais", "_Modificar País", "RecMnuItemSec")
        MnuEliminarPais = FmnuiMenuItem("MnuEliminarPais", "_Eliminiar País", "RecMnuItemSec")
        MnuAccionesPais.Items.Add(MnuCrearPais)
        MnuAccionesPais.Items.Add(MnuModificarPais)
        MnuAccionesPais.Items.Add(MnuEliminarPais)
        MnuAccionesPais.Style = TryFindResource("RecMnuItemPriDes")
        ' Dptos
        MnuAccionesDpto = FmnuiMenuItem("MnuAccionesDpto", "Acciones _Departamento", "RecMnuItemPri")
        MnuCrearDpto = FmnuiMenuItem("MnuCrearDpto", "_Crear Departamento", "RecMnuItemSec")
        MnuModificarDpto = FmnuiMenuItem("MnuModificarDpto", "_Modificar Departamento", "RecMnuItemSec")
        MnuEliminarDpto = FmnuiMenuItem("MnuEliminarDpto", "_Eliminiar Departamento", "RecMnuItemSec")
        MnuAccionesDpto.Items.Add(MnuCrearDpto)
        MnuAccionesDpto.Items.Add(MnuModificarDpto)
        MnuAccionesDpto.Items.Add(MnuEliminarDpto)
        MnuAccionesDpto.Style = TryFindResource("RecMnuItemPriDes")
        ' Ciudades
        MnuAccionesCiudad = FmnuiMenuItem("MnuAccionesCiudad", "Acciones _Ciudad", "RecMnuItemPri")
        MnuCrearCiudad = FmnuiMenuItem("MnuCrearCiudad", "_Crear Ciudad", "RecMnuItemSec")
        MnuModificarCiudad = FmnuiMenuItem("MnuModificarCiudad", "_Modificar Ciudad", "RecMnuItemSec")
        MnuEliminarCiudad = FmnuiMenuItem("MnuEliminarCiudad", "_Eliminiar Ciudad", "RecMnuItemSec")
        MnuAccionesCiudad.Items.Add(MnuCrearCiudad)
        MnuAccionesCiudad.Items.Add(MnuModificarCiudad)
        MnuAccionesCiudad.Items.Add(MnuEliminarCiudad)
        MnuAccionesCiudad.Style = TryFindResource("RecMnuItemPriDes")
        ' Barrios
        MnuAccionesBarrio = FmnuiMenuItem("MnuAccionesBarrio", "Acciones _Barrio", "RecMnuItemPri")
        MnuCrearBarrio = FmnuiMenuItem("MnuCrearBarrio", "_Crear Barrio", "RecMnuItemSec")
        MnuModificarBarrio = FmnuiMenuItem("MnuModificarBarrio", "_Modificar Barrio", "RecMnuItemSec")
        MnuEliminarBarrio = FmnuiMenuItem("MnuEliminarBarrio", "_Eliminiar Barrio", "RecMnuItemSec")
        MnuAccionesBarrio.Items.Add(MnuCrearBarrio)
        MnuAccionesBarrio.Items.Add(MnuModificarBarrio)
        MnuAccionesBarrio.Items.Add(MnuEliminarBarrio)
        MnuAccionesBarrio.Style = TryFindResource("RecMnuItemPriDes")
        ' Adicionar a mi menu
        HmnuMiMenu.Items.Insert(1, MnuAccionesBarrio)
        HmnuMiMenu.Items.Insert(1, MnuAccionesCiudad)
        HmnuMiMenu.Items.Insert(1, MnuAccionesDpto)
        HmnuMiMenu.Items.Insert(1, MnuAccionesPais)
    End Sub
#End Region
#Region "Procedimientos invalidantes"
    ''' <summary>
    ''' Prepara la ventana y su objeto para modificar el objeto. Invalida la función "sModificar"
    ''' de la clase base.
    ''' </summary>
    ''' <remarks></remarks>
    Protected Overrides Sub SModificar()
        MyBase.SModificar()
        If EnuOperacionEnWin <> EnuOperacionEnVentanaDef.cenuConsultando Then
            SDeshabiliteControlesActuales()
            SHabiliteMenuesUbicacion()
        End If
    End Sub

    Protected Overrides Sub SFinaliceOperacion()
        MyBase.SFinaliceOperacion()
        If EnuOperacionEnWin = EnuOperacionEnVentanaDef.cenuConsultando Then
            SHabiliteDataGrids(True)
            SHabiliteTabItems(True)
            SHabiliteMenuesUbicacion()
            SAsigneVariablesObjetos()
            txtEstadoWin.Content = "Consultando"
            Select Case tbcUbicacion.SelectedIndex
                Case 0
                    txtIdPais.Visibility = Visibility.Visible
                    txtIdPaisNuevo.Visibility = Visibility.Hidden
                    txtNombrePais.Visibility = Visibility.Visible
                    txtNombrePaisNuevo.Visibility = Visibility.Hidden
                    tbiPais.DataContext = MobjObjetoWin.DtbPaises(True)
                    If String.IsNullOrEmpty(txtIdPais.Text) AndAlso dgrPaises.Items.Count > 0 Then
                        dgrPaises.SelectedIndex = 0
                    End If
                    SDetermineObjPais()
                Case 1
                    txtIdDpto.Visibility = Visibility.Visible
                    txtIdDptoNuevo.Visibility = Visibility.Hidden
                    txtNombreDpto.Visibility = Visibility.Visible
                    txtNombreDptoNuevo.Visibility = Visibility.Hidden
                    tbiDpto.DataContext = MobjObjetoWin.DtbDptos(MstrIdPais, True)
                    If String.IsNullOrEmpty(txtIdDpto.Text) AndAlso dgrDptos.Items.Count > 0 Then
                        dgrDptos.SelectedIndex = 0
                    End If
                Case 2
                    txtIdCiudad.Visibility = Visibility.Visible
                    txtIdCiudadNueva.Visibility = Visibility.Hidden
                    txtNombreCiudad.Visibility = Visibility.Visible
                    txtNombreCiudadNueva.Visibility = Visibility.Hidden
                    tbiCiudad.DataContext = MobjObjetoWin.DtbCiudades(MstrIdPais, mbytIdDpto, True)
                    If String.IsNullOrEmpty(txtIdCiudad.Text) AndAlso dgrCiudades.Items.Count > 0 Then
                        dgrCiudades.SelectedIndex = 0
                    End If
                Case 3
                    txtIdBarrio.Visibility = Visibility.Visible
                    txtIdBarrioNuevo.Visibility = Visibility.Hidden
                    txtNombreBarrio.Visibility = Visibility.Visible
                    txtNombreBarrioNuevo.Visibility = Visibility.Hidden
                    tbiBarrios.DataContext = MobjObjetoWin.DtbBarrios(MstrIdPais, mbytIdDpto, mshrIdCiudad, True)
                    If String.IsNullOrEmpty(txtIdBarrio.Text) AndAlso dgrBarrios.Items.Count > 0 Then
                        dgrBarrios.SelectedIndex = 0
                    End If
            End Select
            SOrdeneGrid()
            SMuestreDatos()
        End If
    End Sub

    Protected Overrides Sub SRefresqueWin()
        If EnuOperacionEnWin = EnuOperacionEnVentanaDef.cenuConsultando Then
            Mouse.OverrideCursor = Cursors.Wait
            Select Case tbcUbicacion.SelectedIndex
                Case 0
                    txtNombrePais.Text = String.Empty
                    MobjObjetoWin.SRefresqueObj()
                Case 1
                    txtNombreDpto.Text = String.Empty
                    MobjPais.SRefresqueObj()
                Case 2
                    txtNombreCiudad.Text = String.Empty
                    MobjDpto.SRefresqueObj()
                Case 3
                    txtNombreBarrio.Text = String.Empty
                    MobjCiudad.SRefresqueObj()
            End Select
            SFinaliceOperacion()
            SVacie()
            SMuestreDatos()
            Mouse.OverrideCursor = Cursors.Arrow
        End If
    End Sub

    Protected Overrides Sub SHabiliteBotonesTlb()
        MyBase.SHabiliteBotonesTlb()
        If CType(MobjObjetoWin.EnuTipoPermisoObj And EnuTipoPermisoDef.enuModificar, Boolean) Then
            SHabiliteBotonTlb(True, HbttModificar)
            SHabiliteMenuItem(True, HmnuModificar)
        End If
    End Sub

    Protected Overrides Sub SHabiliteMenues()
        Dim lblnTienePermiso = False
        With GobjPanorama.ObjUsuarioActual
            ' Tablas Auxiliares
            lblnTienePermiso = .FblnTienePermiso(EnuIdClasesPanDef.enuPais, EnuIdAccionDef.enuCrear)
            SHabiliteMenuItem(lblnTienePermiso, MnuCrearPais)
            lblnTienePermiso = .FblnTienePermiso(EnuIdClasesPanDef.enuPais, EnuIdAccionDef.enuModificar)
            SHabiliteMenuItem(lblnTienePermiso, MnuModificarPais)
            lblnTienePermiso = .FblnTienePermiso(EnuIdClasesPanDef.enuPais, EnuIdAccionDef.enuSuprimir)
            SHabiliteMenuItem(lblnTienePermiso, MnuEliminarPais)

            lblnTienePermiso = .FblnTienePermiso(EnuIdClasesPanDef.enuDepartamento, EnuIdAccionDef.enuCrear)
            SHabiliteMenuItem(lblnTienePermiso, MnuCrearDpto)
            lblnTienePermiso = .FblnTienePermiso(EnuIdClasesPanDef.enuDepartamento, EnuIdAccionDef.enuModificar)
            SHabiliteMenuItem(lblnTienePermiso, MnuModificarDpto)
            lblnTienePermiso = .FblnTienePermiso(EnuIdClasesPanDef.enuDepartamento, EnuIdAccionDef.enuSuprimir)
            SHabiliteMenuItem(lblnTienePermiso, MnuEliminarDpto)

            lblnTienePermiso = .FblnTienePermiso(EnuIdClasesPanDef.enuCiudad, EnuIdAccionDef.enuCrear)
            SHabiliteMenuItem(lblnTienePermiso, MnuCrearCiudad)
            lblnTienePermiso = .FblnTienePermiso(EnuIdClasesPanDef.enuCiudad, EnuIdAccionDef.enuModificar)
            SHabiliteMenuItem(lblnTienePermiso, MnuModificarCiudad)
            lblnTienePermiso = .FblnTienePermiso(EnuIdClasesPanDef.enuCiudad, EnuIdAccionDef.enuSuprimir)
            SHabiliteMenuItem(lblnTienePermiso, MnuEliminarCiudad)

            lblnTienePermiso = .FblnTienePermiso(EnuIdClasesPanDef.enuBarrio, EnuIdAccionDef.enuCrear)
            SHabiliteMenuItem(lblnTienePermiso, MnuCrearBarrio)
            lblnTienePermiso = .FblnTienePermiso(EnuIdClasesPanDef.enuBarrio, EnuIdAccionDef.enuModificar)
            SHabiliteMenuItem(lblnTienePermiso, MnuModificarBarrio)
            lblnTienePermiso = .FblnTienePermiso(EnuIdClasesPanDef.enuBarrio, EnuIdAccionDef.enuSuprimir)
            SHabiliteMenuItem(lblnTienePermiso, MnuEliminarBarrio)
        End With
    End Sub
#End Region
#Region "Eventos en la Ventana"
    Private Sub OnMenuClic(ByVal sender As Object, ByVal e As RoutedEventArgs)
        Dim lelmElemento As FrameworkElement = CType(e.Source, FrameworkElement)
        Dim lstrNombreAccion As String = lelmElemento.Name.Substring(3)
        If FblnInicieEvento() Then
            If Not FblnEjecutoOpcion(lstrNombreAccion) Then
                Select Case lstrNombreAccion
                    Case "EliminarDpto"
                        SElimineDpto()
                    Case "CrearCiudad"
                        SCreeCiudad()
                    Case "ModificarCiudad"
                        SModifiqueCiudad()
                    Case "EliminarCiudad"
                        SElimineCiudad()
                    Case "CrearBarrio"
                        SCreeBarrio()
                    Case "ModificarBarrio"
                        SModifiqueBarrio()
                    Case "EliminarBarrio"
                        SElimineBarrio()
                End Select
            End If
        End If
        SFinaliceEvento()
    End Sub

    Private Function FblnEjecutoOpcion(ByVal astrNombreAccion As String) As Boolean
        Dim lblnEje = True
        Select Case astrNombreAccion
            Case "CrearPais"
                SCreePais()
            Case "ModificarPais"
                SModifiquePais()
            Case "EliminarPais"
                SEliminePais()
            Case "CrearDpto"
                SCreeDpto()
            Case "ModificarDpto"
                SModifiqueDpto()
            Case Else
                lblnEje = False
        End Select
        Return lblnEje
    End Function

    Private Sub OnCogerFoco(ByVal sender As Object, ByVal e As RoutedEventArgs)
        Dim lelmElemento As FrameworkElement = CType(e.Source, FrameworkElement)
        If TypeOf lelmElemento Is TextBox Then
            Dim ltxtTextBox As TextBox = lelmElemento
            ltxtTextBox.SelectAll()
        End If
    End Sub

    Private Sub OnPierdeFoco(ByVal sender As Object, ByVal e As RoutedEventArgs)
        Dim lelmElemento As FrameworkElement = CType(e.Source, FrameworkElement)
        If EnuOperacionEnWin <> EnuOperacionEnVentanaDef.cenuConsultando Then
            If TypeOf lelmElemento Is TextBox Then
                If FblnInicieEvento() Then
                    Try
                        Select Case True
                            Case lelmElemento.Name = "txtIdPaisNuevo"
                                MobjPais.ObjIdPaisStr.ObjValorPro = txtIdPaisNuevo.Text
                            Case lelmElemento.Name = "txtNombrePaisNuevo"
                                MobjPais.ObjNombrePaisStr.ObjValorPro = txtNombrePaisNuevo.Text
                            Case lelmElemento.Name = "txtIdDptoNuevo"
                                MobjDpto.ObjIdDptoByt.ObjValorPro = txtIdDptoNuevo.Text
                            Case lelmElemento.Name = "txtNombreDptoNuevo"
                                MobjDpto.ObjNombreDptoStr.ObjValorPro = txtNombreDptoNuevo.Text
                            Case lelmElemento.Name = "txtIdCiudadNueva"
                                MobjCiudad.ObjIdCiudadShr.ObjValorPro = txtIdCiudadNueva.Text
                            Case lelmElemento.Name = "txtNombreCiudadNueva"
                                MobjCiudad.ObjNombreCiudadStr.ObjValorPro = txtNombreCiudadNueva.Text
                            Case lelmElemento.Name = "txtIdBarrioNuevo"
                                MobjBarrio.ObjIdBarrioShr.ObjValorPro = txtIdBarrioNuevo.Text
                            Case lelmElemento.Name = "txtNombreBarrioNuevo"
                                MobjBarrio.ObjNombreBarrioStr.ObjValorPro = txtNombreBarrioNuevo.Text
                        End Select
                        SMuestreDatos()
                    Catch ex As PanLException
                        ClsPanorama.SProceseExcepcion(ex, ex.NumeroErr)
                    Catch ex As PanDatException
                        ClsPanorama.SProceseExcepcion(ex, ex.NumeroErr)
                    Catch ex As Exception
                        ClsPanorama.SProceseExcepcion(ex)
                        ClsPanorama.SProceseExcepcion(ex)
                    End Try
                End If
                SFinaliceEvento()
            End If
        End If
    End Sub

    Private Sub TxtNombre_TextChanged(sender As Object, e As TextChangedEventArgs) Handles txtNombrePais.TextChanged,
            txtNombreDpto.TextChanged, txtNombreCiudad.TextChanged, txtNombreBarrio.TextChanged
        If FblnInicieEvento() Then
            SAsigneVariablesObjetos()
            Select Case True
                Case sender.Equals(txtNombrePais)
                    txtPais.Content = txtIdPais.Text & " - " & txtNombrePais.Text
                    txtIdPaisNuevo.Text = txtIdPais.Text
                    txtNombrePaisNuevo.Text = txtNombrePais.Text
                    If Not String.IsNullOrEmpty(MstrIdPais) Then
                        MobjPais = MobjObjetoWin.ObjPais(MstrIdPais)
                    Else
                        MobjPais = Nothing
                    End If
                    tbiDpto.DataContext = MobjObjetoWin.DtbDptos(MstrIdPais, False)
                Case sender.Equals(txtNombreDpto)
                    txtDpto.Content = txtIdDpto.Text & " - " & txtNombreDpto.Text
                    txtIdDptoNuevo.Text = txtIdDpto.Text
                    txtNombreDptoNuevo.Text = txtNombreDpto.Text
                    If mbytIdDpto > 0 Then
                        MobjDpto = MobjPais.ObjDpto(mbytIdDpto)
                    Else
                        MobjDpto = Nothing
                    End If
                    tbiCiudad.DataContext = MobjObjetoWin.DtbCiudades(MstrIdPais, mbytIdDpto, False)
                Case sender.Equals(txtNombreCiudad)
                    txtCiudad.Content = txtIdCiudad.Text & " - " & txtNombreCiudad.Text
                    txtIdCiudadNueva.Text = txtIdCiudad.Text
                    txtNombreCiudadNueva.Text = txtNombreCiudad.Text
                    If mshrIdCiudad > 0 Then
                        MobjCiudad = MobjDpto.ObjCiudad(mshrIdCiudad)
                    Else
                        MobjCiudad = Nothing
                    End If
                    tbiBarrios.DataContext = MobjObjetoWin.DtbBarrios(MstrIdPais, mbytIdDpto, mshrIdCiudad, False)
                Case sender.Equals(txtNombreBarrio)
                    txtBarrio.Content = txtIdBarrio.Text & " - " & txtNombreBarrio.Text
                    txtIdBarrioNuevo.Text = txtIdBarrio.Text
                    txtNombreBarrioNuevo.Text = txtNombreBarrio.Text
                    If mshrIdBarrio Then
                        MobjBarrio = MobjCiudad.ObjBarrio(mshrIdBarrio)
                    Else
                        MobjBarrio = Nothing
                    End If
            End Select
        End If
        SFinaliceEvento()
    End Sub

    Private Sub TbcUbicacion_SelectionChanged(sender As Object, e As SelectionChangedEventArgs) Handles tbcUbicacion.SelectionChanged
        If Not IsNothing(MnuAccionesPais) Then
            MnuAccionesPais.Visibility = Visibility.Collapsed
            MnuAccionesDpto.Visibility = Visibility.Collapsed
            MnuAccionesCiudad.Visibility = Visibility.Collapsed
            MnuAccionesBarrio.Visibility = Visibility.Collapsed
            Select Case tbcUbicacion.SelectedIndex
                Case 0
                    MnuAccionesPais.Visibility = Visibility.Visible
                Case 1
                    MnuAccionesDpto.Visibility = Visibility.Visible
                Case 2
                    MnuAccionesCiudad.Visibility = Visibility.Visible
                Case 3
                    MnuAccionesBarrio.Visibility = Visibility.Visible
            End Select
            SHabiliteMenuesUbicacion()
        End If
    End Sub
#Region "Eventros Datagrid"
    Private Sub DgrPaises_AutoGeneratedColumns(sender As Object, e As EventArgs) Handles dgrPaises.AutoGeneratedColumns
        dgrPaises.Columns(0).Width = 65
        dgrPaises.Columns(1).Width = 265
        dgrPaises.Columns(0).Header = "Id. Pais"
        dgrPaises.Columns(1).Header = "Nombre Pais"
    End Sub

    Private Sub DgrDptos_AutoGeneratedColumns(sender As Object, e As EventArgs) Handles dgrDptos.AutoGeneratedColumns
        dgrDptos.Columns(0).Width = 65
        dgrDptos.Columns(1).Visibility = Visibility.Collapsed
        dgrDptos.Columns(2).Width = 265
        dgrDptos.Columns(0).Header = "Id. Dpto."
        dgrDptos.Columns(2).Header = "Nombre Departamento"
    End Sub

    Private Sub DgrCiudades_AutoGeneratedColumns(sender As Object, e As EventArgs) Handles dgrCiudades.AutoGeneratedColumns
        dgrCiudades.Columns(0).Width = 65
        dgrCiudades.Columns(1).Visibility = Visibility.Collapsed
        dgrCiudades.Columns(2).Visibility = Visibility.Collapsed
        dgrCiudades.Columns(3).Width = 265
        dgrCiudades.Columns(0).Header = "Id. Ciudad"
        dgrCiudades.Columns(3).Header = "Nombre Ciudad"
    End Sub

    Private Sub DgrBarrios_AutoGeneratedColumns(sender As Object, e As EventArgs) Handles dgrBarrios.AutoGeneratedColumns
        dgrBarrios.Columns(0).Width = 65
        dgrBarrios.Columns(1).Visibility = Visibility.Collapsed
        dgrBarrios.Columns(2).Visibility = Visibility.Collapsed
        dgrBarrios.Columns(3).Visibility = Visibility.Collapsed
        dgrBarrios.Columns(4).Width = 265
        dgrBarrios.Columns(0).Header = "Id. Barrio"
        dgrBarrios.Columns(4).Header = "Nombre Barrio"
    End Sub
#End Region
#End Region
#Region "Procedimientos Propios"
    Private Sub SHabiliteDataGrids(ByVal ablnHabilite As Boolean)
        dgrPaises.IsEnabled = ablnHabilite
        dgrDptos.IsEnabled = ablnHabilite
        dgrCiudades.IsEnabled = ablnHabilite
        dgrBarrios.IsEnabled = ablnHabilite
    End Sub

    Private Sub SHabiliteTabItems(ByVal ablnHabilite As Boolean)
        If ablnHabilite Then
            For Each objTabItem As Object In tbcUbicacion.Items
                If TypeOf objTabItem Is TabItem Then
                    objTabItem.IsEnabled = True
                End If
            Next
        Else
            Select Case tbcUbicacion.SelectedIndex
                Case 0
                    tbiPais.IsEnabled = True
                    tbiDpto.IsEnabled = False
                    tbiCiudad.IsEnabled = False
                    tbiBarrios.IsEnabled = False
                Case 1
                    tbiPais.IsEnabled = False
                    tbiDpto.IsEnabled = True
                    tbiCiudad.IsEnabled = False
                    tbiBarrios.IsEnabled = False
                Case 2
                    tbiPais.IsEnabled = False
                    tbiDpto.IsEnabled = False
                    tbiCiudad.IsEnabled = True
                    tbiBarrios.IsEnabled = False
                Case 3
                    tbiPais.IsEnabled = False
                    tbiDpto.IsEnabled = False
                    tbiCiudad.IsEnabled = False
                    tbiBarrios.IsEnabled = True
            End Select
        End If

    End Sub

    Private Sub SHabiliteMenuesUbicacion()
        Dim lstrRecurso As String
        If EnuOperacionEnWin <> EnuOperacionEnVentanaDef.cenuConsultando Then
            lstrRecurso = "RecMnuItemPriHab"
            Select Case tbcUbicacion.SelectedIndex
                Case 0
                    MnuAccionesPais.Style = FindResource(lstrRecurso)
                Case 1
                    If Not IsNothing(MobjPais) AndAlso
                            Not String.IsNullOrEmpty(MobjPais.ObjIdPaisStr.ToString) Then
                        MnuAccionesDpto.Style = FindResource(lstrRecurso)
                    Else
                        MnuAccionesDpto.Style = FindResource("RecMnuItemPriDes")
                    End If
                Case 2
                    If Not IsNothing(MobjDpto) AndAlso MobjDpto.ObjIdDptoByt.ObjValorPro > 0 Then
                        MnuAccionesCiudad.Style = FindResource(lstrRecurso)
                    Else
                        MnuAccionesCiudad.Style = FindResource("RecMnuItemPriDes")
                    End If
                Case 3
                    If Not IsNothing(MobjCiudad) AndAlso MobjCiudad.ObjIdCiudadShr.ObjValorPro > 0 Then
                        MnuAccionesBarrio.Style = FindResource(lstrRecurso)
                    Else
                        MnuAccionesBarrio.Style = FindResource("RecMnuItemPriDes")
                    End If
            End Select
        Else
            lstrRecurso = "RecMnuItemPriDes"
            MnuAccionesPais.Style = FindResource(lstrRecurso)
            MnuAccionesDpto.Style = FindResource(lstrRecurso)
            MnuAccionesCiudad.Style = FindResource(lstrRecurso)
            MnuAccionesBarrio.Style = FindResource(lstrRecurso)
        End If
    End Sub

    Private Sub SDeshabiliteControlesActuales()
        txtIdPais.Style = FindResource("RecCtlNoHabilitado")
        txtIdDpto.Style = FindResource("RecCtlNoHabilitado")
        txtIdCiudad.Style = FindResource("RecCtlNoHabilitado")
        txtIdBarrio.Style = FindResource("RecCtlNoHabilitado")
        txtNombrePais.Style = FindResource("RecCtlNoHabilitado")
        txtNombreDpto.Style = FindResource("RecCtlNoHabilitado")
        txtNombreCiudad.Style = FindResource("RecCtlNoHabilitado")
        txtNombreBarrio.Style = FindResource("RecCtlNoHabilitado")
    End Sub

    Private Sub SHabiliteControlesNuevos(ByVal ablnHabilite As Boolean)
        SVisibiliceControlesNuevos(ablnHabilite)
        If EnuOperacionEnWin = EnuOperacionEnVentanaDef.cenuModificando Then
            Select Case MobjObjetoWin.EnuTipoAccion
                Case EnuTipoAccionDef.enuNuevoPais
                    txtIdPaisNuevo.Style = FindResource("RecCtlHabilitado")
                    txtNombrePaisNuevo.Style = FindResource("RecCtlHabilitado")
                Case EnuTipoAccionDef.enuNuevoDpto
                    txtIdDptoNuevo.Style = FindResource("RecCtlHabilitado")
                    txtNombreDptoNuevo.Style = FindResource("RecCtlHabilitado")
                Case EnuTipoAccionDef.enuNuevoCiud
                    txtIdCiudadNueva.Style = FindResource("RecCtlHabilitado")
                    txtNombreCiudadNueva.Style = FindResource("RecCtlHabilitado")
                Case EnuTipoAccionDef.enuNuevoBarr
                    txtIdBarrioNuevo.Style = FindResource("RecCtlNoHabilitado")
                    txtNombreBarrioNuevo.Style = FindResource("RecCtlHabilitado")
                Case EnuTipoAccionDef.enuModifPais
                    txtIdPaisNuevo.Style = FindResource("RecCtlNoHabilitado")
                    txtNombrePaisNuevo.Style = FindResource("RecCtlHabilitado")
                Case EnuTipoAccionDef.enuModifDpto
                    txtIdDptoNuevo.Style = FindResource("RecCtlNoHabilitado")
                    txtNombreDptoNuevo.Style = FindResource("RecCtlHabilitado")
                Case EnuTipoAccionDef.enuModifCiud
                    txtIdCiudadNueva.Style = FindResource("RecCtlNoHabilitado")
                    txtNombreCiudadNueva.Style = FindResource("RecCtlHabilitado")
                Case EnuTipoAccionDef.enuModifBarr
                    txtIdBarrioNuevo.Style = FindResource("RecCtlNoHabilitado")
                    txtNombreBarrioNuevo.Style = FindResource("RecCtlHabilitado")
            End Select
        End If
    End Sub

    Private Sub SVisibiliceControlesNuevos(ByVal ablnHabilite As Boolean)
        Dim lvisVisibilidadNuevos As Visibility
        Dim lvisVisibilidadActual As Visibility
        If ablnHabilite Then
            lvisVisibilidadNuevos = Visibility.Visible
            lvisVisibilidadActual = Visibility.Hidden
        Else
            lvisVisibilidadNuevos = Visibility.Hidden
            lvisVisibilidadActual = Visibility.Visible
        End If
        Select Case tbcUbicacion.SelectedIndex
            Case 0
                txtIdPais.Visibility = lvisVisibilidadActual
                txtNombrePais.Visibility = lvisVisibilidadActual
                txtIdPaisNuevo.Visibility = lvisVisibilidadNuevos
                txtNombrePaisNuevo.Visibility = lvisVisibilidadNuevos
            Case 1
                txtIdDpto.Visibility = lvisVisibilidadActual
                txtNombreDpto.Visibility = lvisVisibilidadActual
                txtIdDptoNuevo.Visibility = lvisVisibilidadNuevos
                txtNombreDptoNuevo.Visibility = lvisVisibilidadNuevos
            Case 2
                txtIdCiudad.Visibility = lvisVisibilidadActual
                txtNombreCiudad.Visibility = lvisVisibilidadActual
                txtIdCiudadNueva.Visibility = lvisVisibilidadNuevos
                txtNombreCiudadNueva.Visibility = lvisVisibilidadNuevos
            Case 3
                txtIdBarrio.Visibility = lvisVisibilidadActual
                txtNombreBarrio.Visibility = lvisVisibilidadActual
                txtIdBarrioNuevo.Visibility = lvisVisibilidadNuevos
                txtNombreBarrioNuevo.Visibility = lvisVisibilidadNuevos
        End Select
    End Sub

    Private Sub SOrdeneGrid()
        Select Case tbcUbicacion.SelectedIndex
            Case 0
                SOrdeneDataGrid(dgrPaises, dgrPaises.Columns(1), "Nombre", ListSortDirection.Ascending)
            Case 1
                SOrdeneDataGrid(dgrDptos, dgrDptos.Columns(2), "Nombre", ListSortDirection.Ascending)
            Case 2
                SOrdeneDataGrid(dgrCiudades, dgrCiudades.Columns(3), "Nombre", ListSortDirection.Ascending)
            Case 3
                SOrdeneDataGrid(dgrBarrios, dgrBarrios.Columns(0), "Nombre", ListSortDirection.Ascending)
        End Select
    End Sub

    Private Sub SDetermineObjPais()
        If MobjObjetoWin.EnuTipoAccion <> EnuTipoAccionDef.enuNuevoPais Then
            If Not String.IsNullOrEmpty(txtIdPais.Text) Then
                MobjPais = MobjObjetoWin.ObjPais(txtIdPais.Text)
            Else
                MobjPais = Nothing
            End If
        End If
    End Sub

    Private Sub SDetermineObjDpto()
        If MobjObjetoWin.EnuTipoAccion <> EnuTipoAccionDef.enuNuevoDpto Then
            MobjDpto = Nothing
            If Not String.IsNullOrEmpty(txtIdDpto.Text) AndAlso txtIdDpto.Text <> "0" Then
                SDetermineObjPais()
                If Not IsNothing(MobjPais) Then
                    MobjDpto = MobjPais.ObjDpto(CType(txtIdDpto.Text, Byte))
                End If
            End If
        End If
    End Sub

    Private Sub SDetermineObjCiudad()
        If MobjObjetoWin.EnuTipoAccion <> EnuTipoAccionDef.enuNuevoCiud Then
            MobjCiudad = Nothing
            If Not String.IsNullOrEmpty(txtIdCiudad.Text) AndAlso txtIdCiudad.Text <> "0" Then
                SDetermineObjDpto()
                If Not IsNothing(MobjDpto) Then
                    MobjCiudad = MobjDpto.ObjCiudad(CType(txtIdCiudad.Text, Short))
                End If
            End If
        End If
    End Sub

    Private Sub SDetermineObjBarrio()
        If MobjObjetoWin.EnuTipoAccion <> EnuTipoAccionDef.enuNuevoBarr Then
            MobjBarrio = Nothing
            If Not String.IsNullOrEmpty(txtIdBarrio.Text) AndAlso txtIdBarrio.Text <> "0" Then
                SDetermineObjCiudad()
                If Not IsNothing(MobjCiudad) Then
                    MobjBarrio = MobjCiudad.ObjBarrio(CType(txtIdBarrio.Text, Short))
                End If
            End If
        End If
    End Sub

    Private Sub SAsigneVariablesObjetos()
        mshrIdBarrio = 0
        mbytIdDpto = 0
        mshrIdCiudad = 0
        mshrIdBarrio = 0
        If Not String.IsNullOrEmpty(txtIdPais.Text) Then
            MstrIdPais = txtIdPais.Text
        End If
        If Not String.IsNullOrEmpty(txtIdDpto.Text) Then
            mbytIdDpto = CType(txtIdDpto.Text, Byte)
        End If
        If Not String.IsNullOrEmpty(txtIdCiudad.Text) Then
            mshrIdCiudad = CType(txtIdCiudad.Text, Short)
        End If
        If Not String.IsNullOrEmpty(txtIdBarrio.Text) Then
            mshrIdBarrio = CType(txtIdBarrio.Text, Short)
        End If
    End Sub

#End Region
#Region "Acciones de Modificación"
    Private Sub SCreePais()
        mobjPais = mobjObjetoWin.fobjNuevoPais
        If Not gobjMensaje.blnHayMensaje Then
            mobjObjetoWin.enuTipoAccion = enuTipoAccionDef.enuNuevoPais
            sHabiliteControlesNuevos(True)
            sHabiliteTabItems(False)
            sHabiliteDataGrids(False)
            txtEstadoWin.Content = "Creando un nuevo País"
            sVacie()
            sMuestreDatos()
            txtIdPaisNuevo.Focus()
        End If
    End Sub

    Private Sub SCreeDpto()
        sDetermineObjPais()
        If Not IsNothing(mobjPais) Then
            mobjDpto = mobjPais.fobjNuevoDpto
            If Not gobjMensaje.blnHayMensaje Then
                mobjObjetoWin.enuTipoAccion = enuTipoAccionDef.enuNuevoDpto
                sHabiliteControlesNuevos(True)
                sHabiliteTabItems(False)
                sHabiliteDataGrids(False)
                txtEstadoWin.Content = "Creando un nuevo Departamento"
                sMuestreDatos()
                txtIdDptoNuevo.Focus()
            End If
        Else
            GobjMensaje.SRegistreMensaje("No hay un País valido seleccionado!",
                                          EnuSeveridadMen.enuInformacion)
        End If
    End Sub

    Private Sub SCreeCiudad()
        sDetermineObjDpto()
        If Not IsNothing(mobjDpto) Then
            mobjCiudad = mobjDpto.fobjNuevoCiudad
            If Not gobjMensaje.blnHayMensaje Then
                mobjObjetoWin.enuTipoAccion = enuTipoAccionDef.enuNuevoCiud
                sHabiliteControlesNuevos(True)
                sHabiliteTabItems(False)
                sHabiliteDataGrids(False)
                txtEstadoWin.Content = "Creando una nueva Ciudad"
                sMuestreDatos()
                txtIdCiudadNueva.Focus()
            End If
        Else
            GobjMensaje.SRegistreMensaje("No hay un Departamento valido seleccionado!",
                                          EnuSeveridadMen.enuInformacion)
        End If
    End Sub

    Private Sub SCreeBarrio()
        sDetermineObjCiudad()
        If Not IsNothing(mobjCiudad) Then
            mobjBarrio = mobjCiudad.fobjNuevoBarrio
            If Not gobjMensaje.blnHayMensaje Then
                mobjObjetoWin.enuTipoAccion = enuTipoAccionDef.enuNuevoBarr
                sHabiliteControlesNuevos(True)
                sHabiliteTabItems(False)
                sHabiliteDataGrids(False)
                txtEstadoWin.Content = "Creando un nuevo Barrio"
                sMuestreDatos()
                txtNombreBarrioNuevo.Focus()
            End If
        Else
            GobjMensaje.SRegistreMensaje("No hay una Ciudad valida seleccionada!",
                                          EnuSeveridadMen.enuInformacion)
        End If
    End Sub

    Private Sub SModifiquePais()
        sDetermineObjPais()
        If Not IsNothing(mobjPais) Then
            mobjObjetoWin.enuTipoAccion = enuTipoAccionDef.enuModifPais
            sHabiliteControlesNuevos(True)
            sHabiliteTabItems(False)
            sHabiliteDataGrids(False)
            txtEstadoWin.Content = "Modificando País"
            txtNombrePaisNuevo.Focus()
        Else
            GobjMensaje.SRegistreMensaje("No hay seleccionado un Pais para ser modificado!",
                    EnuSeveridadMen.enuInformacion)
        End If
    End Sub

    Private Sub SModifiqueDpto()
        sDetermineObjDpto()
        If Not IsNothing(mobjDpto) Then
            mobjObjetoWin.enuTipoAccion = enuTipoAccionDef.enuModifDpto
            sHabiliteControlesNuevos(True)
            sHabiliteTabItems(False)
            sHabiliteDataGrids(False)
            txtEstadoWin.Content = "Modificando Departamento"
            txtNombreDptoNuevo.Focus()
        Else
            GobjMensaje.SRegistreMensaje("No hay seleccionado un Departamento para ser modificado!",
                    EnuSeveridadMen.enuInformacion)
        End If
    End Sub

    Private Sub SModifiqueCiudad()
        sDetermineObjCiudad()
        If Not IsNothing(mobjCiudad) Then
            mobjObjetoWin.enuTipoAccion = enuTipoAccionDef.enuModifCiud
            sHabiliteControlesNuevos(True)
            sHabiliteTabItems(False)
            sHabiliteDataGrids(False)
            txtEstadoWin.Content = "Modificando Ciudad"
            txtNombreCiudadNueva.Focus()
        Else
            GobjMensaje.SRegistreMensaje("No hay seleccionado una Ciudad para ser modificada!",
                    EnuSeveridadMen.enuInformacion)
        End If
    End Sub

    Private Sub SModifiqueBarrio()
        sDetermineObjBarrio()
        If Not IsNothing(mobjBarrio) Then
            mobjObjetoWin.enuTipoAccion = enuTipoAccionDef.enuModifBarr
            sHabiliteControlesNuevos(True)
            sHabiliteTabItems(False)
            sHabiliteDataGrids(False)
            txtEstadoWin.Content = "Modificando Barrio"
            txtNombreBarrioNuevo.Focus()
        Else
            GobjMensaje.SRegistreMensaje("No hay seleccionado un Barrio para ser modificado!",
                    EnuSeveridadMen.enuInformacion)
        End If
    End Sub

    Private Shared Sub SEliminePais()
        GobjMensaje.SRegistreMensaje("Esta operación solo puede ser llevada a cabo desde el Administrador!",
            EnuSeveridadMen.enuInformacion)
    End Sub

    Private Shared Sub SElimineDpto()
        GobjMensaje.SRegistreMensaje("Esta operación solo puede ser llevada a cabo desde el Administrador!",
            EnuSeveridadMen.enuInformacion)
    End Sub

    Private Shared Sub SElimineCiudad()
        GobjMensaje.SRegistreMensaje("Esta operación solo puede ser llevada a cabo desde el Administrador!",
            EnuSeveridadMen.enuInformacion)
    End Sub

    Private Shared Sub SElimineBarrio()
        GobjMensaje.SRegistreMensaje("Esta operación solo puede ser llevada a cabo desde el Administrador!",
             EnuSeveridadMen.enuInformacion)
    End Sub
#End Region
End Class
