namespace Plataforma.KryptonModern.Shell;

public sealed class ModuleContext
{
    private readonly WorkspaceService _workspace;

    public ModuleContext(WorkspaceService workspace)
    {
        _workspace = workspace;
    }

    public void OpenTab(string key, string title, Control view, ModuleOpenMode openMode = ModuleOpenMode.SingleTab)
    {
        _workspace.OpenTab(key, title, view, openMode);
    }
}
