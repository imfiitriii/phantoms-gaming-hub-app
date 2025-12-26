Imports System.Data.OleDb
Imports System.IO

Public Class frmUserInfo
    Friend viewedUserID As Integer = -1
    Private Sub frmUserInfo_Load(sender As Object, e As EventArgs) Handles MyBase.Shown

        Dim getProfileCmd As New OleDbCommand("SELECT * FROM Users WHERE UserID = ?", conn)
        getProfileCmd.Parameters.AddWithValue("?", viewedUserID)
        Try
            If conn.State = ConnectionState.Open Then
                conn.Close()
            End If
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
                Dim img() As Byte = CType(reader("ProfilePicture"), Byte())
                If img IsNot Nothing AndAlso img.Length > 0 Then
                    Dim ms As New MemoryStream(img)
                    picPicture.Image = Image.FromStream(ms)
                Else
                    picPicture.Image = Nothing ' Set a default image or leave it blank if no profile picture is available
                End If

            End If
            reader.Close()
            conn.Close()
            lblMLPoints.Text = GetPoints(viewedUserID, 1).ToString()
            lblPUBGPoints.Text = GetPoints(viewedUserID, 2).ToString()
        Catch ex As Exception
            MessageBox.Show("Error retrieving profile data: " & ex.Message)
            If conn.State = ConnectionState.Open Then conn.Close()
        End Try
        lblRankNameML.Text = GetUserRankName(viewedUserID, 1) ' 1 = GameID for Mobile Legends
        lblRankNamePubg.Text = GetUserRankName(viewedUserID, 2) ' 2 = GameID for PUBG
        picMlRankLogo.Image = GetUserRankImage(viewedUserID, 1) ' 1 = GameID for Mobile Legends
        picPubgRankLogo.Image = GetUserRankImage(viewedUserID, 2) ' 2 = GameID for PUBG
    End Sub


End Class