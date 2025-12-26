Imports System.Data.OleDb
Imports System.Drawing.Printing
Imports System.IO

Public Class frmCreateTeam
    Dim TeamType As String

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

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles btnRegister.Click
        'Check whether the user is in any team first
        Dim checkCmd As New OleDbCommand("SELECT COUNT (*) " & 'count the row
        "FROM Teams " &
        "INNER JOIN TeamMembers ON Teams.TeamID = TeamMembers.TeamID " & 'combining teamMembers table with teams table if they have same TeamID (getting all the team)
        "WHERE TeamMembers.UserID = ? AND Teams.GameID = 1 AND TeamMembers.Status = 'Member'", conn)  'filtering to loggedInUserID and Game Mobile Legends (only 1 team = 1 row)

        checkCmd.Parameters.AddWithValue("?", LoggedInUserID)

        conn.Open()
        Dim count As Integer = CInt(checkCmd.ExecuteScalar())
        conn.Close()

        If count > 0 Then
            MessageBox.Show("You are already in a team for Mobile Legends. You cannot create a new one.", "Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        'check unfilled data
        If txtTeamName.Text = Nothing Or txtDescription.Text = Nothing Or TeamType = Nothing Or txtTeamCommunication.Text = Nothing Then
            MsgBox("Please fill all the information to register.", MsgBoxStyle.Information)
            Exit Sub
        End If

        'check whether minimum points is higher that creator points
        If nudMinPoints.Value > GetPoints(LoggedInUserID, 1) Then
            MsgBox("Minimum points must be lower or equal to current creator user points.", MsgBoxStyle.Exclamation)
            Exit Sub
        End If

        'checking the team name
        Dim checkTeamNameCmd As New OleDbCommand("SELECT COUNT (*) FROM Teams WHERE TeamName = ? AND GameID = 1", conn)
        checkTeamNameCmd.Parameters.AddWithValue("?", UCase(txtTeamName.Text))
        Try
            conn.Open()
            Dim existingCount As Integer = CInt(checkTeamNameCmd.ExecuteScalar())
            conn.Close()

            If existingCount > 0 Then
                MessageBox.Show("Team name is already taken. Please use another name.")
                Exit Sub
            End If
        Catch ex As Exception
            MessageBox.Show("Error during validity check: " & ex.Message)
            If conn.State = ConnectionState.Open Then conn.Close()
            Exit Sub
        End Try


        'check image
        Dim img() As Byte
        If picTeamLogo.Image IsNot Nothing Then
            Using ms As New MemoryStream()
                picTeamLogo.Image.Save(ms, picTeamLogo.Image.RawFormat)
                img = ms.ToArray()
            End Using
        Else
            MsgBox("Enter a team logo.")
            Exit Sub
        End If

        ' PAYMENT PAGE
        frmPaymentPage.price = 10 ' Set the price to 0 for free team creation
        frmPaymentPage.ShowDialog()
        If frmPaymentPage.confirmPayment = False Then
            MessageBox.Show("Team creation cancelled.")
            Exit Sub
        Else
            frmPaymentPage.price = 0 ' Reset the price after confirmation
            frmPaymentPage.confirmPayment = False ' Reset the confirmation flag
        End If

        Dim cmd As New OleDbCommand("INSERT INTO Teams (TeamName, TeamDescription, GameID, Logo, TeamType, MinPoints, LeaderUserID, TeamComm) " &
                                       "VALUES (?, ?, ?, ?, ?, ?, ?, ?)", conn)

        cmd.Parameters.AddWithValue("?", UCase(txtTeamName.Text))
        cmd.Parameters.AddWithValue("?", txtDescription.Text)
        cmd.Parameters.AddWithValue("?", 1) ' GameID is fixed - ml
        cmd.Parameters.AddWithValue("?", img)
        cmd.Parameters.AddWithValue("?", TeamType)
        cmd.Parameters.AddWithValue("?", CInt(nudMinPoints.Value))
        cmd.Parameters.AddWithValue("?", LoggedInUserID) ' Your global variable
        cmd.Parameters.AddWithValue("?", txtTeamCommunication.Text)


        conn.Open()
        cmd.ExecuteNonQuery()

        ' 4. Get TeamID of the newly created team
        cmd = New OleDb.OleDbCommand("SELECT @@IDENTITY", conn)
        Dim newTeamID As Integer = CInt(cmd.ExecuteScalar())

        ' 5. set the creator as leader in TeamMembers table
        cmd = New OleDb.OleDbCommand("INSERT INTO TeamMembers (TeamID, UserID, Status) VALUES (?, ?, ?)", conn)
        cmd.Parameters.AddWithValue("?", newTeamID)
        cmd.Parameters.AddWithValue("?", LoggedInUserID)
        cmd.Parameters.AddWithValue("?", "Member") ' Default user status for new teams
        cmd.ExecuteNonQuery()

        conn.Close()

        MessageBox.Show("Team created successfully!")
        Me.Close()
    End Sub

    Private Sub frmCreateTeam_Load(sender As Object, e As EventArgs) Handles MyBase.Shown
        If GetPoints(LoggedInUserID, 1) < 1000 Then
            btnCompetitive.Enabled = False
            btnCompetitive.BackColor = Color.Maroon
            lblCompetitiveInfo.Visible = True
        Else
            btnCompetitive.Enabled = True
            btnCompetitive.BackColor = Color.FromArgb(2, 43, 31)
            lblCompetitiveInfo.Visible = False
        End If
    End Sub
End Class