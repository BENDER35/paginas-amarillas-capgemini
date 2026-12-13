# Capgemini enpresaren Orri Horikoak

**Capgemini Espainiako** **kontaktu-datuen eta erreferentzia-pertsonen** bilatzaile lokala: **2 egoitza nagusi** (Madril eta Paris), webgune ofizialean argitaratutako **19 bulego** (Sogeti barne), 6 zerbitzu zentral —kontaktua, enplegua, inbertitzaileak, etika eta Capgemini Engineering eta Invent markak—, Espainiako zuzendaritza eta **24 profil profesional publiko** (18 50. urteurrenaren orrian, 4 zuzendaritzakoak eta 2 komunikaziokoak) = **51 kontaktu**.

- 🇪🇸 Gaztelania: `README.md` · 🇬🇧 Ingelesa: `README.en.md` · 🇪🇺 Euskara: `README.eu.md` · 🇦🇸 Bable/Asturiera: `README.ast.md`
- 📖 Gida didaktikoa lau hizkuntzetan: `docs/GUIA_DIDACTICA_ES.md`, `docs/GUIA_DIDACTICA_EN.md`, `docs/GUIA_DIDACTICA_EU.md`, `docs/GUIA_DIDACTICA_AST.md`

## «Erreferentzia-pertsonei» buruzko ohar garrantzitsua

Capgemini enpresak **ez du argitaratzen** bere langileen telefono zuzenik ezta helbide elektroniko pertsonalik. Horregatik programa honek **ez du asmatzen** izenik, telefonorik ezta postarik: datu publikorik ez dagoenean, `personaReferencia` eremuak **+34 912 153 700** zentralera edo **formulario ofizialera** bidaltzen du. Agertzen diren izenak Capgemini enpresak bere webgunean argitaratutako kargu eta profilak dira (50. urteurrenaren orria, prentsa-oharrak eta Administrazio Kontseilua). Bartzelonako telefonoa **+34 930 038 500** da; Parisko egoitza globalarena, **+33 1 47 54 50 00**.

> Arancha Torres presidentearen kontaktua prentsa espezializatutik dator (2026ko iraila) eta **ez zegoen webgune ofizialean baieztatuta** kontsulta-egunean; gardentasun-oharrarekin sartu da eta erabili aurretik egiaztatu behar da.

Webgune ofizialak du lehentasuna: <https://www.capgemini.com/es-es/locations/> eta <https://www.capgemini.com/es-es/contactenos/>

2026-12-13an kontsultatutako iturriak: kokapenen orri ofiziala, kontaktuen orria, pribatutasun-oharra (Capgemini España, S.L., Calle Puerto de Somport 9, Edificio Oxxeo, 28050 Madrid, CIF B08377715), Laurent Perea zuzendari nagusi izendatzeko prentsa-oharra (2026-01-13), 50. urteurrenaren orria, prentsa-oharren orria eta Administrazio Kontseilu globalaren orria.

## Bertsioak

| Plataforma | Hizkuntza | Nola konpilatu |
|---|---|---|
| 🐧 Linux | Java (JDK 17+, mendekotasunik gabe) | `bash java/build-linux.sh` |
| 🪟 Windows | .NET 8 (`dotnet publish`) | `dotnet\publish\PaginasAmarillasCapgemini.exe` — ikus `dotnet/README-WINDOWS.md` eta `dotnet/build-windows.bat` |

Bi bertsioek `datos/datos.json` partekatzen dute, azentuak eta maiuskulak bereizten ez dituzte eta larrialdiko kopia txertatua dute fitxategia aurkitzen ez badute.

## Erabilera azkarra

**Linux (Java):**

```bash
bash java/build-linux.sh
./java/paginas-amarillas-capgemini --buscar madrid
./java/paginas-amarillas-capgemini --oficinas
./java/paginas-amarillas-capgemini --personas
./java/paginas-amarillas-capgemini                        # modu interaktiboa
./java/paginas-amarillas-capgemini --probar               # autoprob
```

**Windows (.NET):**

```bat
dotnet\build-windows.bat
dotnet\publish\PaginasAmarillasCapgemini.exe --buscar barcelona
dotnet\publish\PaginasAmarillasCapgemini.exe --listar --json
```

Komandoak: `--listar`, `--buscar <testua>`, `--area <testua>`, `--cargo <testua>`, `--grupo <testua>` (`--ciudad` eta `--provincia` berdinak dira), `--oficinas`, `--personas`, `--id <id>`, `--probar`, `--help`, eta `--json` JSON irteerarako. Argudiorik gabe modu interaktiboan sartzen da (`buscar sevilla`, `oficinas`, `salir`…).

Adibideak: `--buscar madrid` · `--buscar asturias` (azenturik gabe ere bai) · `--area Oficinas` (19) · `--grupo Barcelona` (3) · `--buscar prensa` · `--buscar perea`.

## Probak

```bash
bash scripts/probar.sh        # Java + .NET: autoprob, modu interaktiboa, JSON baliozkoa
```

Autoprobek (`--probar`, 16 egiaztapen bertsio bakoitzean) Madril/Bartzelona/Asturias azenturik gabe, Laurent Perea CEOa, prentsa-eleduna azenturik gabe, Capgemini Invent, Sogeti, Parisko egoitza, 19 bulegoen iragazkia, ≥20 pertsona, Oficinas eremua, Madril taldea, testu ezezagunarekin zero emaitza eta +34 912 153 700 telefono zentrala egiaztatzen dute. Xehetasunak `RESULTADO_PRUEBAS.md` fitxategian.

## Egitura

```
datos/datos.json          51 kontaktuak (editagarria; ikus gida)
java/                     Linux bertsioa (Java): PaginasAmarillasCapgemini.java + DatosEmergencia.java
dotnet/                   Windows bertsioa (.NET 8): Program.cs + DatosEmergencia.cs
docs/                     Gida didaktikoa ES / EN / EU / AST
scripts/                  probar.sh · mirror_sync.sh · crear-release-zip.sh
tools/generar_datos_emergencia.py   datuak.json-etik kopia txertatua sortzen du
```

## GitHub ↔ GitLab ispilua

GitHub-eko biltegi nagusia (`BENDER35/paginas-amarillas-capgemini`) eta GitLab-eko ispilu automatiko bidirectional (`BENDER_5000/paginas-amarillas-capgemini`): `Mirror GitHub -> GitLab` workflowa + `.gitlab-ci.yml` fitxategiko `mirror-a-github` lana + 15 minuturo programatutako ordezko lana + `scripts/mirror_sync.sh` eskuzko erreskatea. Ikus `VERIFICACION_MIRROR.md`.

## Argitalpena

```bash
bash scripts/crear-release-zip.sh v1.0.0 dist   # ZIP-a Java (.jar) + Windows (.exe win-x64)
```

MIT lizentzia — ikus `LICENSE`.
