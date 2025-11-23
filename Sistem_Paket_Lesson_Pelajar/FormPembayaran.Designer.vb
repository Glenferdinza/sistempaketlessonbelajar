<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FormPembayaran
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
 Me.btnUseDummy = New System.Windows.Forms.Button()
        Me.lblCardIcon = New System.Windows.Forms.Label()
        Me.lblSecurityNote = New System.Windows.Forms.Label()
     Me.Panel2 = New System.Windows.Forms.Panel()
      Me.btnKonfirmasi = New System.Windows.Forms.Button()
Me.lblTotal = New System.Windows.Forms.Label()
   Me.Panel3 = New System.Windows.Forms.Panel()
 Me.txtCVV = New System.Windows.Forms.TextBox()
 Me.lblCVV = New System.Windows.Forms.Label()
     Me.txtExpDate = New System.Windows.Forms.TextBox()
  Me.lblExpDate = New System.Windows.Forms.Label()
   Me.txtCardHolder = New System.Windows.Forms.TextBox()
        Me.lblCardHolder = New System.Windows.Forms.Label()
    Me.txtCardNumber = New System.Windows.Forms.TextBox()
     Me.lblCardNumber = New System.Windows.Forms.Label()
        Me.lblMetode = New System.Windows.Forms.Label()
        Me.lblNamaPaket = New System.Windows.Forms.Label()
        Me.lblTitle = New System.Windows.Forms.Label()
        Me.Panel1.SuspendLayout()
        Me.Panel2.SuspendLayout()
        Me.Panel3.SuspendLayout()
     Me.SuspendLayout()
        '
      'Panel1
    '
Me.Panel1.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(243, Byte), Integer), CType(CType(224, Byte), Integer))
      Me.Panel1.Controls.Add(Me.btnUseDummy)
      Me.Panel1.Controls.Add(Me.lblCardIcon)
        Me.Panel1.Controls.Add(Me.lblSecurityNote)
        Me.Panel1.Controls.Add(Me.Panel2)
    Me.Panel1.Controls.Add(Me.Panel3)
Me.Panel1.Controls.Add(Me.lblMetode)
Me.Panel1.Controls.Add(Me.lblNamaPaket)
      Me.Panel1.Controls.Add(Me.lblTitle)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Fill
      Me.Panel1.Location = New System.Drawing.Point(0, 0)
  Me.Panel1.Name = "Panel1"
    Me.Panel1.Padding = New System.Windows.Forms.Padding(30, 20, 30, 20)
  Me.Panel1.Size = New System.Drawing.Size(600, 700)
   Me.Panel1.TabIndex = 0
        '
        'btnUseDummy
        '
 Me.btnUseDummy.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(220, Byte), Integer), CType(CType(150, Byte), Integer))
  Me.btnUseDummy.Cursor = System.Windows.Forms.Cursors.Hand
  Me.btnUseDummy.FlatAppearance.BorderSize = 0
   Me.btnUseDummy.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnUseDummy.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
    Me.btnUseDummy.ForeColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.btnUseDummy.Location = New System.Drawing.Point(350, 130)
     Me.btnUseDummy.Name = "btnUseDummy"
        Me.btnUseDummy.Size = New System.Drawing.Size(190, 35)
        Me.btnUseDummy.TabIndex = 0
    Me.btnUseDummy.Text = "USE DUMMY CARD"
        Me.btnUseDummy.UseVisualStyleBackColor = False
        '
        'lblCardIcon
 '
        Me.lblCardIcon.Font = New System.Drawing.Font("Segoe UI", 24.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
   Me.lblCardIcon.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(100, Byte), Integer), CType(CType(180, Byte), Integer))
        Me.lblCardIcon.Location = New System.Drawing.Point(490, 15)
    Me.lblCardIcon.Name = "lblCardIcon"
        Me.lblCardIcon.Size = New System.Drawing.Size(80, 70)
     Me.lblCardIcon.TabIndex = 13
     Me.lblCardIcon.Text = "[CC]"
   Me.lblCardIcon.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
  '
  'lblSecurityNote
'
   Me.lblSecurityNote.Font = New System.Drawing.Font("Segoe UI", 8.0!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point)
     Me.lblSecurityNote.ForeColor = System.Drawing.Color.FromArgb(CType(CType(100, Byte), Integer), CType(CType(100, Byte), Integer), CType(CType(100, Byte), Integer))
        Me.lblSecurityNote.Location = New System.Drawing.Point(30, 590)
 Me.lblSecurityNote.Name = "lblSecurityNote"
        Me.lblSecurityNote.Size = New System.Drawing.Size(540, 40)
   Me.lblSecurityNote.TabIndex = 12
        Me.lblSecurityNote.Text = "[LOCK] Informasi pembayaran Anda aman. Data kartu hanya untuk demo dan tidak disimpan secara lengkap."
