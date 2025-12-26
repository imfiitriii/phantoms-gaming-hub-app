Imports System.Data.OleDb
Imports System.IO
Imports System.Security.Cryptography

Public Class frmMLMentorApplication
    Dim pdfBytes As Byte()
    Private Sub frmMLMentorApplication_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim query As String = "SELECT * FROM Users WHERE UserID = ?"
        Dim cmd As New OleDbCommand(query, conn)
        cmd.Parameters.AddWithValue("?", LoggedInUserID)
        conn.Open()
        Dim reader As OleDbDataReader = cmd.ExecuteReader()
        If reader.Read() Then
            lblUsername.Text = reader("Username").ToString()
            lblFullName.Text = reader("FullName").ToString()
            Dim dob As Date = CDate(reader("DateOfBirth"))
            Dim Age As Integer = Date.Now.Year - dob.Year
            If dob < Date.Now.AddYears(Age) Then
                Age -= 1
            End If
            lblAge.Text = Age.ToString()
            lblGender.Text = reader("Gender").ToString()
            txtContactEmail.Text = reader("Email")
        End If
        conn.Close()
    End Sub

    Private Sub picProfile_Click(sender As Object, e As EventArgs) Handles picProfile.Click
        MsgBox("Upload image as per IC. Crop your image into 1:1 ratio first to avoid image stretch.", MsgBoxStyle.Information)
        opfSelectPicture.ShowDialog()
        If opfSelectPicture.FileName <> "" Then
            picProfile.Image = Image.FromFile(opfSelectPicture.FileName)
        End If
    End Sub

    Private Sub btnUpload_Click(sender As Object, e As EventArgs) Handles btnUpload.Click
        If opfUploadPDF.ShowDialog() = DialogResult.OK Then
            pdfBytes = File.ReadAllBytes(opfUploadPDF.FileName)
            lblFileName.Text = Path.GetFileName(opfUploadPDF.FileName) ' Optional
        End If
    End Sub

    Private Sub btnApply_Click(sender As Object, e As EventArgs) Handles btnApply.Click
        'check if the user has an active mentor currently
        Dim checkActiveCmd As New OleDbCommand("SELECT COUNT(*) FROM MentorAssignments WHERE MenteeUserID = ? AND GameID = ? AND Status = 'Active' AND EndDate >= Date()", conn)
        checkActiveCmd.Parameters.AddWithValue("?", LoggedInUserID)
        checkActiveCmd.Parameters.AddWithValue("?", 1) ' GameID for Mobile Legends
        conn.Open()
        Dim activeCount As Integer = CInt(checkActiveCmd.ExecuteScalar())
        conn.Close()
        If activeCount > 0 Then
            MessageBox.Show("You already have an active mentor.")
            Exit Sub
        End If


        ' Check if the user has already applied to be a mentor
        Dim checkCountQuery As String = "SELECT COUNT(*) FROM Mentors WHERE UserID = ? AND GameID = 1"
        Dim checkcmd As New OleDbCommand(checkCountQuery, conn)
        checkcmd.Parameters.AddWithValue("?", LoggedInUserID)
        conn.Open()
        Dim count As Integer = CInt(checkcmd.ExecuteScalar())
        conn.Close()
        If count > 0 Then
            MsgBox("You have already applied to be a mentor for Mobile Legends.", MsgBoxStyle.Information)
            Exit Sub
        End If

        If GetPoints(LoggedInUserID, 1) < 1000 Then
            MsgBox("You need at least 1000 points to apply as a mentor.", MsgBoxStyle.Information)
            Exit Sub
        End If

        If txtContactEmail.Text = "" Or txtICNumber.Text = "" Or txtBio.Text = "" Or txtCommLink.Text = "" Then
            MsgBox("Please fill in all required fields.", MsgBoxStyle.Exclamation)
            Exit Sub
        End If

        If picProfile.Image Is Nothing Then
            MsgBox("Please upload your profile picture.", MsgBoxStyle.Exclamation)
            Exit Sub
        End If

        If pdfBytes Is Nothing Then
            MsgBox("Please upload your application PDF.", MsgBoxStyle.Exclamation)
            Exit Sub
        End If

        If IsNumeric(txtBankNumber.Text) = False Then
            MsgBox("Bank number must be numeric.", MsgBoxStyle.Exclamation)
            Exit Sub
        End If

        If IsNumeric(txtICNumber.Text) = False Then
            MsgBox("IC number must be numeric.", MsgBoxStyle.Exclamation)
            Exit Sub
        ElseIf txtICNumber.Text.Length <> 12 Then
            MsgBox("Please enter a valid IC number (12 digits).", MsgBoxStyle.Exclamation)
            Exit Sub
        End If

        If txtContactEmail.Text.Contains("@") Then
            Dim emailCheck() As String = txtContactEmail.Text.Split("@")
            If emailCheck.Length <> 2 OrElse emailCheck(0) = "" OrElse emailCheck(1) <> "gmail.com" Then
                MsgBox("Please enter a valid email address.", MsgBoxStyle.Exclamation)
                Exit Sub
            End If
        End If

        Dim img As Byte()
        If picProfile.Image Is Nothing Then
            MsgBox("Please upload your own picture.", MsgBoxStyle.Exclamation)
            Exit Sub
        Else
            Using ms As New MemoryStream()
                picProfile.Image.Save(ms, picProfile.Image.RawFormat)
                img = ms.ToArray()
            End Using
        End If


        Dim query As String = "INSERT INTO Mentors (UserID, GameID, ICNumber, BankNumber, Age, Gender, ContactEmail, Bio, MentorPicture, CommLink, Materials, MenteeFee, Status) VALUES (?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?)"
        Dim cmd As New OleDbCommand(query, conn)
        cmd.Parameters.AddWithValue("?", LoggedInUserID)
        cmd.Parameters.AddWithValue("?", 1) ' Assuming GameID for Mobile Legends is 1
        cmd.Parameters.AddWithValue("?", txtICNumber.Text)
        cmd.Parameters.AddWithValue("?", txtBankNumber.Text)
        cmd.Parameters.AddWithValue("?", CInt(lblAge.Text))
        cmd.Parameters.AddWithValue("?", lblGender.Text)
        cmd.Parameters.AddWithValue("?", txtContactEmail.Text)
        cmd.Parameters.AddWithValue("?", txtBio.Text)
        cmd.Parameters.AddWithValue("?", img)
        cmd.Parameters.AddWithValue("?", txtCommLink.Text)
        cmd.Parameters.AddWithValue("?", pdfBytes)
        cmd.Parameters.AddWithValue("?", nudFee.Value)
        cmd.Parameters.AddWithValue("?", "Pending")
        Try
            conn.Open()
            cmd.ExecuteNonQuery()
            conn.Close()
            MsgBox("Application submitted successfully!", MsgBoxStyle.Information)
            Me.Close()
        Catch ex As Exception
            MsgBox("Error submitting application: " & ex.Message, MsgBoxStyle.Critical)
            If conn.State = ConnectionState.Open Then conn.Close()
        End Try
        Me.Close()
    End Sub
End Class