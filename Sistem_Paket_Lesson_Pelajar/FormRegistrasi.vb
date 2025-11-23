Public Class FormRegistrasi
 Private Sub FormRegistrasi_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.StartPosition = FormStartPosition.CenterScreen
        Me.FormBorderStyle = FormBorderStyle.FixedDialog
     Me.MaximizeBox = False
    End Sub

    Private Sub btnBuat_Click(sender As Object, e As EventArgs) Handles btnBuat.Click
        Dim email As String = txtEmail.Text.Trim()
        Dim username As String = txtUsername.Text.Trim()
   Dim password As String = txtPassword.Text.Trim()

        ' Validasi input
        If String.IsNullOrEmpty(email) OrElse String.IsNullOrEmpty(username) OrElse String.IsNullOrEmpty(password) Then
            MessageBox.Show("Semua field harus diisi!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning)
     Return
        End If

      ' Validasi format email
        If Not email.Contains("@") OrElse Not email.Contains(".") Then
            MessageBox.Show("Format email tidak valid!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning)
          Return
        End If

        ' Cek apakah email sudah terdaftar
   Dim checkQuery As String = "SELECT COUNT(*) FROM users WHERE email = @email"
        Dim checkParams As New Dictionary(Of String, Object) From {
            {"@email", email}
        }

   Dim emailCount As Integer = Convert.ToInt32(DatabaseHelper.ExecuteScalar(checkQuery, checkParams))

        If emailCount > 0 Then
  MessageBox.Show("Info: Email sudah terdaftar!", "Email Sudah Terdaftar", MessageBoxButtons.OK, MessageBoxIcon.Information)
            txtEmail.Clear()
     Return
    End If

        ' Insert user baru
        Dim insertQuery As String = "INSERT INTO users (email, username, password) VALUES (@email, @username, @password)"
        Dim insertParams As New Dictionary(Of String, Object) From {
{"@email", email},
  {"@username", username},
            {"@password", password}
        }

        If DatabaseHelper.ExecuteNonQuery(insertQuery, insertParams) Then
        MessageBox.Show("Success: Registrasi berhasil!", "Registrasi Berhasil", MessageBoxButtons.OK, MessageBoxIcon.Information)
            
     ' Kembali ke form login
            Dim formLogin As New FormLoginUser()
       formLogin.Show()
      Me.Close()
  Else
            MessageBox.Show("Registrasi gagal!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End If
    End Sub

Private Sub btnKembali_Click(sender As Object, e As EventArgs) Handles btnKembali.Click
        Dim formLogin As New FormLoginUser()
  formLogin.Show()
        Me.Close()
    End Sub
End Class
