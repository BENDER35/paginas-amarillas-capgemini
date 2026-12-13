# Páginas Amarillas de la empresa Capgemini

Buscador local de **datos de contacto y personas de referencia** de **Capgemini en España**: **2 sedes centrales** (Madrid y París), **19 oficinas** publicadas en la web oficial (incluida Sogeti), 6 servicios centrales —contacto, empleo, inversores, ética y las marcas Capgemini Engineering e Invent—, la dirección en España y **24 perfiles profesionales públicos** (18 de la página del 50 aniversario, 4 de dirección y 2 de comunicación) = **51 contactos**.

- 🇪🇸 Español: `README.md` · 🇬🇧 English: `README.en.md` · 🇪🇺 Euskara: `README.eu.md` · 🇦🇸 Bable/Asturianu: `README.ast.md`
- 📖 Guía didáctica en los 4 idiomas: `docs/GUIA_DIDACTICA_ES.md`, `docs/GUIA_DIDACTICA_EN.md`, `docs/GUIA_DIDACTICA_EU.md`, `docs/GUIA_DIDACTICA_AST.md`

## Aviso importante sobre «personas de referencia»

Capgemini **no publica** teléfonos directos ni correos personales de su plantilla. Por eso este programa **no inventa** nombres, teléfonos ni correos: cuando no hay dato público, el campo `personaReferencia` remite a la **centralita +34 912 153 700** o al **formulario oficial**. Los nombres que aparecen son cargos y perfiles publicados por Capgemini en su web (página del 50 aniversario, notas de prensa y Consejo de Administración). El teléfono de Barcelona es **+34 930 038 500**; el de la sede global de París, **+33 1 47 54 50 00**.

> El contacto de presidencia de Arancha Torres procede de prensa especializada (septiembre de 2026) y **no estaba confirmado en la web oficial** en la fecha de consulta; se incluye con aviso de transparencia y debe verificarse antes de usarlo.

Prevalece siempre la web oficial: <https://www.capgemini.com/es-es/locations/> y <https://www.capgemini.com/es-es/contactenos/>

Fuentes consultadas el 13-12-2026: página oficial de ubicaciones, página de contacto, aviso de privacidad (Capgemini España, S.L., Calle Puerto de Somport 9, Edificio Oxxeo, 28050 Madrid, CIF B08377715), nota de prensa del nombramiento de Laurent Perea como Consejero Delegado (13-01-2026), página del 50 aniversario, página de notas de prensa y Consejo de Administración global.

## Versiones

| Plataforma | Lenguaje | Cómo compilar |
|---|---|---|
| 🐧 Linux | Java (JDK 17+, sin dependencias) | `bash java/build-linux.sh` |
| 🪟 Windows | .NET 8 (`dotnet publish`) | `dotnet\publish\PaginasAmarillasCapgemini.exe` — ver `dotnet/README-WINDOWS.md` y `dotnet/build-windows.bat` |

Ambas versiones comparten `datos/datos.json`, buscan sin distinguir acentos ni mayúsculas y traen una copia incrustada de emergencia si no encuentran el archivo.

## Uso rápido

**Linux (Java):**

```bash
bash java/build-linux.sh
./java/paginas-amarillas-capgemini --buscar madrid
./java/paginas-amarillas-capgemini --oficinas
./java/paginas-amarillas-capgemini --personas
./java/paginas-amarillas-capgemini                        # modo interactivo
./java/paginas-amarillas-capgemini --probar               # autoprueba
```

**Windows (.NET):**

```bat
dotnet\build-windows.bat
dotnet\publish\PaginasAmarillasCapgemini.exe --buscar barcelona
dotnet\publish\PaginasAmarillasCapgemini.exe --listar --json
```

Comandos: `--listar`, `--buscar <texto>`, `--area <texto>`, `--cargo <texto>`, `--grupo <texto>` (`--ciudad` y `--provincia` son equivalentes), `--oficinas`, `--personas`, `--id <id>`, `--probar`, `--help`, y `--json` para salida JSON. Sin argumentos entra en modo interactivo (`buscar sevilla`, `oficinas`, `salir`…).

Ejemplos: `--buscar madrid` · `--buscar asturias` (sin acento vale) · `--area Oficinas` (19) · `--grupo Barcelona` (3) · `--buscar prensa` · `--buscar perea`.

## Pruebas

```bash
bash scripts/probar.sh        # Java + .NET: autoprueba, interactivo, JSON válido
```

Las autopruebas (`--probar`, 16 comprobaciones en cada versión) verifican Madrid/Barcelona/Asturias sin acento, el CEO Laurent Perea, la portavoz de prensa sin acento, Capgemini Invent, Sogeti, la sede de París, el filtro de 19 oficinas, ≥20 personas, el área Oficinas, el grupo Madrid, cero resultados ante texto inexistente y el teléfono central +34 912 153 700. Detalle en `RESULTADO_PRUEBAS.md`.

## Estructura

```
datos/datos.json          Los 51 contactos (editable; ver la guía)
java/                     Versión Linux (Java): PaginasAmarillasCapgemini.java + DatosEmergencia.java
dotnet/                   Versión Windows (.NET 8): Program.cs + DatosEmergencia.cs
docs/                     Guía didáctica ES / EN / EU / AST
scripts/                  probar.sh · mirror_sync.sh · crear-release-zip.sh
tools/generar_datos_emergencia.py   Regenera la copia incrustada desde datos.json
```

## Espejo GitHub ↔ GitLab

Repositorio principal en GitHub (`BENDER35/paginas-amarillas-capgemini`) con espejo automático bidireccional en GitLab (`BENDER_5000/paginas-amarillas-capgemini`): workflow `Mirror GitHub -> GitLab` + job `mirror-a-github` de `.gitlab-ci.yml` + job programado de reserva cada 15 min + `scripts/mirror_sync.sh` como rescate manual. Ver `VERIFICACION_MIRROR.md`.

## Release

```bash
bash scripts/crear-release-zip.sh v1.0.0 dist   # ZIP con Java (.jar) + Windows (.exe win-x64)
```

Licencia MIT — ver `LICENSE`.
