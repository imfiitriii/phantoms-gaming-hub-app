Imports System.Data.OleDb
Imports System.IO

Public Class frmAdminManageMentor
    Dim selectedMaterials As Byte() = Nothing ' To store the materials byte array
    Private Sub LoadPendingMentors(Optional searchUsername As String = "")
        dgvMentors.Rows.Clear()


        Dim searchSql As String = "SELECT * FROM Users" ' Select all relevant fields from the Users table
        If searchUsername <> "" Then
            searchSql &= " WHERE Username LIKE ?" ' Add a WHERE clause to filter by username
        End If

        Dim searchcmd As New OleDbCommand(searchSql, conn)
        If searchUsername <> "" Then
            searchcmd.Parameters.AddWithValue("?", "%" & searchUsername & "%")
        End If

        Dim sql As String = "
        SELECT m.MentorID, m.UserID, u.Username, u.FullName, u.PhoneNumber, u.Email, u.Gender, 
               u.DateOfBirth, m.CommLink, m.BankNumber, m.MentorPicture, m.Materials, m.MenteeFee
        FROM Mentors m
        INNER JOIN Users u ON m.UserID = u.UserID
        WHERE m.Status = 'Pending'"
        Dim cmd As New OleDb.OleDbCommand(sql, conn)
        conn.Open()
        Dim reader = cmd.ExecuteReader()
        While reader.Read()
            dgvMentors.Rows.Add(reader("UserID"), reader("MentorID"), reader("Username"), reader("FullName"),
                                reader("PhoneNumber"), reader("Email"), reader("Gender"), reader("DateOfBirth"),
                                reader("CommLink"), reader("BankNumber"), reader("MentorPicture"),
                                reader("Materials"), reader("MenteeFee"))
        End While
        conn.Close()
    End Sub

    Private Sub frmAdminManageMentor_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadPendingMentors()
    End Sub

    Private Sub btnApprove_Click(sender As Object, e As EventArgs) Handles btnApprove.Click
        If dgvMentors.SelectedRows.Count = 0 Then
            MessageBox.Show("Please select a mentor to approve.")
            Exit Sub
        End If

        Dim mentorID As Integer = dgvMentors.SelectedRows(0).Cells("MentorID").Value

        Dim sql As String = "UPDATE Mentors SET Status = 'Approved' WHERE MentorID = ?"

        Dim cmd As New OleDbCommand(sql, conn)
        cmd.Parameters.AddWithValue("?", mentorID)
        conn.Open()
        cmd.ExecuteNonQuery()
        conn.Close()
        MessageBox.Show("Mentor approved.")
        LoadPendingMentors()
        ' Clear the details display
        lblUsername.Text = "N/A"
        lblFullName.Text = "N/A"
        lblAge.Text = "Age : N/A"
        lblGender.Text = "Gender : N/A"
        lblFee.Text = "RM0.00"
        picMentorPicture.Image = Nothing
        selectedMaterials = Nothing ' Clear the materials byte array
    End Sub

    Private Sub btnRemove_Click(sender As Object, e As EventArgs) Handles btnRemove.Click
        If dgvMentors.SelectedRows.Count = 0 Then
            MessageBox.Show("Please select a mentor to reject.")
            Exit Sub
        End If

        Dim mentorID As Integer = dgvMentors.SelectedRows(0).Cells("MentorID").Value

        If MessageBox.Show("Are you sure you want to remove this mentor request?", "Confirm", MessageBoxButtons.YesNo) = DialogResult.Yes Then
            Dim sql As String = "DELETE FROM Mentors WHERE MentorID = ?"

            Dim cmd As New OleDbCommand(sql, conn)
            cmd.Parameters.AddWithValue("?", mentorID)
            conn.Open()
            cmd.ExecuteNonQuery()
            conn.Close()
            MessageBox.Show("Mentor request removed.")
            LoadPendingMentors()
            ' Clear the details display
            lblUsername.Text = "N/A"
            lblFullName.Text = "N/A"
            lblAge.Text = "Age : N/A"
            lblGender.Text = "Gender : N/A"
            lblFee.Text = "RM0.00"
            picMentorPicture.Image = Nothing
            selectedMaterials = Nothing ' Clear the materials byte array
        End If
    End Sub

    Private Sub dgvMentors_SelectionChanged(sender As Object, e As EventArgs) Handles dgvMentors.SelectionChanged
        If dgvMentors.SelectedRows.Count = 0 Then Exit Sub
        btnViewMaterials.Enabled = True
        Dim row = dgvMentors.SelectedRows(0)

        lblUsername.Text = row.Cells("Username").Value.ToString()
        lblFullName.Text = row.Cells("FullName").Value.ToString()
        lblGender.Text = "Gender : " & row.Cells("Gender").Value.ToString()
        lblFee.Text = "RM" & row.Cells("MenteeFee").Value.ToString()
        lblAge.Text = "Age : " & DateTime.Now.Year - CDate(row.Cells("DateOfBirth").Value).Year

        ' Load mentor image
        Dim picData = TryCast(row.Cells("MentorPicture").Value, Byte())
        If picData IsNot Nothing Then
            Using ms As New IO.MemoryStream(picData)
                picMentorPicture.Image = Image.FromStream(ms)
            End Using
        Else
            picMentorPicture.Image = Nothing
        End If

        ' Store materials byte array (optional: for use in button click)
        selectedMaterials = TryCast(row.Cells("Materials").Value, Byte())
        btnViewMaterials.Enabled = selectedMaterials IsNot Nothing
    End Sub

    Private Sub btnViewMaterials_Click(sender As Object, e As EventArgs) Handles btnViewMaterials.Click
        If sfdSaveMaterials.ShowDialog() = DialogResult.OK Then
            File.WriteAllBytes(sfdSaveMaterials.FileName, selectedMaterials)
            MessageBox.Show("Materials downloaded successfully.")
        Else
            MessageBox.Show("No materials available.")
        End If
    End Sub

    Private Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        LoadPendingMentors(txtSearch.Text.Trim()) ' Load mentors based on the search input)
    End Sub
End Class