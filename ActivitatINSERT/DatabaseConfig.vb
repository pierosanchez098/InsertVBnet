Imports MySql.Data.MySqlClient

Public Class DatabaseConfig
    Private Shared connectionString As String = "Server=localhost;Database=gamestream;Uid=root;Pwd=;Port=3306;Charset=utf8mb4;"

    Public Shared Function GetConnection() As MySqlConnection
        Return New MySqlConnection(connectionString)
    End Function
End Class