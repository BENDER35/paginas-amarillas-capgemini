# Gida didaktikoa — Capgemini enpresaren Orri Horikoak

## 1. Zer ikasiko duzu?

- Capgemini Espainiako kontaktuak eta erreferentzia-pertsonak bilatzen: kokapenaren, eremuaren, karguaren edo gako-hitzaren arabera, azentuekin kezkatu gabe.
- Zein datu diren **publikoak** (helbideak, +34 912 153 700 eta +34 930 038 500 telefono zentralak, argitaratutako karguak) eta zein **ez diren asmatu behar** (telefono zuzenak eta posta elektroniko pertsonalak), Capgemini enpresak ez dituelako argitaratzen.
- Programa bera bi teknologiatan konpilatu eta exekutatzen: **Java Linuxen** eta **.NET Windowsean**.
- `datos/datos.json` editatu erreferentzia-pertsona **publiko eta egiaztatua** gehitzeko, eta kopia txertatua birsortzeko.
- Autoprobak (`--probar` eta `scripts/probar.sh`) exekutatu eta emaitzak ulertzen.

## 2. Aurreko kontzeptuak (1 minuturen buruan)

- **Direktorioa / orri horikoak**: kontaktu-zerrenda, izen, mota, kargu, helbide, web eta oharrekin.
- **JSON** (`datos/datos.json`): programak irakurtzen duen testu egituratua. Kontaktu bakoitza objektu bat da: `{ "id": ..., "nombre": ..., "personaReferencia": ..., ... }`.
- **Erreferentzia-pertsona**: Capgeminin, normalean zuzendaritza-kargu bat edo profil profesional publikoa da (CEOa, marka baten zuzendaritza, komunikazioa, bulegoko arduraduna). Enpresak ez dituenez telefono edo posta pertsonalak argitaratzen, programak kargua eta zentrala erakusten ditu. Inoiz ez idatzi datu pribaturik edo asmatutakorik.
- **Autoprobak (`--probar`)**: 16 egiaztapen automatiko (bilaketak azentuekin eta gabe, iragazkiak, telefono zentrala…). Ren bat huts egiten badu, programak ≠ 0 kodea ematen du.

## 3. Urratsez urrats — Linux (Java)

```bash
cd paginas-amarillas-capgemini-v1.0.0
bash java/build-linux.sh                                        # konpilatu (Java kategoria)
./java/paginas-amarillas-capgemini --buscar madrid              # Madrilgo egoitza eta bulegoa
./java/paginas-amarillas-capgemini --buscar asturias            # azenturik gabe: funtzionatzen du!
./java/paginas-amarillas-capgemini --oficinas                   # 19 bulego
./java/paginas-amarillas-capgemini --personas                   # 24 erreferentzia-pertsona
./java/paginas-amarillas-capgemini --grupo barcelona           # 3 kontaktu
./java/paginas-amarillas-capgemini --probar                     # autoprob
./java/paginas-amarillas-capgemini                              # modu interaktiboa
```

Modu interaktiboan idatzi `buscar sevilla`, `oficinas`, `personas`, `area Oficinas` edo `salir`. Gehitu `--json` erantzuna JSON formatuan lortzeko (beste programekin konektatzeko erabilgarria).

## 4. Urratsez urrats — Windows (.NET 8)

```bat
cd paginas-amarillas-capgemini-v1.0.0\dotnet
build-windows.bat
publish\PaginasAmarillasCapgemini.exe --buscar barcelona
publish\PaginasAmarillasCapgemini.exe --listar --json
publish\PaginasAmarillasCapgemini.exe --probar
```

Baldintzak: .NET 8 SDK edo berriagoa konpilatzeko, eta .NET 8 runtime edo berriagoa exekutatzeko. Proiektuak `RollForward=LatestMajor` erabiltzen du, beraz runtim-e berriagoekin ere funtzionatzen du (adib. .NET 10). `.exe` autokontenitua lortzeko, aldatu `--self-contained false` → `true` `build-windows.bat` fitxategian.

## 5. Erreferentzia-pertsona bat gehitu edo zuzendu

1. Ireki `datos/datos.json` eta aurkitu kontaktua `id`-aren arabera (adib. `oficina-sevilla` edo `direccion-laurent-perea`).
2. Aldatu **bakarrik** webgune ofizialean egiaztatutako datu publikoak. `personaReferencia` eremuan, izen publikorik ez badago, mantendu «Kontaktua +34 912 153 700 zentralaren edo formulario ofizialaren bidez» formula.
3. Egiaztatu JSONa (koma batek fitxategia hausten du): `python3 -m json.tool datos/datos.json > /dev/null`.
4. Birsortu kopia txertatua: `python3 tools/generar_datos_emergencia.py`.
5. Probatu berriro: `bash scripts/probar.sh`.

> Gardentasuna: Arancha Torres presidentearen kontaktua prentsa espezializatutik dator (2026ko iraila) eta ez zegoen webgune ofizialean baieztatuta 2026-12-13an. Erabiltzen baduzu, egiaztatu lehenago eta eguneratu fitxa Capgemini-k argitaratzen duenean.

## 6. Proposatutako ariketak

1. Bilatu zure probintzia `--grupo <zure-probintzia>` erabiliz (azenturik gabe, badu). Zenbat kontaktu daude?
2. Bilatu `--buscar prensa` eta `--buscar direccion`: alderatu komunikazioko profilak zuzendaritzakoekin.
3. Alderatu `--area Oficinas` (19) eta `--buscar oficina` (baita 19 ere). Zein da aldea eremuaren arabera iragaztearen eta testu osoan bilatzearen artean?
4. Esportatu `--listar --json` fitxategi batera eta ireki JSON editore batekin. Aurkitu `personaReferencia` bat.
5. (Aurreratua) Jarraitu bilaketa bat kodean: `buscar(...)` funtzioak azentuak normalizatzen ditu (NFD) eta token guztiak kontaktuaren testuan agertzea eskatzen du.

## 7. Arazoak konpontzea

| Sintoma | Arrazoi posiblea | Konponbidea |
|---|---|---|
| «Emaitzarik ez» | Hitza ez dago eremu batean ere | Probatu kokapenarekin edo `--listar` |
| Ez du `datos.json` aurkitzen | Beste karpeta batetik exekutatzen duzu | Erabili `PAGINAS_CAPGEMINI_JSON=bidea/datos.json` (programak kopia txertatua erabiliko du) |
| `javac` errorea | JDK zaharra | Instalatu JDK 17+ (`java -version`) |
| `dotnet` errorea | .NET 8 SDKrik ez | Instalatu <https://dotnet.microsoft.com/download/dotnet/8.0> |
| JSON baliogabea editatu ondoren | Koma edo komatxo sobera | `python3 -m json.tool datos/datos.json`-ek lerroa adierazten du |
| Kargua aldatu da | Enpresak webgunea eguneratu du | Zuzendu `datos/datos.json`, birsortu eta probatu |

## 8. Komandoen laburpena

`--listar` · `--buscar <testua>` · `--area <testua>` · `--cargo <testua>` · `--grupo <testua>` (`--ciudad`/`--provincia`) · `--oficinas` · `--personas` · `--id <id>` · `--probar` · `--help` · `--version` · `--json`
