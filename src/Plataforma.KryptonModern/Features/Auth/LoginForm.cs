using Krypton.Toolkit;
using Plataforma.KryptonModern.App;
using Plataforma.KryptonModern.Shared.UI;

namespace Plataforma.KryptonModern.Features.Auth;

public partial class LoginForm : KryptonForm
{
    private readonly TextBox _userTextBox = new();
    private readonly TextBox _passwordTextBox = new();
    private readonly Label _errorLabel = new();

    public AppSession? Session { get; private set; }

    public LoginForm()
    {
        Text = "Ingreso";
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ClientSize = new Size(440, 300);

        BuildLayout();
    }

    private void BuildLayout()
    {
        var root = new TableLayoutPanel
        {
            ColumnCount = 1,
            Dock = DockStyle.Fill,
            Padding = new Padding(28, 24, 28, 22),
            RowCount = 6
        };

        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 44));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 58));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 58));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 30));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 46));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        var title = new Label
        {
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 15F, FontStyle.Bold),
            ForeColor = AppColors.PrimaryText,
            Text = "PLATAFORMA V3"
        };

        ConfigureTextInput(_userTextBox, "Usuario", "admin");
        ConfigureTextInput(_passwordTextBox, "Clave", "admin");
        _passwordTextBox.UseSystemPasswordChar = true;

        _errorLabel.Dock = DockStyle.Fill;
        _errorLabel.ForeColor = Color.Firebrick;
        _errorLabel.TextAlign = ContentAlignment.MiddleLeft;

        var actions = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.RightToLeft,
            WrapContents = false
        };

        var enterButton = new KryptonButton
        {
            Size = new Size(112, 34),
            Values = { Text = "Ingresar" }
        };
        enterButton.Click += (_, _) => TrySubmit();

        var cancelButton = new KryptonButton
        {
            Size = new Size(96, 34),
            Values = { Text = "Cancelar" }
        };
        cancelButton.Click += (_, _) =>
        {
            DialogResult = DialogResult.Cancel;
            Close();
        };

        actions.Controls.Add(enterButton);
        actions.Controls.Add(cancelButton);

        root.Controls.Add(title, 0, 0);
        root.Controls.Add(_userTextBox, 0, 1);
        root.Controls.Add(_passwordTextBox, 0, 2);
        root.Controls.Add(_errorLabel, 0, 3);
        root.Controls.Add(actions, 0, 4);

        AcceptButton = enterButton;
        CancelButton = cancelButton;
        Controls.Add(root);
    }

    private static void ConfigureTextInput(TextBox textBox, string placeholder, string value)
    {
        textBox.Dock = DockStyle.Fill;
        textBox.Font = new Font("Segoe UI", 11F);
        textBox.Margin = new Padding(0, 7, 0, 7);
        textBox.PlaceholderText = placeholder;
        textBox.Text = value;
    }

    private void TrySubmit()
    {
        if (MockAuthService.TryLogin(_userTextBox.Text, _passwordTextBox.Text, out var session))
        {
            Session = session;
            DialogResult = DialogResult.OK;
            Close();
            return;
        }

        _errorLabel.Text = "Usuario o clave incorrectos.";
        _passwordTextBox.SelectAll();
        _passwordTextBox.Focus();
    }
}
