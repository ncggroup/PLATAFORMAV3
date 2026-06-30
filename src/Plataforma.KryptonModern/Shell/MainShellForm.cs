using Krypton.Toolkit;
using Plataforma.KryptonModern.App;

namespace Plataforma.KryptonModern.Shell;

public partial class MainShellForm : KryptonForm
{
    private readonly AppSession _session;
    private readonly IReadOnlyList<ModuleDefinition> _modules;
    private string _activeRibbonTab = "Auditoria Prestacional";
    private WorkspaceService _workspace = null!;

    public MainShellForm(AppSession session)
    {
        _session = session;
        _modules = ModuleRegistry.CreateModules();
        InitializeComponent();
        ConfigureInitialState();
    }

    private void ConfigureInitialState()
    {
        Text = "PLATAFORMAV3 Modern";
        WindowState = FormWindowState.Maximized;
        MinimumSize = new Size(1180, 720);

        userLabel.Text = $"{_session.UserName} - {_session.UserRole}";
        hospitalLabel.Text = _session.HospitalName;
        statusBar.SetStatus(_session.Workstation, _session.Version, _session.EnvironmentName);

        _workspace = new WorkspaceService(workspaceTabs);
        BuildRibbonTabs();
        BuildNavigation();
        OpenInitialModule();
    }

    private void BuildRibbonTabs()
    {
        menuTabsPanel.Controls.Clear();
        menuTabsPanel.Controls.Add(CreateMenuTab("File", true, null));
        menuTabsPanel.Controls.Add(CreateMenuTab("Auditoria Prestacional", _activeRibbonTab == "Auditoria Prestacional", "Auditoria Prestacional"));
        menuTabsPanel.Controls.Add(CreateMenuTab("Envio", _activeRibbonTab == "Envio", "Envio"));
        menuTabsPanel.Controls.Add(CreateMenuTab("Mantenimiento y Seguridad", _activeRibbonTab == "Mantenimiento y Seguridad", "Mantenimiento y Seguridad"));
    }

    private Label CreateMenuTab(string text, bool selected, string? tabKey)
    {
        var label = CreateMenuTabLabel(text, selected);

        if (tabKey is not null)
        {
            label.Cursor = Cursors.Hand;
            label.Click += (_, _) =>
            {
                _activeRibbonTab = tabKey;
                BuildRibbonTabs();
                BuildNavigation();
            };
        }

        return label;
    }

    private void BuildNavigation()
    {
        navigationPanel.Controls.Clear();

        switch (_activeRibbonTab)
        {
            case "Envio":
                BuildEnvioRibbon();
                break;
            case "Mantenimiento y Seguridad":
                BuildMantenimientoRibbon();
                break;
            default:
                BuildAuditoriaRibbon();
                break;
        }
    }

    private void BuildAuditoriaRibbon()
    {
        AddRibbonCommand("atenciones-sis");
        AddRibbonCommand("fua");
        AddDisabledRibbonCommand("quimioterapia", "Quimioterapia");
        AddRibbonSeparator();
        AddDisabledRibbonCommand("cuenta", "Cuenta");
        AddDisabledRibbonCommand("firma", "Firma\nAtenciones");
        AddRibbonCommand("envio-paquetes", "Reportes\nEnvios");
        AddRibbonCommand("criterios-medicos", "Lista de\nAtenciones");
        AddDisabledRibbonCommand("atenciones-soat", "Atenciones\nSOAT");
    }

    private void BuildEnvioRibbon()
    {
        AddRibbonCommand("envio-paquetes", "Envio\nTransferencias");
        AddDisabledRibbonCommand("periodo", "Periodo");
        AddDisabledRibbonCommand("mundo-ipress", "Mundo\nIPRESS");
        AddDisabledRibbonCommand("data-preliminar", "Data\nPreliminar");
        AddDisabledRibbonCommand("data-valorizada", "Data\nValorizada");
        AddDisabledRibbonCommand("precio-farmacia", "Precio\nFarmacia");
    }

