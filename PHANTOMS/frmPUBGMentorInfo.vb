Imports System.Data.OleDb

Public Class frmPUBGMentorInfo
    Dim viewedMentorUserID As Integer
    Dim viewedMentorID As Integer
    Private Sub DisplayMentees(mentorID As Integer) ' sub to get a list of team members 
        Dim memberList As New List(Of String)
        Dim query As String = "
        SELECT Users.Username
        FROM MentorAssignments
        INNER JOIN Users ON MentorAssignments.MenteeUserID = Users.UserID 
        WHERE MentorAssignments.MentorID = ? AND MentorAssignments.Status = 'Active'"

        Using cmd As New OleDbCommand(query, conn)
            cmd.Parameters.AddWithValue("?", mentorID)

            Dim reader As OleDbDataReader = cmd.ExecuteReader()

            While reader.Read()
                memberList.Add(reader("Username").ToString())
            End While

        End Using
        lstMentees.Items.Clear() ' Clear the list before adding new items
        ' Combine list into display text
        For Each members In memberList
            lstMentees.Items.Add(members)
        Next
    End Sub
    Private Sub frmMLMentorInfo_Load(sender As Object, e As EventArgs) Handles MyBase.Shown
        If conn.State = ConnectionState.Open Then
            conn.Close()
        End If
        viewedMentorUserID = frmPUBGMentoring.MentorViewID

        ' Joining mentors and users to get the mentor info
        Dim query As String = "SELECT Mentors.*, Users.Username, Users.FullName FROM Mentors " &
                      "INNER JOIN Users ON Mentors.UserID = Users.UserID " &
                      "WHERE Mentors.UserID = ? AND Mentors.GameID = ?"
        Dim cmd As New OleDbCommand(query, conn)
        cmd.Parameters.AddWithValue("?", viewedMentorUserID)
        cmd.Parameters.AddWithValue("?", 2) ' GameID for Mobile Legends

        conn.Open()
        Dim reader As OleDbDataReader = cmd.ExecuteReader()
        If reader.HasRows Then
            reader.Read()
            viewedMentorID = CInt(reader("MentorID")) ' Get the MentorID from the reader
            lblMentorUsername.Text = reader("Username").ToString()
            lblMentorUserID.Text = "ID : " & reader("UserID").ToString()
            lblMentorName.Text = reader("FullName").ToString()
            lblMentorAge.Text = "Age : " & reader("Age")
            lblMentorGender.Text = "Gender : " & reader("Gender").ToString()
            lblBio.Text = reader("Bio").ToString()
            lblMentorPoints.Text = GetPoints(viewedMentorUserID, 2).ToString()
            If Not IsDBNull(reader("MentorPicture")) Then
                Dim imageBytes() As Byte = CType(reader("MentorPicture"), Byte())
                Using ms As New IO.MemoryStream(imageBytes)
                    picMentorPicture.Image = Image.FromStream(ms)
                End Using
            Else
                picMentorPicture.Image = Nothing ' Or set a default image
            End If
            lblMentorFee.Text = "Fee : RM" & reader("MenteeFee").ToString()
        End If
        DisplayMentees(viewedMentorID) ' Display the mentees for this mentor
        conn.Close()
    End Sub

    Private Sub btnApply_Click(sender As Object, e As EventArgs) Handles btnApply.Click
        conn.Open()


        If viewedMentorUserID = LoggedInUserID Then
            MsgBox("You cannot apply to be a mentor for yourself", MsgBoxStyle.Information)
            Exit Sub
        End If

        ' Check if the user is already a mentor for Mobile Legends
        Dim checkMentorCmd As New OleDbCommand("SELECT COUNT(*) FROM Mentors WHERE UserID = ? AND GameID = ? And Status = 'Approved'", conn)
        checkMentorCmd.Parameters.AddWithValue("?", LoggedInUserID)
        checkMentorCmd.Parameters.AddWithValue("?", 2)

        Dim count As Integer = CInt(checkMentorCmd.ExecuteScalar())
        If count > 0 Then
            MsgBox("You are already a mentor for this game. You have to quit becoming a mentor first", MsgBoxStyle.Information)
            conn.Close()
            Exit Sub
        End If


        'check if the user has an active mentor currently
        Dim checkActiveCmd As New OleDbCommand("SELECT COUNT(*) FROM MentorAssignments WHERE MenteeUserID = ? AND GameID = ? AND Status = 'Active' AND EndDate >= Date()", conn)
        checkActiveCmd.Parameters.AddWithValue("?", LoggedInUserID)
        checkActiveCmd.Parameters.AddWithValue("?", 2) ' GameID for Mobile Legends
        Dim activeCount As Integer = CInt(checkActiveCmd.ExecuteScalar())
        If activeCount > 0 Then
            MessageBox.Show("You already have an active mentor.")
            conn.Close()
            Exit Sub
        End If

        'check if the user has a pending request to this mentor
        Dim checkPendingCmd As New OleDbCommand("SELECT COUNT(*) FROM MentorAssignments WHERE MenteeUserID = ? AND MentorID = ? AND Status = 'Pending'", conn)
        checkPendingCmd.Parameters.AddWithValue("?", LoggedInUserID)
        checkPendingCmd.Parameters.AddWithValue("?", viewedMentorID) ' Use the viewed mentor ID
        Dim pendingCount As Integer = CInt(checkPendingCmd.ExecuteScalar())
        If pendingCount > 0 Then
            MessageBox.Show("You already sent a request to this mentor. Please wait for approval.")
            conn.Close()
            Exit Sub
        End If

        ' checks whether mentor has 3 mentee or not
        Dim checkCapacityCmd As New OleDbCommand("SELECT COUNT(*) FROM MentorAssignments WHERE MentorID = ? AND EndDate >= Date() AND Status = 'Active'", conn)
        checkCapacityCmd.Parameters.AddWithValue("?", viewedMentorID)

        Dim menteeCount As Integer = CInt(checkCapacityCmd.ExecuteScalar())
        If menteeCount >= 3 Then
            MsgBox("This mentor is already mentoring 3 mentees. Please choose another mentor.")
            conn.Close()
            Exit Sub
        End If

        ' ' Get the mentor fee from the database
        Dim priceCmd As New OleDbCommand("SELECT MenteeFee FROM Mentors WHERE UserID = ? AND GameID = ?", conn)
        priceCmd.Parameters.AddWithValue("?", viewedMentorUserID)
        priceCmd.Parameters.AddWithValue("?", 2) ' GameID for PUBG
        Dim fee As Decimal = 0
        Dim reader As OleDbDataReader = priceCmd.ExecuteReader()
        If reader.Read() Then
            fee = CDec(reader("MenteeFee"))
        End If
        reader.Close()

        ' PAYMENT PAGE
        frmPaymentPage.price = fee + 5 ' Set the price of the mentor fee
        frmPaymentPage.ShowDialog()
        If frmPaymentPage.confirmPayment = False Then
            MessageBox.Show("Mentor Application cancelled.")
            Exit Sub
        Else
            frmPaymentPage.price = 0 ' Reset the price after confirmation
            frmPaymentPage.confirmPayment = False ' Reset the confirmation flag
        End If


        ' Insert the new mentor assignment
        Dim startDate As Date = Now
        Dim endDate As Date = startDate.AddMonths(1)

        Dim insertCmd As New OleDbCommand("INSERT INTO MentorAssignments (MentorID, MenteeUserID, StartDate, EndDate, Status, GameID) VALUES (?, ?, ?, ?, ?, ?)", conn)
        insertCmd.Parameters.AddWithValue("?", viewedMentorID)     '  From ViewMentor
        insertCmd.Parameters.AddWithValue("?", LoggedInUserID)         '  Current user logged in
        insertCmd.Parameters.Add("StartDate", OleDbType.Date).Value = startDate
        insertCmd.Parameters.Add("EndDate", OleDbType.Date).Value = endDate
        insertCmd.Parameters.AddWithValue("?", "Pending")
        insertCmd.Parameters.AddWithValue("?", 2) ' GameID for Mobile Legends
        If conn.State = ConnectionState.Closed Then
            conn.Open()
        End If
        insertCmd.ExecuteNonQuery()
        MessageBox.Show("Mentorship request submitted successfully. Please wait for mentor approval.")
        conn.Close()
    End Sub

    Private Sub frmPUBGMentorInfo_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub
End Class