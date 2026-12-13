# Didactic guide — Capgemini Company Yellow Pages

## 1. What will you learn?

- How to search Capgemini Spain contacts and reference persons by location, area, role or keyword, without worrying about accents.
- To tell **public** data (addresses, central phones +34 912 153 700 and +34 930 038 500, published roles) from data that **must not be invented** (direct phones and personal emails), because Capgemini does not publish them.
- How to build and run the same program in two technologies: **Java on Linux** and **.NET on Windows**.
- How to edit `datos/datos.json` to add a **public, verified** reference person, and regenerate the embedded copy.
- How to run the self-tests (`--probar` and `scripts/probar.sh`) and understand the results.

## 2. Background (in 1 minute)

- **Directory / yellow pages**: a list of contacts with name, type, role, address, website and notes.
- **JSON** (`datos/datos.json`): structured text the program reads. Each contact is an object `{ "id": ..., "nombre": ..., "personaReferencia": ..., ... }`.
- **Reference person**: at Capgemini this is usually a leadership role or a public professional profile (CEO, brand director, communications, office manager). Because the company does not publish personal phones or emails, the program shows the role and the switchboard. Never write private or invented data.
- **Self-test (`--probar`)**: 16 automatic checks (searches with and without accents, filters, central phone…). If any fails, the program exits with a code ≠ 0.

## 3. Step by step — Linux (Java)

```bash
cd paginas-amarillas-capgemini-v1.0.0
bash java/build-linux.sh                                        # builds (Java category)
./java/paginas-amarillas-capgemini --buscar madrid              # Madrid head office and office
./java/paginas-amarillas-capgemini --buscar asturias            # no accent needed: it works!
./java/paginas-amarillas-capgemini --oficinas                   # 19 offices
./java/paginas-amarillas-capgemini --personas                   # 24 reference persons
./java/paginas-amarillas-capgemini --grupo barcelona           # 3 contacts
./java/paginas-amarillas-capgemini --probar                     # self-test
./java/paginas-amarillas-capgemini                              # interactive mode
```

In interactive mode type `buscar sevilla`, `oficinas`, `personas`, `area Oficinas` or `salir`. Add `--json` to get the answer as JSON (useful to connect with other programs).

## 4. Step by step — Windows (.NET 8)

```bat
cd paginas-amarillas-capgemini-v1.0.0\dotnet
build-windows.bat
publish\PaginasAmarillasCapgemini.exe --buscar barcelona
publish\PaginasAmarillasCapgemini.exe --listar --json
publish\PaginasAmarillasCapgemini.exe --probar
```

Requirements: .NET 8 SDK or later to build, and .NET 8 runtime or later to run. The project uses `RollForward=LatestMajor`, so later runtimes (e.g. .NET 10) also work. For a self-contained `.exe`, change `--self-contained false` to `true` in `build-windows.bat`.

## 5. Adding or fixing a reference person

1. Open `datos/datos.json` and find the contact by its `id` (e.g. `oficina-sevilla` or `direccion-laurent-perea`).
2. Change **only** public data verified on the official website. In `personaReferencia`, if there is no public name, keep the formula "Contact through the switchboard +34 912 153 700 or the official form".
3. Validate the JSON (a stray comma breaks the file): `python3 -m json.tool datos/datos.json > /dev/null`.
4. Regenerate the embedded copy: `python3 tools/generar_datos_emergencia.py`.
5. Test again: `bash scripts/probar.sh`.

> Transparency: the presidency contact for Arancha Torres comes from specialised press (September 2026) and was not confirmed on the official website on 2026-12-13. If you use it, verify it first and update the record when Capgemini publishes it.

## 6. Suggested exercises

1. Search your province with `--grupo <your-province>` (without accents if it has any). How many contacts are there?
2. Search `--buscar prensa` and `--buscar direccion`: compare communications profiles with leadership ones.
3. Compare `--area Oficinas` (19) with `--buscar oficina` (also 19). What is the difference between filtering by field and searching all text?
4. Export `--listar --json` to a file and open it with a JSON editor. Find a `personaReferencia`.
5. (Advanced) Follow a search in the code: `buscar(...)` normalises accents (NFD) and requires all tokens to appear in the contact text.

## 7. Troubleshooting

| Symptom | Likely cause | Solution |
|---|---|---|
| "No results" | The word is in no field | Try the location or `--listar` |
| `datos.json` not found | You run from another folder | Use `PAGINAS_CAPGEMINI_JSON=path/datos.json` (the program will use the embedded copy) |
| `javac` error | JDK too old | Install JDK 17+ (`java -version`) |
| `dotnet` error | No .NET 8 SDK | Install it from <https://dotnet.microsoft.com/download/dotnet/8.0> |
| Invalid JSON after editing | Extra comma or quote | `python3 -m json.tool datos/datos.json` points to the line |
| The role changed | The company updated its website | Fix `datos/datos.json`, regenerate and test |

## 8. Command summary

`--listar` · `--buscar <text>` · `--area <text>` · `--cargo <text>` · `--grupo <text>` (`--ciudad`/`--provincia`) · `--oficinas` · `--personas` · `--id <id>` · `--probar` · `--help` · `--version` · `--json`
