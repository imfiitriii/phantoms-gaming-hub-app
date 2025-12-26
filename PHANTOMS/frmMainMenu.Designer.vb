<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmMainMenu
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmMainMenu))
        Me.pnlMenuButton = New System.Windows.Forms.Panel()
        Me.lblMyCoins = New System.Windows.Forms.Label()
        Me.PictureBox2 = New System.Windows.Forms.PictureBox()
        Me.picProfilePicture = New System.Windows.Forms.PictureBox()
        Me.btnProfile = New System.Windows.Forms.Button()
        Me.btnDailyLogin = New System.Windows.Forms.Button()
        Me.btnShop = New System.Windows.Forms.Button()
        Me.btnCommunity = New System.Windows.Forms.Button()
        Me.btnHome = New System.Windows.Forms.Button()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.pnlMenuButton.SuspendLayout()
        CType(Me.PictureBox2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.picProfilePicture, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'pnlMenuButton
        '
        Me.pnlMenuButton.BackColor = System.Drawing.Color.FromArgb(CType(CType(17, Byte), Integer), CType(CType(17, Byte), Integer), CType(CType(17, Byte), Integer))
        Me.pnlMenuButton.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnlMenuButton.Controls.Add(Me.lblMyCoins)
        Me.pnlMenuButton.Controls.Add(Me.PictureBox2)
        Me.pnlMenuButton.Controls.Add(Me.picProfilePicture)
        Me.pnlMenuButton.Controls.Add(Me.btnProfile)
        Me.pnlMenuButton.Controls.Add(Me.btnDailyLogin)
        Me.pnlMenuButton.Controls.Add(Me.btnShop)
        Me.pnlMenuButton.Controls.Add(Me.btnCommunity)
        Me.pnlMenuButton.Controls.Add(Me.btnHome)
        Me.pnlMenuButton.Controls.Add(Me.Label1)
        Me.pnlMenuButton.Controls.Add(Me.PictureBox1)
        Me.pnlMenuButton.Font = New System.Drawing.Font("Segoe UI Semibold", 7.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.pnlMenuButton.ForeColor = System.Drawing.Color.Aquamarine
        Me.pnlMenuButton.Location = New System.Drawing.Point(0, -8)
        Me.pnlMenuButton.Name = "pnlMenuButton"
        Me.pnlMenuButton.Size = New System.Drawing.Size(1021, 64)
        Me.pnlMenuButton.TabIndex = 4
        '
        'lblMyCoins
        '
        Me.lblMyCoins.Font = New System.Drawing.Font("Impact", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblMyCoins.Location = New System.Drawing.Point(683, 20)
        Me.lblMyCoins.Name = "lblMyCoins"
        Me.lblMyCoins.Size = New System.Drawing.Size(77, 28)
        Me.lblMyCoins.TabIndex = 8
        Me.lblMyCoins.Text = "N/A"
        Me.lblMyCoins.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'PictureBox2
        '
        Me.PictureBox2.BackgroundImage = Global.PHANTOMS.My.Resources.Resources.coins_symbol
        Me.PictureBox2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.PictureBox2.Location = New System.Drawing.Point(757, 12)
        Me.PictureBox2.Name = "PictureBox2"
        Me.PictureBox2.Size = New System.Drawing.Size(44, 48)
        Me.PictureBox2.TabIndex = 0
        Me.PictureBox2.TabStop = False
        '
        'picProfilePicture
        '
        Me.picProfilePicture.Location = New System.Drawing.Point(937, 9)
        Me.picProfilePicture.Name = "picProfilePicture"
        Me.picProfilePicture.Size = New System.Drawing.Size(50, 50)
        Me.picProfilePicture.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.picProfilePicture.TabIndex = 0
        Me.picProfilePicture.TabStop = False
        '
        'btnProfile
        '
        Me.btnProfile.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(CType(CType(97, Byte), Integer), CType(CType(239, Byte), Integer), CType(CType(189, Byte), Integer))
        Me.btnProfile.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Black
        Me.btnProfile.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(CType(CType(44, Byte), Integer), CType(CType(107, Byte), Integer), CType(CType(91, Byte), Integer))
        Me.btnProfile.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnProfile.Font = New System.Drawing.Font("Impact", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnProfile.Location = New System.Drawing.Point(803, 2)
        Me.btnProfile.Name = "btnProfile"
        Me.btnProfile.Size = New System.Drawing.Size(197, 62)
        Me.btnProfile.TabIndex = 5
        Me.btnProfile.Text = "Username1"
        Me.btnProfile.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnProfile.TextImageRelation = System.Windows.Forms.TextImageRelation.TextBeforeImage
        Me.btnProfile.UseVisualStyleBackColor = True
        '
        'btnDailyLogin
        '
        Me.btnDailyLogin.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(CType(CType(97, Byte), Integer), CType(CType(239, Byte), Integer), CType(CType(189, Byte), Integer))
        Me.btnDailyLogin.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Black
        Me.btnDailyLogin.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(CType(CType(44, Byte), Integer), CType(CType(107, Byte), Integer), CType(CType(91, Byte), Integer))
        Me.btnDailyLogin.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnDailyLogin.Font = New System.Drawing.Font("Impact", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnDailyLogin.Location = New System.Drawing.Point(559, 4)
        Me.btnDailyLogin.Name = "btnDailyLogin"
        Me.btnDailyLogin.Size = New System.Drawing.Size(113, 61)
        Me.btnDailyLogin.TabIndex = 7
        Me.btnDailyLogin.Text = "Daily Login"
        Me.btnDailyLogin.UseVisualStyleBackColor = True
        '
        'btnShop
        '
        Me.btnShop.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(CType(CType(97, Byte), Integer), CType(CType(239, Byte), Integer), CType(CType(189, Byte), Integer))
        Me.btnShop.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Black
        Me.btnShop.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(CType(CType(44, Byte), Integer), CType(CType(107, Byte), Integer), CType(CType(91, Byte), Integer))
        Me.btnShop.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnShop.Font = New System.Drawing.Font("Impact", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnShop.Location = New System.Drawing.Point(446, 2)
        Me.btnShop.Name = "btnShop"
        Me.btnShop.Size = New System.Drawing.Size(113, 61)
        Me.btnShop.TabIndex = 6
        Me.btnShop.Text = "Shop"
        Me.btnShop.UseVisualStyleBackColor = True
        '
        'btnCommunity
        '
        Me.btnCommunity.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(CType(CType(97, Byte), Integer), CType(CType(239, Byte), Integer), CType(CType(189, Byte), Integer))
        Me.btnCommunity.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Black
        Me.btnCommunity.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(CType(CType(44, Byte), Integer), CType(CType(107, Byte), Integer), CType(CType(91, Byte), Integer))
        Me.btnCommunity.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnCommunity.Font = New System.Drawing.Font("Impact", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnCommunity.Location = New System.Drawing.Point(333, 2)
        Me.btnCommunity.Name = "btnCommunity"
        Me.btnCommunity.Size = New System.Drawing.Size(113, 61)
        Me.btnCommunity.TabIndex = 4
        Me.btnCommunity.Text = "Community"
        Me.btnCommunity.UseVisualStyleBackColor = True
        '
        'btnHome
        '
        Me.btnHome.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(CType(CType(97, Byte), Integer), CType(CType(239, Byte), Integer), CType(CType(189, Byte), Integer))
        Me.btnHome.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Black
        Me.btnHome.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(CType(CType(44, Byte), Integer), CType(CType(107, Byte), Integer), CType(CType(91, Byte), Integer))
        Me.btnHome.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnHome.Font = New System.Drawing.Font("Impact", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnHome.Location = New System.Drawing.Point(220, 3)
        Me.btnHome.Name = "btnHome"
        Me.btnHome.Size = New System.Drawing.Size(113, 61)
        Me.btnHome.TabIndex = 3
        Me.btnHome.Text = "Home"
        Me.btnHome.UseVisualStyleBackColor = True
        '
        'Label1
        '
        Me.Label1.BackColor = System.Drawing.Color.Transparent
        Me.Label1.Font = New System.Drawing.Font("Impact", 16.2!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.Aquamarine
        Me.Label1.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.Label1.Location = New System.Drawing.Point(55, 19)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(221, 62)
        Me.Label1.TabIndex = 1
        Me.Label1.Text = "PHANTOMS"
        '
        'PictureBox1
        '
        Me.PictureBox1.BackColor = System.Drawing.Color.Transparent
        Me.PictureBox1.BackgroundImage = Global.PHANTOMS.My.Resources.Resources._17497989508871
        Me.PictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.PictureBox1.Location = New System.Drawing.Point(0, -4)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(58, 69)
        Me.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.PictureBox1.TabIndex = 2
        Me.PictureBox1.TabStop = False
        '
        'Panel2
        '
        Me.Panel2.AutoScroll = True
        Me.Panel2.BackColor = System.Drawing.Color.Transparent
        Me.Panel2.BackgroundImage = Global.PHANTOMS.My.Resources.Resources.IMG_20250613_145734_879
        Me.Panel2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.Panel2.Location = New System.Drawing.Point(0, 56)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(1001, 554)
        Me.Panel2.TabIndex = 5
        '
        'frmMainMenu
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.ClientSize = New System.Drawing.Size(1000, 609)
        Me.Controls.Add(Me.Panel2)
        Me.Controls.Add(Me.pnlMenuButton)
        Me.ForeColor = System.Drawing.Color.Transparent
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.KeyPreview = True
        Me.MaximizeBox = False
        Me.Name = "frmMainMenu"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Home"
        Me.pnlMenuButton.ResumeLayout(False)
        CType(Me.PictureBox2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.picProfilePicture, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents pnlMenuButton As Panel
    Friend WithEvents btnHome As Button
    Friend WithEvents btnCommunity As Button
    Friend WithEvents btnProfile As Button
    Friend WithEvents btnShop As Button
    Friend WithEvents btnDailyLogin As Button
    Friend WithEvents Label1 As Label
    Friend WithEvents Panel2 As Panel
    Friend WithEvents picProfilePicture As PictureBox
    Friend WithEvents PictureBox2 As PictureBox
    Friend WithEvents lblMyCoins As Label
End Class
