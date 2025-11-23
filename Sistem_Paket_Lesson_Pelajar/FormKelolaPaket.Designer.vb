<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FormKelolaPaket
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
  Me.btnKembali = New System.Windows.Forms.Button()
 Me.dgvPaket = New System.Windows.Forms.DataGridView()
     Me.Panel2 = New System.Windows.Forms.Panel()
    Me.lblFormTitle = New System.Windows.Forms.Label()
        Me.lblNamaPaket = New System.Windows.Forms.Label()
    Me.txtNamaPaket = New System.Windows.Forms.TextBox()
   Me.lblDeskripsi = New System.Windows.Forms.Label()
     Me.txtDeskripsi = New System.Windows.Forms.TextBox()
Me.lblKategori = New System.Windows.Forms.Label()
        Me.txtKategori = New System.Windows.Forms.TextBox()
        Me.lblGrade = New System.Windows.Forms.Label()
        Me.txtGrade = New System.Windows.Forms.TextBox()
        Me.lblJumlahModul = New System.Windows.Forms.Label()
Me.txtJumlahModul = New System.Windows.Forms.TextBox()
   Me.lblTipe = New System.Windows.Forms.Label()
     Me.txtTipe = New System.Windows.Forms.TextBox()
     Me.lblHarga = New System.Windows.Forms.Label()
        Me.txtHarga = New System.Windows.Forms.TextBox()
  Me.chkSertifikasi = New System.Windows.Forms.CheckBox()
        Me.btnTambahPaket = New System.Windows.Forms.Button()
        Me.btnEdit = New System.Windows.Forms.Button()
        Me.btnDelete = New System.Windows.Forms.Button()
        Me.Panel1.SuspendLayout()
     CType(Me.dgvPaket, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel2.SuspendLayout()
     Me.SuspendLayout()
        '
   'Panel1
 '
        Me.Panel1.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(243, Byte), Integer), CType(CType(224, Byte), Integer))
   Me.Panel1.Controls.Add(Me.btnKembali)
        Me.Panel1.Controls.Add(Me.lblTitle)
   Me.Panel1.Dock = System.Windows.Forms.DockStyle.Top
Me.Panel1.Location = New System.Drawing.Point(0, 0)
        Me.Panel1.Name = "Panel1"
     Me.Panel1.Size = New System.Drawing.Size(1400, 80)
        Me.Panel1.TabIndex = 0
        '
      'lblTitle
        '
   Me.lblTitle.AutoSize = True
        Me.lblTitle.Font = New System.Drawing.Font("Segoe UI", 16.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
        Me.lblTitle.Location = New System.Drawing.Point(30, 22)
     Me.lblTitle.Name = "lblTitle"
  Me.lblTitle.Size = New System.Drawing.Size(197, 37)
        Me.lblTitle.TabIndex = 0
   Me.lblTitle.Text = "Daftar Paket"
        '
        'btnKembali
        '
  Me.btnKembali.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnKembali.BackColor = System.Drawing.Color.FromArgb(CType(CType(230, Byte), Integer), CType(CType(230, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.btnKembali.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnKembali.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
  Me.btnKembali.Location = New System.Drawing.Point(1250, 20)
  Me.btnKembali.Name = "btnKembali"
Me.btnKembali.Size = New System.Drawing.Size(120, 40)
        Me.btnKembali.TabIndex = 1
        Me.btnKembali.Text = "Kembali"
        Me.btnKembali.UseVisualStyleBackColor = False
        '
     'dgvPaket
     '
        Me.dgvPaket.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) Or System.Windows.Forms.AnchorStyles.Left) Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
Me.dgvPaket.BackgroundColor = System.Drawing.Color.White
Me.dgvPaket.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
   Me.dgvPaket.Location = New System.Drawing.Point(30, 100)
        Me.dgvPaket.Name = "dgvPaket"
        Me.dgvPaket.RowHeadersWidth = 51
        Me.dgvPaket.Size = New System.Drawing.Size(900, 550)
   Me.dgvPaket.TabIndex = 1
     '
 'Panel2
        '
  Me.Panel2.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
   Me.Panel2.AutoScroll = True
        Me.Panel2.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(243, Byte), Integer), CType(CType(224, Byte), Integer))
  Me.Panel2.Controls.Add(Me.btnDelete)
      Me.Panel2.Controls.Add(Me.btnEdit)
  Me.Panel2.Controls.Add(Me.btnTambahPaket)
        Me.Panel2.Controls.Add(Me.chkSertifikasi)
        Me.Panel2.Controls.Add(Me.txtHarga)
        Me.Panel2.Controls.Add(Me.lblHarga)
  Me.Panel2.Controls.Add(Me.txtTipe)
  Me.Panel2.Controls.Add(Me.lblTipe)
