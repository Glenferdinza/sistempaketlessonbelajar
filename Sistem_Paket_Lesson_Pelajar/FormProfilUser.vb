Public Class FormProfilUser
    Private Sub FormProfilUser_Load(sender As Object, e As EventArgs) Handles MyBase.Load
Me.StartPosition = FormStartPosition.CenterScreen
   Me.FormBorderStyle = FormBorderStyle.FixedDialog
   Me.MaximizeBox = False

  LoadUserProfile()
    End Sub

    Private Sub LoadUserProfile()
        ' Load data user dari database
   Dim query As String = "SELECT username, email FROM users WHERE id_user = @userId"
 Dim params As New Dictionary(Of String, Object) From {
   {"@userId", UserSession.UserId}
        }

        Dim dt As DataTable = DatabaseHelper.ExecuteQuery(query, params)

  If dt.Rows.Count > 0 Then
  lblEmailValue.Text = dt.Rows(0)("email").ToString()
   txtUsername.Text = dt.Rows(0)("username").ToString()
  End If

        ' Kosongkan password field
     txtPassword.Clear()
    End Sub

    Private Sub btnEditProfile_Click(sender As Object, e As EventArgs) Handles btnEditProfile.Click
   Dim username As String = txtUsername.Text.Trim()
   Dim password As String = txtPassword.Text.Trim()

   ' Validasi minimal username diisi
    If String.IsNullOrEmpty(username) Then
MessageBox.Show("Username tidak boleh kosong!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
     End If

        ' Update username dan password jika diisi
        Dim updateQuery As String
     Dim updateParams As New Dictionary(Of String, Object)

   If Not String.IsNullOrEmpty(password) Then
       ' Update username dan password
   updateQuery = "UPDATE users SET username = @username, password = @password WHERE id_user = @userId"
   updateParams.Add("@username", username)
            updateParams.Add("@password", password)
      updateParams.Add("@userId", UserSession.UserId)
        Else
       ' Update username saja
       updateQuery = "UPDATE users SET username = @username WHERE id_user = @userId"
  updateParams.Add("@username", username)
     updateParams.Add("@userId", UserSession.UserId)
        End If

 If DatabaseHelper.ExecuteNonQuery(updateQuery, updateParams) Then
       MessageBox.Show("Data berhasil diubah!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
     
        ' Update session
            UserSession.Username = username
   
            ' Reload profil
      LoadUserProfile()
        Else
            MessageBox.Show("Gagal mengubah data!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End If
    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
  Me.Close()
    End Sub
End Class
