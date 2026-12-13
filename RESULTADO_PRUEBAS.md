# Resultado de las pruebas — Páginas Amarillas de la empresa Capgemini (v1.0.0)

Fecha: 13 de diciembre de 2026 · Máquina: Linux (OpenJDK 25.0.5.1, .NET SDK 10.0.116, git 2.53)

## Resumen

| Prueba | Resultado |
|---|---|
| `scripts/probar.sh` (Java + .NET) | ✅ Todas superadas |
| Autoprueba Java (`--probar`, 51 contactos) | ✅ 16/16 |
| Autoprueba .NET (`--probar`, 51 contactos) | ✅ 16/16 |
| Modo interactivo Java (`buscar barcelona`, `oficinas`, `salir`) | ✅ |
| Salida `--json` válida, verificada con Python | ✅ Java: 51 contactos · .NET: búsqueda `madrid` = 30 |
| Fallback sin `datos/datos.json` (datos incrustados) | ✅ probado en Java y .NET copiando solo los binarios a una carpeta vacía |
| Lanzador `java/build-linux.sh` | ✅ (`--buscar madrid` → resultados) |
| Publicación Windows `dotnet publish -r win-x64` | ✅ `.exe` PE32+ x86-64 generado (148 KB, framework-dependent) |
| Búsqueda sin resultados (`zz-no-existe-9999`) | ✅ mensaje correcto, sin fallos |

Autoprueba (`--probar`, idéntica en Java y en .NET): encuentra la sede y la oficina de Madrid; Barcelona y Sogeti; Asturias y Oviedo sin acento; el CEO Laurent Perea (nombre completo y una sola palabra); la portavoz de prensa Ángeles García Molero sin acento; Capgemini Invent; Sogeti; la sede de París; la referencia de presidencia; 19 oficinas; ≥20 personas; el área Oficinas (19); el grupo Madrid (≥2); cero resultados ante texto inexistente; y el teléfono central +34 912 153 700.

## Incidencias encontradas y corregidas durante el desarrollo

1. **Fuente de nombres públicos:** las primeras búsquedas no encontraban una página de liderazgo de Capgemini España. Se localizaron perfiles públicos en la página del 50 aniversario, en la sección «Contacto» de notas de prensa y en la nota oficial de nombramiento de Laurent Perea (13-01-2026). No se inventó ningún nombre.
2. **Datos societarios:** el CIF y el domicilio se tomaron del aviso de privacidad oficial (CIF B08377715, Calle Puerto de Somport 9, Edificio Oxxeo, 28050 Madrid) y se verificaron en el HTML descargado.
3. **Arancha Torres:** su nombramiento como presidenta aparece en prensa especializada (09-09-2026) pero no se confirmó en la web oficial el 13-12-2026. Se incluye con nota de transparencia y se advierte de que debe verificarse; no se le atribuyen teléfono ni correo.
4. **Doble ejecución de la autoprueba:** la primera versión usaba `System.exit` implícito y el flujo interactivo no cerraba bien al leer de una tubería; se revisó el bucle de lectura (`ReadLine`/`readLine`) y las pruebas con `printf ... | java ...` pasan correctamente.
5. **Copia incrustada:** se generó con `tools/generar_datos_emergencia.py`; el JSON se parte en bloques <30 KB en Java (límite de 64 KB por constante String) y se incrusta como `raw string` en C#. Se probó el fallback forzando `PAGINAS_CAPGEMINI_JSON` a una ruta inexistente.
6. **Runtime .NET:** el proyecto apunta a `net8.0` con `<RollForward>LatestMajor</RollForward>` para funcionar también con runtimes superiores (probado con SDK 10.0.116).

## Prueba del ZIP de release

Se descomprimió `dist/paginas-amarillas-capgemini-v1.0.0.zip` en una carpeta temporal y se ejecutó:

- `./java/paginas-amarillas-capgemini --probar` → ✅ 16/16 (51 contactos).
- `dotnet dotnet/publish/PaginasAmarillasCapgemini.dll --probar` → ✅ 16/16 (51 contactos).
- `./java/paginas-amarillas-capgemini --buscar "laurent perea"` → ✅ 4 resultados (incluye la ficha del CEO).

El ZIP incluye el `.jar` de Java, el lanzador `java/paginas-amarillas-capgemini`, el `.exe` framework-dependent de Windows y el `.pdb`, el `.dll` y los `.json` de publicación de .NET.

## Datos verificados en la fuente

- Página oficial de ubicaciones: <https://www.capgemini.com/es-es/locations/>
  (19 entradas de España con dirección y teléfono; consultada el 13-12-2026).
- Página de contacto: <https://www.capgemini.com/es-es/contactenos/>
  (formulario oficial; no publica correo general).
- Aviso de privacidad: <https://www.capgemini.com/es-es/aviso-de-privacidad/>
  (Capgemini España, S.L., Calle Puerto de Somport 9, Edificio Oxxeo, 28050 Madrid, CIF B08377715).
- Nombramiento del CEO: <https://www.capgemini.com/es-es/noticias/notas-de-prensa/capgemini-nombra-a-laurent-perea-nuevo-consejero-delegado-de-capgemini-en-espana/>
  (13-01-2026; efecto 01-02-2026; menciona a Eva Cesteros al frente de Capgemini Engineering).
- Página del 50 aniversario: <https://www.capgemini.com/es-es/sobre-nosotros/quienes-somos/capgemini-espana-cumple-50-anos/>
  (18 perfiles profesionales públicos).
- Notas de prensa y sección «Contacto»: <https://www.capgemini.com/es-es/noticias/notas-de-prensa/>
  (Ángeles García Molero y Luis Antón Tobalina, comunicación y márketing).
- Nombramiento en Capgemini Invent: <https://www.capgemini.com/es-es/noticias/notas-de-prensa/carmen-castellvi-nombrada-directora-de-capgemini-invent-espana/>
  (03-04-2023).
- Consejo de Administración global: <https://www.capgemini.com/about-us/management-and-governance/board-of-directors/>
  (Aiman Ezzat, CEO; Paul Hermelin, Chairman).
- Sede global: <https://www.capgemini.com/contact-us/>
  (11 rue de Tilsitt, 75017 París; +33 1 47 54 50 00).

No se incluyen teléfonos directos ni correos personales de la plantilla: Capgemini no los publica y el programa no los inventa. El campo `personaReferencia` indica el cargo o el perfil público y remite a la centralita o al formulario oficial. Cualquiera puede añadir personas concretas con datos públicos verificados editando `datos/datos.json` (ver la guía didáctica).

Recuento: 2 sedes centrales (Madrid y París) + 19 oficinas (incluida Sogeti Barcelona) + 6 servicios centrales + 24 personas de referencia (18 del 50 aniversario, 4 de dirección y 2 de comunicación) = **51 contactos**.
