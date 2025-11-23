<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FormProfilUser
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
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
   Me.lblEmailLabel = New System.Windows.Forms.Label()
    Me.lblEmailValue = New System.Windows.Forms.Label()
Me.lblUsername = New System.Windows.Forms.Label()
        Me.txtUsername = New System.Windows.Forms.TextBox()
     Me.lblPassword = New System.Windows.Forms.Label()
        Me.txtPassword = New System.Windows.Forms.TextBox()
    Me.btnEditProfile = New System.Windows.Forms.Button()
        Me.btnClose = New System.Windows.Forms.Button()
     Me.Panel1.SuspendLayout()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
   Me.SuspendLayout()
 '
        'Panel1
        '
   Me.Panel1.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(243, Byte), Integer), CType(CType(224, Byte), Integer))
  Me.Panel1.Controls.Add(Me.btnClose)
        Me.Panel1.Controls.Add(Me.btnEditProfile)
   Me.Panel1.Controls.Add(Me.txtPassword)
   Me.Panel1.Controls.Add(Me.lblPassword)
        Me.Panel1.Controls.Add(Me.txtUsername)
      Me.Panel1.Controls.Add(Me.lblUsername)
        Me.Panel1.Controls.Add(Me.lblEmailValue)
        Me.Panel1.Controls.Add(Me.lblEmailLabel)
        Me.Panel1.Controls.Add(Me.PictureBox1)
   Me.Panel1.Location = New System.Drawing.Point(30, 20)
        Me.Panel1.Name = "Panel1"
   Me.Panel1.Size = New System.Drawing.Size(400, 500)
        Me.Panel1.TabIndex = 0
        '
        'PictureBox1
   '
        Me.PictureBox1.BackColor = System.Drawing.Color.LightGray
        Me.PictureBox1.Location = New System.Drawing.Point(135, 30)
Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(130, 130)
        Me.PictureBox1.TabIndex = 0
        Me.PictureBox1.TabStop = False
      '
 'lblEmailLabel
     '
      Me.lblEmailLabel.AutoSize = True
        Me.lblEmailLabel.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
    Me.lblEmailLabel.Location = New System.Drawing.Point(50, 190)
   Me.lblEmailLabel.Name = "lblEmailLabel"
    Me.lblEmailLabel.Size = New System.Drawing.Size(56, 23)
     Me.lblEmailLabel.TabIndex = 1
  Me.lblEmailLabel.Text = "Email"
     '
    'lblEmailValue
 '
     Me.lblEmailValue.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
 Me.lblEmailValue.Location = New System.Drawing.Point(50, 220)
        Me.lblEmailValue.Name = "lblEmailValue"
   Me.lblEmailValue.Size = New System.Drawing.Size(300, 25)
   Me.lblEmailValue.TabIndex = 2
  Me.lblEmailValue.Text = "email@example.com"
        '
        'lblUsername
   '
        Me.lblUsername.AutoSize = True
        Me.lblUsername.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
     Me.lblUsername.Location = New System.Drawing.Point(50, 270)
     Me.lblUsername.Name = "lblUsername"
   Me.lblUsername.Size = New System.Drawing.Size(91, 23)
  Me.lblUsername.TabIndex = 3
   Me.lblUsername.Text = "Username"
        '
   'txtUsername
        '
        Me.txtUsername.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
        Me.txtUsername.Location = New System.Drawing.Point(50, 300)
        Me.txtUsername.Name = "txtUsername"
        Me.txtUsername.Size = New System.Drawing.Size(300, 30)
Me.txtUsername.TabIndex = 4
        '
        'lblPassword
        '
        Me.lblPassword.AutoSize = True
      Me.lblPassword.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
Me.lblPassword.Location = New System.Drawing.Point(50, 350)
     Me.lblPassword.Name = "lblPassword"
        Me.lblPassword.Size = New System.Drawing.Size(84, 23)
    Me.lblPassword.TabIndex = 5
        Me.lblPassword.Text = "Password"
        '
   'txtPassword
        '
        Me.txtPassword.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
        Me.txtPassword.Location = New System.Drawing.Point(50, 380)
  Me.txtPassword.Name = "txtPassword"
  Me.txtPassword.PasswordChar = Global.Microsoft.VisualBasic.ChrW(42)
  Me.txtPassword.Size = New System.Drawing.Size(300, 30)
   Me.txtPassword.TabIndex = 6
        '
    'btnEditProfile
        '
        Me.btnEditProfile.BackColor = System.Drawing.Color.FromArgb(CType(CType(163, Byte), Integer), CType(CType(230, Byte), Integer), CType(CType(193, Byte), Integer))
        Me.btnEditProfile.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnEditProfile.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
        Me.btnEditProfile.Location = New System.Drawing.Point(50, 440)
        Me.btnEditProfile.Name = "btnEditProfile"
        Me.btnEditProfile.Size = New System.Drawing.Size(140, 40)
 Me.btnEditProfile.TabIndex = 7
        Me.btnEditProfile.Text = "Edit Profile"
        Me.btnEditProfile.UseVisualStyleBackColor = False
        '
        'btnClose
     '
   Me.btnClose.BackColor = System.Drawing.Color.FromArgb(CType(CType(230, Byte), Integer), CType(CType(230, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat
     Me.btnClose.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
        Me.btnClose.Location = New System.Drawing.Point(210, 440)
        Me.btnClose.Name = "btnClose"
Me.btnClose.Size = New System.Drawing.Size(140, 40)
  Me.btnClose.TabIndex = 8
        Me.btnClose.Text = "Tutup"
        Me.btnClose.UseVisualStyleBackColor = False
        '
  'FormProfilUser
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 20.0!)
     Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(460, 540)
        Me.Controls.Add(Me.Panel1)
        Me.Name = "FormProfilUser"
    Me.Text = "Profil User - Sistem Paket Lesson"
  Me.Panel1.ResumeLayout(False)
   Me.Panel1.PerformLayout()
CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
  End Sub

    Friend WithEvents Panel1 As Panel
  Friend WithEvents PictureBox1 As PictureBox
  Friend WithEvents lblEmailLabel As Label
    Friend WithEvents lblEmailValue As Label
    Friend WithEvents lblUsername As Label
    Friend WithEvents txtUsername As TextBox
    Friend WithEvents lblPassword As Label
    Friend WithEvents txtPassword As TextBox
    Friend WithEvents btnEditProfile As Button
    Friend WithEvents btnClose As Button
End Class
