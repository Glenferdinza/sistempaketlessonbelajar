Public Class FormDashboardAdmin
    Private Sub FormDashboardAdmin_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Set form properties untuk tampilan optimal
        Me.StartPosition = FormStartPosition.CenterScreen
        Me.FormBorderStyle = FormBorderStyle.FixedSingle
        Me.MaximizeBox = True
    End Sub

    Private Sub btnKelolaUser_Click(sender As Object, e As EventArgs) Handles btnKelolaUser.Click
        Dim formKelolaUser As New FormKelolaUser()
        formKelolaUser.ShowDialog()
    End Sub

    Private Sub btnKelolaData_Click(sender As Object, e As EventArgs) Handles btnKelolaData.Click
        Dim formKelolaPaket As New FormKelolaPaket()
        formKelolaPaket.ShowDialog()
    End Sub

    Private Sub btnLogout_Click(sender As Object, e As EventArgs) Handles btnLogout.Click
        Dim result As DialogResult = MessageBox.Show("Apakah Anda yakin ingin keluar dari sistem?" & vbCrLf & vbCrLf & "Klik YES untuk logout, NO untuk kembali.", 
            "Konfirmasi Logout", 
            MessageBoxButtons.YesNo, 
            MessageBoxIcon.Exclamation)
        
        If result = DialogResult.Yes Then
            Dim formLoginAdmin As New FormLoginAdmin()
            formLoginAdmin.Show()
            Me.Close()
        End If
    End Sub

    Private Sub FormDashboardAdmin_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
        Application.Exit()
    End Sub
End Class
