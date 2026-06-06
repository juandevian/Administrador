<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmCopiaSeg
    Inherits System.Windows.Forms.Form

    'Form reemplaza a Dispose para limpiar la lista de componentes.
    <System.Diagnostics.DebuggerNonUserCode()>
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmCopiaSeg))
        Me.LblCopiaSeg = New System.Windows.Forms.Label()
        Me.TxtCopiaSeg = New System.Windows.Forms.TextBox()
        Me.BttExaminar = New System.Windows.Forms.Button()
        Me.PgbAvance = New System.Windows.Forms.ProgressBar()
        Me.TxtAvance = New System.Windows.Forms.TextBox()
        Me.BttCancelar = New System.Windows.Forms.Button()
        Me.BttAceptar = New System.Windows.Forms.Button()
        Me.LblMensajes = New System.Windows.Forms.Label()
        Me.SuspendLayout()
        '
        'LblCopiaSeg
        '
        Me.LblCopiaSeg.AutoSize = True
        Me.LblCopiaSeg.Location = New System.Drawing.Point(19, 15)
        Me.LblCopiaSeg.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.LblCopiaSeg.Name = "LblCopiaSeg"
        Me.LblCopiaSeg.Size = New System.Drawing.Size(226, 13)
        Me.LblCopiaSeg.TabIndex = 0
        Me.LblCopiaSeg.Text = "Seleccione la Copia de Seguridad a  restaurar:"
        '
        'TxtCopiaSeg
        '
        Me.TxtCopiaSeg.Location = New System.Drawing.Point(21, 31)
        Me.TxtCopiaSeg.Margin = New System.Windows.Forms.Padding(2)
        Me.TxtCopiaSeg.Name = "TxtCopiaSeg"
        Me.TxtCopiaSeg.Size = New System.Drawing.Size(372, 20)
        Me.TxtCopiaSeg.TabIndex = 1
        '
        'BttExaminar
        '
        Me.BttExaminar.Location = New System.Drawing.Point(404, 31)
        Me.BttExaminar.Margin = New System.Windows.Forms.Padding(2)
        Me.BttExaminar.Name = "BttExaminar"
        Me.BttExaminar.Size = New System.Drawing.Size(72, 22)
        Me.BttExaminar.TabIndex = 2
        Me.BttExaminar.Text = "Examinar ..."
        Me.BttExaminar.UseVisualStyleBackColor = True
        '
        'PgbAvance
        '
        Me.PgbAvance.Location = New System.Drawing.Point(21, 60)
        Me.PgbAvance.Margin = New System.Windows.Forms.Padding(2)
        Me.PgbAvance.Name = "PgbAvance"
        Me.PgbAvance.Size = New System.Drawing.Size(372, 15)
        Me.PgbAvance.TabIndex = 3
        '
        'TxtAvance
        '
        Me.TxtAvance.Location = New System.Drawing.Point(404, 58)
        Me.TxtAvance.Margin = New System.Windows.Forms.Padding(2)
        Me.TxtAvance.Name = "TxtAvance"
        Me.TxtAvance.ReadOnly = True
        Me.TxtAvance.Size = New System.Drawing.Size(72, 20)
        Me.TxtAvance.TabIndex = 4
        Me.TxtAvance.TabStop = False
        Me.TxtAvance.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'BttCancelar
        '
        Me.BttCancelar.Location = New System.Drawing.Point(401, 99)
        Me.BttCancelar.Name = "BttCancelar"
        Me.BttCancelar.Size = New System.Drawing.Size(75, 29)
        Me.BttCancelar.TabIndex = 6
        Me.BttCancelar.Text = "&Cancelar"
        Me.BttCancelar.UseVisualStyleBackColor = True
        '
        'BttAceptar
        '
        Me.BttAceptar.Location = New System.Drawing.Point(300, 99)
        Me.BttAceptar.Name = "BttAceptar"
        Me.BttAceptar.Size = New System.Drawing.Size(75, 29)
        Me.BttAceptar.TabIndex = 5
        Me.BttAceptar.Text = "&Aceptar"
        Me.BttAceptar.UseVisualStyleBackColor = True
        '
        'LblMensajes
        '
        Me.LblMensajes.BackColor = System.Drawing.Color.CadetBlue
        Me.LblMensajes.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.LblMensajes.Location = New System.Drawing.Point(0, 145)
        Me.LblMensajes.Name = "LblMensajes"
        Me.LblMensajes.Size = New System.Drawing.Size(502, 24)
        Me.LblMensajes.TabIndex = 7
        Me.LblMensajes.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'FrmCopiaSeg
        '
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Inherit
        Me.ClientSize = New System.Drawing.Size(502, 169)
        Me.Controls.Add(Me.LblMensajes)
        Me.Controls.Add(Me.BttAceptar)
        Me.Controls.Add(Me.BttCancelar)
        Me.Controls.Add(Me.TxtAvance)
        Me.Controls.Add(Me.PgbAvance)
        Me.Controls.Add(Me.BttExaminar)
        Me.Controls.Add(Me.TxtCopiaSeg)
        Me.Controls.Add(Me.LblCopiaSeg)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Margin = New System.Windows.Forms.Padding(2)
        Me.MaximizeBox = False
        Me.Name = "FrmCopiaSeg"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Restaura Copia se Seguridad"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents LblCopiaSeg As Label
    Friend WithEvents TxtCopiaSeg As TextBox
    Friend WithEvents BttExaminar As Button
    Friend WithEvents PgbAvance As ProgressBar
    Friend WithEvents TxtAvance As TextBox
    Friend WithEvents BttCancelar As Button
    Friend WithEvents BttAceptar As Button
    Friend WithEvents LblMensajes As Label
End Class
