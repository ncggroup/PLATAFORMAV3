Namespace App
    Public NotInheritable Class AppSession
        Public Sub New(user As CurrentUser, hospitalName As String, workstation As String, version As String, environmentName As String)
            Me.User = user
            Me.HospitalName = hospitalName
            Me.Workstation = workstation
            Me.Version = version
            Me.EnvironmentName = environmentName
        End Sub

        Public ReadOnly Property User As CurrentUser
        Public ReadOnly Property HospitalName As String
        Public ReadOnly Property Workstation As String
        Public ReadOnly Property Version As String
        Public ReadOnly Property EnvironmentName As String

        Public ReadOnly Property UserName As String
            Get
                Return User.FullName
            End Get
        End Property

        Public ReadOnly Property UserRole As String
            Get
                Return User.Profile
            End Get
        End Property

        Public Shared Function CreateDevelopment(Optional user As CurrentUser = Nothing) As AppSession
            Return New AppSession(
                If(user, CurrentUser.CreateAdmin()),
                "Hospital Santa Gema Yurimaguas",
                "DESARROLLO",
                "0.1.0",
                "Modern VB")
        End Function
    End Class
End Namespace
