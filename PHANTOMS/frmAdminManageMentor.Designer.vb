<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmAdminManageMentor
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
        Me.Label4 = New System.Windows.Forms.Label()
        Me.txtSearch = New System.Windows.Forms.TextBox()
        Me.btnSearch = New System.Windows.Forms.Button()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.dgvMentors = New System.Windows.Forms.DataGridView()
        Me.UserId = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.MentorID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Username = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.FullName = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.PhoneNumber = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Email = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Gender = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.DateOfBirth = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.CommLink = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.BankNumber = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.MentorPicture = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Materials = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.MenteeFee = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.picMentorPicture = New System.Windows.Forms.PictureBox()
        Me.btnApprove = New System.Windows.Forms.Button()
        Me.btnRemove = New System.Windows.Forms.Button()
        Me.lblFullName = New System.Windows.Forms.Label()
        Me.lblUsername = New System.Windows.Forms.Label()
        Me.lblAge = New System.Windows.Forms.Label()
        Me.lblGender = New System.Windows.Forms.Label()
        Me.btnViewMaterials = New System.Windows.Forms.Button()
        Me.lblFee = New System.Windows.Forms.Label()
        Me.sfdSaveMaterials = New System.Windows.Forms.SaveFileDialog()
        CType(Me.dgvMentors, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.picMentorPicture, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Label3
        '
        Me.Label3.BackColor = System.Drawing.Color.Transparent
        Me.Label3.Font = New System.Drawing.Font("Impact", 36.0!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.ForeColor = System.Drawing.Color.Aquamarine
        Me.Label3.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.Label3.Location = New System.Drawing.Point(532, 50)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(462, 81)
        Me.Label3.TabIndex = 28
        Me.Label3.Text = "MANAGE MENTOR"
        '
        'Label4
        '
        Me.Label4.BackColor = System.Drawing.Color.Transparent
        Me.Label4.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Bold)
        Me.Label4.ForeColor = System.Drawing.Color.MintCream
        Me.Label4.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.Label4.Location = New System.Drawing.Point(50, 119)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(168, 31)
        Me.Label4.TabIndex = 95
        Me.Label4.Text = "Search by username"
        '
        'txtSearch
        '
        Me.txtSearch.BackColor = System.Drawing.Color.Black
        Me.txtSearch.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtSearch.Font = New System.Drawing.Font("Segoe UI", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSearch.ForeColor = System.Drawing.Color.FromArgb(CType(CType(154, Byte), Integer), CType(CType(248, Byte), Integer), CType(CType(220, Byte), Integer))
        Me.txtSearch.Location = New System.Drawing.Point(54, 155)
        Me.txtSearch.Multiline = True
        Me.txtSearch.Name = "txtSearch"
        Me.txtSearch.Size = New System.Drawing.Size(225, 28)
        Me.txtSearch.TabIndex = 94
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
        Me.btnSearch.Location = New System.Drawing.Point(308, 147)
        Me.btnSearch.Name = "btnSearch"
        Me.btnSearch.Size = New System.Drawing.Size(99, 43)
        Me.btnSearch.TabIndex = 93
        Me.btnSearch.Text = "SEARCH"
        Me.btnSearch.UseVisualStyleBackColor = False
        '
        'Label1
        '
        Me.Label1.BackColor = System.Drawing.Color.Transparent
        Me.Label1.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Bold)
        Me.Label1.ForeColor = System.Drawing.Color.MintCream
        Me.Label1.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.Label1.Location = New System.Drawing.Point(50, 202)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(168, 31)
        Me.Label1.TabIndex = 97
        Me.Label1.Text = "Mentor Info"
        '
        'dgvMentors
        '
        Me.dgvMentors.AllowUserToAddRows = False
        Me.dgvMentors.AllowUserToDeleteRows = False
        Me.dgvMentors.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvMentors.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.UserId, Me.MentorID, Me.Username, Me.FullName, Me.PhoneNumber, Me.Email, Me.Gender, Me.DateOfBirth, Me.CommLink, Me.BankNumber, Me.MentorPicture, Me.Materials, Me.MenteeFee})
        Me.dgvMentors.Location = New System.Drawing.Point(54, 246)
        Me.dgvMentors.MultiSelect = False
        Me.dgvMentors.Name = "dgvMentors"
        Me.dgvMentors.ReadOnly = True
        Me.dgvMentors.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.dgvMentors.RowHeadersWidth = 51
        Me.dgvMentors.RowTemplate.Height = 24
        Me.dgvMentors.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvMentors.Size = New System.Drawing.Size(609, 352)
        Me.dgvMentors.TabIndex = 96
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
        'MentorID
        '
        Me.MentorID.HeaderText = "MentorID"
        Me.MentorID.MinimumWidth = 6
        Me.MentorID.Name = "MentorID"
        Me.MentorID.ReadOnly = True
        Me.MentorID.Visible = False
        Me.MentorID.Width = 125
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
        'DateOfBirth
        '
        Me.DateOfBirth.HeaderText = "DateOfBirth"
        Me.DateOfBirth.MinimumWidth = 6
        Me.DateOfBirth.Name = "DateOfBirth"
        Me.DateOfBirth.ReadOnly = True
        Me.DateOfBirth.Width = 125
        '
        'CommLink
        '
        Me.CommLink.HeaderText = "CommLink"
        Me.CommLink.MinimumWidth = 6
        Me.CommLink.Name = "CommLink"
        Me.CommLink.ReadOnly = True
        Me.CommLink.Width = 125
        '
        'BankNumber
        '
        Me.BankNumber.HeaderText = "BankNumber"
        Me.BankNumber.MinimumWidth = 6
        Me.BankNumber.Name = "BankNumber"
        Me.BankNumber.ReadOnly = True
        Me.BankNumber.Width = 125
        '
        'MentorPicture
        '
        Me.MentorPicture.HeaderText = "MentorPicture"
        Me.MentorPicture.MinimumWidth = 6
        Me.MentorPicture.Name = "MentorPicture"
        Me.MentorPicture.ReadOnly = True
        Me.MentorPicture.Visible = False
        Me.MentorPicture.Width = 125
        '
        'Materials
        '
        Me.Materials.HeaderText = "Materials"
        Me.Materials.MinimumWidth = 6
        Me.Materials.Name = "Materials"
        Me.Materials.ReadOnly = True
        Me.Materials.Visible = False
        Me.Materials.Width = 125
        '
        'MenteeFee
        '
        Me.MenteeFee.HeaderText = "MenteeFee"
        Me.MenteeFee.MinimumWidth = 6
        Me.MenteeFee.Name = "MenteeFee"
        Me.MenteeFee.ReadOnly = True
        Me.MenteeFee.Width = 125
        '
        'picMentorPicture
        '
        Me.picMentorPicture.BackColor = System.Drawing.Color.Transparent
        Me.picMentorPicture.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.picMentorPicture.Location = New System.Drawing.Point(751, 202)
        Me.picMentorPicture.Name = "picMentorPicture"
        Me.picMentorPicture.Size = New System.Drawing.Size(120, 120)
        Me.picMentorPicture.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.picMentorPicture.TabIndex = 98
        Me.picMentorPicture.TabStop = False
        '
        'btnApprove
        '
        Me.btnApprove.BackColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(35, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.btnApprove.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom
        Me.btnApprove.FlatAppearance.BorderColor = System.Drawing.Color.White
        Me.btnApprove.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(CType(CType(13, Byte), Integer), CType(CType(113, Byte), Integer), CType(CType(75, Byte), Integer))
        Me.btnApprove.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnApprove.Font = New System.Drawing.Font("Impact", 9.0!)
        Me.btnApprove.ForeColor = System.Drawing.Color.White
        Me.btnApprove.Location = New System.Drawing.Point(761, 555)
        Me.btnApprove.Name = "btnApprove"
        Me.btnApprove.Size = New System.Drawing.Size(124, 43)
        Me.btnApprove.TabIndex = 99
        Me.btnApprove.Text = "APPROVE"
        Me.btnApprove.UseVisualStyleBackColor = False
        '
        'btnRemove
        '
        Me.btnRemove.BackColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.btnRemove.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom
        Me.btnRemove.FlatAppearance.BorderColor = System.Drawing.Color.White
        Me.btnRemove.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.btnRemove.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnRemove.Font = New System.Drawing.Font("Impact", 9.0!)
        Me.btnRemove.ForeColor = System.Drawing.Color.White
        Me.btnRemove.Location = New System.Drawing.Point(914, 555)
        Me.btnRemove.Name = "btnRemove"
        Me.btnRemove.Size = New System.Drawing.Size(124, 43)
        Me.btnRemove.TabIndex = 100
        Me.btnRemove.Text = "REMOVE"
        Me.btnRemove.UseVisualStyleBackColor = False
        '
        'lblFullName
        '
        Me.lblFullName.BackColor = System.Drawing.Color.Transparent
        Me.lblFullName.Font = New System.Drawing.Font("Segoe UI Semibold", 12.0!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblFullName.ForeColor = System.Drawing.Color.Aquamarine
        Me.lblFullName.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.lblFullName.Location = New System.Drawing.Point(891, 217)
        Me.lblFullName.Name = "lblFullName"
        Me.lblFullName.Size = New System.Drawing.Size(173, 39)
        Me.lblFullName.TabIndex = 101
        Me.lblFullName.Text = "MENTOR NAME" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10)
        Me.lblFullName.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lblUsername
        '
        Me.lblUsername.BackColor = System.Drawing.Color.Transparent
        Me.lblUsername.Font = New System.Drawing.Font("Segoe UI Semibold", 10.0!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle))
        Me.lblUsername.ForeColor = System.Drawing.Color.Aquamarine
        Me.lblUsername.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.lblUsername.Location = New System.Drawing.Point(891, 246)
        Me.lblUsername.Name = "lblUsername"
        Me.lblUsername.Size = New System.Drawing.Size(173, 39)
        Me.lblUsername.TabIndex = 102
        Me.lblUsername.Text = "Username"
        Me.lblUsername.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lblAge
        '
        Me.lblAge.BackColor = System.Drawing.Color.Transparent
        Me.lblAge.Font = New System.Drawing.Font("Segoe UI Semibold", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblAge.ForeColor = System.Drawing.Color.Aquamarine
        Me.lblAge.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.lblAge.Location = New System.Drawing.Point(757, 344)
        Me.lblAge.Name = "lblAge"
        Me.lblAge.Size = New System.Drawing.Size(178, 39)
        Me.lblAge.TabIndex = 103
        Me.lblAge.Text = "Age :"
        Me.lblAge.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lblGender
        '
        Me.lblGender.BackColor = System.Drawing.Color.Transparent
        Me.lblGender.Font = New System.Drawing.Font("Segoe UI Semibold", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblGender.ForeColor = System.Drawing.Color.Aquamarine
        Me.lblGender.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.lblGender.Location = New System.Drawing.Point(757, 383)
        Me.lblGender.Name = "lblGender"
        Me.lblGender.Size = New System.Drawing.Size(178, 39)
        Me.lblGender.TabIndex = 104
        Me.lblGender.Text = "Gender :"
        Me.lblGender.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'btnViewMaterials
        '
        Me.btnViewMaterials.BackColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(35, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.btnViewMaterials.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom
        Me.btnViewMaterials.Enabled = False
        Me.btnViewMaterials.FlatAppearance.BorderColor = System.Drawing.Color.White
        Me.btnViewMaterials.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(CType(CType(13, Byte), Integer), CType(CType(113, Byte), Integer), CType(CType(75, Byte), Integer))
        Me.btnViewMaterials.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnViewMaterials.Font = New System.Drawing.Font("Impact", 9.0!)
        Me.btnViewMaterials.ForeColor = System.Drawing.Color.White
        Me.btnViewMaterials.Location = New System.Drawing.Point(1144, 217)
        Me.btnViewMaterials.Name = "btnViewMaterials"
        Me.btnViewMaterials.Size = New System.Drawing.Size(124, 43)
        Me.btnViewMaterials.TabIndex = 105
        Me.btnViewMaterials.Text = "VIEW MATERIALS"
        Me.btnViewMaterials.UseVisualStyleBackColor = False
        '
        'lblFee
        '
        Me.lblFee.BackColor = System.Drawing.Color.Transparent
        Me.lblFee.Font = New System.Drawing.Font("Segoe UI Semibold", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblFee.ForeColor = System.Drawing.Color.Aquamarine
        Me.lblFee.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.lblFee.Location = New System.Drawing.Point(992, 344)
        Me.lblFee.Name = "lblFee"
        Me.lblFee.Size = New System.Drawing.Size(89, 39)
        Me.lblFee.TabIndex = 106
        Me.lblFee.Text = "FEE :"
        Me.lblFee.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'sfdSaveMaterials
        '
        Me.sfdSaveMaterials.FileName = "Mentor_Materials.pdf"
        Me.sfdSaveMaterials.Filter = "PDF Files|*.pdf"
        '
        'frmAdminManageMentor
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackgroundImage = Global.PHANTOMS.My.Resources.Resources.wallpaper_12
        Me.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.ClientSize = New System.Drawing.Size(1298, 751)
        Me.Controls.Add(Me.lblFee)
        Me.Controls.Add(Me.btnViewMaterials)
        Me.Controls.Add(Me.lblGender)
        Me.Controls.Add(Me.lblAge)
        Me.Controls.Add(Me.lblUsername)
        Me.Controls.Add(Me.lblFullName)
        Me.Controls.Add(Me.btnRemove)
        Me.Controls.Add(Me.btnApprove)
        Me.Controls.Add(Me.picMentorPicture)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.dgvMentors)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.txtSearch)
        Me.Controls.Add(Me.btnSearch)
        Me.Controls.Add(Me.Label3)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.MaximizeBox = False
        Me.Name = "frmAdminManageMentor"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Manage Mentor"
        CType(Me.dgvMentors, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.picMentorPicture, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents txtSearch As TextBox
    Friend WithEvents btnSearch As Button
    Friend WithEvents Label1 As Label
    Friend WithEvents dgvMentors As DataGridView
    Friend WithEvents picMentorPicture As PictureBox
    Friend WithEvents btnApprove As Button
    Friend WithEvents btnRemove As Button
    Friend WithEvents lblFullName As Label
    Friend WithEvents UserId As DataGridViewTextBoxColumn
    Friend WithEvents MentorID As DataGridViewTextBoxColumn
    Friend WithEvents Username As DataGridViewTextBoxColumn
    Friend WithEvents FullName As DataGridViewTextBoxColumn
    Friend WithEvents PhoneNumber As DataGridViewTextBoxColumn
    Friend WithEvents Email As DataGridViewTextBoxColumn
    Friend WithEvents Gender As DataGridViewTextBoxColumn
    Friend WithEvents DateOfBirth As DataGridViewTextBoxColumn
    Friend WithEvents CommLink As DataGridViewTextBoxColumn
    Friend WithEvents BankNumber As DataGridViewTextBoxColumn
    Friend WithEvents MentorPicture As DataGridViewTextBoxColumn
    Friend WithEvents Materials As DataGridViewTextBoxColumn
    Friend WithEvents MenteeFee As DataGridViewTextBoxColumn
    Friend WithEvents lblUsername As Label
    Friend WithEvents lblAge As Label
    Friend WithEvents lblGender As Label
    Friend WithEvents btnViewMaterials As Button
    Friend WithEvents lblFee As Label
    Friend WithEvents sfdSaveMaterials As SaveFileDialog
End Class
