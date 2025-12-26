Imports System.Data.OleDb

Public Class frmAdminPanel
    Private Sub LoadGenderChart()
        chartGender.Series.Clear()
        chartGender.Titles.Clear()

        ' Create chart title
        chartGender.Titles.Add("Gender Distribution")

        ' Add a series
        Dim genderSeries As New DataVisualization.Charting.Series("Gender")
        genderSeries.ChartType = DataVisualization.Charting.SeriesChartType.Pie
        chartGender.Series.Add(genderSeries)

        ' Query counts from database
        Dim sql As String = "SELECT Gender, COUNT(*) AS Total FROM Users GROUP BY Gender"

        Dim cmd As New OleDbCommand(sql, conn)
        conn.Open()
        Dim reader = cmd.ExecuteReader()
        While reader.Read()
            Dim gender As String = reader("Gender").ToString()
            Dim count As Integer = CInt(reader("Total"))
            genderSeries.Points.AddXY(gender, count)
        End While
        conn.Close()

        ' Optional: show labels
        genderSeries.IsValueShownAsLabel = True
    End Sub

    Private Sub LoadAgeGroupChart()
        chartAgeGroups.Series.Clear()
        chartAgeGroups.Titles.Clear()

        chartAgeGroups.Titles.Add("User Age Distribution")

        Dim ageSeries As New DataVisualization.Charting.Series("AgeGroups")
        ageSeries.ChartType = DataVisualization.Charting.SeriesChartType.Pie
        chartAgeGroups.Series.Add(ageSeries)
        ageSeries.IsValueShownAsLabel = True

        ' Create counters
        Dim ageCounts As New Dictionary(Of String, Integer) From {
        {"<18", 0},
        {"18-24", 0},
        {"25-34", 0},
        {"35-44", 0},
        {"45+", 0}
    }

        ' Query all dates of birth
        Dim sql As String = "SELECT DateOfBirth FROM Users WHERE DateOfBirth IS NOT NULL"

        Dim cmd As New OleDbCommand(sql, conn)
        conn.Open()
        Dim reader = cmd.ExecuteReader()
        While reader.Read()
            Dim dob As Date = CDate(reader("DateOfBirth"))
            Dim age As Integer = DateDiff(DateInterval.Year, dob, Date.Today)
            If Date.Today < dob.AddYears(age) Then age -= 1 ' correct if birthday hasn't occurred yet this year

            ' Group into age bracket
            Select Case age
                Case < 18 : ageCounts("<18") += 1
                Case 18 To 24 : ageCounts("18-24") += 1
                Case 25 To 34 : ageCounts("25-34") += 1
                Case 35 To 44 : ageCounts("35-44") += 1
                Case Else : ageCounts("45+") += 1
            End Select
        End While

        ' Add to chart
        For Each kvp In ageCounts
            If kvp.Value > 0 Then
                ageSeries.Points.AddXY(kvp.Key, kvp.Value)
            End If
        Next
        conn.Close()
    End Sub

    Private Sub LoadWeeklyRegistrationChart()
        chartWeeklyRegistrations.Series.Clear()
        chartWeeklyRegistrations.Titles.Clear()
        chartWeeklyRegistrations.ChartAreas.Clear()
        chartWeeklyRegistrations.ChartAreas.Add("MainArea")

        chartWeeklyRegistrations.Titles.Add("User Registrations per Week")

        Dim series As New DataVisualization.Charting.Series("Registrations")
        series.ChartType = DataVisualization.Charting.SeriesChartType.Line
        series.XValueType = DataVisualization.Charting.ChartValueType.String
        chartWeeklyRegistrations.Series.Add(series)
        series.ChartType = DataVisualization.Charting.SeriesChartType.Line
        ' Set color and thickness
        series.Color = Color.DeepSkyBlue   ' Change to any Color you like
        series.BorderWidth = 3             ' Thickness of the line
        ' Add markers
        series.MarkerStyle = DataVisualization.Charting.MarkerStyle.Circle
        series.MarkerSize = 6
        series.MarkerColor = Color.White

        ' Dictionary to hold week label and count
        Dim registrationData As New SortedDictionary(Of String, Integer)

        ' We'll group registrations by week start date
        Dim sql As String = "SELECT DateCreated FROM Users WHERE DateCreated IS NOT NULL"

        Dim cmd As New OleDbCommand(sql, conn)
        conn.Open()
        Dim reader = cmd.ExecuteReader()
        While reader.Read()
            Dim regDate As Date = CDate(reader("DateCreated"))
            ' Get week start (Monday)
            Dim weekStart As Date = regDate.AddDays(-(regDate.DayOfWeek - DayOfWeek.Monday + 7) Mod 7)
            Dim weekLabel As String = weekStart.ToString("yyyy-MM-dd") ' e.g., "2025-07-15"

            If registrationData.ContainsKey(weekLabel) Then
                registrationData(weekLabel) += 1
            Else
                registrationData(weekLabel) = 1
            End If
        End While


        ' Plot to chart
        For Each kvp In registrationData
            series.Points.AddXY(kvp.Key, kvp.Value)
        Next

        ' Optional: Make line smoother
        series.BorderWidth = 2
        series.MarkerStyle = DataVisualization.Charting.MarkerStyle.Circle
        series.MarkerSize = 6
        chartWeeklyRegistrations.ChartAreas("MainArea").AxisX.Title = "Week Starting"
        chartWeeklyRegistrations.ChartAreas("MainArea").AxisY.Title = "Users Registered"
        With chartWeeklyRegistrations.ChartAreas("MainArea").AxisX
            .LabelStyle.ForeColor = Color.White
            .TitleForeColor = Color.White
        End With

        With chartWeeklyRegistrations.ChartAreas("MainArea").AxisY
            .LabelStyle.ForeColor = Color.White
            .TitleForeColor = Color.White
        End With
        With chartWeeklyRegistrations.ChartAreas("MainArea").AxisX.MajorGrid
            .LineColor = Color.MediumAquamarine
            .LineDashStyle = DataVisualization.Charting.ChartDashStyle.Solid
        End With

        With chartWeeklyRegistrations.ChartAreas("MainArea").AxisY.MajorGrid
            .LineColor = Color.Aquamarine
            .LineDashStyle = DataVisualization.Charting.ChartDashStyle.Solid
        End With
        chartWeeklyRegistrations.ChartAreas("MainArea").BackColor = Color.Transparent
        series.IsValueShownAsLabel = True
        conn.Close()
    End Sub

    Private Sub LoadActiveUserCount()
        Dim activeUserCount As Integer = 0
        Dim sql As String = "SELECT COUNT(*) AS ActiveUsers FROM (SELECT DISTINCT UserID FROM UserGamePoints WHERE lastAssessmentTime >= Date() - 7)"
        Dim cmd As New OleDbCommand(sql, conn)
        conn.Open()
        Dim result = cmd.ExecuteScalar()
        If result IsNot DBNull.Value Then
            activeUserCount = Convert.ToInt32(result)
        End If

        lbl1.Text = activeUserCount.ToString()
        conn.Close()
    End Sub

    Private Sub frmAdminPanel_FormClosed(sender As Object, e As FormClosedEventArgs) Handles MyBase.FormClosed
        End
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles btnManageNews.Click
        frmAdminManageNews.ShowDialog()
    End Sub

    Private Sub btnManageUsers_Click(sender As Object, e As EventArgs) Handles btnManageUsers.Click
        frmAdminManageUsers.ShowDialog()
    End Sub

    Private Sub btnReviewMentorApplications_Click(sender As Object, e As EventArgs) Handles btnReviewMentorApplications.Click
        frmAdminManageMentor.ShowDialog()
    End Sub

    Private Sub btnManageShop_Click(sender As Object, e As EventArgs) Handles btnManageShop.Click
        frmManageShop.ShowDialog()
    End Sub

    Private Sub frmAdminPanel_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        If conn.State = ConnectionState.Open Then
            conn.Close()
        End If
        LoadGenderChart()
        LoadAgeGroupChart()
        LoadWeeklyRegistrationChart()
        LoadActiveUserCount()
        Dim sql As String = "SELECT COUNT(*) AS TotalUsers FROM Users"
        Dim cmd As New OleDbCommand(sql, conn)
        conn.Open()
        Dim result = cmd.ExecuteScalar()
        If result IsNot DBNull.Value Then
            lbl2.Text = Convert.ToInt32(result).ToString()
        End If
        conn.Close()
        Dim sql2 As String = "SELECT COUNT(*) AS TotalMentors FROM Mentors"
        Dim cmd2 As New OleDbCommand(sql2, conn)
        conn.Open()
        Dim result2 = cmd2.ExecuteScalar()
        If result2 IsNot DBNull.Value Then
            lbl3.Text = Convert.ToInt32(result2).ToString()
        End If
        conn.Close()
        Dim sql3 As String = "SELECT COUNT(*) AS TotalTeams FROM Teams"
        Dim cmd3 As New OleDbCommand(sql3, conn)
        conn.Open()
        Dim result3 = cmd3.ExecuteScalar()
        If result3 IsNot DBNull.Value Then
            lbl4.Text = Convert.ToInt32(result3).ToString()
        End If
        conn.Close()
        Dim sql4 As String = "SELECT Total FROM TotalRevenue WHERE ID = 3"
        Dim cmd4 As New OleDbCommand(sql4, conn)
        Dim totalRevenue As Double = 0
        conn.Open()
        Dim result4 = cmd4.ExecuteScalar()
        lblTotalRevenue.Text = "RM " & If(result4 IsNot DBNull.Value, Convert.ToDouble(result4).ToString("F2"), "0.00")
        conn.Close()
    End Sub

    Private Sub btnNumberOfUsers_MouseEnter(sender As Object, e As EventArgs) Handles btn1.MouseEnter, btn2.MouseEnter, btn3.MouseEnter, btn4.MouseEnter
        Dim btn As Button = CType(sender, Button)
        Dim number As String = btn.Name.Substring(3) ' Get the number part after "btn"
        Dim label As Label = Me.Controls("lbl" & number)
        label.BackColor = Color.FromArgb(23, 136, 102)
        label.ForeColor = Color.White
    End Sub

    Private Sub btnNumberOfUsers_MouseLeave(sender As Object, e As EventArgs) Handles btn1.MouseLeave, btn2.MouseLeave, btn3.MouseLeave, btn4.MouseLeave
        Dim btn As Button = CType(sender, Button)
        Dim number As String = btn.Name.Substring(3) ' Get the number part after "btn"
        Dim label As Label = Me.Controls("lbl" & number)
        label.BackColor = Color.Transparent
        label.ForeColor = Color.Aquamarine
    End Sub


End Class