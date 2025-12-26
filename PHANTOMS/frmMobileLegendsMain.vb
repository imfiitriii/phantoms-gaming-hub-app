Imports System.Data.OleDb
Imports System.IO

Public Class frmMobileLegendsMain
    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles btnTeamUp.Click
        frmMobileLegends.LoadMobileLegendsPage(frmMobileLegendsTeamup)
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles btnBeAMentor.Click
        frmMobileLegends.LoadMobileLegendsPage(frmMobileLegendsMentoring)
    End Sub

    Private Sub frmMobileLegendsMain_Load(sender As Object, e As EventArgs) Handles MyBase.Load, btnRefresh.Click
        Dim sql As String = "SELECT TOP 5 Users.Username, Users.UserID, Users.ProfilePicture, UserGamePoints.Points " &
                             "From UserGamePoints " &
                             "INNER JOIN Users ON UserGamePoints.UserID = Users.UserID " &
                             "WHERE UserGamePoints.GameID = ? " &
                             "ORDER BY UserGamePoints.Points DESC"

        Dim cmd As New OleDbCommand(sql, conn)
        cmd.Parameters.AddWithValue("?", 1) ' GameID = 1 for Mobile Legends

        'loading top 5 players in leaderboard
        Try
            conn.Open()
            Dim reader As OleDbDataReader = cmd.ExecuteReader()

            Dim index As Integer = 1
            While reader.Read()
                Dim username As String = reader("Username").ToString()
                Dim points As String = reader("Points").ToString()
                Dim userID As Integer = Convert.ToInt32(reader("UserID"))
                Dim profilePicture As Image = Nothing
                If Not IsDBNull(reader("ProfilePicture")) Then
                    'initialize user profile picture
                    Dim img() As Byte = CType(reader("ProfilePicture"), Byte())
                    Dim ms As New MemoryStream(img)
                    profilePicture = Image.FromStream(ms)
                End If


                ' Show username and points in different labels
                Select Case index
                    Case 1
                        lblNo1.Text = username
                        lblNo1.Tag = userID ' Store UserID in the Tag property for future reference
                        lblPoints1.Text = points
                        picNo1.Image = profilePicture
                    Case 2
                        lblNo2.Text = username
                        lblNo2.Tag = userID ' Store UserID in the Tag property for future reference
                        lblPoints2.Text = points
                        picNo2.Image = profilePicture
                    Case 3
                        lblNo3.Text = username
                        lblNo3.Tag = userID ' Store UserID in the Tag property for future reference
                        lblPoints3.Text = points
                        picNo3.Image = profilePicture
                    Case 4
                        lblNo4.Text = username
                        lblNo4.Tag = userID ' Store UserID in the Tag property for future reference
                        lblPoints4.Text = points
                        picNo4.Image = profilePicture
                    Case 5
                        lblNo5.Text = username
                        lblNo5.Tag = userID ' Store UserID in the Tag property for future reference
                        lblPoints5.Text = points
                        picNo5.Image = profilePicture
                End Select

                index += 1
            End While

            reader.Close()
            conn.Close()
        Catch ex As Exception
            MessageBox.Show("Error loading leaderboard: " & ex.Message)
            If conn.State = ConnectionState.Open Then conn.Close()
        End Try

        Dim rankSql As String = $"SELECT COUNT(*) + 1 FROM UserGamePoints WHERE GameID = ? AND Points > {GetPoints(LoggedInUserID, 1)}"

        Dim rankCmd As New OleDbCommand(rankSql, conn)
        rankCmd.Parameters.AddWithValue("?", 1) ' GameID (e.g. Mobile Legends)

        Try
            conn.Open()
            Dim userRank = rankCmd.ExecuteScalar()
            conn.Close()

            If userRank IsNot Nothing Then
                lblMyRank.Text = $"#{userRank}"
            Else
                lblMyRank.Text = "#N/A"
            End If
            lblMyPoints.Text = $"{GetPoints(LoggedInUserID, 1)}"
        Catch ex As Exception
            MessageBox.Show("Error retrieving user rank: " & ex.Message)
            If conn.State = ConnectionState.Open Then conn.Close()
        End Try
        picRank1.Image = GetUserRankImage(CInt(lblNo1.Tag), 1) ' 1 = GameID for Mobile Legends
        picRank2.Image = GetUserRankImage(CInt(lblNo2.Tag), 1) ' 1 = GameID for Mobile Legends
        picRank3.Image = GetUserRankImage(CInt(lblNo3.Tag), 1) ' 1 = GameID for Mobile Legends
        picRank4.Image = GetUserRankImage(CInt(lblNo4.Tag), 1) ' 1 = GameID for Mobile Legends
        picRank5.Image = GetUserRankImage(CInt(lblNo5.Tag), 1) ' 1 = GameID for Mobile Legends

    End Sub

    Private Sub btnAssessment_Click(sender As Object, e As EventArgs) Handles btnEvalYourSkills.Click, btnAssessment.Click
        frmMobileLegendsAssessment.ShowDialog()
    End Sub

    Private Sub lblNo1_Click(sender As Object, e As EventArgs) Handles lblNo5.Click, lblNo4.Click, lblNo3.Click, lblNo2.Click, lblNo1.Click
        Dim lbl As Label = CType(sender, Label)
        frmUserInfo.viewedUserID = Convert.ToInt32(lbl.Tag) ' Get the UserID from the Tag property
        frmUserInfo.ShowDialog() ' Show the user info dialog
    End Sub


End Class
