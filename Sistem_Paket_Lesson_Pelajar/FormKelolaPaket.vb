Public Class FormKelolaPaket
    Private Sub FormKelolaPaket_Load(sender As Object, e As EventArgs) Handles MyBase.Load
      Me.WindowState = FormWindowState.Maximized
  LoadDataPaket()
 End Sub

    Private Sub LoadDataPaket()
        Dim query As String = "SELECT id_paket AS ID, nama_paket AS 'Nama Paket', kategori AS Kategori, " &
     "grade_level AS 'Grade Level', harga AS Harga, jumlah_modul AS 'Jumlah Modul' FROM paket ORDER BY id_paket"
 Dim dt As DataTable = DatabaseHelper.ExecuteQuery(query)
        
   dgvPaket.DataSource = dt
    dgvPaket.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvPaket.ReadOnly = True
   dgvPaket.SelectionMode = DataGridViewSelectionMode.FullRowSelect
    End Sub

    Private Sub btnTambahPaket_Click(sender As Object, e As EventArgs) Handles btnTambahPaket.Click
  Dim namaPaket As String = txtNamaPaket.Text.Trim()
        Dim deskripsi As String = txtDeskripsi.Text.Trim()
        Dim kategori As String = txtKategori.Text.Trim()
  Dim gradeLevel As String = txtGrade.Text.Trim()
  Dim tipePembelajaran As String = txtTipe.Text.Trim()
        Dim harga As Decimal
 Dim jumlahModul As Integer

    If String.IsNullOrEmpty(namaPaket) OrElse String.IsNullOrEmpty(kategori) Then
    MessageBox.Show("Nama paket dan kategori harus diisi!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning)
     Return
     End If

        If Not Decimal.TryParse(txtHarga.Text, harga) Then
MessageBox.Show("Harga harus berupa angka!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning)
 Return
        End If

 If Not Integer.TryParse(txtJumlahModul.Text, jumlahModul) Then
  MessageBox.Show("Jumlah modul harus berupa angka!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning)
Return
 End If

Dim insertQuery As String = "INSERT INTO paket (nama_paket, deskripsi, kategori, grade_level, jumlah_modul, tipe_pembelajaran, harga, sertifikasi) " &
            "VALUES (@nama, @desk, @kat, @grade, @modul, @tipe, @harga, @sertif)"

        Dim insertParams As New Dictionary(Of String, Object) From {
      {"@nama", namaPaket},
  {"@desk", deskripsi},
        {"@kat", kategori},
     {"@grade", gradeLevel},
{"@modul", jumlahModul},
  {"@tipe", tipePembelajaran},
   {"@harga", harga},
      {"@sertif", chkSertifikasi.Checked}
        }

     If DatabaseHelper.ExecuteNonQuery(insertQuery, insertParams) Then
       MessageBox.Show("Paket berhasil ditambah!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
ClearTextBoxes()
    LoadDataPaket()
        End If
    End Sub

    Private Sub btnEdit_Click(sender As Object, e As EventArgs) Handles btnEdit.Click
If dgvPaket.SelectedRows.Count = 0 Then
     MessageBox.Show("Pilih paket yang akan diedit!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning)
    Return
   End If

  Dim idPaket As Integer = Convert.ToInt32(dgvPaket.SelectedRows(0).Cells("ID").Value)
  Dim namaPaket As String = txtNamaPaket.Text.Trim()
    Dim deskripsi As String = txtDeskripsi.Text.Trim()
      Dim kategori As String = txtKategori.Text.Trim()
  Dim gradeLevel As String = txtGrade.Text.Trim()
   Dim tipePembelajaran As String = txtTipe.Text.Trim()
  Dim harga As Decimal
        Dim jumlahModul As Integer

If String.IsNullOrEmpty(namaPaket) OrElse String.IsNullOrEmpty(kategori) Then
MessageBox.Show("Nama paket dan kategori harus diisi!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning)
    Return
   End If

        If Not Decimal.TryParse(txtHarga.Text, harga) Then
MessageBox.Show("Harga harus berupa angka!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning)
   Return
        End If

        If Not Integer.TryParse(txtJumlahModul.Text, jumlahModul) Then
   MessageBox.Show("Jumlah modul harus berupa angka!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning)
          Return
   End If

  Dim updateQuery As String = "UPDATE paket SET nama_paket = @nama, deskripsi = @desk, kategori = @kat, " &
  "grade_level = @grade, jumlah_modul = @modul, tipe_pembelajaran = @tipe, " &
  "harga = @harga, sertifikasi = @sertif WHERE id_paket = @id"

  Dim updateParams As New Dictionary(Of String, Object) From {
    {"@nama", namaPaket},
  {"@desk", deskripsi},
      {"@kat", kategori},
{"@grade", gradeLevel},
      {"@modul", jumlahModul},
{"@tipe", tipePembelajaran},
    {"@harga", harga},
        {"@sertif", chkSertifikasi.Checked},
   {"@id", idPaket}
 }

If DatabaseHelper.ExecuteNonQuery(updateQuery, updateParams) Then
            MessageBox.Show("Paket berhasil diubah!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
ClearTextBoxes()
  LoadDataPaket()
  End If
    End Sub

    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        If dgvPaket.SelectedRows.Count = 0 Then
     MessageBox.Show("Pilih paket yang akan dihapus!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning)
     Return
        End If

      Dim result As DialogResult = MessageBox.Show("Apakah Anda yakin ingin menghapus paket ini?" & vbCrLf & vbCrLf & "Data paket akan dihapus permanen!" & vbCrLf & "Klik YES untuk hapus, NO untuk batal.", 
  "Konfirmasi Hapus", 
    MessageBoxButtons.YesNo, 
MessageBoxIcon.Warning)
        
        If result = DialogResult.Yes Then
       Dim idPaket As Integer = Convert.ToInt32(dgvPaket.SelectedRows(0).Cells("ID").Value)
   
 Dim deleteQuery As String = "DELETE FROM paket WHERE id_paket = @id"
      Dim deleteParams As New Dictionary(Of String, Object) From {{"@id", idPaket}}

If DatabaseHelper.ExecuteNonQuery(deleteQuery, deleteParams) Then
       MessageBox.Show("Paket telah berhasil dihapus!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
ClearTextBoxes()
 LoadDataPaket()
      End If
        End If
    End Sub

    Private Sub dgvPaket_SelectionChanged(sender As Object, e As EventArgs) Handles dgvPaket.SelectionChanged
        If dgvPaket.SelectedRows.Count > 0 Then
Dim idPaket As Integer = Convert.ToInt32(dgvPaket.SelectedRows(0).Cells("ID").Value)
      
   ' Load detail paket
  Dim query As String = "SELECT * FROM paket WHERE id_paket = @id"
  Dim params As New Dictionary(Of String, Object) From {{"@id", idPaket}}
   Dim dt As DataTable = DatabaseHelper.ExecuteQuery(query, params)

If dt.Rows.Count > 0 Then
      txtNamaPaket.Text = dt.Rows(0)("nama_paket").ToString()
  txtDeskripsi.Text = dt.Rows(0)("deskripsi").ToString()
     txtKategori.Text = dt.Rows(0)("kategori").ToString()
txtGrade.Text = dt.Rows(0)("grade_level").ToString()
txtJumlahModul.Text = dt.Rows(0)("jumlah_modul").ToString()
   txtTipe.Text = dt.Rows(0)("tipe_pembelajaran").ToString()
    txtHarga.Text = dt.Rows(0)("harga").ToString()
      chkSertifikasi.Checked = Convert.ToBoolean(dt.Rows(0)("sertifikasi"))
      End If
End If
    End Sub

    Private Sub ClearTextBoxes()
     txtNamaPaket.Clear()
     txtDeskripsi.Clear()
    txtKategori.Clear()
  txtGrade.Clear()
txtJumlahModul.Clear()
  txtTipe.Clear()
        txtHarga.Clear()
  chkSertifikasi.Checked = False
    End Sub

Private Sub btnKembali_Click(sender As Object, e As EventArgs) Handles btnKembali.Click
   Me.Close()
    End Sub
End Class
