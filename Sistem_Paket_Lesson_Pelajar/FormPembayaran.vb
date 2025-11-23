Public Class FormPembayaran
  Private idPaket As Integer
    Private hargaPaket As Decimal

    Public Sub New(paketId As Integer)
     InitializeComponent()
        Me.idPaket = paketId
 End Sub

    Private Sub FormPembayaran_Load(sender As Object, e As EventArgs) Handles MyBase.Load
Me.StartPosition = FormStartPosition.CenterScreen
        Me.FormBorderStyle = FormBorderStyle.FixedDialog
        Me.MaximizeBox = False

   LoadPaketInfo()
    End Sub

    Private Sub LoadPaketInfo()
  Dim query As String = "SELECT nama_paket, harga FROM paket WHERE id_paket = @id"
  Dim params As New Dictionary(Of String, Object) From {
{"@id", idPaket}
   }

        Dim dt As DataTable = DatabaseHelper.ExecuteQuery(query, params)

        If dt.Rows.Count > 0 Then
            lblNamaPaket.Text = "?? " & dt.Rows(0)("nama_paket").ToString()
            hargaPaket = Convert.ToDecimal(dt.Rows(0)("harga"))
            lblTotal.Text = "Total: Rp " & String.Format("{0:N0}", hargaPaket)
        End If
    End Sub

    Private Sub btnKonfirmasi_Click(sender As Object, e As EventArgs) Handles btnKonfirmasi.Click
   ' Validasi input
     If String.IsNullOrWhiteSpace(txtCardNumber.Text) OrElse String.IsNullOrWhiteSpace(txtCardHolder.Text) OrElse
 String.IsNullOrWhiteSpace(txtExpDate.Text) OrElse String.IsNullOrWhiteSpace(txtCVV.Text) Then
          MessageBox.Show("Semua field pembayaran harus diisi!", "?? Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        ' Remove formatting untuk validasi
        Dim cleanCardNumber As String = txtCardNumber.Text.Replace("-", "").Replace(" ", "")

        ' Validasi card number (minimal 13 digit)
        If cleanCardNumber.Length < 13 Then
            MessageBox.Show("Nomor kartu tidak valid! Minimal 13 digit." & vbCrLf & "Format: XXXX-XXXX-XXXX-XXXX", 
    "?? Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtCardNumber.Focus()
            Return
     End If

        ' Validasi CVV (3-4 digit)
        If txtCVV.Text.Length < 3 OrElse txtCVV.Text.Length > 4 Then
  MessageBox.Show("CVV tidak valid! Harus 3-4 digit.", "?? Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        txtCVV.Focus()
            Return
        End If

        ' Validasi format expiration date
      If Not System.Text.RegularExpressions.Regex.IsMatch(txtExpDate.Text, "^\d{2}/\d{2}$") Then
       MessageBox.Show("Format tanggal tidak valid!" & vbCrLf & "Gunakan format MM/YY (contoh: 12/25)", 
        "?? Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
txtExpDate.Focus()
         Return
        End If

        ' Validasi expiration date tidak expired
        Try
            Dim expParts() As String = txtExpDate.Text.Split("/")
      Dim expMonth As Integer = Integer.Parse(expParts(0))
Dim expYear As Integer = Integer.Parse("20" & expParts(1))
       Dim expDate As New Date(expYear, expMonth, 1)
       
     If expDate < Date.Now Then
     MessageBox.Show("Kartu kredit Anda sudah expired!", "?? Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                txtExpDate.Focus()
    Return
            End If
        Catch ex As Exception
     MessageBox.Show("Format tanggal tidak valid!", "?? Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtExpDate.Focus()
            Return
        End Try

        ' Proses pembayaran
     Try
            ' Insert transaksi
          Dim tanggalExpired As Date = Date.Now.AddDays(365) ' Default 365 hari

          Dim insertTransaksi As String = "INSERT INTO transaksi (id_user, id_paket, metode_pembayaran, card_number, " &
        "card_holder_name, expiration_date, cvv, status_pembayaran, total_harga, tanggal_expired, bukti_pembayaran) " &
  "VALUES (@userId, @paketId, 'Credit Card', @cardNumber, @cardHolder, @expDate, @cvv, " &
            "'success', @totalHarga, @tanggalExpired, @buktiBayar)"

     Dim buktiBayar As String = "PAYMENT_" & Date.Now.ToString("yyyyMMddHHmmss") & "_USER" & UserSession.UserId.ToString()

            Dim transParams As New Dictionary(Of String, Object) From {
                {"@userId", UserSession.UserId},
           {"@paketId", idPaket},
   {"@cardNumber", "****" & cleanCardNumber.Substring(cleanCardNumber.Length - 4)}, ' Simpan 4 digit terakhir saja
    {"@cardHolder", txtCardHolder.Text},
    {"@expDate", txtExpDate.Text},
                {"@cvv", "***"}, ' Jangan simpan CVV asli
       {"@totalHarga", hargaPaket},
         {"@tanggalExpired", tanggalExpired},
  {"@buktiBayar", buktiBayar}
   }

            If DatabaseHelper.ExecuteNonQuery(insertTransaksi, transParams) Then
      ' Ambil ID transaksi yang baru saja dibuat
           Dim getLastIdQuery As String = "SELECT LAST_INSERT_ID()"
          Dim idTransaksi As Integer = Convert.ToInt32(DatabaseHelper.ExecuteScalar(getLastIdQuery))

      ' Insert ke user_paket
  Dim insertUserPaket As String = "INSERT INTO user_paket (id_user, id_paket, id_transaksi, tanggal_mulai, tanggal_expired, status_aktif) " &
        "VALUES (@userId, @paketId, @idTransaksi, @tanggalMulai, @tanggalExpired, 1)"

   Dim userPaketParams As New Dictionary(Of String, Object) From {
         {"@userId", UserSession.UserId},
      {"@paketId", idPaket},
        {"@idTransaksi", idTransaksi},
         {"@tanggalMulai", Date.Now},
     {"@tanggalExpired", tanggalExpired}
        }

          If DatabaseHelper.ExecuteNonQuery(insertUserPaket, userPaketParams) Then
   MessageBox.Show("? Pembayaran berhasil!" & vbCrLf & vbCrLf &
             "Bukti Pembayaran: " & buktiBayar & vbCrLf &
      "Paket Anda sudah aktif dan dapat digunakan.",
       "Pembayaran Berhasil", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Me.DialogResult = DialogResult.OK
       Me.Close()
      End If
  End If

        Catch ex As Exception
  MessageBox.Show("? Error pembayaran: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
 End Try
    End Sub

    Private Sub txtCardNumber_TextChanged(sender As Object, e As EventArgs) Handles txtCardNumber.TextChanged
     ' Format card number otomatis dengan dash (XXXX-XXXX-XXXX-XXXX)
        Dim cursorPosition As Integer = txtCardNumber.SelectionStart
        Dim cleanText As String = txtCardNumber.Text.Replace("-", "").Replace(" ", "")

        ' Hanya izinkan angka
        Dim numericText As String = ""
        For Each c As Char In cleanText
        If Char.IsDigit(c) Then
       numericText &= c
            End If
        Next

        ' Batasi maksimal 16 digit
        If numericText.Length > 16 Then
            numericText = numericText.Substring(0, 16)
        End If

        ' Format dengan dash setiap 4 digit
        Dim formattedText As String = ""
        For i As Integer = 0 To numericText.Length - 1
   If i > 0 AndAlso i Mod 4 = 0 Then
        formattedText &= "-"
    End If
formattedText &= numericText(i)
        Next

' Update text tanpa trigger event lagi
        If txtCardNumber.Text <> formattedText Then
            RemoveHandler txtCardNumber.TextChanged, AddressOf txtCardNumber_TextChanged
            txtCardNumber.Text = formattedText
            txtCardNumber.SelectionStart = Math.Min(cursorPosition + (formattedText.Length - txtCardNumber.Text.Length + formattedText.Length), formattedText.Length)
        AddHandler txtCardNumber.TextChanged, AddressOf txtCardNumber_TextChanged
        End If
    End Sub

    Private Sub txtCardNumber_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtCardNumber.KeyPress
        ' Hanya izinkan angka dan backspace
  If Not Char.IsDigit(e.KeyChar) AndAlso Not Char.IsControl(e.KeyChar) AndAlso e.KeyChar <> "-"c Then
            e.Handled = True
     End If
    End Sub

    Private Sub txtCVV_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtCVV.KeyPress
        ' Hanya izinkan angka
        If Not Char.IsDigit(e.KeyChar) AndAlso Not Char.IsControl(e.KeyChar) Then
            e.Handled = True
      End If
    End Sub

    Private Sub txtExpDate_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtExpDate.KeyPress
        ' Hanya izinkan angka dan slash
        If Not Char.IsDigit(e.KeyChar) AndAlso e.KeyChar <> "/"c AndAlso Not Char.IsControl(e.KeyChar) Then
     e.Handled = True
        End If
    End Sub

    Private Sub txtExpDate_TextChanged(sender As Object, e As EventArgs) Handles txtExpDate.TextChanged
        ' Auto-format expiration date (MM/YY)
     Dim cursorPosition As Integer = txtExpDate.SelectionStart
        Dim cleanText As String = txtExpDate.Text.Replace("/", "")

        ' Hanya izinkan angka
        Dim numericText As String = ""
      For Each c As Char In cleanText
    If Char.IsDigit(c) Then
     numericText &= c
        End If
      Next

   ' Batasi maksimal 4 digit (MMYY)
        If numericText.Length > 4 Then
            numericText = numericText.Substring(0, 4)
        End If

        ' Format dengan slash (MM/YY)
        Dim formattedText As String = ""
        If numericText.Length > 0 Then
     formattedText = numericText.Substring(0, Math.Min(2, numericText.Length))
 If numericText.Length > 2 Then
 formattedText &= "/" & numericText.Substring(2)
          End If
   End If

   ' Update text
        If txtExpDate.Text <> formattedText Then
       RemoveHandler txtExpDate.TextChanged, AddressOf txtExpDate_TextChanged
      txtExpDate.Text = formattedText
          txtExpDate.SelectionStart = Math.Min(cursorPosition, formattedText.Length)
      AddHandler txtExpDate.TextChanged, AddressOf txtExpDate_TextChanged
        End If
    End Sub

  ' Button untuk use dummy data (testing purpose)
    Private Sub btnUseDummy_Click(sender As Object, e As EventArgs) Handles btnUseDummy.Click
        ' Daftar dummy cards untuk testing
        Dim dummyCards As New List(Of Dictionary(Of String, String)) From {
  New Dictionary(Of String, String) From {
{"number", "4532-1234-5678-9010"},
                {"holder", "JOHN DOE"},
              {"exp", "12/25"},
       {"cvv", "123"},
                {"type", "Visa"}
},
       New Dictionary(Of String, String) From {
    {"number", "5425-2334-3010-9903"},
 {"holder", "JANE SMITH"},
   {"exp", "08/26"},
          {"cvv", "456"},
          {"type", "Mastercard"}
  },
        New Dictionary(Of String, String) From {
         {"number", "3782-822463-10005"},
        {"holder", "ROBERT JOHNSON"},
{"exp", "03/27"},
       {"cvv", "7890"},
      {"type", "American Express"}
            }
        }

        ' Pilih random dummy card
        Dim rand As New Random()
        Dim selectedCard = dummyCards(rand.Next(dummyCards.Count))

        ' Isi form dengan dummy data
        txtCardNumber.Text = selectedCard("number")
  txtCardHolder.Text = selectedCard("holder")
        txtExpDate.Text = selectedCard("exp")
        txtCVV.Text = selectedCard("cvv")

        MessageBox.Show("? Dummy card data telah diisi!" & vbCrLf & vbCrLf &
             "Card Type: " & selectedCard("type") & vbCrLf &
             "Card Number: " & selectedCard("number") & vbCrLf &
   "Holder: " & selectedCard("holder") & vbCrLf &
           "Exp Date: " & selectedCard("exp") & vbCrLf &
     "CVV: " & selectedCard("cvv") & vbCrLf & vbCrLf &
      "?? Ini adalah data dummy untuk testing saja.",
         "Dummy Card Loaded", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub
End Class
