Imports System.Data.OleDb

Public Class frmProfile
    Private Sub btnUseCoins_Click(sender As Object, e As EventArgs) Handles btnEdit.Click
        frmProfileEdit.Owner = Me ' get the edit form above the profile form
        frmProfileEdit.ShowDialog()
    End Sub

    Private Sub frmProfile_Load(sender As Object, e As EventArgs) Handles MyBase.Shown, btnRefresh.Click
        ' Load user profile data from the database
        Dim getProfileCmd As New OleDbCommand("SELECT * FROM Users WHERE UserID = ?", conn)
        getProfileCmd.Parameters.AddWithValue("?", LoggedInUserID)
        Try
            conn.Open()
            Dim reader As OleDbDataReader = getProfileCmd.ExecuteReader()
            If reader.HasRows Then
                reader.Read()
                lblUsername.Text = reader("Username").ToString()
                lblUserID.Text = reader("UserID").ToString()
                Dim dob As Date = CDate(reader("DateOfBirth"))
                Dim Age As Integer = Date.Now.Year - dob.Year
                If dob < Date.Now.AddYears(Age) Then
                    Age -= 1
                End If
                lblAge.Text = Age.ToString()
                lblFullName.Text = reader("FullName").ToString()
                lblGender.Text = reader("Gender").ToString()
                lblEmail.Text = reader("Email").ToString()
                lblPhoneNumber.Text = reader("PhoneNumber").ToString()
                picPicture.Image = LoggedInProfilePicture

            End If
            reader.Close()
            conn.Close()
            lblMLPoints.Text = GetPoints(LoggedInUserID, 1).ToString()
            lblPUBGPoints.Text = GetPoints(LoggedInUserID, 2).ToString()
        Catch ex As Exception
            MessageBox.Show("Error retrieving profile data: " & ex.Message)
            If conn.State = ConnectionState.Open Then conn.Close()
        End Try
        lblRankNameML.Text = GetUserRankName(LoggedInUserID, 1) ' 1 = GameID for Mobile Legends
        lblRankNamePubg.Text = GetUserRankName(LoggedInUserID, 2) ' 2 = GameID for PUBG
        picMlRankLogo.Image = GetUserRankImage(LoggedInUserID, 1) ' 1 = GameID for Mobile Legends
        picPubgRankLogo.Image = GetUserRankImage(LoggedInUserID, 2) ' 2 = GameID for PUBG
    End Sub


End Class