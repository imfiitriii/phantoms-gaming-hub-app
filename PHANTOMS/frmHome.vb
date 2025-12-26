Public Class frmHome
    Dim newsImages As New List(Of Image)
    Dim currentNewsIndex As Integer = 0

    Private Sub LoadNewsImages()
        newsImages.Clear() ' Clear the list of news images
        conn.Open()
        Dim cmd As New OleDb.OleDbCommand("SELECT NewsImage FROM News", conn)
        Dim reader = cmd.ExecuteReader()
        While reader.Read()
            If Not IsDBNull(reader("NewsImage")) Then
                Dim imgData As Byte() = CType(reader("NewsImage"), Byte())
                Using ms As New IO.MemoryStream(imgData) ' Convert the byte array to an Image
                    newsImages.Add(Image.FromStream(ms))
                End Using
            End If
        End While

        conn.Close()

    End Sub
    Private Sub Button10_Click(sender As Object, e As EventArgs) Handles btnMore.Click
        frmMainMenu.LoadPage(frmGameCommunity)
    End Sub

    Private Sub Button8_Click(sender As Object, e As EventArgs) Handles btnMobileLegends.Click
        frmGameCommunity.LoadGameCommunity(frmMobileLegends)
    End Sub

    Private Sub Button7_Click(sender As Object, e As EventArgs) Handles btnPUBG.Click
        frmGameCommunity.LoadGameCommunity(frmPUBG)
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles btnGetStarted.Click
        frmPHANTOMSGUIDE.ShowDialog()
    End Sub

    Private Sub frmHome_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        timerNews.Start()
        LoadNewsImages() ' Load news images when the form loads
        picNews.Image = newsImages(currentNewsIndex)
    End Sub

    Private Sub timerNews_Tick(sender As Object, e As EventArgs) Handles timerNews.Tick
        currentNewsIndex += 1 ' Increment the index to show the next image
        If currentNewsIndex >= newsImages.Count Then
            currentNewsIndex = 0 ' Reset to the first image if we reach the end
        End If
        picNews.Image = newsImages(currentNewsIndex)

    End Sub
End Class