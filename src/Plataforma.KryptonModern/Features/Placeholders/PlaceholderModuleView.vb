Imports Plataforma.KryptonModern.[Shared].UI

Namespace Features.Placeholders
    Public NotInheritable Class PlaceholderModuleView
        Inherits UserControl

        Public Sub New(title As String, description As String, note As String)
            BackColor = Color.White

            Dim panel = New Panel With {
                .Dock = DockStyle.Fill,
                .Padding = New Padding(28)
            }

            panel.Controls.Add(New Label With {
                .Dock = DockStyle.Top,
                .Font = New Font("Segoe UI", 18.0F, FontStyle.Bold),
                .ForeColor = AppColors.PrimaryText,
                .Height = 42,
                .Text = title
            })

            panel.Controls.Add(New Label With {
                .Dock = DockStyle.Top,
                .Font = New Font("Segoe UI", 10.0F),
                .ForeColor = AppColors.SecondaryText,
                .Height = 56,
                .Text = description
            })

            panel.Controls.Add(New Label With {
                .Dock = DockStyle.Top,
                .Font = New Font("Segoe UI", 9.0F),
                .ForeColor = AppColors.SecondaryText,
                .Height = 42,
                .Text = note
            })

            Controls.Add(panel)
        End Sub
    End Class
End Namespace
