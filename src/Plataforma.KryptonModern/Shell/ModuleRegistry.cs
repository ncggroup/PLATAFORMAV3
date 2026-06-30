using Plataforma.KryptonModern.Features.Atenciones;
using Plataforma.KryptonModern.Features.Placeholders;

namespace Plataforma.KryptonModern.Shell;

public static class ModuleRegistry
{
    public static IReadOnlyList<ModuleDefinition> CreateModules()
    {
        var allProfiles = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "Administrador",
            "Coordinador",
            "Auditor",
            "Digitador",
            "Profesional"
        };

        var adminProfiles = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "Administrador",
            "Coordinador"
        };

        return
        [
            new ModuleDefinition(
                Key: "atenciones-sis",
                Title: "Atenciones SIS",
                Group: "Atenciones",
                OpenMode: ModuleOpenMode.SingleTab,
                AllowedProfiles: allProfiles,
                ViewFactory: context => new AtencionesSisView(atencion =>
                    context.OpenTab(
                        key: $"fua-{atencion.Cuenta}",
                        title: $"FUA {atencion.Fua}",
                        view: new FuaMockView(atencion),
                        openMode: ModuleOpenMode.SingleTab))),

            new ModuleDefinition(
                Key: "fua",
                Title: "FUA",
                Group: "Atenciones",
                OpenMode: ModuleOpenMode.SingleTab,
                AllowedProfiles: allProfiles,
                ViewFactory: _ => new PlaceholderModuleView(
                    "FUA",
                    "Editor y validacion del Formato Unico de Atencion.",
                    "En esta fase se representa como modulo mock; no conecta CFUA ni SIS.")),

            new ModuleDefinition(
                Key: "envio-paquetes",
                Title: "Envio de Paquetes",
                Group: "Envio",
                OpenMode: ModuleOpenMode.SingleTab,
                AllowedProfiles: new HashSet<string>(StringComparer.OrdinalIgnoreCase)
                {
                    "Administrador",
                    "Coordinador",
                    "Auditor"
                },
                ViewFactory: _ => new PlaceholderModuleView(
                    "Envio de Paquetes",
                    "Gestion visual de paquetes y periodo de envio.",
                    "Sin SPs, tramas ni integracion SOASIS en Fase 2.")),

            new ModuleDefinition(
                Key: "reportes",
                Title: "Reportes",
                Group: "Reportes",
                OpenMode: ModuleOpenMode.SingleTab,
                AllowedProfiles: new HashSet<string>(StringComparer.OrdinalIgnoreCase)
                {
                    "Administrador",
                    "Coordinador",
                    "Auditor"
                },
                ViewFactory: _ => new PlaceholderModuleView(
                    "Reportes",
                    "Entrada moderna para reportes operativos y de envio.",
                    "Los reportes reales quedan fuera del prototipo visual.")),

            new ModuleDefinition(
                Key: "usuarios",
                Title: "Usuarios",
                Group: "Mantenimiento",
                OpenMode: ModuleOpenMode.SingleTab,
                AllowedProfiles: adminProfiles,
                ViewFactory: _ => new PlaceholderModuleView(
                    "Usuarios",
                    "Administracion de usuarios y perfiles.",
                    "Permisos reales se aplicaran en una fase posterior.")),

            new ModuleDefinition(
                Key: "criterios-medicos",
                Title: "Criterios Medicos",
                Group: "Mantenimiento",
                OpenMode: ModuleOpenMode.SingleTab,
                AllowedProfiles: adminProfiles,
                ViewFactory: _ => new PlaceholderModuleView(
                    "Criterios Medicos",
                    "Configuracion visual de reglas y criterios de auditoria.",
                    "No se consulta ReglasAtencion ni ReglasConsistencia todavia."))
        ];
    }
}
