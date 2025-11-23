<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FormDashboardAdmin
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
     Me.pnlHeader = New System.Windows.Forms.Panel()
        Me.lblSubtitle = New System.Windows.Forms.Label()
        Me.lblGreeting = New System.Windows.Forms.Label()
   Me.btnLogout = New System.Windows.Forms.Button()
        Me.pnlMain = New System.Windows.Forms.Panel()
        Me.lblTitle = New System.Windows.Forms.Label()
 Me.pnlMenuContainer = New System.Windows.Forms.Panel()
        Me.pnlCardUser = New System.Windows.Forms.Panel()
        Me.lblDescUser = New System.Windows.Forms.Label()
        Me.btnKelolaUser = New System.Windows.Forms.Button()
        Me.lblTitleUser = New System.Windows.Forms.Label()
        Me.pnlCardPaket = New System.Windows.Forms.Panel()
        Me.lblDescPaket = New System.Windows.Forms.Label()
    Me.btnKelolaData = New System.Windows.Forms.Button()
  Me.lblTitlePaket = New System.Windows.Forms.Label()
      Me.pnlHeader.SuspendLayout()
        Me.pnlMain.SuspendLayout()
   Me.pnlMenuContainer.SuspendLayout()
     Me.pnlCardUser.SuspendLayout()
        Me.pnlCardPaket.SuspendLayout()
        Me.SuspendLayout()
        '
        'pnlHeader
        '
        Me.pnlHeader.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(220, Byte), Integer), CType(CType(150, Byte), Integer))
        Me.pnlHeader.Controls.Add(Me.lblSubtitle)
        Me.pnlHeader.Controls.Add(Me.lblGreeting)
  Me.pnlHeader.Controls.Add(Me.btnLogout)
     Me.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlHeader.Location = New System.Drawing.Point(0, 0)
        Me.pnlHeader.Name = "pnlHeader"
   Me.pnlHeader.Size = New System.Drawing.Size(1200, 120)
        Me.pnlHeader.TabIndex = 0
        '
     'lblSubtitle
     '
 Me.lblSubtitle.AutoSize = True
     Me.lblSubtitle.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
 Me.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.lblSubtitle.Location = New System.Drawing.Point(40, 70)
        Me.lblSubtitle.Name = "lblSubtitle"
        Me.lblSubtitle.Size = New System.Drawing.Size(350, 25)
        Me.lblSubtitle.TabIndex = 2
        Me.lblSubtitle.Text = "Kelola sistem dengan mudah dan efisien"
        '
        'lblGreeting
        '
        Me.lblGreeting.AutoSize = True
      Me.lblGreeting.Font = New System.Drawing.Font("Segoe UI", 20.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
Me.lblGreeting.ForeColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
  Me.lblGreeting.Location = New System.Drawing.Point(35, 25)
      Me.lblGreeting.Name = "lblGreeting"
  Me.lblGreeting.Size = New System.Drawing.Size(380, 46)
        Me.lblGreeting.TabIndex = 0
        Me.lblGreeting.Text = "Selamat Datang, Admin"
        '
        'btnLogout
        '
        Me.btnLogout.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
      Me.btnLogout.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(100, Byte), Integer), CType(CType(100, Byte), Integer))
  Me.btnLogout.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnLogout.FlatAppearance.BorderSize = 0
        Me.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat
    Me.btnLogout.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
        Me.btnLogout.ForeColor = System.Drawing.Color.White
        Me.btnLogout.Location = New System.Drawing.Point(1040, 35)
      Me.btnLogout.Name = "btnLogout"
        Me.btnLogout.Size = New System.Drawing.Size(130, 50)
        Me.btnLogout.TabIndex = 1
        Me.btnLogout.Text = "LOGOUT"
     Me.btnLogout.UseVisualStyleBackColor = False
        '
        'pnlMain
    '
Me.pnlMain.BackColor = System.Drawing.Color.FromArgb(CType(CType(245, Byte), Integer), CType(CType(245, Byte), Integer), CType(CType(245, Byte), Integer))
      Me.pnlMain.Controls.Add(Me.lblTitle)
        Me.pnlMain.Controls.Add(Me.pnlMenuContainer)
 Me.pnlMain.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlMain.Location = New System.Drawing.Point(0, 120)
  Me.pnlMain.Name = "pnlMain"
