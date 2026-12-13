# Páxines Amarilles de la empresa Capgemini

Buscador llocal de **datos de contautu y persones de referencia** de **Capgemini n'España**: **2 sedes centrales** (Madrid y París), **19 oficines** publicaes na web oficial (Sogeti incluyida), 6 servicios centrales —contautu, emplegu, inversores, ética y les marques Capgemini Engineering ya Invent—, la direición n'España y **24 perfiles profesionales públicos** (18 de la páxina del 50 aniversariu, 4 de direición y 2 de comunicación) = **51 contautos**.

- 🇪🇸 Castellanu: `README.md` · 🇬🇧 Inglés: `README.en.md` · 🇪🇺 Vascu: `README.eu.md` · 🇦🇸 Bable/Asturianu: `README.ast.md`
- 📖 Guía didáctica nos cuatro idiomes: `docs/GUIA_DIDACTICA_ES.md`, `docs/GUIA_DIDACTICA_EN.md`, `docs/GUIA_DIDACTICA_EU.md`, `docs/GUIA_DIDACTICA_AST.md`

## Avisu importante sobre «persones de referencia»

Capgemini **nun publica** teléfonos directos nin correos personales de la so plantía. Por eso esti programa **nun inventa** nomes, teléfonos nin correos: cuando nun hai datu públicu, el campu `personaReferencia` remite a la **centralita +34 912 153 700** o al **formulariu oficial**. Los nomes qu'apaecen son cargos y perfiles publicaos por Capgemini na so web (páxina del 50 aniversariu, notes de prensa y Conseyu d'Alministración). El teléfonu de Barcelona ye **+34 930 038 500**; el de la sede global de París, **+33 1 47 54 50 00**.

> El contautu de presidencia d'Arancha Torres vien de prensa especializada (setiembre de 2026) y **nun taba confirmáu na web oficial** na fecha de consulta; inclúyese con avisu de tresparencia y tien de verificase enantes d'usalu.

La web oficial siempre prevalez: <https://www.capgemini.com/es-es/locations/> y <https://www.capgemini.com/es-es/contactenos/>

Fontes consultaes el 13-12-2026: páxina oficial d'ubicaciones, páxina de contautu, avisu de privacidá (Capgemini España, S.L., Calle Puerto de Somport 9, Edificio Oxxeo, 28050 Madrid, CIF B08377715), nota de prensa del nomamientu de Laurent Perea como Conseyeru Delegáu (13-01-2026), páxina del 50 aniversariu, páxina de notes de prensa y Conseyu d'Alministración global.

## Versiones

| Plataforma | Llinguaxe | Cómo compilar |
|---|---|---|
| 🐧 Linux | Java (JDK 17+, ensin dependencies) | `bash java/build-linux.sh` |
| 🪟 Windows | .NET 8 (`dotnet publish`) | `dotnet\publish\PaginasAmarillasCapgemini.exe` — ver `dotnet/README-WINDOWS.md` y `dotnet/build-windows.bat` |

Dambes versiones comparten `datos/datos.json`, busquen ensin distinguir acentos nin mayúscules y traen una copia incrustada d'emerxencia si nun alcuentren el ficheru.

## Usu rápidu

**Linux (Java):**

```bash
bash java/build-linux.sh
./java/paginas-amarillas-capgemini --buscar madrid
./java/paginas-amarillas-capgemini --oficinas
./java/paginas-amarillas-capgemini --personas
./java/paginas-amarillas-capgemini                        # mou interactivu
./java/paginas-amarillas-capgemini --probar               # autoprueba
```

**Windows (.NET):**

```bat
dotnet\build-windows.bat
dotnet\publish\PaginasAmarillasCapgemini.exe --buscar barcelona
dotnet\publish\PaginasAmarillasCapgemini.exe --listar --json
```

Comandos: `--listar`, `--buscar <testu>`, `--area <testu>`, `--cargo <testu>`, `--grupo <testu>` (`--ciudad` y `--provincia` son equivalentes), `--oficinas`, `--personas`, `--id <id>`, `--probar`, `--help`, y `--json` pa salida JSON. Sin argumentos entra en mou interactivu (`buscar sevilla`, `oficinas`, `salir`…).

Exemplos: `--buscar madrid` · `--buscar asturias` (ensin acentu vale) · `--area Oficinas` (19) · `--grupo Barcelona` (3) · `--buscar prensa` · `--buscar perea`.

## Pruebes

```bash
bash scripts/probar.sh        # Java + .NET: autoprueba, interactivu, JSON válidu
```

