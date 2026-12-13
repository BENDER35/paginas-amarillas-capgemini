#!/usr/bin/env bash
# Prueba de funcionamiento de ambas versiones (Java/Linux y .NET/Windows-en-Linux).
# Uso:  bash scripts/probar.sh
set -u
cd "$(dirname "$0")/.." || exit 1
FALLOS=0
TMP="$(mktemp -d)"
trap 'rm -rf "$TMP"' EXIT

echo "=== 1) Compilar y probar la versión Java (Linux) ==="
mkdir -p java/build
if javac -encoding UTF-8 -d java/build java/PaginasAmarillasCapgemini.java java/DatosEmergencia.java; then
  java -cp java/build PaginasAmarillasCapgemini --probar || FALLOS=1
  java -cp java/build PaginasAmarillasCapgemini --buscar madrid >/dev/null || FALLOS=1
  java -cp java/build PaginasAmarillasCapgemini --buscar "zz-no-existe-9999" | grep -qi "sin resultados" || FALLOS=1
  echo "--- interactivo (buscar barcelona / oficinas / salir) ---"
  printf 'buscar barcelona\noficinas\nsalir\n' | java -cp java/build PaginasAmarillasCapgemini | head -25
  echo "--- JSON válido (Java) ---"
  java -cp java/build PaginasAmarillasCapgemini --listar --json > "$TMP/capgemini-java.json" || FALLOS=1
  python3 -c "import json,sys;d=json.load(open(sys.argv[1]));assert len(d)>=45;assert all('id' in c for c in d);print('JSON Java OK:',len(d),'contactos')" "$TMP/capgemini-java.json" || FALLOS=1
  echo "--- datos incrustados de emergencia (Java, sin datos.json) ---"
  mkdir -p "$TMP/java-embedded"
  cp -r java/build "$TMP/java-embedded/"
  ( cd "$TMP/java-embedded" && PAGINAS_CAPGEMINI_JSON="$TMP/no-existe.json" \
      java -cp build PaginasAmarillasCapgemini --probar | tail -3 ) || FALLOS=1
else
  echo "FALLO: javac no compiló"; FALLOS=1
fi

echo
echo "=== 2) Compilar y probar la versión .NET (Windows) ==="
if command -v dotnet >/dev/null 2>&1; then
  if dotnet build dotnet/PaginasAmarillasCapgemini/PaginasAmarillasCapgemini.csproj --nologo -v q; then
    dotnet run --project dotnet/PaginasAmarillasCapgemini/PaginasAmarillasCapgemini.csproj --no-build -- --probar || FALLOS=1
    dotnet run --project dotnet/PaginasAmarillasCapgemini/PaginasAmarillasCapgemini.csproj --no-build -- --buscar madrid --json > "$TMP/capgemini-dotnet.json" || FALLOS=1
    python3 -c "import json,sys;d=json.load(open(sys.argv[1]));assert len(d)>=2;print('JSON .NET OK:',len(d),'contactos')" "$TMP/capgemini-dotnet.json" || FALLOS=1
    echo "--- datos incrustados de emergencia (.NET, sin datos.json) ---"
    SALIDA="dotnet/PaginasAmarillasCapgemini/bin/Debug/net8.0"
    mkdir -p "$TMP/dotnet-embedded"
    cp -r "$SALIDA"/* "$TMP/dotnet-embedded/"
    ( cd "$TMP/dotnet-embedded" && PAGINAS_CAPGEMINI_JSON="$TMP/no-existe.json" \
        dotnet PaginasAmarillasCapgemini.dll --probar | tail -3 ) || FALLOS=1
  else
    echo "FALLO: dotnet build no compiló"; FALLOS=1
  fi
else
  echo "AVISO: dotnet no está instalado; se omite la prueba .NET (en Windows se compila con build-windows.bat)"
fi

echo
if [ "$FALLOS" -eq 0 ]; then
  echo "RESULTADO GLOBAL: TODAS LAS PRUEBAS SUPERADAS"
else
  echo "RESULTADO GLOBAL: HAY FALLOS (revisa la salida anterior)"
fi
exit $FALLOS
