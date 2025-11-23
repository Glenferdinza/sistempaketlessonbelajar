<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FormPaketBundling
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
    Me.lblGreeting = New System.Windows.Forms.Label()
    Me.btnProfil = New System.Windows.Forms.Button()
    Me.btnLogout = New System.Windows.Forms.Button()
    Me.pnlPaketContainer = New System.Windows.Forms.Panel()
    Me.pnlHeader.SuspendLayout()
     Me.SuspendLayout()
        '
    'pnlHeader
        '
 Me.pnlHeader.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(243, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.pnlHeader.Controls.Add(Me.btnLogout)
   Me.pnlHeader.Controls.Add(Me.btnProfil)
Me.pnlHeader.Controls.Add(Me.lblGreeting)
        Me.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlHeader.Location = New System.Drawing.Point(0, 0)
        Me.pnlHeader.Name = "pnlHeader"
     Me.pnlHeader.Size = New System.Drawing.Size(1000, 80)
    Me.pnlHeader.TabIndex = 0
 '
      'lblGreeting
        '
        Me.lblGreeting.AutoSize = True
   Me.lblGreeting.Font = New System.Drawing.Font("Segoe UI", 16.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
        Me.lblGreeting.Location = New System.Drawing.Point(30, 22)
   Me.lblGreeting.Name = "lblGreeting"
        Me.lblGreeting.Size = New System.Drawing.Size(351, 37)
     Me.lblGreeting.TabIndex = 0
        Me.lblGreeting.Text = "Halo Admin, Bundling Collection"
      '
   'btnProfil
        '
        Me.btnProfil.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.btnProfil.BackColor = System.Drawing.Color.FromArgb(CType(CType(163, Byte), Integer), CType(CType(230, Byte), Integer), CType(CType(193, Byte), Integer))
     Me.btnProfil.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnProfil.FlatAppearance.BorderSize = 0
   Me.btnProfil.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnProfil.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
        Me.btnProfil.Location = New System.Drawing.Point(750, 20)
     Me.btnProfil.Name = "btnProfil"
   Me.btnProfil.Size = New System.Drawing.Size(100, 40)
    Me.btnProfil.TabIndex = 1
        Me.btnProfil.Text = "PROFIL"
        Me.btnProfil.UseVisualStyleBackColor = False
        '
        'btnLogout
      '
        Me.btnLogout.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
    Me.btnLogout.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(180, Byte), Integer), CType(CType(180, Byte), Integer))
        Me.btnLogout.Cursor = System.Windows.Forms.Cursors.Hand
    Me.btnLogout.FlatAppearance.BorderSize = 0
   Me.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnLogout.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point)
      Me.btnLogout.Location = New System.Drawing.Point(870, 20)
        Me.btnLogout.Name = "btnLogout"
        Me.btnLogout.Size = New System.Drawing.Size(100, 40)
        Me.btnLogout.TabIndex = 2
        Me.btnLogout.Text = "LOGOUT"
        Me.btnLogout.UseVisualStyleBackColor = False
        '
        'pnlPaketContainer
        '
        Me.pnlPaketContainer.AutoScroll = True
        Me.pnlPaketContainer.BackColor = System.Drawing.Color.FromArgb(CType(CType(245, Byte), Integer), CType(CType(245, Byte), Integer), CType(CType(245, Byte), Integer))
        Me.pnlPaketContainer.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlPaketContainer.Location = New System.Drawing.Point(0, 80)
        Me.pnlPaketContainer.Name = "pnlPaketContainer"
        Me.pnlPaketContainer.Size = New System.Drawing.Size(1000, 620)
   Me.pnlPaketContainer.TabIndex = 1
  '
     'FormPaketBundling
    '
     Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 20.0!)
     Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
      Me.ClientSize = New System.Drawing.Size(1000, 700)
    Me.Controls.Add(Me.pnlPaketContainer)
        Me.Controls.Add(Me.pnlHeader)
        Me.Name = "FormPaketBundling"
Me.Text = "Paket Bundling - Sistem Paket Lesson"
        Me.pnlHeader.ResumeLayout(False)
      Me.pnlHeader.PerformLayout()
        Me.ResumeLayout(False)
    End Sub

    Friend WithEvents pnlHeader As Panel
    Friend WithEvents lblGreeting As Label
  Friend WithEvents btnProfil As Button
    Friend WithEvents btnLogout As Button
  Friend WithEvents pnlPaketContainer As Panel
End Class