Me.Panel2.Controls.Add(Me.txtJumlahModul)
        Me.Panel2.Controls.Add(Me.lblJumlahModul)
  Me.Panel2.Controls.Add(Me.txtGrade)
 Me.Panel2.Controls.Add(Me.lblGrade)
        Me.Panel2.Controls.Add(Me.txtKategori)
        Me.Panel2.Controls.Add(Me.lblKategori)
        Me.Panel2.Controls.Add(Me.txtDeskripsi)
Me.Panel2.Controls.Add(Me.lblDeskripsi)
      Me.Panel2.Controls.Add(Me.txtNamaPaket)
     Me.Panel2.Controls.Add(Me.lblNamaPaket)
        Me.Panel2.Controls.Add(Me.lblFormTitle)
Me.Panel2.Location = New System.Drawing.Point(950, 100)
   Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(420, 550)
     Me.Panel2.TabIndex = 2
        '
  'lblFormTitle
        '
  Me.lblFormTitle.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
     Me.lblFormTitle.Location = New System.Drawing.Point(20, 10)
    Me.lblFormTitle.Name = "lblFormTitle"
        Me.lblFormTitle.Size = New System.Drawing.Size(380, 28)
 Me.lblFormTitle.TabIndex = 0
        Me.lblFormTitle.Text = "Form Paket"
        Me.lblFormTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
 'lblNamaPaket
        '
        Me.lblNamaPaket.AutoSize = True
Me.lblNamaPaket.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
    Me.lblNamaPaket.Location = New System.Drawing.Point(20, 50)
     Me.lblNamaPaket.Name = "lblNamaPaket"
        Me.lblNamaPaket.Size = New System.Drawing.Size(93, 20)
Me.lblNamaPaket.TabIndex = 1
   Me.lblNamaPaket.Text = "Nama Paket"
     '
   'txtNamaPaket
 '
   Me.txtNamaPaket.Location = New System.Drawing.Point(20, 75)
     Me.txtNamaPaket.Name = "txtNamaPaket"
        Me.txtNamaPaket.Size = New System.Drawing.Size(380, 27)
        Me.txtNamaPaket.TabIndex = 2
        '
        'lblDeskripsi
        '
     Me.lblDeskripsi.AutoSize = True
   Me.lblDeskripsi.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
        Me.lblDeskripsi.Location = New System.Drawing.Point(20, 110)
     Me.lblDeskripsi.Name = "lblDeskripsi"
 Me.lblDeskripsi.Size = New System.Drawing.Size(71, 20)
        Me.lblDeskripsi.TabIndex = 3
        Me.lblDeskripsi.Text = "Deskripsi"
        '
        'txtDeskripsi
   '
  Me.txtDeskripsi.Location = New System.Drawing.Point(20, 135)
     Me.txtDeskripsi.Multiline = True
        Me.txtDeskripsi.Name = "txtDeskripsi"
   Me.txtDeskripsi.Size = New System.Drawing.Size(380, 60)
Me.txtDeskripsi.TabIndex = 4
        '
        'lblKategori
        '
  Me.lblKategori.AutoSize = True
