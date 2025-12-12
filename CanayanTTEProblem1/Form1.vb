Imports MySql.Data.MySqlClient

Public Class Form1
    Dim conn As MySqlConnection
    Dim COMMAND As MySqlCommand
    Private Sub Buttonconnectsql_Click(sender As Object, e As EventArgs) Handles Buttonconnectsql.Click
        conn = New MySqlConnection
        conn.ConnectionString = "server=localhost; userid=root; password=root; database=musicstudio_db"

        Try
            conn.Open()
            MessageBox.Show("Connected")
        Catch ex As Exception
            MessageBox.Show(ex.Message)
            conn.Close()
        End Try

    End Sub

    Private Sub ButtonAdd_Click(sender As Object, e As EventArgs) Handles ButtonAdd.Click
        Dim query As String = "INSERT INTO tracks_tbl (title, artist, genre, duration) VALUES (@title, @artist, @genre, @duration)"
        Try
            Using conn As New MySqlConnection("server=localhost; userid=root; password=root; database=musicstudio_db")
                conn.Open()
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@title", TextBoxTrackTitle.Text)
                    cmd.Parameters.AddWithValue("@artist", TextBoxArtist.Text)
                    cmd.Parameters.AddWithValue("@genre", ComboBoxGenre.Text)
                    cmd.Parameters.AddWithValue("@duration", Convert.ToInt32(TextBoxDuration.Text))
                    cmd.ExecuteNonQuery()
                    TextBoxTrackTitle.Clear()
                    TextBoxArtist.Clear()
                    TextBoxDuration.Clear()
                    MessageBox.Show("Record Inserted Successfully")
                End Using
            End Using
        Catch ex As Exception
            MsgBox(ex.Message)
        Catch ex As FormatException
            MessageBox.Show("please input a number on duration")

        End Try

    End Sub

    Private Sub ButtonLoad_Click(sender As Object, e As EventArgs) Handles ButtonLoad.Click
        LoadData()
    End Sub

    Private Sub LoadData()
        Dim query As String = "SELECT * FROM musicstudio_db.tracks_tbl;"
        Try
            Using conn As New MySqlConnection("server=localhost; userid=root; password=root; database=musicstudio_db")
                Dim adapter As New MySqlDataAdapter(query, conn)
                Dim table As New DataTable()
                adapter.Fill(table)
                DataGridView1.DataSource = table
            End Using
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub
    Private Sub DataGridView1_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellClick

        Try
            If e.RowIndex >= 0 Then
                Dim row As DataGridViewRow = DataGridView1.Rows(e.RowIndex)

                TextBoxTrackTitle.Text = row.Cells("title").Value.ToString()
                TextBoxArtist.Text = row.Cells("artist").Value.ToString()
                ComboBoxGenre.Text = row.Cells("genre").Value.ToString()
                TextBoxDuration.Text = row.Cells("duration").Value.ToString()
            End If

        Catch ex As Exception
            MsgBox(ex.Message)
        End Try

    End Sub
    Private Sub ButtonUpdate_Click(sender As Object, e As EventArgs) Handles ButtonUpdate.Click
        If DataGridView1.CurrentRow Is Nothing Then
            MsgBox("Please select a row first.")
            Exit Sub
        End If

        Dim selectedID As Integer = DataGridView1.CurrentRow.Cells("id").Value

        Dim query As String = "UPDATE tracks_tbl SET title=@title, artist=@artist, genre=@genre, duration=@duration WHERE id=@id"

        Try
            Using conn As New MySqlConnection("server=localhost; userid=root; password=root; database=musicstudio_db")
                conn.Open()
                Using cmd As New MySqlCommand(query, conn)

                    cmd.Parameters.AddWithValue("@id", selectedID)
                    cmd.Parameters.AddWithValue("@title", TextBoxTrackTitle.Text)
                    cmd.Parameters.AddWithValue("@artist", TextBoxArtist.Text)
                    cmd.Parameters.AddWithValue("@genre", ComboBoxGenre.Text)
                    cmd.Parameters.AddWithValue("@duration", Convert.ToInt32(TextBoxDuration.Text))

                    cmd.ExecuteNonQuery()
                    MessageBox.Show("Record Updated Successfully")
                    TextBoxTrackTitle.Clear()
                    TextBoxArtist.Clear()
                    TextBoxDuration.Clear()
                End Using
            End Using
        Catch ex As Exception
            MsgBox(ex.Message)
        Catch ex As FormatException
            MessageBox.Show("please input a number on duration")
        End Try

        LoadData()
    End Sub

    Private Sub ButtonDelete_Click(sender As Object, e As EventArgs) Handles ButtonDelete.Click
        If DataGridView1.CurrentRow Is Nothing Then
            MsgBox("there is no item left")
            Exit Sub
        End If

        Dim selectedID As Integer = DataGridView1.CurrentRow.Cells("id").Value

        Dim query As String = "DELETE FROM tracks_tbl WHERE id=@id"

        Try
            Using conn As New MySqlConnection("server=localhost; userid=root; password=root; database=musicstudio_db")
                conn.Open()
                Using cmd As New MySqlCommand(query, conn)

                    cmd.Parameters.AddWithValue("@id", selectedID)
                    cmd.ExecuteNonQuery()

                    MessageBox.Show("Record Deleted Successfully")

                    TextBoxTrackTitle.Clear()
                    TextBoxArtist.Clear()
                    TextBoxDuration.Clear()
                End Using
            End Using
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
        LoadData()
    End Sub

    Private Sub Label4_Click(sender As Object, e As EventArgs) Handles Label4.Click

    End Sub

    Private Sub Label1_Click(sender As Object, e As EventArgs) Handles Label1.Click

    End Sub
End Class
