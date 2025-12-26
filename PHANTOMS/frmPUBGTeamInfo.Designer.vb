<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmPUBGTeamInfo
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
        Me.lblTeamMinPoints = New System.Windows.Forms.Label()
        Me.lblTeamDesc = New System.Windows.Forms.Label()
        Me.lblTeamMembersNum = New System.Windows.Forms.Label()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.lstTeamMembers = New System.Windows.Forms.ListBox()
        Me.btnApplyToJoin = New System.Windows.Forms.Button()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.lblTeamID = New System.Windows.Forms.Label()
        Me.lblTeamType = New System.Windows.Forms.Label()
        Me.lblTeamName = New System.Windows.Forms.Label()
        Me.picTeamLogo = New System.Windows.Forms.PictureBox()
        Me.Panel8 = New System.Windows.Forms.Panel()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.GroupBox1.SuspendLayout()
        Me.Panel1.SuspendLayout()
        CType(Me.picTeamLogo, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'lblTeamMinPoints
        '
        Me.lblTeamMinPoints.BackColor = System.Drawing.Color.Transparent
        Me.lblTeamMinPoints.Cursor = System.Windows.Forms.Cursors.Arrow
        Me.lblTeamMinPoints.Font = New System.Drawing.Font("Segoe UI", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTeamMinPoints.ForeColor = System.Drawing.Color.Aquamarine
        Me.lblTeamMinPoints.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.lblTeamMinPoints.Location = New System.Drawing.Point(48, 538)
        Me.lblTeamMinPoints.Name = "lblTeamMinPoints"
        Me.lblTeamMinPoints.Size = New System.Drawing.Size(368, 35)
        Me.lblTeamMinPoints.TabIndex = 122
        Me.lblTeamMinPoints.Text = "Minimum Points Required To Join :"
        '
        'lblTeamDesc
        '
        Me.lblTeamDesc.BackColor = System.Drawing.Color.Black
        Me.lblTeamDesc.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.lblTeamDesc.Font = New System.Drawing.Font("Segoe UI Semibold", 7.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTeamDesc.ForeColor = System.Drawing.Color.Aquamarine
        Me.lblTeamDesc.Location = New System.Drawing.Point(320, 318)
        Me.lblTeamDesc.Name = "lblTeamDesc"
        Me.lblTeamDesc.Size = New System.Drawing.Size(285, 166)
        Me.lblTeamDesc.TabIndex = 121
        Me.lblTeamDesc.Text = "Description:" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10)
        '
        'lblTeamMembersNum
        '
        Me.lblTeamMembersNum.BackColor = System.Drawing.Color.Transparent
        Me.lblTeamMembersNum.Cursor = System.Windows.Forms.Cursors.Arrow
        Me.lblTeamMembersNum.Font = New System.Drawing.Font("Segoe UI", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTeamMembersNum.ForeColor = System.Drawing.Color.Aquamarine
        Me.lblTeamMembersNum.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.lblTeamMembersNum.Location = New System.Drawing.Point(48, 289)
        Me.lblTeamMembersNum.Name = "lblTeamMembersNum"
        Me.lblTeamMembersNum.Size = New System.Drawing.Size(194, 35)
        Me.lblTeamMembersNum.TabIndex = 119
        Me.lblTeamMembersNum.Text = "Team Members : N/A"
        '
        'GroupBox1
        '
        Me.GroupBox1.BackColor = System.Drawing.Color.Black
        Me.GroupBox1.Controls.Add(Me.lstTeamMembers)
        Me.GroupBox1.ForeColor = System.Drawing.Color.Aquamarine
        Me.GroupBox1.Location = New System.Drawing.Point(52, 318)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(232, 166)
        Me.GroupBox1.TabIndex = 120
        Me.GroupBox1.TabStop = False
        '
        'lstTeamMembers
        '
        Me.lstTeamMembers.BackColor = System.Drawing.Color.Black
        Me.lstTeamMembers.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.lstTeamMembers.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lstTeamMembers.ForeColor = System.Drawing.Color.Aquamarine
        Me.lstTeamMembers.FormattingEnabled = True
        Me.lstTeamMembers.ItemHeight = 20
        Me.lstTeamMembers.Location = New System.Drawing.Point(15, 20)
        Me.lstTeamMembers.Name = "lstTeamMembers"
        Me.lstTeamMembers.SelectionMode = System.Windows.Forms.SelectionMode.None
        Me.lstTeamMembers.Size = New System.Drawing.Size(216, 140)
        Me.lstTeamMembers.TabIndex = 110
        Me.lstTeamMembers.TabStop = False
        '
        'btnApplyToJoin
        '
        Me.btnApplyToJoin.BackColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(35, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.btnApplyToJoin.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom
        Me.btnApplyToJoin.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(CType(CType(200, Byte), Integer), CType(CType(200, Byte), Integer), CType(CType(200, Byte), Integer))
        Me.btnApplyToJoin.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(CType(CType(13, Byte), Integer), CType(CType(113, Byte), Integer), CType(CType(75, Byte), Integer))
        Me.btnApplyToJoin.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnApplyToJoin.Font = New System.Drawing.Font("Impact", 9.0!)
        Me.btnApplyToJoin.ForeColor = System.Drawing.Color.White
        Me.btnApplyToJoin.Location = New System.Drawing.Point(230, 621)
        Me.btnApplyToJoin.Name = "btnApplyToJoin"
        Me.btnApplyToJoin.Size = New System.Drawing.Size(161, 43)
        Me.btnApplyToJoin.TabIndex = 118
        Me.btnApplyToJoin.Text = "APPLY TO JOIN"
        Me.btnApplyToJoin.UseVisualStyleBackColor = False
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.Color.Black
        Me.Panel1.Controls.Add(Me.lblTeamID)
        Me.Panel1.Controls.Add(Me.lblTeamType)
        Me.Panel1.Controls.Add(Me.lblTeamName)
        Me.Panel1.Controls.Add(Me.picTeamLogo)
        Me.Panel1.Location = New System.Drawing.Point(37, 140)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(488, 116)
        Me.Panel1.TabIndex = 115
        '
        'lblTeamID
        '
        Me.lblTeamID.BackColor = System.Drawing.Color.Transparent
        Me.lblTeamID.Cursor = System.Windows.Forms.Cursors.Arrow
        Me.lblTeamID.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTeamID.ForeColor = System.Drawing.Color.Aquamarine
        Me.lblTeamID.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.lblTeamID.Location = New System.Drawing.Point(160, 0)
        Me.lblTeamID.Name = "lblTeamID"
        Me.lblTeamID.Size = New System.Drawing.Size(194, 27)
        Me.lblTeamID.TabIndex = 114
        Me.lblTeamID.Text = "ID :"
        '
        'lblTeamType
        '
        Me.lblTeamType.BackColor = System.Drawing.Color.Transparent
        Me.lblTeamType.Cursor = System.Windows.Forms.Cursors.Arrow
        Me.lblTeamType.Font = New System.Drawing.Font("Segoe UI Semibold", 10.2!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTeamType.ForeColor = System.Drawing.Color.Aquamarine
        Me.lblTeamType.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.lblTeamType.Location = New System.Drawing.Point(160, 70)
        Me.lblTeamType.Name = "lblTeamType"
        Me.lblTeamType.Size = New System.Drawing.Size(194, 35)
        Me.lblTeamType.TabIndex = 113
        Me.lblTeamType.Text = "Team Type"
        '
        'lblTeamName
        '
        Me.lblTeamName.BackColor = System.Drawing.Color.Transparent
        Me.lblTeamName.Font = New System.Drawing.Font("Impact", 22.2!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTeamName.ForeColor = System.Drawing.Color.FromArgb(CType(CType(107, Byte), Integer), CType(CType(203, Byte), Integer), CType(CType(180, Byte), Integer))
        Me.lblTeamName.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.lblTeamName.Location = New System.Drawing.Point(156, 26)
        Me.lblTeamName.Name = "lblTeamName"
        Me.lblTeamName.Size = New System.Drawing.Size(329, 79)
        Me.lblTeamName.TabIndex = 112
        Me.lblTeamName.Text = "TEAM NAME"
        '
        'picTeamLogo
        '
        Me.picTeamLogo.BackColor = System.Drawing.Color.Black
        Me.picTeamLogo.BackgroundImage = Global.PHANTOMS.My.Resources.Resources.DEFAULT_TEAM_LOGO
        Me.picTeamLogo.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.picTeamLogo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.picTeamLogo.Cursor = System.Windows.Forms.Cursors.Hand
        Me.picTeamLogo.Location = New System.Drawing.Point(30, 9)
        Me.picTeamLogo.Name = "picTeamLogo"
        Me.picTeamLogo.Size = New System.Drawing.Size(102, 96)
        Me.picTeamLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.picTeamLogo.TabIndex = 82
        Me.picTeamLogo.TabStop = False
        '
        'Panel8
        '
        Me.Panel8.BackColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(103, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.Panel8.Location = New System.Drawing.Point(37, 147)
        Me.Panel8.Name = "Panel8"
        Me.Panel8.Size = New System.Drawing.Size(491, 112)
        Me.Panel8.TabIndex = 116
        '
        'Label1
        '
        Me.Label1.BackColor = System.Drawing.Color.Transparent
        Me.Label1.Font = New System.Drawing.Font("Impact", 36.0!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(57, Byte), Integer), CType(CType(153, Byte), Integer), CType(CType(130, Byte), Integer))
        Me.Label1.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.Label1.Location = New System.Drawing.Point(165, 42)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(403, 76)
        Me.Label1.TabIndex = 114
        Me.Label1.Text = "TEAM INFO"
        '
        'Panel2
        '
        Me.Panel2.BackColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(103, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.Panel2.Location = New System.Drawing.Point(316, 314)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(292, 173)
        Me.Panel2.TabIndex = 117
        '
        'frmPUBGTeamInfo
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackgroundImage = Global.PHANTOMS.My.Resources.Resources.wallpaper_6
        Me.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.ClientSize = New System.Drawing.Size(645, 706)
        Me.Controls.Add(Me.lblTeamMinPoints)
        Me.Controls.Add(Me.lblTeamDesc)
        Me.Controls.Add(Me.lblTeamMembersNum)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.btnApplyToJoin)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.Panel8)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.Panel2)
        Me.Name = "frmPUBGTeamInfo"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "frmPUBGTeamInfo"
        Me.GroupBox1.ResumeLayout(False)
        Me.Panel1.ResumeLayout(False)
        CType(Me.picTeamLogo, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents lblTeamMinPoints As Label
    Friend WithEvents lblTeamDesc As Label
    Friend WithEvents lblTeamMembersNum As Label
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents lstTeamMembers As ListBox
    Friend WithEvents btnApplyToJoin As Button
    Friend WithEvents Panel1 As Panel
    Friend WithEvents lblTeamID As Label
    Friend WithEvents lblTeamType As Label
    Friend WithEvents lblTeamName As Label
    Friend WithEvents picTeamLogo As PictureBox
    Friend WithEvents Panel8 As Panel
    Friend WithEvents Label1 As Label
    Friend WithEvents Panel2 As Panel
End Class
