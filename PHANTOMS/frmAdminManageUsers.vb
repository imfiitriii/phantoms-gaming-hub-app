Imports System.Data.OleDb

Public Class frmAdminManageUsers
    Dim userGender As String
    Dim viewedUserID As Integer = -1
    Private Sub LoadUsers(Optional searchUsername As String = "")
        dgvUsers.Rows.Clear()

        Dim sql As String = "SELECT * FROM Users" ' Select all relevant fields from the Users table
        If searchUsername <> "" Then
            sql &= " WHERE Username LIKE ?" ' Add a WHERE clause to filter by username
        End If

        Dim cmd As New OleDbCommand(sql, conn)
        If searchUsername <> "" Then
            cmd.Parameters.AddWithValue("?", "%" & searchUsername & "%")
        End If


        conn.Open()
        Dim reader = cmd.ExecuteReader()
        While reader.Read()
            dgvUsers.Rows.Add(reader("UserID"), reader("Username"), reader("FullName"), reader("PhoneNumber"), reader("Email"), reader("Gender"), reader("Region"), reader("DateOfBirth"), reader("ProfilePicture"))
        End While
        conn.Close()

    End Sub
    Private Sub frmAdminManageUsers_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadUsers() ' Load all users when the form loads
        Dim row As DataGridViewRow = dgvUsers.Rows(0)
        viewedUserID = CInt(row.Cells("UserID").Value) ' Get the UserID of the selected user
        txtFullName.Text = row.Cells("FullName").Value?.ToString()
        txtUsername.Text = row.Cells("Username").Value?.ToString()
        txtPhone.Text = row.Cells("PhoneNumber").Value?.ToString()
        txtEmail.Text = row.Cells("Email").Value?.ToString()
        cmbRegion.Text = row.Cells("UserRegion").Value?.ToString()
        userGender = row.Cells("Gender").Value?.ToString()
        If userGender = "Male" Then
            btnMale.BackColor = Color.FromArgb(12, 197, 151)
            btnFemale.BackColor = Color.FromArgb(2, 43, 31)
        ElseIf userGender = "Female" Then
            btnFemale.BackColor = Color.FromArgb(12, 197, 151)
            btnMale.BackColor = Color.FromArgb(2, 43, 31)
        End If
        dtpDOB.Value = CDate(row.Cells("DOB").Value) ' Assuming DateOfBirth is a DateTime field
        ' Load the profile picture if available
        If Not IsDBNull(row.Cells("ProfilePicture").Value) Then
            Dim imageBytes() As Byte = CType(row.Cells("ProfilePicture").Value, Byte())
            Using ms As New IO.MemoryStream(imageBytes)
                picProfilePicture.Image = Image.FromStream(ms)
            End Using
        Else
            picProfilePicture.Image = Nothing ' Or set a default image
        End If
    End Sub

    'Private Sub dgvUsers_CellEndEdit(sender As Object, e As DataGridViewCellEventArgs) Handles dgvUsers.CellEndEdit
    '    Try
    '        Dim row = dgvUsers.Rows(e.RowIndex) ' Get the row that was viewed and edited

    '        Dim userID As Integer = CInt(row.Cells("UserID").Value)
    '        Dim username As String = row.Cells("Username").Value?.ToString()
    '        Dim fullName As String = row.Cells("FullName").Value?.ToString()
    '        Dim phoneNumber As String = row.Cells("PhoneNumber").Value?.ToString()
    '        Dim email As String = row.Cells("Email").Value?.ToString()
    '        Dim gender As String = row.Cells("Gender").Value?.ToString()

    '        ' Optional: Basic empty check
    '        If String.IsNullOrWhiteSpace(username) OrElse String.IsNullOrWhiteSpace(email) Then
    '            MessageBox.Show("Username and Email cannot be empty.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning)
    '            LoadUsers() ' Reload original values
    '            Exit Sub
    '        End If

    '        ' check if username already exists
    '        Dim checkSql As String = "SELECT COUNT(*) FROM Users WHERE Username = ? AND UserID <> ?"
    '        Dim checkCmd As New OleDbCommand(checkSql, conn)
    '        checkCmd.Parameters.AddWithValue("?", username)
    '        checkCmd.Parameters.AddWithValue("?", userID) ' Exclude the current user from the check
    '        conn.Open()
    '        Dim count As Integer = CInt(checkCmd.ExecuteScalar())
    '        conn.Close()
    '        If count > 0 Then
    '            MessageBox.Show("Username already exists. Please choose a different username.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning)
    '            LoadUsers() ' Reload original values
    '            Exit Sub
    '        End If

    '        Dim sql As String = "UPDATE Users SET Username = ?, FullName = ?, PhoneNumber = ?, Email = ?, Gender = ? WHERE UserID = ?"
    '        Dim cmd As New OleDbCommand(sql, conn)
    '        cmd.Parameters.AddWithValue("?", username)
    '        cmd.Parameters.AddWithValue("?", fullName)
    '        cmd.Parameters.AddWithValue("?", phoneNumber)
    '        cmd.Parameters.AddWithValue("?", email)
    '        cmd.Parameters.AddWithValue("?", gender)
    '        cmd.Parameters.AddWithValue("?", userID) ' Add the UserID parameter to identify which user to update
    '        conn.Open()
    '        cmd.ExecuteNonQuery()
    '        conn.Close()
    '        MessageBox.Show("User information updated.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
    '    Catch ex As Exception
    '        MessageBox.Show("Error: " & ex.Message, "Update Failed", MessageBoxButtons.OK, MessageBoxIcon.Error)
    '    Finally
    '        If conn.State = ConnectionState.Open Then
    '            conn.Close() ' Ensure the connection is closed in case of an error
    '        End If
    '    End Try
    'End Sub
    Private Sub btnGender_Click_(sender As Object, e As EventArgs) Handles btnFemale.Click, btnMale.Click
        Dim btn As Button = CType(sender, Button)
        If btn.Name = "btnMale" Then
            btnMale.BackColor = Color.FromArgb(12, 197, 151)
            btnFemale.BackColor = Color.FromArgb(2, 43, 31)
            userGender = "Male"
        ElseIf btn.Name = "btnFemale" Then
            btnFemale.BackColor = Color.FromArgb(12, 197, 151)
            btnMale.BackColor = Color.FromArgb(2, 43, 31)
            userGender = "Female"
        End If
    End Sub

    Private Sub dgvUsers_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvUsers.CellClick
        If e.RowIndex >= 0 Then
            Dim row As DataGridViewRow = dgvUsers.Rows(e.RowIndex)
            viewedUserID = CInt(row.Cells("UserID").Value) ' Get the UserID of the selected user
            txtFullName.Text = row.Cells("FullName").Value?.ToString()
            txtUsername.Text = row.Cells("Username").Value?.ToString()
            txtPhone.Text = row.Cells("PhoneNumber").Value?.ToString()
            txtEmail.Text = row.Cells("Email").Value?.ToString()
            cmbRegion.Text = row.Cells("UserRegion").Value?.ToString()
            userGender = row.Cells("Gender").Value?.ToString()
            If userGender = "Male" Then
                btnMale.BackColor = Color.FromArgb(12, 197, 151)
                btnFemale.BackColor = Color.FromArgb(2, 43, 31)
            ElseIf userGender = "Female" Then
                btnFemale.BackColor = Color.FromArgb(12, 197, 151)
                btnMale.BackColor = Color.FromArgb(2, 43, 31)
            End If
            dtpDOB.Value = CDate(row.Cells("DOB").Value) ' Assuming DateOfBirth is a DateTime field
            ' Load the profile picture if available
            If Not IsDBNull(row.Cells("ProfilePicture").Value) Then
                Dim imageBytes() As Byte = CType(row.Cells("ProfilePicture").Value, Byte())
                Using ms As New IO.MemoryStream(imageBytes)
                    picProfilePicture.Image = Image.FromStream(ms)
                End Using
            Else
                picProfilePicture.Image = Nothing ' Or set a default image
            End If
        End If

    End Sub

    Private Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        LoadUsers(txtSearch.Text.Trim()) ' Load users based on the search input
    End Sub

    Private Sub btnBanUser_Click(sender As Object, e As EventArgs) Handles btnBanUser.Click
        Dim userToBan As String = InputBox("Enter the exact username Of the user To ban:", "Ban User")
        If String.IsNullOrWhiteSpace(userToBan) Then
            MessageBox.Show("Username cannot be empty.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If
        Dim sql As String = "UPDATE Users SET BanStatus = 'Banned' WHERE Username = ?"
        Dim cmd As New OleDbCommand(sql, conn)
        cmd.Parameters.AddWithValue("?", userToBan)

        Try
            conn.Open()
            Dim count As Integer = CInt(cmd.ExecuteNonQuery())
            If count = 0 Then
                MessageBox.Show("No user found with the specified username.", "Ban Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                conn.Close()
                Exit Sub
            End If
            conn.Close()
            MessageBox.Show("User banned successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
            LoadUsers() ' Reload the user list to reflect changes
        Catch ex As Exception
            MessageBox.Show("Error banning user: " & ex.Message, "Ban Failed", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            If conn.State = ConnectionState.Open Then
                conn.Close() ' Ensure the connection is closed in case of an error
            End If
        End Try
    End Sub

    Private Sub btnUnbanUser_Click(sender As Object, e As EventArgs) Handles btnUnbanUser.Click
        Dim userToUnban As String = InputBox("Enter the exact username of the user to unban:", "Unban User")
        If String.IsNullOrWhiteSpace(userToUnban) Then
            MessageBox.Show("Username cannot be empty.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If
        Dim sql As String = "UPDATE Users SET BanStatus = 'Unbanned' WHERE Username = ?"
        Dim cmd As New OleDbCommand(sql, conn)
        cmd.Parameters.AddWithValue("?", userToUnban)
        Try
            conn.Open()
            Dim count As Integer = CInt(cmd.ExecuteNonQuery())
            If count = 0 Then
                MessageBox.Show("No user found with the specified username.", "Ban Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                conn.Close()
                Exit Sub
            End If
            conn.Close()
            MessageBox.Show("User unbanned successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
            LoadUsers() ' Reload the user list to reflect changes
        Catch ex As Exception
            MessageBox.Show("Error unbanning user: " & ex.Message, "Unban Failed", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            If conn.State = ConnectionState.Open Then
                conn.Close() ' Ensure the connection is closed in case of an error
            End If
        End Try
    End Sub



    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        If dgvUsers.SelectedRows.Count = 0 Then
            MessageBox.Show("Please select a user first.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If
        Dim email As String = LCase(txtEmail.Text)
        If txtUsername.Text = Nothing Or txtEmail.Text = Nothing Or txtPhone.Text = Nothing Or
            cmbRegion.Text = Nothing Or userGender = Nothing Then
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

        'checking whether same username or email or phone number is used
        conn.Open()
        ' First, check if new username is taken by someone else
        Dim checkUsername As String = "SELECT * FROM Users WHERE Username = ? AND UserID <> ?"
        Using cmd As New OleDbCommand(checkUsername, conn)
            cmd.Parameters.AddWithValue("?", LCase(txtUsername.Text))
            cmd.Parameters.AddWithValue("?", viewedUserID)
            Dim reader = cmd.ExecuteReader()
            If reader.HasRows Then
                MsgBox("Username is already taken.")
                reader.Close()
                conn.Close()
                Exit Sub
            End If
            reader.Close()
        End Using

        ' Then, check email
        Dim checkEmail As String = "SELECT * FROM Users WHERE Email = ? AND UserID <> ?"
        Using cmd As New OleDbCommand(checkEmail, conn)
            cmd.Parameters.AddWithValue("?", LCase(txtEmail.Text))
            cmd.Parameters.AddWithValue("?", viewedUserID)
            Dim reader = cmd.ExecuteReader()
            If reader.HasRows Then
                MsgBox("Email is already taken.")
                reader.Close()
                conn.Close()
                Exit Sub
            End If
            reader.Close()
        End Using

        ' Then, check phone
        Dim checkPhone As String = "SELECT * FROM Users WHERE PhoneNumber = ? AND UserID <> ?"
        Using cmd As New OleDbCommand(checkPhone, conn)
            cmd.Parameters.AddWithValue("?", txtPhone.Text)
            cmd.Parameters.AddWithValue("?", viewedUserID)
            Dim reader = cmd.ExecuteReader()
            If reader.HasRows Then
                MsgBox("Phone number is already taken.")
                reader.Close()
                conn.Close()
                Exit Sub
            End If
            reader.Close()
        End Using
        conn.Close()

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

        ' Update profile data
        Dim updateCmd As New OleDbCommand("UPDATE Users SET Username = ?, FullName = ?, Email = ?, PhoneNumber = ?, Region = ?, Gender = ?, DateOfBirth = ?, ProfilePicture = ? WHERE UserID = ?", conn)
        updateCmd.Parameters.AddWithValue("?", LCase(txtUsername.Text))
        updateCmd.Parameters.AddWithValue("?", UCase(txtFullName.Text))
        updateCmd.Parameters.AddWithValue("?", LCase(txtEmail.Text))
        updateCmd.Parameters.AddWithValue("?", $"{txtPhone.Text}")
        If cmbRegion.SelectedItem IsNot Nothing Then
            updateCmd.Parameters.AddWithValue("?", cmbRegion.SelectedItem.ToString())
        Else
            updateCmd.Parameters.AddWithValue("?", DBNull.Value) ' Handle case where no region is selected
        End If
        updateCmd.Parameters.AddWithValue("?", userGender)
        updateCmd.Parameters.AddWithValue("?", dtpDOB.Value)
        updateCmd.Parameters.AddWithValue("?", img)
        updateCmd.Parameters.AddWithValue("?", viewedUserID)
        Try
            conn.Open()
            updateCmd.ExecuteNonQuery()
            MsgBox("User info updated", MsgBoxStyle.Information)
        Catch ex As Exception
            MessageBox.Show("Error updating profile: " & ex.Message)
        Finally
            conn.Close()
            LoadUsers()
        End Try
    End Sub

    Private Sub picProfilePicture_Click(sender As Object, e As EventArgs) Handles picProfilePicture.Click
        If opfSelectPicture.ShowDialog() = DialogResult.OK Then
            Dim filePath As String = opfSelectPicture.FileName
            If IO.File.Exists(filePath) Then
                picProfilePicture.Image = Image.FromFile(filePath)
            Else
                MsgBox("Selected file does not exist.", MsgBoxStyle.Exclamation)
            End If
        End If
    End Sub
End Class