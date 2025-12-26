<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmPUBGAssessmentResult
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.lblRankName = New System.Windows.Forms.Label()
        Me.picMyRank = New System.Windows.Forms.PictureBox()
        Me.lblUpdatedPoints = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.lblPointsChange = New System.Windows.Forms.Label()
        Me.lblScore = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        CType(Me.picMyRank, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'lblRankName
        '
        Me.lblRankName.BackColor = System.Drawing.Color.Transparent
        Me.lblRankName.Font = New System.Drawing.Font("Impact", 24.0!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblRankName.ForeColor = System.Drawing.Color.Aquamarine
        Me.lblRankName.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.lblRankName.Location = New System.Drawing.Point(96, 386)
        Me.lblRankName.Name = "lblRankName"
        Me.lblRankName.Size = New System.Drawing.Size(197, 55)
        Me.lblRankName.TabIndex = 79
        Me.lblRankName.Text = "600"
        Me.lblRankName.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'picMyRank
        '
        Me.picMyRank.BackColor = System.Drawing.Color.Transparent
        Me.picMyRank.Location = New System.Drawing.Point(22, 127)
        Me.picMyRank.Name = "picMyRank"
        Me.picMyRank.Size = New System.Drawing.Size(346, 297)
        Me.picMyRank.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.picMyRank.TabIndex = 78
        Me.picMyRank.TabStop = False
        '
        'lblUpdatedPoints
        '
        Me.lblUpdatedPoints.BackColor = System.Drawing.Color.Transparent
        Me.lblUpdatedPoints.Font = New System.Drawing.Font("Impact", 24.0!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblUpdatedPoints.ForeColor = System.Drawing.Color.Aquamarine
        Me.lblUpdatedPoints.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.lblUpdatedPoints.Location = New System.Drawing.Point(594, 300)
        Me.lblUpdatedPoints.Name = "lblUpdatedPoints"
        Me.lblUpdatedPoints.Size = New System.Drawing.Size(129, 55)
        Me.lblUpdatedPoints.TabIndex = 77
        Me.lblUpdatedPoints.Text = "600"
        Me.lblUpdatedPoints.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Label2
        '
        Me.Label2.BackColor = System.Drawing.Color.Transparent
        Me.Label2.Font = New System.Drawing.Font("Segoe UI Semibold", 10.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.ForeColor = System.Drawing.Color.Aquamarine
        Me.Label2.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.Label2.Location = New System.Drawing.Point(391, 316)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(197, 38)
        Me.Label2.TabIndex = 76
        Me.Label2.Text = "Your Updated Points :"
        '
        'lblPointsChange
        '
        Me.lblPointsChange.BackColor = System.Drawing.Color.Transparent
        Me.lblPointsChange.Font = New System.Drawing.Font("Segoe UI Semibold", 10.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblPointsChange.ForeColor = System.Drawing.Color.Aquamarine
        Me.lblPointsChange.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.lblPointsChange.Location = New System.Drawing.Point(391, 262)
        Me.lblPointsChange.Name = "lblPointsChange"
        Me.lblPointsChange.Size = New System.Drawing.Size(210, 38)
        Me.lblPointsChange.TabIndex = 75
        Me.lblPointsChange.Text = "Points Change :"
        '
        'lblScore
        '
        Me.lblScore.BackColor = System.Drawing.Color.Transparent
        Me.lblScore.Font = New System.Drawing.Font("Segoe UI Semibold", 10.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblScore.ForeColor = System.Drawing.Color.Aquamarine
        Me.lblScore.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.lblScore.Location = New System.Drawing.Point(391, 209)
        Me.lblScore.Name = "lblScore"
        Me.lblScore.Size = New System.Drawing.Size(186, 36)
        Me.lblScore.TabIndex = 74
        Me.lblScore.Text = "Your Score : / 20"
        '
        'Label3
        '
        Me.Label3.BackColor = System.Drawing.Color.Transparent
        Me.Label3.Font = New System.Drawing.Font("Impact", 25.8!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.ForeColor = System.Drawing.Color.Aquamarine
        Me.Label3.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.Label3.Location = New System.Drawing.Point(360, 60)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(161, 64)
        Me.Label3.TabIndex = 73
        Me.Label3.Text = "RESULT"
        '
        'frmPUBGAssessmentResult
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackgroundImage = Global.PHANTOMS.My.Resources.Resources.wallpaper_12
        Me.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.ClientSize = New System.Drawing.Size(858, 560)
        Me.Controls.Add(Me.lblRankName)
        Me.Controls.Add(Me.picMyRank)
        Me.Controls.Add(Me.lblUpdatedPoints)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.lblPointsChange)
        Me.Controls.Add(Me.lblScore)
        Me.Controls.Add(Me.Label3)
        Me.Name = "frmPUBGAssessmentResult"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "PUBG Assessment Result"
        CType(Me.picMyRank, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents lblRankName As Label
    Friend WithEvents picMyRank As PictureBox
    Friend WithEvents lblUpdatedPoints As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents lblPointsChange As Label
    Friend WithEvents lblScore As Label
    Friend WithEvents Label3 As Label
End Class
