Imports System.Security.Cryptography

Public Class frmAdminManageNews
    Dim newsIDs As New List(Of Integer) ' List to store NewsID from the database
    Dim newsImages As New List(Of Image) ' List to store images corresponding to NewsID
    Dim currentIndex As Integer = 0

    Private Sub LoadAllNews() 'Load all news from the database
        newsIDs.Clear() ' Clear the list of news IDs
        newsImages.Clear() ' Clear the list of news images

        conn.Open()
        Dim cmd As New OleDb.OleDbCommand("SELECT NewsID, NewsImage FROM News", conn) ' Query to select NewsID and NewsImage from the News table
        Dim reader = cmd.ExecuteReader()
        While reader.Read() ' Read each record from the database
            newsIDs.Add(CInt(reader("NewsID"))) ' Store the NewsID in the list
            If Not IsDBNull(reader("NewsImage")) Then ' Check if the image is not DBNull
                Dim imgData As Byte() = CType(reader("NewsImage"), Byte())
                Using ms As New IO.MemoryStream(imgData)
                    newsImages.Add(Image.FromStream(ms)) ' Convert the byte array to an Image and add it to the list
                End Using
            End If
        End While
        If newsImages.Count > 0 Then
            picNews.Image = newsImages(currentIndex) ' Display the first image in the PictureBox
        Else
            picNews.Image = Nothing ' If no images, set PictureBox to Nothing
        End If
        conn.Close() ' Close the database connection
        btnNext.Enabled = currentIndex < newsImages.Count - 1 ' Enable the Next button only if there is more than one news item
        btnPrevious.Enabled = currentIndex > 0 ' Enable the Previous button only if there is more than one news item
    End Sub
    Private Sub frmAdminManageNews_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadAllNews() ' Call the method to load all news when the form loads
    End Sub

    Private Sub btnNext_Click(sender As Object, e As EventArgs) Handles btnNext.Click
        currentIndex += 1 ' Move to the next news item
        LoadAllNews() ' Reload all news to refresh the display
    End Sub

    Private Sub btnPrevious_Click(sender As Object, e As EventArgs) Handles btnPrevious.Click
        currentIndex -= 1 ' Move to the previous news item
        LoadAllNews() ' Reload all news to refresh the display
    End Sub

    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        If ofdUploadImage.ShowDialog() = DialogResult.OK Then
            Dim img As Image = Image.FromFile(ofdUploadImage.FileName)
            Dim imgBytes As Byte()
            Using ms As New IO.MemoryStream()
                img.Save(ms, Imaging.ImageFormat.Png)
                imgBytes = ms.ToArray()
            End Using
            conn.Open() ' Open the database connection
            Dim cmd As New OleDb.OleDbCommand("INSERT INTO News (NewsImage) VALUES (?)", conn)
            cmd.Parameters.AddWithValue("?", imgBytes)
            cmd.ExecuteNonQuery()
            MsgBox("News added.")
            conn.Close() ' Close the database connection
            currentIndex = 0
            LoadAllNews()
        End If
    End Sub

    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        If newsIDs.Count = 0 Then
            MessageBox.Show("No news items to delete.")
            Exit Sub
        End If
        Dim newsIDToDelete = newsIDs(currentIndex)
        Dim result = MsgBox("Are you sure you want to delete this news item?", MsgBoxStyle.YesNo + MsgBoxStyle.Question, "Delete News")
        If result = MsgBoxResult.Yes Then
            conn.Open()
            Dim cmd As New OleDb.OleDbCommand("DELETE FROM News WHERE NewsID = ?", conn)
            cmd.Parameters.AddWithValue("?", newsIDToDelete)
            cmd.ExecuteNonQuery()
            conn.Close() ' Close the database connection

            MessageBox.Show("News deleted.")
            If currentIndex >= newsIDs.Count - 1 Then
                currentIndex = newsIDs.Count - 2 ' Adjust index if deleting the last item
            End If
            LoadAllNews()
        End If
    End Sub
End Class