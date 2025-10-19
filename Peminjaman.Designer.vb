<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Peminjaman
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.TextBoxCari = New System.Windows.Forms.TextBox()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.DateTimePickerKembali = New System.Windows.Forms.DateTimePicker()
        Me.DateTimePickerPinjam = New System.Windows.Forms.DateTimePicker()
        Me.TextBoxNamaPeminjam = New System.Windows.Forms.TextBox()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.ButtonReset = New System.Windows.Forms.Button()
        Me.ButtonHapus = New System.Windows.Forms.Button()
        Me.ButtonUbah = New System.Windows.Forms.Button()
        Me.ButtonTambah = New System.Windows.Forms.Button()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.TextBoxIdPeminjam = New System.Windows.Forms.TextBox()
        Me.TextBoxJudulBuku = New System.Windows.Forms.TextBox()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.TextBoxIdBuku = New System.Windows.Forms.TextBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.DataGridView1 = New System.Windows.Forms.DataGridView()
        Me.idbuku = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.judul = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.nama = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.idnama = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.tanggalpinjam = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.tanggalkembali = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.GroupBox1.SuspendLayout()
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Location = New System.Drawing.Point(502, 49)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(31, 16)
        Me.Label7.TabIndex = 14
        Me.Label7.Text = "Cari"
        '
        'TextBoxCari
        '
        Me.TextBoxCari.Location = New System.Drawing.Point(539, 46)
        Me.TextBoxCari.Name = "TextBoxCari"
        Me.TextBoxCari.Size = New System.Drawing.Size(281, 22)
        Me.TextBoxCari.TabIndex = 13
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.DateTimePickerKembali)
        Me.GroupBox1.Controls.Add(Me.DateTimePickerPinjam)
        Me.GroupBox1.Controls.Add(Me.TextBoxNamaPeminjam)
        Me.GroupBox1.Controls.Add(Me.Label8)
        Me.GroupBox1.Controls.Add(Me.ButtonReset)
        Me.GroupBox1.Controls.Add(Me.ButtonHapus)
        Me.GroupBox1.Controls.Add(Me.ButtonUbah)
        Me.GroupBox1.Controls.Add(Me.ButtonTambah)
        Me.GroupBox1.Controls.Add(Me.Label6)
        Me.GroupBox1.Controls.Add(Me.TextBoxIdPeminjam)
        Me.GroupBox1.Controls.Add(Me.TextBoxJudulBuku)
        Me.GroupBox1.Controls.Add(Me.Label5)
        Me.GroupBox1.Controls.Add(Me.Label4)
        Me.GroupBox1.Controls.Add(Me.Label3)
        Me.GroupBox1.Controls.Add(Me.TextBoxIdBuku)
        Me.GroupBox1.Controls.Add(Me.Label2)
        Me.GroupBox1.Location = New System.Drawing.Point(15, 46)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(277, 333)
        Me.GroupBox1.TabIndex = 12
        Me.GroupBox1.TabStop = False
        '
        'DateTimePickerKembali
        '
        Me.DateTimePickerKembali.Location = New System.Drawing.Point(119, 182)
        Me.DateTimePickerKembali.Name = "DateTimePickerKembali"
        Me.DateTimePickerKembali.Size = New System.Drawing.Size(135, 22)
        Me.DateTimePickerKembali.TabIndex = 19
        '
        'DateTimePickerPinjam
        '
        Me.DateTimePickerPinjam.Location = New System.Drawing.Point(119, 152)
        Me.DateTimePickerPinjam.Name = "DateTimePickerPinjam"
        Me.DateTimePickerPinjam.Size = New System.Drawing.Size(135, 22)
        Me.DateTimePickerPinjam.TabIndex = 18
        '
        'TextBoxNamaPeminjam
        '
        Me.TextBoxNamaPeminjam.Location = New System.Drawing.Point(119, 91)
        Me.TextBoxNamaPeminjam.Name = "TextBoxNamaPeminjam"
        Me.TextBoxNamaPeminjam.Size = New System.Drawing.Size(135, 22)
        Me.TextBoxNamaPeminjam.TabIndex = 17
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Location = New System.Drawing.Point(7, 182)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(110, 16)
        Me.Label8.TabIndex = 16
        Me.Label8.Text = "Tanggal Kembali"
        '
        'ButtonReset
        '
        Me.ButtonReset.Location = New System.Drawing.Point(140, 281)
        Me.ButtonReset.Name = "ButtonReset"
        Me.ButtonReset.Size = New System.Drawing.Size(128, 46)
        Me.ButtonReset.TabIndex = 14
        Me.ButtonReset.Text = "Reset"
        Me.ButtonReset.UseVisualStyleBackColor = True
        '
        'ButtonHapus
        '
        Me.ButtonHapus.BackColor = System.Drawing.Color.Red
        Me.ButtonHapus.Location = New System.Drawing.Point(6, 281)
        Me.ButtonHapus.Name = "ButtonHapus"
        Me.ButtonHapus.Size = New System.Drawing.Size(128, 46)
        Me.ButtonHapus.TabIndex = 13
        Me.ButtonHapus.Text = "Hapus"
        Me.ButtonHapus.UseVisualStyleBackColor = False
        '
        'ButtonUbah
        '
        Me.ButtonUbah.BackColor = System.Drawing.Color.Yellow
        Me.ButtonUbah.Location = New System.Drawing.Point(140, 229)
        Me.ButtonUbah.Name = "ButtonUbah"
        Me.ButtonUbah.Size = New System.Drawing.Size(128, 46)
        Me.ButtonUbah.TabIndex = 12
        Me.ButtonUbah.Text = "Ubah"
        Me.ButtonUbah.UseVisualStyleBackColor = False
        '
        'ButtonTambah
        '
        Me.ButtonTambah.BackColor = System.Drawing.Color.Lime
        Me.ButtonTambah.Location = New System.Drawing.Point(6, 229)
        Me.ButtonTambah.Name = "ButtonTambah"
        Me.ButtonTambah.Size = New System.Drawing.Size(128, 46)
        Me.ButtonTambah.TabIndex = 11
        Me.ButtonTambah.Text = "Tambah"
        Me.ButtonTambah.UseVisualStyleBackColor = False
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(7, 152)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(102, 16)
        Me.Label6.TabIndex = 10
        Me.Label6.Text = "Tanggal Pinjam"
        '
        'TextBoxIdPeminjam
        '
        Me.TextBoxIdPeminjam.Location = New System.Drawing.Point(119, 119)
        Me.TextBoxIdPeminjam.Name = "TextBoxIdPeminjam"
        Me.TextBoxIdPeminjam.Size = New System.Drawing.Size(135, 22)
        Me.TextBoxIdPeminjam.TabIndex = 8
        '
        'TextBoxJudulBuku
        '
        Me.TextBoxJudulBuku.Location = New System.Drawing.Point(119, 59)
        Me.TextBoxJudulBuku.Name = "TextBoxJudulBuku"
        Me.TextBoxJudulBuku.Size = New System.Drawing.Size(135, 22)
        Me.TextBoxJudulBuku.TabIndex = 7
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(7, 122)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(87, 16)
        Me.Label5.TabIndex = 6
        Me.Label5.Text = "ID Perminjam"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(6, 89)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(107, 16)
        Me.Label4.TabIndex = 5
        Me.Label4.Text = "Nama Peminjam"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(7, 62)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(72, 16)
        Me.Label3.TabIndex = 4
        Me.Label3.Text = "Judul Buku"
        '
        'TextBoxIdBuku
        '
        Me.TextBoxIdBuku.Location = New System.Drawing.Point(119, 30)
        Me.TextBoxIdBuku.Name = "TextBoxIdBuku"
        Me.TextBoxIdBuku.Size = New System.Drawing.Size(135, 22)
        Me.TextBoxIdBuku.TabIndex = 1
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(7, 36)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(53, 16)
        Me.Label2.TabIndex = 0
        Me.Label2.Text = "ID Buku"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 16.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(9, 10)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(450, 32)
        Me.Label1.TabIndex = 11
        Me.Label1.Text = "Peminjaman Dan Pengembalian"
        '
        'DataGridView1
        '
        Me.DataGridView1.AllowUserToAddRows = False
        Me.DataGridView1.AllowUserToDeleteRows = False
        Me.DataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.DataGridView1.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.idbuku, Me.judul, Me.nama, Me.idnama, Me.tanggalpinjam, Me.tanggalkembali})
        Me.DataGridView1.Location = New System.Drawing.Point(298, 87)
        Me.DataGridView1.Name = "DataGridView1"
        Me.DataGridView1.ReadOnly = True
        Me.DataGridView1.RowHeadersWidth = 51
        Me.DataGridView1.RowTemplate.Height = 24
        Me.DataGridView1.Size = New System.Drawing.Size(802, 255)
        Me.DataGridView1.TabIndex = 10
        '
        'idbuku
        '
        Me.idbuku.HeaderText = "ID Buku"
        Me.idbuku.MinimumWidth = 6
        Me.idbuku.Name = "idbuku"
        Me.idbuku.ReadOnly = True
        Me.idbuku.Width = 125
        '
        'judul
        '
        Me.judul.HeaderText = "Judul Buku"
        Me.judul.MinimumWidth = 6
        Me.judul.Name = "judul"
        Me.judul.ReadOnly = True
        Me.judul.Width = 125
        '
        'nama
        '
        Me.nama.HeaderText = "Nama Peminjam"
        Me.nama.MinimumWidth = 6
        Me.nama.Name = "nama"
        Me.nama.ReadOnly = True
        Me.nama.Width = 125
        '
        'idnama
        '
        Me.idnama.HeaderText = "ID Peminjam"
        Me.idnama.MinimumWidth = 6
        Me.idnama.Name = "idnama"
        Me.idnama.ReadOnly = True
        Me.idnama.Width = 125
        '
        'tanggalpinjam
        '
        Me.tanggalpinjam.HeaderText = "Tanggal Pinjam"
        Me.tanggalpinjam.MinimumWidth = 6
        Me.tanggalpinjam.Name = "tanggalpinjam"
        Me.tanggalpinjam.ReadOnly = True
        Me.tanggalpinjam.Width = 125
        '
        'tanggalkembali
        '
        Me.tanggalkembali.HeaderText = "Tanggal Kembali"
        Me.tanggalkembali.MinimumWidth = 6
        Me.tanggalkembali.Name = "tanggalkembali"
        Me.tanggalkembali.ReadOnly = True
        Me.tanggalkembali.Width = 125
        '
        'Peminjaman
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1112, 418)
        Me.Controls.Add(Me.Label7)
        Me.Controls.Add(Me.TextBoxCari)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.DataGridView1)
        Me.Name = "Peminjaman"
        Me.Text = "Peminjaman"
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Label7 As Label
    Friend WithEvents TextBoxCari As TextBox
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents ButtonReset As Button
    Friend WithEvents ButtonHapus As Button
    Friend WithEvents ButtonUbah As Button
    Friend WithEvents ButtonTambah As Button
    Friend WithEvents Label6 As Label
    Friend WithEvents TextBoxIdPeminjam As TextBox
    Friend WithEvents TextBoxJudulBuku As TextBox
    Friend WithEvents Label5 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents TextBoxIdBuku As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents DataGridView1 As DataGridView
    Friend WithEvents Label8 As Label
    Friend WithEvents TextBoxNamaPeminjam As TextBox
    Friend WithEvents DateTimePickerKembali As DateTimePicker
    Friend WithEvents DateTimePickerPinjam As DateTimePicker
    Friend WithEvents idbuku As DataGridViewTextBoxColumn
    Friend WithEvents judul As DataGridViewTextBoxColumn
    Friend WithEvents nama As DataGridViewTextBoxColumn
    Friend WithEvents idnama As DataGridViewTextBoxColumn
    Friend WithEvents tanggalpinjam As DataGridViewTextBoxColumn
    Friend WithEvents tanggalkembali As DataGridViewTextBoxColumn
End Class
