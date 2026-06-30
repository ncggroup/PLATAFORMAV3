# Analisis de Alcance: FrmMaster Legacy

## Proposito

Este documento resume lo que hace `FrmMaster` en la plataforma legacy y que impacto tiene sobre el prototipo moderno `PLATAFORMAV3 Modern`.

La finalidad es evitar disenar la Fase 2 solo como una pantalla visual. `FrmMaster` no es solamente una vista: tambien concentra arranque, sesion, permisos, navegacion, apertura de modulos, estado visual y varias decisiones operativas.

Repositorio legacy analizado:

```text
/Users/lincolgorpa/Documents/proyect/yurimaguas/plataforma/PLATAFORMA
```

Archivos principales:

```text
plataforma/presentacion/FrmMaster.vb
plataforma/presentacion/FrmMaster.designer.vb
plataforma/presentacion/FrmMaster.resx
```

Tamano aproximado:

```text
FrmMaster.vb            628 lineas
FrmMaster.designer.vb  1117 lineas
FrmMaster.resx         3046 lineas
```

## Responsabilidad Real de FrmMaster

`FrmMaster` cumple estas responsabilidades:

- Shell principal de la aplicacion.
- Punto visual posterior al login.
- Orquestador de arranque.
- Conexion inicial a base de datos.
- Validacion de estacion/equipo.
- Carga de configuracion funcional.
- Apertura de login.
- Validacion de version.
- Aplicacion de permisos por perfil.
- Navegacion por ribbon.
- Apertura de formularios embebidos en pestanas.
- Apertura de algunos formularios flotantes.
- Barra de estado con estacion y version.
- Ajuste manual de ventanas para el flujo FUA.

Para el prototipo moderno, esto implica que `MainShellForm` debe pensarse como una shell de aplicacion, no solo como un formulario con botones.

## Flujo de Arranque Legacy

Secuencia observada:

```text
FrmMaster_Load
  -> ConfigurarEstadoVisualInicial
     -> Hide
     -> LabelItem5 = AppConfig.HospitalName
     -> Icon = ICONONEW_2
     -> btnpanelcontrol_Click
        -> abre Atenciones SIS como pestana inicial
  -> ConectarBaseDatos
     -> InicioSesion.Conectar
        -> Conexion.IniciarSesion
  -> AutorizarEquipo
     -> bypass desarrollo o SP_CSLT_ESTACION por MAC
  -> CConfig._obtenertconfig
     -> SP_OBTENERCONFIG
     -> SP_GETPERIODO
  -> IniciarSesionUsuario
     -> Frmlogueo.ShowDialog
     -> CUsuario.login
     -> InicioSesion.ConectarOra opcional
     -> set _APIREST / _APIRESTPOST
     -> ValidarVersionSoftware
        -> SP_VERIFICAVERSION
  -> ConfigurarEntornoSegunPerfil
  -> Show
```

Implicacion para el prototipo:

- En Fase 2 no conviene conectar BD ni login real.
- Si se replica el flujo, debe ser con `AppSession` mock.
- La shell moderna debe poder recibir una sesion ya autenticada.
- El login mock de Fase 3 debe alimentar la misma informacion que `FrmMaster` espera: usuario, perfil, hospital, estacion y version.

## Configuracion y Estado Global

`FrmMaster` consume variables globales desde:

```text
plataforma/presentacion/Configuraciones.vb
plataforma/presentacion/globales.vb
```

Variables relevantes:

```text
_motorBd
_ServidorSQL
_UserSQL
_claveSQL
_databaseSQL
_BypassSeguridad
_esquema
appversion
G_SCHEME
G_LPAD
_usuario
_config
_APIREST
_APIRESTPOST
```

`_config` es `EConfig` y contiene, entre otros:

```text
Ate_IdEESS
Ate_IdEESSUBIG
Ate_IdPPDD
Ate_IdOdsis
Ate_Periodo
Ate_Mes
Ate_estacion
Ate_nombre
Versionapp
ruta
Coduser
Clave
Clavezip
ActivarFirma
ActivarPDF
Linksoasis
Linkpdf
Mac
```

`_usuario` es `EUsuario` y contiene:

```text
IdUsuario
CodUsuario
Nombre
NombreUser
USER_INSTITUCIONAL
Perfil.CodigoInt
Estado.Codigo
```

Implicacion para el prototipo:

- Crear modelos propios, no reutilizar entidades legacy.
- `AppSession` debe cubrir lo minimo:
  - usuario
  - perfil
  - hospital
  - estacion
  - version
  - periodo/mes en una fase posterior
- Mantener configuracion mock hasta que la shell este validada visualmente.

## Estructura Visual Legacy

`FrmMaster` hereda de:

```text
DevComponents.DotNetBar.RibbonForm
```

Componentes visuales principales:

```text
RBPrincipal      Ribbon superior
Tabcoberturas   Area central de pestanas
Bar1            Barra inferior de estado
ApplicationButton1 Menu tipo File/Home
NotifyIcon      Icono en bandeja
```

