Imports System.Data.OleDb

Public Class frmAssessmentResult

    Private Sub frmAssessmentResult_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        lblScore.Text = $"Your Score    : {assessmentScore}/20"
        Dim scorePerformance, timePerformance As Double
        Dim pointsChange As Double

        'formula tu calculate points change
        scorePerformance = (assessmentScore / 20) * 70
        timePerformance = (timeleft / 600) * 30
        pointsChange = -50 + scorePerformance + timePerformance

        lblPointsChange.Text = $"Points Change : {pointsChange}"

        'updating the score into database
        Dim updateSql As String = "UPDATE UserGamePoints SET Points = Points + ? WHERE UserID = ? AND GameID = ?"
        Dim cmd As New OleDbCommand(updateSql, conn)

        cmd.Parameters.AddWithValue("?", pointsChange) ' Can be + or -
        cmd.Parameters.AddWithValue("?", LoggedInUserID) ' Your global or stored UserID
        cmd.Parameters.AddWithValue("?", 1) ' 1 = GameID for Mobile Legends (example)

        Try
            conn.Open()
            cmd.ExecuteNonQuery()
            conn.Close()
        Catch ex As Exception
            MessageBox.Show("Error updating points: " & ex.Message)
            If conn.State = ConnectionState.Open Then conn.Close()
        End Try

        'displaying the score in the form
        Dim sql As String = "SELECT Points FROM UserGamePoints WHERE UserID = ? AND GameID = ?"
        Dim cmdDisplay As New OleDbCommand(sql, conn)

        cmdDisplay.Parameters.AddWithValue("?", LoggedInUserID)
        cmdDisplay.Parameters.AddWithValue("?", 1) ' 1 = GameID for Mobile Legends

        Try
            conn.Open()
            Dim reader As OleDbDataReader = cmdDisplay.ExecuteReader()
            If reader.HasRows AndAlso reader.Read() Then
                lblUpdatedPoints.Text = reader("Points").ToString()
            End If
            reader.Close()
            conn.Close()
        Catch ex As Exception
            MessageBox.Show("Error retrieving points: " & ex.Message)
            If conn.State = ConnectionState.Open Then conn.Close()
        End Try

        Dim newPoints As Double = GetPoints(LoggedInUserID, 1) ' 1 = GameID for Mobile Legends)
        Dim newRank As Integer = Nothing
        Select Case newPoints
            Case Is < 200
                newRank = 1 ' Newlight
            Case Is < 500
                newRank = 2 ' Explorer
            Case Is < 1000
                newRank = 3 ' Vanguard
            Case Is < 1500
                newRank = 4 ' Prestige
            Case Is >= 1500
                newRank = 5 ' Apex
        End Select
        '' Update the rank in the database
        Dim updateRankSql As String = "UPDATE UserGamePoints SET RankID = ? WHERE UserID = ? AND GameID = ?"
        Dim cmdUpdateRank As New OleDbCommand(updateRankSql, conn)
        cmdUpdateRank.Parameters.AddWithValue("?", newRank)
        cmdUpdateRank.Parameters.AddWithValue("?", LoggedInUserID)
        cmdUpdateRank.Parameters.AddWithValue("?", 1) ' 1 = GameID for Mobile Legends
        Try
            conn.Open()
            cmdUpdateRank.ExecuteNonQuery()
            conn.Close()
        Catch ex As Exception
            MessageBox.Show("Error updating rank: " & ex.Message)
            If conn.State = ConnectionState.Open Then conn.Close()
        End Try
        lblRankName.Text = GetUserRankName(LoggedInUserID, 1) ' 1 = GameID for Mobile Legends
        picMyRank.Image = GetUserRankImage(LoggedInUserID, 1) ' 1 = GameID for Mobile Legends)
    End Sub

    Private Sub frmAssessmentResult_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed
        timeleft = 600 'reset the timer
        assessmentScore = 0
    End Sub


End Class