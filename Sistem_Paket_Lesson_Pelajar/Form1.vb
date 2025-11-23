Public Class Form1
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
    ' Test koneksi database
        If Not DatabaseHelper.TestConnection() Then
       MessageBox.Show("Tidak dapat terhubung ke database. Pastikan MySQL sudah berjalan dan database sudah dibuat.", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Application.Exit()
            Return
   End If

        Me.StartPosition = FormStartPosition.CenterScreen
        Me.FormBorderStyle = FormBorderStyle.FixedDialog
     Me.MaximizeBox = False
    End Sub

    Private Sub btnLoginUser_Click(sender As Object, e As EventArgs) Handles btnLoginUser.Click
        Dim formLoginUser As New FormLoginUser()
        formLoginUser.Show()
      Me.Hide()
    End Sub

    Private Sub btnLoginAdmin_Click(sender As Object, e As EventArgs) Handles btnLoginAdmin.Click
      Dim formLoginAdmin As New FormLoginAdmin()
        formLoginAdmin.Show()
        Me.Hide()
    End Sub

    Private Sub Form1_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
    Application.Exit()
    End Sub
End Class
