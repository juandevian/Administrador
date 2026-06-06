<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmCuentasContabilidad
    Inherits OPT.OrionP.PanIU.frmFormInterface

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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmCuentasContabilidad))
        Me.dgvCuentasCont = New System.Windows.Forms.DataGridView()
        Me.grbUbicacion = New System.Windows.Forms.GroupBox()
        Me.lblCarpeta = New System.Windows.Forms.Label()
        Me.txtCarpeta = New System.Windows.Forms.TextBox()
        Me.txtNombreCta = New System.Windows.Forms.TextBox()
        Me.lblNombre = New System.Windows.Forms.Label()
        Me.txtIdCuenta = New System.Windows.Forms.TextBox()
        Me.lblIdCuenta = New System.Windows.Forms.Label()
        CType(Me.dgvCuentasCont, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.grbUbicacion.SuspendLayout()
        Me.SuspendLayout()
        '
        'lblMensajes
        '
        Me.lblMensajes.Location = New System.Drawing.Point(0, 429)
        Me.lblMensajes.Size = New System.Drawing.Size(581, 24)
        Me.lblMensajes.TabIndex = 13
        '
        'dgvCuentasCont
        '
        Me.dgvCuentasCont.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvCuentasCont.Location = New System.Drawing.Point(28, 148)
        Me.dgvCuentasCont.Margin = New System.Windows.Forms.Padding(2)
        Me.dgvCuentasCont.Name = "dgvCuentasCont"
        Me.dgvCuentasCont.RowHeadersVisible = False
        Me.dgvCuentasCont.RowTemplate.Height = 24
        Me.dgvCuentasCont.Size = New System.Drawing.Size(519, 303)
        Me.dgvCuentasCont.TabIndex = 7
        Me.dgvCuentasCont.TabStop = False
        '
        'grbUbicacion
        '
        Me.grbUbicacion.Controls.Add(Me.lblCarpeta)
        Me.grbUbicacion.Controls.Add(Me.txtCarpeta)
        Me.grbUbicacion.Location = New System.Drawing.Point(15, 55)
        Me.grbUbicacion.Name = "grbUbicacion"
        Me.grbUbicacion.Size = New System.Drawing.Size(555, 46)
        Me.grbUbicacion.TabIndex = 0
        Me.grbUbicacion.TabStop = False
        Me.grbUbicacion.Text = My.Resources.Ubicacion
        '
        'lblCarpeta
        '
        Me.lblCarpeta.AutoSize = True
        Me.lblCarpeta.Location = New System.Drawing.Point(15, 18)
        Me.lblCarpeta.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.lblCarpeta.Name = "lblCarpeta"
        Me.lblCarpeta.Size = New System.Drawing.Size(66, 20)
        Me.lblCarpeta.TabIndex = 1
        Me.lblCarpeta.Text = My.Resources.Carpeta
        '
        'txtCarpeta
        '
        Me.txtCarpeta.Location = New System.Drawing.Point(130, 15)
        Me.txtCarpeta.Margin = New System.Windows.Forms.Padding(2)
        Me.txtCarpeta.MaxLength = 30
        Me.txtCarpeta.Name = "txtCarpeta"
        Me.txtCarpeta.ReadOnly = True
        Me.txtCarpeta.Size = New System.Drawing.Size(419, 26)
        Me.txtCarpeta.TabIndex = 2
        Me.txtCarpeta.TabStop = False
        '
        'txtNombreCta
        '
        Me.txtNombreCta.Location = New System.Drawing.Point(282, 110)
        Me.txtNombreCta.Name = "txtNombreCta"
        Me.txtNombreCta.Size = New System.Drawing.Size(260, 26)
        Me.txtNombreCta.TabIndex = 6
        '
        'lblNombre
        '
        Me.lblNombre.AutoSize = True
        Me.lblNombre.Location = New System.Drawing.Point(225, 113)
        Me.lblNombre.Name = "lblNombre"
        Me.lblNombre.Size = New System.Drawing.Size(65, 20)
        Me.lblNombre.TabIndex = 5
        Me.lblNombre.Text = My.Resources.Nombre
        '
        'txtIdCuenta
        '
        Me.txtIdCuenta.Location = New System.Drawing.Point(97, 110)
        Me.txtIdCuenta.MaxLength = 20
        Me.txtIdCuenta.Name = "txtIdCuenta"
        Me.txtIdCuenta.Size = New System.Drawing.Size(104, 26)
        Me.txtIdCuenta.TabIndex = 4
        '
        'lblIdCuenta
        '
        Me.lblIdCuenta.AutoSize = True
        Me.lblIdCuenta.Location = New System.Drawing.Point(28, 113)
        Me.lblIdCuenta.Name = "lblIdCuenta"
        Me.lblIdCuenta.Size = New System.Drawing.Size(83, 20)
        Me.lblIdCuenta.TabIndex = 3
        Me.lblIdCuenta.Text = My.Resources.IdCuenta
        '
        'frmCuentasContabilidad
        '
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None
        Me.ClientSize = New System.Drawing.Size(581, 453)
        Me.Controls.Add(Me.txtNombreCta)
        Me.Controls.Add(Me.lblNombre)
        Me.Controls.Add(Me.txtIdCuenta)
        Me.Controls.Add(Me.lblIdCuenta)
        Me.Controls.Add(Me.grbUbicacion)
        Me.Controls.Add(Me.dgvCuentasCont)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Location = New System.Drawing.Point(0, 0)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "frmCuentasContabilidad"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = My.Resources.CtasContabilidad
        Me.WindowState = System.Windows.Forms.FormWindowState.Normal
        Me.Controls.SetChildIndex(Me.lblMensajes, 0)
        Me.Controls.SetChildIndex(Me.dgvCuentasCont, 0)
        Me.Controls.SetChildIndex(Me.grbUbicacion, 0)
        Me.Controls.SetChildIndex(Me.lblIdCuenta, 0)
        Me.Controls.SetChildIndex(Me.txtIdCuenta, 0)
        Me.Controls.SetChildIndex(Me.lblNombre, 0)
        Me.Controls.SetChildIndex(Me.txtNombreCta, 0)
        CType(Me.dgvCuentasCont, System.ComponentModel.ISupportInitialize).EndInit()
        Me.grbUbicacion.ResumeLayout(False)
        Me.grbUbicacion.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents dgvCuentasCont As System.Windows.Forms.DataGridView
    Friend WithEvents grbUbicacion As System.Windows.Forms.GroupBox
    Friend WithEvents lblCarpeta As System.Windows.Forms.Label
    Friend WithEvents txtCarpeta As System.Windows.Forms.TextBox
    Friend WithEvents txtNombreCta As System.Windows.Forms.TextBox
    Friend WithEvents lblNombre As System.Windows.Forms.Label
    Friend WithEvents txtIdCuenta As System.Windows.Forms.TextBox
    Friend WithEvents lblIdCuenta As System.Windows.Forms.Label
End Class