Les autopruebes (`--probar`, 16 comprobaciones en cada versión) verificen Madrid/Barcelona/Asturies ensin acentu, el CEO Laurent Perea, la portavoz de prensa ensin acentu, Capgemini Invent, Sogeti, la sede de París, el filtru de 19 oficines, ≥20 persones, l'área Oficinas, el grupu Madrid, cero resultaos ante testu inexistente y el teléfonu central +34 912 153 700. Detalle en `RESULTADO_PRUEBAS.md`.

## Estructura

```
datos/datos.json          Los 51 contautos (editable; ver la guía)
java/                     Versión Linux (Java): PaginasAmarillasCapgemini.java + DatosEmergencia.java
dotnet/                   Versión Windows (.NET 8): Program.cs + DatosEmergencia.cs
docs/                     Guía didáctica ES / EN / EU / AST
scripts/                  probar.sh · mirror_sync.sh · crear-release-zip.sh
tools/generar_datos_emergencia.py   Regenera la copia incrustada dende datos.json
```

## Espeyu GitHub ↔ GitLab

Repositoriu principal en GitHub (`BENDER35/paginas-amarillas-capgemini`) con espeyu automáticu bidireccional en GitLab (`BENDER_5000/paginas-amarillas-capgemini`): workflow `Mirror GitHub -> GitLab` + job `mirror-a-github` de `.gitlab-ci.yml` + job programáu de reserva cada 15 min + `scripts/mirror_sync.sh` como rescate manual. Ver `VERIFICACION_MIRROR.md`.

## Release

```bash
bash scripts/crear-release-zip.sh v1.0.0 dist   # ZIP con Java (.jar) + Windows (.exe win-x64)
```

Llicencia MIT — ver `LICENSE`.

---

## Avisu llegal

- **Carácter non oficial:** Esti proyeutu ye una iniciativa ciudadana ya informativa, ensin vinculación cola alministración, organismu o empresa de la que se recueyen los datos. Nun ye un canal oficial d'atención nin de tramitación.
- **Veracidá y actualización:** Los datos vienen de fontes públiques y oficiales cuando asina s'indica, pero pueden contener fallos o quedar desactualizaos ensin preavisu. Verifica siempre la información na fonte oficial enantes de cualquier usu oficial o relevante.
- **Datos personales:** Solo s'inclúin datos de contautu públicos (cargos, teléfonos de centralina/servicios y webs institucionales). Si yes una persona afeutada y quies solicitar la correición, actualización o eliminación de los tos datos, abre un *issue* nesti repositoriu o contauta cola persona titular del proyeutu. El tratamientu realízase conforme al Reglamentu (UE) 2016/679 (RGPD) y la Llei Orgánica 3/2018 (LOPDGDD).
- **Propiedá intelectual y reutilización:** El códigu distribúise baxo la llicencia indicada en `LICENSE`, si esiste. Los datos y conteníos de terceros pertenecen a los sos correspondientes titulares y tienen que reutilizase respetando les condiciones publicaes por cada fonte (por exemplu, términos d'*open data* o llicencia ODbL cuando proceda).
- **Responsabilidá:** La persona autora nun responde del usu que se faiga de la información nin de los daños derivaos de decisiones tomaes basándose nella, nin de los conteníos de los sitios enllazaos. L'usu d'esti proyeutu implica aceptar esti avisu.
- **Emerxencies y unviu de currículums:** Nun uses los teléfonos, correos electrónicos nin direiciones d'esti direutoriu pa casos d'emerxencia nin pa unviar el tos currículum al departamentu de recursos humanos de nengún organismu nin empresa. Nuna emerxencia llama al 112 o contauta direutamente col serviciu oficial correspondiente, y pa unviar el tos currículum usa namái los canales oficiales d'emplegu de cada organismu o empresa. Esti proyeutu ye namái un direutoriu informativu y nun ye un canal oficial d'atención, tramitación nin selección de personal.

<!-- email-linkedin-v1.1.0 -->
## Busca por corréu electrónicu y LinkedIn (v1.1.0, 2026-12-13)

Toles les bases de datos d'esta serie acepten busca por corréu electrónicu y por cuenta de LinkedIn. Ferramienta común ensin dependencies:

```bash
python3 buscar_contactos.py --email testu
python3 buscar_contactos.py --linkedin empresa
python3 buscar_contactos.py --con-email
python3 buscar_contactos.py --con-linkedin
```

La columna `email_verificacion` amuesa l'estáu de cada corréu (`ok_mx`, `sintaxis_ok_sin_mx`, `sintaxis_invalida`, `sin_correo_publicado`) y la columna `linkedin` contién la páxina corporativa verificada cuando esiste. Detalle por repositoriu: `VERIFICACION_EMAIL_LINKEDIN_2026-12-13.md`.
