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

---

## Aviso legal

- **Carácter no oficial:** Este proyecto es una iniciativa ciudadana e informativa, sin vinculación con la administración, organismo o empresa cuyos datos se recopilan. No es un canal oficial de atención ni de tramitación.
- **Veracidad y actualización:** Los datos proceden de fuentes públicas y oficiales cuando así se indica, pero pueden contener errores o quedar desactualizados sin previo aviso. Verifica siempre la información en la fuente oficial antes de cualquier uso oficial o relevante.
- **Datos personales:** Solo se incluyen datos de contacto públicos (cargos, teléfonos de centralita/servicios y webs institucionales). Si eres una persona afectada y quieres solicitar la corrección, actualización o eliminación de tus datos, abre un *issue* en este repositorio o contacta con la persona titular del proyecto. El tratamiento se realiza conforme al Reglamento (UE) 2016/679 (RGPD) y la Ley Orgánica 3/2018 (LOPDGDD).
- **Propiedad intelectual y reutilización:** El código se distribuye bajo la licencia indicada en `LICENSE`, si existe. Los datos y contenidos de terceros pertenecen a sus respectivos titulares y deben reutilizarse respetando las condiciones publicadas por cada fuente (por ejemplo, términos de *open data* o licencia ODbL cuando proceda).
- **Responsabilidad:** La persona autora no responde del uso que se haga de la información ni de los daños derivados de decisiones tomadas basándose en ella, ni de los contenidos de los sitios enlazados. El uso de este proyecto implica aceptar este aviso.
- **Emergencias y envío de currículums:** No utilices los teléfonos, correos electrónicos ni direcciones de este directorio para casos de emergencia ni para enviar tu currículum al departamento de recursos humanos de ningún organismo o empresa. En caso de emergencia llama al 112 o contacta directamente con el servicio oficial correspondiente, y para enviar tu currículum utiliza únicamente los canales oficiales de empleo de cada organismo o empresa. Este proyecto es solo un directorio informativo y no es un canal oficial de atención, tramitación ni selección de personal.
