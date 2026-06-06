<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmSplash
    Inherits System.Windows.Forms.Form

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
        Me.grbPrincipal = New System.Windows.Forms.GroupBox()
        Me.lblCopyright = New System.Windows.Forms.Label()
        Me.lblPlataforma = New System.Windows.Forms.Label()
        Me.lblLicencia = New System.Windows.Forms.Label()
        Me.lblVersion = New System.Windows.Forms.Label()
        Me.pcbLogo = New System.Windows.Forms.PictureBox()
        Me.lblNombreProducto = New System.Windows.Forms.Label()
        Me.lblTyS = New System.Windows.Forms.Label()
        Me.grbPrincipal.SuspendLayout()
        CType(Me.pcbLogo, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'grbPrincipal
        '
        Me.grbPrincipal.Controls.Add(Me.lblCopyright)
        Me.grbPrincipal.Controls.Add(Me.lblPlataforma)
        Me.grbPrincipal.Controls.Add(Me.lblLicencia)
        Me.grbPrincipal.Controls.Add(Me.lblVersion)
        Me.grbPrincipal.Controls.Add(Me.pcbLogo)
        Me.grbPrincipal.Controls.Add(Me.lblNombreProducto)
        Me.grbPrincipal.Controls.Add(Me.lblTyS)
        Me.grbPrincipal.Location = New System.Drawing.Point(11, 7)
        Me.grbPrincipal.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.grbPrincipal.Name = "grbPrincipal"
        Me.grbPrincipal.Padding = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.grbPrincipal.Size = New System.Drawing.Size(645, 364)
        Me.grbPrincipal.TabIndex = 0
        Me.grbPrincipal.TabStop = False
        '
        'lblCopyright
        '
        Me.lblCopyright.Font = New System.Drawing.Font("Arial", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblCopyright.Location = New System.Drawing.Point(352, 318)
        Me.lblCopyright.Name = "lblCopyright"
        Me.lblCopyright.Size = New System.Drawing.Size(172, 23)
        Me.lblCopyright.TabIndex = 6
        Me.lblCopyright.Text = My.Resources.CopyrightOPT
        '
        'lblPlataforma
        '
        Me.lblPlataforma.AutoSize = True
        Me.lblPlataforma.Font = New System.Drawing.Font("Arial Narrow", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblPlataforma.Location = New System.Drawing.Point(392, 281)
        Me.lblPlataforma.Name = "lblPlataforma"
        Me.lblPlataforma.Size = New System.Drawing.Size(89, 25)
        Me.lblPlataforma.TabIndex = 5
        Me.lblPlataforma.Text = My.Resources.Windows
        '
        'lblLicencia
        '
        Me.lblLicencia.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblLicencia.Location = New System.Drawing.Point(269, 126)
        Me.lblLicencia.Name = "lblLicencia"
        Me.lblLicencia.Size = New System.Drawing.Size(370, 107)
        Me.lblLicencia.TabIndex = 4
        Me.lblLicencia.Text = My.Resources.Licencia
        '
        'lblVersion
        '
        Me.lblVersion.AutoSize = True
        Me.lblVersion.Font = New System.Drawing.Font("Arial Black", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblVersion.Location = New System.Drawing.Point(67, 89)
        Me.lblVersion.Name = "lblVersion"
        Me.lblVersion.Size = New System.Drawing.Size(121, 30)
        Me.lblVersion.TabIndex = 3
        Me.lblVersion.Text = My.Resources.Version
        '
        'pcbLogo
        '
        Me.pcbLogo.ErrorImage = Nothing
        Me.pcbLogo.Image = Global.OPT.OrionP.AdminIU.My.Resources.Resources.imgLogOn
        Me.pcbLogo.Location = New System.Drawing.Point(32, 126)
        Me.pcbLogo.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.pcbLogo.Name = "pcbLogo"
        Me.pcbLogo.Size = New System.Drawing.Size(215, 215)
        Me.pcbLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.pcbLogo.TabIndex = 2
        Me.pcbLogo.TabStop = False
        '
        'lblNombreProducto
        '
        Me.lblNombreProducto.AutoSize = True
        Me.lblNombreProducto.Font = New System.Drawing.Font("Arial", 18.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblNombreProducto.Location = New System.Drawing.Point(27, 46)
        Me.lblNombreProducto.Name = "lblNombreProducto"
        Me.lblNombreProducto.Size = New System.Drawing.Size(161, 41)
        Me.lblNombreProducto.TabIndex = 1
        Me.lblNombreProducto.Text = My.Resources.Producto
        '
        'lblTyS
        '
        Me.lblTyS.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTyS.Location = New System.Drawing.Point(28, 18)
        Me.lblTyS.Name = "lblTyS"
        Me.lblTyS.Size = New System.Drawing.Size(435, 23)
        Me.lblTyS.TabIndex = 0
        '
        'frmSplash
        '
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None
        Me.ClientSize = New System.Drawing.Size(668, 383)
        Me.ControlBox = False
        Me.Controls.Add(Me.grbPrincipal)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "frmSplash"
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.grbPrincipal.ResumeLayout(False)
        Me.grbPrincipal.PerformLayout()
        CType(Me.pcbLogo, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents grbPrincipal As System.Windows.Forms.GroupBox
    Friend WithEvents lblNombreProducto As System.Windows.Forms.Label
    Friend WithEvents lblTyS As System.Windows.Forms.Label
    Friend WithEvents pcbLogo As System.Windows.Forms.PictureBox
    Friend WithEvents lblLicencia As System.Windows.Forms.Label
    Friend WithEvents lblVersion As System.Windows.Forms.Label
    Friend WithEvents lblCopyright As System.Windows.Forms.Label
    Friend WithEvents lblPlataforma As System.Windows.Forms.Label

End Class
