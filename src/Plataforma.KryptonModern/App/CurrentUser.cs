namespace Plataforma.KryptonModern.App;

public sealed record CurrentUser(
    string UserName,
    string FullName,
    string Profile)
{
    public static CurrentUser CreateAdmin()
    {
        return new CurrentUser(
            UserName: "admin",
            FullName: "Usuario de Prueba",
            Profile: "Administrador");
    }
}
