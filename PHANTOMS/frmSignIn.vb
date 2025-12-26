Imports System.Data.OleDb
Imports System.Drawing.Text
Imports System.Runtime.InteropServices
Public Class frmSignIn
    Private Sub Button1_MouseEnter(sender As Object, e As EventArgs) Handles btnSignIn.MouseEnter
        btnSignIn.ForeColor = Color.Black
    End Sub

    Private Sub Button1_MouseLeave(sender As Object, e As EventArgs) Handles btnSignIn.MouseLeave
        btnSignIn.ForeColor = Color.White
    End Sub

    Private Sub Label5_Click(sender As Object, e As EventArgs) Handles Label5.Click
        frmRegister.ShowDialog()
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles btnSignIn.Click

        Try
            If txtUsername.Text = "" Or txtPassword.Text = "" Then
                MessageBox.Show("Please enter both username and password.")
                Exit Sub
            End If

            Dim cmd As New OleDbCommand("SELECT * FROM Users WHERE Username = ? AND Password = ?", conn)
            cmd.Parameters.AddWithValue("?", LCase(txtUsername.Text))
            cmd.Parameters.AddWithValue("?", txtPassword.Text)

            conn.Open()
            Dim reader As OleDbDataReader = cmd.ExecuteReader()

            If reader.HasRows Then
                'assign signed in username and id into global variable
                reader.Read()
                Dim passwordString As String = reader("Password").ToString() ' check the password from the database
                If passwordString <> txtPassword.Text Then
                    MessageBox.Show("Invalid username or password.")
                    conn.Close()
                    Exit Sub
                End If

                ' check whether the user is banned or not
                If reader("BanStatus").ToString() = "Banned" Then
                    MessageBox.Show("Your account is banned. Please contact support for more information.")
                    conn.Close()
                    Exit Sub
                End If

                LoggedInUsername = reader("Username").ToString()
                LoggedInUserID = CInt(reader("UserID"))
                If Not IsDBNull(reader("ProfilePicture")) Then
                    Dim imageBytes() As Byte = CType(reader("ProfilePicture"), Byte())
                    Using ms As New IO.MemoryStream(imageBytes)
                        LoggedInProfilePicture = Image.FromStream(ms)
                    End Using
                Else
                    ' Set a default image from resources or file if empty
                    LoggedInProfilePicture = My.Resources.Untitled_design__1___1__removebg_preview ' <- default picture have one in Resources
                End If
                MessageBox.Show("Login successful!")

                ' Open main menu form
                If reader("UserRole").ToString() = "admin" Then
                    LoggedInUserRole = "Admin" ' Set the user role to Admin
                    frmAdminPanel.Show() ' Show the admin panel form for admin users
                Else
                    frmMainMenu.Show() ' Show the main menu form for regular users
                End If
                Me.Hide() ' Hide the sign-in form after successful login
            Else
                MessageBox.Show("Invalid username or password.")
            End If

            conn.Close()
        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message)
            If conn.State = ConnectionState.Open Then conn.Close()
            Exit Sub
        End Try
    End Sub

    Private Sub frmSignIn_FormClosed(sender As Object, e As FormClosedEventArgs) Handles MyBase.FormClosed
        End
    End Sub

    Private Sub lblForgotPass_Click(sender As Object, e As EventArgs) Handles lblForgotPass.Click
        Dim email As String = InputBox("Please enter your registered email address to reset your password.", "Reset Password", "")
        Dim cmd As New OleDbCommand("SELECT COUNT(*) FROM Users WHERE Email = ?", conn)
        cmd.Parameters.AddWithValue("?", email)
        Try
            conn.Open()
            Dim count As Integer = CInt(cmd.ExecuteScalar())
            If count > 0 Then
                ' Here you can implement the logic to send a password reset link or code to the user's email
                MessageBox.Show("A password reset link has been sent to your email address.", "Reset Password", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Else
                MessageBox.Show("No account found with that email address.", "Reset Password", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End If
        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message)
        Finally
            conn.Close()
        End Try

    End Sub
End Class
