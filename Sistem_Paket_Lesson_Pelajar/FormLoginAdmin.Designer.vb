<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FormLoginAdmin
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
     Me.lblKode = New System.Windows.Forms.Label()
  Me.txtKode = New System.Windows.Forms.TextBox()
   Me.lblPassword = New System.Windows.Forms.Label()
        Me.txtPassword = New System.Windows.Forms.TextBox()
        Me.btnLogin = New System.Windows.Forms.Button()
     Me.Panel1.SuspendLayout()
        Me.SuspendLayout()
        '
        'Panel1
        '
   Me.Panel1.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(243, Byte), Integer), CType(CType(224, Byte), Integer))
    Me.Panel1.Controls.Add(Me.btnLogin)
Me.Panel1.Controls.Add(Me.txtPassword)
  Me.Panel1.Controls.Add(Me.lblPassword)
  Me.Panel1.Controls.Add(Me.txtKode)
Me.Panel1.Controls.Add(Me.lblKode)
    Me.Panel1.Controls.Add(Me.lblTitle)
        Me.Panel1.Location = New System.Drawing.Point(50, 30)
Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(400, 350)
      Me.Panel1.TabIndex = 0
        '
 'lblTitle
   '
     Me.lblTitle.AutoSize = True
Me.lblTitle.Font = New System.Drawing.Font("Segoe UI", 18.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
        Me.lblTitle.Location = New System.Drawing.Point(90, 30)
    Me.lblTitle.Name = "lblTitle"
     Me.lblTitle.Size = New System.Drawing.Size(215, 41)
    Me.lblTitle.TabIndex = 0
        Me.lblTitle.Text = "Login Admin"
        '
  'lblKode
     '
        Me.lblKode.AutoSize = True
   Me.lblKode.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
  Me.lblKode.Location = New System.Drawing.Point(50, 110)
  Me.lblKode.Name = "lblKode"
   Me.lblKode.Size = New System.Drawing.Size(51, 23)
   Me.lblKode.TabIndex = 1
        Me.lblKode.Text = "Kode"
        '
 'txtKode
   '
        Me.txtKode.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
 Me.txtKode.Location = New System.Drawing.Point(50, 140)
    Me.txtKode.Name = "txtKode"
     Me.txtKode.Size = New System.Drawing.Size(300, 30)
   Me.txtKode.TabIndex = 2
   '
        'lblPassword
   '
   Me.lblPassword.AutoSize = True
        Me.lblPassword.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
   Me.lblPassword.Location = New System.Drawing.Point(50, 190)
        Me.lblPassword.Name = "lblPassword"
        Me.lblPassword.Size = New System.Drawing.Size(84, 23)
        Me.lblPassword.TabIndex = 3
        Me.lblPassword.Text = "Password"
   '
   'txtPassword
   '
   Me.txtPassword.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point)
        Me.txtPassword.Location = New System.Drawing.Point(50, 220)
   Me.txtPassword.Name = "txtPassword"
        Me.txtPassword.PasswordChar = Global.Microsoft.VisualBasic.ChrW(42)
        Me.txtPassword.Size = New System.Drawing.Size(300, 30)
        Me.txtPassword.TabIndex = 4
        '
        'btnLogin
        '
        Me.btnLogin.BackColor = System.Drawing.Color.FromArgb(CType(CType(163, Byte), Integer), CType(CType(230, Byte), Integer), CType(CType(193, Byte), Integer))
Me.btnLogin.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnLogin.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
        Me.btnLogin.Location = New System.Drawing.Point(125, 280)
        Me.btnLogin.Name = "btnLogin"
Me.btnLogin.Size = New System.Drawing.Size(150, 45)
 Me.btnLogin.TabIndex = 5
        Me.btnLogin.Text = "Login"
      Me.btnLogin.UseVisualStyleBackColor = False
     '
   'FormLoginAdmin
  '
   Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 20.0!)
   Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
   Me.ClientSize = New System.Drawing.Size(500, 410)
   Me.Controls.Add(Me.Panel1)
    Me.Name = "FormLoginAdmin"
   Me.Text = "Login Admin - Sistem Paket Lesson"
  Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
   Me.ResumeLayout(False)
    End Sub

    Friend WithEvents Panel1 As Panel
    Friend WithEvents lblTitle As Label
  Friend WithEvents lblKode As Label
    Friend WithEvents txtKode As TextBox
 Friend WithEvents lblPassword As Label
    Friend WithEvents txtPassword As TextBox
Friend WithEvents btnLogin As Button
End Class
