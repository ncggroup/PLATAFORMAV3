Imports Plataforma.KryptonModern.Features.Auth
Imports Plataforma.KryptonModern.Shell

Public Module Program
    <STAThread>
    Public Sub Main()
        Application.EnableVisualStyles()
        Application.SetCompatibleTextRenderingDefault(False)

        Using login As New LoginForm()
            If login.ShowDialog() = DialogResult.OK AndAlso login.Session IsNot Nothing Then
                Application.Run(New MainShellForm(login.Session))
            End If
        End Using
    End Sub
End Module
