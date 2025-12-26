Public Class frmPUBG
    Public Sub LoadPUBGPage(form As Form)
        pnlPUBGPage.Controls.Clear()
        form.TopLevel = False
        form.Dock = DockStyle.Fill
        pnlPUBGPage.Controls.Add(form)
        form.Show()
    End Sub

    Private Sub frmMobileLegends_FormClosed(sender As Object, e As FormClosedEventArgs) Handles MyBase.FormClosed
        Me.Dispose()
        frmMainMenu.Show()
    End Sub


    Private Sub frmMobileLegends_Load(sender As Object, e As EventArgs) Handles MyBase.Load, Button2.Click
        btnProfile.Text = LoggedInUsername
        frmPUBGMain.lblMyPoints.Text = GetPoints(LoggedInUserID, 2)
        lblPoints.Text = $"Points : {GetPoints(LoggedInUserID, 2)}"
        picProfile.Image = LoggedInProfilePicture
        If Not pnlPUBGPage.Controls.Contains(frmPUBGMain) Then
            LoadPUBGPage(frmPUBGMain)
        Else
            Me.Close()
        End If
        btnRank.Text = "Rank : " & GetUserRankName(LoggedInUserID, 2) ' 2 = GameID for PUBG
        picRank.Image = GetUserRankImage(LoggedInUserID, 2) ' 2 = GameID for PUBG
    End Sub

    Private Sub btnRank_Click(sender As Object, e As EventArgs) Handles btnRank.Click
        frmRankInfo.ShowDialog()
    End Sub
End Class