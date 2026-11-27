<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmUserJAJCMNJMMLNM
    Inherits System.Windows.Forms.Form

    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    Private components As System.ComponentModel.IContainer

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.txtJAJCMNJMMLNMUserID = New System.Windows.Forms.TextBox()
        Me.txtJAJCMNJMMLNMLastName = New System.Windows.Forms.TextBox()
        Me.txtJAJCMNJMMLNMFirstName = New System.Windows.Forms.TextBox()
        Me.txtJAJCMNJMMLNMMiddleName = New System.Windows.Forms.TextBox()
        Me.txtJAJCMNJMMLNMPassword = New System.Windows.Forms.TextBox()
        Me.txtJAJCMNJMMLNMRetype = New System.Windows.Forms.TextBox()
        Me.txtJAJCMNJMMLNMSearch = New System.Windows.Forms.TextBox()
        Me.cmdJAJCMNJMMLNMAdd = New System.Windows.Forms.Button()
        Me.cmdJAJCMNJMMLNMSave = New System.Windows.Forms.Button()
        Me.cmdJAJCMNJMMLNMEdit = New System.Windows.Forms.Button()
        Me.cmdJAJCMNJMMLNMDelete = New System.Windows.Forms.Button()
        Me.cmdJAJCMNJMMLNMClear = New System.Windows.Forms.Button()
        Me.cmdJAJCMNJMMLNMRefresh = New System.Windows.Forms.Button()
        Me.cmdJAJCMNJMMLNMPrint = New System.Windows.Forms.Button()
        Me.dtJAJCMNJMMLNMUser = New System.Windows.Forms.DataGridView()
        Me.lblJAJCMNJMMLNMUserID = New System.Windows.Forms.Label()
        Me.lblJAJCMNJMMLNMLastName = New System.Windows.Forms.Label()
        Me.lblJAJCMNJMMLNMFirstName = New System.Windows.Forms.Label()
        Me.lblJAJCMNJMMLNMMiddleName = New System.Windows.Forms.Label()
        Me.lblJAJCMNJMMLNMPassword = New System.Windows.Forms.Label()
        Me.lblJAJCMNJMMLNMRetype = New System.Windows.Forms.Label()
        Me.lblJAJCMNJMMLNMSearch = New System.Windows.Forms.Label()
        Me.lblJAJCMNJMMLNMTitle = New System.Windows.Forms.Label()
        CType(Me.dtJAJCMNJMMLNMUser, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()

        Me.lblJAJCMNJMMLNMTitle.AutoSize = False
        Me.lblJAJCMNJMMLNMTitle.Location = New System.Drawing.Point(0, 10)
        Me.lblJAJCMNJMMLNMTitle.Size = New System.Drawing.Size(820, 24)
        Me.lblJAJCMNJMMLNMTitle.Text = "User Information"
        Me.lblJAJCMNJMMLNMTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter

        Me.lblJAJCMNJMMLNMUserID.AutoSize = True
        Me.lblJAJCMNJMMLNMUserID.Location = New System.Drawing.Point(20, 48)
        Me.lblJAJCMNJMMLNMUserID.Text = "User ID:"
        Me.txtJAJCMNJMMLNMUserID.Location = New System.Drawing.Point(95, 44)
        Me.txtJAJCMNJMMLNMUserID.Size = New System.Drawing.Size(120, 23)
        Me.txtJAJCMNJMMLNMUserID.Enabled = False

        Me.lblJAJCMNJMMLNMLastName.AutoSize = True
        Me.lblJAJCMNJMMLNMLastName.Location = New System.Drawing.Point(20, 78)
        Me.lblJAJCMNJMMLNMLastName.Text = "Last Name:"
        Me.txtJAJCMNJMMLNMLastName.Location = New System.Drawing.Point(95, 74)
        Me.txtJAJCMNJMMLNMLastName.Size = New System.Drawing.Size(150, 23)
        Me.txtJAJCMNJMMLNMLastName.Enabled = False

        Me.lblJAJCMNJMMLNMFirstName.AutoSize = True
        Me.lblJAJCMNJMMLNMFirstName.Location = New System.Drawing.Point(265, 78)
        Me.lblJAJCMNJMMLNMFirstName.Text = "First Name:"
        Me.txtJAJCMNJMMLNMFirstName.Location = New System.Drawing.Point(340, 74)
        Me.txtJAJCMNJMMLNMFirstName.Size = New System.Drawing.Size(150, 23)
        Me.txtJAJCMNJMMLNMFirstName.Enabled = False

        Me.lblJAJCMNJMMLNMMiddleName.AutoSize = True
        Me.lblJAJCMNJMMLNMMiddleName.Location = New System.Drawing.Point(510, 78)
        Me.lblJAJCMNJMMLNMMiddleName.Text = "Middle Name:"
        Me.txtJAJCMNJMMLNMMiddleName.Location = New System.Drawing.Point(600, 74)
        Me.txtJAJCMNJMMLNMMiddleName.Size = New System.Drawing.Size(180, 23)
        Me.txtJAJCMNJMMLNMMiddleName.Enabled = False

        Me.lblJAJCMNJMMLNMPassword.AutoSize = True
        Me.lblJAJCMNJMMLNMPassword.Location = New System.Drawing.Point(20, 108)
        Me.lblJAJCMNJMMLNMPassword.Text = "Password:"
        Me.txtJAJCMNJMMLNMPassword.Location = New System.Drawing.Point(95, 104)
        Me.txtJAJCMNJMMLNMPassword.Size = New System.Drawing.Size(150, 23)
        Me.txtJAJCMNJMMLNMPassword.Enabled = False
        Me.txtJAJCMNJMMLNMPassword.PasswordChar = "*"c

        Me.lblJAJCMNJMMLNMRetype.AutoSize = True
        Me.lblJAJCMNJMMLNMRetype.Location = New System.Drawing.Point(265, 108)
        Me.lblJAJCMNJMMLNMRetype.Text = "Retype-Password:"
        Me.txtJAJCMNJMMLNMRetype.Location = New System.Drawing.Point(375, 104)
        Me.txtJAJCMNJMMLNMRetype.Size = New System.Drawing.Size(150, 23)
        Me.txtJAJCMNJMMLNMRetype.Enabled = False
        Me.txtJAJCMNJMMLNMRetype.PasswordChar = "*"c

        Me.cmdJAJCMNJMMLNMAdd.Location = New System.Drawing.Point(20, 140)
        Me.cmdJAJCMNJMMLNMAdd.Size = New System.Drawing.Size(110, 32)
        Me.cmdJAJCMNJMMLNMAdd.Text = "Add Record"
        Me.cmdJAJCMNJMMLNMSave.Location = New System.Drawing.Point(145, 140)
        Me.cmdJAJCMNJMMLNMSave.Size = New System.Drawing.Size(110, 32)
        Me.cmdJAJCMNJMMLNMSave.Text = "Save Record"
        Me.cmdJAJCMNJMMLNMSave.Enabled = False
        Me.cmdJAJCMNJMMLNMEdit.Location = New System.Drawing.Point(270, 140)
        Me.cmdJAJCMNJMMLNMEdit.Size = New System.Drawing.Size(110, 32)
        Me.cmdJAJCMNJMMLNMEdit.Text = "Edit Record"
        Me.cmdJAJCMNJMMLNMEdit.Enabled = False
        Me.cmdJAJCMNJMMLNMDelete.Location = New System.Drawing.Point(395, 140)
        Me.cmdJAJCMNJMMLNMDelete.Size = New System.Drawing.Size(110, 32)
        Me.cmdJAJCMNJMMLNMDelete.Text = "Delete Record"
        Me.cmdJAJCMNJMMLNMDelete.Enabled = False
        Me.cmdJAJCMNJMMLNMClear.Location = New System.Drawing.Point(520, 140)
        Me.cmdJAJCMNJMMLNMClear.Size = New System.Drawing.Size(110, 32)
        Me.cmdJAJCMNJMMLNMClear.Text = "Clear Record"

        Me.lblJAJCMNJMMLNMSearch.AutoSize = True
        Me.lblJAJCMNJMMLNMSearch.Location = New System.Drawing.Point(20, 376)
        Me.lblJAJCMNJMMLNMSearch.Text = "Last Name:"
        Me.txtJAJCMNJMMLNMSearch.Location = New System.Drawing.Point(95, 372)
        Me.txtJAJCMNJMMLNMSearch.Size = New System.Drawing.Size(150, 23)

        Me.cmdJAJCMNJMMLNMRefresh.Location = New System.Drawing.Point(520, 370)
        Me.cmdJAJCMNJMMLNMRefresh.Size = New System.Drawing.Size(110, 32)
        Me.cmdJAJCMNJMMLNMRefresh.Text = "Refresh Table"
        Me.cmdJAJCMNJMMLNMPrint.Location = New System.Drawing.Point(645, 370)
        Me.cmdJAJCMNJMMLNMPrint.Size = New System.Drawing.Size(110, 32)
        Me.cmdJAJCMNJMMLNMPrint.Text = "Print Records"

        Me.dtJAJCMNJMMLNMUser.Location = New System.Drawing.Point(20, 185)
        Me.dtJAJCMNJMMLNMUser.Size = New System.Drawing.Size(780, 175)
        Me.dtJAJCMNJMMLNMUser.ReadOnly = True
        Me.dtJAJCMNJMMLNMUser.AllowUserToAddRows = False
        Me.dtJAJCMNJMMLNMUser.AllowUserToDeleteRows = False
        Me.dtJAJCMNJMMLNMUser.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        Me.dtJAJCMNJMMLNMUser.MultiSelect = False
        Me.dtJAJCMNJMMLNMUser.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill

        Me.ClientSize = New System.Drawing.Size(820, 415)
        Me.MinimizeBox = False
        Me.MaximizeBox = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "ACT1_MOD4_ITPE2_JAJCMNJMMLNM"
        Me.Controls.AddRange(New System.Windows.Forms.Control() {
            Me.lblJAJCMNJMMLNMTitle,
            Me.lblJAJCMNJMMLNMUserID, Me.txtJAJCMNJMMLNMUserID,
            Me.lblJAJCMNJMMLNMLastName, Me.txtJAJCMNJMMLNMLastName,
            Me.lblJAJCMNJMMLNMFirstName, Me.txtJAJCMNJMMLNMFirstName,
            Me.lblJAJCMNJMMLNMMiddleName, Me.txtJAJCMNJMMLNMMiddleName,
            Me.lblJAJCMNJMMLNMPassword, Me.txtJAJCMNJMMLNMPassword,
            Me.lblJAJCMNJMMLNMRetype, Me.txtJAJCMNJMMLNMRetype,
            Me.cmdJAJCMNJMMLNMAdd, Me.cmdJAJCMNJMMLNMSave, Me.cmdJAJCMNJMMLNMEdit,
            Me.cmdJAJCMNJMMLNMDelete, Me.cmdJAJCMNJMMLNMClear,
            Me.cmdJAJCMNJMMLNMRefresh, Me.cmdJAJCMNJMMLNMPrint,
            Me.lblJAJCMNJMMLNMSearch, Me.txtJAJCMNJMMLNMSearch,
            Me.dtJAJCMNJMMLNMUser})
        CType(Me.dtJAJCMNJMMLNMUser, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()
    End Sub

    Friend WithEvents txtJAJCMNJMMLNMUserID As TextBox
    Friend WithEvents txtJAJCMNJMMLNMLastName As TextBox
    Friend WithEvents txtJAJCMNJMMLNMFirstName As TextBox
    Friend WithEvents txtJAJCMNJMMLNMMiddleName As TextBox
    Friend WithEvents txtJAJCMNJMMLNMPassword As TextBox
    Friend WithEvents txtJAJCMNJMMLNMRetype As TextBox
    Friend WithEvents txtJAJCMNJMMLNMSearch As TextBox
    Friend WithEvents cmdJAJCMNJMMLNMAdd As Button
    Friend WithEvents cmdJAJCMNJMMLNMSave As Button
    Friend WithEvents cmdJAJCMNJMMLNMEdit As Button
    Friend WithEvents cmdJAJCMNJMMLNMDelete As Button
    Friend WithEvents cmdJAJCMNJMMLNMClear As Button
    Friend WithEvents cmdJAJCMNJMMLNMRefresh As Button
    Friend WithEvents cmdJAJCMNJMMLNMPrint As Button
    Friend WithEvents dtJAJCMNJMMLNMUser As DataGridView
    Friend WithEvents lblJAJCMNJMMLNMUserID As Label
    Friend WithEvents lblJAJCMNJMMLNMLastName As Label
    Friend WithEvents lblJAJCMNJMMLNMFirstName As Label
    Friend WithEvents lblJAJCMNJMMLNMMiddleName As Label
    Friend WithEvents lblJAJCMNJMMLNMPassword As Label
    Friend WithEvents lblJAJCMNJMMLNMRetype As Label
    Friend WithEvents lblJAJCMNJMMLNMSearch As Label
    Friend WithEvents lblJAJCMNJMMLNMTitle As Label
End Class
