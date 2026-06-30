Imports Plataforma.KryptonModern.Features.Atenciones
Imports Plataforma.KryptonModern.Features.Placeholders

Namespace Shell
    Public NotInheritable Class ModuleRegistry
        Public Shared Function CreateModules() As IReadOnlyList(Of ModuleDefinition)
            Dim allProfiles = New HashSet(Of String)(StringComparer.OrdinalIgnoreCase) From {
                "Administrador",
                "Coordinador",
                "Auditor",
                "Digitador",
                "Profesional"
            }

            Dim adminProfiles = New HashSet(Of String)(StringComparer.OrdinalIgnoreCase) From {
                "Administrador",
                "Coordinador"
            }

            Return New List(Of ModuleDefinition) From {
                New ModuleDefinition(
                    "atenciones-sis",
                    "Atenciones SIS",
                    "Atenciones",
                    ModuleOpenMode.SingleTab,
                    allProfiles,
                    Function(context) New AtencionesSisView(
                        Sub(atencion)
                            context.OpenTab($"fua-{atencion.Cuenta}", $"FUA {atencion.Fua}", New FuaMockView(atencion), ModuleOpenMode.SingleTab)
                        End Sub)),
                New ModuleDefinition(
                    "fua",
                    "FUA",
                    "Atenciones",
                    ModuleOpenMode.SingleTab,
                    allProfiles,
                    Function(context) New PlaceholderModuleView("FUA", "Editor y validacion del Formato Unico de Atencion.", "Modulo mock sin conexion a CFUA ni SIS.")),
                New ModuleDefinition(
                    "envio-paquetes",
                    "Envio de Paquetes",
                    "Envio",
                    ModuleOpenMode.SingleTab,
                    New HashSet(Of String)(StringComparer.OrdinalIgnoreCase) From {"Administrador", "Coordinador", "Auditor"},
                    Function(context) New PlaceholderModuleView("Envio de Paquetes", "Gestion visual de paquetes y periodo de envio.", "Sin SPs, tramas ni integracion SOASIS.")),
                New ModuleDefinition(
                    "reportes",
                    "Reportes",
                    "Reportes",
                    ModuleOpenMode.SingleTab,
                    New HashSet(Of String)(StringComparer.OrdinalIgnoreCase) From {"Administrador", "Coordinador", "Auditor"},
                    Function(context) New PlaceholderModuleView("Reportes", "Entrada moderna para reportes operativos y de envio.", "Los reportes reales quedan fuera del prototipo.")),
                New ModuleDefinition(
                    "usuarios",
                    "Usuarios",
                    "Mantenimiento",
                    ModuleOpenMode.SingleTab,
                    adminProfiles,
                    Function(context) New PlaceholderModuleView("Usuarios", "Administracion de usuarios y perfiles.", "Permisos reales se aplicaran en una fase posterior.")),
                New ModuleDefinition(
                    "criterios-medicos",
                    "Criterios Medicos",
                    "Mantenimiento",
                    ModuleOpenMode.SingleTab,
                    adminProfiles,
                    Function(context) New PlaceholderModuleView("Criterios Medicos", "Configuracion visual de reglas y criterios de auditoria.", "No se consulta ReglasAtencion ni ReglasConsistencia."))
            }
        End Function

        Private Sub New()
        End Sub
    End Class
End Namespace
