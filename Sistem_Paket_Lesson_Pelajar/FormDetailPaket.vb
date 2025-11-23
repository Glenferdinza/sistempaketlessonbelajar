Public Class FormDetailPaket
    Private idPaket As Integer

    Public Sub New(paketId As Integer)
        InitializeComponent()
        Me.idPaket = paketId
    End Sub

    Private Sub FormDetailPaket_Load(sender As Object, e As EventArgs) Handles MyBase.Load
     Me.StartPosition = FormStartPosition.CenterScreen
        Me.FormBorderStyle = FormBorderStyle.FixedDialog
     Me.MaximizeBox = False

        LoadDetailPaket()
    End Sub

    Private Sub LoadDetailPaket()
    Dim query As String = "SELECT * FROM paket WHERE id_paket = @id"
        Dim params As New Dictionary(Of String, Object) From {
         {"@id", idPaket}
    }

        Dim dt As DataTable = DatabaseHelper.ExecuteQuery(query, params)

   If dt.Rows.Count > 0 Then
            Dim row As DataRow = dt.Rows(0)
     
      lblNamaPaket.Text = row("nama_paket").ToString()
       lblDeskripsi.Text = row("deskripsi").ToString()
            lblKategori.Text = "Kategori: " & row("kategori").ToString()
            lblGrade.Text = "Grade: " & row("grade_level").ToString()
 lblModul.Text = "Jumlah Modul: " & row("jumlah_modul").ToString()
            lblTipe.Text = "Tipe: " & row("tipe_pembelajaran").ToString()
        lblSertifikasi.Text = "Sertifikasi: " & If(Convert.ToBoolean(row("sertifikasi")), "? Ya", "? Tidak")
            lblHarga.Text = "Rp " & String.Format("{0:N0}", row("harga"))
        End If
    End Sub

    Private Sub btnBeliPaket_Click(sender As Object, e As EventArgs) Handles btnBeliPaket.Click
      ' Cek apakah user sudah membeli paket ini
        Dim checkQuery As String = "SELECT COUNT(*) FROM user_paket WHERE id_user = @userId AND id_paket = @paketId AND status_aktif = 1"
        Dim checkParams As New Dictionary(Of String, Object) From {
            {"@userId", UserSession.UserId},
            {"@paketId", idPaket}
  }

        Dim count As Integer = Convert.ToInt32(DatabaseHelper.ExecuteScalar(checkQuery, checkParams))

      If count > 0 Then
   MessageBox.Show("Anda sudah memiliki paket ini!", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information)
 Return
        End If

        ' Buka form pembayaran
        Dim formPembayaran As New FormPembayaran(idPaket)
      formPembayaran.ShowDialog()
        
        ' Tutup form detail setelah pembayaran
        If formPembayaran.DialogResult = DialogResult.OK Then
            Me.Close()
    End If
    End Sub

    Private Sub btnKembali_Click(sender As Object, e As EventArgs) Handles btnKembali.Click
        Me.Close()
    End Sub
End Class
