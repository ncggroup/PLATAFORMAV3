Imports Plataforma.KryptonModern.[Shared].UI

Namespace Features.Atenciones
    Public NotInheritable Class FuaMockView
        Inherits UserControl

        Public Sub New(atencion As AtencionRecord)
            BackColor = Color.White

            Dim title = New Label With {
                .Dock = DockStyle.Top,
                .Font = New Font("Segoe UI", 16.0F, FontStyle.Bold),
                .Height = 48,
                .Padding = New Padding(24, 12, 0, 0),
                .Text = $"FUA Mock - Cuenta {atencion.Cuenta}"
            }

            Dim body = New Label With {
                .Dock = DockStyle.Fill,
                .Font = New Font("Segoe UI", 10.0F),
                .ForeColor = AppColors.SecondaryText,
                .Padding = New Padding(24),
                .Text = $"Paciente: {atencion.Paciente}{Environment.NewLine}FUA: {atencion.Fua}{Environment.NewLine}Servicio: {atencion.Servicio}{Environment.NewLine}Estado: {atencion.Estado}"
            }

            Controls.Add(body)
            Controls.Add(title)
        End Sub
    End Class
End Namespace
