# Versión Windows (.NET) — Páginas Amarillas de la empresa Capgemini

## Requisitos

- **Windows 10/11** (x64) y el **SDK de .NET 8 o superior** para compilar:
  <https://dotnet.microsoft.com/es-es/download/dotnet/8.0>
- Para *ejecutar* el `.exe` del ZIP de release basta con el **runtime de .NET 8 o superior**
  (el proyecto usa `RollForward=LatestMajor`, así que también funciona con .NET 9/10).

## Compilar

Doble clic en `build-windows.bat` o, desde una consola:

```bat
cd dotnet
build-windows.bat
```

El ejecutable queda en `dotnet\publish\PaginasAmarillasCapgemini.exe`.

Si quieres un `.exe` **autocontenido** (no necesita instalar .NET en el equipo destino,
pero pesa ~65 MB), edita `build-windows.bat` y cambia `--self-contained true`
(o ejecuta directamente):

```bat
dotnet publish PaginasAmarillasCapgemini\PaginasAmarillasCapgemini.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -o publish
```

## Ejecutar

```bat
publish\PaginasAmarillasCapgemini.exe --buscar madrid
publish\PaginasAmarillasCapgemini.exe --oficinas
publish\PaginasAmarillasCapgemini.exe --personas
publish\PaginasAmarillasCapgemini.exe --listar --json
publish\PaginasAmarillasCapgemini.exe --probar
publish\PaginasAmarillasCapgemini.exe
```

Sin argumentos entra en modo interactivo (`buscar barcelona`, `oficinas`, `salir`…).

## Datos

El programa busca `datos\datos.json` en la carpeta actual y en las carpetas superiores
(hasta 4 niveles). También puedes forzar la ruta:

```bat
set PAGINAS_CAPGEMINI_JSON=C:\ruta\a\datos.json
```

Si no encuentra el archivo, usa la copia incrustada de emergencia (`DatosEmergencia.cs`),
de modo que el `.exe` funciona aunque se copie solo.
