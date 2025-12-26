Public Class frmMobileLegends
    Private Sub frmMobileLegends_FormClosed(sender As Object, e As FormClosedEventArgs) Handles MyBase.FormClosed
        Me.Dispose()
        frmMainMenu.Show()
    End Sub

    Public Sub LoadMobileLegendsPage(form As Form)
        pnlMobileLegendsPage.Controls.Clear()
        form.TopLevel = False
        form.Dock = DockStyle.Fill
        pnlMobileLegendsPage.Controls.Add(form)
        form.Show()
    End Sub

    Private Sub frmMobileLegends_Load(sender As Object, e As EventArgs) Handles MyBase.Load, Button2.Click
        If conn.State = ConnectionState.Open Then
            conn.Close()
        End If
        btnProfile.Text = LoggedInUsername
        frmMobileLegendsMain.lblMyPoints.Text = GetPoints(LoggedInUserID, 1)
        lblPoints.Text = $"Points : {GetPoints(LoggedInUserID, 1)}"
        picProfile.Image = LoggedInProfilePicture
        If Not pnlMobileLegendsPage.Controls.Contains(frmMobileLegendsMain) Then
            LoadMobileLegendsPage(frmMobileLegendsMain)
        Else
            Me.Close()
        End If
        btnRank.Text = "Rank : " & GetUserRankName(LoggedInUserID, 1) ' 1 = GameID for Mobile Legends
        picRank.Image = GetUserRankImage(LoggedInUserID, 1) ' 1 = GameID for Mobile Legends

    End Sub

    Private Sub btnRank_Click(sender As Object, e As EventArgs) Handles btnRank.Click
        frmRankInfo.ShowDialog()
    End Sub
End Class