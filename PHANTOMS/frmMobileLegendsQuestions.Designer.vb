<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmMobileLegendsQuestions
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.lblQuestion = New System.Windows.Forms.Label()
        Me.btnA = New System.Windows.Forms.Button()
        Me.btnB = New System.Windows.Forms.Button()
        Me.btnD = New System.Windows.Forms.Button()
        Me.btnC = New System.Windows.Forms.Button()
        Me.lblTimer = New System.Windows.Forms.Label()
        Me.lblQuestionNum = New System.Windows.Forms.Label()
        Me.tmrAssessmentTime = New System.Windows.Forms.Timer(Me.components)
        Me.SuspendLayout()
        '
        'Label3
        '
        Me.Label3.BackColor = System.Drawing.Color.Transparent
        Me.Label3.Font = New System.Drawing.Font("Impact", 36.0!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.ForeColor = System.Drawing.Color.Aquamarine
        Me.Label3.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.Label3.Location = New System.Drawing.Point(41, 37)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(825, 81)
        Me.Label3.TabIndex = 29
        Me.Label3.Text = "MOBILE LEGENDS ASSESSMENT"
        '
        'lblQuestion
        '
        Me.lblQuestion.BackColor = System.Drawing.Color.Transparent
        Me.lblQuestion.Font = New System.Drawing.Font("Segoe UI Semibold", 13.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblQuestion.ForeColor = System.Drawing.Color.Aquamarine
        Me.lblQuestion.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.lblQuestion.Location = New System.Drawing.Point(59, 137)
        Me.lblQuestion.Name = "lblQuestion"
        Me.lblQuestion.Size = New System.Drawing.Size(833, 226)
        Me.lblQuestion.TabIndex = 66
        Me.lblQuestion.Text = "Question 1 / 20"
        '
        'btnA
        '
        Me.btnA.BackColor = System.Drawing.Color.Black
        Me.btnA.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom
        Me.btnA.FlatAppearance.BorderColor = System.Drawing.Color.Aquamarine
        Me.btnA.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(CType(CType(13, Byte), Integer), CType(CType(113, Byte), Integer), CType(CType(75, Byte), Integer))
        Me.btnA.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnA.Font = New System.Drawing.Font("Segoe UI Semibold", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnA.ForeColor = System.Drawing.Color.Aquamarine
        Me.btnA.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnA.Location = New System.Drawing.Point(65, 397)
        Me.btnA.Name = "btnA"
        Me.btnA.Size = New System.Drawing.Size(523, 68)
        Me.btnA.TabIndex = 81
        Me.btnA.Text = "A"
        Me.btnA.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.btnA.UseVisualStyleBackColor = False
        '
        'btnB
        '
        Me.btnB.BackColor = System.Drawing.Color.Black
        Me.btnB.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom
        Me.btnB.FlatAppearance.BorderColor = System.Drawing.Color.Aquamarine
        Me.btnB.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(CType(CType(13, Byte), Integer), CType(CType(113, Byte), Integer), CType(CType(75, Byte), Integer))
        Me.btnB.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnB.Font = New System.Drawing.Font("Segoe UI Semibold", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnB.ForeColor = System.Drawing.Color.Aquamarine
        Me.btnB.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnB.Location = New System.Drawing.Point(619, 397)
        Me.btnB.Name = "btnB"
        Me.btnB.Size = New System.Drawing.Size(523, 68)
        Me.btnB.TabIndex = 82
        Me.btnB.Text = "B"
        Me.btnB.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.btnB.UseVisualStyleBackColor = False
        '
        'btnD
        '
        Me.btnD.BackColor = System.Drawing.Color.Black
        Me.btnD.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom
        Me.btnD.FlatAppearance.BorderColor = System.Drawing.Color.Aquamarine
        Me.btnD.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(CType(CType(13, Byte), Integer), CType(CType(113, Byte), Integer), CType(CType(75, Byte), Integer))
        Me.btnD.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnD.Font = New System.Drawing.Font("Segoe UI Semibold", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnD.ForeColor = System.Drawing.Color.Aquamarine
        Me.btnD.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnD.Location = New System.Drawing.Point(619, 492)
        Me.btnD.Name = "btnD"
        Me.btnD.Size = New System.Drawing.Size(523, 68)
        Me.btnD.TabIndex = 84
        Me.btnD.Text = "D"
        Me.btnD.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.btnD.UseVisualStyleBackColor = False
        '
        'btnC
        '
        Me.btnC.BackColor = System.Drawing.Color.Black
        Me.btnC.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom
        Me.btnC.FlatAppearance.BorderColor = System.Drawing.Color.Aquamarine
        Me.btnC.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(CType(CType(13, Byte), Integer), CType(CType(113, Byte), Integer), CType(CType(75, Byte), Integer))
        Me.btnC.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnC.Font = New System.Drawing.Font("Segoe UI Semibold", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnC.ForeColor = System.Drawing.Color.Aquamarine
        Me.btnC.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnC.Location = New System.Drawing.Point(65, 492)
        Me.btnC.Name = "btnC"
        Me.btnC.Size = New System.Drawing.Size(523, 68)
        Me.btnC.TabIndex = 83
        Me.btnC.Text = "C"
        Me.btnC.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.btnC.UseVisualStyleBackColor = False
        '
        'lblTimer
        '
        Me.lblTimer.BackColor = System.Drawing.Color.Transparent
        Me.lblTimer.Font = New System.Drawing.Font("Segoe UI Semibold", 13.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTimer.ForeColor = System.Drawing.Color.Aquamarine
        Me.lblTimer.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.lblTimer.Location = New System.Drawing.Point(1014, 37)
        Me.lblTimer.Name = "lblTimer"
        Me.lblTimer.Size = New System.Drawing.Size(142, 67)
        Me.lblTimer.TabIndex = 85
        Me.lblTimer.Text = "Time Left :" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "20:00"
        Me.lblTimer.TextAlign = System.Drawing.ContentAlignment.TopCenter
        '
        'lblQuestionNum
        '
        Me.lblQuestionNum.BackColor = System.Drawing.Color.Transparent
        Me.lblQuestionNum.Font = New System.Drawing.Font("Segoe UI Semibold", 13.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblQuestionNum.ForeColor = System.Drawing.Color.Aquamarine
        Me.lblQuestionNum.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.lblQuestionNum.Location = New System.Drawing.Point(988, 137)
        Me.lblQuestionNum.Name = "lblQuestionNum"
        Me.lblQuestionNum.Size = New System.Drawing.Size(189, 56)
        Me.lblQuestionNum.TabIndex = 86
        Me.lblQuestionNum.Text = "Question 1 / 20"
        '
        'tmrAssessmentTime
        '
        Me.tmrAssessmentTime.Interval = 1000
        '
        'frmMobileLegendsQuestions
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.Black
        Me.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.ClientSize = New System.Drawing.Size(1199, 678)
        Me.Controls.Add(Me.lblQuestionNum)
        Me.Controls.Add(Me.lblTimer)
        Me.Controls.Add(Me.btnD)
        Me.Controls.Add(Me.btnC)
        Me.Controls.Add(Me.btnB)
        Me.Controls.Add(Me.btnA)
        Me.Controls.Add(Me.lblQuestion)
        Me.Controls.Add(Me.Label3)
        Me.Name = "frmMobileLegendsQuestions"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "ML Assessment"
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents Label3 As Label
    Friend WithEvents lblQuestion As Label
    Friend WithEvents btnA As Button
    Friend WithEvents btnB As Button
    Friend WithEvents btnD As Button
    Friend WithEvents btnC As Button
    Friend WithEvents lblTimer As Label
    Friend WithEvents lblQuestionNum As Label
    Friend WithEvents tmrAssessmentTime As Timer
End Class
