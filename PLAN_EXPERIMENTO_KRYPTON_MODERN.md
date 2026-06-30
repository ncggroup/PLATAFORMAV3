# Plan de Experimento: PLATAFORMAV3 Modern

## Objetivo

Validar si una nueva aplicacion `.NET 10 WinForms + Krypton Suite` puede reemplazar progresivamente la experiencia visual del sistema legacy, empezando por una version moderna de `FrmMaster` y la vista inicial `Atenciones SIS`.

Este experimento no busca migrar toda la logica del sistema actual. Busca responder:

- Si Krypton Suite permite construir una shell profesional.
- Si la navegacion por modulos mejora la experiencia del `RibbonForm` legacy.
- Si podemos replicar el flujo post-login de forma limpia.
- Si el proyecto moderno compila bien y se puede ejecutar en Windows.
- Si vale la pena continuar con una migracion pantalla por pantalla.

## Estado Actual

Repositorio:

```text
/Users/lincolgorpa/Documents/proyect/PLATAFORMAV3
```

Rama:

```bash
plataforma-krypton-modern
```

Solucion:

```text
PLATAFORMAV3.Modern.slnx
src/Plataforma.KryptonModern/
```

Stack inicial:

```text
.NET 10
WinForms
VB.NET
Krypton Toolkit
Docker SDK build
```

Docker valida compilacion, pero la UI debe ejecutarse en Windows porque WinForms necesita una sesion grafica Windows.

## Principio de Trabajo

El experimento debe mantenerse como un laboratorio controlado.

Reglas:

- No migrar logica legacy todavia.
- No copiar acceso a datos legacy en esta primera fase.
- No depender de DLLs antiguas.
- No conectar procedimientos almacenados reales al inicio.
- Priorizar experiencia visual, navegacion y ergonomia.
- Validar todo cambio tecnico con Docker.
- Validar todo cambio visual ejecutando la app en Windows.

## Fase 1: Base Tecnica Limpia

Estado: completada.

Objetivo: dejar una base solida para experimentar sin deuda temprana.

Tareas:

1. Mantener la rama `plataforma-krypton-modern`.
2. Confirmar que `docker build` siga pasando.
3. Agregar Krypton Suite al proyecto.
4. Definir estructura inicial del proyecto.

Estructura propuesta:

```text
src/Plataforma.KryptonModern/
  Program.cs
  App/
  Shell/
  Features/
  Shared/
  Assets/
```

Detalle propuesto:

```text
Shell/
  MainShellForm.cs
  MainShellForm.Designer.cs

Features/Auth/
  LoginForm.cs

Features/Atenciones/
  AtencionesSisView.cs

Shared/UI/
  AppColors.cs
  AppIcons.cs
  AppStatusBar.cs
```

Resultado esperado:

- Proyecto compila con Docker.
- Krypton Suite esta instalado.
- La estructura queda preparada para crecer por modulos.

## Fase 1.5: Analisis de Alcance de FrmMaster

Estado: completada.

Objetivo: entender completamente que representa `FrmMaster` antes de redisenarlo.

Documento fuente:

```text
ANALISIS_FRMMASTER_LEGACY.md
```

Hallazgo principal:

```text
FrmMaster legacy = shell + sesion + permisos + navegacion + workspace + estado de aplicacion
```

Por lo tanto, la Fase 2 no debe limitarse a dibujar una ventana parecida. Debe construir una shell moderna con:

- Estado de sesion mock.
- Navegacion por modulos.
- Workspace central por pestanas.
- Apertura inicial de `Atenciones SIS`.
- Base futura para permisos por perfil.
- Separacion entre shell, modulos y vistas.

Queda fuera de esta fase de analisis:

- Migrar logica legacy.
- Conectar base de datos.
- Ejecutar procedimientos almacenados.
- Copiar formularios VB.

Resultado esperado:

- Alcance de Fase 2 ajustado al comportamiento real de `FrmMaster`.
- Riesgos y dependencias documentados antes de avanzar.

## Fase 2: Shell Moderna Basada en FrmMaster

Estado: implementada tecnicamente; pendiente validacion visual en Windows.

Objetivo: construir una shell moderna que represente la intencion funcional de `FrmMaster`, sin copiar internamente su implementacion legacy.

La shell debe cubrir cuatro responsabilidades:

- Presentar identidad de aplicacion y sesion.
- Mostrar navegacion principal por modulos.
- Administrar un workspace central por pestanas.
- Abrir vistas mock de los modulos principales.

No se debe copiar exactamente el diseno viejo. Se tomaran sus conceptos funcionales principales:

- Barra superior.
- Modulos principales.
- Pestañas centrales.
- Area de trabajo.
- Barra inferior.
- Informacion de usuario, equipo, version y hospital.
- Reglas basicas de apertura de modulos.

Vista objetivo:

