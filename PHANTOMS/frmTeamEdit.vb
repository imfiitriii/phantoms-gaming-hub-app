Imports System.Data.OleDb
Imports Microsoft.VisualBasic.ApplicationServices

Public Class frmTeamEdit
    Friend mainTeamUpForm As frmMobileLegendsTeamup
    Dim TeamID As Integer = frmMobileLegendsTeamup.MyTeamID
    Dim TeamType As String = Nothing

    Private Function IsUserAlreadyInTeam(userID As Integer, gameID As Integer) As Boolean
        Dim cmdCheck As New OleDbCommand("
        SELECT COUNT(*) 
        FROM TeamMembers
        INNER JOIN Teams ON TeamMembers.TeamID = Teams.TeamID
        WHERE TeamMembers.UserID = ? AND TeamMembers.Status = 'Member' AND Teams.GameID = ?", conn)

        cmdCheck.Parameters.AddWithValue("?", userID)
        cmdCheck.Parameters.AddWithValue("?", gameID)
        conn.Open()
        Dim count As Integer = CInt(cmdCheck.ExecuteScalar())
        conn.Close()
        Return count > 0
    End Function

    Private Sub LoadTeamMembers(teamID As Integer)
        ' List of labels for dynamic assignment
        Dim memberLabels As Label() = {lblMember1, lblMember2, lblMember3, lblMember4, lblMember5, lblMember6}

        ' Clear all labels first
        For Each lbl In memberLabels
            lbl.Text = ""
        Next

        ' Get member names
        Dim query As String = "
        SELECT Users.Username, Users.UserID
        FROM TeamMembers
        INNER JOIN Users ON TeamMembers.UserID = Users.UserID
        WHERE TeamMembers.TeamID = ? AND TeamMembers.Status = 'Member'"

        Using cmd As New OleDbCommand(query, conn)
            cmd.Parameters.AddWithValue("?", teamID)
            Dim reader As OleDbDataReader = cmd.ExecuteReader()

            Dim index As Integer = 0
            While reader.Read() AndAlso index < 6
                Dim removeButtons As Button = CType(Me.Controls("btnRemoveMember" & (index + 1)), Button)
                Dim btnViews As Button = CType(Me.Controls("btnView" & (index + 1)), Button)
                memberLabels(index).Text = reader("Username").ToString()
                memberLabels(index).Tag = reader("UserID")
                If reader("UserID") = LoggedInUserID Then
                    removeButtons.Visible = False
                    btnViews.Visible = False ' Hide the view button for the current user
                Else
                    removeButtons.Visible = True
                    btnViews.Visible = True ' Show the view button for other members
                End If

                index += 1
            End While
        End Using
    End Sub

    'load users who has request to join the team
    Private Sub LoadPendingRequest(teamID As Integer)
        lvPendingRequest.Items.Clear()

        Dim query As String = "
        SELECT Users.UserID, Users.Username 
        FROM TeamMembers
        INNER JOIN Users ON TeamMembers.UserID = Users.UserID
        WHERE TeamMembers.TeamID = ? AND TeamMembers.Status = 'Pending'"

        Dim cmdLoadPendingRequest As New OleDbCommand(query, conn)
        cmdLoadPendingRequest.Parameters.AddWithValue("?", teamID)

        If conn.State = ConnectionState.Closed Then
            conn.Open() ' Ensure the connection is open
        End If

        Dim reader = cmdLoadPendingRequest.ExecuteReader()
        While reader.Read()
            Dim item As New ListViewItem(reader("Username").ToString()) ' Create a new list item with the user's name
            item.Tag = reader("UserID") ' Store UserID for later use
            lvPendingRequest.Items.Add(item) 'the the variable item to the list
        End While

    End Sub

    Private Sub btnTeamType_Click(sender As Object, e As EventArgs) Handles btnCasual.Click, btnCompetitive.Click
        Dim btn As Button = CType(sender, Button)
        If btn.Name = "btnCasual" Then
            btnCasual.BackColor = Color.FromArgb(12, 197, 151)
            btnCompetitive.BackColor = Color.FromArgb(2, 43, 31)
            TeamType = "Casual"
        ElseIf btn.Name = "btnCompetitive" Then
            btnCompetitive.BackColor = Color.FromArgb(12, 197, 151)
            btnCasual.BackColor = Color.FromArgb(2, 43, 31)
            TeamType = "Competitive"
        End If
    End Sub

    Private Sub picTeamLogo_Click(sender As Object, e As EventArgs) Handles picTeamLogo.Click
        MsgBox("The best image ratio is 1:1 (rectangle). Crop your image into 1:1 ratio first to avoid image stretch.", MsgBoxStyle.Information)
        opfSelectPicture.ShowDialog()
        If opfSelectPicture.FileName <> "" Then
            picTeamLogo.Image = Image.FromFile(opfSelectPicture.FileName)
        End If
    End Sub

    Private Sub frmTeamEdit_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        conn.Open()
        Dim cmd As New OleDbCommand("SELECT * FROM Teams WHERE TeamID = ?", conn)
        cmd.Parameters.AddWithValue("?", TeamID)
        Dim reader As OleDbDataReader = cmd.ExecuteReader()
        If reader.Read() Then
            txtTeamName.Text = reader("TeamName")
            txtDescription.Text = reader("TeamDescription")
            nudMinPoints.Value = CInt(reader("MinPoints"))
            txtTeamCommunication.Text = reader("TeamComm")
            If Not IsDBNull(reader("Logo")) Then
                Dim imageBytes() As Byte = CType(reader("Logo"), Byte())
                Using ms As New IO.MemoryStream(imageBytes)
                    picTeamLogo.Image = Image.FromStream(ms)
                End Using
            Else
                picTeamLogo.Image = Nothing ' set a default image
            End If
        End If

        LoadTeamMembers(TeamID)
        LoadPendingRequest(TeamID)
        conn.Close()

    End Sub

    Private Sub btnRemoveMember_Click(sender As Object, e As EventArgs) Handles btnRemoveMember6.Click, btnRemoveMember5.Click, btnRemoveMember4.Click, btnRemoveMember3.Click, btnRemoveMember2.Click, btnRemoveMember1.Click
        If MsgBox("Are you sure you want to remove this member from the team?", MsgBoxStyle.YesNo Or MsgBoxStyle.Question, "Remove Member?") = MsgBoxResult.No Then
            Exit Sub
        End If
        Dim btn As Button = CType(sender, Button)
        Dim removeMemberID As Integer = -1
        Select Case btn.Name
            Case "btnRemoveMember1"
                removeMemberID = CInt(lblMember1.Tag)
            Case "btnRemoveMember2"
                removeMemberID = CInt(lblMember2.Tag)
            Case "btnRemoveMember3"
                removeMemberID = CInt(lblMember3.Tag)
            Case "btnRemoveMember4"
                removeMemberID = CInt(lblMember4.Tag)
            Case "btnRemoveMember5"
                removeMemberID = CInt(lblMember5.Tag)
            Case "btnRemoveMember6"
                removeMemberID = CInt(lblMember6.Tag)
        End Select
        Dim query As String = "DELETE FROM TeamMembers WHERE TeamID = ? AND UserID = ?"
        Using cmd As New OleDbCommand(query, conn)
            cmd.Parameters.AddWithValue("?", TeamID)
            cmd.Parameters.AddWithValue("?", removeMemberID)
            conn.Open()
            cmd.ExecuteNonQuery()
            ' Reload team members after removal
            LoadTeamMembers(TeamID)
            conn.Close()
        End Using
    End Sub

    Private Sub btnAcceptRequest_Click(sender As Object, e As EventArgs) Handles btnAcceptRequest.Click
        If lvPendingRequest.SelectedItems.Count = 0 Then
            MsgBox("Select a user to accept.")
            Exit Sub
        End If

        If IsUserAlreadyInTeam(CInt(lvPendingRequest.SelectedItems(0).Tag), 1) Then
            MsgBox("This user is already a member of the team.")
            Exit Sub
        End If

        Dim selectedUserID = CInt(lvPendingRequest.SelectedItems(0).Tag) ' Get the UserID from the selected item
        Dim cmd As New OleDbCommand("UPDATE TeamMembers SET Status = 'Member' WHERE UserID = ? AND TeamID = ?", conn)
        cmd.Parameters.AddWithValue("?", selectedUserID)
        cmd.Parameters.AddWithValue("?", TeamID)

        conn.Open()
        cmd.ExecuteNonQuery()

        Dim deleteCmd As New OleDbCommand("DELETE TeamMembers.* FROM TeamMembers INNER JOIN Teams ON TeamMembers.TeamID = Teams.TeamID WHERE TeamMembers.UserID = ? AND TeamMembers.Status = 'Pending' AND Teams.GameID = ?", conn)
        deleteCmd.Parameters.AddWithValue("?", selectedUserID)
        deleteCmd.Parameters.AddWithValue("?", 1)
        deleteCmd.ExecuteNonQuery()

        MsgBox("User accepted!")
        LoadPendingRequest(TeamID) ' Refresh the list
        LoadTeamMembers(TeamID) ' Refresh the team members list)
        conn.Close()
    End Sub

    Private Sub btnRejectRequest_Click(sender As Object, e As EventArgs) Handles btnRejectRequest.Click
        If lvPendingRequest.SelectedItems.Count = 0 Then
            MsgBox("Please select a user to reject.")
            Exit Sub
        End If

        Dim selectedUserID As Integer = CInt(lvPendingRequest.SelectedItems(0).Tag)

        conn.Open()

        Dim deleteCmd As New OleDbCommand("
        DELETE FROM TeamMembers 
        WHERE UserID = ? AND TeamID = ? AND Status = 'Pending'", conn)
        deleteCmd.Parameters.AddWithValue("?", selectedUserID)
        deleteCmd.Parameters.AddWithValue("?", TeamID)

        deleteCmd.ExecuteNonQuery()
        conn.Close()

        MsgBox("Application rejected and removed.")

        ' Refresh the list
        LoadPendingRequest(TeamID)
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles btnTransferLeadership.Click
        Dim inputUsername As String = InputBox("Enter the username of the member you want to transfer leadership to:", "Transfer Leadership")

        ' Cancel or empty input
        If String.IsNullOrWhiteSpace(inputUsername) Then
            MsgBox("Transfer cancelled.")
            Exit Sub
        End If

        conn.Open()

        ' Check if user exists and is a member of the team
        Dim checkCmd As New OleDbCommand("
        SELECT U.UserID 
        FROM Users U
        INNER JOIN TeamMembers TM ON U.UserID = TM.UserID
        WHERE U.Username = ? AND TM.TeamID = ? AND TM.Status = 'Member'", conn)
        checkCmd.Parameters.AddWithValue("?", inputUsername)
        checkCmd.Parameters.AddWithValue("?", TeamID)

        Dim result = checkCmd.ExecuteScalar()

        If result Is Nothing Then
            MsgBox("No such member found in your team.")
            conn.Close()
            Exit Sub
        End If

        Dim newLeaderID As Integer = CInt(result)

        ' Prevent transferring to self
        If newLeaderID = LoggedInUserID Then
            MsgBox("You are already the leader.")
            conn.Close()
            Exit Sub
        End If

        ' Confirm transfer
        If MsgBox("Transfer leadership to " & inputUsername & "?", MsgBoxStyle.YesNo) = MsgBoxResult.No Then
            conn.Close()
            Exit Sub
        End If

        ' Transfer leadership
        Dim updateCmd As New OleDbCommand("UPDATE Teams SET LeaderUserID = ? WHERE TeamID = ?", conn)
        updateCmd.Parameters.AddWithValue("?", newLeaderID)
        updateCmd.Parameters.AddWithValue("?", TeamID)
        updateCmd.ExecuteNonQuery()

        conn.Close()

        MsgBox("Leadership transferred to " & inputUsername & ".")

        mainTeamUpForm.btnEditTeam.Enabled = False
        Me.Close()

    End Sub

    Private Sub btnDeleteTeam_Click(sender As Object, e As EventArgs) Handles btnDeleteTeam.Click

        If MsgBox("Are you sure you want to delete your team? This action cannot be undone.", MsgBoxStyle.YesNo) = MsgBoxResult.No Then
            Exit Sub
        End If

        conn.Open()

        ' Step 1: Delete all members from the team
        Dim deleteMembersCmd As New OleDbCommand("DELETE FROM TeamMembers WHERE TeamID = ?", conn)
        deleteMembersCmd.Parameters.AddWithValue("?", TeamID)
        deleteMembersCmd.ExecuteNonQuery()

        ' Step 2: Delete the team itself
        Dim deleteTeamCmd As New OleDbCommand("DELETE FROM Teams WHERE TeamID = ?", conn)
        deleteTeamCmd.Parameters.AddWithValue("?", TeamID)
        deleteTeamCmd.ExecuteNonQuery()

        conn.Close()

        MsgBox("Your team has been deleted.")
        mainTeamUpForm.btnEditTeam.Enabled = False
        mainTeamUpForm.btnLeaveTeam.Enabled = False
        Me.Close()
    End Sub

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        If txtTeamName.Text = "" Or txtDescription.Text = "" Or TeamType = "" Or txtTeamCommunication.Text = "" Then
            MsgBox("Please fill all the information to save.", MsgBoxStyle.Information)
            Exit Sub
        End If
        ' Check if minimum points is higher than creator points
        If nudMinPoints.Value > GetPoints(LoggedInUserID, 1) Then
            MsgBox("Minimum points must be lower or equal to current creator user points.", MsgBoxStyle.Exclamation)
            Exit Sub
        End If
        Dim img() As Byte = Nothing
        Try
            If picTeamLogo.Image IsNot Nothing Then
                ' Clone the image before saving to prevent GDI+ errors
                Using clonedImage As New Bitmap(picTeamLogo.Image)
                    Using ms As New IO.MemoryStream()
                        clonedImage.Save(ms, System.Drawing.Imaging.ImageFormat.Png)
                        img = ms.ToArray()
                    End Using
                End Using
            End If
        Catch ex As Exception
            MessageBox.Show("Failed to save image. Error: " & ex.Message)
        End Try

        ' Update team information
        Dim updateCmd As New OleDbCommand("UPDATE Teams SET TeamName = ?, TeamDescription = ?, MinPoints = ?, TeamComm = ?, TeamType = ?, Logo = ? WHERE TeamID = ?", conn)
        updateCmd.Parameters.AddWithValue("?", txtTeamName.Text)
        updateCmd.Parameters.AddWithValue("?", txtDescription.Text)
        updateCmd.Parameters.AddWithValue("?", nudMinPoints.Value)
        updateCmd.Parameters.AddWithValue("?", txtTeamCommunication.Text)
        updateCmd.Parameters.AddWithValue("?", TeamType)
        If img IsNot Nothing Then
            updateCmd.Parameters.AddWithValue("?", img)
        Else
            updateCmd.Parameters.AddWithValue("?", DBNull.Value) ' If no image, set to DBNull
        End If
        updateCmd.Parameters.AddWithValue("?", TeamID)
        conn.Open()
        updateCmd.ExecuteNonQuery()
        conn.Close()
        MsgBox("Team information updated successfully.")

    End Sub

    Private Sub btnView1_Click(sender As Object, e As EventArgs) Handles btnView6.Click, btnView5.Click, btnView4.Click, btnView3.Click, btnView2.Click, btnView1.Click
        Dim btn As Button = CType(sender, Button)
        Select Case btn.Name
            Case "btnView1"
                frmUserInfo.viewedUserID = CInt(lblMember1.Tag)
            Case "btnView2"
                frmUserInfo.viewedUserID = CInt(lblMember2.Tag)
            Case "btnView3"
                frmUserInfo.viewedUserID = CInt(lblMember3.Tag)
            Case "btnView4"
                frmUserInfo.viewedUserID = CInt(lblMember4.Tag)
            Case "btnView5"
                frmUserInfo.viewedUserID = CInt(lblMember5.Tag)
            Case "btnView6"
                frmUserInfo.viewedUserID = CInt(lblMember6.Tag)
        End Select
        frmUserInfo.ShowDialog()
    End Sub

    Private Sub btnViewProfile_Click(sender As Object, e As EventArgs) Handles btnViewProfile.Click
        If lvPendingRequest.SelectedItems.Count = 0 Then
            MsgBox("Select a user to view profile.")
            Exit Sub
        End If
        Dim selectedUserID = CInt(lvPendingRequest.SelectedItems(0).Tag) ' Get the UserID from the selected item
        frmUserInfo.viewedUserID = selectedUserID ' Set the viewed user ID to the selected user's ID
        frmUserInfo.ShowDialog() ' Show the user info form
    End Sub
End Class