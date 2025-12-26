Imports System.Data.OleDb

Public Class frmMobileLegendsQuestions
    Dim questionsTable As New DataTable()
    Dim currentQuestion As Integer = 1
    Dim correctAnswer As String


    Private Sub LoadRandomQuestions()
        Dim adapter As New OleDbDataAdapter("SELECT * FROM AssessmentQuestions WHERE GameID = 1", conn) 'adapter is a middleman between vb.net and access
        adapter.Fill(questionsTable) 'open the connect, fill the whole table with ml question into questionTable

        ' Shuffle rows using LINQ and take 20
        Dim rnd As New Random()
        Dim shuffledRows = questionsTable.AsEnumerable().OrderBy(Function(r) rnd.Next()).Take(20)
        questionsTable = shuffledRows.CopyToDataTable()
    End Sub

    Private Sub GetQuestion(num)
        Dim questionRow As DataRow = questionsTable.Rows(num) 'gets the first row of the AssessmentQuestion Table with ml game id
        lblQuestion.Text = questionRow("Questiontext")
        lblQuestionNum.Text = $"Question {num + 1}/20"
        correctAnswer = questionRow("Answers").ToString.Trim()
    End Sub

    Private Sub frmMobileLegendsQuestions_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        lblTimer.Text = "Time Left:" & vbNewLine & TimeSpan.FromSeconds(timeleft).ToString("mm\:ss") 'dsiplay the timer in a label
        tmrAssessmentTime.Start()
        LoadRandomQuestions()
        GetQuestion(currentQuestion - 1)
    End Sub

    Private Sub btnAnswer_Click(sender As Object, e As EventArgs) Handles btnD.Click, btnC.Click, btnB.Click, btnA.Click

        Dim btn As Button = CType(sender, Button)
        Dim answer As String = ""
        Select Case btn.Name
            Case "btnA"
                answer = "A"
            Case "btnB"
                answer = "B"
            Case "btnC"
                answer = "C"
            Case "btnD"
                answer = "D"
        End Select
        If answer = correctAnswer Then
            assessmentScore += 1
        End If
        currentQuestion += 1
        If currentQuestion <= 20 Then
            GetQuestion(currentQuestion - 1)
        Else
            'resets
            questionsTable.Clear()
            answer = Nothing
            correctAnswer = Nothing
            frmAssessmentResult.ShowDialog()
            Me.Close()
        End If


    End Sub

    'displays the result if the assessment ends abruptly
    Private Sub frmMobileLegendsQuestions_FormClosed(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
        tmrAssessmentTime.Stop()
        If currentQuestion <= 20 Then
            Dim response As MsgBoxResult = MsgBox("Are you sure you want to terminate the assessment. Your time score will be invalid and you can't retake the assessment for 24 hours.", MsgBoxStyle.Exclamation + MsgBoxStyle.YesNo)
            If response <> MsgBoxResult.Yes Then
                e.Cancel = True
                tmrAssessmentTime.Start()
                Exit Sub
            Else
                timeleft = 0
            End If
            frmAssessmentResult.ShowDialog()
        End If
        currentQuestion = 1 'resets the question num into 1
    End Sub

    Private Sub tmrAssessmentTime_Tick(sender As Object, e As EventArgs) Handles tmrAssessmentTime.Tick
        timeleft -= 1
        lblTimer.Text = "Time Left:" & vbNewLine & TimeSpan.FromSeconds(timeleft).ToString("mm\:ss") 'dsiplay the timer in a label
        If timeleft <= 0 Then
            tmrAssessmentTime.Stop()
            MsgBox("Time's up!")
            Me.Close()
        End If
    End Sub
End Class