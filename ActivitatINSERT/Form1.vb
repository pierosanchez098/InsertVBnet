Imports MySql.Data.MySqlClient

Public Class Form1

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        CarregarJocs()
        CarregarUsuaris()
        cmbPuntuacio.Value = 5
    End Sub

    Private Sub CarregarJocs()
        cmbJoc.Items.Clear()
        Using conn = DatabaseConfig.GetConnection()
            conn.Open()
            Dim cmd As New MySqlCommand("SELECT id, titol FROM jocs ORDER BY titol", conn)
            Using reader = cmd.ExecuteReader()
                While reader.Read()
                    cmbJoc.Items.Add(New With {.Id = CInt(reader("id")), .Text = reader("titol").ToString()})
                End While
            End Using
        End Using
        cmbJoc.DisplayMember = "Text"
        cmbJoc.ValueMember = "Id"
        If cmbJoc.Items.Count > 0 Then cmbJoc.SelectedIndex = 0
    End Sub

    Private Sub CarregarUsuaris()
        cmbUsuari.Items.Clear()
        Using conn = DatabaseConfig.GetConnection()
            conn.Open()
            Dim cmd As New MySqlCommand("SELECT id, nom FROM usuaris ORDER BY nom", conn)
            Using reader = cmd.ExecuteReader()
                While reader.Read()
                    cmbUsuari.Items.Add(New With {.Id = CInt(reader("id")), .Text = reader("nom").ToString()})
                End While
            End Using
        End Using
        cmbUsuari.DisplayMember = "Text"
        cmbUsuari.ValueMember = "Id"
        If cmbUsuari.Items.Count > 0 Then cmbUsuari.SelectedIndex = 0
    End Sub

    Private Sub btnEnviar_Click(sender As Object, e As EventArgs) Handles btnEnviar.Click
        If cmbJoc.SelectedItem Is Nothing Or cmbUsuari.SelectedItem Is Nothing Then
            MessageBox.Show("Has de seleccionar joc i usuari.")
            Return
        End If

        Dim jocId As Integer = cmbJoc.SelectedItem.Id
        Dim usuariId As Integer = cmbUsuari.SelectedItem.Id
        Dim puntuacio As Integer = CInt(cmbPuntuacio.Value)
        Dim comentari As String = txtComentari.Text.Trim()

        Dim resultat = ClaseValoracions.InserirValoració(jocId, usuariId, puntuacio, comentari)

        If resultat > 0 Then
            lblResultat.Text = "Valoració inserida"
            lblResultat.ForeColor = Color.Green
            txtComentari.Clear()
        Else
            lblResultat.Text = "Error al inserir."
            lblResultat.ForeColor = Color.Red
        End If
    End Sub

End Class