Me.lblKategori.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
   Me.lblKategori.Location = New System.Drawing.Point(20, 205)
 Me.lblKategori.Name = "lblKategori"
    Me.lblKategori.Size = New System.Drawing.Size(66, 20)
        Me.lblKategori.TabIndex = 5
Me.lblKategori.Text = "Kategori"
 '
        'txtKategori
        '
        Me.txtKategori.Location = New System.Drawing.Point(20, 230)
   Me.txtKategori.Name = "txtKategori"
        Me.txtKategori.Size = New System.Drawing.Size(180, 27)
Me.txtKategori.TabIndex = 6
   '
  'lblGrade
        '
  Me.lblGrade.AutoSize = True
Me.lblGrade.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
     Me.lblGrade.Location = New System.Drawing.Point(220, 205)
        Me.lblGrade.Name = "lblGrade"
        Me.lblGrade.Size = New System.Drawing.Size(85, 20)
   Me.lblGrade.TabIndex = 7
 Me.lblGrade.Text = "Grade Level"
      '
     'txtGrade
        '
  Me.txtGrade.Location = New System.Drawing.Point(220, 230)
Me.txtGrade.Name = "txtGrade"
   Me.txtGrade.Size = New System.Drawing.Size(180, 27)
     Me.txtGrade.TabIndex = 8
        '
        'lblJumlahModul
      '
        Me.lblJumlahModul.AutoSize = True
  Me.lblJumlahModul.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
     Me.lblJumlahModul.Location = New System.Drawing.Point(20, 270)
     Me.lblJumlahModul.Name = "lblJumlahModul"
    Me.lblJumlahModul.Size = New System.Drawing.Size(105, 20)
Me.lblJumlahModul.TabIndex = 9
        Me.lblJumlahModul.Text = "Jumlah Modul"
        '
        'txtJumlahModul
        '
  Me.txtJumlahModul.Location = New System.Drawing.Point(20, 295)
Me.txtJumlahModul.Name = "txtJumlahModul"
        Me.txtJumlahModul.Size = New System.Drawing.Size(180, 27)
      Me.txtJumlahModul.TabIndex = 10
        '
        'lblTipe
     '
 Me.lblTipe.AutoSize = True
        Me.lblTipe.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
Me.lblTipe.Location = New System.Drawing.Point(220, 270)
        Me.lblTipe.Name = "lblTipe"
        Me.lblTipe.Size = New System.Drawing.Size(136, 20)
        Me.lblTipe.TabIndex = 11
        Me.lblTipe.Text = "Tipe Pembelajaran"
        '
  'txtTipe
        '
Me.txtTipe.Location = New System.Drawing.Point(220, 295)
        Me.txtTipe.Name = "txtTipe"
 Me.txtTipe.Size = New System.Drawing.Size(180, 27)
  Me.txtTipe.TabIndex = 12
     '
     'lblHarga
        '
Me.lblHarga.AutoSize = True
Me.lblHarga.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
   Me.lblHarga.Location = New System.Drawing.Point(20, 335)
        Me.lblHarga.Name = "lblHarga"
        Me.lblHarga.Size = New System.Drawing.Size(51, 20)
 Me.lblHarga.TabIndex = 13
        Me.lblHarga.Text = "Harga"
      '
 'txtHarga
        '
     Me.txtHarga.Location = New System.Drawing.Point(20, 360)
Me.txtHarga.Name = "txtHarga"
        Me.txtHarga.Size = New System.Drawing.Size(180, 27)
        Me.txtHarga.TabIndex = 14
   '
        'chkSertifikasi
        '
        Me.chkSertifikasi.AutoSize = True
Me.chkSertifikasi.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
  Me.chkSertifikasi.Location = New System.Drawing.Point(220, 360)
        Me.chkSertifikasi.Name = "chkSertifikasi"
        Me.chkSertifikasi.Size = New System.Drawing.Size(151, 24)
        Me.chkSertifikasi.TabIndex = 15
        Me.chkSertifikasi.Text = "Dengan Sertifikasi"
