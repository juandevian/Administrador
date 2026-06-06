<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmCentrosUtilidad
    Inherits OPT.OrionP.PanIU.FrmFormInterface

    'Form reemplaza a Dispose para limpiar la lista de componentes.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Requerido por el Diseñador de Windows Forms
    Private components As System.ComponentModel.IContainer

    'NOTA: el Diseñador de Windows Forms necesita el siguiente procedimiento
    'Se puede modificar usando el Diseñador de Windows Forms.  
    'No lo modifique con el editor de código.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmCentrosUtilidad))
        Me.pcbFoto = New System.Windows.Forms.PictureBox()
        Me.tbcCentroUtilidad = New System.Windows.Forms.TabControl()
        Me.tpgGeneral = New System.Windows.Forms.TabPage()
        Me.grbCentroUtilidad = New System.Windows.Forms.GroupBox()
        Me.lblNombreCenUtil = New System.Windows.Forms.Label()
        Me.txtIdCentroUtilidad = New System.Windows.Forms.TextBox()
        Me.txtNombreCenUti = New System.Windows.Forms.TextBox()
        Me.lblIdCentroUtilidad = New System.Windows.Forms.Label()
        Me.txtCarpeta = New System.Windows.Forms.TextBox()
        Me.lblCarpeta = New System.Windows.Forms.Label()
        Me.grbRepresentanteLegal = New System.Windows.Forms.GroupBox()
        Me.txtCargo = New System.Windows.Forms.TextBox()
        Me.lblCargo = New System.Windows.Forms.Label()
        Me.lblNombreRepLegal = New System.Windows.Forms.Label()
        Me.txtNombreRepLegal = New System.Windows.Forms.TextBox()
        Me.lblIdRepLegal = New System.Windows.Forms.Label()
        Me.txtIdRepLegal = New System.Windows.Forms.TextBox()
        Me.grbEmpresa = New System.Windows.Forms.GroupBox()
        Me.txtRazonSocial = New System.Windows.Forms.TextBox()
        Me.lblRazonSocial = New System.Windows.Forms.Label()
        Me.txtIdEmpresa = New System.Windows.Forms.TextBox()
        Me.lblIdEmpresa = New System.Windows.Forms.Label()
        Me.tpgServidorCorreo = New System.Windows.Forms.TabPage()
        Me.lblMinutos = New System.Windows.Forms.Label()
        Me.txtIntervaloTandas = New System.Windows.Forms.TextBox()
        Me.lblIntervaloTandas = New System.Windows.Forms.Label()
        Me.txtMensajesTanda = New System.Windows.Forms.TextBox()
        Me.lblMensajesTanda = New System.Windows.Forms.Label()
        Me.chkHabilitarSSL = New System.Windows.Forms.CheckBox()
        Me.chkRequiereAutent = New System.Windows.Forms.CheckBox()
        Me.txtPuerto = New System.Windows.Forms.TextBox()
        Me.lblPuerto = New System.Windows.Forms.Label()
        Me.txtServidorCorreo = New System.Windows.Forms.TextBox()
        Me.bttEnviarCorreo = New System.Windows.Forms.Button()
        Me.txtContrasena = New System.Windows.Forms.TextBox()
        Me.lblPassword = New System.Windows.Forms.Label()
        Me.txtDireccionCorreo = New System.Windows.Forms.TextBox()
        Me.lblDirCorreoOrigen = New System.Windows.Forms.Label()
        Me.cboServidorDeCorreo = New System.Windows.Forms.ComboBox()
        Me.lblServidorDeCorreo = New System.Windows.Forms.Label()
        Me.lblLogotipo = New System.Windows.Forms.Label()
        Me.pcbFirma = New System.Windows.Forms.PictureBox()
        Me.lblFirma = New System.Windows.Forms.Label()
        Me.ofdFirma = New System.Windows.Forms.OpenFileDialog()
        Me.bttImportarFirma = New System.Windows.Forms.Button()
        CType(Me.pcbFoto, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.tbcCentroUtilidad.SuspendLayout()
        Me.tpgGeneral.SuspendLayout()
        Me.grbCentroUtilidad.SuspendLayout()
        Me.grbRepresentanteLegal.SuspendLayout()
        Me.grbEmpresa.SuspendLayout()
        Me.tpgServidorCorreo.SuspendLayout()
        CType(Me.pcbFirma, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'lblMensajes
        '
        Me.lblMensajes.Location = New System.Drawing.Point(0, 417)
        Me.lblMensajes.Size = New System.Drawing.Size(660, 24)
        Me.lblMensajes.TabIndex = 4
        '
        'pcbFoto
        '
        Me.pcbFoto.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.pcbFoto.Location = New System.Drawing.Point(454, 80)
        Me.pcbFoto.Name = "pcbFoto"
        Me.pcbFoto.Size = New System.Drawing.Size(153, 155)
        Me.pcbFoto.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.pcbFoto.TabIndex = 51
        Me.pcbFoto.TabStop = False
        '
        'tbcCentroUtilidad
        '
        Me.tbcCentroUtilidad.Controls.Add(Me.tpgGeneral)
        Me.tbcCentroUtilidad.Controls.Add(Me.tpgServidorCorreo)
        Me.tbcCentroUtilidad.Location = New System.Drawing.Point(5, 56)
        Me.tbcCentroUtilidad.Name = "tbcCentroUtilidad"
        Me.tbcCentroUtilidad.SelectedIndex = 0
        Me.tbcCentroUtilidad.Size = New System.Drawing.Size(422, 360)
        Me.tbcCentroUtilidad.TabIndex = 2
        '
        'tpgGeneral
        '
        Me.tpgGeneral.Controls.Add(Me.grbCentroUtilidad)
        Me.tpgGeneral.Controls.Add(Me.grbRepresentanteLegal)
        Me.tpgGeneral.Controls.Add(Me.grbEmpresa)
        Me.tpgGeneral.Location = New System.Drawing.Point(4, 29)
        Me.tpgGeneral.Name = "tpgGeneral"
        Me.tpgGeneral.Padding = New System.Windows.Forms.Padding(3)
        Me.tpgGeneral.Size = New System.Drawing.Size(414, 327)
        Me.tpgGeneral.TabIndex = 0
        Me.tpgGeneral.Text = Global.OPT.OrionP.AdminIU.My.Resources.Resources.InfGral
        Me.tpgGeneral.UseVisualStyleBackColor = True
        '
        'grbCentroUtilidad
        '
        Me.grbCentroUtilidad.Controls.Add(Me.lblNombreCenUtil)
        Me.grbCentroUtilidad.Controls.Add(Me.txtIdCentroUtilidad)
        Me.grbCentroUtilidad.Controls.Add(Me.txtNombreCenUti)
        Me.grbCentroUtilidad.Controls.Add(Me.lblIdCentroUtilidad)
        Me.grbCentroUtilidad.Controls.Add(Me.txtCarpeta)
        Me.grbCentroUtilidad.Controls.Add(Me.lblCarpeta)
        Me.grbCentroUtilidad.Location = New System.Drawing.Point(10, 5)
        Me.grbCentroUtilidad.Name = "grbCentroUtilidad"
        Me.grbCentroUtilidad.Size = New System.Drawing.Size(394, 110)
        Me.grbCentroUtilidad.TabIndex = 0
        Me.grbCentroUtilidad.TabStop = False
        Me.grbCentroUtilidad.Text = "Copropiedad"
        '
        'lblNombreCenUtil
        '
        Me.lblNombreCenUtil.AutoSize = True
        Me.lblNombreCenUtil.Location = New System.Drawing.Point(15, 83)
        Me.lblNombreCenUtil.Name = "lblNombreCenUtil"
        Me.lblNombreCenUtil.Size = New System.Drawing.Size(174, 20)
        Me.lblNombreCenUtil.TabIndex = 4
        Me.lblNombreCenUtil.Text = "Nombre Copropiedad"
        '
        'txtIdCentroUtilidad
        '
        Me.txtIdCentroUtilidad.Location = New System.Drawing.Point(170, 50)
        Me.txtIdCentroUtilidad.Name = "txtIdCentroUtilidad"
        Me.txtIdCentroUtilidad.ReadOnly = True
        Me.txtIdCentroUtilidad.Size = New System.Drawing.Size(46, 26)
        Me.txtIdCentroUtilidad.TabIndex = 3
        Me.txtIdCentroUtilidad.TabStop = False
        '
        'txtNombreCenUti
        '
        Me.txtNombreCenUti.Location = New System.Drawing.Point(170, 80)
        Me.txtNombreCenUti.Name = "txtNombreCenUti"
        Me.txtNombreCenUti.Size = New System.Drawing.Size(218, 26)
        Me.txtNombreCenUti.TabIndex = 5
        '
        'lblIdCentroUtilidad
        '
        Me.lblIdCentroUtilidad.AutoSize = True
        Me.lblIdCentroUtilidad.Location = New System.Drawing.Point(15, 53)
        Me.lblIdCentroUtilidad.Name = "lblIdCentroUtilidad"
        Me.lblIdCentroUtilidad.Size = New System.Drawing.Size(136, 20)
        Me.lblIdCentroUtilidad.TabIndex = 2
        Me.lblIdCentroUtilidad.Text = "Id. Copropiedad"
        '
        'txtCarpeta
        '
        Me.txtCarpeta.Location = New System.Drawing.Point(170, 20)
        Me.txtCarpeta.Name = "txtCarpeta"
        Me.txtCarpeta.ReadOnly = True
        Me.txtCarpeta.Size = New System.Drawing.Size(218, 26)
        Me.txtCarpeta.TabIndex = 1
        Me.txtCarpeta.TabStop = False
        '
        'lblCarpeta
        '
        Me.lblCarpeta.AutoSize = True
        Me.lblCarpeta.Location = New System.Drawing.Point(15, 23)
        Me.lblCarpeta.Name = "lblCarpeta"
        Me.lblCarpeta.Size = New System.Drawing.Size(66, 20)
        Me.lblCarpeta.TabIndex = 0
        Me.lblCarpeta.Text = "Carpeta"
        '
        'grbRepresentanteLegal
        '
        Me.grbRepresentanteLegal.Controls.Add(Me.txtCargo)
        Me.grbRepresentanteLegal.Controls.Add(Me.lblCargo)
        Me.grbRepresentanteLegal.Controls.Add(Me.lblNombreRepLegal)
        Me.grbRepresentanteLegal.Controls.Add(Me.txtNombreRepLegal)
        Me.grbRepresentanteLegal.Controls.Add(Me.lblIdRepLegal)
        Me.grbRepresentanteLegal.Controls.Add(Me.txtIdRepLegal)
        Me.grbRepresentanteLegal.Location = New System.Drawing.Point(11, 216)
        Me.grbRepresentanteLegal.Name = "grbRepresentanteLegal"
        Me.grbRepresentanteLegal.Size = New System.Drawing.Size(394, 111)
        Me.grbRepresentanteLegal.TabIndex = 2
        Me.grbRepresentanteLegal.TabStop = False
        Me.grbRepresentanteLegal.Text = "Representante Legal"
        '
        'txtCargo
        '
        Me.txtCargo.Location = New System.Drawing.Point(104, 80)
        Me.txtCargo.Name = "txtCargo"
        Me.txtCargo.Size = New System.Drawing.Size(284, 26)
        Me.txtCargo.TabIndex = 5
        '
        'lblCargo
        '
        Me.lblCargo.AutoSize = True
        Me.lblCargo.Location = New System.Drawing.Point(15, 83)
        Me.lblCargo.Name = "lblCargo"
        Me.lblCargo.Size = New System.Drawing.Size(52, 20)
        Me.lblCargo.TabIndex = 4
        Me.lblCargo.Text = "Cargo"
        '
        'lblNombreRepLegal
        '
        Me.lblNombreRepLegal.AutoSize = True
        Me.lblNombreRepLegal.Location = New System.Drawing.Point(15, 53)
        Me.lblNombreRepLegal.Name = "lblNombreRepLegal"
        Me.lblNombreRepLegal.Size = New System.Drawing.Size(65, 20)
        Me.lblNombreRepLegal.TabIndex = 2
        Me.lblNombreRepLegal.Text = "Nombre"
        '
        'txtNombreRepLegal
        '
        Me.txtNombreRepLegal.Location = New System.Drawing.Point(104, 50)
        Me.txtNombreRepLegal.Name = "txtNombreRepLegal"
        Me.txtNombreRepLegal.ReadOnly = True
        Me.txtNombreRepLegal.Size = New System.Drawing.Size(284, 26)
        Me.txtNombreRepLegal.TabIndex = 3
        Me.txtNombreRepLegal.TabStop = False
        '
        'lblIdRepLegal
        '
        Me.lblIdRepLegal.AutoSize = True
        Me.lblIdRepLegal.Location = New System.Drawing.Point(15, 23)
        Me.lblIdRepLegal.Name = "lblIdRepLegal"
        Me.lblIdRepLegal.Size = New System.Drawing.Size(103, 20)
        Me.lblIdRepLegal.TabIndex = 0
        Me.lblIdRepLegal.Text = "Identificación"
        '
        'txtIdRepLegal
        '
        Me.txtIdRepLegal.Location = New System.Drawing.Point(104, 20)
        Me.txtIdRepLegal.Name = "txtIdRepLegal"
        Me.txtIdRepLegal.Size = New System.Drawing.Size(112, 26)
        Me.txtIdRepLegal.TabIndex = 1
        '
        'grbEmpresa
        '
        Me.grbEmpresa.Controls.Add(Me.txtRazonSocial)
        Me.grbEmpresa.Controls.Add(Me.lblRazonSocial)
        Me.grbEmpresa.Controls.Add(Me.txtIdEmpresa)
        Me.grbEmpresa.Controls.Add(Me.lblIdEmpresa)
        Me.grbEmpresa.Location = New System.Drawing.Point(11, 125)
        Me.grbEmpresa.Name = "grbEmpresa"
        Me.grbEmpresa.Size = New System.Drawing.Size(394, 80)
        Me.grbEmpresa.TabIndex = 1
        Me.grbEmpresa.TabStop = False
        Me.grbEmpresa.Text = "La Empresa"
        '
        'txtRazonSocial
        '
        Me.txtRazonSocial.Location = New System.Drawing.Point(104, 50)
        Me.txtRazonSocial.Name = "txtRazonSocial"
        Me.txtRazonSocial.ReadOnly = True
        Me.txtRazonSocial.Size = New System.Drawing.Size(284, 26)
        Me.txtRazonSocial.TabIndex = 3
        Me.txtRazonSocial.TabStop = False
        '
        'lblRazonSocial
        '
        Me.lblRazonSocial.AutoSize = True
        Me.lblRazonSocial.Location = New System.Drawing.Point(15, 53)
        Me.lblRazonSocial.Name = "lblRazonSocial"
        Me.lblRazonSocial.Size = New System.Drawing.Size(103, 20)
        Me.lblRazonSocial.TabIndex = 2
        Me.lblRazonSocial.Text = "Razón Social"
        '
        'txtIdEmpresa
        '
        Me.txtIdEmpresa.Location = New System.Drawing.Point(104, 20)
        Me.txtIdEmpresa.Name = "txtIdEmpresa"
        Me.txtIdEmpresa.Size = New System.Drawing.Size(112, 26)
        Me.txtIdEmpresa.TabIndex = 1
        '
        'lblIdEmpresa
        '
        Me.lblIdEmpresa.AutoSize = True
        Me.lblIdEmpresa.Location = New System.Drawing.Point(15, 23)
        Me.lblIdEmpresa.Name = "lblIdEmpresa"
        Me.lblIdEmpresa.Size = New System.Drawing.Size(103, 20)
        Me.lblIdEmpresa.TabIndex = 0
        Me.lblIdEmpresa.Text = "Identificación"
        '
        'tpgServidorCorreo
        '
        Me.tpgServidorCorreo.Controls.Add(Me.lblMinutos)
        Me.tpgServidorCorreo.Controls.Add(Me.txtIntervaloTandas)
        Me.tpgServidorCorreo.Controls.Add(Me.lblIntervaloTandas)
        Me.tpgServidorCorreo.Controls.Add(Me.txtMensajesTanda)
        Me.tpgServidorCorreo.Controls.Add(Me.lblMensajesTanda)
        Me.tpgServidorCorreo.Controls.Add(Me.chkHabilitarSSL)
        Me.tpgServidorCorreo.Controls.Add(Me.chkRequiereAutent)
        Me.tpgServidorCorreo.Controls.Add(Me.txtPuerto)
        Me.tpgServidorCorreo.Controls.Add(Me.lblPuerto)
        Me.tpgServidorCorreo.Controls.Add(Me.txtServidorCorreo)
        Me.tpgServidorCorreo.Controls.Add(Me.bttEnviarCorreo)
        Me.tpgServidorCorreo.Controls.Add(Me.txtContrasena)
        Me.tpgServidorCorreo.Controls.Add(Me.lblPassword)
        Me.tpgServidorCorreo.Controls.Add(Me.txtDireccionCorreo)
        Me.tpgServidorCorreo.Controls.Add(Me.lblDirCorreoOrigen)
        Me.tpgServidorCorreo.Controls.Add(Me.cboServidorDeCorreo)
        Me.tpgServidorCorreo.Controls.Add(Me.lblServidorDeCorreo)
        Me.tpgServidorCorreo.Location = New System.Drawing.Point(4, 29)
        Me.tpgServidorCorreo.Name = "tpgServidorCorreo"
        Me.tpgServidorCorreo.Size = New System.Drawing.Size(414, 327)
        Me.tpgServidorCorreo.TabIndex = 2
        Me.tpgServidorCorreo.Text = Global.OPT.OrionP.AdminIU.My.Resources.Resources.CtaCorreo
        Me.tpgServidorCorreo.UseVisualStyleBackColor = True
        '
        'lblMinutos
        '
        Me.lblMinutos.AutoSize = True
        Me.lblMinutos.Location = New System.Drawing.Point(185, 269)
        Me.lblMinutos.Name = "lblMinutos"
        Me.lblMinutos.Size = New System.Drawing.Size(65, 20)
        Me.lblMinutos.TabIndex = 17
        Me.lblMinutos.Text = "minutos"
        '
        'txtIntervaloTandas
        '
        Me.txtIntervaloTandas.Location = New System.Drawing.Point(140, 265)
        Me.txtIntervaloTandas.Name = "txtIntervaloTandas"
        Me.txtIntervaloTandas.Size = New System.Drawing.Size(35, 26)
        Me.txtIntervaloTandas.TabIndex = 16
        Me.txtIntervaloTandas.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'lblIntervaloTandas
        '
        Me.lblIntervaloTandas.AutoSize = True
        Me.lblIntervaloTandas.Location = New System.Drawing.Point(19, 269)
        Me.lblIntervaloTandas.Name = "lblIntervaloTandas"
        Me.lblIntervaloTandas.Size = New System.Drawing.Size(168, 20)
        Me.lblIntervaloTandas.TabIndex = 15
        Me.lblIntervaloTandas.Text = "Intervalo entre Tandas"
        '
        'txtMensajesTanda
        '
        Me.txtMensajesTanda.Location = New System.Drawing.Point(140, 235)
        Me.txtMensajesTanda.Name = "txtMensajesTanda"
        Me.txtMensajesTanda.Size = New System.Drawing.Size(35, 26)
        Me.txtMensajesTanda.TabIndex = 14
        Me.txtMensajesTanda.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'lblMensajesTanda
        '
        Me.lblMensajesTanda.AutoSize = True
        Me.lblMensajesTanda.Location = New System.Drawing.Point(19, 239)
        Me.lblMensajesTanda.Name = "lblMensajesTanda"
        Me.lblMensajesTanda.Size = New System.Drawing.Size(153, 20)
        Me.lblMensajesTanda.TabIndex = 13
        Me.lblMensajesTanda.Text = "Mensajes por Tanda"
        '
        'chkHabilitarSSL
        '
        Me.chkHabilitarSSL.AutoSize = True
        Me.chkHabilitarSSL.Location = New System.Drawing.Point(20, 213)
        Me.chkHabilitarSSL.Name = "chkHabilitarSSL"
        Me.chkHabilitarSSL.Size = New System.Drawing.Size(161, 24)
        Me.chkHabilitarSSL.TabIndex = 12
        Me.chkHabilitarSSL.Text = Global.OPT.OrionP.AdminIU.My.Resources.Resources.HabilitarTLS_SSL
        Me.chkHabilitarSSL.UseVisualStyleBackColor = True
        '
        'chkRequiereAutent
        '
        Me.chkRequiereAutent.AutoSize = True
        Me.chkRequiereAutent.Location = New System.Drawing.Point(20, 149)
        Me.chkRequiereAutent.Name = "chkRequiereAutent"
        Me.chkRequiereAutent.Size = New System.Drawing.Size(201, 24)
        Me.chkRequiereAutent.TabIndex = 7
        Me.chkRequiereAutent.Text = Global.OPT.OrionP.AdminIU.My.Resources.Resources.ReqAutenticacion
        Me.chkRequiereAutent.UseVisualStyleBackColor = True
        '
        'txtPuerto
        '
        Me.txtPuerto.Location = New System.Drawing.Point(140, 75)
        Me.txtPuerto.Name = "txtPuerto"
        Me.txtPuerto.Size = New System.Drawing.Size(35, 26)
        Me.txtPuerto.TabIndex = 4
        '
        'lblPuerto
        '
        Me.lblPuerto.AutoSize = True
        Me.lblPuerto.Location = New System.Drawing.Point(20, 79)
        Me.lblPuerto.Name = "lblPuerto"
        Me.lblPuerto.Size = New System.Drawing.Size(56, 20)
        Me.lblPuerto.TabIndex = 3
        Me.lblPuerto.Text = "Puerto"
        '
        'txtServidorCorreo
        '
        Me.txtServidorCorreo.Location = New System.Drawing.Point(140, 45)
        Me.txtServidorCorreo.Name = "txtServidorCorreo"
        Me.txtServidorCorreo.Size = New System.Drawing.Size(186, 26)
        Me.txtServidorCorreo.TabIndex = 2
        '
        'bttEnviarCorreo
        '
        Me.bttEnviarCorreo.Location = New System.Drawing.Point(20, 300)
        Me.bttEnviarCorreo.Name = "bttEnviarCorreo"
        Me.bttEnviarCorreo.Size = New System.Drawing.Size(145, 23)
        Me.bttEnviarCorreo.TabIndex = 20
        Me.bttEnviarCorreo.Text = Global.OPT.OrionP.AdminIU.My.Resources.Resources.EnvCorreoPrueba
        Me.bttEnviarCorreo.UseVisualStyleBackColor = True
        '
        'txtContrasena
        '
        Me.txtContrasena.Location = New System.Drawing.Point(286, 173)
        Me.txtContrasena.Name = "txtContrasena"
        Me.txtContrasena.PasswordChar = Global.Microsoft.VisualBasic.ChrW(42)
        Me.txtContrasena.Size = New System.Drawing.Size(114, 26)
        Me.txtContrasena.TabIndex = 11
        Me.txtContrasena.UseSystemPasswordChar = True
        '
        'lblPassword
        '
        Me.lblPassword.AutoSize = True
        Me.lblPassword.Location = New System.Drawing.Point(120, 177)
        Me.lblPassword.Name = "lblPassword"
        Me.lblPassword.Size = New System.Drawing.Size(92, 20)
        Me.lblPassword.TabIndex = 10
        Me.lblPassword.Text = "Contraseña"
        '
        'txtDireccionCorreo
        '
        Me.txtDireccionCorreo.Location = New System.Drawing.Point(140, 105)
        Me.txtDireccionCorreo.Name = "txtDireccionCorreo"
        Me.txtDireccionCorreo.Size = New System.Drawing.Size(260, 26)
        Me.txtDireccionCorreo.TabIndex = 6
        '
        'lblDirCorreoOrigen
        '
        Me.lblDirCorreoOrigen.AutoSize = True
        Me.lblDirCorreoOrigen.Location = New System.Drawing.Point(20, 109)
        Me.lblDirCorreoOrigen.Name = "lblDirCorreoOrigen"
        Me.lblDirCorreoOrigen.Size = New System.Drawing.Size(119, 20)
        Me.lblDirCorreoOrigen.TabIndex = 5
        Me.lblDirCorreoOrigen.Text = "eMail de Origen"
        '
        'cboServidorDeCorreo
        '
        Me.cboServidorDeCorreo.FormattingEnabled = True
        Me.cboServidorDeCorreo.Location = New System.Drawing.Point(140, 20)
        Me.cboServidorDeCorreo.Name = "cboServidorDeCorreo"
        Me.cboServidorDeCorreo.Size = New System.Drawing.Size(186, 28)
        Me.cboServidorDeCorreo.TabIndex = 1
        '
        'lblServidorDeCorreo
        '
        Me.lblServidorDeCorreo.AutoSize = True
        Me.lblServidorDeCorreo.Location = New System.Drawing.Point(20, 24)
        Me.lblServidorDeCorreo.Name = "lblServidorDeCorreo"
        Me.lblServidorDeCorreo.Size = New System.Drawing.Size(141, 20)
        Me.lblServidorDeCorreo.TabIndex = 0
        Me.lblServidorDeCorreo.Text = "Servidor de Correo"
        '
        'lblLogotipo
        '
        Me.lblLogotipo.AutoSize = True
        Me.lblLogotipo.Location = New System.Drawing.Point(454, 60)
        Me.lblLogotipo.Name = "lblLogotipo"
        Me.lblLogotipo.Size = New System.Drawing.Size(71, 20)
        Me.lblLogotipo.TabIndex = 3
        Me.lblLogotipo.Text = "Logotipo"
        '
        'pcbFirma
        '
        Me.pcbFirma.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pcbFirma.Location = New System.Drawing.Point(454, 282)
        Me.pcbFirma.Name = "pcbFirma"
        Me.pcbFirma.Size = New System.Drawing.Size(168, 63)
        Me.pcbFirma.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.pcbFirma.TabIndex = 102
        Me.pcbFirma.TabStop = False
        '
        'lblFirma
        '
        Me.lblFirma.AutoSize = True
        Me.lblFirma.Location = New System.Drawing.Point(454, 264)
        Me.lblFirma.Name = "lblFirma"
        Me.lblFirma.Size = New System.Drawing.Size(203, 20)
        Me.lblFirma.TabIndex = 103
        Me.lblFirma.Text = "Firma Representante Legal"
        '
        'ofdFirma
        '
        Me.ofdFirma.FileName = "OpenFileDialog1"
        '
        'bttImportarFirma
        '
        Me.bttImportarFirma.Location = New System.Drawing.Point(454, 352)
        Me.bttImportarFirma.Name = "bttImportarFirma"
        Me.bttImportarFirma.Size = New System.Drawing.Size(106, 28)
        Me.bttImportarFirma.TabIndex = 104
        Me.bttImportarFirma.Text = Global.OPT.OrionP.AdminIU.My.Resources.Resources.ImpFirma
        Me.bttImportarFirma.UseVisualStyleBackColor = True
        '
        'FrmCentrosUtilidad
        '
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Inherit
        Me.ClientSize = New System.Drawing.Size(660, 441)
        Me.Controls.Add(Me.bttImportarFirma)
        Me.Controls.Add(Me.lblFirma)
        Me.Controls.Add(Me.pcbFirma)
        Me.Controls.Add(Me.lblLogotipo)
        Me.Controls.Add(Me.tbcCentroUtilidad)
        Me.Controls.Add(Me.pcbFoto)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Location = New System.Drawing.Point(0, 0)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmCentrosUtilidad"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Text = "Centros de Utilidad"
        Me.WindowState = System.Windows.Forms.FormWindowState.Normal
        Me.Controls.SetChildIndex(Me.pcbFoto, 0)
        Me.Controls.SetChildIndex(Me.lblMensajes, 0)
        Me.Controls.SetChildIndex(Me.tbcCentroUtilidad, 0)
        Me.Controls.SetChildIndex(Me.lblLogotipo, 0)
        Me.Controls.SetChildIndex(Me.pcbFirma, 0)
        Me.Controls.SetChildIndex(Me.lblFirma, 0)
        Me.Controls.SetChildIndex(Me.bttImportarFirma, 0)
        CType(Me.pcbFoto, System.ComponentModel.ISupportInitialize).EndInit()
        Me.tbcCentroUtilidad.ResumeLayout(False)
        Me.tpgGeneral.ResumeLayout(False)
        Me.grbCentroUtilidad.ResumeLayout(False)
        Me.grbCentroUtilidad.PerformLayout()
        Me.grbRepresentanteLegal.ResumeLayout(False)
        Me.grbRepresentanteLegal.PerformLayout()
        Me.grbEmpresa.ResumeLayout(False)
        Me.grbEmpresa.PerformLayout()
        Me.tpgServidorCorreo.ResumeLayout(False)
        Me.tpgServidorCorreo.PerformLayout()
        CType(Me.pcbFirma, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents pcbFoto As System.Windows.Forms.PictureBox
    Friend WithEvents tbcCentroUtilidad As System.Windows.Forms.TabControl
    Friend WithEvents tpgGeneral As System.Windows.Forms.TabPage
    Friend WithEvents grbRepresentanteLegal As System.Windows.Forms.GroupBox
    Friend WithEvents lblNombreRepLegal As System.Windows.Forms.Label
    Friend WithEvents txtNombreRepLegal As System.Windows.Forms.TextBox
    Friend WithEvents lblIdRepLegal As System.Windows.Forms.Label
    Friend WithEvents txtIdRepLegal As System.Windows.Forms.TextBox
    Private WithEvents grbEmpresa As System.Windows.Forms.GroupBox
    Friend WithEvents txtRazonSocial As System.Windows.Forms.TextBox
    Friend WithEvents lblRazonSocial As System.Windows.Forms.Label
    Friend WithEvents txtIdEmpresa As System.Windows.Forms.TextBox
    Private WithEvents lblIdEmpresa As System.Windows.Forms.Label
    Friend WithEvents grbCentroUtilidad As System.Windows.Forms.GroupBox
    Friend WithEvents lblNombreCenUtil As System.Windows.Forms.Label
    Friend WithEvents txtIdCentroUtilidad As System.Windows.Forms.TextBox
    Friend WithEvents txtNombreCenUti As System.Windows.Forms.TextBox
    Friend WithEvents lblIdCentroUtilidad As System.Windows.Forms.Label
    Friend WithEvents txtCarpeta As System.Windows.Forms.TextBox
    Friend WithEvents lblCarpeta As System.Windows.Forms.Label
    Friend WithEvents lblLogotipo As System.Windows.Forms.Label
    Friend WithEvents tpgServidorCorreo As System.Windows.Forms.TabPage
    Friend WithEvents txtContrasena As System.Windows.Forms.TextBox
    Friend WithEvents lblPassword As System.Windows.Forms.Label
    Friend WithEvents txtUsuario As System.Windows.Forms.TextBox
    'Friend WithEvents lblUsuario As System.Windows.Forms.Label
    Friend WithEvents txtDireccionCorreo As System.Windows.Forms.TextBox
    Friend WithEvents lblDirCorreoOrigen As System.Windows.Forms.Label
    Friend WithEvents cboServidorDeCorreo As System.Windows.Forms.ComboBox
    Friend WithEvents lblServidorDeCorreo As System.Windows.Forms.Label
    Friend WithEvents bttEnviarCorreo As System.Windows.Forms.Button
    Friend WithEvents pcbFirma As System.Windows.Forms.PictureBox
    Friend WithEvents lblFirma As System.Windows.Forms.Label
    Friend WithEvents ofdFirma As System.Windows.Forms.OpenFileDialog
    Friend WithEvents bttImportarFirma As System.Windows.Forms.Button
    Friend WithEvents txtPuerto As System.Windows.Forms.TextBox
    Friend WithEvents lblPuerto As System.Windows.Forms.Label
    Friend WithEvents txtServidorCorreo As System.Windows.Forms.TextBox
    Friend WithEvents chkRequiereAutent As System.Windows.Forms.CheckBox
    Friend WithEvents chkHabilitarSSL As System.Windows.Forms.CheckBox
    Friend WithEvents txtIntervaloTandas As System.Windows.Forms.TextBox
    Friend WithEvents lblIntervaloTandas As System.Windows.Forms.Label
    Friend WithEvents txtMensajesTanda As System.Windows.Forms.TextBox
    Friend WithEvents lblMensajesTanda As System.Windows.Forms.Label
    Friend WithEvents lblMinutos As System.Windows.Forms.Label
    Friend WithEvents txtCargo As System.Windows.Forms.TextBox
    Friend WithEvents lblCargo As System.Windows.Forms.Label
End Class
