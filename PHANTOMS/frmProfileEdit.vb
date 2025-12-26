Imports System.Data.OleDb
Imports System.IO
Public Class frmProfileEdit
    Private Sub frmProfileEdit_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim getProfileCmd As New OleDbCommand("SELECT * FROM Users WHERE UserID = ?", conn)
        getProfileCmd.Parameters.AddWithValue("?", LoggedInUserID)
        Try
            conn.Open()
            Dim reader As OleDbDataReader = getProfileCmd.ExecuteReader()
            If reader.HasRows Then
                reader.Read()
                txtUsername.Text = reader("Username").ToString()
                lblFullName.Text = reader("FullName").ToString()
                txtEmail.Text = reader("Email").ToString()
                txtPhoneNumber.Text = reader("PhoneNumber").ToString()
                If Not IsDBNull(reader("ProfilePicture")) Then
                    Dim imgData As Byte() = CType(reader("ProfilePicture"), Byte())
                    Using ms As New IO.MemoryStream(imgData)
                        picProfilePicture.Image = Image.FromStream(ms)
                    End Using
                End If
            End If
            reader.Close()
        Catch ex As Exception
            MessageBox.Show("Error loading profile data: " & ex.Message)
        Finally
            conn.Close()
        End Try
    End Sub

    Private Sub picProfilePicture_Click(sender As Object, e As EventArgs) Handles picProfilePicture.Click
        MsgBox("The best image ratio is 1:1 (rectangle). Crop your image into 1:1 ratio first to avoid image stretch.", MsgBoxStyle.Information)
        opfSelectPicture.ShowDialog()
        If opfSelectPicture.FileName <> "" Then
            picProfilePicture.Image = Image.FromFile(opfSelectPicture.FileName)
        End If
    End Sub

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        Dim email As String = LCase(txtEmail.Text)
        If txtEmail.Text = "" Or txtPhoneNumber.Text = "" Or txtUsername.Text = "" Or cmbRegion.Text = "" Then
            MsgBox("Please fill in all fields.")
            Exit Sub
        End If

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

        If Integer.TryParse(txtPhoneNumber.Text, Nothing) = False Then
            MsgBox("Phone number is invalid. Please enter a valid number")
            Exit Sub
        ElseIf txtPhoneNumber.Text.Length < 9 Then
            MsgBox("Phone number is invalid. Please enter a valid number")
            Exit Sub
        End If

        ' Read profile picture into byte array
        Dim img() As Byte
        If picProfilePicture.Image IsNot Nothing Then
            Using clonedImage As New Bitmap(picProfilePicture.Image)
                Using ms As New IO.MemoryStream()
                    clonedImage.Save(ms, System.Drawing.Imaging.ImageFormat.Png)
                    img = ms.ToArray()
                End Using
            End Using
        Else
            MsgBox("Enter a profile picture.")
            Exit Sub
        End If

        'checking whether same username or email or phone number is used
        conn.Open()
        ' First, check if new username is taken by someone else
        Dim checkUsername As String = "SELECT * FROM Users WHERE Username = ? AND UserID <> ?"
        Using cmd As New OleDbCommand(checkUsername, conn)
            cmd.Parameters.AddWithValue("?", LCase(txtUsername.Text))
            cmd.Parameters.AddWithValue("?", LoggedInUserID)
            Dim reader = cmd.ExecuteReader()
            If reader.HasRows Then
                MsgBox("Username is already taken.")
                reader.Close()
                Exit Sub
            End If
            reader.Close()
        End Using

        ' Then, check email
        Dim checkEmail As String = "SELECT * FROM Users WHERE Email = ? AND UserID <> ?"
        Using cmd As New OleDbCommand(checkEmail, conn)
            cmd.Parameters.AddWithValue("?", LCase(txtEmail.Text))
            cmd.Parameters.AddWithValue("?", LoggedInUserID)
            Dim reader = cmd.ExecuteReader()
            If reader.HasRows Then
                MsgBox("Email is already taken.")
                reader.Close()
                Exit Sub
            End If
            reader.Close()
        End Using

        ' Then, check phone
        Dim checkPhone As String = "SELECT * FROM Users WHERE PhoneNumber = ? AND UserID <> ?"
        Using cmd As New OleDbCommand(checkPhone, conn)
            cmd.Parameters.AddWithValue("?", txtPhoneNumber.Text)
            cmd.Parameters.AddWithValue("?", LoggedInUserID)
            Dim reader = cmd.ExecuteReader()
            If reader.HasRows Then
                MsgBox("Phone number is already taken.")
                reader.Close()
                Exit Sub
            End If
            reader.Close()
        End Using
        conn.Close()

        ' Update profile data
        Dim updateCmd As New OleDbCommand("UPDATE Users SET Username = ?, Email = ?, PhoneNumber = ?, ProfilePicture = ? WHERE UserID = ?", conn)
        updateCmd.Parameters.AddWithValue("?", LCase(txtUsername.Text))
        updateCmd.Parameters.AddWithValue("?", txtEmail.Text)
        updateCmd.Parameters.AddWithValue("?", $"{txtPhoneNumber.Text}")
        updateCmd.Parameters.AddWithValue("?", img)
        updateCmd.Parameters.AddWithValue("?", LoggedInUserID)
        Try
            conn.Open()
            If updateCmd.ExecuteNonQuery() > 0 Then
                MsgBox("Profile updated successfully!", MsgBoxStyle.Information)
                ' Update the main menu labels
                frmMainMenu.btnProfile.Text = LCase(txtUsername.Text)
                frmProfile.lblUsername.Text = LCase(txtUsername.Text)
                frmProfile.lblEmail.Text = txtEmail.Text
                frmProfile.lblPhoneNumber.Text = $"{txtPhoneNumber.Text}"
                If picProfilePicture.Image IsNot Nothing Then
                    Using clonedImage As New Bitmap(picProfilePicture.Image)
                        Using ms As New IO.MemoryStream()
                            clonedImage.Save(ms, System.Drawing.Imaging.ImageFormat.Png)
                            frmMainMenu.picProfilePicture.Image = Image.FromStream(ms)
                            frmProfile.picPicture.Image = Image.FromStream(ms)
                            LoggedInProfilePicture = Image.FromStream(ms)
                        End Using
                    End Using
                End If
                Me.Close()
            Else
                MsgBox("Failed to update profile. Please try again later.", MsgBoxStyle.Critical)
            End If
        Catch ex As Exception
            MessageBox.Show("Error updating profile: " & ex.Message)
        Finally
            conn.Close()
        End Try
    End Sub
End Class