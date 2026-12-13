#!/usr/bin/env bash
# Crea el ZIP de release: fuentes + datos + docs + Java compilado (.jar)
# + ejecutable Windows (.NET, win-x64).
# Uso:  bash scripts/crear-release-zip.sh [version] [carpeta-destino]
#   version por defecto: v1.0.0
#   destino por defecto: ./dist/
set -eu
cd "$(dirname "$0")/.."
VERSION="${1:-v1.0.0}"
DEST="${2:-dist}"
NOMBRE="paginas-amarillas-capgemini-$VERSION"
STAGE="$(mktemp -d)"
echo "Preparando $NOMBRE en $STAGE ..."
mkdir -p "$STAGE/$NOMBRE"

# Fuentes y documentación (sin .git ni artefactos)
git archive HEAD | tar -x -C "$STAGE/$NOMBRE" 2>/dev/null || {
  # Respaldo si no hay git disponible: copiar el árbol de trabajo
  tar --exclude=.git --exclude='*/bin' --exclude='*/obj' --exclude='java/build' \
      --exclude='dotnet/publish' --exclude=dist -cf - . | tar -x -C "$STAGE/$NOMBRE"
}

# Java (Linux): compilar un .jar ejecutable
mkdir -p "$STAGE/$NOMBRE/java/build"
javac -encoding UTF-8 -d "$STAGE/$NOMBRE/java/build" \
  "$STAGE/$NOMBRE/java/PaginasAmarillasCapgemini.java" "$STAGE/$NOMBRE/java/DatosEmergencia.java"
printf 'Main-Class: PaginasAmarillasCapgemini\n' > "$STAGE/$NOMBRE/java/build/MANIFEST.MF"
( cd "$STAGE/$NOMBRE/java/build" && jar cfm ../paginas-amarillas-capgemini.jar MANIFEST.MF *.class )
cat > "$STAGE/$NOMBRE/java/paginas-amarillas-capgemini" <<'EOF'
#!/usr/bin/env bash
DIR="$(cd "$(dirname "$0")" && pwd)"
export PAGINAS_CAPGEMINI_JSON="${PAGINAS_CAPGEMINI_JSON:-$DIR/../datos/datos.json}"
[ -f "$PAGINAS_CAPGEMINI_JSON" ] || unset PAGINAS_CAPGEMINI_JSON
if [ -f "$DIR/paginas-amarillas-capgemini.jar" ]; then
  exec java -jar "$DIR/paginas-amarillas-capgemini.jar" "$@"
else
  exec java -cp "$DIR/build" PaginasAmarillasCapgemini "$@"
fi
EOF
chmod +x "$STAGE/$NOMBRE/java/paginas-amarillas-capgemini"

# .NET (Windows): publicar win-x64. Se publica framework-dependent para que el
# ZIP sea pequeño; en destino se necesita el runtime de .NET 8 o superior
# (con RollForward también funcionan runtimes posteriores). Para un .exe
# autocontenido que no necesite instalar nada, usa dotnet/build-windows.bat
# y cambia --self-contained false por true.
if command -v dotnet >/dev/null 2>&1; then
  dotnet publish "$STAGE/$NOMBRE/dotnet/PaginasAmarillasCapgemini/PaginasAmarillasCapgemini.csproj" \
    -c Release -r win-x64 --self-contained false \
    -o "$STAGE/$NOMBRE/dotnet/publish" --nologo -v q
  echo "Windows: ejecutable en dotnet/publish/PaginasAmarillasCapgemini.exe"
else
  echo "AVISO: dotnet no encontrado; el ZIP no incluye el ejecutable de Windows (compila con dotnet/build-windows.bat)."
fi

# Limpieza: la publicación .NET deja bin/ y obj/ en el proyecto (artefactos
# intermedios); no se incluyen en el ZIP, solo el resultado en dotnet/publish.
find "$STAGE/$NOMBRE/dotnet" -type d \( -name bin -o -name obj \) -prune -exec rm -rf {} + 2>/dev/null || true

mkdir -p "$DEST"
( cd "$STAGE" && zip -qr "$OLDPWD/$DEST/$NOMBRE.zip" "$NOMBRE" )
( cd "$DEST" && sha256sum "$NOMBRE.zip" > "$NOMBRE.zip.sha256" )
echo "ZIP creado: $DEST/$NOMBRE.zip"
echo "SHA-256:    $DEST/$NOMBRE.zip.sha256"
unzip -l "$DEST/$NOMBRE.zip" | tail -5
rm -rf "$STAGE"
