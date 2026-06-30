using Krypton.Toolkit;
using Plataforma.KryptonModern.Shared.UI;

namespace Plataforma.KryptonModern.Shell;

partial class MainShellForm
{
    private System.ComponentModel.IContainer components = null;
    private TableLayoutPanel rootLayout;
    private Panel appBarPanel;
    private Panel ribbonPanel;
    private FlowLayoutPanel menuTabsPanel;
    private Label hospitalLabel;
    private Label userLabel;
    private FlowLayoutPanel navigationPanel;
    private TabControl workspaceTabs;
    private AppStatusBar statusBar;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components is not null)
        {
            components.Dispose();
        }

        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        rootLayout = new TableLayoutPanel();
        appBarPanel = new Panel();
        ribbonPanel = new Panel();
        menuTabsPanel = new FlowLayoutPanel();
        hospitalLabel = new Label();
        userLabel = new Label();
        navigationPanel = new FlowLayoutPanel();
        workspaceTabs = new TabControl();
        statusBar = new AppStatusBar();
        rootLayout.SuspendLayout();
        appBarPanel.SuspendLayout();
        ribbonPanel.SuspendLayout();
        navigationPanel.SuspendLayout();
        SuspendLayout();

        rootLayout.ColumnCount = 1;
        rootLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        rootLayout.Dock = DockStyle.Fill;
        rootLayout.RowCount = 4;
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 27F));
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 76F));
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));

        appBarPanel.BackColor = Color.White;
        appBarPanel.BorderStyle = BorderStyle.FixedSingle;
        appBarPanel.Controls.Add(menuTabsPanel);
        appBarPanel.Controls.Add(hospitalLabel);
        appBarPanel.Controls.Add(userLabel);
        appBarPanel.Dock = DockStyle.Fill;
        appBarPanel.Padding = new Padding(0);

        menuTabsPanel.Dock = DockStyle.Left;
        menuTabsPanel.FlowDirection = FlowDirection.LeftToRight;
        menuTabsPanel.Padding = new Padding(0);
        menuTabsPanel.Width = 560;
        menuTabsPanel.WrapContents = false;

        hospitalLabel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        hospitalLabel.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        hospitalLabel.ForeColor = AppColors.PrimaryText;
        hospitalLabel.Location = new Point(654, 4);
        hospitalLabel.Size = new Size(250, 18);
        hospitalLabel.TextAlign = ContentAlignment.MiddleRight;

        userLabel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        userLabel.Font = new Font("Segoe UI", 8F);
        userLabel.ForeColor = AppColors.SecondaryText;
        userLabel.Location = new Point(910, 4);
        userLabel.Size = new Size(250, 18);
        userLabel.TextAlign = ContentAlignment.MiddleRight;

        ribbonPanel.BackColor = Color.White;
        ribbonPanel.BorderStyle = BorderStyle.FixedSingle;
        ribbonPanel.Controls.Add(navigationPanel);
        ribbonPanel.Dock = DockStyle.Fill;

        navigationPanel.BackColor = Color.White;
        navigationPanel.Dock = DockStyle.Top;
        navigationPanel.Height = 74;
        navigationPanel.Padding = new Padding(10, 3, 8, 2);
        navigationPanel.WrapContents = false;

        workspaceTabs.Dock = DockStyle.Fill;
        workspaceTabs.Font = new Font("Segoe UI", 9F);
        workspaceTabs.Padding = new Point(14, 5);

        statusBar.Dock = DockStyle.Fill;

        rootLayout.Controls.Add(appBarPanel, 0, 0);
        rootLayout.Controls.Add(ribbonPanel, 0, 1);
        rootLayout.Controls.Add(workspaceTabs, 0, 2);
        rootLayout.Controls.Add(statusBar, 0, 3);

        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = AppColors.Surface;
        ClientSize = new Size(1180, 720);
        Controls.Add(rootLayout);
        Name = "MainShellForm";
        StartPosition = FormStartPosition.CenterScreen;
        rootLayout.ResumeLayout(false);
        appBarPanel.ResumeLayout(false);
        ribbonPanel.ResumeLayout(false);
        navigationPanel.ResumeLayout(false);
        ResumeLayout(false);
    }

    private static Label CreateMenuTabLabel(string text, bool selected)
    {
        var isFile = text == "File";

        return new Label
        {
            AutoSize = false,
            BackColor = isFile ? Color.FromArgb(0, 122, 204) : Color.White,
            BorderStyle = selected && !isFile ? BorderStyle.FixedSingle : BorderStyle.None,
            Font = new Font("Segoe UI", 8.25F),
            ForeColor = isFile
                ? Color.White
                : selected ? AppColors.PrimaryText : AppColors.SecondaryText,
            Height = 25,
            Margin = new Padding(0),
            Padding = new Padding(8, 0, 8, 0),
            Text = text,
            TextAlign = ContentAlignment.MiddleCenter,
            Width = text == "File" ? 66 : TextRenderer.MeasureText(text, new Font("Segoe UI", 8.25F)).Width + 26
        };
    }
}
