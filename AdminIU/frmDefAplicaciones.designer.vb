<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmDefAplicaciones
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmDefAplicaciones))
        Me.txtIdAplicacion = New System.Windows.Forms.TextBox()
        Me.lblIdAplicacion = New System.Windows.Forms.Label()
        Me.lblNombre = New System.Windows.Forms.Label()
        Me.txtNombre = New System.Windows.Forms.TextBox()
        Me.lblEdicion = New System.Windows.Forms.Label()
        Me.txtEdicion = New System.Windows.Forms.TextBox()
        Me.lblTipoLicenciamiento = New System.Windows.Forms.Label()
        Me.cboTipoLicenciamiento = New System.Windows.Forms.ComboBox()
        Me.lblPrefijoApp = New System.Windows.Forms.Label()
        Me.lblPrefijoEdicion = New System.Windows.Forms.Label()
        Me.TxtPrefijoApp = New System.Windows.Forms.TextBox()
        Me.txtPrefijoEdicion = New System.Windows.Forms.TextBox()
        Me.lblPrefijoTablas = New System.Windows.Forms.Label()
        Me.txtPrefijoTablas = New System.Windows.Forms.TextBox()
        Me.chkUsaCarpetas = New System.Windows.Forms.CheckBox()
        Me.SuspendLayout()
        '
        'lblMensajes
        '
        Me.lblMensajes.Location = New System.Drawing.Point(0, 171)
        Me.lblMensajes.Size = New System.Drawing.Size(686, 24)
        '
        'txtIdAplicacion
        '
        Me.txtIdAplicacion.Location = New System.Drawing.Point(267, 60)
        Me.txtIdAplicacion.Margin = New System.Windows.Forms.Padding(2)
        Me.txtIdAplicacion.MaxLength = 3
        Me.txtIdAplicacion.Name = "txtIdAplicacion"
        Me.txtIdAplicacion.ReadOnly = True
        Me.txtIdAplicacion.Size = New System.Drawing.Size(45, 26)
        Me.txtIdAplicacion.TabIndex = 3
        '
        'lblIdAplicacion
        '
        Me.lblIdAplicacion.AutoSize = True
        Me.lblIdAplicacion.Location = New System.Drawing.Point(38, 63)
        Me.lblIdAplicacion.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.lblIdAplicacion.Name = "lblIdAplicacion"
        Me.lblIdAplicacion.Size = New System.Drawing.Size(27, 20)
        Me.lblIdAplicacion.TabIndex = 2
        Me.lblIdAplicacion.Text = My.Resources.Id
        '
        'lblNombre
        '
        Me.lblNombre.AutoSize = True
        Me.lblNombre.Location = New System.Drawing.Point(38, 98)
        Me.lblNombre.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.lblNombre.Name = "lblNombre"
        Me.lblNombre.Size = New System.Drawing.Size(65, 20)
        Me.lblNombre.TabIndex = 4
        Me.lblNombre.Text = My.Resources.Nombre
        '
        'txtNombre
        '
        Me.txtNombre.Location = New System.Drawing.Point(172, 95)
        Me.txtNombre.Margin = New System.Windows.Forms.Padding(2)
        Me.txtNombre.MaxLength = 20
        Me.txtNombre.Name = "txtNombre"
        Me.txtNombre.ReadOnly = True
        Me.txtNombre.Size = New System.Drawing.Size(140, 26)
        Me.txtNombre.TabIndex = 5
        '
        'lblEdicion
        '
        Me.lblEdicion.AutoSize = True
        Me.lblEdicion.Location = New System.Drawing.Point(38, 133)
        Me.lblEdicion.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.lblEdicion.Name = "lblEdicion"
        Me.lblEdicion.Size = New System.Drawing.Size(61, 20)
        Me.lblEdicion.TabIndex = 6
        Me.lblEdicion.Text = My.Resources.Edicion
        '
        'txtEdicion
        '
        Me.txtEdicion.Location = New System.Drawing.Point(153, 130)
        Me.txtEdicion.Margin = New System.Windows.Forms.Padding(2)
        Me.txtEdicion.MaxLength = 20
        Me.txtEdicion.Name = "txtEdicion"
        Me.txtEdicion.ReadOnly = True
        Me.txtEdicion.Size = New System.Drawing.Size(159, 26)
        Me.txtEdicion.TabIndex = 7
        '
        'lblTipoLicenciamiento
        '
        Me.lblTipoLicenciamiento.AutoSize = True
        Me.lblTipoLicenciamiento.Location = New System.Drawing.Point(38, 168)
        Me.lblTipoLicenciamiento.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.lblTipoLicenciamiento.Name = "lblTipoLicenciamiento"
        Me.lblTipoLicenciamiento.Size = New System.Drawing.Size(115, 20)
        Me.lblTipoLicenciamiento.TabIndex = 8
        Me.lblTipoLicenciamiento.Text = My.Resources.Licenciamiento
        '
        'cboTipoLicenciamiento
        '
        Me.cboTipoLicenciamiento.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboTipoLicenciamiento.FormattingEnabled = True
        Me.cboTipoLicenciamiento.Location = New System.Drawing.Point(156, 165)
        Me.cboTipoLicenciamiento.Margin = New System.Windows.Forms.Padding(2)
        Me.cboTipoLicenciamiento.Name = "cboTipoLicenciamiento"
        Me.cboTipoLicenciamiento.Size = New System.Drawing.Size(156, 28)
        Me.cboTipoLicenciamiento.TabIndex = 9
        '
        'lblPrefijoApp
        '
        Me.lblPrefijoApp.AutoSize = True
        Me.lblPrefijoApp.Location = New System.Drawing.Point(384, 63)
        Me.lblPrefijoApp.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.lblPrefijoApp.Name = "lblPrefijoApp"
        Me.lblPrefijoApp.Size = New System.Drawing.Size(191, 20)
        Me.lblPrefijoApp.TabIndex = 10
        Me.lblPrefijoApp.Text = My.Resources.PrefLicenciaApp
        '
        'lblPrefijoEdicion
        '
        Me.lblPrefijoEdicion.AutoSize = True
        Me.lblPrefijoEdicion.Location = New System.Drawing.Point(384, 98)
        Me.lblPrefijoEdicion.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.lblPrefijoEdicion.Name = "lblPrefijoEdicion"
        Me.lblPrefijoEdicion.Size = New System.Drawing.Size(171, 20)
        Me.lblPrefijoEdicion.TabIndex = 12
        Me.lblPrefijoEdicion.Text = My.Resources.PrefLicenciaEdicion
        '
        'TxtPrefijoApp
        '
        Me.TxtPrefijoApp.Location = New System.Drawing.Point(609, 60)
        Me.TxtPrefijoApp.Margin = New System.Windows.Forms.Padding(2)
        Me.TxtPrefijoApp.MaxLength = 3
        Me.TxtPrefijoApp.Name = "TxtPrefijoApp"
        Me.TxtPrefijoApp.ReadOnly = True
        Me.TxtPrefijoApp.Size = New System.Drawing.Size(45, 26)
        Me.TxtPrefijoApp.TabIndex = 11
        '
        'txtPrefijoEdicion
        '
        Me.txtPrefijoEdicion.Location = New System.Drawing.Point(609, 95)
        Me.txtPrefijoEdicion.Margin = New System.Windows.Forms.Padding(2)
        Me.txtPrefijoEdicion.MaxLength = 2
        Me.txtPrefijoEdicion.Name = "txtPrefijoEdicion"
        Me.txtPrefijoEdicion.ReadOnly = True
        Me.txtPrefijoEdicion.Size = New System.Drawing.Size(45, 26)
        Me.txtPrefijoEdicion.TabIndex = 13
        '
        'lblPrefijoTablas
        '
        Me.lblPrefijoTablas.AutoSize = True
        Me.lblPrefijoTablas.Location = New System.Drawing.Point(384, 133)
        Me.lblPrefijoTablas.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.lblPrefijoTablas.Name = "lblPrefijoTablas"
        Me.lblPrefijoTablas.Size = New System.Drawing.Size(131, 20)
        Me.lblPrefijoTablas.TabIndex = 14
        Me.lblPrefijoTablas.Text = My.Resources.PrefTablasBD
        '
        'txtPrefijoTablas
        '
        Me.txtPrefijoTablas.Location = New System.Drawing.Point(609, 130)
        Me.txtPrefijoTablas.Margin = New System.Windows.Forms.Padding(2)
        Me.txtPrefijoTablas.MaxLength = 3
        Me.txtPrefijoTablas.Name = "txtPrefijoTablas"
        Me.txtPrefijoTablas.ReadOnly = True
        Me.txtPrefijoTablas.Size = New System.Drawing.Size(45, 26)
        Me.txtPrefijoTablas.TabIndex = 15
        '
        'chkUsaCarpetas
        '
        Me.chkUsaCarpetas.CheckAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.chkUsaCarpetas.Location = New System.Drawing.Point(384, 163)
        Me.chkUsaCarpetas.Name = "chkUsaCarpetas"
        Me.chkUsaCarpetas.Size = New System.Drawing.Size(270, 24)
        Me.chkUsaCarpetas.TabIndex = 102
        Me.chkUsaCarpetas.Text = Global.OPT.OrionP.AdminIU.My.Resources.Resources.UsaCarpetas
        Me.chkUsaCarpetas.UseVisualStyleBackColor = True
        '
        'frmDefAplicaciones
        '
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None
        Me.ClientSize = New System.Drawing.Size(686, 195)
        Me.Controls.Add(Me.chkUsaCarpetas)
        Me.Controls.Add(Me.txtPrefijoTablas)
        Me.Controls.Add(Me.lblPrefijoTablas)
        Me.Controls.Add(Me.txtPrefijoEdicion)
        Me.Controls.Add(Me.TxtPrefijoApp)
        Me.Controls.Add(Me.lblPrefijoEdicion)
        Me.Controls.Add(Me.lblPrefijoApp)
        Me.Controls.Add(Me.cboTipoLicenciamiento)
        Me.Controls.Add(Me.lblTipoLicenciamiento)
        Me.Controls.Add(Me.txtEdicion)
        Me.Controls.Add(Me.lblEdicion)
        Me.Controls.Add(Me.txtNombre)
        Me.Controls.Add(Me.lblNombre)
        Me.Controls.Add(Me.lblIdAplicacion)
        Me.Controls.Add(Me.txtIdAplicacion)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Location = New System.Drawing.Point(0, 0)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "frmDefAplicaciones"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Text = My.Resources.DefApp
        Me.WindowState = System.Windows.Forms.FormWindowState.Normal
        Me.Controls.SetChildIndex(Me.lblMensajes, 0)
        Me.Controls.SetChildIndex(Me.txtIdAplicacion, 0)
        Me.Controls.SetChildIndex(Me.lblIdAplicacion, 0)
        Me.Controls.SetChildIndex(Me.lblNombre, 0)
        Me.Controls.SetChildIndex(Me.txtNombre, 0)
        Me.Controls.SetChildIndex(Me.lblEdicion, 0)
        Me.Controls.SetChildIndex(Me.txtEdicion, 0)
        Me.Controls.SetChildIndex(Me.lblTipoLicenciamiento, 0)
        Me.Controls.SetChildIndex(Me.cboTipoLicenciamiento, 0)
        Me.Controls.SetChildIndex(Me.lblPrefijoApp, 0)
        Me.Controls.SetChildIndex(Me.lblPrefijoEdicion, 0)
        Me.Controls.SetChildIndex(Me.TxtPrefijoApp, 0)
        Me.Controls.SetChildIndex(Me.txtPrefijoEdicion, 0)
        Me.Controls.SetChildIndex(Me.lblPrefijoTablas, 0)
        Me.Controls.SetChildIndex(Me.txtPrefijoTablas, 0)
        Me.Controls.SetChildIndex(Me.chkUsaCarpetas, 0)
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents txtIdAplicacion As System.Windows.Forms.TextBox
    Friend WithEvents lblIdAplicacion As System.Windows.Forms.Label
    Friend WithEvents lblNombre As System.Windows.Forms.Label
    Friend WithEvents txtNombre As System.Windows.Forms.TextBox
    Friend WithEvents lblEdicion As System.Windows.Forms.Label
    Friend WithEvents txtEdicion As System.Windows.Forms.TextBox
    Friend WithEvents lblTipoLicenciamiento As System.Windows.Forms.Label
    Friend WithEvents cboTipoLicenciamiento As System.Windows.Forms.ComboBox
    Friend WithEvents lblPrefijoApp As System.Windows.Forms.Label
    Friend WithEvents lblPrefijoEdicion As System.Windows.Forms.Label
    Friend WithEvents TxtPrefijoApp As System.Windows.Forms.TextBox
    Friend WithEvents txtPrefijoEdicion As System.Windows.Forms.TextBox
    Friend WithEvents lblPrefijoTablas As System.Windows.Forms.Label
    Friend WithEvents txtPrefijoTablas As System.Windows.Forms.TextBox
    Friend WithEvents chkUsaCarpetas As System.Windows.Forms.CheckBox
End Class
