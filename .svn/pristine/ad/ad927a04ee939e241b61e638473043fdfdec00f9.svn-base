Public NotInheritable Class FrmAcercaDe
    Private Sub FrmAcercaDe_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        'Rmover los controles heredados que no son necesarios
        Me.Controls.Remove(lblMensajes)
        Me.Controls.Remove(tsPrincipal)
        Me.Controls.Remove(msPrincipal)
        ' Establezca el título del formulario.
        Dim lstrTituloApp As String
        If Not String.IsNullOrEmpty(My.Application.Info.Title) Then
            lstrTituloApp = My.Application.Info.Title
        Else
            lstrTituloApp = System.IO.Path.GetFileNameWithoutExtension(My.Application.Info.AssemblyName)
        End If
        Me.Text = String.Format(My.Resources.AcercaDe & My.Resources.ArrayCero, lstrTituloApp)
        ' Inicialice todo el texto mostrado en el cuadro Acerca de.
        Me.LabelProductName.Text = My.Application.Info.ProductName
        Me.LabelVersion.Text = My.Resources.Ver & My.Resources.DosPuntosEspacio &
                My.Application.Info.Version.ToString
        Me.LabelCopyright.Text = My.Application.Info.Copyright
        Me.LabelCompanyName.Text = My.Application.Info.CompanyName
        Me.txtDescripcion.Text = My.Application.Info.Description
    End Sub

    Private Sub OKButtonClick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles OKButton.Click
        Me.Close()
    End Sub
End Class