    private void BuildMantenimientoRibbon()
    {
        AddRibbonCommand("usuarios");
        AddDisabledRibbonCommand("estaciones", "Estaciones\nTrabajo");
        AddDisabledRibbonCommand("reporte", "Reporte");
        AddDisabledRibbonCommand("catalogos", "Catalogos");
        AddRibbonSeparator();
        AddRibbonCommand("criterios-medicos", "Criterios\nMedicos");
    }

    private void AddRibbonCommand(string moduleKey)
    {
        AddRibbonCommand(moduleKey, null);
    }

    private void AddRibbonCommand(string moduleKey, string? titleOverride)
    {
        var module = _modules.FirstOrDefault(item => item.Key == moduleKey && IsAllowedForCurrentProfile(item));

        if (module is not null)
        {
            navigationPanel.Controls.Add(CreateModuleButton(module, titleOverride));
        }
    }

    private void AddDisabledRibbonCommand(string key, string title)
    {
        navigationPanel.Controls.Add(CreateRibbonCommand(key, title, null, false));
    }

    private void AddRibbonSeparator()
    {
        navigationPanel.Controls.Add(new Panel
        {
            BackColor = Color.FromArgb(224, 229, 235),
            Margin = new Padding(7, 4, 7, 6),
            Size = new Size(1, 64)
        });
    }

    private Control CreateModuleButton(ModuleDefinition module, string? titleOverride)
    {
        return CreateRibbonCommand(module.Key, titleOverride ?? GetRibbonTitle(module), () => _workspace.Open(module), true);
    }

    private static Control CreateRibbonCommand(string key, string title, Action? action, bool enabled)
    {
        var button = new Panel
        {
            BackColor = Color.White,
            Cursor = enabled ? Cursors.Hand : Cursors.Default,
            Margin = new Padding(1, 0, 3, 0),
            Size = new Size(88, 70),
            Tag = key,
        };

        var icon = new PictureBox
        {
            BackColor = Color.Transparent,
            Image = CreateRibbonIcon(key, enabled),
            Location = new Point(24, 2),
            Size = new Size(40, 39),
            SizeMode = PictureBoxSizeMode.CenterImage
        };

        var label = new Label
        {
            AutoEllipsis = false,
            BackColor = Color.Transparent,
            Font = new Font("Segoe UI", 7.6F),
            ForeColor = enabled ? Shared.UI.AppColors.PrimaryText : Color.FromArgb(160, 166, 173),
            Location = new Point(1, 39),
            Size = new Size(86, 31),
            Text = title,
            TextAlign = ContentAlignment.TopCenter
        };

        button.Controls.Add(icon);
        button.Controls.Add(label);

        if (enabled && action is not null)
        {
            button.Click += (_, _) => action();
            icon.Click += (_, _) => action();
            label.Click += (_, _) => action();
            button.MouseEnter += (_, _) => button.BackColor = Color.FromArgb(229, 241, 251);
            button.MouseLeave += (_, _) => button.BackColor = Color.White;
        }

        return button;
    }

    private static string GetRibbonTitle(ModuleDefinition module)
    {
        return module.Key switch
        {
            "atenciones-sis" => "Atenciones\nSIS",
            "envio-paquetes" => "Reportes\nEnvios",
            "criterios-medicos" => "Lista de\nAtenciones",
            _ => module.Title
        };
    }

    private static Bitmap CreateRibbonIcon(string key, bool enabled)
    {
        var bitmap = new Bitmap(38, 38);
        using var g = Graphics.FromImage(bitmap);
        g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
        g.Clear(Color.Transparent);

        switch (key)
        {
            case "atenciones-sis":
                DrawPersonIcon(g);
                break;
            case "fua":
                DrawClipboardIcon(g);
                break;
            case "envio-paquetes":
                DrawChartIcon(g);
                break;
            case "usuarios":
                DrawUsersIcon(g);
                break;
            case "cuenta":
                DrawMoneyIcon(g);
                break;
            case "periodo":
                DrawCalendarIcon(g);
                break;
            case "mundo-ipress":
                DrawGlobeIcon(g);
                break;
            case "data-preliminar":
            case "data-valorizada":
                DrawDatabaseIcon(g, key == "data-valorizada");
                break;
            case "precio-farmacia":
                DrawPriceIcon(g);
                break;
            case "estaciones":
            case "reporte":
            case "catalogos":
                DrawFolderIcon(g);
                break;
            case "criterios-medicos":
                DrawListIcon(g);
                break;
            default:
                DrawDiamondIcon(g);
                break;
        }

        if (!enabled)
        {
            using var overlay = new SolidBrush(Color.FromArgb(135, Color.White));
            g.FillRectangle(overlay, 0, 0, 38, 38);
        }

        return bitmap;
    }

