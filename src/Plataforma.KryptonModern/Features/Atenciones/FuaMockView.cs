using Plataforma.KryptonModern.Shared.UI;

namespace Plataforma.KryptonModern.Features.Atenciones;

public sealed class FuaMockView : UserControl
{
    public FuaMockView(AtencionRecord atencion)
    {
        BackColor = AppColors.Surface;
        Padding = new Padding(24);

        var title = new Label
        {
            Dock = DockStyle.Top,
            Font = new Font("Segoe UI", 16F, FontStyle.Bold),
            ForeColor = AppColors.PrimaryText,
            Height = 42,
            Text = $"FUA {atencion.Fua}"
        };

        var summary = new TableLayoutPanel
        {
            ColumnCount = 2,
            Dock = DockStyle.Top,
            Height = 210,
            Padding = new Padding(0, 12, 0, 0)
        };

        summary.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 160));
        summary.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

        AddRow(summary, "Cuenta", atencion.Cuenta);
        AddRow(summary, "Paciente", atencion.Paciente);
        AddRow(summary, "Fecha", atencion.Fecha.ToString("dd/MM/yyyy"));
        AddRow(summary, "Servicio", atencion.Servicio);
        AddRow(summary, "Estado", atencion.Estado);
        AddRow(summary, "Observaciones", atencion.Observaciones);

        var note = new Label
        {
            Dock = DockStyle.Top,
            Font = new Font("Segoe UI", 10F),
            ForeColor = AppColors.SecondaryText,
            Height = 56,
            Text = "Vista mock para validar navegacion Atenciones SIS -> FUA. No ejecuta validaciones, guardado, envio ni SPs."
        };

        Controls.Add(note);
        Controls.Add(summary);
        Controls.Add(title);
    }

    private static void AddRow(TableLayoutPanel table, string label, string value)
    {
        var row = table.RowCount++;
        table.RowStyles.Add(new RowStyle(SizeType.Absolute, 32));

        table.Controls.Add(new Label
        {
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 9F, FontStyle.Bold),
            ForeColor = AppColors.SecondaryText,
            Text = label,
            TextAlign = ContentAlignment.MiddleLeft
        }, 0, row);

        table.Controls.Add(new Label
        {
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 9F),
            ForeColor = AppColors.PrimaryText,
            Text = value,
            TextAlign = ContentAlignment.MiddleLeft
        }, 1, row);
    }
}
