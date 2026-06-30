Namespace Shell
    Public NotInheritable Class ModuleContext
        Private ReadOnly _workspace As WorkspaceService

        Public Sub New(workspace As WorkspaceService)
            _workspace = workspace
        End Sub

        Public Sub OpenTab(key As String, title As String, view As Control, openMode As ModuleOpenMode)
            _workspace.OpenTab(key, title, view, openMode)
        End Sub
    End Class
End Namespace