Me.pnlMain.Padding = New System.Windows.Forms.Padding(40)
  Me.pnlMain.Size = New System.Drawing.Size(1200, 580)
        Me.pnlMain.TabIndex = 1
   '
   'lblTitle
        '
        Me.lblTitle.Dock = System.Windows.Forms.DockStyle.Top
        Me.lblTitle.Font = New System.Drawing.Font("Segoe UI", 16.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
        Me.lblTitle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.lblTitle.Location = New System.Drawing.Point(40, 40)
        Me.lblTitle.Name = "lblTitle"
        Me.lblTitle.Size = New System.Drawing.Size(1120, 50)
        Me.lblTitle.TabIndex = 0
        Me.lblTitle.Text = "Menu Manajemen"
   Me.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'pnlMenuContainer
  '
        Me.pnlMenuContainer.Controls.Add(Me.pnlCardPaket)
        Me.pnlMenuContainer.Controls.Add(Me.pnlCardUser)
  Me.pnlMenuContainer.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlMenuContainer.Location = New System.Drawing.Point(40, 40)
        Me.pnlMenuContainer.Name = "pnlMenuContainer"
        Me.pnlMenuContainer.Padding = New System.Windows.Forms.Padding(0, 80, 0, 0)
    Me.pnlMenuContainer.Size = New System.Drawing.Size(1120, 500)
     Me.pnlMenuContainer.TabIndex = 1
        '
        'pnlCardUser
        '
        Me.pnlCardUser.BackColor = System.Drawing.Color.White
  Me.pnlCardUser.Controls.Add(Me.lblDescUser)
        Me.pnlCardUser.Controls.Add(Me.btnKelolaUser)
   Me.pnlCardUser.Controls.Add(Me.lblTitleUser)
        Me.pnlCardUser.Location = New System.Drawing.Point(50, 120)
        Me.pnlCardUser.Name = "pnlCardUser"
        Me.pnlCardUser.Size = New System.Drawing.Size(450, 280)
        Me.pnlCardUser.TabIndex = 0
        '
        'lblDescUser
        '
        Me.lblDescUser.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
   Me.lblDescUser.ForeColor = System.Drawing.Color.Gray
        Me.lblDescUser.Location = New System.Drawing.Point(30, 70)
     Me.lblDescUser.Name = "lblDescUser"
        Me.lblDescUser.Size = New System.Drawing.Size(390, 80)
      Me.lblDescUser.TabIndex = 2
        Me.lblDescUser.Text = "Kelola data user/pelajar yang terdaftar dalam sistem. Tambah, edit, atau hapus data user dengan mudah."
        '
      'btnKelolaUser
 '
        Me.btnKelolaUser.BackColor = System.Drawing.Color.FromArgb(CType(CType(163, Byte), Integer), CType(CType(230, Byte), Integer), CType(CType(193, Byte), Integer))
        Me.btnKelolaUser.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnKelolaUser.FlatAppearance.BorderSize = 0
        Me.btnKelolaUser.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnKelolaUser.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
        Me.btnKelolaUser.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(100, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.btnKelolaUser.Location = New System.Drawing.Point(30, 190)
        Me.btnKelolaUser.Name = "btnKelolaUser"
        Me.btnKelolaUser.Size = New System.Drawing.Size(390, 60)
    Me.btnKelolaUser.TabIndex = 1
        Me.btnKelolaUser.Text = "KELOLA USER"
        Me.btnKelolaUser.UseVisualStyleBackColor = False
        '
     'lblTitleUser
        '
        Me.lblTitleUser.AutoSize = True
        Me.lblTitleUser.Font = New System.Drawing.Font("Segoe UI", 16.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
  Me.lblTitleUser.ForeColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.lblTitleUser.Location = New System.Drawing.Point(25, 25)
        Me.lblTitleUser.Name = "lblTitleUser"
        Me.lblTitleUser.Size = New System.Drawing.Size(252, 37)
        Me.lblTitleUser.TabIndex = 0
        Me.lblTitleUser.Text = "Manajemen User"
        '
  'pnlCardPaket
     '
        Me.pnlCardPaket.BackColor = System.Drawing.Color.White
        Me.pnlCardPaket.Controls.Add(Me.lblDescPaket)
      Me.pnlCardPaket.Controls.Add(Me.btnKelolaData)
        Me.pnlCardPaket.Controls.Add(Me.lblTitlePaket)
        Me.pnlCardPaket.Location = New System.Drawing.Point(620, 120)
        Me.pnlCardPaket.Name = "pnlCardPaket"
    Me.pnlCardPaket.Size = New System.Drawing.Size(450, 280)
     Me.pnlCardPaket.TabIndex = 1
     '
   'lblDescPaket
        '
Me.lblDescPaket.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
        Me.lblDescPaket.ForeColor = System.Drawing.Color.Gray
        Me.lblDescPaket.Location = New System.Drawing.Point(30, 70)
        Me.lblDescPaket.Name = "lblDescPaket"
        Me.lblDescPaket.Size = New System.Drawing.Size(390, 80)
   Me.lblDescPaket.TabIndex = 2
        Me.lblDescPaket.Text = "Kelola paket pembelajaran yang tersedia. Tambah paket baru, edit informasi paket, atau hapus paket yang tidak diperlukan."
        '
  'btnKelolaData
     '
        Me.btnKelolaData.BackColor = System.Drawing.Color.FromArgb(CType(CType(163, Byte), Integer), CType(CType(230, Byte), Integer), CType(CType(193, Byte), Integer))
        Me.btnKelolaData.Cursor = System.Windows.Forms.Cursors.Hand
     Me.btnKelolaData.FlatAppearance.BorderSize = 0
 Me.btnKelolaData.FlatStyle = System.Windows.Forms.FlatStyle.Flat
      Me.btnKelolaData.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
        Me.btnKelolaData.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(100, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.btnKelolaData.Location = New System.Drawing.Point(30, 190)
    Me.btnKelolaData.Name = "btnKelolaData"
        Me.btnKelolaData.Size = New System.Drawing.Size(390, 60)
        Me.btnKelolaData.TabIndex = 1
 Me.btnKelolaData.Text = "KELOLA PAKET"
      Me.btnKelolaData.UseVisualStyleBackColor = False
        '
        'lblTitlePaket
  '
        Me.lblTitlePaket.AutoSize = True
        Me.lblTitlePaket.Font = New System.Drawing.Font("Segoe UI", 16.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
 Me.lblTitlePaket.ForeColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
     Me.lblTitlePaket.Location = New System.Drawing.Point(25, 25)
        Me.lblTitlePaket.Name = "lblTitlePaket"
    Me.lblTitlePaket.Size = New System.Drawing.Size(261, 37)
        Me.lblTitlePaket.TabIndex = 0
        Me.lblTitlePaket.Text = "Manajemen Paket"
        '
        'FormDashboardAdmin
      '
     Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
    Me.ClientSize = New System.Drawing.Size(1200, 700)
   Me.Controls.Add(Me.pnlMain)
        Me.Controls.Add(Me.pnlHeader)
        Me.Name = "FormDashboardAdmin"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Dashboard Admin - Sistem Paket Lesson"
        Me.pnlHeader.ResumeLayout(False)
        Me.pnlHeader.PerformLayout()
        Me.pnlMain.ResumeLayout(False)
        Me.pnlMenuContainer.ResumeLayout(False)
        Me.pnlCardUser.ResumeLayout(False)
        Me.pnlCardUser.PerformLayout()
        Me.pnlCardPaket.ResumeLayout(False)
        Me.pnlCardPaket.PerformLayout()
        Me.ResumeLayout(False)
    End Sub

    Friend WithEvents pnlHeader As Panel
    Friend WithEvents lblGreeting As Label
    Friend WithEvents btnLogout As Button
    Friend WithEvents pnlMain As Panel
    Friend WithEvents lblTitle As Label
    Friend WithEvents pnlMenuContainer As Panel
    Friend WithEvents pnlCardUser As Panel
    Friend WithEvents btnKelolaUser As Button
    Friend WithEvents lblTitleUser As Label
    Friend WithEvents pnlCardPaket As Panel
    Friend WithEvents btnKelolaData As Button
    Friend WithEvents lblTitlePaket As Label
    Friend WithEvents lblSubtitle As Label
    Friend WithEvents lblDescUser As Label
    Friend WithEvents lblDescPaket As Label
End Class
