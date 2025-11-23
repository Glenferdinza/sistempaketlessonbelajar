<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FormKelolaUser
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
   Me.dgvUsers = New System.Windows.Forms.DataGridView()
   Me.Panel2 = New System.Windows.Forms.Panel()
    Me.lblFormTitle = New System.Windows.Forms.Label()
        Me.lblEmail = New System.Windows.Forms.Label()
   Me.txtEmail = New System.Windows.Forms.TextBox()
   Me.lblUsername = New System.Windows.Forms.Label()
     Me.txtUsername = New System.Windows.Forms.TextBox()
        Me.lblPassword = New System.Windows.Forms.Label()
        Me.txtPassword = New System.Windows.Forms.TextBox()
     Me.btnTambahUser = New System.Windows.Forms.Button()
      Me.btnEdit = New System.Windows.Forms.Button()
  Me.btnDelete = New System.Windows.Forms.Button()
        Me.Panel1.SuspendLayout()
        CType(Me.dgvUsers, System.ComponentModel.ISupportInitialize).BeginInit()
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
      Me.Panel1.Size = New System.Drawing.Size(1200, 80)
   Me.Panel1.TabIndex = 0
   '
 'lblTitle
 '
        Me.lblTitle.AutoSize = True
        Me.lblTitle.Font = New System.Drawing.Font("Segoe UI", 16.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
        Me.lblTitle.Location = New System.Drawing.Point(30, 22)
   Me.lblTitle.Name = "lblTitle"
        Me.lblTitle.Size = New System.Drawing.Size(187, 37)
        Me.lblTitle.TabIndex = 0
        Me.lblTitle.Text = "Daftar User"
    '
    'btnKembali
        '
        Me.btnKembali.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
Me.btnKembali.BackColor = System.Drawing.Color.FromArgb(CType(CType(230, Byte), Integer), CType(CType(230, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.btnKembali.FlatStyle = System.Windows.Forms.FlatStyle.Flat
   Me.btnKembali.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
    Me.btnKembali.Location = New System.Drawing.Point(1050, 20)
Me.btnKembali.Name = "btnKembali"
 Me.btnKembali.Size = New System.Drawing.Size(120, 40)
        Me.btnKembali.TabIndex = 1
        Me.btnKembali.Text = "Kembali"
        Me.btnKembali.UseVisualStyleBackColor = False
     '
   'dgvUsers
  '
    Me.dgvUsers.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) Or System.Windows.Forms.AnchorStyles.Left) Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.dgvUsers.BackgroundColor = System.Drawing.Color.White
  Me.dgvUsers.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvUsers.Location = New System.Drawing.Point(30, 100)
Me.dgvUsers.Name = "dgvUsers"
        Me.dgvUsers.RowHeadersWidth = 51
   Me.dgvUsers.Size = New System.Drawing.Size(750, 500)
 Me.dgvUsers.TabIndex = 1
   '
        'Panel2
   '
        Me.Panel2.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
   Me.Panel2.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(243, Byte), Integer), CType(CType(224, Byte), Integer))
Me.Panel2.Controls.Add(Me.btnDelete)
        Me.Panel2.Controls.Add(Me.btnEdit)
     Me.Panel2.Controls.Add(Me.btnTambahUser)
        Me.Panel2.Controls.Add(Me.txtPassword)
 Me.Panel2.Controls.Add(Me.lblPassword)
    Me.Panel2.Controls.Add(Me.txtUsername)
        Me.Panel2.Controls.Add(Me.lblUsername)
        Me.Panel2.Controls.Add(Me.txtEmail)
     Me.Panel2.Controls.Add(Me.lblEmail)
     Me.Panel2.Controls.Add(Me.lblFormTitle)
        Me.Panel2.Location = New System.Drawing.Point(800, 100)
   Me.Panel2.Name = "Panel2"
 Me.Panel2.Size = New System.Drawing.Size(370, 500)
     Me.Panel2.TabIndex = 2
   '
        'lblFormTitle
'
        Me.lblFormTitle.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
   Me.lblFormTitle.Location = New System.Drawing.Point(20, 20)
        Me.lblFormTitle.Name = "lblFormTitle"
Me.lblFormTitle.Size = New System.Drawing.Size(330, 28)
        Me.lblFormTitle.TabIndex = 0
        Me.lblFormTitle.Text = "Tambah User"
      Me.lblFormTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
     'lblEmail
        '
   Me.lblEmail.AutoSize = True
