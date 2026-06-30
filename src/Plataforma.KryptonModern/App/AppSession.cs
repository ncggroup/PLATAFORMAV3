namespace Plataforma.KryptonModern.App;

public sealed record AppSession(
    CurrentUser User,
    string HospitalName,
    string Workstation,
    string Version,
    string EnvironmentName)
{
    public string UserName => User.FullName;
    public string UserRole => User.Profile;

    public static AppSession CreateDevelopment()
    {
        return new AppSession(
            User: CurrentUser.CreateAdmin(),
            HospitalName: "Hospital Santa Gema Yurimaguas",
            Workstation: Environment.MachineName,
            Version: "0.1.0",
            EnvironmentName: "Desarrollo");
    }
}
