Imports System.Data.OleDb

Module GlobalVariable
    'user info public variable
    Public LoggedInUsername As String
    Public LoggedInUserID As Integer
    Public LoggedInProfilePicture As Image
    Public LoggedInUserRole As String

    'assessment info Public variable
    Public assessmentScore As Double = 0
    Public timeleft As Integer = 600
    Function GetPoints(userID As Integer, gameID As Integer) As Integer
        Dim conn As New OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=|DataDirectory|\PHANTOMSGamingHub.accdb")
        Dim points As Integer = 0

        Try
            conn.Open()
            Dim cmd As New OleDbCommand("SELECT Points FROM UserGamePoints WHERE UserID = ? AND GameID = ?", conn)
            cmd.Parameters.AddWithValue("?", userID)
            cmd.Parameters.AddWithValue("?", gameID)

            Dim reader As OleDbDataReader = cmd.ExecuteReader()

            If reader.Read() Then 'if reader has rows, returns true and move to the row
                points = CInt(reader("Points"))
            End If

            reader.Close()
            conn.Close()
        Catch ex As Exception
            MessageBox.Show("Error retrieving points: " & ex.Message)
            If conn.State = ConnectionState.Open Then conn.Close()
        End Try

        Return points
    End Function

    'connection string
    Public conn As New OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=|DataDirectory|\PHANTOMSGamingHub.accdb")

    'function to get the number of team members
    Public Function GetTeamMemberCount(teamID As Integer) As Integer ' function to calculate number of team members
        Dim count As Integer = 0
        Dim query As String = "SELECT COUNT(*) FROM TeamMembers WHERE TeamID = ? And Status = 'Member'"

        Using cmd As New OleDbCommand(query, conn)
            cmd.Parameters.AddWithValue("?", teamID)

            count = CInt(cmd.ExecuteScalar())
        End Using

        Return count
    End Function

    Public Function GetUserRankName(userID As Integer, gameID As Integer) As String
        Dim rankcmd As New OleDbCommand("SELECT Rank.RankName FROM UserGamePoints INNER JOIN Rank ON UserGamePoints.RankID = Rank.RankID WHERE UserGamePoints.UserID = ? AND UserGamePoints.GameID = ?", conn)
        rankcmd.Parameters.AddWithValue("?", userID)
        rankcmd.Parameters.AddWithValue("?", gameID)
        Dim rankName As String = Nothing
        Try
            conn.Open()
            Dim reader As OleDbDataReader = rankcmd.ExecuteReader()
            If reader.HasRows AndAlso reader.Read() Then
                rankName = reader("RankName").ToString()
            End If
            reader.Close()
        Catch ex As Exception
            MessageBox.Show("Error retrieving rank: " & ex.Message)
        Finally
            If conn.State = ConnectionState.Open Then conn.Close()
        End Try
        Return rankName
    End Function
    Public Function GetUserRankImage(userID As Integer, gameID As Integer) As Image
        Dim rankcmd As New OleDbCommand("SELECT Rank.RankImage FROM UserGamePoints INNER JOIN Rank ON UserGamePoints.RankID = Rank.RankID WHERE UserGamePoints.UserID = ? AND UserGamePoints.GameID = ?", conn)
        rankcmd.Parameters.AddWithValue("?", userID)
        rankcmd.Parameters.AddWithValue("?", gameID)
        Dim rankImage As Image = Nothing
        Try
            conn.Open()
            Dim reader As OleDbDataReader = rankcmd.ExecuteReader()
            If reader.HasRows AndAlso reader.Read() Then
                Dim imageBytes As Byte() = CType(reader("RankImage"), Byte())
                Using ms As New IO.MemoryStream(imageBytes)
                    rankImage = Image.FromStream(ms)
                End Using
            End If
            reader.Close()
        Catch ex As Exception
            MessageBox.Show("Error retrieving rank image: " & ex.Message)
        Finally
            If conn.State = ConnectionState.Open Then conn.Close()
        End Try
        conn.Close()
        Return rankImage

    End Function
    Public Function GetUserRankImageNoConnOpen(userID As Integer, gameID As Integer) As Image
        Dim rankcmd As New OleDbCommand("SELECT Rank.RankImage FROM UserGamePoints INNER JOIN Rank ON UserGamePoints.RankID = Rank.RankID WHERE UserGamePoints.UserID = ? AND UserGamePoints.GameID = ?", conn)
        rankcmd.Parameters.AddWithValue("?", userID)
        rankcmd.Parameters.AddWithValue("?", gameID)
        Dim rankImage As Image = Nothing
        If conn.State = ConnectionState.Open Then
            conn.Close()
        End If
        If conn.State = ConnectionState.Closed Then
            conn.Open()
        End If
        Try
            Dim reader As OleDbDataReader = rankcmd.ExecuteReader()
            If reader.HasRows AndAlso reader.Read() Then
                Dim imageBytes As Byte() = CType(reader("RankImage"), Byte())
                Using ms As New IO.MemoryStream(imageBytes)
                    rankImage = Image.FromStream(ms)
                End Using
            End If
            reader.Close()
        Catch ex As Exception
            MessageBox.Show("Error retrieving rank image: " & ex.Message)
        Finally
            If conn.State = ConnectionState.Open Then conn.Close()
        End Try
        If conn.State = ConnectionState.Open Then
            conn.Close()
        End If
        Return rankImage
    End Function
End Module
