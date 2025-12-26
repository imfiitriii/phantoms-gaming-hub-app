Imports System.Data.OleDb

Public Class frmPUBGTeamup
    Dim currentPage As Integer = 0
    Const pageSize As Integer = 5
    Friend TeamViewID As Integer = Nothing
    Friend MyTeamID As Integer

    Private Sub DisplayMyTeamMembers(myTeamID As Integer) ' sub to get a list of team members 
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
            lstMyTeamMembers.Items.Add(members)
        Next


    End Sub

    'displaying 5 random team per page
    Dim allRandomTeams As New List(Of DataRow)() 'define a list that stores rows of teams (for looping using index)

    Private Sub LoadAllTeams()
        Dim query As String = "SELECT * FROM Teams WHERE GameID = 2 ORDER BY Rnd(-TeamID)" 'select all team (random order)
        Dim cmd As New OleDbCommand(query, conn)

        Dim dt As New DataTable() 'set a datatable that hold all the teams 
        Dim adapter As New OleDbDataAdapter(cmd)
        adapter.Fill(dt) 'fill the datatable with teams

        allRandomTeams = dt.AsEnumerable().ToList() 'change the dataTable into elements of rows and stored in a list
    End Sub

    'shows 5 teams per page
    Private Sub DisplayTeamPage()
        Dim startIndex As Integer = currentPage * pageSize 'first index for a team
        Dim endIndex As Integer = Math.Min(startIndex + pageSize, allRandomTeams.Count) 'last index, 4

        For i As Integer = 0 To pageSize - 1
            Dim labelControl As Label = CType(Me.Controls("lblTeam" & (i + 1)), Label) 'sets a variable as label
            Dim TeamIdLabel As Label = CType(Me.Controls("lblTeamID" & (i + 1)), Label)
            Dim PictureBoxControl As PictureBox = CType(Me.Controls("picTeamLogo" & (i + 1)), PictureBox)
            Dim teamTypeLabels As Label = CType(Me.Controls("lblTeamType" & (i + 1)), Label)
            Dim ViewButton As Button = CType(Me.Controls("btnView" & (i + 1)), Button)

            If (startIndex + i) < endIndex Then 'if theres still a team from 5 teams
                Dim row = allRandomTeams(startIndex + i)
                labelControl.Text = row("TeamName").ToString() 'extract the teamName from rows with the index
                TeamIdLabel.Text = row("TeamID")
                teamTypeLabels.Text = row("TeamType").ToString()

                If Not IsDBNull(row("Logo")) Then
                    Dim imageBytes() As Byte = CType(row("Logo"), Byte())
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
                TeamIdLabel.Text = ""
                teamTypeLabels.Text = ""
                labelControl.Tag = Nothing
                PictureBoxControl.Visible = False
                ViewButton.Enabled = False
            End If
        Next

        btnPrevious.Enabled = currentPage > 0
        btnNext.Enabled = endIndex < allRandomTeams.Count
    End Sub


    Private Sub lblCreateTeam_Click(sender As Object, e As EventArgs) Handles lblCreateTeam.Click
        frmPUBGCreateTeam.ShowDialog()
    End Sub


    Private Sub frmMobileLegendsTeamup_Load(sender As Object, e As EventArgs) Handles MyBase.Load, btnRefresh.Click
        If conn.State = ConnectionState.Open Then
            conn.Close()
        End If

        'when team page loads, it reads either user has team or not 
        Dim query As String =
        "SELECT Teams.TeamName, Teams.TeamComm, Teams.LeaderUserID, Teams.Logo, Teams.TeamID, Teams.TeamType, Teams.TeamDescription, Teams.MinPoints " & 'selecting the team name, id, description and logo for user
        "FROM Teams " &
        "INNER JOIN TeamMembers ON Teams.TeamID = TeamMembers.TeamID " & 'combining teamMembers table with teams table if they have same TeamID
        "WHERE TeamMembers.UserID = ? AND Teams.GameID = 2 And Status = 'Member'" 'filtering to loggedInUserID and Game Mobile Legends (only 1 team = 1 row)

        Dim cmd As New OleDbCommand(query, conn)
        cmd.Parameters.AddWithValue("?", LoggedInUserID)

        conn.Open()
        Dim reader As OleDbDataReader = cmd.ExecuteReader()

        If reader.HasRows Then
            btnTeamComm.Enabled = True
            btnLeaveTeam.Enabled = True
            reader.Read()
            MyTeamID = reader("TeamID")
            lblMyTeamName.Text = reader("TeamName").ToString()
            lblMyTeamID.Text = $"ID : {reader("TeamID")}"
            lblMyTeamMembersNum.Text = $"Team Members : {GetTeamMemberCount(reader("TeamID"))}/6"
            lblMyTeamType.Text = $"{reader("TeamType")} Team"
            btnTeamComm.Tag = reader("TeamComm").ToString()
            If Not IsDBNull(reader("Logo")) Then
                Dim imageBytes() As Byte = CType(reader("Logo"), Byte())
                Using ms As New IO.MemoryStream(imageBytes)
                    PicMyTeamLogo.Image = Image.FromStream(ms)
                End Using
            Else
                PicMyTeamLogo.Image = Nothing ' set a default image
            End If
            lstMyTeamMembers.Items.Clear()

            lblMyteamDesc.Text = "Description :" & vbNewLine & reader("TeamDescription").ToString()
            lblMyTeamMinPoints.Text = "Min. points :" & vbNewLine & reader("MinPoints")
            If reader("LeaderUserID") = LoggedInUserID Then
                btnEditTeam.Enabled = True
            Else
                btnEditTeam.Enabled = False
            End If
            DisplayMyTeamMembers(reader("TeamID"))
        Else
            btnLeaveTeam.Enabled = False
            MyTeamID = -1
            lblMyTeamName.Text = "NOT IN A TEAM"
            lblMyTeamID.Text = "ID :"
            lblMyTeamMembersNum.Text = "Team Members : N/A"
            lblMyTeamType.Text = "Team Type N/A"
            PicMyTeamLogo.Image = Nothing
            lstMyTeamMembers.Items.Clear()
            lblMyteamDesc.Text = "Description:"
            lblMyTeamMinPoints.Text = ""
            btnEditTeam.Enabled = False
            btnTeamComm.Tag = "" ' Clear the team communication link
        End If
        conn.Close()

        'load the 5 random teams
        LoadAllTeams()
        DisplayTeamPage()
        If conn.State = ConnectionState.Open Then
            conn.Close()
        End If
    End Sub

    Private Sub btnPrevious_Click(sender As Object, e As EventArgs) Handles btnPrevious.Click
        If currentPage > 0 Then
            currentPage -= 1
            LoadAllTeams()
            DisplayTeamPage()
        End If
    End Sub

    Private Sub btnNext_Click(sender As Object, e As EventArgs) Handles btnNext.Click
        currentPage += 1
        LoadAllTeams()
        DisplayTeamPage()
    End Sub

    Private Sub btnView_Click(sender As Object, e As EventArgs) Handles btnView5.Click, btnView4.Click, btnView3.Click, btnView2.Click, btnView1.Click
        Dim btn As Button = CType(sender, Button)
        Select Case btn.Name
            Case "btnView1"
                TeamViewID = CInt(lblTeamID1.Text)
            Case "btnView2"
                TeamViewID = CInt(lblTeamID2.Text)
            Case "btnView3"
                TeamViewID = CInt(lblTeamID3.Text)
            Case "btnView4"
                TeamViewID = CInt(lblTeamID4.Text)
            Case "btnView5"
                TeamViewID = CInt(lblTeamID5.Text)
        End Select
        frmPUBGTeamInfo.ShowDialog()
    End Sub

    Private Sub btnLeaveTeam_Click(sender As Object, e As EventArgs) Handles btnLeaveTeam.Click
        conn.Open()

        ' get the team ID and leader ID of the user's current team
        Dim cmdTeam As New OleDbCommand("SELECT * FROM Teams WHERE TeamID = ?", conn)
        cmdTeam.Parameters.AddWithValue("?", MyTeamID)

        Dim leaderID As Integer = -1
        Dim reader = cmdTeam.ExecuteReader()

        If reader.Read() Then
            leaderID = CInt(reader("LeaderUserID"))
        Else
            MsgBox("You are not currently a member of any team.")
            conn.Close()
            Exit Sub
        End If
        reader.Close()

        ' 2. Check if user is the leader
        If leaderID = LoggedInUserID Then
            MsgBox("Leaders cannot leave the team directly. Please transfer leadership or disband the team.")
            conn.Close()
            Exit Sub
        End If

        ' 3. Confirm leave
        If MsgBox("Are you sure you want to leave the team?", MsgBoxStyle.Question + MsgBoxStyle.YesNo) = MsgBoxResult.No Then
            conn.Close()
            Exit Sub
        End If

        ' 4. Delete member row
        Dim cmdLeave As New OleDbCommand("
        DELETE FROM TeamMembers 
        WHERE UserID = ? AND TeamID = ?", conn)
        cmdLeave.Parameters.AddWithValue("?", LoggedInUserID)
        cmdLeave.Parameters.AddWithValue("?", MyTeamID)
        cmdLeave.ExecuteNonQuery()

        conn.Close()
        MyTeamID = -1
        MsgBox("You have left the team.")



    End Sub

    Private Sub btnEditTeam_Click(sender As Object, e As EventArgs) Handles btnEditTeam.Click
        frmPUBGTeamEdit.mainTeamUpForm = Me 'send this form reference to edit form (disable edit button if not leader from edit form after transfer leadership)
        frmPUBGTeamEdit.ShowDialog()
    End Sub

    'searcging team by name or ID
    Private Sub btnSearchByName_Click(sender As Object, e As EventArgs) Handles btnSearchByName.Click
        Dim searchName As String = txtSearchTeam.Text
        If String.IsNullOrEmpty(searchName) Then
            MsgBox("Please enter a team name to search.", MsgBoxStyle.Information)
            Exit Sub
        End If
        Dim query As String = "SELECT * FROM Teams WHERE GameID = 2 AND TeamName = ?"
        Dim cmd As New OleDbCommand(query, conn)
        cmd.Parameters.AddWithValue("?", searchName)
        conn.Open()
        Dim reader As OleDbDataReader = cmd.ExecuteReader()
        If reader.HasRows Then
            reader.Read()
            TeamViewID = reader("TeamID")
            frmMLTeamInfo.ShowDialog()
        Else
            MsgBox("No team found with that name.", MsgBoxStyle.Information)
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
        Dim query As String = "SELECT * FROM Teams WHERE GameID = 2 AND TeamID = ?"
        Dim cmd As New OleDbCommand(query, conn)
        cmd.Parameters.AddWithValue("?", searchID)
        Dim reader As OleDbDataReader = cmd.ExecuteReader()
        If reader.HasRows Then
            reader.Read()
            TeamViewID = reader("TeamID")
            frmMLTeamInfo.ShowDialog()
        Else
            MsgBox("No team found with that ID.", MsgBoxStyle.Information)
        End If
        conn.Close()
    End Sub

    Private Sub btnTeamComm_Click(sender As Object, e As EventArgs) Handles btnTeamComm.Click
        Dim teamComm As String = btnTeamComm.Tag.ToString().Trim()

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