Imports MySql.Data.MySqlClient

Public Class ClaseValoracions

    Public Shared Function InserirValoració(jocId As Integer, usuariId As Integer,
                                            puntuacio As Integer, comentari As String) As Integer
        Using conn As MySqlConnection = DatabaseConfig.GetConnection()
            Try
                conn.Open()
                Dim sql As String = "INSERT INTO valoracions (joc_id, usuari_id, puntuacio, comentari)
                                     VALUES (@jocId, @usuariId, @puntuacio, @comentari)"

                Using cmd As New MySqlCommand(sql, conn)
                    cmd.Parameters.AddWithValue("@jocId", jocId)
                    cmd.Parameters.AddWithValue("@usuariId", usuariId)
                    cmd.Parameters.AddWithValue("@puntuacio", puntuacio)
                    cmd.Parameters.AddWithValue("@comentari", comentari)
                    Return cmd.ExecuteNonQuery()
                End Using
            Catch ex As Exception
                MessageBox.Show("Error de connexió: " & ex.Message)
                Return 0
            End Try
        End Using
    End Function

End Class