Public Class SplashScreenPHANTOMS
    Private Sub SplashScreenPHANTOMS_Load(sender As Object, e As EventArgs) Handles MyBase.Shown
        Threading.Thread.Sleep(3000)
        frmSignIn.Show()
        Me.Hide()
    End Sub
End Class