Tabs del ribbon:

```text
Auditoria Prestacional
Envio
Mantenimiento y Seguridad
```

Grupos del ribbon:

```text
Modulo de Atenciones
Transferencias
Accesos de Sistemas
Modulo Administrativo
```

Barra inferior:

```text
ESTACION: <equipo>
VERSION: <appversion>
```

Menu tipo archivo:

```text
Mis Datos Personales
Lugar de Trabajo
Web Service
Options
Exit
```

Observacion:

- Varias etiquetas internas siguen con textos legacy o placeholders.
- `LabelItem5` se actualiza dinamicamente con `AppConfig.HospitalName`, pero en el designer tiene texto antiguo de otro hospital.
- `lbPersonalNomb` y `LabelItem5` estan `Visible = False` en el designer, aunque se actualizan por codigo.

## Mapa de Modulos y Acciones

### Modulo de Atenciones

| Boton legacy | Accion | Formulario destino | Tipo de apertura |
|---|---|---|---|
| `Atenciones SIS` | `btnpanelcontrol_Click` | `frmProcListaFua` | Pestana unica |
| `Atenciones SIS` doble click | `btnpanelcontrol_DoubleClick` | `frmProcListaFua` | Nueva pestana |
| `FUA` | `btnMonitoreo_Click` | `frmFUALite` | Ventana flotante |
| `FUA` click derecho | `btnMonitoreo_MouseUp` | 2 instancias de `frmFUALite` | Ventanas lado a lado |
| `Quimioterapia` | `btnquimioterapia_Click` | `frmQuimioterapia` | Pestana unica |
| `Quimioterapia` doble click | `btnquimioterapia_DoubleClick` | `frmQuimioterapia` | Nueva pestana |
| `Cuenta` | `bticuenta_Click` | `frmlistacuentasAgrupadas` | Pestana unica, nombre actual `ImrpimirPDF` |
| `Firma` | `btnfirma_Click` | comentado | Sin efecto actual |
| `Reportes Envios` | `btnreportes_Click` | `FrmReportes` | Pestana nueva |
| `Lista de Atenciones` | `btntabladinamica_Click` | `FrmDatafilterAtenciones` | Pestana unica |
| `Atenciones SOAT` | `btnlistacuentassoat_Click` | `frmlistaSOAT` | Pestana unica |

### Envio

| Boton legacy | Accion | Formulario destino | Tipo de apertura |
|---|---|---|---|
| `Envio` | `btnenviarsoa_Click` | `frmpaquetesoa` | Pestana nueva |
| `Periodo` | `btnperiodo_Click` | `frmperiodo` | Dialogo |
| `Mundo IPRESS` | `btnmundoipress_Click` | `frmImportarExcel` | Pestana unica |
| `Data Preliminar` | sin handler observado | no definido | No implementado en FrmMaster |
| `Data Valorizada` | sin handler observado | no definido | No implementado en FrmMaster |
| `Precio Farmacia` | sin handler observado | no definido | No implementado en FrmMaster |

### Mantenimiento y Seguridad

| Boton legacy | Accion | Formulario destino | Tipo de apertura |
|---|---|---|---|
| `Usuarios` | `btnusuario_Click` | `FrmUsuario` | Pestana unica |
| `Estaciones de Trabajo` | `btnregistroestacion_Click` | `frmEstacion` | Pestana unica |
| `Reporte` | `btnreportesactividades_Click` | `FrmReporte` | Ventana flotante |
| `Catalogos` | `btncatalogos_Click` | `FrmPrestaciones` | Ventana flotante |
| `Criterios Medicos` | `btnreglas_Click` | `FrmReglas` | Pestana nueva |

### Acciones ocultas o parciales

| Elemento | Estado |
|---|---|
| `btnimprimirpdf` | `Visible = False`, abre `frmImrpimirPDF` |
| `btnfirma` | `Enabled = False`, handler comentado |
| `btnquimioterapia` | `Enabled = False` en designer, luego visibilidad se controla por perfil |
| `btnlistacuentassoat` | `Enabled = False` en designer |
| `RibbonBar2` | `Visible = False` |
| `ButtonItem3`, `ButtonItem4`, `btifarmaciaPrecios` | sin handler en `FrmMaster` |

## Sistema de Pestanas

`FrmMaster` implementa su propio mecanismo:

```text
CREARPESTANA(nombre, orden, formulario, crea)
  si crea = True:
    siempre crea nueva pestana
  si crea = False:
    busca pestana existente por texto
    si existe, la selecciona y cierra el nuevo formulario
    si no existe, crea pestana
```

La pestana se crea con:

```text
TabItem
TabControlPanel
formulario.TopLevel = False
formulario.FormBorderStyle = None
formulario.Dock = Fill
```

Implicacion para el prototipo:

