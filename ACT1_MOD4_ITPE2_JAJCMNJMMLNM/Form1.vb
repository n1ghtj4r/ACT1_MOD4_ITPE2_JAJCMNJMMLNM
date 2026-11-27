Imports System.Drawing.Printing
Imports MySqlConnector

Public Class frmUserJAJCMNJMMLNM
    Private ReadOnly strJAJCMNJMMLNMConnection As String = "Server=127.0.0.1;Port=3306;Database=db_act1_mod4_jajcmnjmmlnm;Uid=root;Pwd=123456;"
    Private strJAJCMNJMMLNMMode As String = ""

    Private Sub frmUserJAJCMNJMMLNM_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        burahinJAJCMNJMMLNM()
        refreshJAJCMNJMMLNM()
    End Sub

    Private Sub cmdJAJCMNJMMLNMAdd_Click(sender As Object, e As EventArgs) Handles cmdJAJCMNJMMLNMAdd.Click
        pwedeJAJCMNJMMLNM(True)
        burahinJAJCMNJMMLNM()
        strJAJCMNJMMLNMMode = "ADD"
        cmdJAJCMNJMMLNMSave.Enabled = True
        cmdJAJCMNJMMLNMEdit.Enabled = False
        cmdJAJCMNJMMLNMDelete.Enabled = False
        txtJAJCMNJMMLNMUserID.Text = susunodJAJCMNJMMLNMUserID()
        txtJAJCMNJMMLNMLastName.Focus()
    End Sub

    Private Sub cmdJAJCMNJMMLNMSave_Click(sender As Object, e As EventArgs) Handles cmdJAJCMNJMMLNMSave.Click
        If Not dipwedeJAJCMNJMMLNM() Then
            Return
        End If

        Try
            Using conJAJCMNJMMLNM As New MySqlConnection(strJAJCMNJMMLNMConnection)
                conJAJCMNJMMLNM.Open()
                If strJAJCMNJMMLNMMode = "ADD" Then
                    Dim sqlJAJCMNJMMLNM As String = "INSERT INTO tbluser (User_ID, Last_Name, First_Name, Middle_Name, Password) VALUES (@UserID,@LastName,@FirstName,@MiddleName,@Password)"
                    Using cmdJAJCMNJMMLNM As New MySqlCommand(sqlJAJCMNJMMLNM, conJAJCMNJMMLNM)
                        AddJAJCMNJMMLNMParameters(cmdJAJCMNJMMLNM)
                        cmdJAJCMNJMMLNM.ExecuteNonQuery()
                    End Using
                    MessageBox.Show("Record saved successfully.", "JAJCMNJMMLNM", MessageBoxButtons.OK, MessageBoxIcon.Information)
                ElseIf strJAJCMNJMMLNMMode = "EDIT" Then
                    Dim sqlJAJCMNJMMLNM As String = "UPDATE tbluser SET Last_Name=@LastName, First_Name=@FirstName, Middle_Name=@MiddleName, Password=@Password WHERE User_ID=@UserID"
                    Using cmdJAJCMNJMMLNM As New MySqlCommand(sqlJAJCMNJMMLNM, conJAJCMNJMMLNM)
                        AddJAJCMNJMMLNMParameters(cmdJAJCMNJMMLNM)
                        cmdJAJCMNJMMLNM.ExecuteNonQuery()
                    End Using
                    MessageBox.Show("Record updated successfully.", "JAJCMNJMMLNM", MessageBoxButtons.OK, MessageBoxIcon.Information)
                End If
            End Using
            refreshJAJCMNJMMLNM()
            burahinJAJCMNJMMLNM()
        Catch exJAJCMNJMMLNM As MySqlException
            MessageBox.Show("Database error: " & exJAJCMNJMMLNM.Message, "JAJCMNJMMLNM", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub cmdJAJCMNJMMLNMEdit_Click(sender As Object, e As EventArgs) Handles cmdJAJCMNJMMLNMEdit.Click
        strJAJCMNJMMLNMMode = "EDIT"
        pwedeJAJCMNJMMLNM(True)
        txtJAJCMNJMMLNMUserID.Enabled = False
        cmdJAJCMNJMMLNMSave.Enabled = True
        cmdJAJCMNJMMLNMDelete.Enabled = False
        txtJAJCMNJMMLNMLastName.Focus()
    End Sub

    Private Sub cmdJAJCMNJMMLNMDelete_Click(sender As Object, e As EventArgs) Handles cmdJAJCMNJMMLNMDelete.Click
        If String.IsNullOrWhiteSpace(txtJAJCMNJMMLNMUserID.Text) Then
            Return
        End If
        If MessageBox.Show("Delete this record?", "JAJCMNJMMLNM", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
            Try
                Using conJAJCMNJMMLNM As New MySqlConnection(strJAJCMNJMMLNMConnection)
                    conJAJCMNJMMLNM.Open()
                    Dim sqlJAJCMNJMMLNM As String = "DELETE FROM tbluser WHERE User_ID=@UserID"
                    Using cmdJAJCMNJMMLNM As New MySqlCommand(sqlJAJCMNJMMLNM, conJAJCMNJMMLNM)
                        cmdJAJCMNJMMLNM.Parameters.AddWithValue("@UserID", txtJAJCMNJMMLNMUserID.Text)
                        cmdJAJCMNJMMLNM.ExecuteNonQuery()
                    End Using
                End Using
                refreshJAJCMNJMMLNM()
                burahinJAJCMNJMMLNM()
            Catch exJAJCMNJMMLNM As MySqlException
                MessageBox.Show("Database error: " & exJAJCMNJMMLNM.Message, "JAJCMNJMMLNM", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End If
    End Sub

    Private Sub cmdJAJCMNJMMLNMClear_Click(sender As Object, e As EventArgs) Handles cmdJAJCMNJMMLNMClear.Click
        burahinJAJCMNJMMLNM()
    End Sub

    Private Sub cmdJAJCMNJMMLNMRefresh_Click(sender As Object, e As EventArgs) Handles cmdJAJCMNJMMLNMRefresh.Click
        refreshJAJCMNJMMLNM()
    End Sub

    Private Sub txtJAJCMNJMMLNMSearch_TextChanged(sender As Object, e As EventArgs) Handles txtJAJCMNJMMLNMSearch.TextChanged
        Try
            Using conJAJCMNJMMLNM As New MySqlConnection(strJAJCMNJMMLNMConnection)
                conJAJCMNJMMLNM.Open()
                Dim sqlJAJCMNJMMLNM As String = "SELECT User_ID, Last_Name, First_Name, Middle_Name FROM tbluser WHERE Last_Name LIKE @Search ORDER BY Last_Name, First_Name"
                Using daJAJCMNJMMLNM As New MySqlDataAdapter(sqlJAJCMNJMMLNM, conJAJCMNJMMLNM)
                    daJAJCMNJMMLNM.SelectCommand.Parameters.AddWithValue("@Search", txtJAJCMNJMMLNMSearch.Text.Trim() & "%")
                    Dim dtJAJCMNJMMLNM As New DataTable()
                    daJAJCMNJMMLNM.Fill(dtJAJCMNJMMLNM)
                    dtJAJCMNJMMLNMUser.DataSource = dtJAJCMNJMMLNM
                End Using
            End Using
        Catch exJAJCMNJMMLNM As MySqlException
            dtJAJCMNJMMLNMUser.DataSource = Nothing
        End Try
    End Sub

    Private Sub dtJAJCMNJMMLNMUser_RowHeaderMouseClick(sender As Object, e As DataGridViewCellMouseEventArgs) Handles dtJAJCMNJMMLNMUser.RowHeaderMouseClick
        If e.RowIndex < 0 Then
            Return
        End If
        Dim rowJAJCMNJMMLNM As DataGridViewRow = dtJAJCMNJMMLNMUser.Rows(e.RowIndex)
        txtJAJCMNJMMLNMUserID.Text = rowJAJCMNJMMLNM.Cells("User_ID").Value?.ToString()
        txtJAJCMNJMMLNMLastName.Text = rowJAJCMNJMMLNM.Cells("Last_Name").Value?.ToString()
        txtJAJCMNJMMLNMFirstName.Text = rowJAJCMNJMMLNM.Cells("First_Name").Value?.ToString()
        txtJAJCMNJMMLNMMiddleName.Text = rowJAJCMNJMMLNM.Cells("Middle_Name").Value?.ToString()

        Try
            Using conJAJCMNJMMLNM As New MySqlConnection(strJAJCMNJMMLNMConnection)
                conJAJCMNJMMLNM.Open()
                Using cmdJAJCMNJMMLNM As New MySqlCommand("SELECT Password FROM tbluser WHERE User_ID=@UserID", conJAJCMNJMMLNM)
                    cmdJAJCMNJMMLNM.Parameters.AddWithValue("@UserID", txtJAJCMNJMMLNMUserID.Text)
                    txtJAJCMNJMMLNMPassword.Text = Convert.ToString(cmdJAJCMNJMMLNM.ExecuteScalar())
                    txtJAJCMNJMMLNMRetype.Text = txtJAJCMNJMMLNMPassword.Text
                End Using
            End Using
        Catch exJAJCMNJMMLNM As MySqlException
            MessageBox.Show("Database error: " & exJAJCMNJMMLNM.Message, "JAJCMNJMMLNM", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try

        pwedeJAJCMNJMMLNM(False)
        cmdJAJCMNJMMLNMEdit.Enabled = True
        cmdJAJCMNJMMLNMDelete.Enabled = True
        cmdJAJCMNJMMLNMSave.Enabled = False
    End Sub

    Private Sub cmdJAJCMNJMMLNMPrint_Click(sender As Object, e As EventArgs) Handles cmdJAJCMNJMMLNMPrint.Click
        Using pdJAJCMNJMMLNM As New PrintDocument()
            AddHandler pdJAJCMNJMMLNM.PrintPage, AddressOf PrintJAJCMNJMMLNMPage
            Using dlgJAJCMNJMMLNM As New PrintDialog With {.Document = pdJAJCMNJMMLNM}
                If dlgJAJCMNJMMLNM.ShowDialog() = DialogResult.OK Then
                    pdJAJCMNJMMLNM.Print()
                End If
            End Using
        End Using
    End Sub

    Private Sub PrintJAJCMNJMMLNMPage(sender As Object, e As PrintPageEventArgs)
        Dim fontJAJCMNJMMLNM As New Font("Arial", 10)
        Dim yJAJCMNJMMLNM As Integer = 40
        e.Graphics.DrawString("User Records - JAJCMNJMMLNM", New Font("Arial", 14, FontStyle.Bold), Brushes.Black, 40, yJAJCMNJMMLNM)
        yJAJCMNJMMLNM += 35
        For Each rowJAJCMNJMMLNM As DataGridViewRow In dtJAJCMNJMMLNMUser.Rows
            If Not rowJAJCMNJMMLNM.IsNewRow Then
                e.Graphics.DrawString(String.Join(" | ", rowJAJCMNJMMLNM.Cells.Cast(Of DataGridViewCell).Select(Function(cJAJCMNJMMLNM) Convert.ToString(cJAJCMNJMMLNM.Value))), fontJAJCMNJMMLNM, Brushes.Black, 40, yJAJCMNJMMLNM)
                yJAJCMNJMMLNM += 22
            End If
        Next
    End Sub

    Private Sub AddJAJCMNJMMLNMParameters(cmdJAJCMNJMMLNM As MySqlCommand)
        cmdJAJCMNJMMLNM.Parameters.AddWithValue("@UserID", txtJAJCMNJMMLNMUserID.Text.Trim())
        cmdJAJCMNJMMLNM.Parameters.AddWithValue("@LastName", txtJAJCMNJMMLNMLastName.Text.Trim())
        cmdJAJCMNJMMLNM.Parameters.AddWithValue("@FirstName", txtJAJCMNJMMLNMFirstName.Text.Trim())
        cmdJAJCMNJMMLNM.Parameters.AddWithValue("@MiddleName", txtJAJCMNJMMLNMMiddleName.Text.Trim())
        cmdJAJCMNJMMLNM.Parameters.AddWithValue("@Password", txtJAJCMNJMMLNMPassword.Text)
    End Sub

    Private Sub pwedeJAJCMNJMMLNM(pwedeJAJCMNJMMLNM As Boolean)
        txtJAJCMNJMMLNMLastName.Enabled = pwedeJAJCMNJMMLNM
        txtJAJCMNJMMLNMFirstName.Enabled = pwedeJAJCMNJMMLNM
        txtJAJCMNJMMLNMMiddleName.Enabled = pwedeJAJCMNJMMLNM
        txtJAJCMNJMMLNMPassword.Enabled = pwedeJAJCMNJMMLNM
        txtJAJCMNJMMLNMRetype.Enabled = pwedeJAJCMNJMMLNM
    End Sub

    Private Function dipwedeJAJCMNJMMLNM() As Boolean
        If String.IsNullOrWhiteSpace(txtJAJCMNJMMLNMLastName.Text) OrElse
           String.IsNullOrWhiteSpace(txtJAJCMNJMMLNMFirstName.Text) OrElse
           String.IsNullOrWhiteSpace(txtJAJCMNJMMLNMMiddleName.Text) OrElse
           String.IsNullOrWhiteSpace(txtJAJCMNJMMLNMPassword.Text) Then
            MessageBox.Show("Please complete all fields.", "JAJCMNJMMLNM", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return False
        End If
        If txtJAJCMNJMMLNMPassword.Text <> txtJAJCMNJMMLNMRetype.Text Then
            MessageBox.Show("Password and retype password do not match.", "JAJCMNJMMLNM", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return False
        End If
        Return True
    End Function

    Private Sub burahinJAJCMNJMMLNM()
        strJAJCMNJMMLNMMode = ""
        txtJAJCMNJMMLNMUserID.Clear()
        txtJAJCMNJMMLNMLastName.Clear()
        txtJAJCMNJMMLNMFirstName.Clear()
        txtJAJCMNJMMLNMMiddleName.Clear()
        txtJAJCMNJMMLNMPassword.Clear()
        txtJAJCMNJMMLNMRetype.Clear()
        pwedeJAJCMNJMMLNM(False)
        cmdJAJCMNJMMLNMSave.Enabled = False
        cmdJAJCMNJMMLNMEdit.Enabled = False
        cmdJAJCMNJMMLNMDelete.Enabled = False
        cmdJAJCMNJMMLNMAdd.Enabled = True
    End Sub

    Private Sub refreshJAJCMNJMMLNM()
        Try
            Using conJAJCMNJMMLNM As New MySqlConnection(strJAJCMNJMMLNMConnection)
                conJAJCMNJMMLNM.Open()
                Dim sqlJAJCMNJMMLNM As String = "SELECT User_ID, Last_Name, First_Name, Middle_Name FROM tbluser ORDER BY User_ID"
                Using daJAJCMNJMMLNM As New MySqlDataAdapter(sqlJAJCMNJMMLNM, conJAJCMNJMMLNM)
                    Dim dtJAJCMNJMMLNM As New DataTable()
                    daJAJCMNJMMLNM.Fill(dtJAJCMNJMMLNM)
                    dtJAJCMNJMMLNMUser.DataSource = dtJAJCMNJMMLNM
                End Using
            End Using
        Catch exJAJCMNJMMLNM As MySqlException
            MessageBox.Show("Cannot connect to MySQL: " & exJAJCMNJMMLNM.Message,
                            "JAJCMNJMMLNM", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Function susunodJAJCMNJMMLNMUserID() As String
        Try
            Using conJAJCMNJMMLNM As New MySqlConnection(strJAJCMNJMMLNMConnection)
                conJAJCMNJMMLNM.Open()
                Using cmdJAJCMNJMMLNM As New MySqlCommand("SELECT COALESCE(MAX(CAST(User_ID AS UNSIGNED)), 0) + 1 FROM tbluser", conJAJCMNJMMLNM)
                    Return Convert.ToInt64(cmdJAJCMNJMMLNM.ExecuteScalar()).ToString("00000")
                End Using
            End Using
        Catch exJAJCMNJMMLNM As MySqlException
            Return "00001"
        End Try
    End Function
End Class
