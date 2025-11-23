Public Class FormLoginAdmin
    Private Sub FormLoginAdmin_Load(sender As Object, e As EventArgs) Handles MyBase.Load
  Me.StartPosition = FormStartPosition.CenterScreen
     Me.FormBorderStyle = FormBorderStyle.FixedDialog
        Me.MaximizeBox = False
    End Sub

    Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click
Dim kode As String = txtKode.Text.Trim()
     Dim password As String = txtPassword.Text.Trim()

  If String.IsNullOrEmpty(kode) OrElse String.IsNullOrEmpty(password) Then
       MessageBox.Show("Kode admin dan password harus diisi!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning)
       Return
        End If

        ' Query untuk validasi login admin
        Dim query As String = "SELECT id_admin FROM admin WHERE kode_admin = @kode AND password = @password"
  Dim params As New Dictionary(Of String, Object) From {
       {"@kode", kode},
            {"@password", password}
        }

   Dim dt As DataTable = DatabaseHelper.ExecuteQuery(query, params)

        If dt.Rows.Count > 0 Then
' Login berhasil
       Dim formDashboard As New FormDashboardAdmin()
  formDashboard.Show()
            Me.Hide()
     Else
            MessageBox.Show("Kode admin/password salah!", "Login Gagal", MessageBoxButtons.OK, MessageBoxIcon.Error)
      txtPassword.Clear()
End If
End Sub

    Private Sub FormLoginAdmin_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
   Application.Exit()
    End Sub
End Class