- Necesitamos una abstraccion de workspace/tabs.
- Cada modulo debe declarar si abre:
  - pestana unica
  - pestana nueva
  - dialogo
  - ventana flotante
- El prototipo no debe acoplar botones directamente a formularios; conviene crear un `ModuleDefinition` o equivalente.

## Sistema de Permisos por Perfil

Perfiles observados:

```text
1 ADMINISTRADOR
2 COORDINADOR
3 AUDITOR
4 DIGITADOR
5 PROFESIONAL
```

Visibilidad base:

```text
rbtiauditoria = visible
btnpanelcontrol = visible
btnMonitoreo = visible
```

Se ocultan inicialmente:

```text
btnquimioterapia
btnfirma
btnreportes
rbtienvio
btnenviarsoa
btnperiodo
rbtimantenimiento
rbbaccesos
rbbcriterio
```

Reglas observadas:

| Perfil | Visibilidad adicional |
|---|---|
| Administrador | Quimioterapia, Firma, Reportes, Envio, Enviar SOA, Periodo, Mantenimiento, Accesos, Criterios |
| Coordinador | Quimioterapia, Firma, Reportes, Envio, Enviar SOA, Mantenimiento, Criterios |
| Auditor | Reportes, Envio, Enviar SOA |
| Digitador | Solo base |
| Profesional | Quimioterapia |

Implicacion para el prototipo:

- La Fase 2 debe mostrar visualmente modulos, pero no necesita permisos reales.
- La Fase 3, con login mock, debe simular perfiles.
- Conviene modelar permisos como metadata de modulo:

```text
ModuleDefinition
  Key
  Title
  Group
  OpenMode
  AllowedProfiles
```

## Repercusiones para el Prototipo

### Debe representarse en Fase 2

- Shell principal maximizada.
- Identidad de aplicacion `PLATAFORMA V3`.
- Hospital visible.
- Usuario/perfil visible aunque sea mock.
- Navegacion principal por grupos.
- Workspace central con pestanas.
- Pestana inicial `Atenciones SIS`.
- Barra inferior con estacion y version.
- Estado visual profesional equivalente, no copia exacta de DotNetBar.

### Puede simularse en Fase 2

- Conexion a BD.
- Login.
- Validacion MAC.
- Version remota.
- Permisos.
- Periodo/mes.
- API PDF/Firma.
- Iconos finales.

### Debe quedar fuera de Fase 2

- SPs reales.
- `Conexion.Sql`.
- `CConfig`.
- `CUsuario.login`.
- `CFUA`.
- Integracion SIS/SIGH.
- Firma/PDF real.
- Apertura real de todos los formularios legacy.

## Alcance Recomendado para Fase 2

Fase 2 debe entregar una shell visual con datos mock y una navegacion coherente.

Incluido:

- `MainShellForm` moderno.
- Header con:
  - `PLATAFORMA V3`
  - usuario mock
  - perfil mock
  - hospital mock
- Navegacion agrupada:
  - Atenciones
  - Envio
  - Mantenimiento
- Workspace central con tabs.
- Apertura inicial de `Atenciones SIS`.
- Apertura mock de:
  - FUA
  - Reportes
  - Envio
  - Criterios Medicos
- Barra inferior:
  - estacion
  - version
  - ambiente
- Componente de registro de modulos.

No incluido:

- Login real.
- Permisos reales.
- BD.
- Formularios completos.
- Lado a lado real de FUA.

## Riesgos Detectados

- `FrmMaster` mezcla UI, arranque, permisos y navegacion.
- Hay `Catch` vacios en muchos handlers.
- Algunas acciones no tienen handler o estan comentadas.
- Hay nombres de pestana incorrectos, por ejemplo `Cuenta` abre pestana `ImrpimirPDF`.
- `FUA` no se abre como pestana sino como ventana flotante y reacomoda la ventana principal.
- La UI legacy depende fuertemente de DotNetBar.
- El estado global esta disperso en modulos globales.
- Permisos estan hardcodeados por `CodigoInt`.

## Decision Tecnica

Para el prototipo moderno no conviene replicar internamente el diseno legacy. Conviene replicar la intencion funcional:

```text
FrmMaster legacy = shell + sesion + permisos + navegacion + workspace
MainShellForm moderno = shell + navegacion + workspace + estado de sesion mock
```

La modernizacion debe separar responsabilidades:

```text
Program/App        arranque y sesion
Shell              layout y workspace
Features          vistas por modulo
Shared/UI         componentes visuales reutilizables
ModuleDefinition  metadata de navegacion/permisos
```

## Resultado de Esta Inspeccion

Antes de Fase 2, el alcance correcto no es "hacer una ventana parecida a FrmMaster".

El alcance correcto es construir una shell moderna que represente:

- el flujo posterior al login,
- los grupos funcionales principales,
- el workspace por pestanas,
- los estados de sesion,
- y una estrategia futura para permisos/modulos.

Con esto, Fase 2 puede avanzar sin arrastrar conexiones, SPs ni formularios legacy.
