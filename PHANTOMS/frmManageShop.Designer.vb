<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmManageShop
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
        Me.dgvShopProduct = New System.Windows.Forms.DataGridView()
        Me.lblPrice = New System.Windows.Forms.Label()
        Me.lblStatus = New System.Windows.Forms.Label()
        Me.lblProductName = New System.Windows.Forms.Label()
        Me.picProductImage = New System.Windows.Forms.PictureBox()
        Me.ProductID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ItemName = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Status = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Price = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ProductImage = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.btnRemove = New System.Windows.Forms.Button()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.picNewProductImage = New System.Windows.Forms.PictureBox()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.txtProductName = New System.Windows.Forms.TextBox()
        Me.nudPrice = New System.Windows.Forms.NumericUpDown()
        Me.btnAddNewProduct = New System.Windows.Forms.Button()
        Me.ofdUploadImage = New System.Windows.Forms.OpenFileDialog()
        CType(Me.dgvShopProduct, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.picProductImage, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.picNewProductImage, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.nudPrice, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Label3
        '
        Me.Label3.BackColor = System.Drawing.Color.Transparent
        Me.Label3.Font = New System.Drawing.Font("Impact", 36.0!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.ForeColor = System.Drawing.Color.Aquamarine
        Me.Label3.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.Label3.Location = New System.Drawing.Point(447, 40)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(462, 81)
        Me.Label3.TabIndex = 29
        Me.Label3.Text = "MANAGE SHOP"
        '
        'dgvShopProduct
        '
        Me.dgvShopProduct.AllowUserToAddRows = False
        Me.dgvShopProduct.AllowUserToDeleteRows = False
        Me.dgvShopProduct.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvShopProduct.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.ProductID, Me.ItemName, Me.Status, Me.Price, Me.ProductImage})
        Me.dgvShopProduct.Location = New System.Drawing.Point(41, 365)
        Me.dgvShopProduct.MultiSelect = False
        Me.dgvShopProduct.Name = "dgvShopProduct"
        Me.dgvShopProduct.ReadOnly = True
        Me.dgvShopProduct.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.dgvShopProduct.RowHeadersWidth = 51
        Me.dgvShopProduct.RowTemplate.Height = 24
        Me.dgvShopProduct.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvShopProduct.Size = New System.Drawing.Size(552, 352)
        Me.dgvShopProduct.TabIndex = 97
        '
        'lblPrice
        '
        Me.lblPrice.BackColor = System.Drawing.Color.Transparent
        Me.lblPrice.Font = New System.Drawing.Font("Segoe UI Semibold", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblPrice.ForeColor = System.Drawing.Color.Aquamarine
        Me.lblPrice.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.lblPrice.Location = New System.Drawing.Point(187, 269)
        Me.lblPrice.Name = "lblPrice"
        Me.lblPrice.Size = New System.Drawing.Size(89, 39)
        Me.lblPrice.TabIndex = 110
        Me.lblPrice.Text = "PRICE : "
        Me.lblPrice.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lblStatus
        '
        Me.lblStatus.BackColor = System.Drawing.Color.Transparent
        Me.lblStatus.Font = New System.Drawing.Font("Segoe UI Semibold", 10.0!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle))
        Me.lblStatus.ForeColor = System.Drawing.Color.Aquamarine
        Me.lblStatus.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.lblStatus.Location = New System.Drawing.Point(186, 230)
        Me.lblStatus.Name = "lblStatus"
        Me.lblStatus.Size = New System.Drawing.Size(173, 39)
        Me.lblStatus.TabIndex = 109
        Me.lblStatus.Text = "STATUS"
        Me.lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lblProductName
        '
        Me.lblProductName.BackColor = System.Drawing.Color.Transparent
        Me.lblProductName.Font = New System.Drawing.Font("Segoe UI Semibold", 12.0!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblProductName.ForeColor = System.Drawing.Color.Aquamarine
        Me.lblProductName.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.lblProductName.Location = New System.Drawing.Point(186, 191)
        Me.lblProductName.Name = "lblProductName"
        Me.lblProductName.Size = New System.Drawing.Size(173, 39)
        Me.lblProductName.TabIndex = 108
        Me.lblProductName.Text = "PRODUCT NAME"
        Me.lblProductName.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'picProductImage
        '
        Me.picProductImage.BackColor = System.Drawing.Color.Transparent
        Me.picProductImage.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.picProductImage.Location = New System.Drawing.Point(41, 191)
        Me.picProductImage.Name = "picProductImage"
        Me.picProductImage.Size = New System.Drawing.Size(120, 120)
        Me.picProductImage.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.picProductImage.TabIndex = 107
        Me.picProductImage.TabStop = False
        '
        'ProductID
        '
        Me.ProductID.HeaderText = "ProductID"
        Me.ProductID.MinimumWidth = 6
        Me.ProductID.Name = "ProductID"
        Me.ProductID.ReadOnly = True
        Me.ProductID.Width = 125
        '
        'ItemName
        '
        Me.ItemName.HeaderText = "ItemName"
        Me.ItemName.MinimumWidth = 6
        Me.ItemName.Name = "ItemName"
        Me.ItemName.ReadOnly = True
        Me.ItemName.Width = 125
        '
        'Status
        '
        Me.Status.HeaderText = "Status"
        Me.Status.MinimumWidth = 6
        Me.Status.Name = "Status"
        Me.Status.ReadOnly = True
        Me.Status.Width = 125
        '
        'Price
        '
        Me.Price.HeaderText = "Price"
        Me.Price.MinimumWidth = 6
        Me.Price.Name = "Price"
        Me.Price.ReadOnly = True
        Me.Price.Width = 125
        '
        'ProductImage
        '
        Me.ProductImage.HeaderText = "ProductImage"
        Me.ProductImage.MinimumWidth = 6
        Me.ProductImage.Name = "ProductImage"
        Me.ProductImage.ReadOnly = True
        Me.ProductImage.Visible = False
        Me.ProductImage.Width = 125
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
        Me.btnRemove.Location = New System.Drawing.Point(460, 228)
        Me.btnRemove.Name = "btnRemove"
        Me.btnRemove.Size = New System.Drawing.Size(124, 43)
        Me.btnRemove.TabIndex = 111
        Me.btnRemove.Text = "REMOVE"
        Me.btnRemove.UseVisualStyleBackColor = False
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.Color.Aquamarine
        Me.Panel1.Location = New System.Drawing.Point(662, 188)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(3, 532)
        Me.Panel1.TabIndex = 112
        '
        'Label1
        '
        Me.Label1.BackColor = System.Drawing.Color.Transparent
        Me.Label1.Font = New System.Drawing.Font("Impact", 20.0!, System.Drawing.FontStyle.Italic)
        Me.Label1.ForeColor = System.Drawing.Color.Aquamarine
        Me.Label1.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.Label1.Location = New System.Drawing.Point(866, 152)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(300, 78)
        Me.Label1.TabIndex = 113
        Me.Label1.Text = "ADD NEW PRODUCT"
        '
        'Label2
        '
        Me.Label2.BackColor = System.Drawing.Color.Transparent
        Me.Label2.Font = New System.Drawing.Font("Segoe UI Semibold", 10.0!, System.Drawing.FontStyle.Bold)
        Me.Label2.ForeColor = System.Drawing.Color.Aquamarine
        Me.Label2.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.Label2.Location = New System.Drawing.Point(717, 445)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(173, 39)
        Me.Label2.TabIndex = 114
        Me.Label2.Text = "Product Name :"
        Me.Label2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'Label4
        '
        Me.Label4.BackColor = System.Drawing.Color.Transparent
        Me.Label4.Font = New System.Drawing.Font("Segoe UI Semibold", 10.0!, System.Drawing.FontStyle.Bold)
        Me.Label4.ForeColor = System.Drawing.Color.Aquamarine
        Me.Label4.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.Label4.Location = New System.Drawing.Point(717, 494)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(137, 39)
        Me.Label4.TabIndex = 115
        Me.Label4.Text = "Price (RM) :"
        Me.Label4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'picNewProductImage
        '
        Me.picNewProductImage.BackColor = System.Drawing.Color.Transparent
        Me.picNewProductImage.BackgroundImage = Global.PHANTOMS.My.Resources.Resources.Add_A_picture
        Me.picNewProductImage.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.picNewProductImage.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.picNewProductImage.Cursor = System.Windows.Forms.Cursors.Hand
        Me.picNewProductImage.Location = New System.Drawing.Point(942, 228)
        Me.picNewProductImage.Name = "picNewProductImage"
        Me.picNewProductImage.Size = New System.Drawing.Size(120, 120)
        Me.picNewProductImage.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.picNewProductImage.TabIndex = 116
        Me.picNewProductImage.TabStop = False
        '
        'Label5
        '
        Me.Label5.BackColor = System.Drawing.Color.Transparent
        Me.Label5.Font = New System.Drawing.Font("Segoe UI Semibold", 10.0!, System.Drawing.FontStyle.Bold)
        Me.Label5.ForeColor = System.Drawing.Color.Aquamarine
        Me.Label5.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.Label5.Location = New System.Drawing.Point(893, 351)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(231, 39)
        Me.Label5.TabIndex = 117
        Me.Label5.Text = "Upload Product Picture"
        Me.Label5.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'txtProductName
        '
        Me.txtProductName.BackColor = System.Drawing.Color.Black
        Me.txtProductName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtProductName.Font = New System.Drawing.Font("Segoe UI", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtProductName.ForeColor = System.Drawing.Color.FromArgb(CType(CType(154, Byte), Integer), CType(CType(248, Byte), Integer), CType(CType(220, Byte), Integer))
        Me.txtProductName.Location = New System.Drawing.Point(873, 454)
        Me.txtProductName.Multiline = True
        Me.txtProductName.Name = "txtProductName"
        Me.txtProductName.Size = New System.Drawing.Size(225, 28)
        Me.txtProductName.TabIndex = 118
        '
        'nudPrice
        '
        Me.nudPrice.BackColor = System.Drawing.Color.Black
        Me.nudPrice.DecimalPlaces = 2
        Me.nudPrice.Font = New System.Drawing.Font("Segoe UI Semibold", 10.0!, System.Drawing.FontStyle.Bold)
        Me.nudPrice.ForeColor = System.Drawing.Color.Aquamarine
        Me.nudPrice.Location = New System.Drawing.Point(873, 503)
        Me.nudPrice.Minimum = New Decimal(New Integer() {1, 0, 0, 0})
        Me.nudPrice.Name = "nudPrice"
        Me.nudPrice.Size = New System.Drawing.Size(120, 30)
        Me.nudPrice.TabIndex = 132
        Me.nudPrice.Value = New Decimal(New Integer() {1, 0, 0, 0})
        '
        'btnAddNewProduct
        '
        Me.btnAddNewProduct.BackColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(35, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.btnAddNewProduct.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom
        Me.btnAddNewProduct.FlatAppearance.BorderColor = System.Drawing.Color.White
        Me.btnAddNewProduct.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(CType(CType(13, Byte), Integer), CType(CType(113, Byte), Integer), CType(CType(75, Byte), Integer))
        Me.btnAddNewProduct.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnAddNewProduct.Font = New System.Drawing.Font("Impact", 9.0!)
        Me.btnAddNewProduct.ForeColor = System.Drawing.Color.White
        Me.btnAddNewProduct.Location = New System.Drawing.Point(929, 571)
        Me.btnAddNewProduct.Name = "btnAddNewProduct"
        Me.btnAddNewProduct.Size = New System.Drawing.Size(133, 43)
        Me.btnAddNewProduct.TabIndex = 133
        Me.btnAddNewProduct.Text = "ADD"
        Me.btnAddNewProduct.UseVisualStyleBackColor = False
        '
        'ofdUploadImage
        '
        Me.ofdUploadImage.FileName = "OpenFileDialog1"
        Me.ofdUploadImage.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp"
        '
        'frmManageShop
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackgroundImage = Global.PHANTOMS.My.Resources.Resources.wallpaper_12
        Me.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.ClientSize = New System.Drawing.Size(1298, 751)
        Me.Controls.Add(Me.btnAddNewProduct)
        Me.Controls.Add(Me.nudPrice)
        Me.Controls.Add(Me.txtProductName)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.picNewProductImage)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.btnRemove)
        Me.Controls.Add(Me.lblPrice)
        Me.Controls.Add(Me.lblStatus)
        Me.Controls.Add(Me.lblProductName)
        Me.Controls.Add(Me.picProductImage)
        Me.Controls.Add(Me.dgvShopProduct)
        Me.Controls.Add(Me.Label3)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.MaximizeBox = False
        Me.Name = "frmManageShop"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "MANAGE SHOP"
        CType(Me.dgvShopProduct, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.picProductImage, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.picNewProductImage, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.nudPrice, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Label3 As Label
    Friend WithEvents dgvShopProduct As DataGridView
    Friend WithEvents lblPrice As Label
    Friend WithEvents lblStatus As Label
    Friend WithEvents lblProductName As Label
    Friend WithEvents picProductImage As PictureBox
    Friend WithEvents ProductID As DataGridViewTextBoxColumn
    Friend WithEvents ItemName As DataGridViewTextBoxColumn
    Friend WithEvents Status As DataGridViewTextBoxColumn
    Friend WithEvents Price As DataGridViewTextBoxColumn
    Friend WithEvents ProductImage As DataGridViewTextBoxColumn
    Friend WithEvents btnRemove As Button
    Friend WithEvents Panel1 As Panel
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents picNewProductImage As PictureBox
    Friend WithEvents Label5 As Label
    Friend WithEvents txtProductName As TextBox
    Friend WithEvents nudPrice As NumericUpDown
    Friend WithEvents btnAddNewProduct As Button
    Friend WithEvents ofdUploadImage As OpenFileDialog
End Class
