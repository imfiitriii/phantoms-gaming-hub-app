Imports System.Data.OleDb
Imports System.IO
Public Class frmRegister
    Dim gender As String
    Dim showGuide As Boolean = False
    Private Sub Label5_Click(sender As Object, e As EventArgs) Handles Label5.Click
        Me.Close()
    End Sub

    Private Sub picProfile_Click(sender As Object, e As EventArgs) Handles picProfile.Click
        MsgBox("The best image ratio is 1:1 (rectangle). Crop your image into 1:1 ratio first to avoid image stretch.", MsgBoxStyle.Information)
        opfSelectPicture.ShowDialog()
        If opfSelectPicture.FileName <> "" Then
            picProfile.Image = Image.FromFile(opfSelectPicture.FileName)
        End If
    End Sub


    Private Sub btnGender_Click_(sender As Object, e As EventArgs) Handles btnFemale.Click, btnMale.Click
        Dim btn As Button = CType(sender, Button)
        If btn.Name = "btnMale" Then
            btnMale.BackColor = Color.FromArgb(12, 197, 151)
            btnFemale.BackColor = Color.FromArgb(2, 43, 31)
            gender = "Male"
        ElseIf btn.Name = "btnFemale" Then
            btnFemale.BackColor = Color.FromArgb(12, 197, 151)
            btnMale.BackColor = Color.FromArgb(2, 43, 31)
            gender = "Female"
        End If
    End Sub

    Private Sub btnRegister_Click(sender As Object, e As EventArgs) Handles btnRegister.Click
        Dim email As String = LCase(txtEmail.Text)
        If txtUsername.Text = Nothing Or txtEmail.Text = Nothing Or txtPassword.Text = Nothing Or txtPhone.Text = Nothing Or
            cmbRegion.Text = Nothing Or gender = Nothing Then
            MsgBox("Please fill all the information to register.", MsgBoxStyle.Information)
            Exit Sub
        End If
        'email check whether it is valid
        If email.Contains("@") Then
            Dim emailcheck() As String = (email.Split("@"c))
            If emailcheck(1) <> "gmail.com" Or emailcheck(0) = Nothing Then
                MsgBox("Email is invalid. Please use a Gmail account.")
                Exit Sub
            End If
        Else
            MsgBox("Email is invalid. Please use a Gmail account.")
            Exit Sub
        End If

        'Validate phone number
        If Integer.TryParse(txtPhone.Text, Nothing) = False Then
            MsgBox("Phone number is invalid. Please enter a valid number")
            Exit Sub
        ElseIf txtPhone.Text.Length < 9 Then
            MsgBox("Phone number is invalid. Please enter a valid number")
            Exit Sub
        End If

        ' Validate email match
        If txtEmail.Text <> txtConfirmEmail.Text Then
            MessageBox.Show("Emails do not match.")
            Exit Sub
        End If

        ' Validate password match
        If txtPassword.Text <> txtConfirmPassword.Text Then
            MessageBox.Show("Passwords do not match.")
            Exit Sub
        End If

        ' Read profile picture into byte array
        Dim img() As Byte
        If picProfile.Image IsNot Nothing Then
            Using ms As New MemoryStream()
                picProfile.Image.Save(ms, picProfile.Image.RawFormat)
                img = ms.ToArray()
            End Using
        Else
            MsgBox("Enter a profile picture.")
            Exit Sub
        End If


        'checking whether same username or email or phone number is used
        Dim checkSql As String = "SELECT COUNT(*) FROM Users WHERE Username = ? OR Email = ? OR PhoneNumber = ?"
        Dim checkCmd As New OleDbCommand(checkSql, conn)
        checkCmd.Parameters.AddWithValue("?", LCase(txtUsername.Text)) 'all usernames letter are small
        checkCmd.Parameters.AddWithValue("?", txtEmail.Text)
        checkCmd.Parameters.AddWithValue("?", $"{txtPhone.Text}")

        Try
            conn.Open()
            Dim existingCount As Integer = CInt(checkCmd.ExecuteScalar())
            conn.Close()

            If existingCount > 0 Then
                MessageBox.Show("Username,email or phone number already exists. Please use different credentials.")
                Exit Sub
            End If
        Catch ex As Exception
            MessageBox.Show("Error during validity check: " & ex.Message)
            If conn.State = ConnectionState.Open Then conn.Close()
            Exit Sub
        End Try

        ' Run and handle errors
        Try
            conn.Open()
            ' Insert SQL with image
            Dim sql As String = "INSERT INTO Users (Username, FullName, Email, PhoneNumber, Region, Gender, DateOfBirth, [Password], ProfilePicture, UserRole) VALUES (?, ?, ?, ?, ?, ?, ?, ?, ?, ?)"
            Dim cmd As New OleDbCommand(sql, conn)

            ' Assign values from form
            cmd.Parameters.AddWithValue("?", LCase(txtUsername.Text)) 'all usernames letter are in lowercase
            cmd.Parameters.AddWithValue("?", UCase(txtFullName.Text)) 'all fullname letters are in uppercase
            cmd.Parameters.AddWithValue("?", txtEmail.Text)
            cmd.Parameters.AddWithValue("?", txtPhone.Text)
            cmd.Parameters.AddWithValue("?", cmbRegion.Text)
            cmd.Parameters.AddWithValue("?", gender)
            cmd.Parameters.AddWithValue("?", dtpDOB.Value)
            cmd.Parameters.AddWithValue("?", txtPassword.Text)
            cmd.Parameters.AddWithValue("?", img) ' profile picture byte array
            cmd.Parameters.AddWithValue("?", "user") ' Default user role

            cmd.ExecuteNonQuery()

            'setting default game points for each games
            ' Step 1: Get all GameIDs from Games table
            Dim cmdGames As New OleDbCommand("SELECT GameID FROM Games", conn)
            Dim gamesTableReader As OleDbDataReader = cmdGames.ExecuteReader()

            'step 2 : get the newly registered user id
            Dim getIdCmd As New OleDbCommand("SELECT @@IDENTITY", conn) 'gets the id of a recently registered user in this connection
            Dim newUserID As Integer = CInt(getIdCmd.ExecuteScalar())

            ' Step 3: Insert one UserGamePoints row for each game
            While gamesTableReader.Read() ' for each game in games table
                Dim insertCmd As New OleDbCommand("INSERT INTO UserGamePoints (UserID, GameID) VALUES (?, ?)", conn)
                insertCmd.Parameters.AddWithValue("?", newUserID)
                insertCmd.Parameters.AddWithValue("?", gamesTableReader("GameID"))
                insertCmd.ExecuteNonQuery()
            End While

            conn.Close()
            MessageBox.Show("Registration successful!")
            Me.Close()
        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message)
            If conn.State = ConnectionState.Open Then conn.Close()
        End Try

    End Sub

    Private Sub btnRegisterGuide_Click(sender As Object, e As EventArgs) Handles btnRegisterGuide.Click
        If showGuide = False Then
            Dim btnLocation As Point = Me.btnRegisterGuide.PointToScreen(Point.Empty)
            ' Offset the Y position to show the form *under* the button
            frmRegisterGuide.StartPosition = FormStartPosition.Manual
            frmRegisterGuide.Location = New Point(btnLocation.X - (2.35 * btnRegisterGuide.Width), btnLocation.Y + btnRegisterGuide.Height)
            frmRegisterGuide.Owner = Me ' get the profile above the main menu
            frmRegisterGuide.Show()
            showGuide = True
        Else
            frmRegisterGuide.Hide()
            showGuide = False
        End If

    End Sub

    Private Sub frmMainMenu_LocationChanged(sender As Object, e As EventArgs) Handles MyBase.LocationChanged
        Dim btnLocation As Point = Me.btnRegisterGuide.PointToScreen(Point.Empty)
        frmRegisterGuide.Location = New Point(btnLocation.X - (2.35 * btnRegisterGuide.Width), btnLocation.Y + btnRegisterGuide.Height)
    End Sub

End Class