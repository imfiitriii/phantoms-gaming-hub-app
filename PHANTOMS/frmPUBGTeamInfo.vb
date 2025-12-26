Imports System.Data.OleDb

Public Class frmPUBGTeamInfo
    Dim TeamID As Integer

    Private Sub DisplayTeamMembers(myTeamID As Integer) ' sub to get a list of team members 
        Dim memberList As New List(Of String)
        Dim query As String = "
        SELECT Users.Username
        FROM TeamMembers
        INNER JOIN Users ON TeamMembers.UserID = Users.UserID 
        WHERE TeamMembers.TeamID = ? AND TeamMembers.Status = 'Member'"

        Using cmd As New OleDbCommand(query, conn)
            cmd.Parameters.AddWithValue("?", myTeamID)

            Dim reader As OleDbDataReader = cmd.ExecuteReader()

            While reader.Read()
                memberList.Add(reader("Username").ToString())
            End While

        End Using

        ' Combine list into display text
        For Each members In memberList
            lstTeamMembers.Items.Add(members)
        Next


    End Sub

    Private Sub frmMLTeamInfo_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        If conn.State = ConnectionState.Open Then
            conn.Close()
        End If
        TeamID = frmPUBGTeamup.TeamViewID
        Dim query As String =
        "SELECT Teams.TeamName, Teams.Logo, Teams.TeamID, Teams.TeamType, Teams.TeamDescription, Teams.MinPoints " & 'selecting the team name, id, description and logo for user
        "FROM Teams " &
        "INNER JOIN TeamMembers ON Teams.TeamID = TeamMembers.TeamID " & 'combining teamMembers table with teams table if they have same TeamID
        "WHERE Teams.TeamID = ?"

        Dim cmd As New OleDbCommand(query, conn)
        cmd.Parameters.AddWithValue("?", TeamID)

        conn.Open()
        Dim reader As OleDbDataReader = cmd.ExecuteReader()

        If reader.HasRows Then
            reader.Read()
            lblTeamName.Text = reader("TeamName").ToString()
            lblTeamID.Text = "ID : " & reader("TeamID").ToString()
            lblTeamMembersNum.Text = $"Team Members : {GetTeamMemberCount(reader("TeamID"))}/6"
            lblTeamType.Text = $"{reader("TeamType")} Team"
            If Not IsDBNull(reader("Logo")) Then
                Dim imageBytes() As Byte = CType(reader("Logo"), Byte())
                Using ms As New IO.MemoryStream(imageBytes)
                    picTeamLogo.Image = Image.FromStream(ms)
                End Using
            Else
                picTeamLogo.Image = Nothing ' Or set a default image
            End If
            'DisplayMyTeamMembers(reader("TeamID"))
            DisplayTeamMembers(TeamID)
            lblTeamDesc.Text = "Description :" & vbNewLine & reader("TeamDescription").ToString()
            lblTeamMinPoints.Text = "Min points :" & reader("MinPoints")
        End If
        conn.Close()
    End Sub

    Private Sub frmMLTeamInfo_FormClosed(sender As Object, e As FormClosedEventArgs) Handles MyBase.FormClosed
        Me.Dispose()
    End Sub

    Private Sub btnApplyToJoin_Click(sender As Object, e As EventArgs) Handles btnApplyToJoin.Click
        conn.Open()

        'check whether the team member is full
        Dim cmdCheckFull As New OleDbCommand("SELECT COUNT(*) FROM TeamMembers WHERE TeamID = ? And Status = 'Member'", conn)
        cmdCheckFull.Parameters.AddWithValue("?", TeamID)
        Dim memberCount As Integer = CInt(cmdCheckFull.ExecuteScalar())
        If memberCount >= 6 Then
            MsgBox("Team is full.", MsgBoxStyle.Information)
            conn.Close()
            Exit Sub
        End If

        'check whether user minimum points is enough to join
        Dim cmdMinPoints As New OleDbCommand("SELECT * FROM Teams WHERE TeamID = ?", conn)
        cmdMinPoints.Parameters.AddWithValue("?", TeamID)
        Dim reader = cmdMinPoints.ExecuteReader()
        Dim minPoints As Integer = 0
        If reader.Read() Then
            minPoints = CInt(reader("MinPoints"))
        End If
        reader.Close()
        If GetPoints(LoggedInUserID, 2) < minPoints Then
            MsgBox("You do not meet the team's minimum point requirement ")
            conn.Close()
            Exit Sub
        End If

        'check whether user is currently in a team
        Dim cmdCheckExistingTeam As New OleDbCommand("SELECT COUNT(*) FROM TeamMembers INNER JOIN Teams ON TeamMembers.TeamID = Teams.TeamID WHERE TeamMembers.UserID = ? AND TeamMembers.Status = 'Member' AND Teams.GameID = ?", conn)
        cmdCheckExistingTeam.Parameters.AddWithValue("?", LoggedInUserID)
        cmdCheckExistingTeam.Parameters.AddWithValue("?", 2)
        Dim inTeam = CInt(cmdCheckExistingTeam.ExecuteScalar())
        If inTeam > 0 Then
            MsgBox("You are already a member of a team.")
            conn.Close()
            Exit Sub
        End If

        'check if user has already sent a request to join this team
        Dim cmdCheckPending As New OleDbCommand("SELECT COUNT(*) FROM TeamMembers WHERE UserID = ? AND TeamID = ? AND Status = 'Pending'", conn)
        cmdCheckPending.Parameters.AddWithValue("?", LoggedInUserID)
        cmdCheckPending.Parameters.AddWithValue("?", TeamID)
        Dim pendingCount As Integer = CInt(cmdCheckPending.ExecuteScalar())
        If pendingCount > 0 Then
            MsgBox("You have already sent a request to join this team.")
            conn.Close()
            Exit Sub
        End If

        'after all validation check, insert the data into team members table with pending status
        Dim cmdInsert As New OleDbCommand("INSERT INTO TeamMembers (UserID, TeamID, Status) VALUES (?, ?, 'Pending')", conn)
        cmdInsert.Parameters.AddWithValue("?", LoggedInUserID)
        cmdInsert.Parameters.AddWithValue("?", TeamID)
        cmdInsert.Parameters.AddWithValue("?", 2) ' Game ID for PUBG Mobile
        cmdInsert.ExecuteNonQuery()

        conn.Close()
        MsgBox("Application sent! Waiting for leader approval.")

    End Sub
End Class