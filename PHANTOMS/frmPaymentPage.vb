Imports System.Data.OleDb

Public Class frmPaymentPage
    Friend price As Double
    Friend confirmPayment As Boolean = False
    Dim Coins As Integer = 0

    Private Sub frmPaymentPage_Load(sender As Object, e As EventArgs) Handles MyBase.Shown
        lblPrice.Text = "RM " & price.ToString("F2")
    End Sub

    Private Sub btnConfirm_Click(sender As Object, e As EventArgs) Handles btnConfirm.Click
        confirmPayment = True
        btnUseCoins.Enabled = True
        Dim totalcmd As New OleDbCommand("UPDATE TotalRevenue SET Total = Total + ? WHERE ID = 3", conn)
        totalcmd.Parameters.AddWithValue("?", CDbl((lblPrice.Text).Trim().Replace("RM", ""))) ' Add the price to the total revenue
        If conn.State = ConnectionState.Open Then conn.Close() ' Ensure the connection is closed before opening it
        conn.Open()
        totalcmd.ExecuteNonQuery() ' Execute the command to update the total revenue
        conn.Close() ' Close the connection after executing the command
        Me.Close()
    End Sub

    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        btnUseCoins.Enabled = True
        Me.Close()
    End Sub

    Private Sub frmPaymentPage_Load_1(sender As Object, e As EventArgs) Handles MyBase.Shown
        ' ' Update the label to show the new coin balance
        Dim getCoinsCmd As New OleDbCommand("SELECT PhantomsCoins FROM Users WHERE UserID = ?", conn) ' ' Prepare the SQL command to get coins
        getCoinsCmd.Parameters.AddWithValue("?", LoggedInUserID) '
        Try
            If conn.State = ConnectionState.Open Then conn.Close() ' Ensure the connection is closed before opening it
            conn.Open()
            Dim reader As OleDbDataReader = getCoinsCmd.ExecuteReader()
            If reader.HasRows Then
                reader.Read()
                Coins = reader("PhantomsCoins").ToString()
                lblMyCoins.Text = Coins.ToString()
                If Coins <= 0 Then
                    btnUseCoins.Enabled = False
                End If
            End If
            reader.Close()
            conn.Close()
        Catch ex As Exception
            MessageBox.Show("Error retrieving coins: " & ex.Message)
            If conn.State = ConnectionState.Open Then conn.Close()
        End Try
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles btnUseCoins.Click
        Dim response As MsgBoxResult = MsgBox("Do you want to use all your PHANTOMS Coins to pay for this product?" & vbNewLine & $"Price discount : {price - Coins / 100}", MsgBoxStyle.YesNo, "Confirm Payment")
        If response = MsgBoxResult.Yes Then
            Dim updateCoinsCmd As New OleDbCommand("UPDATE Users SET PhantomsCoins = 0 WHERE UserID = ?", conn)
            updateCoinsCmd.Parameters.AddWithValue("?", LoggedInUserID)
            Try
                conn.Open()
                If updateCoinsCmd.ExecuteNonQuery() > 0 Then
                    MsgBox("You have successfully used all your PHANTOMS Coins.", MsgBoxStyle.Information)
                    lblPrice.Text = "RM " & (price - Coins / 100).ToString("F2")
                    lblMyCoins.Text = "0" ' Update the label to show 0 coins after using them
                    Coins = 0
                    frmMainMenu.lblMyCoins.Text = "0" ' Update the main menu label to show 0 coins
                    btnUseCoins.Enabled = False
                Else
                    MsgBox("Failed to use PHANTOMS Coins. Please try again later.", MsgBoxStyle.Critical)
                End If
            Catch ex As Exception
                MessageBox.Show("Error using coins: " & ex.Message)
            Finally
                If conn.State = ConnectionState.Open Then conn.Close()
            End Try
        End If
    End Sub


End Class