```text
+------------------------------------------------------+
| PLATAFORMA V3      Usuario      Hospital             |
+------------------------------------------------------+
| Atenciones | Envio | Mantenimiento | Reportes        |
+------------------------------------------------------+
| [Atenciones SIS] [otra pestana]                      |
|                                                      |
|  Vista inicial de atenciones                         |
|                                                      |
+------------------------------------------------------+
| Estacion: DESARROLLO      Version: 0.1.0             |
+------------------------------------------------------+
```

### Alcance Incluido

- `MainShellForm` como shell principal.
- Header con:
  - nombre de aplicacion,
  - usuario mock,
  - perfil mock,
  - hospital mock.
- Navegacion agrupada por modulos:
  - Atenciones,
  - Envio,
  - Mantenimiento,
  - Reportes.
- Workspace central con pestanas.
- Pestana inicial `Atenciones SIS`.
- Apertura mock de modulos principales:
  - `Atenciones SIS`,
  - `FUA`,
  - `Envio de Paquetes`,
  - `Reportes`,
  - `Usuarios`,
  - `Criterios Medicos`.
- Barra inferior con:
  - estacion,
  - version,
  - ambiente.
- Base tecnica para registrar modulos y modos de apertura.

### Alcance Excluido

- Login real.
- Conexion a base de datos.
- SPs reales.
- `Conexion.Sql`.
- `CConfig`.
- `CUsuario.login`.
- `CFUA`.
- Integracion SIS/SIGH.
- Firma/PDF real.
- Formularios VB legacy.
- Reacomodo real de ventanas lado a lado para FUA.

### Componentes Tecnicos Esperados

Se debe introducir una capa simple de definicion de modulos:

```text
Shell/
  MainShellForm.cs
  ModuleDefinition.cs
  ModuleRegistry.cs
  WorkspaceService.cs
```

Modelo conceptual:

```text
ModuleDefinition
  Key
  Title
  Group
  OpenMode
  AllowedProfiles
  ViewFactory
```

Modos de apertura:

```text
SingleTab
NewTab
Dialog
FloatingWindow
```

En Fase 2 los permisos pueden existir como metadata, pero no deben bloquear todavia la navegacion. El bloqueo por perfil queda para Fase 3 o una fase posterior.

Tareas:

1. Leer `ANALISIS_FRMMASTER_LEGACY.md` como fuente de alcance.
2. Ajustar `MainShellForm` para trabajar con definiciones de modulo.
3. Crear `ModuleDefinition`.
4. Crear `ModuleRegistry` con los modulos principales del legacy.
5. Crear `WorkspaceService` para abrir pestanas.
6. Crear navegacion visual agrupada.
7. Crear vistas placeholder para los modulos incluidos.
8. Mantener `Atenciones SIS` como vista inicial.
9. Mostrar usuario, perfil, hospital, estacion, version y ambiente desde `AppSession`.
10. Validar build con Docker.
11. Validar visualmente en Windows.

Resultado esperado:

- Al ejecutar la app en Windows, se ve una shell moderna basada en el alcance real de `FrmMaster`.
- La shell permite navegar entre modulos mock.
- La vista inicial abre `Atenciones SIS` como primera pantalla.
- El workspace central abre pestanas de forma controlada.
- El codigo queda preparado para aplicar permisos y login mock en la siguiente fase.
- La solucion compila con Docker.

## Fase 3: Login Mock

Estado: implementada tecnicamente; pendiente validacion visual en Windows.

Objetivo: replicar el flujo de entrada sin conectar base de datos.

Flujo:

```text
Program.cs
  -> LoginForm
  -> login OK
  -> MainShellForm
```

Credenciales mock:

```text
Usuario: admin
Clave: admin
Nombre: Usuario de Prueba
Perfil: Administrador
Hospital: Hospital Santa Gema Yurimaguas
Estacion: DESARROLLO
Version: 0.1.0
```

Credenciales adicionales para simular perfiles:

```text
coordinador / coord
auditor / auditor
digitador / digitador
profesional / profesional
```

Tareas:

1. Crear `LoginForm`.
2. Validar credenciales mock.
3. Crear modelo `CurrentUser`.
4. Pasar el usuario autenticado al shell.
5. Mostrar nombre de usuario y hospital en la shell.
6. Simular permisos por perfil.

Resultado esperado:

- Se prueba el flujo visual completo: login, shell y vista inicial.

## Fase 4: Vista Mock Atenciones SIS

Estado: implementada tecnicamente; pendiente validacion visual en Windows.

Objetivo: construir la primera pantalla funcional visual, inspirada en `frmProcListaFua`.

La vista debe permitir evaluar ergonomia operativa:

- Busqueda.
- Filtros.
- Tabla.
- Estados.
- Acciones.
- Apertura de una pestaña FUA mock.

Diseno propuesto:

```text
[Periodo] [Buscar cuenta/FUA] [Estado] [Servicio] [Buscar]

Tabla:
Cuenta | FUA | Paciente | Fecha | Servicio | Estado | Observaciones

Panel de detalle:
Resumen de atencion seleccionada

Acciones:
Ver FUA | Validar | Enviar | Imprimir
```

Estados visuales:

