Public NotInheritable Class FrmSplash
    Private ReadOnly MtmTimer As New System.Windows.Forms.Timer()
    Private MblnCargado As Boolean = False

    Private Sub SLoad(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Me.Cursor = Cursors.WaitCursor
        'Nombre compañia
        lblTyS.Text = My.Application.Info.CompanyName
        ' Licencia
        lblLicencia.Text = String.Empty
        'Título de la aplicación
        If Not String.IsNullOrEmpty(My.Application.Info.Title) Then
            lblNombreProducto.Text = My.Application.Info.Title
        Else
            'Si falta el título de la aplicación, utilizo el nombre de la aplicación sin la extensión
            lblNombreProducto.Text = System.IO.Path.GetFileNameWithoutExtension(My.Application.Info.AssemblyName)
        End If
        '    Version
        lblVersion.Text = My.Resources.Ver & My.Resources.DosPuntosEspacio & gstrVersionApp
    End Sub

    Private Sub FrmSplash_Activated(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Activated
        AddHandler mtmTimer.Tick, AddressOf eManejaEventoTimer
        mtmTimer.Interval = 1000
        mtmTimer.Start()
        While Not mblnCargado
            Application.DoEvents()
        End While
    End Sub

    Private Sub EManejaEventoTimer(ByVal myObject As Object, ByVal myEventArgs As EventArgs)
        mblnCargado = True
    End Sub

    Private Sub FrmSplash_Disposed(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Disposed
        Me.Cursor = Cursors.Default
    End Sub
End Class
