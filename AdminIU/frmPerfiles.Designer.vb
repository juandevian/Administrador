<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmPerfiles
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
        Me.components = New System.ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmPerfiles))
        Me.tsmiExpandirRama = New System.Windows.Forms.ToolStripMenuItem()
        Me.tsmiExpandirTodo = New System.Windows.Forms.ToolStripMenuItem()
        Me.tsmiContraerRama = New System.Windows.Forms.ToolStripMenuItem()
        Me.tsmiContraerTodo = New System.Windows.Forms.ToolStripMenuItem()
        Me.cmsAcciones = New System.Windows.Forms.ContextMenuStrip(Me.components)
        Me.tsmiExpandirRamaC = New System.Windows.Forms.ToolStripMenuItem()
        Me.tsmiExpandirTodoC = New System.Windows.Forms.ToolStripMenuItem()
        Me.tsmiContraerRamaC = New System.Windows.Forms.ToolStripMenuItem()
        Me.tsmiContraerTodoC = New System.Windows.Forms.ToolStripMenuItem()
        Me.trvPermisos = New System.Windows.Forms.TreeView()
        Me.lblAplicacion = New System.Windows.Forms.Label()
        Me.txtAplicacion = New System.Windows.Forms.TextBox()
        Me.lblIdPerfil = New System.Windows.Forms.Label()
        Me.txtIdPerfil = New System.Windows.Forms.TextBox()
        Me.lblNombrePerfil = New System.Windows.Forms.Label()
        Me.txtNombrePerfil = New System.Windows.Forms.TextBox()
        Me.lblPermisos = New System.Windows.Forms.Label()
        Me.cmsAcciones.SuspendLayout()
        Me.SuspendLayout()
        '
        'lblMensajes
        '
        Me.lblMensajes.Location = New System.Drawing.Point(0, 480)
        Me.lblMensajes.Size = New System.Drawing.Size(580, 24)
        '
        'tsmiExpandirRama
        '
        Me.tsmiExpandirRama.Name = "tsmiExpandirRama"
        Me.tsmiExpandirRama.Size = New System.Drawing.Size(251, 28)
        Me.tsmiExpandirRama.Text = Global.OPT.OrionP.AdminIU.My.Resources.Resources.ExpRama
        '
        'tsmiExpandirTodo
        '
        Me.tsmiExpandirTodo.Name = "tsmiExpandirTodo"
        Me.tsmiExpandirTodo.ShortcutKeys = CType((System.Windows.Forms.Keys.Control Or System.Windows.Forms.Keys.E), System.Windows.Forms.Keys)
        Me.tsmiExpandirTodo.Size = New System.Drawing.Size(251, 28)
        Me.tsmiExpandirTodo.Text = Global.OPT.OrionP.AdminIU.My.Resources.Resources.ExpTodo
        '
        'tsmiContraerRama
        '
        Me.tsmiContraerRama.Name = "tsmiContraerRama"
        Me.tsmiContraerRama.Size = New System.Drawing.Size(251, 28)
        Me.tsmiContraerRama.Text = Global.OPT.OrionP.AdminIU.My.Resources.Resources.ContRama
        '
        'tsmiContraerTodo
        '
        Me.tsmiContraerTodo.Name = "tsmiContraerTodo"
        Me.tsmiContraerTodo.ShortcutKeys = CType((System.Windows.Forms.Keys.Control Or System.Windows.Forms.Keys.C), System.Windows.Forms.Keys)
        Me.tsmiContraerTodo.Size = New System.Drawing.Size(251, 28)
        Me.tsmiContraerTodo.Text = Global.OPT.OrionP.AdminIU.My.Resources.Resources.ContTodo
        '
        'cmsAcciones
        '
        Me.cmsAcciones.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.tsmiExpandirRamaC, Me.tsmiExpandirTodoC, Me.tsmiContraerRamaC, Me.tsmiContraerTodoC})
        Me.cmsAcciones.Name = "cmsAcciones"
        Me.cmsAcciones.Size = New System.Drawing.Size(262, 124)
        '
        'tsmiExpandirRamaC
        '
        Me.tsmiExpandirRamaC.Name = "tsmiExpandirRamaC"
        Me.tsmiExpandirRamaC.Size = New System.Drawing.Size(261, 30)
        Me.tsmiExpandirRamaC.Text = Global.OPT.OrionP.AdminIU.My.Resources.Resources.ExpRama
        '
        'tsmiExpandirTodoC
        '
        Me.tsmiExpandirTodoC.Name = "tsmiExpandirTodoC"
        Me.tsmiExpandirTodoC.ShortcutKeys = CType((System.Windows.Forms.Keys.Control Or System.Windows.Forms.Keys.E), System.Windows.Forms.Keys)
        Me.tsmiExpandirTodoC.Size = New System.Drawing.Size(261, 30)
        Me.tsmiExpandirTodoC.Text = Global.OPT.OrionP.AdminIU.My.Resources.Resources.ExpTodo
        '
        'tsmiContraerRamaC
        '
        Me.tsmiContraerRamaC.Name = "tsmiContraerRamaC"
        Me.tsmiContraerRamaC.Size = New System.Drawing.Size(261, 30)
        Me.tsmiContraerRamaC.Text = Global.OPT.OrionP.AdminIU.My.Resources.Resources.ContRama
        '
        'tsmiContraerTodoC
        '
        Me.tsmiContraerTodoC.Name = "tsmiContraerTodoC"
        Me.tsmiContraerTodoC.ShortcutKeys = CType((System.Windows.Forms.Keys.Control Or System.Windows.Forms.Keys.C), System.Windows.Forms.Keys)
        Me.tsmiContraerTodoC.Size = New System.Drawing.Size(261, 30)
        Me.tsmiContraerTodoC.Text = Global.OPT.OrionP.AdminIU.My.Resources.Resources.ContTodo
        '
        'trvPermisos
        '
        Me.trvPermisos.ContextMenuStrip = Me.cmsAcciones
        Me.trvPermisos.Location = New System.Drawing.Point(0, 107)
        Me.trvPermisos.Name = "trvPermisos"
        Me.trvPermisos.Size = New System.Drawing.Size(577, 394)
        Me.trvPermisos.TabIndex = 9
        '
        'lblAplicacion
        '
        Me.lblAplicacion.AutoSize = True
        Me.lblAplicacion.Location = New System.Drawing.Point(10, 63)
        Me.lblAplicacion.Name = "lblAplicacion"
        Me.lblAplicacion.Size = New System.Drawing.Size(81, 20)
        Me.lblAplicacion.TabIndex = 2
        Me.lblAplicacion.Text = My.Resources.App
        '
        'txtAplicacion
        '
        Me.txtAplicacion.Location = New System.Drawing.Point(84, 60)
        Me.txtAplicacion.Name = "txtAplicacion"
        Me.txtAplicacion.ReadOnly = True
        Me.txtAplicacion.Size = New System.Drawing.Size(144, 26)
        Me.txtAplicacion.TabIndex = 3
        Me.txtAplicacion.TabStop = False
        '
        'lblIdPerfil
        '
        Me.lblIdPerfil.AutoSize = True
        Me.lblIdPerfil.Location = New System.Drawing.Point(252, 63)
        Me.lblIdPerfil.Name = "lblIdPerfil"
        Me.lblIdPerfil.Size = New System.Drawing.Size(66, 20)
        Me.lblIdPerfil.TabIndex = 4
        Me.lblIdPerfil.Text = My.Resources.IdPerfil
        '
        'txtIdPerfil
        '
        Me.txtIdPerfil.Location = New System.Drawing.Point(309, 60)
        Me.txtIdPerfil.Name = "txtIdPerfil"
        Me.txtIdPerfil.ReadOnly = True
        Me.txtIdPerfil.Size = New System.Drawing.Size(22, 26)
        Me.txtIdPerfil.TabIndex = 5
        Me.txtIdPerfil.TabStop = False
        '
        'lblNombrePerfil
        '
        Me.lblNombrePerfil.AutoSize = True
        Me.lblNombrePerfil.Location = New System.Drawing.Point(359, 63)
        Me.lblNombrePerfil.Name = "lblNombrePerfil"
        Me.lblNombrePerfil.Size = New System.Drawing.Size(104, 20)
        Me.lblNombrePerfil.TabIndex = 6
        Me.lblNombrePerfil.Text = My.Resources.NomPerfil
        '
        'txtNombrePerfil
        '
        Me.txtNombrePerfil.Location = New System.Drawing.Point(451, 60)
        Me.txtNombrePerfil.Name = "txtNombrePerfil"
        Me.txtNombrePerfil.Size = New System.Drawing.Size(121, 26)
        Me.txtNombrePerfil.TabIndex = 7
        '
        'lblPermisos
        '
        Me.lblPermisos.AutoSize = True
        Me.lblPermisos.Location = New System.Drawing.Point(10, 88)
        Me.lblPermisos.Name = "lblPermisos"
        Me.lblPermisos.Size = New System.Drawing.Size(74, 20)
        Me.lblPermisos.TabIndex = 8
        Me.lblPermisos.Text = My.Resources.Permisos
        '
        'frmPerfiles
        '
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Inherit
        Me.ClientSize = New System.Drawing.Size(580, 504)
        Me.Controls.Add(Me.lblPermisos)
        Me.Controls.Add(Me.txtNombrePerfil)
        Me.Controls.Add(Me.lblNombrePerfil)
        Me.Controls.Add(Me.txtIdPerfil)
        Me.Controls.Add(Me.lblIdPerfil)
        Me.Controls.Add(Me.txtAplicacion)
        Me.Controls.Add(Me.lblAplicacion)
        Me.Controls.Add(Me.trvPermisos)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Location = New System.Drawing.Point(0, 0)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "frmPerfiles"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Text = My.Resources.Perfil
        Me.WindowState = System.Windows.Forms.FormWindowState.Normal
        Me.Controls.SetChildIndex(Me.lblMensajes, 0)
        Me.Controls.SetChildIndex(Me.trvPermisos, 0)
        Me.Controls.SetChildIndex(Me.lblAplicacion, 0)
        Me.Controls.SetChildIndex(Me.txtAplicacion, 0)
        Me.Controls.SetChildIndex(Me.lblIdPerfil, 0)
        Me.Controls.SetChildIndex(Me.txtIdPerfil, 0)
        Me.Controls.SetChildIndex(Me.lblNombrePerfil, 0)
        Me.Controls.SetChildIndex(Me.txtNombrePerfil, 0)
        Me.Controls.SetChildIndex(Me.lblPermisos, 0)
        Me.cmsAcciones.ResumeLayout(False)
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents tsmiExpandirRama As Windows.Forms.ToolStripMenuItem
    Friend WithEvents tsmiExpandirTodo As Windows.Forms.ToolStripMenuItem
    Friend WithEvents tsmiContraerRama As Windows.Forms.ToolStripMenuItem
    Friend WithEvents tsmiContraerTodo As Windows.Forms.ToolStripMenuItem
    Friend WithEvents tsmiExpandirRamaC As Windows.Forms.ToolStripMenuItem
    Friend WithEvents tsmiExpandirTodoC As Windows.Forms.ToolStripMenuItem
    Friend WithEvents tsmiContraerRamaC As Windows.Forms.ToolStripMenuItem
    Friend WithEvents tsmiContraerTodoC As Windows.Forms.ToolStripMenuItem
    Friend WithEvents cmsAcciones As System.Windows.Forms.ContextMenuStrip

    Friend WithEvents trvPermisos As System.Windows.Forms.TreeView
    Friend WithEvents lblAplicacion As System.Windows.Forms.Label
    Friend WithEvents txtAplicacion As System.Windows.Forms.TextBox
    Friend WithEvents lblIdPerfil As System.Windows.Forms.Label
    Friend WithEvents txtIdPerfil As System.Windows.Forms.TextBox
    Friend WithEvents lblNombrePerfil As System.Windows.Forms.Label
    Friend WithEvents txtNombrePerfil As System.Windows.Forms.TextBox
    Friend WithEvents lblPermisos As System.Windows.Forms.Label
End Class
