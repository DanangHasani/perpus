Imports MySql.Data.MySqlClient
Imports System.Windows.Forms ' Wajib ada di bagian paling atas
' Hapus Imports System.Security.Cryptography.X509Certificates dan VisualStyles.VisualStyleElement jika tidak terpakai

Public Class Peminjaman ' Menggunakan Public Class Peminjaman

    Dim conn As New MySqlConnection("server=localhost;port=3306;username=root;password=;database=dbpinjam") ' Ganti dbproduk ke dbpinjam
    Dim i As Integer
    Dim dr As MySqlDataReader

    Public Sub data_load()
        ' Gunakan Rows.Clear HANYA jika DataGridView diatur ke Mode Manual
        ' Jika mode ke DataSource, gunakan DataAdapter/DataTable seperti sebelumnya.
        ' Untuk menyamakan dengan gaya kode teman Anda (Rows.Add):
        DataGridView1.Rows.Clear()

        Try
            conn.Open()

            ' Sesuaikan query dan nama kolom: idbuku, judul, nama, idnama (as idpeminjam), tanggalpinjam, tanggalkembali
            Dim cmd As New MySqlCommand("SELECT idbuku, judul, nama, idnama, tanggalpinjam, tanggalkembali FROM master_pinjam", conn)
            dr = cmd.ExecuteReader()

            ' Perhatikan indeks Cells: 0=ID Buku, 1=Judul, 2=Nama Peminjam, 3=ID Peminjam, 4=Tgl Pinjam, 5=Tgl Kembali
            While dr.Read()
                DataGridView1.Rows.Add(dr.Item("idbuku"), dr.Item("judul"),
                                        dr.Item("nama"), dr.Item("idnama"),
                                        dr.Item("tanggalpinjam"), dr.Item("tanggalkembali"))
            End While

            ' Menggunakan dr.Close() dan bukan DisposeAsync()
            dr.Close()

        Catch ex As Exception
            MessageBox.Show("Error Load Data: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)

        Finally
            conn.Close()

        End Try
    End Sub

    ' Mengubah fungsi reset untuk kontrol di form Peminjaman
    Public Sub reset()
        TextBoxIdBuku.Clear() ' Asumsi TextBoxIdBuku (seperti desain Anda)
        TextBoxJudulBuku.Clear() ' Asumsi TextBoxJudulBuku
        TextBoxNamaPeminjam.Clear() ' Asumsi TextBoxNamaPeminjam
        TextBoxIdPeminjam.Clear() ' Asumsi TextBoxIdPeminjam
        DateTimePickerPinjam.Value = DateTime.Now.Date ' Asumsi DateTimePickerPinjam
        DateTimePickerKembali.Value = DateTime.Now.Date ' Asumsi DateTimePickerKembali
        TextBoxCari.Clear() ' Asumsi TextBoxCari (TextBox5)

        ' Mengembalikan status kontrol
        TextBoxIdBuku.ReadOnly = False
        ButtonTambah.Enabled = True ' Asumsi ButtonTambah (Button1)
        ButtonUbah.Enabled = True ' Asumsi ButtonUbah (Button2)
        ButtonHapus.Enabled = True ' Asumsi ButtonHapus (Button3)
    End Sub

    ' Fungsi untuk menyimpan data (Tombol Tambah/Save)
    Public Sub save()
        Try
            conn.Open()
            ' Sesuaikan query INSERT dengan kolom tabel master_pinjam Anda
            Dim cmd As New MySqlCommand("INSERT INTO master_pinjam (idbuku, judul, nama, idnama, tanggalpinjam, tanggalkembali) VALUES (@idbuku, @judul, @nama, @idpeminjam, @tglpinjam, @tglkembali)", conn)

            cmd.Parameters.Clear()
            cmd.Parameters.AddWithValue("@idbuku", TextBoxIdBuku.Text)
            cmd.Parameters.AddWithValue("@judul", TextBoxJudulBuku.Text)
            cmd.Parameters.AddWithValue("@nama", TextBoxNamaPeminjam.Text)
            cmd.Parameters.AddWithValue("@idpeminjam", TextBoxIdPeminjam.Text) ' idnama di database Anda
            cmd.Parameters.AddWithValue("@tglpinjam", DateTimePickerPinjam.Value.ToString("yyyy-MM-dd"))
            cmd.Parameters.AddWithValue("@tglkembali", DateTimePickerKembali.Value.ToString("yyyy-MM-dd"))

            i = cmd.ExecuteNonQuery()

            If i > 0 Then
                MessageBox.Show("Data Berhasil Disimpan", "Tambah Data", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Else
                MessageBox.Show("Data Gagal Disimpan", "Tambah Data", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
        Catch ex As Exception
            MessageBox.Show("Error Simpan: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            conn.Close()
        End Try
    End Sub

    ' Fungsi untuk mengubah data (Tombol Ubah/Edit)
    Public Sub ubah()
        Try
            conn.Open()
            ' Sesuaikan query UPDATE dengan kolom tabel master_pinjam Anda dan kunci WHERE yang sesuai
            Dim cmd As New MySqlCommand("UPDATE master_pinjam SET judul=@judul, nama=@nama, tanggalpinjam=@tglpinjam, tanggalkembali=@tglkembali WHERE idbuku=@idbuku AND idnama=@idpeminjam", conn)

            cmd.Parameters.Clear()
            cmd.Parameters.AddWithValue("@idbuku", TextBoxIdBuku.Text) ' Digunakan di WHERE
            cmd.Parameters.AddWithValue("@judul", TextBoxJudulBuku.Text)
            cmd.Parameters.AddWithValue("@nama", TextBoxNamaPeminjam.Text)
            cmd.Parameters.AddWithValue("@idpeminjam", TextBoxIdPeminjam.Text) ' Digunakan di WHERE
            cmd.Parameters.AddWithValue("@tglpinjam", DateTimePickerPinjam.Value.ToString("yyyy-MM-dd"))
            cmd.Parameters.AddWithValue("@tglkembali", DateTimePickerKembali.Value.ToString("yyyy-MM-dd"))

            i = cmd.ExecuteNonQuery()

            If i > 0 Then
                MessageBox.Show("Data Berhasil Diubah", "Ubah Data", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Else
                MessageBox.Show("Data Gagal Diubah", "Ubah Data", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
        Catch ex As Exception
            MessageBox.Show("Error Ubah: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            conn.Close()
        End Try
    End Sub

    ' Fungsi untuk menghapus data (Tombol Hapus)
    Public Sub hapus()
        If MessageBox.Show("Apakah yakin akan menghapus data ini?", "Hapus Data", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
            Try
                conn.Open()
                ' Sesuaikan query DELETE dengan kolom kunci yang sesuai
                Dim cmd As New MySqlCommand("DELETE FROM master_pinjam WHERE idbuku=@idbuku AND idnama=@idpeminjam", conn)

                cmd.Parameters.Clear()
                cmd.Parameters.AddWithValue("@idbuku", TextBoxIdBuku.Text)
                cmd.Parameters.AddWithValue("@idpeminjam", TextBoxIdPeminjam.Text)

                i = cmd.ExecuteNonQuery()

                If i > 0 Then
                    MessageBox.Show("Data Berhasil Dihapus", "Hapus Data", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Else
                    MessageBox.Show("Data Gagal Dihapus", "Hapus Data", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End If
            Catch ex As Exception
                MessageBox.Show("Error Hapus: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Finally
                conn.Close()
            End Try

            ' Kembalikan status kontrol setelah hapus
            reset()

        End If
    End Sub

    ' =========================================================================
    ' *** EVENT HANDLERS / PENANGAN KEJADIAN ***
    ' =========================================================================

    Private Sub FormPeminjaman_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        data_load()
    End Sub

    ' Tombol TAMBAH (Button1)
    Private Sub ButtonTambah_Click(sender As Object, e As EventArgs) Handles ButtonTambah.Click
        save()
        data_load()
        reset()
    End Sub

    ' Tombol UBAH (Button2)
    Private Sub ButtonUbah_Click(sender As Object, e As EventArgs) Handles ButtonUbah.Click
        ubah()
        data_load()
        reset()
    End Sub

    ' Tombol HAPUS (Button3)
    Private Sub ButtonHapus_Click(sender As Object, e As EventArgs) Handles ButtonHapus.Click
        hapus()
        data_load()
        ' reset() dipanggil di dalam fungsi hapus()
    End Sub

    ' Tombol RESET (Button4)
    Private Sub ButtonReset_Click(sender As Object, e As EventArgs) Handles ButtonReset.Click
        reset()
        data_load() ' Memuat ulang data (opsional, tergantung kebutuhan)
    End Sub

    ' Klik Cell di DataGridView (Mengisi TextBox)
    Private Sub DataGridView1_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellClick
        If e.RowIndex >= 0 Then
            ' Perhatikan: Indeks sel harus sesuai dengan urutan kolom di data_load()
            ' 0: ID Buku, 1: Judul Buku, 2: Nama Peminjam, 3: ID Peminjam, 4: Tgl Pinjam, 5: Tgl Kembali
            TextBoxIdBuku.Text = DataGridView1.Rows(e.RowIndex).Cells(0).Value.ToString()
            TextBoxJudulBuku.Text = DataGridView1.Rows(e.RowIndex).Cells(1).Value.ToString()
            TextBoxNamaPeminjam.Text = DataGridView1.Rows(e.RowIndex).Cells(2).Value.ToString()
            TextBoxIdPeminjam.Text = DataGridView1.Rows(e.RowIndex).Cells(3).Value.ToString()
            DateTimePickerPinjam.Value = CDate(DataGridView1.Rows(e.RowIndex).Cells(4).Value)
            DateTimePickerKembali.Value = CDate(DataGridView1.Rows(e.RowIndex).Cells(5).Value)

            ' Menonaktifkan pengubahan ID dan Tombol Tambah saat Edit/Hapus
            ButtonTambah.Enabled = False
            TextBoxIdBuku.ReadOnly = True
        End If
    End Sub

    ' Pencarian (TextBoxCari, yang disamakan dengan TextBox5 di kode teman Anda)
    Private Sub TextBoxCari_TextChanged(sender As Object, e As EventArgs) Handles TextBoxCari.TextChanged
        DataGridView1.Rows.Clear()
        Try
            conn.Open()
            ' Pencarian disesuaikan untuk kolom master_pinjam
            Dim filterQuery As String = "SELECT idbuku, judul, nama, idnama, tanggalpinjam, tanggalkembali FROM master_pinjam WHERE idbuku LIKE @filter OR judul LIKE @filter OR nama LIKE @filter"

            Dim cmd As New MySqlCommand(filterQuery, conn)
            cmd.Parameters.AddWithValue("@filter", "%" & TextBoxCari.Text & "%") ' Menggunakan Parameter untuk keamanan

            dr = cmd.ExecuteReader()

            While dr.Read()
                DataGridView1.Rows.Add(dr.Item("idbuku"), dr.Item("judul"),
                                        dr.Item("nama"), dr.Item("idnama"),
                                        dr.Item("tanggalpinjam"), dr.Item("tanggalkembali"))
            End While

            dr.Close()
        Catch ex As Exception
            MessageBox.Show("Error Pencarian: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            conn.Close()
        End Try
    End Sub

    ' Event-event yang tidak digunakan pada form Peminjaman dasar, HAPUS dari kode Anda:
    ' Private Sub TextBox3_TextChanged(sender As Object, e As EventArgs) Handles TextBox3.TextChanged
    ' End Sub
    ' Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click ' Ini adalah fungsi Report
    ' End Sub
    ' Private Sub DataGridView1_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellContentClick
    ' End Sub

End Class