Me.chkSertifikasi.UseVisualStyleBackColor = True
        '
  'btnTambahPaket
'
      Me.btnTambahPaket.BackColor = System.Drawing.Color.FromArgb(CType(CType(163, Byte), Integer), CType(CType(230, Byte), Integer), CType(CType(193, Byte), Integer))
     Me.btnTambahPaket.FlatStyle = System.Windows.Forms.FlatStyle.Flat
     Me.btnTambahPaket.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
     Me.btnTambahPaket.Location = New System.Drawing.Point(20, 410)
        Me.btnTambahPaket.Name = "btnTambahPaket"
     Me.btnTambahPaket.Size = New System.Drawing.Size(380, 40)
     Me.btnTambahPaket.TabIndex = 16
  Me.btnTambahPaket.Text = "Tambah Paket"
        Me.btnTambahPaket.UseVisualStyleBackColor = False
   '
        'btnEdit
        '
  Me.btnEdit.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(220, Byte), Integer), CType(CType(150, Byte), Integer))
        Me.btnEdit.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnEdit.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
Me.btnEdit.Location = New System.Drawing.Point(20, 470)
        Me.btnEdit.Name = "btnEdit"
        Me.btnEdit.Size = New System.Drawing.Size(175, 40)
        Me.btnEdit.TabIndex = 17
 Me.btnEdit.Text = "Edit"
  Me.btnEdit.UseVisualStyleBackColor = False
        '
        'btnDelete
   '
     Me.btnDelete.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(180, Byte), Integer), CType(CType(180, Byte), Integer))
Me.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat
     Me.btnDelete.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
        Me.btnDelete.Location = New System.Drawing.Point(225, 470)
        Me.btnDelete.Name = "btnDelete"
        Me.btnDelete.Size = New System.Drawing.Size(175, 40)
        Me.btnDelete.TabIndex = 18
   Me.btnDelete.Text = "Delete"
Me.btnDelete.UseVisualStyleBackColor = False
        '
  'FormKelolaPaket
   '
     Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 20.0!)
    Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(240, Byte), Integer))
Me.ClientSize = New System.Drawing.Size(1400, 670)
    Me.Controls.Add(Me.Panel2)
        Me.Controls.Add(Me.dgvPaket)
      Me.Controls.Add(Me.Panel1)
Me.Name = "FormKelolaPaket"
        Me.Text = "Kelola Paket - Sistem Paket Lesson"
  Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        CType(Me.dgvPaket, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel2.ResumeLayout(False)
        Me.Panel2.PerformLayout()
        Me.ResumeLayout(False)
    End Sub

    Friend WithEvents Panel1 As Panel
    Friend WithEvents lblTitle As Label
  Friend WithEvents btnKembali As Button
    Friend WithEvents dgvPaket As DataGridView
    Friend WithEvents Panel2 As Panel
  Friend WithEvents lblFormTitle As Label
    Friend WithEvents lblNamaPaket As Label
    Friend WithEvents txtNamaPaket As TextBox
    Friend WithEvents lblDeskripsi As Label
    Friend WithEvents txtDeskripsi As TextBox
    Friend WithEvents lblKategori As Label
    Friend WithEvents txtKategori As TextBox
    Friend WithEvents lblGrade As Label
    Friend WithEvents txtGrade As TextBox
    Friend WithEvents lblJumlahModul As Label
    Friend WithEvents txtJumlahModul As TextBox
    Friend WithEvents lblTipe As Label
    Friend WithEvents txtTipe As TextBox
    Friend WithEvents lblHarga As Label
    Friend WithEvents txtHarga As TextBox
    Friend WithEvents chkSertifikasi As CheckBox
    Friend WithEvents btnTambahPaket As Button
    Friend WithEvents btnEdit As Button
    Friend WithEvents btnDelete As Button
End Class
