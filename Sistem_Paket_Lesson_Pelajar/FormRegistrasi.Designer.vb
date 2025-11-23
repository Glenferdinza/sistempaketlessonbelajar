<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FormRegistrasi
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
        Me.lblEmail = New System.Windows.Forms.Label()
        Me.txtEmail = New System.Windows.Forms.TextBox()
        Me.lblUsername = New System.Windows.Forms.Label()
        Me.txtUsername = New System.Windows.Forms.TextBox()
        Me.lblPassword = New System.Windows.Forms.Label()
        Me.txtPassword = New System.Windows.Forms.TextBox()
        Me.btnBuat = New System.Windows.Forms.Button()
        Me.btnKembali = New System.Windows.Forms.Button()
        Me.Panel1.SuspendLayout()
      Me.SuspendLayout()
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(243, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.Panel1.Controls.Add(Me.btnKembali)
        Me.Panel1.Controls.Add(Me.btnBuat)
   Me.Panel1.Controls.Add(Me.txtPassword)
    Me.Panel1.Controls.Add(Me.lblPassword)
        Me.Panel1.Controls.Add(Me.txtUsername)
      Me.Panel1.Controls.Add(Me.lblUsername)
        Me.Panel1.Controls.Add(Me.txtEmail)
        Me.Panel1.Controls.Add(Me.lblEmail)
        Me.Panel1.Controls.Add(Me.lblTitle)
        Me.Panel1.Location = New System.Drawing.Point(50, 30)
        Me.Panel1.Name = "Panel1"
   Me.Panel1.Size = New System.Drawing.Size(400, 450)
        Me.Panel1.TabIndex = 0
        '
        'lblTitle
        '
 Me.lblTitle.AutoSize = True
        Me.lblTitle.Font = New System.Drawing.Font("Segoe UI", 18.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
   Me.lblTitle.Location = New System.Drawing.Point(120, 30)
        Me.lblTitle.Name = "lblTitle"
        Me.lblTitle.Size = New System.Drawing.Size(160, 41)
        Me.lblTitle.TabIndex = 0
        Me.lblTitle.Text = "Registrasi"
        '
   'lblEmail
        '
        Me.lblEmail.AutoSize = True
        Me.lblEmail.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
      Me.lblEmail.Location = New System.Drawing.Point(50, 100)
 Me.lblEmail.Name = "lblEmail"
    Me.lblEmail.Size = New System.Drawing.Size(51, 23)
        Me.lblEmail.TabIndex = 1
        Me.lblEmail.Text = "Email"
      '
        'txtEmail
        '
        Me.txtEmail.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
        Me.txtEmail.Location = New System.Drawing.Point(50, 130)
   Me.txtEmail.Name = "txtEmail"
    Me.txtEmail.Size = New System.Drawing.Size(300, 30)
        Me.txtEmail.TabIndex = 2
        '
        'lblUsername
        '
        Me.lblUsername.AutoSize = True
     Me.lblUsername.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
        Me.lblUsername.Location = New System.Drawing.Point(50, 180)
        Me.lblUsername.Name = "lblUsername"
        Me.lblUsername.Size = New System.Drawing.Size(91, 23)
        Me.lblUsername.TabIndex = 3
        Me.lblUsername.Text = "Username"
    '
        'txtUsername
      '
        Me.txtUsername.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
        Me.txtUsername.Location = New System.Drawing.Point(50, 210)
        Me.txtUsername.Name = "txtUsername"
    Me.txtUsername.Size = New System.Drawing.Size(300, 30)
        Me.txtUsername.TabIndex = 4
        '
        'lblPassword
        '
        Me.lblPassword.AutoSize = True
        Me.lblPassword.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
        Me.lblPassword.Location = New System.Drawing.Point(50, 260)
        Me.lblPassword.Name = "lblPassword"
Me.lblPassword.Size = New System.Drawing.Size(84, 23)
        Me.lblPassword.TabIndex = 5
      Me.lblPassword.Text = "Password"
        '
  'txtPassword
        '
  Me.txtPassword.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
        Me.txtPassword.Location = New System.Drawing.Point(50, 290)
      Me.txtPassword.Name = "txtPassword"
        Me.txtPassword.PasswordChar = Global.Microsoft.VisualBasic.ChrW(42)
    Me.txtPassword.Size = New System.Drawing.Size(300, 30)
 Me.txtPassword.TabIndex = 6
        '
        'btnBuat
        '
Me.btnBuat.BackColor = System.Drawing.Color.FromArgb(CType(CType(163, Byte), Integer), CType(CType(230, Byte), Integer), CType(CType(193, Byte), Integer))
        Me.btnBuat.FlatStyle = System.Windows.Forms.FlatStyle.Flat
   Me.btnBuat.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
  Me.btnBuat.Location = New System.Drawing.Point(230, 360)
    Me.btnBuat.Name = "btnBuat"
        Me.btnBuat.Size = New System.Drawing.Size(120, 40)
        Me.btnBuat.TabIndex = 7
        Me.btnBuat.Text = "Buat"
        Me.btnBuat.UseVisualStyleBackColor = False
        '
        'btnKembali
      '
        Me.btnKembali.BackColor = System.Drawing.Color.FromArgb(CType(CType(230, Byte), Integer), CType(CType(230, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.btnKembali.FlatStyle = System.Windows.Forms.FlatStyle.Flat
 Me.btnKembali.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
     Me.btnKembali.Location = New System.Drawing.Point(50, 360)
        Me.btnKembali.Name = "btnKembali"
      Me.btnKembali.Size = New System.Drawing.Size(120, 40)
 Me.btnKembali.TabIndex = 8
        Me.btnKembali.Text = "Kembali"
        Me.btnKembali.UseVisualStyleBackColor = False
        '
      'FormRegistrasi
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
  Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(500, 520)
        Me.Controls.Add(Me.Panel1)
        Me.Name = "FormRegistrasi"
        Me.Text = "Registrasi User - Sistem Paket Lesson"
   Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
 Me.ResumeLayout(False)
    End Sub

    Friend WithEvents Panel1 As Panel
    Friend WithEvents lblTitle As Label
    Friend WithEvents lblEmail As Label
    Friend WithEvents txtEmail As TextBox
    Friend WithEvents lblUsername As Label
    Friend WithEvents txtUsername As TextBox
    Friend WithEvents lblPassword As Label
    Friend WithEvents txtPassword As TextBox
    Friend WithEvents btnBuat As Button
  Friend WithEvents btnKembali As Button
End Class
