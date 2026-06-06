<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmAsignarPerfiles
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmAsignarPerfiles))
        Me.trvAsignarPefiles = New System.Windows.Forms.TreeView()
        Me.bttAceptar = New System.Windows.Forms.Button()
        Me.bttCancelar = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'trvAsignarPefiles
        '
        Me.trvAsignarPefiles.CheckBoxes = True
        Me.trvAsignarPefiles.Dock = System.Windows.Forms.DockStyle.Top
        Me.trvAsignarPefiles.Location = New System.Drawing.Point(0, 0)
        Me.trvAsignarPefiles.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.trvAsignarPefiles.Name = "trvAsignarPefiles"
        Me.trvAsignarPefiles.Size = New System.Drawing.Size(426, 284)
        Me.trvAsignarPefiles.TabIndex = 0
        '
        'bttAceptar
        '
        Me.bttAceptar.Location = New System.Drawing.Point(142, 296)
        Me.bttAceptar.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.bttAceptar.Name = "bttAceptar"
        Me.bttAceptar.Size = New System.Drawing.Size(120, 42)
        Me.bttAceptar.TabIndex = 1
        Me.bttAceptar.Text = Global.OPT.OrionP.AdminIU.My.Resources.Resources.AceptarMnu
        Me.bttAceptar.UseVisualStyleBackColor = True
        '
        'bttCancelar
        '
        Me.bttCancelar.Location = New System.Drawing.Point(292, 296)
        Me.bttCancelar.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.bttCancelar.Name = "bttCancelar"
        Me.bttCancelar.Size = New System.Drawing.Size(120, 42)
        Me.bttCancelar.TabIndex = 2
        Me.bttCancelar.Text = Global.OPT.OrionP.AdminIU.My.Resources.Resources.CancelarMnu
        Me.bttCancelar.UseVisualStyleBackColor = True
        '
        'frmAsignarPerfiles
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(144.0!, 144.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi
        Me.ClientSize = New System.Drawing.Size(426, 340)
        Me.Controls.Add(Me.bttCancelar)
        Me.Controls.Add(Me.bttAceptar)
        Me.Controls.Add(Me.trvAsignarPefiles)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "frmAsignarPerfiles"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = My.Resources.AsignarPerfiles
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents trvAsignarPefiles As System.Windows.Forms.TreeView
    Friend WithEvents bttAceptar As System.Windows.Forms.Button
    Friend WithEvents bttCancelar As System.Windows.Forms.Button
End Class
