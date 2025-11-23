Public Class UserSession
    Public Shared Property UserId As Integer = 0
    Public Shared Property Username As String = ""
    Public Shared Property Email As String = ""
    Public Shared Property IsLoggedIn As Boolean = False

    Public Shared Sub ClearSession()
        UserId = 0
        Username = ""
  Email = ""
        IsLoggedIn = False
    End Sub
End Class