Me.lblEmail.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
   Me.lblEmail.Location = New System.Drawing.Point(30, 70)
        Me.lblEmail.Name = "lblEmail"
        Me.lblEmail.Size = New System.Drawing.Size(51, 23)
   Me.lblEmail.TabIndex = 1
     Me.lblEmail.Text = "Email"
        '
  'txtEmail
        '
        Me.txtEmail.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
     Me.txtEmail.Location = New System.Drawing.Point(30, 100)
   Me.txtEmail.Name = "txtEmail"
        Me.txtEmail.Size = New System.Drawing.Size(310, 30)
   Me.txtEmail.TabIndex = 2
        '
      'lblUsername
  '
  Me.lblUsername.AutoSize = True
        Me.lblUsername.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
    Me.lblUsername.Location = New System.Drawing.Point(30, 150)
  Me.lblUsername.Name = "lblUsername"
     Me.lblUsername.Size = New System.Drawing.Size(91, 23)
 Me.lblUsername.TabIndex = 3
        Me.lblUsername.Text = "Username"
  '
'txtUsername
        '
        Me.txtUsername.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
        Me.txtUsername.Location = New System.Drawing.Point(30, 180)
        Me.txtUsername.Name = "txtUsername"
        Me.txtUsername.Size = New System.Drawing.Size(310, 30)
  Me.txtUsername.TabIndex = 4
   '
  'lblPassword
'
Me.lblPassword.AutoSize = True
Me.lblPassword.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
     Me.lblPassword.Location = New System.Drawing.Point(30, 230)
        Me.lblPassword.Name = "lblPassword"
     Me.lblPassword.Size = New System.Drawing.Size(84, 23)
   Me.lblPassword.TabIndex = 5
Me.lblPassword.Text = "Password"
        '
        'txtPassword
        '
Me.txtPassword.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
        Me.txtPassword.Location = New System.Drawing.Point(30, 260)
 Me.txtPassword.Name = "txtPassword"
        Me.txtPassword.PasswordChar = Global.Microsoft.VisualBasic.ChrW(42)
        Me.txtPassword.Size = New System.Drawing.Size(310, 30)
      Me.txtPassword.TabIndex = 6
   '
     'btnTambahUser
'
        Me.btnTambahUser.BackColor = System.Drawing.Color.FromArgb(CType(CType(163, Byte), Integer), CType(CType(230, Byte), Integer), CType(CType(193, Byte), Integer))
     Me.btnTambahUser.FlatStyle = System.Windows.Forms.FlatStyle.Flat
Me.btnTambahUser.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
        Me.btnTambahUser.Location = New System.Drawing.Point(30, 320)
        Me.btnTambahUser.Name = "btnTambahUser"
 Me.btnTambahUser.Size = New System.Drawing.Size(310, 40)
        Me.btnTambahUser.TabIndex = 7
        Me.btnTambahUser.Text = "Tambah User"
Me.btnTambahUser.UseVisualStyleBackColor = False
     '
        'btnEdit
  '
        Me.btnEdit.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(220, Byte), Integer), CType(CType(150, Byte), Integer))
   Me.btnEdit.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnEdit.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
   Me.btnEdit.Location = New System.Drawing.Point(30, 380)
        Me.btnEdit.Name = "btnEdit"
     Me.btnEdit.Size = New System.Drawing.Size(145, 40)
        Me.btnEdit.TabIndex = 8
        Me.btnEdit.Text = "Edit"
        Me.btnEdit.UseVisualStyleBackColor = False
'
        'btnDelete
 '
        Me.btnDelete.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(180, Byte), Integer), CType(CType(180, Byte), Integer))
        Me.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnDelete.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
   Me.btnDelete.Location = New System.Drawing.Point(195, 380)
      Me.btnDelete.Name = "btnDelete"
        Me.btnDelete.Size = New System.Drawing.Size(145, 40)
        Me.btnDelete.TabIndex = 9
   Me.btnDelete.Text = "Delete"
        Me.btnDelete.UseVisualStyleBackColor = False
'
     'FormKelolaUser
     '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(240, Byte), Integer))
   Me.ClientSize = New System.Drawing.Size(1200, 620)
        Me.Controls.Add(Me.Panel2)
        Me.Controls.Add(Me.dgvUsers)
        Me.Controls.Add(Me.Panel1)
        Me.Name = "FormKelolaUser"
        Me.Text = "Kelola User - Sistem Paket Lesson"
   Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
  CType(Me.dgvUsers, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel2.ResumeLayout(False)
        Me.Panel2.PerformLayout()
     Me.ResumeLayout(False)
    End Sub

    Friend WithEvents Panel1 As Panel
    Friend WithEvents lblTitle As Label
    Friend WithEvents btnKembali As Button
    Friend WithEvents dgvUsers As DataGridView
  Friend WithEvents Panel2 As Panel
    Friend WithEvents lblFormTitle As Label
    Friend WithEvents lblEmail As Label
  Friend WithEvents txtEmail As TextBox
    Friend WithEvents lblUsername As Label
    Friend WithEvents txtUsername As TextBox
    Friend WithEvents lblPassword As Label
    Friend WithEvents txtPassword As TextBox
    Friend WithEvents btnTambahUser As Button
    Friend WithEvents btnEdit As Button
    Friend WithEvents btnDelete As Button
End Class