Me.lblSecurityNote.TextAlign = System.Drawing.ContentAlignment.TopCenter
   '
        'Panel2
   '
        Me.Panel2.BackColor = System.Drawing.Color.White
   Me.Panel2.Controls.Add(Me.btnKonfirmasi)
        Me.Panel2.Controls.Add(Me.lblTotal)
        Me.Panel2.Location = New System.Drawing.Point(30, 490)
     Me.Panel2.Name = "Panel2"
     Me.Panel2.Padding = New System.Windows.Forms.Padding(20)
        Me.Panel2.Size = New System.Drawing.Size(540, 90)
   Me.Panel2.TabIndex = 11
'
   'btnKonfirmasi
   '
Me.btnKonfirmasi.BackColor = System.Drawing.Color.FromArgb(CType(CType(163, Byte), Integer), CType(CType(230, Byte), Integer), CType(CType(193, Byte), Integer))
  Me.btnKonfirmasi.Cursor = System.Windows.Forms.Cursors.Hand
  Me.btnKonfirmasi.FlatAppearance.BorderSize = 0
        Me.btnKonfirmasi.FlatStyle = System.Windows.Forms.FlatStyle.Flat
   Me.btnKonfirmasi.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
Me.btnKonfirmasi.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(120, Byte), Integer), CType(CType(0, Byte), Integer))
 Me.btnKonfirmasi.Location = New System.Drawing.Point(260, 20)
      Me.btnKonfirmasi.Name = "btnKonfirmasi"
     Me.btnKonfirmasi.Size = New System.Drawing.Size(260, 50)
        Me.btnKonfirmasi.TabIndex = 5
        Me.btnKonfirmasi.Text = "KONFIRMASI PEMBAYARAN"
    Me.btnKonfirmasi.UseVisualStyleBackColor = False
   '
 'lblTotal
        '
Me.lblTotal.Font = New System.Drawing.Font("Segoe UI", 14.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
        Me.lblTotal.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(120, Byte), Integer), CType(CType(0, Byte), Integer))
Me.lblTotal.Location = New System.Drawing.Point(20, 20)
Me.lblTotal.Name = "lblTotal"
Me.lblTotal.Size = New System.Drawing.Size(230, 50)
      Me.lblTotal.TabIndex = 11
        Me.lblTotal.Text = "Total: Rp 0"
  Me.lblTotal.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
     '
  'Panel3
        '
        Me.Panel3.BackColor = System.Drawing.Color.White
    Me.Panel3.Controls.Add(Me.txtCVV)
        Me.Panel3.Controls.Add(Me.lblCVV)
     Me.Panel3.Controls.Add(Me.txtExpDate)
        Me.Panel3.Controls.Add(Me.lblExpDate)
        Me.Panel3.Controls.Add(Me.txtCardHolder)
 Me.Panel3.Controls.Add(Me.lblCardHolder)
        Me.Panel3.Controls.Add(Me.txtCardNumber)
        Me.Panel3.Controls.Add(Me.lblCardNumber)
    Me.Panel3.Location = New System.Drawing.Point(30, 180)
        Me.Panel3.Name = "Panel3"
        Me.Panel3.Padding = New System.Windows.Forms.Padding(20)
  Me.Panel3.Size = New System.Drawing.Size(540, 290)
        Me.Panel3.TabIndex = 10
        '
        'txtCVV
  '
        Me.txtCVV.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
        Me.txtCVV.Location = New System.Drawing.Point(300, 230)
    Me.txtCVV.MaxLength = 4
Me.txtCVV.Name = "txtCVV"
   Me.txtCVV.PasswordChar = Global.Microsoft.VisualBasic.ChrW(9679)
        Me.txtCVV.PlaceholderText = "123"
        Me.txtCVV.Size = New System.Drawing.Size(120, 32)
Me.txtCVV.TabIndex = 4
Me.txtCVV.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
    '
        'lblCVV
        '
        Me.lblCVV.AutoSize = True
   Me.lblCVV.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
        Me.lblCVV.ForeColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
 Me.lblCVV.Location = New System.Drawing.Point(300, 195)
Me.lblCVV.Name = "lblCVV"
        Me.lblCVV.Size = New System.Drawing.Size(77, 23)
        Me.lblCVV.TabIndex = 9
     Me.lblCVV.Text = "CVV/CVC"
    '
   'txtExpDate
        '
        Me.txtExpDate.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
        Me.txtExpDate.Location = New System.Drawing.Point(30, 230)
  Me.txtExpDate.MaxLength = 5
      Me.txtExpDate.Name = "txtExpDate"
        Me.txtExpDate.PlaceholderText = "MM/YY"
     Me.txtExpDate.Size = New System.Drawing.Size(220, 32)
     Me.txtExpDate.TabIndex = 3
 '
        'lblExpDate
        '
Me.lblExpDate.AutoSize = True
        Me.lblExpDate.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
     Me.lblExpDate.ForeColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.lblExpDate.Location = New System.Drawing.Point(30, 195)
   Me.lblExpDate.Name = "lblExpDate"
        Me.lblExpDate.Size = New System.Drawing.Size(138, 23)
     Me.lblExpDate.TabIndex = 7
        Me.lblExpDate.Text = "Expiration Date"
        '
  'txtCardHolder
   '
        Me.txtCardHolder.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.txtCardHolder.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
