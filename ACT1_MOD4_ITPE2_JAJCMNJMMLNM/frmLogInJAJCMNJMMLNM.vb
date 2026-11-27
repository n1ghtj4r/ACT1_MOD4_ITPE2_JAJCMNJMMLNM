Imports MySqlConnector

Public Class frmLogInJAJCMNJMMLNM

    Private Sub cmdLogInJAJCMNJMMLNM_Click(senderJAJCMNJMMLNM As Object, eJAJCMNJMMLNM As EventArgs) Handles cmdLogInJAJCMNJMMLNM.Click
        Dim strUserIDJAJCMNJMMLNM As String = txtUserIDJAJCMNJMMLNM.Text.Trim()
        Dim strPasswordJAJCMNJMMLNM As String = txtPassJAJCMNJMMLNM.Text.Trim()

        If strUserIDJAJCMNJMMLNM.Length = 0 OrElse strPasswordJAJCMNJMMLNM.Length = 0 Then
            MessageBox.Show("Enter both your User ID and Password.", "Log-In", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Try
            Dim bolUserIDFoundJAJCMNJMMLNM As Boolean = False
            Dim bolLoginValidJAJCMNJMMLNM As Boolean = False

            Using conJAJCMNJMMLNM As MySqlConnection = OpenJAJCMNJMMLNMConnection()
                Const strQueryJAJCMNJMMLNM As String = "SELECT Password, Last_Name, First_Name, Middle_Name FROM tbluser WHERE TRIM(CAST(User_ID AS CHAR)) = @uid LIMIT 1"

                Using cmdJAJCMNJMMLNM As New MySqlCommand(strQueryJAJCMNJMMLNM, conJAJCMNJMMLNM)
                    cmdJAJCMNJMMLNM.Parameters.Add("@uid", MySqlDbType.VarChar).Value = strUserIDJAJCMNJMMLNM

                    Using readerJAJCMNJMMLNM As MySqlDataReader = cmdJAJCMNJMMLNM.ExecuteReader()
                        If readerJAJCMNJMMLNM.Read() Then
                            bolUserIDFoundJAJCMNJMMLNM = True
                            Dim strStoredPasswordJAJCMNJMMLNM As String = Convert.ToString(readerJAJCMNJMMLNM("Password")).Trim()

                            If String.Equals(strStoredPasswordJAJCMNJMMLNM, strPasswordJAJCMNJMMLNM, StringComparison.Ordinal) Then
                                bolLoginValidJAJCMNJMMLNM = True
                                strUserJAJCMNJMMLNM = String.Join(" ", {
                                    Convert.ToString(readerJAJCMNJMMLNM("Last_Name")).Trim(),
                                    Convert.ToString(readerJAJCMNJMMLNM("First_Name")).Trim(),
                                    Convert.ToString(readerJAJCMNJMMLNM("Middle_Name")).Trim()
                                }.Where(Function(strPartJAJCMNJMMLNM) strPartJAJCMNJMMLNM.Length > 0))
                            End If
                        End If
                    End Using
                End Using
            End Using

            If Not bolLoginValidJAJCMNJMMLNM Then
                Dim strLoginMessageJAJCMNJMMLNM As String = If(
                    bolUserIDFoundJAJCMNJMMLNM,
                    "User ID found, but the password does not match the saved value.",
                    "User ID not found in db_act1_mod4_jajcmnjmmlnm.tbluser. Check that the ID is exactly 003 or 004.")
                MessageBox.Show(strLoginMessageJAJCMNJMMLNM, "Log-In", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                txtPassJAJCMNJMMLNM.Clear()
                txtPassJAJCMNJMMLNM.Focus()
                Return
            End If

            AddHandler frmUserJAJCMNJMMLNM.FormClosed, AddressOf frmUserJAJCMNJMMLNM_FormClosed
            Hide()
            frmUserJAJCMNJMMLNM.Show()
        Catch exJAJCMNJMMLNM As MySqlException
            MessageBox.Show("Unable to verify your login: " & exJAJCMNJMMLNM.Message,
                            "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub cmdCancelJAJCMNJMMLNM_Click(senderJAJCMNJMMLNM As Object, eJAJCMNJMMLNM As EventArgs) Handles cmdCancelJAJCMNJMMLNM.Click
        Close()
    End Sub

    Private Sub frmUserJAJCMNJMMLNM_FormClosed(senderJAJCMNJMMLNM As Object, eJAJCMNJMMLNM As FormClosedEventArgs)
        Close()
    End Sub

    Private Sub frmLogInJAJCMNJMMLNM_Shown(senderJAJCMNJMMLNM As Object, eJAJCMNJMMLNM As EventArgs) Handles MyBase.Shown
        txtUserIDJAJCMNJMMLNM.Focus()
    End Sub

End Class
