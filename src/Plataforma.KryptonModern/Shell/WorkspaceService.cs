using Plataforma.KryptonModern.Shared.UI;

namespace Plataforma.KryptonModern.Shell;

public sealed class WorkspaceService
{
    private readonly TabControl _tabs;
    private readonly ModuleContext _context;

    public WorkspaceService(TabControl tabs)
    {
        _tabs = tabs;
        _context = new ModuleContext(this);
    }

    public void Open(ModuleDefinition module)
    {
        switch (module.OpenMode)
        {
            case ModuleOpenMode.SingleTab:
                OpenSingleTab(module);
                break;
            case ModuleOpenMode.NewTab:
                OpenNewTab(module);
                break;
            case ModuleOpenMode.Dialog:
            case ModuleOpenMode.FloatingWindow:
                OpenSingleTab(module);
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(module), module.OpenMode, "Modo de apertura no soportado.");
        }
    }

    private void OpenSingleTab(ModuleDefinition module)
    {
        foreach (TabPage tab in _tabs.TabPages)
        {
            if (string.Equals(tab.Name, module.Key, StringComparison.OrdinalIgnoreCase))
            {
                _tabs.SelectedTab = tab;
                return;
            }
        }

        OpenNewTab(module);
    }

    private void OpenNewTab(ModuleDefinition module)
    {
        var view = module.ViewFactory(_context);
        OpenTab(module.Key, module.Title, view, ModuleOpenMode.NewTab);
    }

    public void OpenTab(string key, string title, Control view, ModuleOpenMode openMode = ModuleOpenMode.SingleTab)
    {
        if (openMode == ModuleOpenMode.SingleTab)
        {
            foreach (TabPage tab in _tabs.TabPages)
            {
                if (string.Equals(tab.Name, key, StringComparison.OrdinalIgnoreCase))
                {
                    _tabs.SelectedTab = tab;
                    return;
                }
            }
        }

        var page = new TabPage(title)
        {
            BackColor = AppColors.Surface,
            Name = key,
            Padding = new Padding(0)
        };

        view.Dock = DockStyle.Fill;
        page.Controls.Add(view);

        _tabs.TabPages.Add(page);
        _tabs.SelectedTab = page;
    }
}
