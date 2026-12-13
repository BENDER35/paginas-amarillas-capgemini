# Capgemini Company Yellow Pages

Local search tool for **contact details and reference persons** of **Capgemini in Spain**: **2 head offices** (Madrid and Paris), **19 offices** published on the official website (including Sogeti), 6 central services —contact, careers, investors, ethics and the Capgemini Engineering and Invent brands—, the Spanish leadership and **24 public professional profiles** (18 from the 50th anniversary page, 4 from leadership and 2 from communications) = **51 contacts**.

- 🇪🇸 Spanish: `README.md` · 🇬🇧 English: `README.en.md` · 🇪🇺 Basque: `README.eu.md` · 🇦🇸 Bable/Asturian: `README.ast.md`
- 📖 Didactic guide in all four languages: `docs/GUIA_DIDACTICA_ES.md`, `docs/GUIA_DIDACTICA_EN.md`, `docs/GUIA_DIDACTICA_EU.md`, `docs/GUIA_DIDACTICA_AST.md`

## Important notice about "reference persons"

Capgemini **does not publish** direct phone numbers or personal email addresses of its staff. Therefore this program **does not invent** names, phones or emails: when there is no public data, the `personaReferencia` field points to the **switchboard +34 912 153 700** or the **official form**. The names shown are roles and profiles published by Capgemini on its website (50th anniversary page, press releases and Board of Directors). The Barcelona number is **+34 930 038 500**; the global head office in Paris is **+33 1 47 54 50 00**.

> The presidency contact for Arancha Torres comes from specialised press (September 2026) and was **not confirmed on the official website** on the consultation date; it is included with a transparency note and must be verified before use.

The official website always prevails: <https://www.capgemini.com/es-es/locations/> and <https://www.capgemini.com/es-es/contactenos/>

Sources consulted on 2026-12-13: official locations page, contact page, privacy notice (Capgemini España, S.L., Calle Puerto de Somport 9, Edificio Oxxeo, 28050 Madrid, CIF B08377715), press release announcing Laurent Perea as CEO (2026-01-13), 50th anniversary page, press releases page and global Board of Directors page.

## Versions

| Platform | Language | How to build |
|---|---|---|
| 🐧 Linux | Java (JDK 17+, no dependencies) | `bash java/build-linux.sh` |
| 🪟 Windows | .NET 8 (`dotnet publish`) | `dotnet\publish\PaginasAmarillasCapgemini.exe` — see `dotnet/README-WINDOWS.md` and `dotnet/build-windows.bat` |

Both versions share `datos/datos.json`, search ignoring accents and case, and include an embedded emergency copy if the file is missing.

## Quick start

**Linux (Java):**

```bash
bash java/build-linux.sh
./java/paginas-amarillas-capgemini --buscar madrid
./java/paginas-amarillas-capgemini --oficinas
./java/paginas-amarillas-capgemini --personas
./java/paginas-amarillas-capgemini                        # interactive mode
./java/paginas-amarillas-capgemini --probar               # self-test
```

**Windows (.NET):**

```bat
dotnet\build-windows.bat
dotnet\publish\PaginasAmarillasCapgemini.exe --buscar barcelona
dotnet\publish\PaginasAmarillasCapgemini.exe --listar --json
```

Commands: `--listar`, `--buscar <text>`, `--area <text>`, `--cargo <text>`, `--grupo <text>` (`--ciudad` and `--provincia` are equivalent), `--oficinas`, `--personas`, `--id <id>`, `--probar`, `--help`, and `--json` for JSON output. Without arguments it enters interactive mode (`buscar sevilla`, `oficinas`, `salir`…).

Examples: `--buscar madrid` · `--buscar asturias` (no accent needed) · `--area Oficinas` (19) · `--grupo Barcelona` (3) · `--buscar prensa` · `--buscar perea`.

## Tests

```bash
bash scripts/probar.sh        # Java + .NET: self-test, interactive mode, valid JSON
```

The self-tests (`--probar`, 16 checks per version) verify Madrid/Barcelona/Asturias without accents, CEO Laurent Perea, the press spokesperson without accents, Capgemini Invent, Sogeti, the Paris head office, the 19-office filter, ≥20 people, the Oficinas area, the Madrid group, zero results for unknown text and the central phone +34 912 153 700. Details in `RESULTADO_PRUEBAS.md`.

## Structure

```
datos/datos.json          The 51 contacts (editable; see the guide)
java/                     Linux version (Java): PaginasAmarillasCapgemini.java + DatosEmergencia.java
dotnet/                   Windows version (.NET 8): Program.cs + DatosEmergencia.cs
docs/                     Didactic guide ES / EN / EU / AST
scripts/                  probar.sh · mirror_sync.sh · crear-release-zip.sh
tools/generar_datos_emergencia.py   Regenerates the embedded copy from datos.json
```

## GitHub ↔ GitLab mirror

Main repository on GitHub (`BENDER35/paginas-amarillas-capgemini`) with an automatic bidirectional mirror on GitLab (`BENDER_5000/paginas-amarillas-capgemini`): `Mirror GitHub -> GitLab` workflow + `mirror-a-github` job in `.gitlab-ci.yml` + scheduled fallback job every 15 min + `scripts/mirror_sync.sh` as manual rescue. See `VERIFICACION_MIRROR.md`.

## Release

```bash
bash scripts/crear-release-zip.sh v1.0.0 dist   # ZIP with Java (.jar) + Windows (.exe win-x64)
```

MIT license — see `LICENSE`.

---

## Legal notice

- **Unofficial nature:** This is a citizen, information-only initiative, with no affiliation to the administration, body or company whose data are collected here. It is not an official service or processing channel.
- **Accuracy and updates:** The data come from public, official sources where stated, but may contain errors or become outdated without prior notice. Always verify the information at the official source before any official or relevant use.
- **Personal data:** Only public contact data are included (public offices, switchboard/service phone numbers and institutional websites). If you are an affected person and wish to request correction, updating or deletion of your data, please open an issue in this repository or contact the project owner. Processing complies with Regulation (EU) 2016/679 (GDPR) and Spanish Organic Law 3/2018 (LOPDGDD).
- **Intellectual property and reuse:** The code is distributed under the licence stated in `LICENSE`, if any. Third-party data and content belong to their respective owners and must be reused in accordance with the terms published by each source (for example, open data terms or the ODbL licence where applicable).
- **Liability:** The author is not liable for how the information is used, for damage arising from decisions based on it, or for the content of linked sites. Using this project implies acceptance of this notice.
- **Emergencies and submitting CVs:** Do not use the phone numbers, email addresses or postal addresses in this directory for emergencies or to send your CV to the human resources department of any body or company listed here. In an emergency call 112 or contact the relevant official service directly, and to submit your CV use only the official employment channels of each body or company. This project is only an information directory and is not an official channel for assistance, processing or staff recruitment.

<!-- email-linkedin-v1.1.0 -->
## Search by email and LinkedIn (v1.1.0, 2026-12-13)

Every database in this series supports searching by email address and by LinkedIn account. Common dependency-free tool:

```bash
python3 buscar_contactos.py --email text
python3 buscar_contactos.py --linkedin company
python3 buscar_contactos.py --con-email
python3 buscar_contactos.py --con-linkedin
```

The `email_verificacion` column shows each email's status (`ok_mx`, `sintaxis_ok_sin_mx`, `sintaxis_invalida`, `sin_correo_publicado`) and the `linkedin` column holds the verified corporate page when one exists. Per-repository detail: `VERIFICACION_EMAIL_LINKEDIN_2026-12-13.md`.
