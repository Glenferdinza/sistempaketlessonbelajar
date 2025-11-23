Public Class FormKelolaUser
    Private Sub FormKelolaUser_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.WindowState = FormWindowState.Maximized
        LoadDataUser()
    End Sub

    Private Sub LoadDataUser()
        Dim query As String = "SELECT id_user AS ID, username AS Username, email AS Email, created_at AS 'Tanggal Daftar' FROM users ORDER BY id_user"
        Dim dt As DataTable = DatabaseHelper.ExecuteQuery(query)
        
        dgvUsers.DataSource = dt
        dgvUsers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvUsers.ReadOnly = True
        dgvUsers.SelectionMode = DataGridViewSelectionMode.FullRowSelect
    End Sub

    Private Sub btnTambahUser_Click(sender As Object, e As EventArgs) Handles btnTambahUser.Click
        Dim email As String = txtEmail.Text.Trim()
        Dim username As String = txtUsername.Text.Trim()
        Dim password As String = txtPassword.Text.Trim()

        If String.IsNullOrEmpty(email) OrElse String.IsNullOrEmpty(username) OrElse String.IsNullOrEmpty(password) Then
            MessageBox.Show("Semua field harus diisi!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        ' Cek apakah email sudah terdaftar
        Dim checkQuery As String = "SELECT COUNT(*) FROM users WHERE email = @email"
        Dim checkParams As New Dictionary(Of String, Object) From {{"@email", email}}
        Dim emailCount As Integer = Convert.ToInt32(DatabaseHelper.ExecuteScalar(checkQuery, checkParams))

        If emailCount > 0 Then
            MessageBox.Show("Tambah user gagal, email sudah terdaftar!", "Email Sudah Terdaftar", MessageBoxButtons.OK, MessageBoxIcon.Warning)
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
            MessageBox.Show("User berhasil ditambah!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
            ClearTextBoxes()
            LoadDataUser()
        End If
    End Sub

    Private Sub btnEdit_Click(sender As Object, e As EventArgs) Handles btnEdit.Click
        If dgvUsers.SelectedRows.Count = 0 Then
            MessageBox.Show("Pilih user yang akan diedit!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim idUser As Integer = Convert.ToInt32(dgvUsers.SelectedRows(0).Cells("ID").Value)
        Dim username As String = txtUsername.Text.Trim()
        Dim password As String = txtPassword.Text.Trim()

        If String.IsNullOrEmpty(username) Then
            MessageBox.Show("Username tidak boleh kosong!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim updateQuery As String
        Dim updateParams As New Dictionary(Of String, Object)

        If Not String.IsNullOrEmpty(password) Then
            updateQuery = "UPDATE users SET username = @username, password = @password WHERE id_user = @id"
            updateParams.Add("@username", username)
            updateParams.Add("@password", password)
            updateParams.Add("@id", idUser)
        Else
            updateQuery = "UPDATE users SET username = @username WHERE id_user = @id"
            updateParams.Add("@username", username)
            updateParams.Add("@id", idUser)
        End If

        If DatabaseHelper.ExecuteNonQuery(updateQuery, updateParams) Then
            MessageBox.Show("Data user berhasil diubah!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
            ClearTextBoxes()
            LoadDataUser()
        End If
    End Sub

    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        If dgvUsers.SelectedRows.Count = 0 Then
            MessageBox.Show("Pilih user yang akan dihapus!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim result As DialogResult = MessageBox.Show("Apakah Anda yakin ingin menghapus user ini?" & vbCrLf & vbCrLf & "Data user akan dihapus permanen!" & vbCrLf & "Klik YES untuk hapus, NO untuk batal.", 
     "Konfirmasi Hapus", 
 MessageBoxButtons.YesNo, 
     MessageBoxIcon.Warning)
        
        If result = DialogResult.Yes Then
            Dim idUser As Integer = Convert.ToInt32(dgvUsers.SelectedRows(0).Cells("ID").Value)
        
            Dim deleteQuery As String = "DELETE FROM users WHERE id_user = @id"
            Dim deleteParams As New Dictionary(Of String, Object) From {{"@id", idUser}}

            If DatabaseHelper.ExecuteNonQuery(deleteQuery, deleteParams) Then
                MessageBox.Show("User telah berhasil dihapus!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
                ClearTextBoxes()
                LoadDataUser()
            End If
        End If
    End Sub

    Private Sub dgvUsers_SelectionChanged(sender As Object, e As EventArgs) Handles dgvUsers.SelectionChanged
        If dgvUsers.SelectedRows.Count > 0 Then
            txtEmail.Text = dgvUsers.SelectedRows(0).Cells("Email").Value.ToString()
            txtUsername.Text = dgvUsers.SelectedRows(0).Cells("Username").Value.ToString()
            txtPassword.Clear()
        End If
    End Sub

    Private Sub ClearTextBoxes()
        txtEmail.Clear()
        txtUsername.Clear()
        txtPassword.Clear()
    End Sub

    Private Sub btnKembali_Click(sender As Object, e As EventArgs) Handles btnKembali.Click
        Me.Close()
    End Sub
End Class
