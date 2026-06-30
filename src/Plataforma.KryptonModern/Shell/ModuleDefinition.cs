namespace Plataforma.KryptonModern.Shell;

public sealed record ModuleDefinition(
    string Key,
    string Title,
    string Group,
    ModuleOpenMode OpenMode,
    IReadOnlySet<string> AllowedProfiles,
    Func<ModuleContext, Control> ViewFactory);
