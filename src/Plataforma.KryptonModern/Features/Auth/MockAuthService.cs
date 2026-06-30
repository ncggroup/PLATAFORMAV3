using Plataforma.KryptonModern.App;

namespace Plataforma.KryptonModern.Features.Auth;

public static class MockAuthService
{
    private static readonly Dictionary<string, (string Password, CurrentUser User)> Users =
        new(StringComparer.OrdinalIgnoreCase)
        {
            ["admin"] = ("admin", CurrentUser.CreateAdmin()),
            ["coordinador"] = ("coord", new CurrentUser("coordinador", "Coordinador Demo", "Coordinador")),
            ["auditor"] = ("auditor", new CurrentUser("auditor", "Auditor Demo", "Auditor")),
            ["digitador"] = ("digitador", new CurrentUser("digitador", "Digitador Demo", "Digitador")),
            ["profesional"] = ("profesional", new CurrentUser("profesional", "Profesional Demo", "Profesional"))
        };

    public static bool TryLogin(string userName, string password, out AppSession session)
    {
        session = null!;

        if (!Users.TryGetValue(userName.Trim(), out var entry))
        {
            return false;
        }

        if (!string.Equals(entry.Password, password, StringComparison.Ordinal))
        {
            return false;
        }

        session = new AppSession(
            User: entry.User,
            HospitalName: "Hospital Santa Gema Yurimaguas",
            Workstation: Environment.MachineName,
            Version: "0.1.0",
            EnvironmentName: "Desarrollo");

        return true;
    }
}
