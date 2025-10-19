Public Class Home
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        ' 1. Buat Instance Form2
        Dim Frm2 As New Dasboard()

        ' 2. Atur Form2 agar menjadi child dari PanelUtama
        '    (Ganti PanelUtama dengan nama Panel Anda yang benar)
        Frm2.TopLevel = False

        ' 3. Hapus semua kontrol yang mungkin sudah ada di Panel (opsional tapi disarankan)
        Panel10.Controls.Clear()

        ' 4. Tambahkan Form2 ke koleksi Kontrol Panel
        Panel10.Controls.Add(Frm2)

        ' 5. Atur agar Form2 mengisi seluruh Panel
        Frm2.Dock = DockStyle.Fill

        ' 6. Tampilkan Form2
        Frm2.Show()

    End Sub



    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click

        ' 1. Buat Instance Form2
        Dim Frm3 As New Tambah_Buku()

        ' 2. Atur Form2 agar menjadi child dari PanelUtama
        '    (Ganti PanelUtama dengan nama Panel Anda yang benar)
        Frm3.TopLevel = False
        ' 3. Hapus semua kontrol yang mungkin sudah ada di Panel (opsional tapi disarankan)
        Panel10.Controls.Clear()

        ' 4. Tambahkan Form2 ke koleksi Kontrol Panel
        Panel10.Controls.Add(Frm3)

        ' 5. Atur agar Form2 mengisi seluruh Panel
        Frm3.Dock = DockStyle.Fill

        ' 6. Tampilkan Form2
        Frm3.Show()
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Dim Frm4 As New Masuk()
        Frm4.TopLevel = False
        Panel10.Controls.Clear()
        Panel10.Controls.Add(Frm4)
        Frm4.Dock = DockStyle.Fill
        Frm4.Show()
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        Peminjaman.Show()
    End Sub
End Class
