Imports System.Data.OleDb

Public Class frmMobileLegendsAssessment

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles btnStartAssessment.Click
        Dim sql As String = "SELECT LastAssessmentTime FROM UserGamePoints WHERE UserID = ? AND GameID = ?"
        Dim cmd As New OleDbCommand(sql, conn)
        cmd.Parameters.AddWithValue("?", LoggedInUserID)
        cmd.Parameters.AddWithValue("?", 1)

        'check whether last assessment completed is within 24 hours
        Try
            conn.Open()
            Dim reader As OleDbDataReader = cmd.ExecuteReader()
            If reader.HasRows Then
                reader.Read()
                If Not IsDBNull(reader("LastAssessmentTime")) Then
                    Dim lastTime As DateTime = Convert.ToDateTime(reader("LastAssessmentTime"))
                    If Date.Now.Subtract(lastTime).TotalHours < 6 Then
                        MsgBox("You can only attempt the assessment once every 6 hours." & vbNewLine & $"Remaining hours : {6 - Date.Now.Subtract(lastTime).TotalHours:F2}h", MsgBoxStyle.Information)
                        conn.Close()
                        Exit Sub
                    End If
                End If
            End If
            reader.Close()
            conn.Close()
        Catch ex As Exception
            MessageBox.Show("Error checking last assessment time: " & ex.Message)
            If conn.State = ConnectionState.Open Then conn.Close()
            Exit Sub
        End Try

        'updating the last assessment time
        Dim updateSql As String = "UPDATE UserGamePoints SET LastAssessmentTime = Now() WHERE UserID = ? AND GameID = ?"
        Dim updateCmd As New OleDbCommand(updateSql, conn)
        updateCmd.Parameters.AddWithValue("?", CInt(LoggedInUserID))
        updateCmd.Parameters.AddWithValue("?", 1)
        Try
            conn.Open()
            updateCmd.ExecuteNonQuery()
            conn.Close()
        Catch ex As Exception
            MessageBox.Show("Error saving assessment time: " & ex.Message)
            If conn.State = ConnectionState.Open Then conn.Close()
        End Try

        Me.Close()
        frmMobileLegendsQuestions.ShowDialog()
    End Sub
End Class