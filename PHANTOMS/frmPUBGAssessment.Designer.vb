<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmPUBGAssessment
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmPUBGAssessment))
        Me.btnStartAssessment = New System.Windows.Forms.Button()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.GroupBox1.SuspendLayout()
        Me.SuspendLayout()
        '
        'btnStartAssessment
        '
        Me.btnStartAssessment.BackColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(35, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.btnStartAssessment.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom
        Me.btnStartAssessment.FlatAppearance.BorderColor = System.Drawing.Color.White
        Me.btnStartAssessment.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(CType(CType(13, Byte), Integer), CType(CType(113, Byte), Integer), CType(CType(75, Byte), Integer))
        Me.btnStartAssessment.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnStartAssessment.Font = New System.Drawing.Font("Impact", 9.0!)
        Me.btnStartAssessment.ForeColor = System.Drawing.Color.White
        Me.btnStartAssessment.Location = New System.Drawing.Point(503, 540)
        Me.btnStartAssessment.Name = "btnStartAssessment"
        Me.btnStartAssessment.Size = New System.Drawing.Size(179, 43)
        Me.btnStartAssessment.TabIndex = 51
        Me.btnStartAssessment.Text = "START ASSESSMENT"
        Me.btnStartAssessment.UseVisualStyleBackColor = False
        '
        'Label3
        '
        Me.Label3.BackColor = System.Drawing.Color.Transparent
        Me.Label3.Font = New System.Drawing.Font("Impact", 36.0!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.ForeColor = System.Drawing.Color.Aquamarine
        Me.Label3.ImageAlign = System.Drawing.ContentAlignment.TopCenter
        Me.Label3.Location = New System.Drawing.Point(424, 56)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(343, 81)
        Me.Label3.TabIndex = 49
        Me.Label3.Text = "ASSESSMENT"
        '
        'GroupBox1
        '
        Me.GroupBox1.BackColor = System.Drawing.Color.Transparent
        Me.GroupBox1.Controls.Add(Me.Label1)
        Me.GroupBox1.Font = New System.Drawing.Font("Impact", 13.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupBox1.ForeColor = System.Drawing.Color.Aquamarine
        Me.GroupBox1.Location = New System.Drawing.Point(181, 198)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(841, 301)
        Me.GroupBox1.TabIndex = 50
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "INSTRUCTIONS"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Segoe UI Semibold", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(15, 51)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(804, 209)
        Me.Label1.TabIndex = 29
        Me.Label1.Text = resources.GetString("Label1.Text")
        '
        'frmPUBGAssessment
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackgroundImage = Global.PHANTOMS.My.Resources.Resources.wallpaper_9
        Me.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.ClientSize = New System.Drawing.Size(1199, 678)
        Me.Controls.Add(Me.btnStartAssessment)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.GroupBox1)
        Me.Name = "frmPUBGAssessment"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "frmPUBGAssessment"
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents btnStartAssessment As Button
    Friend WithEvents Label3 As Label
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents Label1 As Label
End Class
