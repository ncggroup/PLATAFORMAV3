Namespace Shell
    Public NotInheritable Class ModuleDefinition
        Public Sub New(key As String, title As String, groupName As String, openMode As ModuleOpenMode, allowedProfiles As ISet(Of String), viewFactory As Func(Of ModuleContext, Control))
            Me.Key = key
            Me.Title = title
            Me.GroupName = groupName
            Me.OpenMode = openMode
            Me.AllowedProfiles = allowedProfiles
            Me.ViewFactory = viewFactory
        End Sub

        Public ReadOnly Property Key As String
        Public ReadOnly Property Title As String
        Public ReadOnly Property GroupName As String
        Public ReadOnly Property OpenMode As ModuleOpenMode
        Public ReadOnly Property AllowedProfiles As ISet(Of String)
        Public ReadOnly Property ViewFactory As Func(Of ModuleContext, Control)
    End Class
End Namespace
