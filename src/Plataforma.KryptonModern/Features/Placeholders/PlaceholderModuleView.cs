using Plataforma.KryptonModern.Shared.UI;

namespace Plataforma.KryptonModern.Features.Placeholders;

public sealed class PlaceholderModuleView : UserControl
{
    public PlaceholderModuleView(string title, string summary, string note)
    {
        BackColor = AppColors.Surface;
        Padding = new Padding(24);

        var titleLabel = new Label
        {
            AutoSize = false,
            Dock = DockStyle.Top,
            Font = new Font("Segoe UI", 16F, FontStyle.Bold),
            ForeColor = AppColors.PrimaryText,
            Height = 38,
            Text = title
        };

        var summaryLabel = new Label
        {
            AutoSize = false,
            Dock = DockStyle.Top,
            Font = new Font("Segoe UI", 10.5F),
            ForeColor = AppColors.SecondaryText,
            Height = 32,
            Text = summary
        };

        var notePanel = new Panel
        {
            BackColor = AppColors.Navigation,
            Dock = DockStyle.Top,
            Height = 86,
            Padding = new Padding(16)
        };

        var noteLabel = new Label
        {
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 9.5F),
            ForeColor = AppColors.PrimaryText,
            Text = note,
            TextAlign = ContentAlignment.MiddleLeft
        };

        notePanel.Controls.Add(noteLabel);

        Controls.Add(notePanel);
        Controls.Add(summaryLabel);
        Controls.Add(titleLabel);
    }
}
