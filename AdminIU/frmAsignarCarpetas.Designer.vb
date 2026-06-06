<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmAsignarCarpetas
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmAsignarCarpetas))
        Me.trvAsignarCarpetas = New System.Windows.Forms.TreeView()
        Me.bttCancelar = New System.Windows.Forms.Button()
        Me.bttAceptar = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'trvAsignarCarpetas
        '
        Me.trvAsignarCarpetas.CheckBoxes = True
        Me.trvAsignarCarpetas.Dock = System.Windows.Forms.DockStyle.Top
        Me.trvAsignarCarpetas.Location = New System.Drawing.Point(0, 0)
        Me.trvAsignarCarpetas.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.trvAsignarCarpetas.Name = "trvAsignarCarpetas"
        Me.trvAsignarCarpetas.Size = New System.Drawing.Size(422, 284)
        Me.trvAsignarCarpetas.TabIndex = 1
        '
        'bttCancelar
        '
        Me.bttCancelar.Location = New System.Drawing.Point(284, 294)
        Me.bttCancelar.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.bttCancelar.Name = "bttCancelar"
        Me.bttCancelar.Size = New System.Drawing.Size(120, 42)
        Me.bttCancelar.TabIndex = 4
        Me.bttCancelar.Text = Global.OPT.OrionP.AdminIU.My.Resources.Resources.CancelarMnu
        Me.bttCancelar.UseVisualStyleBackColor = True
        '
        'bttAceptar
        '
        Me.bttAceptar.Location = New System.Drawing.Point(134, 294)
        Me.bttAceptar.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.bttAceptar.Name = "bttAceptar"
        Me.bttAceptar.Size = New System.Drawing.Size(120, 42)
        Me.bttAceptar.TabIndex = 3
        Me.bttAceptar.Text = Global.OPT.OrionP.AdminIU.My.Resources.Resources.AceptarMnu
        Me.bttAceptar.UseVisualStyleBackColor = True
        '
        'frmAsignarCarpetas
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(144.0!, 144.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi
        Me.ClientSize = New System.Drawing.Size(422, 342)
        Me.Controls.Add(Me.bttCancelar)
        Me.Controls.Add(Me.bttAceptar)
        Me.Controls.Add(Me.trvAsignarCarpetas)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "frmAsignarCarpetas"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = My.Resources.AsignarCarpetas
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents trvAsignarCarpetas As System.Windows.Forms.TreeView
    Friend WithEvents bttCancelar As System.Windows.Forms.Button
    Friend WithEvents bttAceptar As System.Windows.Forms.Button
End Class
