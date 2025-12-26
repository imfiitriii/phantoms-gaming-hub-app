Imports System.Data.OleDb

Public Class frmMainMenu
    Dim showProfile As Boolean = False
    Dim profileForm As New frmProfile

    Public Sub LoadPage(form As Form)
        Panel2.Controls.Clear()
        form.TopLevel = False
        form.Dock = DockStyle.Fill
        Panel2.Controls.Add(form)
        form.Show()

    End Sub
    Private Sub frmMainMenu_Load(sender As Object, e As EventArgs) Handles MyBase.Shown, btnHome.Click
        LoadPage(frmHome)
        btnProfile.Text = LoggedInUsername
        picProfilePicture.Image = LoggedInProfilePicture

        Dim checkLastClaimCmd As New OleDbCommand("SELECT PhantomsCoins, LastClaimCoin FROM Users WHERE UserID = ?", conn)
        checkLastClaimCmd.Parameters.AddWithValue("?", LoggedInUserID)
        Try
            conn.Open()
            Dim reader As OleDbDataReader = checkLastClaimCmd.ExecuteReader()
            If reader.HasRows Then
                reader.Read()
                lblMyCoins.Text = reader("PhantomsCoins").ToString()
                If Not IsDBNull(reader("LastClaimCoin")) Then
                    Dim lastTime As DateTime = Convert.ToDateTime(reader("LastClaimCoin"))
                    If Date.Now.Subtract(lastTime).TotalHours < 24 Then
                        btnDailyLogin.BackColor = Color.FromArgb(17, 17, 17)
                        btnDailyLogin.ForeColor = Color.Aquamarine
                        conn.Close()
                    Else
                        btnDailyLogin.BackColor = Color.Aquamarine
                        btnDailyLogin.ForeColor = Color.FromArgb(17, 17, 17)
                    End If
                Else
                    btnDailyLogin.BackColor = Color.Aquamarine
                    btnDailyLogin.ForeColor = Color.FromArgb(17, 17, 17)
                End If
            End If
            reader.Close()
            conn.Close()
        Catch ex As Exception
            MessageBox.Show("Error retrieving coins : " & ex.Message)
            If conn.State = ConnectionState.Open Then conn.Close()
            Exit Sub
        End Try

    End Sub

    Private Sub frmMainMenu_FormClosed(sender As Object, e As FormClosedEventArgs) Handles MyBase.FormClosed
        End
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles btnCommunity.Click
        LoadPage(frmGameCommunity)
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles btnShop.Click
        LoadPage(frmShop)
    End Sub

    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles btnDailyLogin.Click
        Dim checkLastClaimCmd As New OleDbCommand("SELECT LastClaimCoin FROM Users WHERE UserID = ?", conn)
        checkLastClaimCmd.Parameters.AddWithValue("?", LoggedInUserID)

        Try
            conn.Open()
            Dim reader As OleDbDataReader = checkLastClaimCmd.ExecuteReader()
            If reader.HasRows Then
                reader.Read()
                If Not IsDBNull(reader("LastClaimCoin")) Then
                    Dim lastTime As DateTime = Convert.ToDateTime(reader("LastClaimCoin"))
                    If Date.Now.Subtract(lastTime).TotalHours < 24 Then
                        MsgBox("You can only claim PHANTOMS Coins once every 24 hours." & vbNewLine & $"Remaining hours : {24 - Date.Now.Subtract(lastTime).TotalHours:F2}h", MsgBoxStyle.Information)
                        conn.Close()
                        Exit Sub
                    End If
                End If
            End If
            reader.Close()
            conn.Close()

            Dim claimCmd As New OleDbCommand("UPDATE Users SET LastClaimCoin = Now(), PhantomsCoins = PhantomsCoins + 5 WHERE UserID = ?", conn)
            claimCmd.Parameters.AddWithValue("?", LoggedInUserID)
            conn.Open()
            If claimCmd.ExecuteNonQuery() > 0 Then
                MsgBox("You have successfully claimed 5 PHANTOMS Coins!", MsgBoxStyle.Information)
                btnDailyLogin.BackColor = Color.FromArgb(17, 17, 17)
                btnDailyLogin.ForeColor = Color.Aquamarine
            Else
                MsgBox("Failed to claim PHANTOMS Coins. Please try again later.", MsgBoxStyle.Critical)
            End If
            conn.Close()


        Catch ex As Exception
            MessageBox.Show("Error claiming coins: " & ex.Message)
            If conn.State = ConnectionState.Open Then conn.Close()
            Exit Sub
        End Try

        ' ' Update the label to show the new coin balance
        Dim getCoinsCmd As New OleDbCommand("SELECT PhantomsCoins FROM Users WHERE UserID = ?", conn)
        getCoinsCmd.Parameters.AddWithValue("?", LoggedInUserID)
        Try
            conn.Open()
            Dim reader As OleDbDataReader = getCoinsCmd.ExecuteReader()
            If reader.HasRows Then
                reader.Read()
                lblMyCoins.Text = reader("PhantomsCoins").ToString()
            End If
            reader.Close()
            conn.Close()
        Catch ex As Exception
            MessageBox.Show("Error retrieving coins: " & ex.Message)
            If conn.State = ConnectionState.Open Then conn.Close()
        End Try
    End Sub

    Private Sub btnProfile_Click(sender As Object, e As EventArgs) Handles btnProfile.Click
        If showProfile = False Then
            Dim btnLocation As Point = Me.btnProfile.PointToScreen(Point.Empty)
            ' Offset the Y position to show the form *under* the button
            profileForm.StartPosition = FormStartPosition.Manual
            profileForm.Location = New Point(btnLocation.X - (2.35 * btnProfile.Width), btnLocation.Y + btnProfile.Height)
            profileForm.Owner = Me ' get the profile above the main menu
            profileForm.Show()
            showProfile = True
        Else
            profileForm.Hide()
            showProfile = False
        End If

    End Sub

    Private Sub frmMainMenu_LocationChanged(sender As Object, e As EventArgs) Handles MyBase.LocationChanged
        Dim btnLocation As Point = Me.btnProfile.PointToScreen(Point.Empty)
        profileForm.Location = New Point(btnLocation.X - (2.35 * btnProfile.Width), btnLocation.Y + btnProfile.Height)
    End Sub
End Class