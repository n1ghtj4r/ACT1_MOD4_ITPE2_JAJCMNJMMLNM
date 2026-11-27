Imports MySqlConnector

Module ModuleJAJCMNJMMLNM
    Public strJAJCMNJMMLNMConnection As String = "Server=127.0.0.1;Port=3306;Database=db_act1_mod4_jajcmnjmmlnm;Uid=root;Pwd=123456;"

    Public strUserJAJCMNJMMLNM As String = String.Empty

    Public Function OpenJAJCMNJMMLNMConnection() As MySqlConnection
        Dim conJAJCMNJMMLNM As New MySqlConnection(strJAJCMNJMMLNMConnection)
        conJAJCMNJMMLNM.Open()
        Return conJAJCMNJMMLNM
    End Function
End Module
