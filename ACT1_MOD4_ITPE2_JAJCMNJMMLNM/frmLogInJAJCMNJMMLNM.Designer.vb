<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmLogInJAJCMNJMMLNM
    Inherits System.Windows.Forms.Form

    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
        Try
            If components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    Private components As System.ComponentModel.IContainer

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.lblTitleJAJCMNJMMLNM = New System.Windows.Forms.Label()
        Me.lblUserIDJAJCMNJMMLNM = New System.Windows.Forms.Label()
        Me.lblPassJAJCMNJMMLNM = New System.Windows.Forms.Label()
        Me.txtUserIDJAJCMNJMMLNM = New System.Windows.Forms.TextBox()
        Me.txtPassJAJCMNJMMLNM = New System.Windows.Forms.TextBox()
        Me.cmdLogInJAJCMNJMMLNM = New System.Windows.Forms.Button()
        Me.cmdCancelJAJCMNJMMLNM = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'lblTitleJAJCMNJMMLNM
        '
        Me.lblTitleJAJCMNJMMLNM.Font = New System.Drawing.Font("Segoe UI", 14.0!, System.Drawing.FontStyle.Bold)
        Me.lblTitleJAJCMNJMMLNM.Location = New System.Drawing.Point(20, 18)
        Me.lblTitleJAJCMNJMMLNM.Name = "lblTitleJAJCMNJMMLNM"
        Me.lblTitleJAJCMNJMMLNM.Size = New System.Drawing.Size(320, 32)
        Me.lblTitleJAJCMNJMMLNM.TabIndex = 0
        Me.lblTitleJAJCMNJMMLNM.Text = "User Log-In"
        Me.lblTitleJAJCMNJMMLNM.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lblUserIDJAJCMNJMMLNM
        '
        Me.lblUserIDJAJCMNJMMLNM.AutoSize = True
        Me.lblUserIDJAJCMNJMMLNM.Location = New System.Drawing.Point(35, 75)
        Me.lblUserIDJAJCMNJMMLNM.Name = "lblUserIDJAJCMNJMMLNM"
        Me.lblUserIDJAJCMNJMMLNM.Size = New System.Drawing.Size(52, 15)
        Me.lblUserIDJAJCMNJMMLNM.TabIndex = 1
        Me.lblUserIDJAJCMNJMMLNM.Text = "User ID:"
        '
        'lblPassJAJCMNJMMLNM
        '
        Me.lblPassJAJCMNJMMLNM.AutoSize = True
        Me.lblPassJAJCMNJMMLNM.Location = New System.Drawing.Point(35, 113)
        Me.lblPassJAJCMNJMMLNM.Name = "lblPassJAJCMNJMMLNM"
        Me.lblPassJAJCMNJMMLNM.Size = New System.Drawing.Size(60, 15)
        Me.lblPassJAJCMNJMMLNM.TabIndex = 3
        Me.lblPassJAJCMNJMMLNM.Text = "Password:"
        '
        'txtUserIDJAJCMNJMMLNM
        '
        Me.txtUserIDJAJCMNJMMLNM.Location = New System.Drawing.Point(110, 71)
        Me.txtUserIDJAJCMNJMMLNM.Name = "txtUserIDJAJCMNJMMLNM"
        Me.txtUserIDJAJCMNJMMLNM.Size = New System.Drawing.Size(205, 23)
        Me.txtUserIDJAJCMNJMMLNM.TabIndex = 2
        '
        'txtPassJAJCMNJMMLNM
        '
        Me.txtPassJAJCMNJMMLNM.Location = New System.Drawing.Point(110, 109)
        Me.txtPassJAJCMNJMMLNM.Name = "txtPassJAJCMNJMMLNM"
        Me.txtPassJAJCMNJMMLNM.PasswordChar = "*"c
        Me.txtPassJAJCMNJMMLNM.Size = New System.Drawing.Size(205, 23)
        Me.txtPassJAJCMNJMMLNM.TabIndex = 4
        '
        'cmdLogInJAJCMNJMMLNM
        '
        Me.cmdLogInJAJCMNJMMLNM.Location = New System.Drawing.Point(110, 154)
        Me.cmdLogInJAJCMNJMMLNM.Name = "cmdLogInJAJCMNJMMLNM"
        Me.cmdLogInJAJCMNJMMLNM.Size = New System.Drawing.Size(96, 32)
        Me.cmdLogInJAJCMNJMMLNM.TabIndex = 5
        Me.cmdLogInJAJCMNJMMLNM.Text = "Log-In"
        Me.cmdLogInJAJCMNJMMLNM.UseVisualStyleBackColor = True
        '
        'cmdCancelJAJCMNJMMLNM
        '
        Me.cmdCancelJAJCMNJMMLNM.Location = New System.Drawing.Point(219, 154)
        Me.cmdCancelJAJCMNJMMLNM.Name = "cmdCancelJAJCMNJMMLNM"
        Me.cmdCancelJAJCMNJMMLNM.Size = New System.Drawing.Size(96, 32)
        Me.cmdCancelJAJCMNJMMLNM.TabIndex = 6
        Me.cmdCancelJAJCMNJMMLNM.Text = "Cancel"
        Me.cmdCancelJAJCMNJMMLNM.UseVisualStyleBackColor = True
        '
        'frmLogInJAJCMNJMMLNM
        '
        Me.AcceptButton = Me.cmdLogInJAJCMNJMMLNM
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.CancelButton = Me.cmdCancelJAJCMNJMMLNM
        Me.ClientSize = New System.Drawing.Size(360, 215)
        Me.Controls.Add(Me.cmdCancelJAJCMNJMMLNM)
        Me.Controls.Add(Me.cmdLogInJAJCMNJMMLNM)
        Me.Controls.Add(Me.txtPassJAJCMNJMMLNM)
        Me.Controls.Add(Me.lblPassJAJCMNJMMLNM)
        Me.Controls.Add(Me.txtUserIDJAJCMNJMMLNM)
        Me.Controls.Add(Me.lblUserIDJAJCMNJMMLNM)
        Me.Controls.Add(Me.lblTitleJAJCMNJMMLNM)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "frmLogInJAJCMNJMMLNM"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Log-In"
        Me.ResumeLayout(False)
        Me.PerformLayout()
    End Sub

    Friend WithEvents lblTitleJAJCMNJMMLNM As Label
    Friend WithEvents lblUserIDJAJCMNJMMLNM As Label
    Friend WithEvents lblPassJAJCMNJMMLNM As Label
    Friend WithEvents txtUserIDJAJCMNJMMLNM As TextBox
    Friend WithEvents txtPassJAJCMNJMMLNM As TextBox
    Friend WithEvents cmdLogInJAJCMNJMMLNM As Button
    Friend WithEvents cmdCancelJAJCMNJMMLNM As Button
End Class
