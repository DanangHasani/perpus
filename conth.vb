Imports System.Security.Cryptography.X509Certificates
Imports System.Windows.Forms.VisualStyles.VisualStyleElement
Imports MySql.Data.MySqlClient
Public Class conth
    Dim conn As New MySqlConnection("server=localhost;port=3306;username=root;password=;database=dbproduk")
    Dim i As Integer
    Dim dr As MySqlDataReader
    Public Sub data_load()
        DataGridView1.Rows.Clear()
        Try
            conn.Open()
            Dim cmd As New MySqlCommand("Select * from produk", conn)
            dr = cmd.ExecuteReader()
            While dr.Read()
                DataGridView1.Rows.Add(dr.Item("id"), dr.Item("nama"),
                                       dr.Item("harga"), dr.Item("stok"))
            End While
            dr.DisposeAsync()
        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            conn.Close()
        End Try
    End Sub
    Public Sub reset()
        TextBox1.Clear()
        TextBox2.Clear()
        TextBox3.Clear()
        TextBox4.Clear()
        TextBox5.Clear() ' Reset kotak pencarian global
        ' Jika ada Button1: Button1.Enabled = True 
        TextBox1.ReadOnly = False
    End Sub
    Public Sub save()
        Try
            conn.Open()
            Dim cmd As New MySqlCommand("insert into produk (id, nama, harga, stok) values (@id, @nama, @harga, @stok)", conn)
            cmd.Parameters.AddWithValue("@id", TextBox1.Text)
            cmd.Parameters.AddWithValue("@nama", TextBox2.Text)
            cmd.Parameters.AddWithValue("@harga", TextBox3.Text)
            cmd.Parameters.AddWithValue("@stok", TextBox4.Text)
            i = cmd.ExecuteNonQuery()
            If i > 0 Then
                MsgBox("Data Berhasil Disimpan")
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            conn.Close()
        End Try
        data_load()
        reset()
    End Sub
    Public Sub ubah()
        Try
            conn.Open()
            Dim cmd As New MySqlCommand("update produk set nama=@nama, harga=@harga, stok=@stok where id=@id", conn)
            cmd.Parameters.AddWithValue("@id", TextBox1.Text)
            cmd.Parameters.AddWithValue("@nama", TextBox2.Text)
            cmd.Parameters.AddWithValue("@harga", TextBox3.Text)
            cmd.Parameters.AddWithValue("@stok", TextBox4.Text)
            i = cmd.ExecuteNonQuery()
            If i > 0 Then
                MsgBox("Data Berhasil Diubah")
            End If
        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            conn.Close()
        End Try
    End Sub
    Public Sub hapus()
        If MessageBox.Show("Yakin Hapus Data?", "Konfirmasi", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
            Try
                conn.Open()
                Dim cmd As New MySqlCommand("delete from produk where id=@id", conn)
                cmd.Parameters.AddWithValue("@id", TextBox1.Text)
                i = cmd.ExecuteNonQuery()
                If i > 0 Then
                    MsgBox("Data Berhasil Dihapus")
                End If
            Catch ex As Exception
                MsgBox(ex.Message)
            Finally
                conn.Close()
            End Try
            data_load()
            reset()
        End If
    End Sub
    Private Sub button1_click(sender As Object, e As EventArgs) Handles Button1.Click
        save()
        data_load()
    End Sub
    Private Sub form4_load(sender As Object, e As EventArgs) Handles MyBase.Load
        data_load()
    End Sub
    Private Sub button3_click(sender As Object, e As EventArgs) Handles Button3.Click
        hapus()
        data_load()
    End Sub
    Private Sub button4_click(sender As Object, e As EventArgs) Handles Button4.Click
        reset()
        data_load()
    End Sub

    Private Sub datagridview1_cellclick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellClick
        TextBox1.Text = DataGridView1.Rows(e.RowIndex).Cells(0).Value.ToString()
        TextBox2.Text = DataGridView1.Rows(e.RowIndex).Cells(1).Value.ToString()
        ComboBox2.Text = DataGridView1.Rows(e.RowIndex).Cells(2).Value.ToString()
        TextBox4.Text = DataGridView1.Rows(e.RowIndex).Cells(3).Value.ToString()
        TextBox5.Text = DataGridView1.Rows(e.RowIndex).Cells(4).Value.ToString()
        Button1.Enabled = False
        TextBox1.ReadOnly = True
    End Sub
    Private Sub TextBox5_TextChanged(sender As Object, e As EventArgs) Handles TextBox5.TextChanged
        DataGridView1.Rows.Clear()
        Try
            conn.Open()
            Dim cmd As New MySqlCommand("Select * from master_produk WHERE ID LIKE '%" & TextBox5.Text & "%' or nama like '%" & TextBox5.Text & "%' or kategori like '%" & TextBox5.Text & "%'", conn)
            dr = cmd.ExecuteReader()
            While dr.Read()
                DataGridView1.Rows.Add(dr.Item("id"), dr.Item("nama"),
                                       dr.Item("kategori"), dr.Item("stok"), dr.Item("harga"))
            End While
            dr.DisposeAsync()
        Catch ex As Exception
            MsgBox(ex.Message)
        Finally
            conn.Close()
        End Try
    End Sub

    Private Sub TextBox3_TextChanged(sender As Object, e As EventArgs) Handles TextBox3.TextChanged

    End Sub
End Class