<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmRegister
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
        Me.Label5 = New System.Windows.Forms.Label()
        Me.btnRegister = New System.Windows.Forms.Button()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.Label11 = New System.Windows.Forms.Label()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.btnMale = New System.Windows.Forms.Button()
        Me.btnFemale = New System.Windows.Forms.Button()
        Me.Label12 = New System.Windows.Forms.Label()
        Me.dtpDOB = New System.Windows.Forms.DateTimePicker()
        Me.picProfile = New System.Windows.Forms.PictureBox()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.txtUsername = New System.Windows.Forms.TextBox()
        Me.txtEmail = New System.Windows.Forms.TextBox()
        Me.Panel3 = New System.Windows.Forms.Panel()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.txtConfirmEmail = New System.Windows.Forms.TextBox()
        Me.Panel4 = New System.Windows.Forms.Panel()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.PictureBox2 = New System.Windows.Forms.PictureBox()
        Me.txtPassword = New System.Windows.Forms.TextBox()
        Me.Panel5 = New System.Windows.Forms.Panel()
        Me.Label13 = New System.Windows.Forms.Label()
        Me.txtConfirmPassword = New System.Windows.Forms.TextBox()
        Me.Panel6 = New System.Windows.Forms.Panel()
        Me.Label14 = New System.Windows.Forms.Label()
        Me.Panel7 = New System.Windows.Forms.Panel()
        Me.txtPhone = New System.Windows.Forms.TextBox()
        Me.TextBox1 = New System.Windows.Forms.TextBox()
        Me.Label15 = New System.Windows.Forms.Label()
        Me.cmbRegion = New System.Windows.Forms.ComboBox()
        Me.Label16 = New System.Windows.Forms.Label()
        Me.opfSelectPicture = New System.Windows.Forms.OpenFileDialog()
        Me.Panel8 = New System.Windows.Forms.Panel()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.txtFullName = New System.Windows.Forms.TextBox()
        Me.btnRegisterGuide = New System.Windows.Forms.Button()
        CType(Me.picProfile, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel1.SuspendLayout()
        CType(Me.PictureBox2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel7.SuspendLayout()
        Me.SuspendLayout()
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.BackColor = System.Drawing.Color.Transparent
        Me.Label5.Cursor = System.Windows.Forms.Cursors.Hand
        Me.Label5.Font = New System.Drawing.Font("Segoe UI", 7.8!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Underline), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.ForeColor = System.Drawing.Color.FromArgb(CType(CType(172, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.Label5.ImageAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.Label5.Location = New System.Drawing.Point(985, 701)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(55, 17)
        Me.Label5.TabIndex = 15
        Me.Label5.Text = "Sign in."
        Me.Label5.TextAlign = System.Drawing.ContentAlignment.TopCenter
        '
        'btnRegister
        '
        Me.btnRegister.BackColor = System.Drawing.Color.FromArgb(CType(CType(12, Byte), Integer), CType(CType(197, Byte), Integer), CType(CType(151, Byte), Integer))
        Me.btnRegister.FlatAppearance.BorderSize = 0
        Me.btnRegister.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(CType(CType(175, Byte), Integer), CType(CType(252, Byte), Integer), CType(CType(237, Byte), Integer))
        Me.btnRegister.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnRegister.Font = New System.Drawing.Font("Segoe UI Semibold", 7.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnRegister.ForeColor = System.Drawing.Color.White
        Me.btnRegister.Location = New System.Drawing.Point(636, 693)
        Me.btnRegister.Name = "btnRegister"
        Me.btnRegister.Size = New System.Drawing.Size(161, 32)
        Me.btnRegister.TabIndex = 14
        Me.btnRegister.Text = "Register"
        Me.btnRegister.UseVisualStyleBackColor = False
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.BackColor = System.Drawing.Color.Transparent
        Me.Label4.Font = New System.Drawing.Font("Segoe UI", 7.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.ForeColor = System.Drawing.Color.FromArgb(CType(CType(172, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.Label4.ImageAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.Label4.Location = New System.Drawing.Point(817, 701)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(164, 17)
        Me.Label4.TabIndex = 13
        Me.Label4.Text = "Already have an account?"
        Me.Label4.TextAlign = System.Drawing.ContentAlignment.TopCenter
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.BackColor = System.Drawing.Color.Transparent
        Me.Label6.Font = New System.Drawing.Font("Segoe UI", 10.2!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.ForeColor = System.Drawing.Color.FromArgb(CType(CType(172, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.Label6.ImageAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.Label6.Location = New System.Drawing.Point(406, 85)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(180, 23)
        Me.Label6.TabIndex = 16
        Me.Label6.Text = "REGISTRATION PAGE"
        Me.Label6.TextAlign = System.Drawing.ContentAlignment.TopCenter
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.BackColor = System.Drawing.Color.Transparent
        Me.Label10.Font = New System.Drawing.Font("Impact", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label10.ForeColor = System.Drawing.Color.FromArgb(CType(CType(172, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.Label10.ImageAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.Label10.Location = New System.Drawing.Point(240, 20)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(186, 25)
        Me.Label10.TabIndex = 27
        Me.Label10.Text = "Enter your username :"
        Me.Label10.TextAlign = System.Drawing.ContentAlignment.TopCenter
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.BackColor = System.Drawing.Color.Transparent
        Me.Label11.Font = New System.Drawing.Font("Segoe UI Semibold", 8.2!, System.Drawing.FontStyle.Bold)
        Me.Label11.ForeColor = System.Drawing.Color.FromArgb(CType(CType(172, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.Label11.ImageAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.Label11.Location = New System.Drawing.Point(40, 311)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(80, 19)
        Me.Label11.TabIndex = 25
        Me.Label11.Text = "Full Name :"
        Me.Label11.TextAlign = System.Drawing.ContentAlignment.TopCenter
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.BackColor = System.Drawing.Color.Transparent
        Me.Label9.Font = New System.Drawing.Font("Segoe UI Semibold", 8.2!, System.Drawing.FontStyle.Bold)
        Me.Label9.ForeColor = System.Drawing.Color.FromArgb(CType(CType(172, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.Label9.ImageAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.Label9.Location = New System.Drawing.Point(635, 484)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(61, 19)
        Me.Label9.TabIndex = 29
        Me.Label9.Text = "Gender :"
        Me.Label9.TextAlign = System.Drawing.ContentAlignment.TopCenter
        '
        'btnMale
        '
        Me.btnMale.BackColor = System.Drawing.Color.FromArgb(CType(CType(2, Byte), Integer), CType(CType(43, Byte), Integer), CType(CType(31, Byte), Integer))
        Me.btnMale.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom
        Me.btnMale.FlatAppearance.BorderColor = System.Drawing.Color.White
        Me.btnMale.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(CType(CType(23, Byte), Integer), CType(CType(136, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.btnMale.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnMale.Font = New System.Drawing.Font("Impact", 10.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnMale.ForeColor = System.Drawing.Color.White
        Me.btnMale.Location = New System.Drawing.Point(639, 510)
        Me.btnMale.Name = "btnMale"
        Me.btnMale.Size = New System.Drawing.Size(77, 38)
        Me.btnMale.TabIndex = 30
        Me.btnMale.Text = "MALE"
        Me.btnMale.UseVisualStyleBackColor = False
        '
        'btnFemale
        '
        Me.btnFemale.BackColor = System.Drawing.Color.FromArgb(CType(CType(2, Byte), Integer), CType(CType(43, Byte), Integer), CType(CType(31, Byte), Integer))
        Me.btnFemale.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom
        Me.btnFemale.FlatAppearance.BorderColor = System.Drawing.Color.White
        Me.btnFemale.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(CType(CType(23, Byte), Integer), CType(CType(136, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.btnFemale.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnFemale.Font = New System.Drawing.Font("Impact", 10.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnFemale.ForeColor = System.Drawing.Color.White
        Me.btnFemale.Location = New System.Drawing.Point(722, 510)
        Me.btnFemale.Name = "btnFemale"
        Me.btnFemale.Size = New System.Drawing.Size(77, 38)
        Me.btnFemale.TabIndex = 31
        Me.btnFemale.Text = "FEMALE"
        Me.btnFemale.UseVisualStyleBackColor = False
        '
        'Label12
        '
        Me.Label12.AutoSize = True
        Me.Label12.BackColor = System.Drawing.Color.Transparent
        Me.Label12.Font = New System.Drawing.Font("Segoe UI Semibold", 8.2!, System.Drawing.FontStyle.Bold)
        Me.Label12.ForeColor = System.Drawing.Color.FromArgb(CType(CType(172, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.Label12.ImageAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.Label12.Location = New System.Drawing.Point(635, 578)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(92, 19)
        Me.Label12.TabIndex = 33
        Me.Label12.Text = "Date Of Birth"
        Me.Label12.TextAlign = System.Drawing.ContentAlignment.TopCenter
        '
        'dtpDOB
        '
        Me.dtpDOB.CalendarFont = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dtpDOB.CalendarForeColor = System.Drawing.Color.Aquamarine
        Me.dtpDOB.CalendarMonthBackground = System.Drawing.Color.FromArgb(CType(CType(32, Byte), Integer), CType(CType(60, Byte), Integer), CType(CType(46, Byte), Integer))
        Me.dtpDOB.CalendarTitleBackColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(51, Byte), Integer), CType(CType(38, Byte), Integer))
        Me.dtpDOB.CalendarTitleForeColor = System.Drawing.Color.Aquamarine
        Me.dtpDOB.Location = New System.Drawing.Point(639, 616)
        Me.dtpDOB.MaxDate = New Date(2018, 6, 13, 0, 0, 0, 0)
        Me.dtpDOB.Name = "dtpDOB"
        Me.dtpDOB.Size = New System.Drawing.Size(231, 22)
        Me.dtpDOB.TabIndex = 34
        Me.dtpDOB.Value = New Date(2018, 6, 13, 0, 0, 0, 0)
        '
        'picProfile
        '
        Me.picProfile.BackColor = System.Drawing.Color.Black
        Me.picProfile.BackgroundImage = Global.PHANTOMS.My.Resources.Resources.Add_A_Profile_picture
        Me.picProfile.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.picProfile.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.picProfile.Cursor = System.Windows.Forms.Cursors.Hand
        Me.picProfile.Location = New System.Drawing.Point(78, 161)
        Me.picProfile.Name = "picProfile"
        Me.picProfile.Size = New System.Drawing.Size(113, 113)
        Me.picProfile.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.picProfile.TabIndex = 35
        Me.picProfile.TabStop = False
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.Color.Black
        Me.Panel1.Controls.Add(Me.txtUsername)
        Me.Panel1.Controls.Add(Me.Label10)
        Me.Panel1.Location = New System.Drawing.Point(-9, 151)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(638, 133)
        Me.Panel1.TabIndex = 37
        '
        'txtUsername
        '
        Me.txtUsername.BackColor = System.Drawing.Color.Black
        Me.txtUsername.Font = New System.Drawing.Font("Segoe UI Semibold", 16.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtUsername.ForeColor = System.Drawing.Color.Aquamarine
        Me.txtUsername.Location = New System.Drawing.Point(245, 64)
        Me.txtUsername.MaxLength = 30
        Me.txtUsername.Name = "txtUsername"
        Me.txtUsername.Size = New System.Drawing.Size(314, 43)
        Me.txtUsername.TabIndex = 28
        '
        'txtEmail
        '
        Me.txtEmail.BackColor = System.Drawing.Color.Black
        Me.txtEmail.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtEmail.Font = New System.Drawing.Font("Segoe UI", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtEmail.ForeColor = System.Drawing.Color.FromArgb(CType(CType(154, Byte), Integer), CType(CType(248, Byte), Integer), CType(CType(220, Byte), Integer))
        Me.txtEmail.Location = New System.Drawing.Point(44, 432)
        Me.txtEmail.Name = "txtEmail"
        Me.txtEmail.Size = New System.Drawing.Size(440, 30)
        Me.txtEmail.TabIndex = 41
        '
        'Panel3
        '
        Me.Panel3.BackColor = System.Drawing.Color.FromArgb(CType(CType(116, Byte), Integer), CType(CType(248, Byte), Integer), CType(CType(199, Byte), Integer))
        Me.Panel3.Location = New System.Drawing.Point(41, 430)
        Me.Panel3.Name = "Panel3"
        Me.Panel3.Size = New System.Drawing.Size(447, 34)
        Me.Panel3.TabIndex = 42
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.BackColor = System.Drawing.Color.Transparent
        Me.Label3.Font = New System.Drawing.Font("Segoe UI Semibold", 8.2!, System.Drawing.FontStyle.Bold)
        Me.Label3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(172, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.Label3.ImageAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.Label3.Location = New System.Drawing.Point(40, 400)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(50, 19)
        Me.Label3.TabIndex = 40
        Me.Label3.Text = "Email :"
        Me.Label3.TextAlign = System.Drawing.ContentAlignment.TopCenter
        '
        'txtConfirmEmail
        '
        Me.txtConfirmEmail.BackColor = System.Drawing.Color.Black
        Me.txtConfirmEmail.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtConfirmEmail.Font = New System.Drawing.Font("Segoe UI", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtConfirmEmail.ForeColor = System.Drawing.Color.FromArgb(CType(CType(154, Byte), Integer), CType(CType(248, Byte), Integer), CType(CType(220, Byte), Integer))
        Me.txtConfirmEmail.Location = New System.Drawing.Point(44, 516)
        Me.txtConfirmEmail.Name = "txtConfirmEmail"
        Me.txtConfirmEmail.Size = New System.Drawing.Size(440, 30)
        Me.txtConfirmEmail.TabIndex = 44
        '
        'Panel4
        '
        Me.Panel4.BackColor = System.Drawing.Color.FromArgb(CType(CType(116, Byte), Integer), CType(CType(248, Byte), Integer), CType(CType(199, Byte), Integer))
        Me.Panel4.Location = New System.Drawing.Point(41, 514)
        Me.Panel4.Name = "Panel4"
        Me.Panel4.Size = New System.Drawing.Size(447, 34)
        Me.Panel4.TabIndex = 45
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.BackColor = System.Drawing.Color.Transparent
        Me.Label7.Font = New System.Drawing.Font("Segoe UI Semibold", 8.2!, System.Drawing.FontStyle.Bold)
        Me.Label7.ForeColor = System.Drawing.Color.FromArgb(CType(CType(172, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.Label7.ImageAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.Label7.Location = New System.Drawing.Point(40, 484)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(105, 19)
        Me.Label7.TabIndex = 43
        Me.Label7.Text = "Confirm Email :"
        Me.Label7.TextAlign = System.Drawing.ContentAlignment.TopCenter
        '
        'PictureBox2
        '
        Me.PictureBox2.BackColor = System.Drawing.Color.Transparent
        Me.PictureBox2.BackgroundImage = Global.PHANTOMS.My.Resources.Resources._1749798950887
        Me.PictureBox2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.PictureBox2.Location = New System.Drawing.Point(12, 3)
        Me.PictureBox2.Name = "PictureBox2"
        Me.PictureBox2.Size = New System.Drawing.Size(118, 130)
        Me.PictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.PictureBox2.TabIndex = 46
        Me.PictureBox2.TabStop = False
        '
        'txtPassword
        '
        Me.txtPassword.BackColor = System.Drawing.Color.Black
        Me.txtPassword.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtPassword.Font = New System.Drawing.Font("Segoe UI", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtPassword.ForeColor = System.Drawing.Color.FromArgb(CType(CType(154, Byte), Integer), CType(CType(248, Byte), Integer), CType(CType(220, Byte), Integer))
        Me.txtPassword.Location = New System.Drawing.Point(42, 606)
        Me.txtPassword.Name = "txtPassword"
        Me.txtPassword.PasswordChar = Global.Microsoft.VisualBasic.ChrW(8226)
        Me.txtPassword.Size = New System.Drawing.Size(440, 30)
        Me.txtPassword.TabIndex = 48
        '
        'Panel5
        '
        Me.Panel5.BackColor = System.Drawing.Color.FromArgb(CType(CType(116, Byte), Integer), CType(CType(248, Byte), Integer), CType(CType(199, Byte), Integer))
        Me.Panel5.Location = New System.Drawing.Point(39, 604)
        Me.Panel5.Name = "Panel5"
        Me.Panel5.Size = New System.Drawing.Size(447, 34)
        Me.Panel5.TabIndex = 49
        '
        'Label13
        '
        Me.Label13.AutoSize = True
        Me.Label13.BackColor = System.Drawing.Color.Transparent
        Me.Label13.Font = New System.Drawing.Font("Segoe UI Semibold", 8.2!, System.Drawing.FontStyle.Bold)
        Me.Label13.ForeColor = System.Drawing.Color.FromArgb(CType(CType(172, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.Label13.ImageAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.Label13.Location = New System.Drawing.Point(38, 574)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(75, 19)
        Me.Label13.TabIndex = 47
        Me.Label13.Text = "Password :"
        Me.Label13.TextAlign = System.Drawing.ContentAlignment.TopCenter
        '
        'txtConfirmPassword
        '
        Me.txtConfirmPassword.BackColor = System.Drawing.Color.Black
        Me.txtConfirmPassword.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtConfirmPassword.Font = New System.Drawing.Font("Segoe UI", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtConfirmPassword.ForeColor = System.Drawing.Color.FromArgb(CType(CType(154, Byte), Integer), CType(CType(248, Byte), Integer), CType(CType(220, Byte), Integer))
        Me.txtConfirmPassword.Location = New System.Drawing.Point(42, 695)
        Me.txtConfirmPassword.Name = "txtConfirmPassword"
        Me.txtConfirmPassword.PasswordChar = Global.Microsoft.VisualBasic.ChrW(8226)
        Me.txtConfirmPassword.Size = New System.Drawing.Size(440, 30)
        Me.txtConfirmPassword.TabIndex = 51
        '
        'Panel6
        '
        Me.Panel6.BackColor = System.Drawing.Color.FromArgb(CType(CType(116, Byte), Integer), CType(CType(248, Byte), Integer), CType(CType(199, Byte), Integer))
        Me.Panel6.Location = New System.Drawing.Point(39, 693)
        Me.Panel6.Name = "Panel6"
        Me.Panel6.Size = New System.Drawing.Size(447, 34)
        Me.Panel6.TabIndex = 52
        '
        'Label14
        '
        Me.Label14.AutoSize = True
        Me.Label14.BackColor = System.Drawing.Color.Transparent
        Me.Label14.Font = New System.Drawing.Font("Segoe UI Semibold", 8.2!, System.Drawing.FontStyle.Bold)
        Me.Label14.ForeColor = System.Drawing.Color.FromArgb(CType(CType(172, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.Label14.ImageAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.Label14.Location = New System.Drawing.Point(38, 663)
        Me.Label14.Name = "Label14"
        Me.Label14.Size = New System.Drawing.Size(130, 19)
        Me.Label14.TabIndex = 50
        Me.Label14.Text = "Confirm Password :"
        Me.Label14.TextAlign = System.Drawing.ContentAlignment.TopCenter
        '
        'Panel7
        '
        Me.Panel7.BackColor = System.Drawing.Color.FromArgb(CType(CType(116, Byte), Integer), CType(CType(248, Byte), Integer), CType(CType(199, Byte), Integer))
        Me.Panel7.Controls.Add(Me.txtPhone)
        Me.Panel7.Controls.Add(Me.TextBox1)
        Me.Panel7.Location = New System.Drawing.Point(636, 343)
        Me.Panel7.Name = "Panel7"
        Me.Panel7.Size = New System.Drawing.Size(248, 34)
        Me.Panel7.TabIndex = 40
        '
        'txtPhone
        '
        Me.txtPhone.BackColor = System.Drawing.Color.Black
        Me.txtPhone.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtPhone.Font = New System.Drawing.Font("Segoe UI", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtPhone.ForeColor = System.Drawing.Color.FromArgb(CType(CType(154, Byte), Integer), CType(CType(248, Byte), Integer), CType(CType(220, Byte), Integer))
        Me.txtPhone.Location = New System.Drawing.Point(42, 2)
        Me.txtPhone.MaxLength = 10
        Me.txtPhone.Name = "txtPhone"
        Me.txtPhone.Size = New System.Drawing.Size(203, 30)
        Me.txtPhone.TabIndex = 56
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
        'Label15
        '
        Me.Label15.AutoSize = True
        Me.Label15.BackColor = System.Drawing.Color.Transparent
        Me.Label15.Font = New System.Drawing.Font("Segoe UI Semibold", 8.2!, System.Drawing.FontStyle.Bold)
        Me.Label15.ForeColor = System.Drawing.Color.FromArgb(CType(CType(172, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.Label15.ImageAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.Label15.Location = New System.Drawing.Point(634, 311)
        Me.Label15.Name = "Label15"
        Me.Label15.Size = New System.Drawing.Size(250, 19)
        Me.Label15.TabIndex = 53
        Me.Label15.Text = "Phone Number (e.g : +601234566789)"
        Me.Label15.TextAlign = System.Drawing.ContentAlignment.TopCenter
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
        Me.cmbRegion.Location = New System.Drawing.Point(639, 430)
        Me.cmbRegion.Name = "cmbRegion"
        Me.cmbRegion.Size = New System.Drawing.Size(218, 31)
        Me.cmbRegion.TabIndex = 54
        '
        'Label16
        '
        Me.Label16.AutoSize = True
        Me.Label16.BackColor = System.Drawing.Color.Transparent
        Me.Label16.Font = New System.Drawing.Font("Segoe UI Semibold", 8.2!, System.Drawing.FontStyle.Bold)
        Me.Label16.ForeColor = System.Drawing.Color.FromArgb(CType(CType(172, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.Label16.ImageAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.Label16.Location = New System.Drawing.Point(632, 400)
        Me.Label16.Name = "Label16"
        Me.Label16.Size = New System.Drawing.Size(141, 19)
        Me.Label16.TabIndex = 55
        Me.Label16.Text = "Region (In Malaysia):"
        Me.Label16.TextAlign = System.Drawing.ContentAlignment.TopCenter
        '
        'opfSelectPicture
        '
        Me.opfSelectPicture.Filter = """Image Files (*.jpg;*.jpeg;*.png)|*.jpg;*.jpeg;*.png"""
        '
        'Panel8
        '
        Me.Panel8.BackColor = System.Drawing.Color.FromArgb(CType(CType(116, Byte), Integer), CType(CType(248, Byte), Integer), CType(CType(199, Byte), Integer))
        Me.Panel8.Location = New System.Drawing.Point(-9, 158)
        Me.Panel8.Name = "Panel8"
        Me.Panel8.Size = New System.Drawing.Size(641, 129)
        Me.Panel8.TabIndex = 40
        '
        'Label1
        '
        Me.Label1.BackColor = System.Drawing.Color.Black
        Me.Label1.Font = New System.Drawing.Font("Impact", 30.0!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.Aquamarine
        Me.Label1.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.Label1.Location = New System.Drawing.Point(28, 42)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(359, 81)
        Me.Label1.TabIndex = 8
        Me.Label1.Text = "PHANTOMS"
        Me.Label1.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'Panel2
        '
        Me.Panel2.BackColor = System.Drawing.Color.FromArgb(CType(CType(116, Byte), Integer), CType(CType(248, Byte), Integer), CType(CType(199, Byte), Integer))
        Me.Panel2.Location = New System.Drawing.Point(41, 341)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(447, 34)
        Me.Panel2.TabIndex = 39
        '
        'txtFullName
        '
        Me.txtFullName.BackColor = System.Drawing.Color.Black
        Me.txtFullName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtFullName.Font = New System.Drawing.Font("Segoe UI", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtFullName.ForeColor = System.Drawing.Color.FromArgb(CType(CType(154, Byte), Integer), CType(CType(248, Byte), Integer), CType(CType(220, Byte), Integer))
        Me.txtFullName.Location = New System.Drawing.Point(44, 343)
        Me.txtFullName.Name = "txtFullName"
        Me.txtFullName.Size = New System.Drawing.Size(440, 30)
        Me.txtFullName.TabIndex = 38
        '
        'btnRegisterGuide
        '
        Me.btnRegisterGuide.BackColor = System.Drawing.Color.FromArgb(CType(CType(2, Byte), Integer), CType(CType(43, Byte), Integer), CType(CType(31, Byte), Integer))
        Me.btnRegisterGuide.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom
        Me.btnRegisterGuide.FlatAppearance.BorderColor = System.Drawing.Color.White
        Me.btnRegisterGuide.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(CType(CType(23, Byte), Integer), CType(CType(136, Byte), Integer), CType(CType(102, Byte), Integer))
        Me.btnRegisterGuide.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnRegisterGuide.Font = New System.Drawing.Font("Impact", 10.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnRegisterGuide.ForeColor = System.Drawing.Color.White
        Me.btnRegisterGuide.Location = New System.Drawing.Point(658, 246)
        Me.btnRegisterGuide.Name = "btnRegisterGuide"
        Me.btnRegisterGuide.Size = New System.Drawing.Size(178, 38)
        Me.btnRegisterGuide.TabIndex = 56
        Me.btnRegisterGuide.Text = "REGISTERATION GUIDE"
        Me.btnRegisterGuide.UseVisualStyleBackColor = False
        '
        'frmRegister
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackgroundImage = Global.PHANTOMS.My.Resources.Resources.wallpaper_9
        Me.ClientSize = New System.Drawing.Size(1145, 818)
        Me.Controls.Add(Me.btnRegisterGuide)
        Me.Controls.Add(Me.Label16)
        Me.Controls.Add(Me.cmbRegion)
        Me.Controls.Add(Me.Label15)
        Me.Controls.Add(Me.Panel7)
        Me.Controls.Add(Me.txtConfirmPassword)
        Me.Controls.Add(Me.Panel6)
        Me.Controls.Add(Me.Label14)
        Me.Controls.Add(Me.txtPassword)
        Me.Controls.Add(Me.Panel5)
        Me.Controls.Add(Me.Label13)
        Me.Controls.Add(Me.PictureBox2)
        Me.Controls.Add(Me.txtConfirmEmail)
        Me.Controls.Add(Me.Panel4)
        Me.Controls.Add(Me.Label7)
        Me.Controls.Add(Me.txtEmail)
        Me.Controls.Add(Me.Panel3)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.txtFullName)
        Me.Controls.Add(Me.Panel2)
        Me.Controls.Add(Me.picProfile)
        Me.Controls.Add(Me.dtpDOB)
        Me.Controls.Add(Me.Label12)
        Me.Controls.Add(Me.btnFemale)
        Me.Controls.Add(Me.btnMale)
        Me.Controls.Add(Me.Label9)
        Me.Controls.Add(Me.Label11)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.btnRegister)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.Panel8)
        Me.ForeColor = System.Drawing.Color.Aquamarine
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.HelpButton = True
        Me.Name = "frmRegister"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Register"
        CType(Me.picProfile, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        CType(Me.PictureBox2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel7.ResumeLayout(False)
        Me.Panel7.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Label5 As Label
    Friend WithEvents btnRegister As Button
    Friend WithEvents Label4 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents Label10 As Label
    Friend WithEvents Label11 As Label
    Friend WithEvents Label9 As Label
    Friend WithEvents btnMale As Button
    Friend WithEvents btnFemale As Button
    Friend WithEvents Label12 As Label
    Friend WithEvents dtpDOB As DateTimePicker
    Friend WithEvents picProfile As PictureBox
    Friend WithEvents Panel1 As Panel
    Friend WithEvents txtEmail As TextBox
    Friend WithEvents Panel3 As Panel
    Friend WithEvents Label3 As Label
    Friend WithEvents txtConfirmEmail As TextBox
    Friend WithEvents Panel4 As Panel
    Friend WithEvents Label7 As Label
    Friend WithEvents PictureBox2 As PictureBox
    Friend WithEvents txtPassword As TextBox
    Friend WithEvents Panel5 As Panel
    Friend WithEvents Label13 As Label
    Friend WithEvents txtConfirmPassword As TextBox
    Friend WithEvents Panel6 As Panel
    Friend WithEvents Label14 As Label
    Friend WithEvents Panel7 As Panel
    Friend WithEvents Label15 As Label
    Friend WithEvents cmbRegion As ComboBox
    Friend WithEvents Label16 As Label
    Friend WithEvents opfSelectPicture As OpenFileDialog
    Friend WithEvents Panel8 As Panel
    Friend WithEvents Label1 As Label
    Friend WithEvents Panel2 As Panel
    Friend WithEvents txtFullName As TextBox
    Friend WithEvents txtUsername As TextBox
    Friend WithEvents txtPhone As TextBox
    Friend WithEvents TextBox1 As TextBox
    Friend WithEvents btnRegisterGuide As Button
End Class
