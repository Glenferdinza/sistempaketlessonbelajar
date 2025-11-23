<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FormDetailPaket
    Inherits System.Windows.Forms.Form

    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
       If disposing AndAlso components IsNot Nothing Then
      components.Dispose()
  End If
        Finally
MyBase.Dispose(disposing)
        End Try
    End Sub

    Private components As System.ComponentModel.IContainer

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
     Me.Panel1 = New System.Windows.Forms.Panel()
        Me.lblTitle = New System.Windows.Forms.Label()
     Me.lblNamaPaket = New System.Windows.Forms.Label()
        Me.lblDeskripsi = New System.Windows.Forms.Label()
  Me.lblKategori = New System.Windows.Forms.Label()
        Me.lblGrade = New System.Windows.Forms.Label()
        Me.lblModul = New System.Windows.Forms.Label()
Me.lblTipe = New System.Windows.Forms.Label()
        Me.lblSertifikasi = New System.Windows.Forms.Label()
      Me.lblHarga = New System.Windows.Forms.Label()
 Me.btnBeliPaket = New System.Windows.Forms.Button()
   Me.btnKembali = New System.Windows.Forms.Button()
        Me.Panel1.SuspendLayout()
     Me.SuspendLayout()
        '
        'Panel1
 '
   Me.Panel1.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(243, Byte), Integer), CType(CType(224, Byte), Integer))
  Me.Panel1.Controls.Add(Me.btnKembali)
        Me.Panel1.Controls.Add(Me.btnBeliPaket)
        Me.Panel1.Controls.Add(Me.lblHarga)
        Me.Panel1.Controls.Add(Me.lblSertifikasi)
        Me.Panel1.Controls.Add(Me.lblTipe)
        Me.Panel1.Controls.Add(Me.lblModul)
     Me.Panel1.Controls.Add(Me.lblGrade)
        Me.Panel1.Controls.Add(Me.lblKategori)
      Me.Panel1.Controls.Add(Me.lblDeskripsi)
        Me.Panel1.Controls.Add(Me.lblNamaPaket)
   Me.Panel1.Controls.Add(Me.lblTitle)
      Me.Panel1.Location = New System.Drawing.Point(30, 20)
   Me.Panel1.Name = "Panel1"
   Me.Panel1.Size = New System.Drawing.Size(640, 600)
 Me.Panel1.TabIndex = 0
   '
        'lblTitle
        '
   Me.lblTitle.AutoSize = True
        Me.lblTitle.Font = New System.Drawing.Font("Segoe UI", 16.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
  Me.lblTitle.Location = New System.Drawing.Point(220, 20)
        Me.lblTitle.Name = "lblTitle"
  Me.lblTitle.Size = New System.Drawing.Size(196, 37)
        Me.lblTitle.TabIndex = 0
        Me.lblTitle.Text = "Detail Paket"
        '
        'lblNamaPaket
        '
        Me.lblNamaPaket.Font = New System.Drawing.Font("Segoe UI", 14.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
    Me.lblNamaPaket.Location = New System.Drawing.Point(30, 80)
Me.lblNamaPaket.Name = "lblNamaPaket"
     Me.lblNamaPaket.Size = New System.Drawing.Size(580, 35)
        Me.lblNamaPaket.TabIndex = 1
  Me.lblNamaPaket.Text = "Nama Paket"
   '
        'lblDeskripsi
        '
     Me.lblDeskripsi.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
        Me.lblDeskripsi.Location = New System.Drawing.Point(30, 130)
Me.lblDeskripsi.Name = "lblDeskripsi"
        Me.lblDeskripsi.Size = New System.Drawing.Size(580, 80)
 Me.lblDeskripsi.TabIndex = 2
      Me.lblDeskripsi.Text = "Deskripsi paket"
        '
   'lblKategori
        '
    Me.lblKategori.AutoSize = True
        Me.lblKategori.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
        Me.lblKategori.Location = New System.Drawing.Point(30, 240)
 Me.lblKategori.Name = "lblKategori"
     Me.lblKategori.Size = New System.Drawing.Size(99, 25)
 Me.lblKategori.TabIndex = 3
        Me.lblKategori.Text = "Kategori: "
        '
 'lblGrade
   '
        Me.lblGrade.AutoSize = True
   Me.lblGrade.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
        Me.lblGrade.Location = New System.Drawing.Point(30, 280)
        Me.lblGrade.Name = "lblGrade"
 Me.lblGrade.Size = New System.Drawing.Size(73, 25)
      Me.lblGrade.TabIndex = 4
     Me.lblGrade.Text = "Grade: "
        '
        'lblModul
   '
        Me.lblModul.AutoSize = True
        Me.lblModul.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
        Me.lblModul.Location = New System.Drawing.Point(30, 320)
Me.lblModul.Name = "lblModul"
        Me.lblModul.Size = New System.Drawing.Size(142, 25)
        Me.lblModul.TabIndex = 5
Me.lblModul.Text = "Jumlah Modul: "
 '
   'lblTipe
        '
        Me.lblTipe.AutoSize = True
  Me.lblTipe.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
      Me.lblTipe.Location = New System.Drawing.Point(30, 360)
 Me.lblTipe.Name = "lblTipe"
        Me.lblTipe.Size = New System.Drawing.Size(59, 25)
   Me.lblTipe.TabIndex = 6
        Me.lblTipe.Text = "Tipe: "
  '
  'lblSertifikasi
        '
        Me.lblSertifikasi.AutoSize = True
  Me.lblSertifikasi.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
     Me.lblSertifikasi.Location = New System.Drawing.Point(30, 400)
Me.lblSertifikasi.Name = "lblSertifikasi"
   Me.lblSertifikasi.Size = New System.Drawing.Size(110, 25)
    Me.lblSertifikasi.TabIndex = 7
        Me.lblSertifikasi.Text = "Sertifikasi: "
    '
        'lblHarga
 '
      Me.lblHarga.Font = New System.Drawing.Font("Segoe UI", 16.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
        Me.lblHarga.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(120, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.lblHarga.Location = New System.Drawing.Point(30, 460)
   Me.lblHarga.Name = "lblHarga"
     Me.lblHarga.Size = New System.Drawing.Size(250, 37)
   Me.lblHarga.TabIndex = 8
        Me.lblHarga.Text = "Rp 0"
      '
        'btnBeliPaket
        '
        Me.btnBeliPaket.BackColor = System.Drawing.Color.FromArgb(CType(CType(163, Byte), Integer), CType(CType(230, Byte), Integer), CType(CType(193, Byte), Integer))
   Me.btnBeliPaket.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnBeliPaket.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
        Me.btnBeliPaket.Location = New System.Drawing.Point(440, 530)
        Me.btnBeliPaket.Name = "btnBeliPaket"
        Me.btnBeliPaket.Size = New System.Drawing.Size(160, 45)
        Me.btnBeliPaket.TabIndex = 9
        Me.btnBeliPaket.Text = "Beli Paket"
        Me.btnBeliPaket.UseVisualStyleBackColor = False
        '
   'btnKembali
      '
        Me.btnKembali.BackColor = System.Drawing.Color.FromArgb(CType(CType(230, Byte), Integer), CType(CType(230, Byte), Integer), CType(CType(230, Byte), Integer))
      Me.btnKembali.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnKembali.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
     Me.btnKembali.Location = New System.Drawing.Point(30, 530)
   Me.btnKembali.Name = "btnKembali"
        Me.btnKembali.Size = New System.Drawing.Size(120, 45)
        Me.btnKembali.TabIndex = 10
        Me.btnKembali.Text = "Kembali"
        Me.btnKembali.UseVisualStyleBackColor = False
   '
        'FormDetailPaket
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 20.0!)
  Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
  Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
  Me.ClientSize = New System.Drawing.Size(700, 640)
        Me.Controls.Add(Me.Panel1)
        Me.Name = "FormDetailPaket"
        Me.Text = "Detail Paket - Sistem Paket Lesson"
   Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
 Me.ResumeLayout(False)
    End Sub

    Friend WithEvents Panel1 As Panel
    Friend WithEvents lblTitle As Label
    Friend WithEvents lblNamaPaket As Label
    Friend WithEvents lblDeskripsi As Label
    Friend WithEvents lblKategori As Label
  Friend WithEvents lblGrade As Label
    Friend WithEvents lblModul As Label
    Friend WithEvents lblTipe As Label
  Friend WithEvents lblSertifikasi As Label
    Friend WithEvents lblHarga As Label
    Friend WithEvents btnBeliPaket As Button
    Friend WithEvents btnKembali As Button
End Class
