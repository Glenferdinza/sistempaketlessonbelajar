Public Class FormLoginUser
    Private Sub FormLoginUser_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Set form properties
        Me.StartPosition = FormStartPosition.CenterScreen
        Me.FormBorderStyle = FormBorderStyle.FixedDialog
        Me.MaximizeBox = False
    End Sub

    Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click
        Dim username As String = txtUsername.Text.Trim()
        Dim password As String = txtPassword.Text.Trim()

        If String.IsNullOrEmpty(username) OrElse String.IsNullOrEmpty(password) Then
            MessageBox.Show("Username dan password harus diisi!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        ' Query untuk validasi login
        Dim query As String = "SELECT id_user, username, email FROM users WHERE username = @username AND password = @password"
        Dim params As New Dictionary(Of String, Object) From {
      {"@username", username},
                {"@password", password}
            }

        Dim dt As DataTable = DatabaseHelper.ExecuteQuery(query, params)

        If dt.Rows.Count > 0 Then
            ' Login berhasil
            Dim userId As Integer = Convert.ToInt32(dt.Rows(0)("id_user"))
            Dim userNameFromDb As String = dt.Rows(0)("username").ToString()
            Dim userEmail As String = dt.Rows(0)("email").ToString()

            ' Simpan data user ke session
            UserSession.UserId = userId
            UserSession.Username = userNameFromDb
            UserSession.Email = userEmail
            UserSession.IsLoggedIn = True

            ' Buka form paket bundling
            Dim formPaket As New FormPaketBundling()
            formPaket.Show()
            Me.Hide()
        Else
            MessageBox.Show("Username/Password salah!", "Login Gagal", MessageBoxButtons.OK, MessageBoxIcon.Error)
            txtPassword.Clear()
        End If
    End Sub

    Private Sub btnRegistrasi_Click(sender As Object, e As EventArgs) Handles btnRegistrasi.Click
        Dim formReg As New FormRegistrasi()
        formReg.Show()
        Me.Hide()
    End Sub

    Private Sub FormLoginUser_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
        Application.Exit()
    End Sub
End Class
