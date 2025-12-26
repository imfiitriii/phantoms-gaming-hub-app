Public Class frmPHANTOMSGUIDE
    Private Sub btnDownloadFullGuide_Click(sender As Object, e As EventArgs) Handles btnDownloadFullGuide.Click
        Dim saveDialog As New SaveFileDialog()
        saveDialog.Title = "Save App Guide"
        saveDialog.Filter = "PDF Files (*.pdf)|*.pdf"
        saveDialog.FileName = "PHANTOMSGuide.pdf"

        If saveDialog.ShowDialog() = DialogResult.OK Then
            Try
                ' Save the embedded PDF resource to chosen file path
                My.Computer.FileSystem.WriteAllBytes(saveDialog.FileName, My.Resources.PHANTOMS_Guide, False)
                MessageBox.Show("User guide downloaded successfully!", "Download Complete", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Catch ex As Exception
                MessageBox.Show("Failed to save file: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End If
    End Sub
End Class