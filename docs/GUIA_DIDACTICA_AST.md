# Guía didáctica — Páxines Amarilles de la empresa Capgemini

## 1. ¿Qué vas aprender?

- Buscar contautos y persones de referencia de Capgemini n'España por llocalidá, área, cargu o pallabra clave, ensin esmolecete polos acentos.
- Entender qué datos son **públicos** (direiciones, teléfonos centrales +34 912 153 700 y +34 930 038 500, cargos publicaos) y cuáles **nun s'inventen** (teléfonos directos y correos personales), porque Capgemini nun los publica.
- Compilar y executar el mesmu programa en dos teunoloxíes: **Java en Linux** y **.NET en Windows**.
- Editar `datos/datos.json` p'amiestar una persona de referencia **pública y verificada**, y dexar la copia incrustada al día.
- Executar les autopruebes (`--probar` y `scripts/probar.sh`) y entender los resultaos.

## 2. Conceutos previos (en 1 minutu)

- **Directoriu / páxines amarilles**: llista de contautos con nome, tipu, cargu, direición, web y notes.
- **JSON** (`datos/datos.json`): testu estructuráu que'l programa llee. Cada contautu ye un oxetu `{ "id": ..., "nombre": ..., "personaReferencia": ..., ... }`.
- **Persona de referencia**: en Capgemini suel ser un cargu directivu o un perfil profesional públicu (CEO, direición d'una marca, comunicación, responsable d'una oficina). Como la empresa nun publica teléfonos nin correos personales, el programa amuesa'l cargu y la centralita. Nunca escribas datos privados nin inventaos.
- **Autoprueba (`--probar`)**: 16 comprobaciones automátiques (búsquedes con y ensin acentu, filtros, teléfonu central…). Si dalguna falla, el programa sal con códigu ≠ 0.

## 3. Pasu a pasu — Linux (Java)

```bash
cd paginas-amarillas-capgemini-v1.0.0
bash java/build-linux.sh                                        # compila (categoría Java)
./java/paginas-amarillas-capgemini --buscar madrid              # sede y oficina de Madrid
./java/paginas-amarillas-capgemini --buscar asturias            # ensin acentu: ¡funciona!
./java/paginas-amarillas-capgemini --oficinas                   # 19 oficines
./java/paginas-amarillas-capgemini --personas                   # 24 persones de referencia
./java/paginas-amarillas-capgemini --grupo barcelona           # 3 contautos
./java/paginas-amarillas-capgemini --probar                     # autoprueba
./java/paginas-amarillas-capgemini                              # mou interactivu
```

En mou interactivu escribe `buscar sevilla`, `oficinas`, `personas`, `area Oficinas` o `salir`. Amiesta `--json` pa obtener la respuesta en JSON (útil pa conectar con otros programes).

## 4. Pasu a pasu — Windows (.NET 8)

```bat
cd paginas-amarillas-capgemini-v1.0.0\dotnet
build-windows.bat
publish\PaginasAmarillasCapgemini.exe --buscar barcelona
publish\PaginasAmarillasCapgemini.exe --listar --json
publish\PaginasAmarillasCapgemini.exe --probar
```

Requisitos: SDK de .NET 8 o superior pa compilar y runtime de .NET 8 o superior pa executar. El proyectu usa `RollForward=LatestMajor`, asina que tamién funciona con runtimes posteriores (p. ex. .NET 10). Pa un `.exe` autoconteníu, camuda `--self-contained false` por `true` en `build-windows.bat`.

## 5. Amestar o correxir una persona de referencia

1. Abre `datos/datos.json` y alcuentra'l contautu pol so `id` (p. ex. `oficina-sevilla` o `direccion-laurent-perea`).
2. Camuda **solo** datos públicos y verificaos na web oficial. En `personaReferencia` caltién, si nun hai nome públicu, la fórmula «Contautu al traviés de la centralita +34 912 153 700 o del formulariu oficial».
3. Valida'l JSON (un error de comes rompe'l ficheru): `python3 -m json.tool datos/datos.json > /dev/null`.
4. Regenera la copia incrustada: `python3 tools/generar_datos_emergencia.py`.
5. Vuelve probar: `bash scripts/probar.sh`.

> Tresparencia: el contautu de presidencia d'Arancha Torres vien de prensa especializada (setiembre de 2026) y nun taba confirmáu na web oficial el 13-12-2026. Si lu uses, verifícalu enantes y actualiza la ficha cuando Capgemini lo publique.

## 6. Exercicios propuestos

1. Busca la to provincia con `--grupo <la-to-provincia>` (ensin acentu si lu tien). ¿Cuántos contautos hai?
2. Busca con `--buscar prensa` y con `--buscar direccion`: compara los perfiles de comunicación colos de direición.
3. Compara `--area Oficinas` (19) con `--buscar oficina` (tamién 19). ¿Qué diferencia hai ente filtrar por campu y buscar en tol testu?
4. Esporta `--listar --json` a un ficheru y ábrelu con un editor de JSON. Alcuentra un `personaReferencia`.
5. (Avanzao) Sigue una busca nel códigu: `buscar(...)` normaliza acentos (NFD) y esixe que tolos tokens apaezan nel testu del contautu.

## 7. Resolución de problemes

| Síntoma | Causa probable | Solución |
|---|---|---|
| «Ensin resultaos» | Pallabra non presente en nengún campu | Prueba cola llocalidá o con `--listar` |
| Nun alcuentra el `datos.json` | Executes dende otra carpeta | Usa la variable `PAGINAS_CAPGEMINI_JSON=ruta/datos.json` (el programa usará la copia incrustada) |
| Error `javac` | JDK demasiáu antiguu | Instala JDK 17+ (`java -version`) |
| Error `dotnet` | Sin SDK de .NET 8 | Instálalu dende <https://dotnet.microsoft.com/download/dotnet/8.0> |
| JSON inválidu tres editar | Coma o comilla de más | `python3 -m json.tool datos/datos.json` señala la llinia |
| El cargu camudó | La empresa actualizó la so web | Corrixe `datos/datos.json`, regenera y prueba |

## 8. Resume de comandos

`--listar` · `--buscar <testu>` · `--area <testu>` · `--cargo <testu>` · `--grupo <testu>` (`--ciudad`/`--provincia`) · `--oficinas` · `--personas` · `--id <id>` · `--probar` · `--help` · `--version` · `--json`
