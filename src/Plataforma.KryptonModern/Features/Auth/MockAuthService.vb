Imports Plataforma.KryptonModern.App

Namespace Features.Auth
    Public NotInheritable Class MockAuthService
        Public Shared Function TryLogin(userName As String, password As String, ByRef session As AppSession) As Boolean
            Dim normalizedUser = userName.Trim().ToLowerInvariant()
            Dim currentUser As CurrentUser = Nothing

            Select Case normalizedUser
                Case "admin"
                    If password = "admin" Then currentUser = New CurrentUser("admin", "Usuario de Prueba", "Administrador")
                Case "coordinador"
                    If password = "coord" Then currentUser = New CurrentUser("coordinador", "Coordinador SIS", "Coordinador")
                Case "auditor"
                    If password = "auditor" Then currentUser = New CurrentUser("auditor", "Auditor Prestacional", "Auditor")
                Case "digitador"
                    If password = "digitador" Then currentUser = New CurrentUser("digitador", "Digitador FUA", "Digitador")
                Case "profesional"
                    If password = "profesional" Then currentUser = New CurrentUser("profesional", "Profesional Salud", "Profesional")
            End Select

            If currentUser Is Nothing Then
                session = Nothing
                Return False
            End If

            session = AppSession.CreateDevelopment(currentUser)
            Return True
        End Function

        Private Sub New()
        End Sub
    End Class
End Namespace
