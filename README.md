# PLATAFORMAV3

Experimento moderno para reconstruir la plataforma como una aplicacion WinForms
en .NET 10. El primer objetivo es validar la shell visual antes de conectar la
logica legacy.

## Estructura

- `PLATAFORMAV3.Modern.slnx`: solucion .NET 10.
- `src/Plataforma.KryptonModern`: aplicacion WinForms inicial con Krypton Toolkit.
- `Dockerfile`: build de validacion con `mcr.microsoft.com/dotnet/sdk:10.0`.

## Build con Docker

```bash
docker run --rm \
  -v "$PWD":/workspace \
  -w /workspace \
  mcr.microsoft.com/dotnet/sdk:10.0 \
  dotnet build PLATAFORMAV3.Modern.slnx --configuration Debug
```

Tambien se puede validar con:

```bash
docker build -t plataformav3-modern-build .
```

## Ver la UI

Docker valida compilacion, pero no abre la ventana WinForms. Para ver cambios
visuales, ejecutar el proyecto en Windows:

```bash
dotnet run --project src/Plataforma.KryptonModern/Plataforma.KryptonModern.vbproj
```