    private static void DrawPersonIcon(Graphics g)
    {
        using var bg = new SolidBrush(Color.FromArgb(220, 244, 255));
        using var skin = new SolidBrush(Color.FromArgb(244, 196, 143));
        using var hair = new SolidBrush(Color.FromArgb(73, 119, 171));
        using var coat = new SolidBrush(Color.White);
        using var accent = new SolidBrush(Color.FromArgb(47, 166, 113));
        g.FillEllipse(bg, 1, 1, 32, 32);
        g.FillEllipse(hair, 11, 5, 12, 12);
        g.FillEllipse(skin, 12, 7, 10, 10);
        g.FillPolygon(coat, [new Point(8, 31), new Point(15, 17), new Point(19, 17), new Point(26, 31)]);
        g.FillRectangle(accent, 15, 20, 4, 11);
    }

    private static void DrawClipboardIcon(Graphics g)
    {
        using var paper = new SolidBrush(Color.White);
        using var border = new Pen(Color.FromArgb(82, 132, 176), 2);
        using var blue = new SolidBrush(Color.FromArgb(95, 190, 229));
        using var red = new SolidBrush(Color.FromArgb(220, 78, 67));
        g.FillRectangle(paper, 8, 3, 20, 28);
        g.DrawRectangle(border, 8, 3, 20, 28);
        g.FillRectangle(blue, 12, 9, 12, 3);
        g.FillRectangle(blue, 12, 15, 12, 3);
        g.FillEllipse(red, 21, 21, 9, 9);
    }

    private static void DrawMoneyIcon(Graphics g)
    {
        using var green = new SolidBrush(Color.FromArgb(115, 180, 103));
        using var light = new SolidBrush(Color.FromArgb(226, 245, 220));
        using var pen = new Pen(Color.White, 2);
        g.FillRectangle(green, 5, 8, 24, 17);
        g.FillEllipse(light, 12, 10, 10, 13);
        g.DrawLine(pen, 17, 12, 17, 22);
    }

    private static void DrawUsersIcon(Graphics g)
    {
        using var dark = new SolidBrush(Color.FromArgb(84, 79, 86));
        using var skin = new SolidBrush(Color.FromArgb(238, 194, 145));
        using var blue = new SolidBrush(Color.FromArgb(76, 144, 196));
        g.FillEllipse(skin, 6, 8, 9, 9);
        g.FillEllipse(skin, 19, 7, 9, 9);
        g.FillEllipse(dark, 4, 6, 12, 8);
        g.FillEllipse(dark, 18, 5, 12, 8);
        g.FillEllipse(blue, 4, 18, 12, 12);
        g.FillEllipse(blue, 18, 17, 12, 13);
    }

