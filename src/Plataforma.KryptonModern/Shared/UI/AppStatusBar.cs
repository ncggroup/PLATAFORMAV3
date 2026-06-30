namespace Plataforma.KryptonModern.Shared.UI;

public sealed class AppStatusBar : UserControl
{
    private readonly Label _stationLabel = new();
    private readonly Label _versionLabel = new();

    public AppStatusBar()
    {
        BackColor = Color.FromArgb(35, 47, 59);
        Height = 30;

        _stationLabel.AutoSize = true;
        _stationLabel.ForeColor = Color.White;
        _stationLabel.Location = new Point(14, 7);

        _versionLabel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        _versionLabel.ForeColor = Color.White;
        _versionLabel.Location = new Point(920, 7);
        _versionLabel.Size = new Size(240, 18);
        _versionLabel.TextAlign = ContentAlignment.MiddleRight;

        Controls.Add(_stationLabel);
        Controls.Add(_versionLabel);
    }

    public void SetStatus(string workstation, string version, string environmentName)
    {
        _stationLabel.Text = $"ESTACION: {workstation}";
        _versionLabel.Text = $"VERSION: {version} | AMBIENTE: {environmentName}";
    }
}
