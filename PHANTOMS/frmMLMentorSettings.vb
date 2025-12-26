Imports System.Data.OleDb
Imports System.IO
Imports Microsoft.VisualBasic.ApplicationServices

Public Class frmMLMentorSettings
    Friend mainMentoringForm As frmMobileLegendsMentoring
    Dim myMentorID As Integer ' To store the MentorID of the logged-in mentor
    Dim pdfBytes As Byte()
    Dim menteeUserIDs As New List(Of Integer) ' To store UserIDs of mentees for future reference

    Private Sub LoadPendingMenteeRequests(mentorID As Integer)
        If conn.State = ConnectionState.Closed Then
            conn.Open()
        End If ' Ensure the connection is open
        lvPendingMenteeRequest.Items.Clear()

        Dim query As String =
        "SELECT Users.UserID, Users.Username, Users.FullName " &
        "FROM MentorAssignments " &
        "INNER JOIN Users ON MentorAssignments.MenteeUserID = Users.UserID " &
        "WHERE MentorAssignments.MentorID = ? AND MentorAssignments.Status = 'Pending'"

        Dim cmd As New OleDbCommand(query, conn)
        cmd.Parameters.AddWithValue("?", mentorID)


        Dim reader As OleDbDataReader = cmd.ExecuteReader()

        While reader.Read()
            Dim item As New ListViewItem(reader("Username").ToString())
            item.Tag = reader("UserID") ' Store Mentee's UserID for future actions
            lvPendingMenteeRequest.Items.Add(item)
        End While

        If conn.State = ConnectionState.Open Then
            conn.Close() ' Close the connection after use
        End If

    End Sub
    Private Sub DisplayMentees(mentorID As Integer) ' sub to get a list of team members 
        If conn.State = ConnectionState.Closed Then
            conn.Open()
        End If ' Ensure the connection is open
        Dim EndDateList As New List(Of Date) ' List to store EndDates of mentees
        Dim memberList As New List(Of String)
        Dim query As String = "
        SELECT Users.Username, Users.UserID, MentorAssignments.EndDate
        FROM MentorAssignments
        INNER JOIN Users ON MentorAssignments.MenteeUserID = Users.UserID 
        WHERE MentorAssignments.MentorID = ? AND MentorAssignments.Status = 'Active'"

        Using cmd As New OleDbCommand(query, conn)
            cmd.Parameters.AddWithValue("?", mentorID)

            Dim reader As OleDbDataReader = cmd.ExecuteReader()

            Dim index As Integer = 1
            While reader.Read()
                menteeUserIDs.Add(CInt(reader("UserID"))) ' Store UserID for future reference
                memberList.Add(reader("Username").ToString())
                EndDateList.Add(reader("EndDate").ToString())
            End While

        End Using
        lstMenteeUntil.Items.Clear() ' Clear the list before adding new items
        lstMentees.Items.Clear() ' Clear the list before adding new items
        ' Combine list into display text
        For Each members In memberList
            lstMentees.Items.Add(members)
        Next
        For Each endDate In EndDateList
            lstMenteeUntil.Items.Add(endDate.ToString("dd/MM/yyyy")) ' Format the date as needed
        Next
        conn.Close() ' Close the connection after use
    End Sub
    Private Sub frmMLMentorSettings_Load(sender As Object, e As EventArgs) Handles MyBase.Shown
        myMentorID = frmMobileLegendsMentoring.userMentorID ' Get the MentorID from the main form
        Dim getAssignmentCmd As New OleDbCommand("Select Mentors.*, Users.Username, Users.FullName " &
                                                "FROM Mentors INNER JOIN Users On Mentors.UserID = Users.UserID " &
                                                "WHERE Mentors.MentorID = ?", conn)

        getAssignmentCmd.Parameters.AddWithValue("?", myMentorID)
        conn.Open()
        Dim reader As OleDbDataReader = getAssignmentCmd.ExecuteReader()

        If reader.Read() Then
            ' Show mentor info
            lblMentorUsername.Text = reader("Username").ToString()
            lblMentorUserID.Text = "ID : " & reader("UserID").ToString()
            lblMentorName.Text = reader("FullName").ToString()
            lblMentorGender.Text = reader("Gender")
            lblMentorAge.Text = "Age : " & reader("Age")
            lblMentorPoints.Text = GetPoints(CInt(reader("UserID")), 1).ToString()
            txtContactEmail.Text = reader("ContactEmail").ToString()
            txtCommLink.Text = reader("CommLink").ToString()
            txtBankNumber.Text = reader("BankNumber").ToString()
            txtBio.Text = reader("Bio").ToString()
            ' Display the mentees for this mentor
            If Not IsDBNull(reader("MentorPicture")) Then
                Dim imageBytes() As Byte = CType(reader("MentorPicture"), Byte())
                Using ms As New IO.MemoryStream(imageBytes)
                    picMentorPicture.Image = Image.FromStream(ms)
                End Using
            Else
                picMentorPicture.Image = Nothing ' Set to default or empty image if no picture is available
            End If
        End If
        reader.Close()
        conn.Close()
        DisplayMentees(myMentorID)
        LoadPendingMenteeRequests(myMentorID)
    End Sub

    Private Sub btnUpload_Click(sender As Object, e As EventArgs) Handles btnUpload.Click
        If opfUploadPDF.ShowDialog() = DialogResult.OK Then
            pdfBytes = File.ReadAllBytes(opfUploadPDF.FileName)
            lblFileName.Text = Path.GetFileName(opfUploadPDF.FileName) ' Optional
        End If
    End Sub

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        Dim updateCmd As New OleDbCommand("UPDATE Mentors SET ContactEmail = ?, CommLink = ?, BankNumber = ?, Bio = ?, MenteeFee = ?, Materials = ? WHERE MentorID = ?", conn)
        updateCmd.Parameters.AddWithValue("?", txtContactEmail.Text)
        updateCmd.Parameters.AddWithValue("?", txtCommLink.Text)
        updateCmd.Parameters.AddWithValue("?", txtBankNumber.Text)
        updateCmd.Parameters.AddWithValue("?", txtBio.Text)
        updateCmd.Parameters.AddWithValue("?", nudFee.Value)
        If pdfBytes IsNot Nothing Then
            updateCmd.Parameters.AddWithValue("?", pdfBytes)
        Else
            updateCmd.Parameters.AddWithValue("?", DBNull.Value) ' If no PDF is uploaded, set to NULL
        End If
        updateCmd.Parameters.AddWithValue("?", myMentorID)
        conn.Open()
        updateCmd.ExecuteNonQuery()
        conn.Close()
        MsgBox("Information updated successfully.", MsgBoxStyle.Information)
    End Sub

    Private Sub btnAcceptRequest_Click(sender As Object, e As EventArgs) Handles btnAcceptRequest.Click
        If conn.State = ConnectionState.Closed Then
            conn.Open()
        End If
        ' Validate if a mentee is selected
        If lvPendingMenteeRequest.SelectedItems.Count = 0 Then
            MsgBox("Please select a mentee to accept.", MsgBoxStyle.Exclamation)
            Exit Sub
        End If
        Dim selectedUserID As Integer = CInt(lvPendingMenteeRequest.SelectedItems(0).Tag)


        'check if the user has an active mentor for this game
        Dim checkCmd As New OleDbCommand(
        "SELECT COUNT(*) FROM MentorAssignments " &
        "INNER JOIN Mentors ON MentorAssignments.MentorID = Mentors.MentorID " &
        "WHERE MentorAssignments.MenteeUserID = ? " &
        "AND MentorAssignments.Status = 'Active' " &
        "AND MentorAssignments.EndDate >= Date() " &
        "AND Mentors.GameID = ?", conn)

        checkCmd.Parameters.AddWithValue("?", selectedUserID)
        checkCmd.Parameters.AddWithValue("?", 1)

        Dim existingCount As Integer = CInt(checkCmd.ExecuteScalar())
        If existingCount > 0 Then
            MsgBox("This user already has an active mentor for this game.", MsgBoxStyle.Exclamation)
            Exit Sub
        End If

        ' check whether the mentees are full
        Dim checkMenteesCmd As New OleDbCommand("SELECT COUNT(*) FROM MentorAssignments " &
                                                "WHERE MentorID = ? AND Status = 'Active'", conn)
        checkMenteesCmd.Parameters.AddWithValue("?", myMentorID) ' Current mentor
        Dim activeMenteesCount As Integer = CInt(checkMenteesCmd.ExecuteScalar())
        If activeMenteesCount >= 3 Then ' a mentor can have a maximum of 3 active mentees
            MsgBox("You cannot accept more mentees. Maximum limit reached.", MsgBoxStyle.Exclamation)
            conn.Close()
            Exit Sub
        End If

        'update status from pending to active
        Dim acceptCmd As New OleDbCommand(
        "UPDATE MentorAssignments Set Status = 'Active', StartDate = ?, EndDate = ? " &
        "WHERE MenteeUserID = ? AND MentorID = ? AND Status = 'Pending'", conn)

        Dim today As Date = Date.Today
        Dim oneMonthLater As Date = today.AddMonths(1)

        acceptCmd.Parameters.AddWithValue("?", today)
        acceptCmd.Parameters.AddWithValue("?", oneMonthLater)
        acceptCmd.Parameters.AddWithValue("?", selectedUserID)
        acceptCmd.Parameters.AddWithValue("?", myMentorID) ' Current mentor

        Dim result = acceptCmd.ExecuteNonQuery()

        'delete other pending requests from this mentee
        Dim deleteOtherCmd As New OleDbCommand("DELETE MentorAssignments.* FROM MentorAssignments " &
                                               "INNER JOIN Mentors ON MentorAssignments.MentorID = Mentors.MentorID " &
                                               "WHERE MentorAssignments.MenteeUserID = ? " &
                                               "AND MentorAssignments.Status = 'Pending' " &
                                                "AND Mentors.GameID = ? " &
                                                "AND MentorAssignments.MentorID <> ?", conn)

        deleteOtherCmd.Parameters.AddWithValue("?", selectedUserID) ' mentee
        deleteOtherCmd.Parameters.AddWithValue("?", 1) ' game
        deleteOtherCmd.Parameters.AddWithValue("?", myMentorID)     ' the one we accepted
        deleteOtherCmd.ExecuteNonQuery()

        conn.Close()
        If result > 0 Then
            MsgBox("Mentee accepted!", MsgBoxStyle.Information)
            LoadPendingMenteeRequests(myMentorID) ' Refresh list
            DisplayMentees(myMentorID) ' Refresh mentees list
        End If

    End Sub

    Private Sub btnRejectRequest_Click(sender As Object, e As EventArgs) Handles btnRejectRequest.Click
        If lvPendingMenteeRequest.SelectedItems.Count = 0 Then
            MsgBox("Please select a mentee to reject.", MsgBoxStyle.Exclamation)
            Exit Sub
        End If

        ' Get selected mentee's UserID from ListView item
        Dim selectedItem As ListViewItem = lvPendingMenteeRequest.SelectedItems(0)
        Dim selectedUserID As Integer = CInt(selectedItem.Tag)

        ' Confirm before deleting
        If MsgBox("Are you sure you want to reject this mentee?", MsgBoxStyle.YesNo + MsgBoxStyle.Question) = MsgBoxResult.No Then
            Exit Sub
        End If

        Try
            conn.Open()

            '  Delete the pending request (only if still pending)
            Dim deleteCmd As New OleDbCommand(
                "DELETE FROM MentorAssignments " &
                "WHERE MenteeUserID = ? AND MentorID = ? AND Status = 'Pending'", conn)

            deleteCmd.Parameters.AddWithValue("?", selectedUserID)
            deleteCmd.Parameters.AddWithValue("?", myMentorID) ' Logged-in mentor's ID

            Dim result = deleteCmd.ExecuteNonQuery()
            If result > 0 Then
                MsgBox("Request rejected successfully.", MsgBoxStyle.Information)
            Else
                MsgBox("No pending request found to delete.", MsgBoxStyle.Exclamation)
            End If

            conn.Close()
            ' 🔄 Refresh the list
            LoadPendingMenteeRequests(myMentorID)

        Catch ex As Exception
            MsgBox("Error rejecting request: " & ex.Message, MsgBoxStyle.Critical)

        End Try
    End Sub

    Private Sub btnQuitMentoring_Click(sender As Object, e As EventArgs) Handles btnQuitMentoring.Click
        Try
            conn.Open()

            ' Check if the mentor has any active mentees
            Dim checkCmd As New OleDbCommand(
            "SELECT COUNT(*) FROM MentorAssignments " &
            "WHERE MentorID = ? AND Status = 'Active' AND EndDate >= Date()", conn)
            checkCmd.Parameters.AddWithValue("?", myMentorID)

            Dim activeCount As Integer = CInt(checkCmd.ExecuteScalar())
            If activeCount > 0 Then
                MsgBox("You still have active mentees. You must wait until all sessions end before quitting mentoring.", MsgBoxStyle.Exclamation)
                Exit Sub
            End If

            ' Confirm before quitting mentoring
            If MsgBox("Are you sure you want to quit mentoring? This will permanently delete your mentor profile and all related mentee data.", MsgBoxStyle.YesNo + MsgBoxStyle.Critical) = MsgBoxResult.No Then
                Exit Sub
            End If

            ' Delete all assignments related to this mentor
            Dim deleteAssignmentsCmd As New OleDbCommand("DELETE FROM MentorAssignments WHERE MentorID = ?", conn)
            deleteAssignmentsCmd.Parameters.AddWithValue("?", myMentorID)
            deleteAssignmentsCmd.ExecuteNonQuery()

            ' Delete the mentor record
            Dim deleteMentorCmd As New OleDbCommand("DELETE FROM Mentors WHERE MentorID = ?", conn)
            deleteMentorCmd.Parameters.AddWithValue("?", myMentorID)
            Dim result = deleteMentorCmd.ExecuteNonQuery()

            If result > 0 Then
                MsgBox("Your mentor profile has been permanently deleted.", MsgBoxStyle.Information)
                Me.Close() ' Or redirect to main mentoring page
            Else
                MsgBox("Failed to delete mentor profile.", MsgBoxStyle.Exclamation)
            End If

        Catch ex As Exception
            MsgBox("Error: " & ex.Message, MsgBoxStyle.Critical)
        Finally
            mainMentoringForm.btnMentorSettings.Enabled = False ' Re-enable the button in the main form
            conn.Close()
        End Try
    End Sub

    Private Sub btnViewProfile_Click(sender As Object, e As EventArgs) Handles btnViewProfile.Click
        If lstMentees.SelectedIndex = -1 Then
            MsgBox("Please select a mentee to view their profile.", MsgBoxStyle.Exclamation)
            Exit Sub
        End If
        Dim index As Integer = lstMentees.SelectedIndex
        Dim menteeUserID As Integer = menteeUserIDs(index) ' Get the UserID of the selected mentee

        frmUserInfo.viewedUserID = menteeUserID ' Set the UserID to be viewed in the user info form
        frmUserInfo.ShowDialog() ' Show the user info form

    End Sub

    Private Sub btnViewPendingProfile_Click(sender As Object, e As EventArgs) Handles btnViewPendingProfile.Click
        If lvPendingMenteeRequest.SelectedItems.Count = 0 Then
            MsgBox("Select a user to view profile.")
            Exit Sub
        End If
        Dim selectedUserID = CInt(lvPendingMenteeRequest.SelectedItems(0).Tag) ' Get the UserID from the selected item
        frmUserInfo.viewedUserID = selectedUserID ' Set the viewed user ID to the selected user's ID
        frmUserInfo.ShowDialog() ' Show the user info form

    End Sub
End Class