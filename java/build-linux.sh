#!/usr/bin/env bash
# Compila la versión Java (Linux) y deja un ejecutable listo para usar.
# Requisitos: JDK 17 o superior (javac/java/jar). Sin dependencias externas.
set -eu
cd "$(dirname "$0")"
mkdir -p build
javac -encoding UTF-8 -d build PaginasAmarillasCapgemini.java DatosEmergencia.java

# JAR ejecutable (cómodo para el ZIP de release)
printf 'Main-Class: PaginasAmarillasCapgemini\n' > build/MANIFEST.MF
( cd build && jar cfm ../paginas-amarillas-capgemini.jar MANIFEST.MF *.class )

# Lanzador: busca datos/datos.json en el proyecto y, si no lo encuentra,
# el programa usa los datos incrustados de emergencia.
cat > paginas-amarillas-capgemini <<'EOF'
#!/usr/bin/env bash
DIR="$(cd "$(dirname "$0")" && pwd)"
export PAGINAS_CAPGEMINI_JSON="${PAGINAS_CAPGEMINI_JSON:-$DIR/../datos/datos.json}"
# Si el JSON externo no existe, el programa usará los datos incrustados.
[ -f "$PAGINAS_CAPGEMINI_JSON" ] || unset PAGINAS_CAPGEMINI_JSON
if [ -f "$DIR/paginas-amarillas-capgemini.jar" ]; then
  exec java -jar "$DIR/paginas-amarillas-capgemini.jar" "$@"
else
  exec java -cp "$DIR/build" PaginasAmarillasCapgemini "$@"
fi
EOF
chmod +x paginas-amarillas-capgemini
echo "Compilado. Prueba:  ./paginas-amarillas-capgemini --buscar madrid"
