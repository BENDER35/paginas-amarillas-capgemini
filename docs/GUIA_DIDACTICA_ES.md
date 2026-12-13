# Guía didáctica — Páginas Amarillas de la empresa Capgemini

## 1. ¿Qué aprenderás?

- Buscar contactos y personas de referencia de Capgemini en España por localidad, área, cargo o palabra clave, sin preocuparte por los acentos.
- Entender qué datos son **públicos** (direcciones, teléfonos centrales +34 912 153 700 y +34 930 038 500, cargos publicados) y cuáles **no se inventan** (teléfonos directos y correos personales), porque Capgemini no los publica.
- Compilar y ejecutar el mismo programa en dos tecnologías: **Java en Linux** y **.NET en Windows**.
- Editar `datos/datos.json` para añadir una persona de referencia **pública y verificada**, y regenerar la copia incrustada.
- Ejecutar las autopruebas (`--probar` y `scripts/probar.sh`) y entender sus resultados.

## 2. Conceptos previos (en 1 minuto)

- **Directorio / páginas amarillas**: lista de contactos con nombre, tipo, cargo, dirección, web y notas.
- **JSON** (`datos/datos.json`): texto estructurado que el programa lee. Cada contacto es un objeto `{ "id": ..., "nombre": ..., "personaReferencia": ..., ... }`.
- **Persona de referencia**: en Capgemini suele ser un cargo directivo o un perfil profesional público (CEO, dirección de una marca, comunicación, responsable de una oficina). Como la empresa no publica teléfonos ni correos personales, el programa muestra el cargo y la centralita. Nunca escribas datos privados ni inventados.
- **Autoprueba (`--probar`)**: 16 comprobaciones automáticas (búsquedas con y sin acento, filtros, teléfono central…). Si alguna falla, el programa sale con código ≠ 0.

## 3. Paso a paso — Linux (Java)

```bash
cd paginas-amarillas-capgemini-v1.0.0
bash java/build-linux.sh                                        # compila (categoría Java)
./java/paginas-amarillas-capgemini --buscar madrid              # sede y oficina de Madrid
./java/paginas-amarillas-capgemini --buscar asturias            # sin acento: ¡funciona!
./java/paginas-amarillas-capgemini --oficinas                   # 19 oficinas
./java/paginas-amarillas-capgemini --personas                   # 24 personas de referencia
./java/paginas-amarillas-capgemini --grupo barcelona           # 3 contactos
./java/paginas-amarillas-capgemini --probar                     # autoprueba
./java/paginas-amarillas-capgemini                              # modo interactivo
```

En modo interactivo escribe `buscar sevilla`, `oficinas`, `personas`, `area Oficinas` o `salir`. Añade `--json` para obtener la respuesta en JSON (útil para conectar con otros programas).

## 4. Paso a paso — Windows (.NET 8)

```bat
cd paginas-amarillas-capgemini-v1.0.0\dotnet
build-windows.bat
publish\PaginasAmarillasCapgemini.exe --buscar barcelona
publish\PaginasAmarillasCapgemini.exe --listar --json
publish\PaginasAmarillasCapgemini.exe --probar
```

Requisitos: SDK de .NET 8 o superior para compilar y runtime de .NET 8 o superior para ejecutar. El proyecto usa `RollForward=LatestMajor`, así que también funciona con runtimes posteriores (p. ej. .NET 10). Para un `.exe` autocontenido, cambia `--self-contained false` por `true` en `build-windows.bat`.

## 5. Añadir o corregir una persona de referencia

1. Abre `datos/datos.json` y localiza el contacto por su `id` (p. ej. `oficina-sevilla` o `direccion-laurent-perea`).
2. Cambia **solo** datos públicos y verificados en la web oficial. En `personaReferencia` mantén, si no hay nombre público, la fórmula «Contacto a través de la centralita +34 912 153 700 o del formulario oficial».
3. Valida el JSON (un error de comas rompe el archivo): `python3 -m json.tool datos/datos.json > /dev/null`.
4. Regenera la copia incrustada: `python3 tools/generar_datos_emergencia.py`.
5. Vuelve a probar: `bash scripts/probar.sh`.

> Transparencia: el contacto de presidencia de Arancha Torres procede de prensa especializada (septiembre de 2026) y no estaba confirmado en la web oficial el 13-12-2026. Si lo usas, verifícalo antes y actualiza la ficha cuando Capgemini lo publique.

## 6. Ejercicios propuestos

1. Busca tu provincia con `--grupo <tu-provincia>` (sin acento si lo tiene). ¿Cuántos contactos hay?
2. Busca con `--buscar prensa` y con `--buscar direccion`: compara los perfiles de comunicación con los de dirección.
3. Compara `--area Oficinas` (19) con `--buscar oficina` (también 19). ¿Qué diferencia hay entre filtrar por campo y buscar en todo el texto?
4. Exporta `--listar --json` a un archivo y ábrelo con un editor de JSON. Localiza un `personaReferencia`.
5. (Avanzado) Sigue una búsqueda en el código: `buscar(...)` normaliza acentos (NFD) y exige que todos los tokens aparezcan en el texto del contacto.

## 7. Resolución de problemas

| Síntoma | Causa probable | Solución |
|---|---|---|
| «Sin resultados» | Palabra no presente en ningún campo | Prueba con la localidad o con `--listar` |
| No encuentra el `datos.json` | Ejecutas desde otra carpeta | Usa la variable `PAGINAS_CAPGEMINI_JSON=ruta/datos.json` (el programa usará la copia incrustada) |
| Error `javac` | JDK demasiado antiguo | Instala JDK 17+ (`java -version`) |
| Error `dotnet` | Sin SDK de .NET 8 | Instálalo desde <https://dotnet.microsoft.com/download/dotnet/8.0> |
| JSON inválido tras editar | Coma o comilla de más | `python3 -m json.tool datos/datos.json` señala la línea |
| El cargo cambió | La empresa actualizó su web | Corrige `datos/datos.json`, regenera y prueba |

## 8. Resumen de comandos

`--listar` · `--buscar <texto>` · `--area <texto>` · `--cargo <texto>` · `--grupo <texto>` (`--ciudad`/`--provincia`) · `--oficinas` · `--personas` · `--id <id>` · `--probar` · `--help` · `--version` · `--json`
