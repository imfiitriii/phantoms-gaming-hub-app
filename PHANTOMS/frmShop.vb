Imports System.Data.OleDb

Public Class frmShop
    Dim currentPage As Integer = 0
    Dim productPerPage As Integer = 4
    Friend viewedProductPrice As Double = -1

    Dim allRandomProducts As New List(Of DataRow)() 'define a list that stores rows of products(for looping using index)

    Private Sub LoadAllProducts()
        Dim query As String = "SELECT * FROM ShopProduct ORDER BY Rnd(-ProductID)" 'select all team (random order)
        Dim cmd As New OleDbCommand(query, conn)

        Dim dt As New DataTable() 'set a datatable that hold all the teams 
        Dim adapter As New OleDbDataAdapter(cmd)
        adapter.Fill(dt) 'fill the datatable with teams

        allRandomProducts = dt.AsEnumerable().ToList() 'change the dataTable into elements of rows and stored in a list
    End Sub

    Private Sub DisplayProducts()
        Dim startIndex As Integer = currentPage * productPerPage
        Dim endIndex As Integer = Math.Min(startIndex + productPerPage, allRandomProducts.Count)

        For i As Integer = 0 To productPerPage - 1
            Dim productNameLabel As Label = CType(Me.Controls("lblProductName" & (i + 1)), Label)
            Dim productImage As PictureBox = CType(Me.Controls("picProduct" & (i + 1)), PictureBox)
            Dim productStatusLabel As Label = CType(Me.Controls("lblStatus" & (i + 1)), Label)
            Dim productPriceLabel As Label = CType(Me.Controls("lblPrice" & (i + 1)), Label)
            Dim btnBuy As Button = CType(Me.Controls("btnBuyItem" & (i + 1)), Button)

            If startIndex + i < endIndex Then
                Dim productRow As DataRow = allRandomProducts(startIndex + i)
                productNameLabel.Text = productRow("ProductName").ToString()
                productStatusLabel.Text = productRow("Status").ToString()
                productPriceLabel.Text = $"Price: RM {productRow("Price"):F2}"

                If Not IsDBNull(productRow("ProductImage")) Then
                    Dim imageBytes() As Byte = CType(productRow("ProductImage"), Byte())
                    Using ms As New IO.MemoryStream(imageBytes)
                        productImage.Image = Image.FromStream(ms)
                    End Using
                Else
                    productImage.Image = Nothing
                End If
                productImage.Visible = True
                btnBuy.Visible = True
                btnBuy.Tag = productRow("Price") ' Store ProductID in the button's Tag property
            Else
                productNameLabel.Text = ""
                productImage.Visible = False
                productStatusLabel.Text = ""
                productPriceLabel.Text = ""
                btnBuy.Visible = False
                btnBuy.Tag = Nothing ' Clear the Tag if no product is displayed
            End If

            btnPrevious.Enabled = currentPage > 0
            btnNext.Enabled = endIndex < allRandomProducts.Count
        Next
    End Sub

    Private Sub frmShop_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadAllProducts()
        DisplayProducts()
    End Sub

    Private Sub btnNext_Click(sender As Object, e As EventArgs) Handles btnNext.Click
        currentPage += 1
        LoadAllProducts()
        DisplayProducts()
    End Sub

    Private Sub btnPrevious_Click(sender As Object, e As EventArgs) Handles btnPrevious.Click
        If currentPage > 0 Then
            currentPage -= 1
            LoadAllProducts()
            DisplayProducts()
        End If
    End Sub

    Private Sub btnBuyItem2_Click(sender As Object, e As EventArgs) Handles btnBuyItem4.Click, btnBuyItem3.Click, btnBuyItem2.Click, btnBuyItem1.Click
        Dim btn As Button = CType(sender, Button)
        Select Case btn.Name
            Case "btnBuyItem1"
                viewedProductPrice = CDbl(btn.Tag)
            Case "btnBuyItem2"
                viewedProductPrice = CDbl(btn.Tag)
            Case "btnBuyItem3"
                viewedProductPrice = CDbl(btn.Tag)
            Case "btnBuyItem4"
                viewedProductPrice = CDbl(btn.Tag)
        End Select
        frmPaymentPage.price = viewedProductPrice
        frmPaymentPage.ShowDialog()
        If frmPaymentPage.confirmPayment = True Then
            MsgBox("Payment successful! Thank you for your purchase." & vbNewLine & "Item will be sent to your email within 30 minutes.", MsgBoxStyle.Information, "Payment Confirmation")
            frmPaymentPage.confirmPayment = False ' Reset the confirmation flag
        Else
            MsgBox("Payment cancelled.", MsgBoxStyle.Information, "Payment Cancelled")
        End If
    End Sub
End Class