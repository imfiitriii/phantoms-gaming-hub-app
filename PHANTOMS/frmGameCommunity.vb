Public Class frmGameCommunity
    Public Sub LoadGameCommunity(game As Form)
        frmMainMenu.Hide()
        game.Show()
    End Sub

    Private Sub Button8_Click(sender As Object, e As EventArgs) Handles btnMobileLegends.Click
        LoadGameCommunity(frmMobileLegends)
    End Sub

    Private Sub Button7_Click(sender As Object, e As EventArgs) Handles Button7.Click
        LoadGameCommunity(frmPUBG)
    End Sub
End Class