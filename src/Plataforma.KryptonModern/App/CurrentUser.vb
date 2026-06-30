Namespace App
    Public NotInheritable Class CurrentUser
        Public Sub New(userName As String, fullName As String, profile As String)
            Me.UserName = userName
            Me.FullName = fullName
            Me.Profile = profile
        End Sub

        Public ReadOnly Property UserName As String
        Public ReadOnly Property FullName As String
        Public ReadOnly Property Profile As String

        Public Shared Function CreateAdmin() As CurrentUser
            Return New CurrentUser("admin", "Usuario de Prueba", "Administrador")
        End Function
    End Class
End Namespace
