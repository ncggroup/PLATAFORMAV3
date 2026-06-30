Namespace Shell
    Public NotInheritable Class WorkspaceService
        Private ReadOnly _tabs As TabControl

        Public Sub New(tabs As TabControl)
            _tabs = tabs
        End Sub

        Public Sub Open([module] As ModuleDefinition)
            Dim context = New ModuleContext(Me)
            OpenTab([module].Key, [module].Title, [module].ViewFactory(context), [module].OpenMode)
        End Sub

        Public Sub OpenTab(key As String, title As String, view As Control, openMode As ModuleOpenMode)
            If openMode = ModuleOpenMode.SingleTab Then
                For Each existing As TabPage In _tabs.TabPages
                    If String.Equals(Convert.ToString(existing.Tag), key, StringComparison.OrdinalIgnoreCase) Then
                        _tabs.SelectedTab = existing
                        Return
                    End If
                Next
            End If

            view.Dock = DockStyle.Fill

            Dim page = New TabPage(title) With {.Tag = key}
            page.Controls.Add(view)
            _tabs.TabPages.Add(page)
            _tabs.SelectedTab = page
        End Sub
    End Class
End Namespace