Me.txtCardHolder.Location = New System.Drawing.Point(30, 145)
        Me.txtCardHolder.Name = "txtCardHolder"
        Me.txtCardHolder.PlaceholderText = "NAMA SESUAI KARTU"
   Me.txtCardHolder.Size = New System.Drawing.Size(480, 32)
        Me.txtCardHolder.TabIndex = 2
'
        'lblCardHolder
    '
        Me.lblCardHolder.AutoSize = True
   Me.lblCardHolder.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
Me.lblCardHolder.ForeColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
   Me.lblCardHolder.Location = New System.Drawing.Point(30, 110)
 Me.lblCardHolder.Name = "lblCardHolder"
Me.lblCardHolder.Size = New System.Drawing.Size(148, 23)
   Me.lblCardHolder.TabIndex = 5
Me.lblCardHolder.Text = "Card Holder Name"
    '
     'txtCardNumber
   '
        Me.txtCardNumber.Font = New System.Drawing.Font("Consolas", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
Me.txtCardNumber.Location = New System.Drawing.Point(30, 60)
   Me.txtCardNumber.MaxLength = 19
     Me.txtCardNumber.Name = "txtCardNumber"
        Me.txtCardNumber.PlaceholderText = "XXXX-XXXX-XXXX-XXXX"
  Me.txtCardNumber.Size = New System.Drawing.Size(480, 31)
     Me.txtCardNumber.TabIndex = 1
     Me.txtCardNumber.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
   '
        'lblCardNumber
  '
        Me.lblCardNumber.AutoSize = True
        Me.lblCardNumber.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
        Me.lblCardNumber.ForeColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
Me.lblCardNumber.Location = New System.Drawing.Point(30, 25)
        Me.lblCardNumber.Name = "lblCardNumber"
     Me.lblCardNumber.Size = New System.Drawing.Size(118, 23)
   Me.lblCardNumber.TabIndex = 3
   Me.lblCardNumber.Text = "Card Number"
        '
  'lblMetode
        '
        Me.lblMetode.BackColor = System.Drawing.Color.FromArgb(CType(CType(220, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(255, Byte), Integer))
   Me.lblMetode.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
 Me.lblMetode.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(100, Byte), Integer), CType(CType(180, Byte), Integer))
        Me.lblMetode.Location = New System.Drawing.Point(30, 130)
   Me.lblMetode.Name = "lblMetode"
      Me.lblMetode.Padding = New System.Windows.Forms.Padding(10, 5, 10, 5)
        Me.lblMetode.Size = New System.Drawing.Size(300, 35)
        Me.lblMetode.TabIndex = 2
Me.lblMetode.Text = "[CC] Metode: Credit Card / Debit Card"
        Me.lblMetode.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
   '
   'lblNamaPaket
   '
     Me.lblNamaPaket.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
        Me.lblNamaPaket.ForeColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
   Me.lblNamaPaket.Location = New System.Drawing.Point(30, 80)
        Me.lblNamaPaket.Name = "lblNamaPaket"
        Me.lblNamaPaket.Size = New System.Drawing.Size(450, 30)
        Me.lblNamaPaket.TabIndex = 1
        Me.lblNamaPaket.Text = "[PKG] Nama Paket"
        Me.lblNamaPaket.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
   '
        'lblTitle
   '
   Me.lblTitle.Font = New System.Drawing.Font("Segoe UI", 18.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
        Me.lblTitle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.lblTitle.Location = New System.Drawing.Point(30, 20)
Me.lblTitle.Name = "lblTitle"
        Me.lblTitle.Size = New System.Drawing.Size(450, 50)
        Me.lblTitle.TabIndex = 0
        Me.lblTitle.Text = "METODE PEMBAYARAN"
        Me.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'FormPembayaran
'
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 20.0!)
      Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
     Me.ClientSize = New System.Drawing.Size(600, 700)
   Me.Controls.Add(Me.Panel1)
        Me.Name = "FormPembayaran"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Pembayaran - Sistem Paket Lesson"
        Me.Panel1.ResumeLayout(False)
        Me.Panel2.ResumeLayout(False)
      Me.Panel3.ResumeLayout(False)
        Me.Panel3.PerformLayout()
      Me.ResumeLayout(False)
    End Sub

    Friend WithEvents Panel1 As Panel
    Friend WithEvents lblTitle As Label
    Friend WithEvents lblNamaPaket As Label
  Friend WithEvents lblMetode As Label
    Friend WithEvents lblCardNumber As Label
    Friend WithEvents txtCardNumber As TextBox
  Friend WithEvents lblCardHolder As Label
    Friend WithEvents txtCardHolder As TextBox
Friend WithEvents lblExpDate As Label
    Friend WithEvents txtExpDate As TextBox
    Friend WithEvents lblCVV As Label
    Friend WithEvents txtCVV As TextBox
    Friend WithEvents lblTotal As Label
    Friend WithEvents btnKonfirmasi As Button
    Friend WithEvents Panel2 As Panel
 Friend WithEvents Panel3 As Panel
    Friend WithEvents lblSecurityNote As Label
    Friend WithEvents lblCardIcon As Label
  Friend WithEvents btnUseDummy As Button
End Class
