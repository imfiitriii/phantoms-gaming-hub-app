<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmAdminManageUsers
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
        Me.Label3 = New System.Windows.Forms.Label()
        Me.dgvUsers = New System.Windows.Forms.DataGridView()
        Me.UserId = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Username = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.FullName = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.PhoneNumber = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Email = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Gender = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.UserRegion = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DOB = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ProfilePicture = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.btnSearch = New System.Windows.Forms.Button()
        Me.txtSearch = New System.Windows.Forms.TextBox()
        Me.Panel3 = New System.Windows.Forms.Panel()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.btnBanUser = New System.Windows.Forms.Button()
        Me.btnUnbanUser = New System.Windows.Forms.Button()
        Me.picProfilePicture = New System.Windows.Forms.PictureBox()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.txtFullName = New System.Windows.Forms.TextBox()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.txtPhone = New System.Windows.Forms.TextBox()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.txtEmail = New System.Windows.Forms.TextBox()
        Me.Panel4 = New System.Windows.Forms.Panel()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.bl = New System.Windows.Forms.Label()
        Me.cmbRegion = New System.Windows.Forms.ComboBox()
        Me.btnFemale = New System.Windows.Forms.Button()
        Me.btnMale = New System.Windows.Forms.Button()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.dtpDOB = New System.Windows.Forms.DateTimePicker()
        Me.Label12 = New System.Windows.Forms.Label()
        Me.Panel5 = New System.Windows.Forms.Panel()
        Me.txtUsername = New System.Windows.Forms.TextBox()
        Me.btnSave = New System.Windows.Forms.Button()
        Me.opfSelectPicture = New System.Windows.Forms.OpenFileDialog()
        CType(Me.dgvUsers, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.picProfilePicture, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Label3
        '
        Me.Label3.BackColor = System.Drawing.Color.Transparent
        Me.Label3.Font = New System.Drawing.Font("Impact", 36.0!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.ForeColor = System.Drawing.Color.Aquamarine
        Me.Label3.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.Label3.Location = New System.Drawing.Point(524, 60)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(462, 81)
        Me.Label3.TabIndex = 27
        Me.Label3.Text = "PHANTOMS USERS"
        '
        'dgvUsers
        '
        Me.dgvUsers.AllowUserToAddRows = False
        Me.dgvUsers.AllowUserToDeleteRows = False
        Me.dgvUsers.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvUsers.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.UserId, Me.Username, Me.FullName, Me.PhoneNumber, Me.Email, Me.Gender, Me.UserRegion, Me.DOB, Me.ProfilePicture})
        Me.dgvUsers.Location = New System.Drawing.Point(98, 273)
        Me.dgvUsers.MultiSelect = False
        Me.dgvUsers.Name = "dgvUsers"
        Me.dgvUsers.ReadOnly = True
        Me.dgvUsers.RowHeadersWidth = 51
        Me.dgvUsers.RowTemplate.Height = 24
        Me.dgvUsers.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvUsers.Size = New System.Drawing.Size(536, 352)
        Me.dgvUsers.TabIndex = 28
        '
        'UserId
        '
        Me.UserId.HeaderText = "UserID"
        Me.UserId.MinimumWidth = 6
        Me.UserId.Name = "UserId"
        Me.UserId.ReadOnly = True
        Me.UserId.Visible = False
        Me.UserId.Width = 125
        '
        'Username
        '
        Me.Username.HeaderText = "Username"
        Me.Username.MinimumWidth = 6
        Me.Username.Name = "Username"
        Me.Username.ReadOnly = True
        Me.Username.Width = 125
        '
        'FullName
        '
        Me.FullName.HeaderText = "FullName"
        Me.FullName.MinimumWidth = 6
        Me.FullName.Name = "FullName"
        Me.FullName.ReadOnly = True
        Me.FullName.Width = 125
        '
        'PhoneNumber
        '
        Me.PhoneNumber.HeaderText = "PhoneNumber"
        Me.PhoneNumber.MinimumWidth = 6
        Me.PhoneNumber.Name = "PhoneNumber"
        Me.PhoneNumber.ReadOnly = True
        Me.PhoneNumber.Width = 125
        '
        'Email
        '
        Me.Email.HeaderText = "Email"
        Me.Email.MinimumWidth = 6
        Me.Email.Name = "Email"
        Me.Email.ReadOnly = True
        Me.Email.Width = 125
        '
        'Gender
        '
        Me.Gender.HeaderText = "Gender"
        Me.Gender.MinimumWidth = 6
        Me.Gender.Name = "Gender"
        Me.Gender.ReadOnly = True
        Me.Gender.Width = 125
        '
        'UserRegion
        '
        Me.UserRegion.HeaderText = "UserRegion"
        Me.UserRegion.MinimumWidth = 6
        Me.UserRegion.Name = "UserRegion"
        Me.UserRegion.ReadOnly = True
        Me.UserRegion.Width = 125
        '
        'DOB
        '
        Me.DOB.HeaderText = "DOB"
        Me.DOB.MinimumWidth = 6
        Me.DOB.Name = "DOB"
        Me.DOB.ReadOnly = True
        Me.DOB.Width = 125
        '
        'ProfilePicture
        '
        Me.ProfilePicture.HeaderText = "ProfilePicture"
        Me.ProfilePicture.MinimumWidth = 6
        Me.ProfilePicture.Name = "ProfilePicture"
        Me.ProfilePicture.ReadOnly = True
        Me.ProfilePicture.Width = 125
        '
        'btnSearch
        '
        Me.btnSearch.BackColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(35, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.btnSearch.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom
        Me.btnSearch.FlatAppearance.BorderColor = System.Drawing.Color.White
        Me.btnSearch.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(CType(CType(13, Byte), Integer), CType(CType(113, Byte), Integer), CType(CType(75, Byte), Integer))
        Me.btnSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnSearch.Font = New System.Drawing.Font("Impact", 9.0!)
        Me.btnSearch.ForeColor = System.Drawing.Color.White
        Me.btnSearch.Location = New System.Drawing.Point(355, 171)
        Me.btnSearch.Name = "btnSearch"
        Me.btnSearch.Size = New System.Drawing.Size(99, 43)
        Me.btnSearch.TabIndex = 34
        Me.btnSearch.Text = "SEARCH"
        Me.btnSearch.UseVisualStyleBackColor = False
        '
        'txtSearch
        '
        Me.txtSearch.BackColor = System.Drawing.Color.Black
        Me.txtSearch.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtSearch.Font = New System.Drawing.Font("Segoe UI", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSearch.ForeColor = System.Drawing.Color.FromArgb(CType(CType(154, Byte), Integer), CType(CType(248, Byte), Integer), CType(CType(220, Byte), Integer))
        Me.txtSearch.Location = New System.Drawing.Point(101, 179)
        Me.txtSearch.Multiline = True
        Me.txtSearch.Name = "txtSearch"
        Me.txtSearch.Size = New System.Drawing.Size(225, 28)
        Me.txtSearch.TabIndex = 90
        '
        'Panel3
        '
        Me.Panel3.BackColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(103, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.Panel3.Location = New System.Drawing.Point(98, 177)
        Me.Panel3.Name = "Panel3"
        Me.Panel3.Size = New System.Drawing.Size(232, 33)
        Me.Panel3.TabIndex = 91
        '
        'Label4
        '
        Me.Label4.BackColor = System.Drawing.Color.Transparent
        Me.Label4.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Bold)
        Me.Label4.ForeColor = System.Drawing.Color.MintCream
        Me.Label4.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.Label4.Location = New System.Drawing.Point(97, 143)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(168, 31)
        Me.Label4.TabIndex = 92
        Me.Label4.Text = "Search by username"
        '
        'Label1
        '
        Me.Label1.BackColor = System.Drawing.Color.Transparent
        Me.Label1.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Bold)
        Me.Label1.ForeColor = System.Drawing.Color.MintCream
        Me.Label1.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.Label1.Location = New System.Drawing.Point(94, 237)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(168, 31)
        Me.Label1.TabIndex = 93
        Me.Label1.Text = "Edit User Data"
        '
        'Label2
        '
        Me.Label2.BackColor = System.Drawing.Color.Transparent
        Me.Label2.Font = New System.Drawing.Font("Impact", 16.0!, System.Drawing.FontStyle.Italic)
        Me.Label2.ForeColor = System.Drawing.Color.Aquamarine
        Me.Label2.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.Label2.Location = New System.Drawing.Point(77, 675)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(165, 44)
        Me.Label2.TabIndex = 94
        Me.Label2.Text = "BAN USERS"
        '
        'btnBanUser
        '
        Me.btnBanUser.BackColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(35, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.btnBanUser.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom
        Me.btnBanUser.FlatAppearance.BorderColor = System.Drawing.Color.White
        Me.btnBanUser.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(CType(CType(13, Byte), Integer), CType(CType(113, Byte), Integer), CType(CType(75, Byte), Integer))
        Me.btnBanUser.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnBanUser.Font = New System.Drawing.Font("Impact", 9.0!)
        Me.btnBanUser.ForeColor = System.Drawing.Color.White
        Me.btnBanUser.Location = New System.Drawing.Point(86, 734)
        Me.btnBanUser.Name = "btnBanUser"
        Me.btnBanUser.Size = New System.Drawing.Size(192, 43)
        Me.btnBanUser.TabIndex = 95
        Me.btnBanUser.Text = "CLICK HERE TO BAN USERS"
        Me.btnBanUser.UseVisualStyleBackColor = False
        '
        'btnUnbanUser
        '
        Me.btnUnbanUser.BackColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(35, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.btnUnbanUser.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom
        Me.btnUnbanUser.FlatAppearance.BorderColor = System.Drawing.Color.White
        Me.btnUnbanUser.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(CType(CType(13, Byte), Integer), CType(CType(113, Byte), Integer), CType(CType(75, Byte), Integer))
        Me.btnUnbanUser.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnUnbanUser.Font = New System.Drawing.Font("Impact", 9.0!)
        Me.btnUnbanUser.ForeColor = System.Drawing.Color.White
        Me.btnUnbanUser.Location = New System.Drawing.Point(297, 734)
        Me.btnUnbanUser.Name = "btnUnbanUser"
        Me.btnUnbanUser.Size = New System.Drawing.Size(192, 43)
        Me.btnUnbanUser.TabIndex = 96
        Me.btnUnbanUser.Text = "CLICK HERE TO UNBAN USERS"
        Me.btnUnbanUser.UseVisualStyleBackColor = False
        '
        'picProfilePicture
        '
        Me.picProfilePicture.BackColor = System.Drawing.Color.Transparent
        Me.picProfilePicture.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.picProfilePicture.Location = New System.Drawing.Point(1071, 237)
        Me.picProfilePicture.Name = "picProfilePicture"
        Me.picProfilePicture.Size = New System.Drawing.Size(118, 118)
        Me.picProfilePicture.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.picProfilePicture.TabIndex = 97
        Me.picProfilePicture.TabStop = False
        '
        'Label5
        '
        Me.Label5.BackColor = System.Drawing.Color.Transparent
        Me.Label5.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.ForeColor = System.Drawing.Color.Aquamarine
        Me.Label5.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.Label5.Location = New System.Drawing.Point(810, 464)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(103, 31)
        Me.Label5.TabIndex = 98
        Me.Label5.Text = "Full Name :"
        '
        'txtFullName
        '
        Me.txtFullName.BackColor = System.Drawing.Color.Black
        Me.txtFullName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtFullName.Font = New System.Drawing.Font("Segoe UI", 9.8!)
        Me.txtFullName.ForeColor = System.Drawing.Color.FromArgb(CType(CType(154, Byte), Integer), CType(CType(248, Byte), Integer), CType(CType(220, Byte), Integer))
        Me.txtFullName.Location = New System.Drawing.Point(919, 462)
        Me.txtFullName.Name = "txtFullName"
        Me.txtFullName.Size = New System.Drawing.Size(245, 29)
        Me.txtFullName.TabIndex = 100
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(103, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.Panel1.Font = New System.Drawing.Font("Segoe UI", 7.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Panel1.Location = New System.Drawing.Point(916, 460)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(252, 35)
        Me.Panel1.TabIndex = 101
        '
        'txtPhone
        '
        Me.txtPhone.BackColor = System.Drawing.Color.Black
        Me.txtPhone.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtPhone.Font = New System.Drawing.Font("Segoe UI", 9.8!)
        Me.txtPhone.ForeColor = System.Drawing.Color.FromArgb(CType(CType(154, Byte), Integer), CType(CType(248, Byte), Integer), CType(CType(220, Byte), Integer))
        Me.txtPhone.Location = New System.Drawing.Point(919, 510)
        Me.txtPhone.MaxLength = 10
        Me.txtPhone.Name = "txtPhone"
        Me.txtPhone.Size = New System.Drawing.Size(245, 29)
        Me.txtPhone.TabIndex = 103
        '
        'Panel2
        '
        Me.Panel2.BackColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(103, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.Panel2.Font = New System.Drawing.Font("Segoe UI", 7.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Panel2.Location = New System.Drawing.Point(916, 508)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(252, 33)
        Me.Panel2.TabIndex = 104
        '
        'Label6
        '
        Me.Label6.BackColor = System.Drawing.Color.Transparent
        Me.Label6.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.ForeColor = System.Drawing.Color.Aquamarine
        Me.Label6.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.Label6.Location = New System.Drawing.Point(810, 512)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(103, 31)
        Me.Label6.TabIndex = 102
        Me.Label6.Text = "Phone :"
        '
        'txtEmail
        '
        Me.txtEmail.BackColor = System.Drawing.Color.Black
        Me.txtEmail.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtEmail.Font = New System.Drawing.Font("Segoe UI", 9.8!)
        Me.txtEmail.ForeColor = System.Drawing.Color.FromArgb(CType(CType(154, Byte), Integer), CType(CType(248, Byte), Integer), CType(CType(220, Byte), Integer))
        Me.txtEmail.Location = New System.Drawing.Point(919, 564)
        Me.txtEmail.Name = "txtEmail"
        Me.txtEmail.Size = New System.Drawing.Size(245, 29)
        Me.txtEmail.TabIndex = 106
        '
        'Panel4
        '
        Me.Panel4.BackColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(103, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.Panel4.Font = New System.Drawing.Font("Segoe UI", 7.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Panel4.Location = New System.Drawing.Point(916, 562)
        Me.Panel4.Name = "Panel4"
        Me.Panel4.Size = New System.Drawing.Size(252, 33)
        Me.Panel4.TabIndex = 107
        '
        'Label7
        '
        Me.Label7.BackColor = System.Drawing.Color.Transparent
        Me.Label7.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label7.ForeColor = System.Drawing.Color.Aquamarine
        Me.Label7.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.Label7.Location = New System.Drawing.Point(810, 566)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(103, 31)
        Me.Label7.TabIndex = 105
        Me.Label7.Text = "Email :"
        '
        'bl
        '
        Me.bl.BackColor = System.Drawing.Color.Transparent
        Me.bl.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.bl.ForeColor = System.Drawing.Color.Aquamarine
        Me.bl.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.bl.Location = New System.Drawing.Point(810, 616)
        Me.bl.Name = "bl"
        Me.bl.Size = New System.Drawing.Size(103, 31)
        Me.bl.TabIndex = 108
        Me.bl.Text = "Region :"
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
        Me.cmbRegion.Location = New System.Drawing.Point(919, 611)
        Me.cmbRegion.Name = "cmbRegion"
        Me.cmbRegion.Size = New System.Drawing.Size(218, 31)
        Me.cmbRegion.TabIndex = 109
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
        Me.btnFemale.Location = New System.Drawing.Point(1354, 488)
        Me.btnFemale.Name = "btnFemale"
        Me.btnFemale.Size = New System.Drawing.Size(77, 38)
        Me.btnFemale.TabIndex = 112
        Me.btnFemale.Text = "FEMALE"
        Me.btnFemale.UseVisualStyleBackColor = False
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
        Me.btnMale.Location = New System.Drawing.Point(1271, 488)
        Me.btnMale.Name = "btnMale"
        Me.btnMale.Size = New System.Drawing.Size(77, 38)
        Me.btnMale.TabIndex = 111
        Me.btnMale.Text = "MALE"
        Me.btnMale.UseVisualStyleBackColor = False
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.BackColor = System.Drawing.Color.Transparent
        Me.Label9.Font = New System.Drawing.Font("Segoe UI Semibold", 8.2!, System.Drawing.FontStyle.Bold)
        Me.Label9.ForeColor = System.Drawing.Color.FromArgb(CType(CType(172, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.Label9.ImageAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.Label9.Location = New System.Drawing.Point(1267, 462)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(61, 19)
        Me.Label9.TabIndex = 110
        Me.Label9.Text = "Gender :"
        Me.Label9.TextAlign = System.Drawing.ContentAlignment.TopCenter
        '
        'dtpDOB
        '
        Me.dtpDOB.CalendarFont = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dtpDOB.CalendarForeColor = System.Drawing.Color.Aquamarine
        Me.dtpDOB.CalendarMonthBackground = System.Drawing.Color.FromArgb(CType(CType(32, Byte), Integer), CType(CType(60, Byte), Integer), CType(CType(46, Byte), Integer))
        Me.dtpDOB.CalendarTitleBackColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(51, Byte), Integer), CType(CType(38, Byte), Integer))
        Me.dtpDOB.CalendarTitleForeColor = System.Drawing.Color.Aquamarine
        Me.dtpDOB.Location = New System.Drawing.Point(1271, 586)
        Me.dtpDOB.MaxDate = New Date(2024, 12, 31, 0, 0, 0, 0)
        Me.dtpDOB.Name = "dtpDOB"
        Me.dtpDOB.Size = New System.Drawing.Size(231, 22)
        Me.dtpDOB.TabIndex = 114
        Me.dtpDOB.Value = New Date(2024, 12, 31, 0, 0, 0, 0)
        '
        'Label12
        '
        Me.Label12.AutoSize = True
        Me.Label12.BackColor = System.Drawing.Color.Transparent
        Me.Label12.Font = New System.Drawing.Font("Segoe UI Semibold", 8.2!, System.Drawing.FontStyle.Bold)
        Me.Label12.ForeColor = System.Drawing.Color.FromArgb(CType(CType(172, Byte), Integer), CType(CType(253, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.Label12.ImageAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.Label12.Location = New System.Drawing.Point(1267, 548)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(92, 19)
        Me.Label12.TabIndex = 113
        Me.Label12.Text = "Date Of Birth"
        Me.Label12.TextAlign = System.Drawing.ContentAlignment.TopCenter
        '
        'Panel5
        '
        Me.Panel5.BackColor = System.Drawing.Color.Aquamarine
        Me.Panel5.Location = New System.Drawing.Point(735, 187)
        Me.Panel5.Name = "Panel5"
        Me.Panel5.Size = New System.Drawing.Size(3, 532)
        Me.Panel5.TabIndex = 115
        '
        'txtUsername
        '
        Me.txtUsername.BackColor = System.Drawing.Color.Black
        Me.txtUsername.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtUsername.Font = New System.Drawing.Font("Segoe UI", 14.8!)
        Me.txtUsername.ForeColor = System.Drawing.Color.FromArgb(CType(CType(154, Byte), Integer), CType(CType(248, Byte), Integer), CType(CType(220, Byte), Integer))
        Me.txtUsername.Location = New System.Drawing.Point(1006, 378)
        Me.txtUsername.Name = "txtUsername"
        Me.txtUsername.Size = New System.Drawing.Size(245, 40)
        Me.txtUsername.TabIndex = 116
        '
        'btnSave
        '
        Me.btnSave.BackColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(35, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.btnSave.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom
        Me.btnSave.FlatAppearance.BorderColor = System.Drawing.Color.White
        Me.btnSave.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(CType(CType(13, Byte), Integer), CType(CType(113, Byte), Integer), CType(CType(75, Byte), Integer))
        Me.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnSave.Font = New System.Drawing.Font("Impact", 9.0!)
        Me.btnSave.ForeColor = System.Drawing.Color.White
        Me.btnSave.Location = New System.Drawing.Point(1090, 701)
        Me.btnSave.Name = "btnSave"
        Me.btnSave.Size = New System.Drawing.Size(99, 43)
        Me.btnSave.TabIndex = 117
        Me.btnSave.Text = "SAVE"
        Me.btnSave.UseVisualStyleBackColor = False
        '
        'opfSelectPicture
        '
        Me.opfSelectPicture.Filter = """Image Files (*.jpg;*.jpeg;*.png)|*.jpg;*.jpeg;*.png"""
        '
        'frmAdminManageUsers
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackgroundImage = Global.PHANTOMS.My.Resources.Resources.wallpaper_12
        Me.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.ClientSize = New System.Drawing.Size(1572, 880)
        Me.Controls.Add(Me.btnSave)
        Me.Controls.Add(Me.txtUsername)
        Me.Controls.Add(Me.Panel5)
        Me.Controls.Add(Me.dtpDOB)
        Me.Controls.Add(Me.Label12)
        Me.Controls.Add(Me.btnFemale)
        Me.Controls.Add(Me.btnMale)
        Me.Controls.Add(Me.Label9)
        Me.Controls.Add(Me.cmbRegion)
        Me.Controls.Add(Me.bl)
        Me.Controls.Add(Me.txtEmail)
        Me.Controls.Add(Me.Panel4)
        Me.Controls.Add(Me.Label7)
        Me.Controls.Add(Me.txtPhone)
        Me.Controls.Add(Me.Panel2)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.txtFullName)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.picProfilePicture)
        Me.Controls.Add(Me.btnUnbanUser)
        Me.Controls.Add(Me.btnBanUser)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.txtSearch)
        Me.Controls.Add(Me.Panel3)
        Me.Controls.Add(Me.btnSearch)
        Me.Controls.Add(Me.dgvUsers)
        Me.Controls.Add(Me.Label3)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.MaximizeBox = False
        Me.Name = "frmAdminManageUsers"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "MANAGE USERS"
        CType(Me.dgvUsers, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.picProfilePicture, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Label3 As Label
    Friend WithEvents dgvUsers As DataGridView
    Friend WithEvents btnSearch As Button
    Friend WithEvents txtSearch As TextBox
    Friend WithEvents Panel3 As Panel
    Friend WithEvents Label4 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents btnBanUser As Button
    Friend WithEvents btnUnbanUser As Button
    Friend WithEvents picProfilePicture As PictureBox
    Friend WithEvents Label5 As Label
    Friend WithEvents txtFullName As TextBox
    Friend WithEvents Panel1 As Panel
    Friend WithEvents txtPhone As TextBox
    Friend WithEvents Panel2 As Panel
    Friend WithEvents Label6 As Label
    Friend WithEvents txtEmail As TextBox
    Friend WithEvents Panel4 As Panel
    Friend WithEvents Label7 As Label
    Friend WithEvents bl As Label
    Friend WithEvents cmbRegion As ComboBox
    Friend WithEvents btnFemale As Button
    Friend WithEvents btnMale As Button
    Friend WithEvents Label9 As Label
    Friend WithEvents dtpDOB As DateTimePicker
    Friend WithEvents Label12 As Label
    Friend WithEvents Panel5 As Panel
    Friend WithEvents txtUsername As TextBox
    Friend WithEvents btnSave As Button
    Friend WithEvents UserId As DataGridViewTextBoxColumn
    Friend WithEvents Username As DataGridViewTextBoxColumn
    Friend WithEvents FullName As DataGridViewTextBoxColumn
    Friend WithEvents PhoneNumber As DataGridViewTextBoxColumn
    Friend WithEvents Email As DataGridViewTextBoxColumn
    Friend WithEvents Gender As DataGridViewTextBoxColumn
    Friend WithEvents UserRegion As DataGridViewTextBoxColumn
    Friend WithEvents DOB As DataGridViewTextBoxColumn
    Friend WithEvents ProfilePicture As DataGridViewTextBoxColumn
    Friend WithEvents opfSelectPicture As OpenFileDialog
End Class
