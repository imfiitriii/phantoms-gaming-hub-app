<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmProfile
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
        Me.lblMLPoints = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.lblGender = New System.Windows.Forms.Label()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.lblAge = New System.Windows.Forms.Label()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.btnEdit = New System.Windows.Forms.Button()
        Me.lblUserID = New System.Windows.Forms.Label()
        Me.lblFullName = New System.Windows.Forms.Label()
        Me.lblUsername = New System.Windows.Forms.Label()
        Me.picPicture = New System.Windows.Forms.PictureBox()
        Me.Panel8 = New System.Windows.Forms.Panel()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.lblEmail = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.lblPhoneNumber = New System.Windows.Forms.Label()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.lblPUBGPoints = New System.Windows.Forms.Label()
        Me.picMlRankLogo = New System.Windows.Forms.PictureBox()
        Me.picPubgRankLogo = New System.Windows.Forms.PictureBox()
        Me.lblRankNameML = New System.Windows.Forms.Label()
        Me.lblRankNamePubg = New System.Windows.Forms.Label()
        Me.btnRefresh = New System.Windows.Forms.Button()
        Me.Panel1.SuspendLayout()
        CType(Me.picPicture, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.picMlRankLogo, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.picPubgRankLogo, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'lblMLPoints
        '
        Me.lblMLPoints.BackColor = System.Drawing.Color.Transparent
        Me.lblMLPoints.Font = New System.Drawing.Font("Impact", 22.2!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblMLPoints.ForeColor = System.Drawing.Color.FromArgb(CType(CType(107, Byte), Integer), CType(CType(203, Byte), Integer), CType(CType(180, Byte), Integer))
        Me.lblMLPoints.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.lblMLPoints.Location = New System.Drawing.Point(158, 487)
        Me.lblMLPoints.Name = "lblMLPoints"
        Me.lblMLPoints.Size = New System.Drawing.Size(123, 64)
        Me.lblMLPoints.TabIndex = 137
        Me.lblMLPoints.Text = "N/A"
        Me.lblMLPoints.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.BackColor = System.Drawing.Color.Transparent
        Me.Label2.Font = New System.Drawing.Font("Segoe UI Semibold", 9.2!, System.Drawing.FontStyle.Bold)
        Me.Label2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(107, Byte), Integer), CType(CType(203, Byte), Integer), CType(CType(180, Byte), Integer))
        Me.Label2.ImageAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.Label2.Location = New System.Drawing.Point(57, 365)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(74, 21)
        Me.Label2.TabIndex = 149
        Me.Label2.Text = "POINTS :"
        Me.Label2.TextAlign = System.Drawing.ContentAlignment.TopCenter
        '
        'lblGender
        '
        Me.lblGender.AutoSize = True
        Me.lblGender.BackColor = System.Drawing.Color.Transparent
        Me.lblGender.Font = New System.Drawing.Font("Segoe UI Semibold", 9.2!, System.Drawing.FontStyle.Bold)
        Me.lblGender.ForeColor = System.Drawing.Color.FromArgb(CType(CType(107, Byte), Integer), CType(CType(203, Byte), Integer), CType(CType(180, Byte), Integer))
        Me.lblGender.ImageAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.lblGender.Location = New System.Drawing.Point(191, 307)
        Me.lblGender.Name = "lblGender"
        Me.lblGender.Size = New System.Drawing.Size(40, 21)
        Me.lblGender.TabIndex = 148
        Me.lblGender.Text = "N/A"
        Me.lblGender.TextAlign = System.Drawing.ContentAlignment.TopCenter
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.BackColor = System.Drawing.Color.Transparent
        Me.Label9.Font = New System.Drawing.Font("Segoe UI Semibold", 9.2!, System.Drawing.FontStyle.Bold)
        Me.Label9.ForeColor = System.Drawing.Color.FromArgb(CType(CType(107, Byte), Integer), CType(CType(203, Byte), Integer), CType(CType(180, Byte), Integer))
        Me.Label9.ImageAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.Label9.Location = New System.Drawing.Point(57, 307)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(72, 21)
        Me.Label9.TabIndex = 147
        Me.Label9.Text = "Gender :"
        Me.Label9.TextAlign = System.Drawing.ContentAlignment.TopCenter
        '
        'lblAge
        '
        Me.lblAge.AutoSize = True
        Me.lblAge.BackColor = System.Drawing.Color.Transparent
        Me.lblAge.Font = New System.Drawing.Font("Segoe UI Semibold", 9.2!, System.Drawing.FontStyle.Bold)
        Me.lblAge.ForeColor = System.Drawing.Color.FromArgb(CType(CType(107, Byte), Integer), CType(CType(203, Byte), Integer), CType(CType(180, Byte), Integer))
        Me.lblAge.ImageAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.lblAge.Location = New System.Drawing.Point(191, 277)
        Me.lblAge.Name = "lblAge"
        Me.lblAge.Size = New System.Drawing.Size(40, 21)
        Me.lblAge.TabIndex = 144
        Me.lblAge.Text = "N/A"
        Me.lblAge.TextAlign = System.Drawing.ContentAlignment.TopCenter
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.BackColor = System.Drawing.Color.Transparent
        Me.Label6.Font = New System.Drawing.Font("Segoe UI Semibold", 9.2!, System.Drawing.FontStyle.Bold)
        Me.Label6.ForeColor = System.Drawing.Color.FromArgb(CType(CType(107, Byte), Integer), CType(CType(203, Byte), Integer), CType(CType(180, Byte), Integer))
        Me.Label6.ImageAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.Label6.Location = New System.Drawing.Point(57, 277)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(48, 21)
        Me.Label6.TabIndex = 143
        Me.Label6.Text = "Age :"
        Me.Label6.TextAlign = System.Drawing.ContentAlignment.TopCenter
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.Color.Black
        Me.Panel1.Controls.Add(Me.btnEdit)
        Me.Panel1.Controls.Add(Me.lblUserID)
        Me.Panel1.Controls.Add(Me.lblFullName)
        Me.Panel1.Controls.Add(Me.lblUsername)
        Me.Panel1.Controls.Add(Me.picPicture)
        Me.Panel1.Location = New System.Drawing.Point(2, 122)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(568, 116)
        Me.Panel1.TabIndex = 136
        '
        'btnEdit
        '
        Me.btnEdit.BackColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(35, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.btnEdit.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom
        Me.btnEdit.FlatAppearance.BorderColor = System.Drawing.Color.White
        Me.btnEdit.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(CType(CType(13, Byte), Integer), CType(CType(113, Byte), Integer), CType(CType(75, Byte), Integer))
        Me.btnEdit.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnEdit.Font = New System.Drawing.Font("Impact", 9.0!)
        Me.btnEdit.ForeColor = System.Drawing.Color.White
        Me.btnEdit.Location = New System.Drawing.Point(450, 38)
        Me.btnEdit.Name = "btnEdit"
        Me.btnEdit.Size = New System.Drawing.Size(83, 43)
        Me.btnEdit.TabIndex = 184
        Me.btnEdit.Text = "EDIT"
        Me.btnEdit.UseVisualStyleBackColor = False
        '
        'lblUserID
        '
        Me.lblUserID.BackColor = System.Drawing.Color.Transparent
        Me.lblUserID.Cursor = System.Windows.Forms.Cursors.Arrow
        Me.lblUserID.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblUserID.ForeColor = System.Drawing.Color.Aquamarine
        Me.lblUserID.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.lblUserID.Location = New System.Drawing.Point(160, 0)
        Me.lblUserID.Name = "lblUserID"
        Me.lblUserID.Size = New System.Drawing.Size(194, 27)
        Me.lblUserID.TabIndex = 114
        Me.lblUserID.Text = "ID :"
        '
        'lblFullName
        '
        Me.lblFullName.BackColor = System.Drawing.Color.Transparent
        Me.lblFullName.Cursor = System.Windows.Forms.Cursors.Arrow
        Me.lblFullName.Font = New System.Drawing.Font("Segoe UI Semibold", 10.2!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblFullName.ForeColor = System.Drawing.Color.Aquamarine
        Me.lblFullName.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.lblFullName.Location = New System.Drawing.Point(160, 76)
        Me.lblFullName.Name = "lblFullName"
        Me.lblFullName.Size = New System.Drawing.Size(325, 35)
        Me.lblFullName.TabIndex = 113
        Me.lblFullName.Text = "FULL NAME"
        '
        'lblUsername
        '
        Me.lblUsername.BackColor = System.Drawing.Color.Transparent
        Me.lblUsername.Font = New System.Drawing.Font("Impact", 22.2!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblUsername.ForeColor = System.Drawing.Color.FromArgb(CType(CType(107, Byte), Integer), CType(CType(203, Byte), Integer), CType(CType(180, Byte), Integer))
        Me.lblUsername.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.lblUsername.Location = New System.Drawing.Point(156, 26)
        Me.lblUsername.Name = "lblUsername"
        Me.lblUsername.Size = New System.Drawing.Size(329, 79)
        Me.lblUsername.TabIndex = 112
        Me.lblUsername.Text = "USERNAME"
        '
        'picPicture
        '
        Me.picPicture.BackColor = System.Drawing.Color.Black
        Me.picPicture.BackgroundImage = Global.PHANTOMS.My.Resources.Resources.Untitled_design__1___1__removebg_preview
        Me.picPicture.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.picPicture.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.picPicture.Cursor = System.Windows.Forms.Cursors.Hand
        Me.picPicture.Location = New System.Drawing.Point(30, 9)
        Me.picPicture.Name = "picPicture"
        Me.picPicture.Size = New System.Drawing.Size(102, 96)
        Me.picPicture.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.picPicture.TabIndex = 82
        Me.picPicture.TabStop = False
        '
        'Panel8
        '
        Me.Panel8.BackColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(103, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.Panel8.Location = New System.Drawing.Point(2, 129)
        Me.Panel8.Name = "Panel8"
        Me.Panel8.Size = New System.Drawing.Size(571, 112)
        Me.Panel8.TabIndex = 138
        '
        'Label1
        '
        Me.Label1.BackColor = System.Drawing.Color.Transparent
        Me.Label1.Font = New System.Drawing.Font("Impact", 36.0!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(107, Byte), Integer), CType(CType(203, Byte), Integer), CType(CType(180, Byte), Integer))
        Me.Label1.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.Label1.Location = New System.Drawing.Point(218, 33)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(244, 76)
        Me.Label1.TabIndex = 135
        Me.Label1.Text = "PROFILE"
        '
        'lblEmail
        '
        Me.lblEmail.AutoSize = True
        Me.lblEmail.BackColor = System.Drawing.Color.Transparent
        Me.lblEmail.Font = New System.Drawing.Font("Segoe UI Semibold", 9.2!, System.Drawing.FontStyle.Bold)
        Me.lblEmail.ForeColor = System.Drawing.Color.FromArgb(CType(CType(107, Byte), Integer), CType(CType(203, Byte), Integer), CType(CType(180, Byte), Integer))
        Me.lblEmail.ImageAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.lblEmail.Location = New System.Drawing.Point(468, 307)
        Me.lblEmail.Name = "lblEmail"
        Me.lblEmail.Size = New System.Drawing.Size(40, 21)
        Me.lblEmail.TabIndex = 153
        Me.lblEmail.Text = "N/A"
        Me.lblEmail.TextAlign = System.Drawing.ContentAlignment.TopCenter
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.BackColor = System.Drawing.Color.Transparent
        Me.Label4.Font = New System.Drawing.Font("Segoe UI Semibold", 9.2!, System.Drawing.FontStyle.Bold)
        Me.Label4.ForeColor = System.Drawing.Color.FromArgb(CType(CType(107, Byte), Integer), CType(CType(203, Byte), Integer), CType(CType(180, Byte), Integer))
        Me.Label4.ImageAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.Label4.Location = New System.Drawing.Point(334, 307)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(56, 21)
        Me.Label4.TabIndex = 152
        Me.Label4.Text = "Email :"
        Me.Label4.TextAlign = System.Drawing.ContentAlignment.TopCenter
        '
        'lblPhoneNumber
        '
        Me.lblPhoneNumber.AutoSize = True
        Me.lblPhoneNumber.BackColor = System.Drawing.Color.Transparent
        Me.lblPhoneNumber.Font = New System.Drawing.Font("Segoe UI Semibold", 9.2!, System.Drawing.FontStyle.Bold)
        Me.lblPhoneNumber.ForeColor = System.Drawing.Color.FromArgb(CType(CType(107, Byte), Integer), CType(CType(203, Byte), Integer), CType(CType(180, Byte), Integer))
        Me.lblPhoneNumber.ImageAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.lblPhoneNumber.Location = New System.Drawing.Point(468, 277)
        Me.lblPhoneNumber.Name = "lblPhoneNumber"
        Me.lblPhoneNumber.Size = New System.Drawing.Size(40, 21)
        Me.lblPhoneNumber.TabIndex = 151
        Me.lblPhoneNumber.Text = "N/A"
        Me.lblPhoneNumber.TextAlign = System.Drawing.ContentAlignment.TopCenter
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.BackColor = System.Drawing.Color.Transparent
        Me.Label7.Font = New System.Drawing.Font("Segoe UI Semibold", 9.2!, System.Drawing.FontStyle.Bold)
        Me.Label7.ForeColor = System.Drawing.Color.FromArgb(CType(CType(107, Byte), Integer), CType(CType(203, Byte), Integer), CType(CType(180, Byte), Integer))
        Me.Label7.ImageAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.Label7.Location = New System.Drawing.Point(334, 277)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(128, 21)
        Me.Label7.TabIndex = 150
        Me.Label7.Text = "Phone Number :"
        Me.Label7.TextAlign = System.Drawing.ContentAlignment.TopCenter
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.BackColor = System.Drawing.Color.Transparent
        Me.Label3.Font = New System.Drawing.Font("Segoe UI Semibold", 9.2!, System.Drawing.FontStyle.Bold)
        Me.Label3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(107, Byte), Integer), CType(CType(203, Byte), Integer), CType(CType(180, Byte), Integer))
        Me.Label3.ImageAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.Label3.Location = New System.Drawing.Point(156, 551)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(139, 21)
        Me.Label3.TabIndex = 154
        Me.Label3.Text = "MOBILE LEGENDS"
        Me.Label3.TextAlign = System.Drawing.ContentAlignment.TopCenter
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.BackColor = System.Drawing.Color.Transparent
        Me.Label5.Font = New System.Drawing.Font("Segoe UI Semibold", 9.2!, System.Drawing.FontStyle.Bold)
        Me.Label5.ForeColor = System.Drawing.Color.FromArgb(CType(CType(107, Byte), Integer), CType(CType(203, Byte), Integer), CType(CType(180, Byte), Integer))
        Me.Label5.ImageAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.Label5.Location = New System.Drawing.Point(364, 551)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(113, 21)
        Me.Label5.TabIndex = 156
        Me.Label5.Text = "PUBG MOBILE"
        Me.Label5.TextAlign = System.Drawing.ContentAlignment.TopCenter
        '
        'lblPUBGPoints
        '
        Me.lblPUBGPoints.BackColor = System.Drawing.Color.Transparent
        Me.lblPUBGPoints.Font = New System.Drawing.Font("Impact", 22.2!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblPUBGPoints.ForeColor = System.Drawing.Color.FromArgb(CType(CType(107, Byte), Integer), CType(CType(203, Byte), Integer), CType(CType(180, Byte), Integer))
        Me.lblPUBGPoints.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.lblPUBGPoints.Location = New System.Drawing.Point(360, 487)
        Me.lblPUBGPoints.Name = "lblPUBGPoints"
        Me.lblPUBGPoints.Size = New System.Drawing.Size(123, 64)
        Me.lblPUBGPoints.TabIndex = 155
        Me.lblPUBGPoints.Text = "N/A"
        Me.lblPUBGPoints.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'picMlRankLogo
        '
        Me.picMlRankLogo.BackColor = System.Drawing.Color.Transparent
        Me.picMlRankLogo.Location = New System.Drawing.Point(166, 356)
        Me.picMlRankLogo.Name = "picMlRankLogo"
        Me.picMlRankLogo.Size = New System.Drawing.Size(119, 119)
        Me.picMlRankLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.picMlRankLogo.TabIndex = 157
        Me.picMlRankLogo.TabStop = False
        '
        'picPubgRankLogo
        '
        Me.picPubgRankLogo.BackColor = System.Drawing.Color.Transparent
        Me.picPubgRankLogo.Location = New System.Drawing.Point(368, 356)
        Me.picPubgRankLogo.Name = "picPubgRankLogo"
        Me.picPubgRankLogo.Size = New System.Drawing.Size(119, 119)
        Me.picPubgRankLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.picPubgRankLogo.TabIndex = 158
        Me.picPubgRankLogo.TabStop = False
        '
        'lblRankNameML
        '
        Me.lblRankNameML.BackColor = System.Drawing.Color.Transparent
        Me.lblRankNameML.Font = New System.Drawing.Font("Segoe UI Semibold", 9.2!, System.Drawing.FontStyle.Bold)
        Me.lblRankNameML.ForeColor = System.Drawing.Color.FromArgb(CType(CType(107, Byte), Integer), CType(CType(203, Byte), Integer), CType(CType(180, Byte), Integer))
        Me.lblRankNameML.ImageAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.lblRankNameML.Location = New System.Drawing.Point(176, 459)
        Me.lblRankNameML.Name = "lblRankNameML"
        Me.lblRankNameML.Size = New System.Drawing.Size(100, 21)
        Me.lblRankNameML.TabIndex = 159
        Me.lblRankNameML.Text = "N/A"
        Me.lblRankNameML.TextAlign = System.Drawing.ContentAlignment.TopCenter
        '
        'lblRankNamePubg
        '
        Me.lblRankNamePubg.BackColor = System.Drawing.Color.Transparent
        Me.lblRankNamePubg.Font = New System.Drawing.Font("Segoe UI Semibold", 9.2!, System.Drawing.FontStyle.Bold)
        Me.lblRankNamePubg.ForeColor = System.Drawing.Color.FromArgb(CType(CType(107, Byte), Integer), CType(CType(203, Byte), Integer), CType(CType(180, Byte), Integer))
        Me.lblRankNamePubg.ImageAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.lblRankNamePubg.Location = New System.Drawing.Point(377, 459)
        Me.lblRankNamePubg.Name = "lblRankNamePubg"
        Me.lblRankNamePubg.Size = New System.Drawing.Size(97, 21)
        Me.lblRankNamePubg.TabIndex = 160
        Me.lblRankNamePubg.Text = "N/A"
        Me.lblRankNamePubg.TextAlign = System.Drawing.ContentAlignment.TopCenter
        '
        'btnRefresh
        '
        Me.btnRefresh.BackColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(35, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.btnRefresh.BackgroundImage = Global.PHANTOMS.My.Resources.Resources.refresh_icon
        Me.btnRefresh.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnRefresh.FlatAppearance.BorderColor = System.Drawing.Color.White
        Me.btnRefresh.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(CType(CType(13, Byte), Integer), CType(CType(113, Byte), Integer), CType(CType(75, Byte), Integer))
        Me.btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnRefresh.Font = New System.Drawing.Font("Impact", 9.0!)
        Me.btnRefresh.ForeColor = System.Drawing.Color.White
        Me.btnRefresh.Location = New System.Drawing.Point(571, 265)
        Me.btnRefresh.Name = "btnRefresh"
        Me.btnRefresh.Size = New System.Drawing.Size(36, 33)
        Me.btnRefresh.TabIndex = 185
        Me.btnRefresh.UseVisualStyleBackColor = False
        '
        'frmProfile
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackgroundImage = Global.PHANTOMS.My.Resources.Resources.wallpaper_3
        Me.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.ClientSize = New System.Drawing.Size(655, 602)
        Me.Controls.Add(Me.btnRefresh)
        Me.Controls.Add(Me.lblRankNamePubg)
        Me.Controls.Add(Me.lblRankNameML)
        Me.Controls.Add(Me.picPubgRankLogo)
        Me.Controls.Add(Me.picMlRankLogo)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.lblPUBGPoints)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.lblEmail)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.lblPhoneNumber)
        Me.Controls.Add(Me.Label7)
        Me.Controls.Add(Me.lblMLPoints)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.lblGender)
        Me.Controls.Add(Me.Label9)
        Me.Controls.Add(Me.lblAge)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.Panel8)
        Me.Controls.Add(Me.Label1)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Name = "frmProfile"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.Manual
        Me.Text = "Profile"
        Me.Panel1.ResumeLayout(False)
        CType(Me.picPicture, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.picMlRankLogo, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.picPubgRankLogo, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents lblMLPoints As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents lblGender As Label
    Friend WithEvents Label9 As Label
    Friend WithEvents lblAge As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents Panel1 As Panel
    Friend WithEvents lblUserID As Label
    Friend WithEvents lblFullName As Label
    Friend WithEvents lblUsername As Label
    Friend WithEvents picPicture As PictureBox
    Friend WithEvents Panel8 As Panel
    Friend WithEvents Label1 As Label
    Friend WithEvents lblEmail As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents lblPhoneNumber As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents lblPUBGPoints As Label
    Friend WithEvents btnEdit As Button
    Friend WithEvents picMlRankLogo As PictureBox
    Friend WithEvents picPubgRankLogo As PictureBox
    Friend WithEvents lblRankNameML As Label
    Friend WithEvents lblRankNamePubg As Label
    Friend WithEvents btnRefresh As Button
End Class
