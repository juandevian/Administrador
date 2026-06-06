Public Class FrmCopiaSeg
#Region "Definiciones"
    'Enumeradores
    Private Enum EnuValidEntrada As Integer
        enuArchivo = 0
    End Enum

    ' Variables
    Private WithEvents MobjPanDat As ClsPanoramaDat = GobjPanDat
    Private ReadOnly MstrTrayectoriaCopia As String = GstrTrayDat & "CopiasSeguridad"
    Private mblnCancele As Boolean = False
    Private MblnCerrar As Boolean = False
    Private MblnValido As Boolean = False
    Private WithEvents MbgwWorker As BackgroundWorker = New BackgroundWorker
    Private WithEvents MtmrControl As Timer = Nothing
#End Region
    Public Sub New()
        InitializeComponent()
        MtmrControl = New Timer With {
            .Interval = 250
        }
        SVacie()
    End Sub
#Region "Implementa interfaz Panorama"

    Private Sub SVacie()
        TxtCopiaSeg.Text = String.Empty
        PgbAvance.Value = 0
        SValide()
    End Sub

    Private Sub SValide()
        MblnValido = My.Computer.FileSystem.FileExists(TxtCopiaSeg.Text)
        BttAceptar.Enabled = MblnValido
        If Not MblnValido Then
            BttCancelar.Text = "&Cerrar"
            MblnCerrar = True
        End If
    End Sub
#End Region
#Region "Eventos de la ventana"
    Private Sub BttExaminar_Click(sender As Object, e As EventArgs) Handles BttExaminar.Click
        Dim lofdOrigenDatos As New OpenFileDialog With {
            .DefaultExt = ".sql",
            .Filter = "MySqlBk(.sql)|*.sql",
            .InitialDirectory = MstrTrayectoriaCopia
        }
        Try
            Dim lblnOk As Boolean = lofdOrigenDatos.ShowDialog
            If lblnOk Then
                TxtCopiaSeg.Text = lofdOrigenDatos.FileName
            End If
        Catch ex As Exception
            ClsPanorama.SProceseExcepcion(ex)
            Throw
        Finally
            SValide()
        End Try
    End Sub

    Private Sub BttAceptar_Click(sender As Object, e As EventArgs) Handles BttAceptar.Click
        mblnCancele = False
        Me.Refresh()
        PgbAvance.Minimum = 0.0
        PgbAvance.Maximum = 100
        PgbAvance.Value = 0.0
        BttCancelar.Text = "Cancelar"
        MblnCerrar = False
        Try
            MbgwWorker.RunWorkerAsync()
            MtmrControl.Start()
            Application.DoEvents()
        Catch ex As ConexionBdPanException
            ClsPanorama.SProceseExcepcion(ex)
        Catch ex As ErrorInesperadoPanDatException
            ClsPanorama.SProceseExcepcion(ex)
        Catch ex As Exception
            ClsPanorama.SProceseExcepcion(ex)
            Throw
        End Try
    End Sub

    Private Sub BttCancelar_Click(sender As Object, e As EventArgs) Handles BttCancelar.Click
        If MblnCerrar Then
            Me.Close()
        Else
            GobjPanDat.SCanceleAccionCopia()
            mblnCancele = True
            SVacie()
        End If
    End Sub

    Private Sub TxtCopiaSeg_TextChanged(sender As Object, e As EventArgs) Handles TxtCopiaSeg.TextChanged
        SValide()
    End Sub
#End Region
#Region "Eventos del proceso"
    Private Sub EvnTimer(ByVal sender As Object, ByVal e As EventArgs) Handles MtmrControl.Tick
        Dim lentAvance = GobjPanDat.EntProcientoAvance
        If mblnCancele Then
            MtmrControl.Stop()
            BttCancelar.Text = "Cerrar"
            MblnCerrar = True
        Else
            TxtAvance.Text = lentAvance.ToString & " %"
            PgbAvance.Value = lentAvance
        End If
    End Sub

    Private Sub Bgw_DoWork(ByVal sender As System.Object,
            ByVal e As DoWorkEventArgs) Handles MbgwWorker.DoWork
        Try
            GobjPanDat.SRestaureBkPan(TxtCopiaSeg.Text)
        Catch ex As Exception
            Throw
        End Try
    End Sub

    Private Sub Bgw_RunWorkerCompleted(ByVal sender As System.Object,
            ByVal e As RunWorkerCompletedEventArgs) Handles MbgwWorker.RunWorkerCompleted
        MtmrControl.Stop()
        If mblnCancele Then
            GobjMensaje.SRegistreMensaje("Proceso cancelado por el Usuario!",
                    EnuSeveridadMen.enuMensajeNormal)
        Else
            GobjMensaje.SRegistreMensaje("Proceso terminado exitosamente!",
                    EnuSeveridadMen.enuMensajeNormal)
            TxtAvance.Text = "100 %"
            PgbAvance.Value = 100
            mblnCancele = True
            SValide()
        End If
        GobjMensaje.SRegistreMensaje("La Copia de Seguridad se restauró exitosamente!" &
                        " DEBE REINICIAR ORION PLUS!!", EnuSeveridadMen.enuInformacion)

        MsgBox("La Copia de Seguridad se restauró exitosamente!" &
                " DEBE REINICIAR EL ADMINISTRADOR!!", vbOKOnly, "Restaurar Copia de Seguridad")
        End
    End Sub
#End Region
#Region "Procesimientos propios"
    Private Sub SProceseMensaje()
        If GobjMensaje.BlnHayMensaje Then
            SMuestreMensaje()
        End If
    End Sub

    Private Sub SMuestreMensaje()
        Dim lclrBackColorNormal = Color.FromArgb(&HFF5F9EA0)
        Dim lclrForeColorNormal = Color.FromArgb(&HFF000000)
        Dim lclrBackColorMensaje = Color.FromArgb(&HFF191970)
        Dim lclrForeColorMensaje = Color.FromArgb(&HFFFFFFFF)
        Dim lstrMensaje = String.Empty
        Dim lstrMensajeEx = GobjMensaje.StrMensajeErr
        If GobjMensaje.BlnHayMensaje Then
            Select Case GobjMensaje.EnuSeveridad
                Case EnuSeveridadMen.enuAdvertencia ' Advertencia
                    lstrMensaje = "ADVERTENCIA: "
                Case EnuSeveridadMen.enuInformacion ' Informacion
                    lstrMensaje = "INFORMACION: "
                Case EnuSeveridadMen.enuError ' Error
                    lstrMensaje = "ERROR: "
            End Select
            lstrMensaje &= GobjMensaje.StrMensaje
            If GobjMensaje.EnuSeveridad = EnuSeveridadMen.enuError Then
                MsgBox(lstrMensaje, vbOKOnly, "Informe de Error")
            End If
        End If
        If GobjMensaje.BlnHayMensaje Then
            LblMensajes.BackColor = lclrBackColorMensaje
            LblMensajes.ForeColor = lclrForeColorMensaje
        Else
            lstrMensaje = String.Empty
            LblMensajes.BackColor = lclrBackColorNormal
            LblMensajes.ForeColor = lclrForeColorNormal
        End If
        LblMensajes.Text = lstrMensaje
        If Not String.IsNullOrEmpty(lstrMensajeEx) Then
            Try
                ClsPanorama.SEscribaArchivoError(lstrMensajeEx)
            Catch ex As Exception
                ClsPanorama.SProceseExcepcion(ex)
                Throw
            End Try

        End If
        GobjMensaje.SInicialiceMensaje()
    End Sub
#End Region
End Class