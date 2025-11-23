Public Class FormPaketBundling
    Private Sub FormPaketBundling_Load(sender As Object, e As EventArgs) Handles MyBase.Load
   Me.WindowState = FormWindowState.Maximized
     Me.Text = "Paket Bundling - Halo " & UserSession.Username

     LoadPaketData()
    End Sub

    Private Sub LoadPaketData()
        ' Bersihkan panel dulu
        pnlPaketContainer.Controls.Clear()

        ' Query untuk mengambil semua paket
    Dim query As String = "SELECT * FROM paket ORDER BY id_paket"
        Dim dt As DataTable = DatabaseHelper.ExecuteQuery(query)

 If dt.Rows.Count = 0 Then
            MessageBox.Show("Tidak ada paket tersedia", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information)
          Return
        End If

        ' Buat card untuk setiap paket
        Dim yPosition As Integer = 20
     For Each row As DataRow In dt.Rows
 Dim cardPanel As New Panel()
 cardPanel.BackColor = Color.White
       cardPanel.Size = New Size(850, 120)
            cardPanel.Location = New Point(20, yPosition)
  cardPanel.BorderStyle = BorderStyle.FixedSingle

            ' Label nama paket
    Dim lblNama As New Label()
         lblNama.Text = row("nama_paket").ToString()
            lblNama.Font = New Font("Segoe UI", 12, FontStyle.Bold)
      lblNama.Location = New Point(20, 15)
            lblNama.AutoSize = True
  cardPanel.Controls.Add(lblNama)

        ' Label deskripsi
    Dim lblDesc As New Label()
         lblDesc.Text = row("deskripsi").ToString()
lblDesc.Font = New Font("Segoe UI", 9)
            lblDesc.Location = New Point(20, 45)
          lblDesc.Size = New Size(600, 40)
      cardPanel.Controls.Add(lblDesc)

        ' Label harga
            Dim lblHarga As New Label()
            lblHarga.Text = "Rp " & String.Format("{0:N0}", row("harga"))
          lblHarga.Font = New Font("Segoe UI", 11, FontStyle.Bold)
   lblHarga.ForeColor = Color.FromArgb(0, 120, 0)
 lblHarga.Location = New Point(650, 15)
            lblHarga.AutoSize = True
            cardPanel.Controls.Add(lblHarga)

            ' Button view detail
            Dim btnView As New Button()
            btnView.Text = "View Offers"
            btnView.BackColor = Color.FromArgb(163, 230, 193)
        btnView.FlatStyle = FlatStyle.Flat
            btnView.Size = New Size(120, 35)
            btnView.Location = New Point(700, 60)
btnView.Tag = row("id_paket")
     AddHandler btnView.Click, AddressOf BtnViewDetail_Click
            cardPanel.Controls.Add(btnView)

    pnlPaketContainer.Controls.Add(cardPanel)
yPosition += 140
     Next
    End Sub

    Private Sub BtnViewDetail_Click(sender As Object, e As EventArgs)
        Dim btn As Button = CType(sender, Button)
        Dim idPaket As Integer = Convert.ToInt32(btn.Tag)

        ' Buka form detail paket
    Dim formDetail As New FormDetailPaket(idPaket)
    formDetail.ShowDialog()
    End Sub

    Private Sub btnProfil_Click(sender As Object, e As EventArgs) Handles btnProfil.Click
     Dim formProfil As New FormProfilUser()
 formProfil.ShowDialog()
  ' Refresh jika ada perubahan
   Me.Text = "Paket Bundling - Halo " & UserSession.Username
    End Sub

  Private Sub btnLogout_Click(sender As Object, e As EventArgs) Handles btnLogout.Click
    Dim result As DialogResult = MessageBox.Show("Apakah Anda yakin ingin keluar dari sistem?" & vbCrLf & vbCrLf & "Klik YES untuk logout, NO untuk kembali.", 
              "Konfirmasi Logout", 
  MessageBoxButtons.YesNo, 
          MessageBoxIcon.Exclamation)
        
    If result = DialogResult.Yes Then
            UserSession.ClearSession()
        Dim formLogin As New FormLoginUser()
       formLogin.Show()
            Me.Close()
        End If
    End Sub
End Class
