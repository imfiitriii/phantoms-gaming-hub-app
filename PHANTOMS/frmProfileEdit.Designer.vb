<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmProfileEdit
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
        Me.btnSave = New System.Windows.Forms.Button()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.picProfilePicture = New System.Windows.Forms.PictureBox()
        Me.txtUsername = New System.Windows.Forms.TextBox()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.Panel8 = New System.Windows.Forms.Panel()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.txtEmail = New System.Windows.Forms.TextBox()
        Me.Panel3 = New System.Windows.Forms.Panel()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label15 = New System.Windows.Forms.Label()
        Me.Panel7 = New System.Windows.Forms.Panel()
        Me.txtPhoneNumber = New System.Windows.Forms.TextBox()
        Me.TextBox1 = New System.Windows.Forms.TextBox()
        Me.Label16 = New System.Windows.Forms.Label()
        Me.cmbRegion = New System.Windows.Forms.ComboBox()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.lblFullName = New System.Windows.Forms.Label()
        Me.opfSelectPicture = New System.Windows.Forms.OpenFileDialog()
        Me.Panel1.SuspendLayout()
        CType(Me.picProfilePicture, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel7.SuspendLayout()
        Me.SuspendLayout()
        '
        'btnSave
        '
        Me.btnSave.BackColor = System.Drawing.Color.FromArgb(CType(CType(2, Byte), Integer), CType(CType(43, Byte), Integer), CType(CType(31, Byte), Integer))
        Me.btnSave.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom
        Me.btnSave.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(CType(CType(200, Byte), Integer), CType(CType(200, Byte), Integer), CType(CType(200, Byte), Integer))
        Me.btnSave.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(CType(CType(23, Byte), Integer), CType(CType(136, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnSave.Font = New System.Drawing.Font("Impact", 10.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSave.ForeColor = System.Drawing.Color.FromArgb(CType(CType(200, Byte), Integer), CType(CType(200, Byte), Integer), CType(CType(200, Byte), Integer))
        Me.btnSave.Location = New System.Drawing.Point(283, 541)
        Me.btnSave.Name = "btnSave"
        Me.btnSave.Size = New System.Drawing.Size(123, 38)
        Me.btnSave.TabIndex = 127
        Me.btnSave.Text = "SAVE"
        Me.btnSave.UseVisualStyleBackColor = False
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.Color.Black
        Me.Panel1.Controls.Add(Me.picProfilePicture)
        Me.Panel1.Controls.Add(Me.txtUsername)
        Me.Panel1.Controls.Add(Me.Label10)
        Me.Panel1.Location = New System.Drawing.Point(46, 136)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(488, 116)
        Me.Panel1.TabIndex = 124
        '
        'picProfilePicture
        '
        Me.picProfilePicture.BackColor = System.Drawing.Color.Black
        Me.picProfilePicture.BackgroundImage = Global.PHANTOMS.My.Resources.Resources.Add_A_Profile_picture
        Me.picProfilePicture.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.picProfilePicture.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.picProfilePicture.Cursor = System.Windows.Forms.Cursors.Hand
        Me.picProfilePicture.Location = New System.Drawing.Point(30, 9)
        Me.picProfilePicture.Name = "picProfilePicture"
        Me.picProfilePicture.Size = New System.Drawing.Size(102, 96)
        Me.picProfilePicture.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.picProfilePicture.TabIndex = 82
        Me.picProfilePicture.TabStop = False
        '
        'txtUsername
        '
        Me.txtUsername.BackColor = System.Drawing.Color.Black
        Me.txtUsername.Font = New System.Drawing.Font("Segoe UI Semibold", 12.2!, System.Drawing.FontStyle.Bold)
        Me.txtUsername.ForeColor = System.Drawing.Color.Aquamarine
        Me.txtUsername.Location = New System.Drawing.Point(162, 59)
        Me.txtUsername.MaxLength = 20
        Me.txtUsername.Name = "txtUsername"
        Me.txtUsername.Size = New System.Drawing.Size(255, 35)
        Me.txtUsername.TabIndex = 28
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.BackColor = System.Drawing.Color.Transparent
        Me.Label10.Font = New System.Drawing.Font("Impact", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label10.ForeColor = System.Drawing.Color.FromArgb(CType(CType(107, Byte), Integer), CType(CType(203, Byte), Integer), CType(CType(180, Byte), Integer))
        Me.Label10.ImageAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.Label10.Location = New System.Drawing.Point(160, 21)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(102, 25)
        Me.Label10.TabIndex = 27
        Me.Label10.Text = "Username :"
        Me.Label10.TextAlign = System.Drawing.ContentAlignment.TopCenter
        '
        'Panel8
        '
        Me.Panel8.BackColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(103, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.Panel8.Location = New System.Drawing.Point(46, 143)
        Me.Panel8.Name = "Panel8"
        Me.Panel8.Size = New System.Drawing.Size(491, 112)
        Me.Panel8.TabIndex = 125
        '
        'Label4
        '
        Me.Label4.BackColor = System.Drawing.Color.Transparent
        Me.Label4.Font = New System.Drawing.Font("Impact", 36.0!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.ForeColor = System.Drawing.Color.FromArgb(CType(CType(57, Byte), Integer), CType(CType(153, Byte), Integer), CType(CType(130, Byte), Integer))
        Me.Label4.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.Label4.Location = New System.Drawing.Point(207, 23)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(351, 76)
        Me.Label4.TabIndex = 128
        Me.Label4.Text = "EDIT PROFILE"
        '
        'txtEmail
        '
        Me.txtEmail.BackColor = System.Drawing.Color.Black
        Me.txtEmail.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtEmail.Font = New System.Drawing.Font("Segoe UI", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtEmail.ForeColor = System.Drawing.Color.FromArgb(CType(CType(154, Byte), Integer), CType(CType(248, Byte), Integer), CType(CType(220, Byte), Integer))
        Me.txtEmail.Location = New System.Drawing.Point(46, 370)
        Me.txtEmail.Name = "txtEmail"
        Me.txtEmail.Size = New System.Drawing.Size(440, 30)
        Me.txtEmail.TabIndex = 130
        '
        'Panel3
        '
        Me.Panel3.BackColor = System.Drawing.Color.FromArgb(CType(CType(116, Byte), Integer), CType(CType(248, Byte), Integer), CType(CType(199, Byte), Integer))
        Me.Panel3.Location = New System.Drawing.Point(43, 368)
        Me.Panel3.Name = "Panel3"
        Me.Panel3.Size = New System.Drawing.Size(447, 34)
        Me.Panel3.TabIndex = 131
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.BackColor = System.Drawing.Color.Transparent
        Me.Label3.Font = New System.Drawing.Font("Segoe UI Semibold", 8.2!, System.Drawing.FontStyle.Bold)
        Me.Label3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(172, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.Label3.ImageAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.Label3.Location = New System.Drawing.Point(42, 338)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(50, 19)
        Me.Label3.TabIndex = 129
        Me.Label3.Text = "Email :"
        Me.Label3.TextAlign = System.Drawing.ContentAlignment.TopCenter
        '
        'Label15
        '
        Me.Label15.AutoSize = True
        Me.Label15.BackColor = System.Drawing.Color.Transparent
        Me.Label15.Font = New System.Drawing.Font("Segoe UI Semibold", 8.2!, System.Drawing.FontStyle.Bold)
        Me.Label15.ForeColor = System.Drawing.Color.FromArgb(CType(CType(172, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.Label15.ImageAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.Label15.Location = New System.Drawing.Point(41, 430)
        Me.Label15.Name = "Label15"
        Me.Label15.Size = New System.Drawing.Size(250, 19)
        Me.Label15.TabIndex = 133
        Me.Label15.Text = "Phone Number (e.g : +601234566789)"
        Me.Label15.TextAlign = System.Drawing.ContentAlignment.TopCenter
        '
        'Panel7
        '
        Me.Panel7.BackColor = System.Drawing.Color.FromArgb(CType(CType(116, Byte), Integer), CType(CType(248, Byte), Integer), CType(CType(199, Byte), Integer))
        Me.Panel7.Controls.Add(Me.txtPhoneNumber)
        Me.Panel7.Controls.Add(Me.TextBox1)
        Me.Panel7.Location = New System.Drawing.Point(43, 462)
        Me.Panel7.Name = "Panel7"
        Me.Panel7.Size = New System.Drawing.Size(248, 34)
        Me.Panel7.TabIndex = 132
        '
        'txtPhoneNumber
        '
        Me.txtPhoneNumber.BackColor = System.Drawing.Color.Black
        Me.txtPhoneNumber.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtPhoneNumber.Font = New System.Drawing.Font("Segoe UI", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtPhoneNumber.ForeColor = System.Drawing.Color.FromArgb(CType(CType(154, Byte), Integer), CType(CType(248, Byte), Integer), CType(CType(220, Byte), Integer))
        Me.txtPhoneNumber.Location = New System.Drawing.Point(42, 2)
        Me.txtPhoneNumber.MaxLength = 10
        Me.txtPhoneNumber.Name = "txtPhoneNumber"
        Me.txtPhoneNumber.Size = New System.Drawing.Size(203, 30)
        Me.txtPhoneNumber.TabIndex = 56
        '
        'TextBox1
        '
        Me.TextBox1.BackColor = System.Drawing.Color.Black
        Me.TextBox1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.TextBox1.Font = New System.Drawing.Font("Segoe UI", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TextBox1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(154, Byte), Integer), CType(CType(248, Byte), Integer), CType(CType(220, Byte), Integer))
        Me.TextBox1.Location = New System.Drawing.Point(3, 2)
        Me.TextBox1.Name = "TextBox1"
        Me.TextBox1.ReadOnly = True
        Me.TextBox1.Size = New System.Drawing.Size(36, 30)
        Me.TextBox1.TabIndex = 56
        Me.TextBox1.Text = "+60"
        '
        'Label16
        '
        Me.Label16.AutoSize = True
        Me.Label16.BackColor = System.Drawing.Color.Transparent
        Me.Label16.Font = New System.Drawing.Font("Segoe UI Semibold", 8.2!, System.Drawing.FontStyle.Bold)
        Me.Label16.ForeColor = System.Drawing.Color.FromArgb(CType(CType(172, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.Label16.ImageAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.Label16.Location = New System.Drawing.Point(393, 440)
        Me.Label16.Name = "Label16"
        Me.Label16.Size = New System.Drawing.Size(141, 19)
        Me.Label16.TabIndex = 135
        Me.Label16.Text = "Region (In Malaysia):"
        Me.Label16.TextAlign = System.Drawing.ContentAlignment.TopCenter
        '
        'cmbRegion
        '
        Me.cmbRegion.BackColor = System.Drawing.Color.Black
        Me.cmbRegion.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbRegion.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.cmbRegion.Font = New System.Drawing.Font("Segoe UI Semibold", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmbRegion.ForeColor = System.Drawing.Color.Aquamarine
        Me.cmbRegion.FormattingEnabled = True
        Me.cmbRegion.Items.AddRange(New Object() {"Perlis", "Kedah", "Kelantan", "Terengganu", "Pahang", "Perak", "Selangor", "W.P Kuala Lumpur", "Negeri Sembilan", "Malacca", "Johor", "Sarawak", "Sabah", "W.P Labuan"})
        Me.cmbRegion.Location = New System.Drawing.Point(400, 470)
        Me.cmbRegion.Name = "cmbRegion"
        Me.cmbRegion.Size = New System.Drawing.Size(218, 31)
        Me.cmbRegion.TabIndex = 134
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.BackColor = System.Drawing.Color.Transparent
        Me.Label6.Font = New System.Drawing.Font("Segoe UI Semibold", 9.2!, System.Drawing.FontStyle.Bold)
        Me.Label6.ForeColor = System.Drawing.Color.FromArgb(CType(CType(107, Byte), Integer), CType(CType(203, Byte), Integer), CType(CType(180, Byte), Integer))
        Me.Label6.ImageAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.Label6.Location = New System.Drawing.Point(44, 290)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(103, 21)
        Me.Label6.TabIndex = 144
        Me.Label6.Text = "FULL NAME :"
        Me.Label6.TextAlign = System.Drawing.ContentAlignment.TopCenter
        '
        'lblFullName
        '
        Me.lblFullName.BackColor = System.Drawing.Color.Transparent
        Me.lblFullName.Cursor = System.Windows.Forms.Cursors.Arrow
        Me.lblFullName.Font = New System.Drawing.Font("Segoe UI Semibold", 10.2!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblFullName.ForeColor = System.Drawing.Color.Aquamarine
        Me.lblFullName.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.lblFullName.Location = New System.Drawing.Point(153, 290)
        Me.lblFullName.Name = "lblFullName"
        Me.lblFullName.Size = New System.Drawing.Size(325, 35)
        Me.lblFullName.TabIndex = 145
        Me.lblFullName.Text = "FULL NAME"
        '
        'opfSelectPicture
        '
        Me.opfSelectPicture.Filter = """Image Files (*.jpg;*.jpeg;*.png)|*.jpg;*.jpeg;*.png"""
        '
        'frmProfileEdit
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackgroundImage = Global.PHANTOMS.My.Resources.Resources.wallpaper_3
        Me.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.ClientSize = New System.Drawing.Size(739, 644)
        Me.Controls.Add(Me.lblFullName)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.Label16)
        Me.Controls.Add(Me.cmbRegion)
        Me.Controls.Add(Me.Label15)
        Me.Controls.Add(Me.Panel7)
        Me.Controls.Add(Me.txtEmail)
        Me.Controls.Add(Me.Panel3)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.btnSave)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.Panel8)
        Me.Name = "frmProfileEdit"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Edit Profile"
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        CType(Me.picProfilePicture, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel7.ResumeLayout(False)
        Me.Panel7.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents btnSave As Button
    Friend WithEvents Panel1 As Panel
    Friend WithEvents picProfilePicture As PictureBox
    Friend WithEvents txtUsername As TextBox
    Friend WithEvents Label10 As Label
    Friend WithEvents Panel8 As Panel
    Friend WithEvents Label4 As Label
    Friend WithEvents txtEmail As TextBox
    Friend WithEvents Panel3 As Panel
    Friend WithEvents Label3 As Label
    Friend WithEvents Label15 As Label
    Friend WithEvents Panel7 As Panel
    Friend WithEvents txtPhoneNumber As TextBox
    Friend WithEvents TextBox1 As TextBox
    Friend WithEvents Label16 As Label
    Friend WithEvents cmbRegion As ComboBox
    Friend WithEvents Label6 As Label
    Friend WithEvents lblFullName As Label
    Friend WithEvents opfSelectPicture As OpenFileDialog
End Class
