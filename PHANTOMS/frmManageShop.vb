Imports System.Data.OleDb

Public Class frmManageShop
    Private Sub LoadShopProducts(Optional searchUsername As String = "")
        dgvShopProduct.Rows.Clear()


        Dim searchSql As String = "SELECT * FROM ShopProduct" ' Select all relevant fields from the Users table
        If searchUsername <> "" Then
            searchSql &= " WHERE ProductName LIKE ?" ' Add a WHERE clause to filter by username
        End If

        Dim searchcmd As New OleDbCommand(searchSql, conn)
        If searchUsername <> "" Then
            searchcmd.Parameters.AddWithValue("?", "%" & searchUsername & "%")
        End If

        Dim sql As String = "SELECT * FROM ShopProduct"
        Dim cmd As New OleDb.OleDbCommand(sql, conn)
        conn.Open()
        Dim reader = cmd.ExecuteReader()
        While reader.Read()
            dgvShopProduct.Rows.Add(reader("ProductID"), reader("ProductName"), reader("Status"), reader("Price"), reader("ProductImage"))
        End While
        conn.Close()
    End Sub

    Private Sub frmManageShop_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadShopProducts()
    End Sub

    Private Sub dgvShopProduct_SelectionChanged(sender As Object, e As EventArgs) Handles dgvShopProduct.SelectionChanged
        If dgvShopProduct.SelectedRows.Count = 0 Then Exit Sub

        Dim row = dgvShopProduct.SelectedRows(0)

        lblProductName.Text = row.Cells("ItemName").Value.ToString()
        lblPrice.Text = "Price : " & row.Cells("Price").Value.ToString()
        lblStatus.Text = row.Cells("Status").Value.ToString()

        ' Load product image
        Dim picData = TryCast(row.Cells("ProductImage").Value, Byte())
        If picData IsNot Nothing Then
            Using ms As New IO.MemoryStream(picData)
                picProductImage.Image = Image.FromStream(ms)
            End Using
        Else
            picProductImage.Image = Nothing
        End If
    End Sub

    Private Sub btnRemove_Click(sender As Object, e As EventArgs) Handles btnRemove.Click
        If dgvShopProduct.SelectedRows.Count = 0 Then
            MessageBox.Show("Please select a product to remove.")
            Exit Sub
        End If

        Dim productID As Integer = dgvShopProduct.SelectedRows(0).Cells("ProductID").Value

        If MessageBox.Show("Are you sure you want to remove this Product?", "Confirm", MessageBoxButtons.YesNo) = DialogResult.Yes Then
            Dim sql As String = "DELETE FROM ShopProduct WHERE ProductID = ?"

            Dim cmd As New OleDbCommand(sql, conn)
            cmd.Parameters.AddWithValue("?", productID)
            conn.Open()
            cmd.ExecuteNonQuery()
            conn.Close()
            MessageBox.Show("Product removed.")
            LoadShopProducts()
            ' Clear the details display
            lblProductName.Text = "N/A"
            lblPrice.Text = "Price : N/A"
            lblStatus.Text = "Status : N/A"
            picProductImage.Image = Nothing
        End If
    End Sub

    Private Sub btnAddNewProduct_Click(sender As Object, e As EventArgs) Handles btnAddNewProduct.Click
        If txtProductName.Text = "" Then
            MessageBox.Show("Please enter a product name.")
            Exit Sub
        End If
        If picNewProductImage.Image Is Nothing Then
            MessageBox.Show("Please select a product image.")
            Exit Sub
        End If
        Dim response As DialogResult = MessageBox.Show("Are you sure you want to add this product?", "Confirm", MessageBoxButtons.YesNo)
        If response = DialogResult.No Then
            Exit Sub
        End If
        Dim sql As String = "INSERT INTO ShopProduct (ProductName, Status, Price, ProductImage) VALUES (?, ?, ?, ?)"
        Dim cmd As New OleDbCommand(sql, conn)
        cmd.Parameters.AddWithValue("?", txtProductName.Text)
        cmd.Parameters.AddWithValue("?", "Available")
        cmd.Parameters.AddWithValue("?", nudPrice.Value)
        Dim imgbyte As Byte()
        Using ms As New IO.MemoryStream() ' Convert the image to a byte array
            picNewProductImage.Image.Save(ms, System.Drawing.Imaging.ImageFormat.Png)
            imgbyte = ms.ToArray()
        End Using
        cmd.Parameters.AddWithValue("?", imgbyte) ' Add the image byte array to the command parameters
        conn.Open()
        Try
            cmd.ExecuteNonQuery()
            conn.Close()
            MessageBox.Show("Product added successfully.")
            LoadShopProducts() ' Refresh the product list
            txtProductName.Clear()
            nudPrice.Value = 1
            picNewProductImage.Image = Nothing ' Clear the image after adding
        Catch ex As Exception
            MessageBox.Show("Error adding product: " & ex.Message)
        End Try

    End Sub

    Private Sub picNewProductImage_Click(sender As Object, e As EventArgs) Handles picNewProductImage.Click
        ofdUploadImage.ShowDialog()
        If ofdUploadImage.FileName <> "" Then
            picNewProductImage.Image = Image.FromFile(ofdUploadImage.FileName)
        End If
    End Sub
End Class