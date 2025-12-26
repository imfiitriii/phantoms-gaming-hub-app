Imports System.Data.OleDb
Imports System.IO

Public Class frmMobileLegendsMentoring
    Dim currentPage As Integer = 0
    Const pageSize As Integer = 5
    Friend MentorViewID As Integer = -1
    Friend userMentorID As Integer = -1 'to store the mentor ID for the user if user =  mentor
    Dim pdfData As Byte() 'to store the materials data for download

    'displaying 5 random team per page
    Dim allRandomMentors As New List(Of DataRow)() 'define a list that stores rows of teams (for looping using index)

    Private Sub LoadAllMentors()
        Dim query As String = "SELECT Mentors.*, Users.Username FROM Mentors " &
                      "INNER JOIN Users ON Mentors.UserID = Users.UserID " &
                      "WHERE Mentors.GameID = 1 AND Mentors.Status = 'Approved' ORDER BY Rnd(-Mentors.MentorID)" 'select all mentors (random order)
        Dim cmd As New OleDbCommand(query, conn)

        Dim dt As New DataTable() 'set a datatable that hold all the mentors
        Dim adapter As New OleDbDataAdapter(cmd)
        adapter.Fill(dt) 'fill the datatable with mentors data

        allRandomMentors = dt.AsEnumerable().ToList() 'change the dataTable into elements of rows and stored in a list
    End Sub

    Private Sub DisplayMentoringPage()
        Dim startIndex As Integer = currentPage * pageSize 'first index for a mentor
        Dim endIndex As Integer = Math.Min(startIndex + pageSize, allRandomMentors.Count) 'last index, 4

        For i As Integer = 0 To pageSize - 1
            Dim labelControl As Label = CType(Me.Controls("lblMentor" & (i + 1)), Label) 'sets a variable as label
            Dim MentorIdLabel As Label = CType(Me.Controls("lblMentorID" & (i + 1)), Label)
            Dim PictureBoxControl As PictureBox = CType(Me.Controls("picMentorPicture" & (i + 1)), PictureBox)
            Dim pointsLabels As Label = CType(Me.Controls("lblMentorPoints" & (i + 1)), Label)
            Dim ViewButton As Button = CType(Me.Controls("btnView" & (i + 1)), Button)

            If (startIndex + i) < endIndex Then 'if theres still a team from 5 teams
                Dim row = allRandomMentors(startIndex + i)
                labelControl.Text = row("Username").ToString() 'extract the teamName from rows with the index
                MentorIdLabel.Text = "ID : " & row("UserID")
                MentorIdLabel.Tag = row("UserID") 'store the UserID in the tag for later use
                pointsLabels.Text = $"Points :" & vbNewLine & GetPoints(CInt(row("UserID")), 1).ToString() 'get the points of the mentor

                If Not IsDBNull(row("MentorPicture")) Then
                    Dim imageBytes() As Byte = CType(row("MentorPicture"), Byte())
                    Using ms As New IO.MemoryStream(imageBytes)
                        PictureBoxControl.Image = Image.FromStream(ms)
                    End Using
                Else
                    PictureBoxControl.Image = Nothing ' Or set a default image
                End If
                PictureBoxControl.Visible = True
                ViewButton.Enabled = True
            Else
                labelControl.Text = ""
                MentorIdLabel.Text = ""
                pointsLabels.Text = ""
                labelControl.Tag = Nothing
                PictureBoxControl.Visible = False
                ViewButton.Enabled = False
            End If
        Next

        btnPrevious.Enabled = currentPage > 0
        btnNext.Enabled = endIndex < allRandomMentors.Count
    End Sub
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
    Private Sub frmMobileLegendsMentoring_Load(sender As Object, e As EventArgs) Handles MyBase.Load, btnRefresh.Click
        If conn.State = ConnectionState.Open Then
            conn.Close() ' Ensure the connection is closed before opening it again
        End If
        'check if user is a mentor
        Dim checkUserMentorCmd As New OleDbCommand("SELECT MentorID FROM Mentors WHERE UserID = ? AND GameID = ? AND Status = 'Approved'", conn)
        checkUserMentorCmd.Parameters.AddWithValue("?", LoggedInUserID)
        checkUserMentorCmd.Parameters.AddWithValue("?", 1) ' GameID = 1 for Mobile Legends
        conn.Open()
        Dim result As Object = checkUserMentorCmd.ExecuteScalar()
        conn.Close()
        If result IsNot Nothing Then
            ' User is a mentor, store the MentorID
            userMentorID = CInt(result) ' Store the mentor ID for the user
            btnCancelSession.Enabled = False ' Disable the cancel session button if user is a mentor
            btnMentorSettings.Enabled = True ' Enable mentor settings button if user is a mentor
        Else
            userMentorID = -1 ' user is not a mentor
        End If

        ' joining mentor assignments, mentors, and users to get the mentor info
        Dim getAssignmentCmd As New OleDbCommand("SELECT MentorAssignments.MentorID AS AssignmentMentorID, Mentors.MentorID AS RealMentorID, " & ' since both tables have MentorID, we need to differentiate them
        "MentorAssignments.*, Mentors.*, Users.Username, Users.FullName " &
        "FROM (MentorAssignments " &
        "INNER JOIN Mentors ON MentorAssignments.MentorID = Mentors.MentorID) " &
        "INNER JOIN Users ON Mentors.UserID = Users.UserID " & ' joins 3 tables to get the mentor info
        "WHERE MentorAssignments.MenteeUserID = ? " &
        "AND MentorAssignments.EndDate >= Date() " &
        "AND MentorAssignments.Status = 'Active' AND Mentors.GameID = 1", conn) ' ' GameID = 1 for Mobile Legends

        getAssignmentCmd.Parameters.AddWithValue("?", LoggedInUserID)
        conn.Open()
        Dim reader As OleDbDataReader = getAssignmentCmd.ExecuteReader()
        Dim mentorUserID As Integer = -1 ' Initialize mentorUserID to -1
        If reader.Read() Then
            ' Show mentor info
            lblMentorUsername.Text = reader("Username").ToString()
            mentorUserID = CInt(reader("UserID"))
            lblMentorUserID.Text = "ID : " & reader("UserID").ToString()
            lblMentorName.Text = reader("FullName").ToString()
            lblGenderAge.Text = $"{reader("Age")}, {reader("Gender")}"
            lblMentorPoints.Text = GetPoints(CInt(reader("UserID")), 1).ToString()
            lblMentorContactEmail.Text = "Contact Email :" & vbNewLine & reader("ContactEmail").ToString()
            btnCommLink.Enabled = True ' Enable the communication button if mentor info is available
            btnCommLink.Tag = reader("CommLink").ToString()
            lblMentorBio.Text = reader("Bio").ToString()
            lblMentorEndDate.Text = "Valid until : " & CDate(reader("EndDate")).ToShortDateString()
            If Not IsDBNull(reader("Materials")) Then
                btnDownloadMaterials.Enabled = True
                pdfData = CType(reader("Materials"), Byte()) ' ← Store to use later
            Else
                btnDownloadMaterials.Enabled = False
            End If
            DisplayMentees(reader("RealMentorID")) ' Display mentees for the mentor)
            ' Profile picture
            If Not IsDBNull(reader("MentorPicture")) Then
                Dim imgBytes As Byte() = CType(reader("MentorPicture"), Byte())
                Using ms As New MemoryStream(imgBytes)
                    picMentorPicture.Image = New Bitmap(Image.FromStream(ms))
                End Using
            End If
            btnCancelSession.Enabled = True


        Else
            ' No active mentor found, show message
            lblMentorUsername.Text = "NO MENTOR"
            lblMentorUserID.Text = "ID : "
            lblMentorName.Text = "NAME :"
            lblGenderAge.Text = "N/A"
            lblMentorPoints.Text = "N/A"
            lblMentorContactEmail.Text = "Contact Email :"
            btnCommLink.Enabled = False ' Disable the communication button if no mentor info is available
            btnCommLink.Tag = "" ' Clear the communication link tag
            lblMentorBio.Text = "Bio :"
            lblMentorEndDate.Text = "Valid Until : N/A"
            picMentorPicture.Image = Nothing
            btnCancelSession.Enabled = False
            btnDownloadMaterials.Enabled = False
            lstMentees.Items.Clear() ' Clear the list if no mentor is found
        End If
        ' Display mentees for the mentor   
        reader.Close()
        conn.Close()
        picMentorRank.Image = GetUserRankImage(mentorUserID, 1) ' 1 = GameID for Mobile Legends
        LoadAllMentors()
        DisplayMentoringPage()
    End Sub

    Private Sub lblCreateTeam_Click(sender As Object, e As EventArgs) Handles lblBeAMentor.Click
        frmMLMentorApplication.ShowDialog()
    End Sub

    Private Sub btnPrevious_Click(sender As Object, e As EventArgs) Handles btnPrevious.Click
        If currentPage > 0 Then
            currentPage -= 1
            LoadAllMentors()
            DisplayMentoringPage()
        End If
    End Sub

    Private Sub btnNext_Click(sender As Object, e As EventArgs) Handles btnNext.Click
        currentPage += 1
        LoadAllMentors()
        DisplayMentoringPage()
    End Sub

    Private Sub btnView_Click(sender As Object, e As EventArgs) Handles btnView5.Click, btnView4.Click, btnView3.Click, btnView2.Click, btnView1.Click
        Dim btn As Button = CType(sender, Button)
        Select Case btn.Name
            Case "btnView1"
                MentorViewID = CInt(lblMentorID1.Tag)
            Case "btnView2"
                MentorViewID = CInt(lblMentorID2.Tag)
            Case "btnView3"
                MentorViewID = CInt(lblMentorID3.Tag)
            Case "btnView4"
                MentorViewID = CInt(lblMentorID4.Tag)
            Case "btnView5"
                MentorViewID = CInt(lblMentorID5.Tag)
        End Select
        frmMLMentorInfo.ShowDialog()
    End Sub



    Private Sub btnDownloadMaterials_Click(sender As Object, e As EventArgs) Handles btnDownloadMaterials.Click
        If sfdSaveMaterials.ShowDialog() = DialogResult.OK Then
            File.WriteAllBytes(sfdSaveMaterials.FileName, pdfData)
            MessageBox.Show("Materials downloaded successfully.")
        Else
            MessageBox.Show("No materials available.")
        End If
    End Sub

    Private Sub btnCancelSession_Click(sender As Object, e As EventArgs) Handles btnCancelSession.Click
        If MsgBox("Are you sure you want to cancel the mentorship session? No refund will be returned.", MsgBoxStyle.YesNo + MsgBoxStyle.Question, "Cancel Session") = MsgBoxResult.No Then
            Exit Sub
        End If
        Dim cancelCmd As New OleDbCommand("DELETE FROM MentorAssignments WHERE MenteeUserID = ? AND GameID = ? AND Status = 'Active'", conn)
        cancelCmd.Parameters.AddWithValue("?", LoggedInUserID)
        cancelCmd.Parameters.AddWithValue("?", 1)
        conn.Open()
        Dim result = cancelCmd.ExecuteNonQuery()
        If result > 0 Then
            MsgBox("Mentorship session cancelled successfully.")
            ' Optionally refresh or hide the mentor info panel
        Else
            MsgBox("No active session found to cancel.")
        End If
        btnCancelSession.Enabled = False
        conn.Close()
    End Sub

    Private Sub btnMentorSettings_Click(sender As Object, e As EventArgs) Handles btnMentorSettings.Click
        frmMLMentorSettings.mainMentoringForm = Me ' Pass the current form to the settings form
        frmMLMentorSettings.ShowDialog()
    End Sub

    Private Sub btnSearchByName_Click(sender As Object, e As EventArgs) Handles btnSearchByName.Click
        Dim searchName As String = txtSearchTeam.Text
        If String.IsNullOrEmpty(searchName) Then
            MsgBox("Please enter a team name to search.", MsgBoxStyle.Information)
            Exit Sub
        End If
        Dim query As String = "SELECT Mentors.*, Users.Username, Users.ProfilePicture " &
                          "FROM Mentors " &
                          "INNER JOIN Users ON Mentors.UserID = Users.UserID " &
                          "WHERE Mentors.GameID = ? AND Users.Username LIKE ?"
        Dim cmd As New OleDbCommand(query, conn)
        cmd.Parameters.AddWithValue("?", 1) ' GameID = 1 for Mobile Legends 
        cmd.Parameters.AddWithValue("?", searchName)
        conn.Open()
        Dim reader As OleDbDataReader = cmd.ExecuteReader()
        If reader.HasRows Then
            reader.Read()
            MentorViewID = reader("UserID")
            frmMLMentorInfo.ShowDialog()
        Else
            MsgBox("No mentor found with that username.", MsgBoxStyle.Information)
        End If
        conn.Close()
    End Sub

    Private Sub btnSearchByID_Click(sender As Object, e As EventArgs) Handles btnSearchByID.Click
        Dim searchID As String = txtSearchTeam.Text
        If String.IsNullOrEmpty(searchID) Then
            MsgBox("Please enter a team ID to search.", MsgBoxStyle.Information)
            Exit Sub
        End If
        conn.Open()
        Dim query As String = "SELECT * FROM Mentors WHERE GameID = 1 AND UserID = ?"
        Dim cmd As New OleDbCommand(query, conn)
        cmd.Parameters.AddWithValue("?", searchID)
        Dim reader As OleDbDataReader = cmd.ExecuteReader()
        If reader.HasRows Then
            reader.Read()
            MentorViewID = reader("UserID")
            frmMLMentorInfo.ShowDialog()
        Else
            MsgBox("No mentor found with that ID.", MsgBoxStyle.Information)
        End If
        conn.Close()
    End Sub

    Private Sub btnTeamComm_Click(sender As Object, e As EventArgs) Handles btnCommLink.Click
        Dim teamComm As String = btnCommLink.Tag.ToString().Trim()

        If String.IsNullOrWhiteSpace(teamComm) Then
            MsgBox("No team communication link available.", MsgBoxStyle.Information)
        Else
            ' Automatically add https:// if it's missing
            If Not teamComm.StartsWith("http://") AndAlso Not teamComm.StartsWith("https://") Then
                teamComm = "https://" & teamComm
            End If

            Try
                Dim psi As New ProcessStartInfo With {
                .FileName = teamComm,
                .UseShellExecute = True
            }
                Process.Start(psi)
            Catch ex As Exception
                MsgBox("Failed to open the link: " & ex.Message, MsgBoxStyle.Critical)
            End Try
        End If
    End Sub

End Class