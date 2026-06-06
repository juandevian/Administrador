Imports Microsoft.Win32
Imports System.IO
<Assembly: CLSCompliant(True)>
Module mAdministradorIU
#Region "Definiciones"
    ' Enumeradores

    ' Constantes
    Friend Const GCOBJREGISTRO As Object = "A0b1f9*hjBó^23ö~"
    Friend gstrVersionApp As String = My.Application.Info.Version.ToString
    ' Variables 
#End Region
    Public Sub Main()
        Dim lblnNoHayError = False
        Dim lstrMensaje = String.Empty
        Try
            GenuIdAplicacion = EnuListaAplicaciones.enuAdministrador
            FrmSplash.Show()
            Dim lobjAdmi = New ClsAdministrador(GCOBJREGISTRO)
            lobjAdmi.SInicieApp()
            SMuestreSplash()
            GobjAdministrador.SInicieSesion(gstrVersionApp)
            SSetAddRemoveProgramsIcon()
            lblnNoHayError = True
        Catch ex As ModuloNoRegistradoPanException
            ClsPanorama.SProceseExcepcion(ex, ex.NumeroErr)
        Catch ex As PanLException
            ClsPanorama.SProceseExcepcion(ex, ex.NumeroErr)
        Catch ex As PanDatException
            ClsPanorama.SProceseExcepcion(ex, ex.NumeroErr)
        Catch ex As Exception
            ClsPanorama.SProceseExcepcion(ex, 0)
            Throw
        Finally
            If Not lblnNoHayError Then
                If String.IsNullOrEmpty(lstrMensaje) Then
                    ClsPanorama.SEscribaArchivoError(GobjMensaje.StrMensajeErr)
                    lstrMensaje = GobjMensaje.StrMensaje
                End If
                If GenuTipoInstanciamiento = EnuTipoInstanciamiento.enuInstalacion Then
                    lstrMensaje &= vbCrLf & "La instalación no se llevo a cabo!"
                ElseIf GenuTipoInstanciamiento = EnuTipoInstanciamiento.enuActualizacion Then
                    lstrMensaje &= vbCrLf & "La actualización no se llevo a cabo!"
                Else
                    lstrMensaje &= vbCrLf & "La Aplicación no se pudo abrir!"
                End If
                MsgBox(lstrMensaje, MsgBoxStyle.Critical + MsgBoxStyle.OkOnly, "Error")
                End
            Else
                If GenuTipoInstanciamiento = EnuTipoInstanciamiento.enuInstalacion Then
                    lstrMensaje &= vbCrLf & "La instalación se llevo a cabo exitosamente!"
                Else
                    If GenuTipoInstanciamiento = EnuTipoInstanciamiento.enuActualizacion Then
                        lstrMensaje &= vbCrLf & "La actualización se llevo a cabo exitosamente!"
                    End If
                End If
                FrmSplash.Close()
                FrmSplashIns.Close()
                If Not String.IsNullOrEmpty(lstrMensaje) Then
                    MsgBox(lstrMensaje, MsgBoxStyle.Exclamation + MsgBoxStyle.OkOnly, "Información")
                End If
                MDIAdministrador.ShowDialog()
            End If
        End Try
    End Sub

    Private Sub SMuestreSplash()
        If GenuTipoInstanciamiento <> EnuTipoInstanciamiento.enuNormal Then
            FrmSplash.Close()
            FrmSplashIns.Show()
        End If
    End Sub

    ''' <summary>
    ''' Establece el icono de la aplicación en la ventana de desinstalar o cambiar un programa de windows
    ''' </summary>
    Friend Sub SSetAddRemoveProgramsIcon()
        Dim lstrTrayIcono As String = Path.Combine(System.Windows.Forms.Application.StartupPath, "Administrador.ico")
        If Not File.Exists(lstrTrayIcono) Then
            Return
        End If
        Dim lrkMyUninstallKey As RegistryKey = Registry.CurrentUser.OpenSubKey("Software\Microsoft\Windows\CurrentVersion\Uninstall")
        Dim lstrMySubKeyNames As String() = lrkMyUninstallKey.GetSubKeyNames()
        For i = 0 To lstrMySubKeyNames.Length - 1
            Dim lrkMyKey As RegistryKey = lrkMyUninstallKey.OpenSubKey(lstrMySubKeyNames(i), True)
            Dim lobjMyValue As Object = lrkMyKey.GetValue("DisplayName")
            If Not IsNothing(lobjMyValue) AndAlso (lobjMyValue.ToString() = "Administrador x32" OrElse
                    lobjMyValue.ToString() = "Administrador x64") Then
                lrkMyKey.SetValue("DisplayIcon", lstrTrayIcono)
                Exit For
            End If
        Next
    End Sub
End Module