```text
Pendiente
Observado
Validado
Enviado
```

Tareas:

1. Crear `AtencionesSisView`.
2. Cargar datos mock.
3. Crear grilla con estados visuales.
4. Agregar filtros.
5. Mostrar resumen de la atencion seleccionada.
6. Abrir una pestaña `FUA` fake al hacer doble click.
7. Agregar acciones visuales sin logica real.

Resultado esperado:

- Se puede evaluar como se sentiria operar el sistema moderno.
- El flujo `Atenciones SIS -> FUA` queda representado visualmente.

## Fase 5: Docker y Ejecucion Windows

Estado: Docker validado; pendiente validacion visual en Windows.

Objetivo: separar claramente build y visualizacion.

Build con Docker:

```bash
docker build -t plataformav3-modern-build .
```

Uso de Docker:

- Validar compilacion.
- Detectar errores de codigo.
- Preparar una base futura para CI.

Ejecucion visual en Windows:

```powershell
dotnet run --project src\Plataforma.KryptonModern\Plataforma.KryptonModern.vbproj
```

Uso de Windows:

- Ver la UI.
- Probar interacciones.
- Revisar layout real.
- Validar escala, tamanos, colores y usabilidad.

Regla:

```text
Todo cambio visual se valida en Windows.
Todo cambio tecnico se valida tambien con Docker.
```

Checklist de validacion visual en Windows:

```text
1. Abrir la carpeta PLATAFORMAV3 en Windows.
2. Ejecutar dotnet run sobre el proyecto.
3. Confirmar que aparece LoginForm.
4. Ingresar con admin/admin.
5. Confirmar que abre MainShellForm maximizado.
6. Confirmar que se muestra usuario, perfil, hospital, estacion, version y ambiente.
7. Confirmar que Atenciones SIS abre como pestana inicial.
8. Probar filtros por texto, estado y servicio.
9. Seleccionar filas y revisar panel de detalle.
10. Doble click en una fila y confirmar apertura de pestana FUA mock.
11. Probar credenciales de otros perfiles y confirmar que cambia la navegacion visible.
12. Revisar que no haya textos cortados, controles superpuestos o layout roto.
```

## Fase 6: Criterios de Evaluacion

Antes de conectar logica real, se evaluara el prototipo con criterios concretos.

### Criterios visuales

- La shell se entiende sin explicacion.
- Los modulos principales son visibles.
- La vista inicial permite operar con menos ruido que la legacy.
- El diseno escala bien en pantalla grande.
- No se siente como un formulario viejo maquillado.

### Criterios tecnicos

- Compila con Docker.
- Corre en Windows.
- El codigo esta separado por features.
- No hay logica legacy copiada sin necesidad.
- No depende de DLLs antiguas.

### Criterios de producto

- El flujo post-login es claro.
- `Atenciones SIS` es usable.
- Abrir FUA desde una atencion se siente natural.
- El usuario puede orientarse por estados.

## Fase 7: Decision

Despues del prototipo inicial, se tomara una decision.

### Continuar

Se elige esta ruta si:

- Krypton funciona bien.
- La shell moderna convence.
- La experiencia operativa mejora.
- El codigo queda mantenible.

Siguiente paso: migrar pantalla por pantalla.

### Ajustar

Se elige esta ruta si:

- La idea sirve, pero el layout no convence.
- La navegacion necesita cambios.
- Krypton requiere otra estrategia visual.

Siguiente paso: iterar la shell antes de conectar datos reales.

### Descartar

Se elige esta ruta si:

- Krypton no aporta suficiente.
- El desarrollo visual se vuelve torpe.
- La experiencia no mejora frente al legacy.

Siguiente paso: evaluar otra alternativa, como WPF, Avalonia, web o Blazor Hybrid.

## Orden de Trabajo Recomendado

1. Instalar Krypton Suite.
2. Crear `MainShellForm`.
3. Crear tema visual base.
4. Crear `LoginForm` mock.
5. Crear `AtencionesSisView` mock.
6. Validar en Windows.
7. Ajustar diseno.
8. Revalidar con Docker.
9. Decidir si se continua.
10. Recien despues evaluar conexion con datos reales.

## Riesgos

- Intentar migrar logica legacy demasiado pronto.
- Copiar formularios viejos sin redisenar la experiencia.
- Depender de DLLs legacy dentro del proyecto moderno.
- Perder tiempo conectando datos antes de validar la UI.
- Confundir Docker build con ejecucion visual.

## Resultado Minimo del Experimento

El experimento se considera completo cuando exista:

- Login mock funcional.
- Shell moderna tipo `FrmMaster`.
- Vista inicial `Atenciones SIS`.
- Navegacion por pestañas.
- Barra inferior con estacion y version.
- Datos mock suficientes para evaluar la experiencia.
- Build Docker exitoso.
- Validacion visual en Windows.

## Regla Principal

Primero se construye una experiencia moderna convincente. Si esa experiencia no convence, conectar base de datos o copiar logica legacy solo aumentaria el costo del experimento.