    private static void DrawCalendarIcon(Graphics g)
    {
        using var red = new SolidBrush(Color.FromArgb(229, 85, 67));
        using var paper = new SolidBrush(Color.White);
        using var pen = new Pen(Color.FromArgb(207, 213, 220), 1.5F);
        using var text = new SolidBrush(Color.FromArgb(229, 85, 67));
        g.FillRectangle(paper, 6, 5, 22, 25);
        g.DrawRectangle(pen, 6, 5, 22, 25);
        g.FillRectangle(red, 6, 5, 22, 7);
        using var font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Pixel);
        g.DrawString("1", font, text, 14, 14);
    }

    private static void DrawGlobeIcon(Graphics g)
    {
        using var stroke = new Pen(Color.FromArgb(40, 55, 70), 2);
        using var fill = new SolidBrush(Color.FromArgb(230, 244, 255));
        g.FillEllipse(fill, 5, 4, 24, 24);
        g.DrawEllipse(stroke, 5, 4, 24, 24);
        g.DrawEllipse(stroke, 10, 8, 14, 16);
        g.DrawLine(stroke, 7, 16, 27, 16);
        g.DrawLine(stroke, 17, 5, 17, 28);
    }

    private static void DrawDatabaseIcon(Graphics g, bool gold)
    {
        var color = gold ? Color.FromArgb(221, 178, 0) : Color.FromArgb(65, 132, 190);
        using var fill = new SolidBrush(color);
        using var light = new Pen(Color.FromArgb(236, 244, 250), 1.5F);
        g.FillEllipse(fill, 6, 3, 22, 8);
        g.FillRectangle(fill, 6, 7, 22, 20);
        g.FillEllipse(fill, 6, 23, 22, 8);
        g.DrawArc(light, 6, 9, 22, 8, 0, 180);
        g.DrawArc(light, 6, 16, 22, 8, 0, 180);
    }

    private static void DrawPriceIcon(Graphics g)
    {
        using var blue = new SolidBrush(Color.FromArgb(64, 153, 204));
        using var paper = new SolidBrush(Color.White);
        using var gold = new SolidBrush(Color.FromArgb(221, 178, 0));
        using var pen = new Pen(Color.FromArgb(64, 153, 204), 2);
        g.FillRectangle(blue, 12, 4, 14, 22);
        g.FillRectangle(paper, 8, 9, 14, 20);
        g.DrawRectangle(pen, 8, 9, 14, 20);
        g.FillEllipse(gold, 3, 17, 12, 12);
        using var font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Pixel);
        g.DrawString("S", font, blue, 6, 18);
    }

    private static void DrawFolderIcon(Graphics g)
    {
        using var dark = new SolidBrush(Color.FromArgb(61, 118, 162));
        using var light = new SolidBrush(Color.FromArgb(91, 158, 210));
        g.FillRectangle(dark, 5, 9, 22, 17);
        g.FillRectangle(light, 7, 7, 10, 4);
        g.FillRectangle(light, 7, 12, 22, 16);
    }

    private static void DrawChartIcon(Graphics g)
    {
        using var blue = new SolidBrush(Color.FromArgb(51, 167, 210));
        using var darkBlue = new SolidBrush(Color.FromArgb(35, 116, 184));
        g.FillRectangle(blue, 6, 21, 5, 9);
        g.FillRectangle(blue, 14, 15, 5, 15);
        g.FillRectangle(blue, 22, 8, 5, 22);
        g.FillPolygon(darkBlue, [new Point(6, 12), new Point(14, 12), new Point(14, 5), new Point(27, 5), new Point(27, 12), new Point(19, 12), new Point(19, 20), new Point(6, 20)]);
    }

    private static void DrawListIcon(Graphics g)
    {
        using var blue = new SolidBrush(Color.FromArgb(81, 158, 205));
        using var accent = new SolidBrush(Color.FromArgb(59, 177, 222));
        using var pen = new Pen(Color.White, 2);
        g.FillRectangle(blue, 7, 3, 20, 28);
        g.FillRectangle(accent, 7, 3, 20, 6);
        g.DrawLine(pen, 11, 14, 23, 14);
        g.DrawLine(pen, 11, 20, 23, 20);
        g.DrawLine(pen, 11, 26, 19, 26);
    }

    private static void DrawDiamondIcon(Graphics g)
    {
        using var fill = new SolidBrush(Color.FromArgb(220, 224, 229));
        using var pen = new Pen(Color.FromArgb(150, 155, 163), 1.5F);
        Point[] points = [new(17, 3), new(31, 17), new(17, 31), new(3, 17)];
        g.FillPolygon(fill, points);
        g.DrawPolygon(pen, points);
    }

    private void OpenInitialModule()
    {
        var initialModule = _modules.First(module => module.Key == "atenciones-sis");
        _workspace.Open(initialModule);
    }

    private bool IsAllowedForCurrentProfile(ModuleDefinition module)
    {
        return module.AllowedProfiles.Contains(_session.UserRole);
    }
}
