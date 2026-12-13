using System.Globalization;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace PaginasAmarillasCapgemini;

/// <summary>
/// Páginas Amarillas de la empresa Capgemini — versión Windows (.NET).
/// Busca datos de contacto y personas de referencia de Capgemini en España
/// (sede central, 19 oficinas publicadas, servicios centrales, dirección y
/// perfiles profesionales públicos) en datos/datos.json. Sin paquetes externos.
///
/// Capgemini no publica teléfonos directos ni correos personales de su
/// plantilla, por lo que este programa NO los inventa: remite a la centralita
/// (+34 912 153 700) o al formulario oficial. Prevalece siempre la web oficial.
///
/// Uso:
///   PaginasAmarillasCapgemini --help
///   PaginasAmarillasCapgemini --listar
///   PaginasAmarillasCapgemini --buscar madrid
///   PaginasAmarillasCapgemini --oficinas
///   PaginasAmarillasCapgemini --personas
///   PaginasAmarillasCapgemini --probar
///   PaginasAmarillasCapgemini                  (modo interactivo)
///
/// La ruta de los datos se puede forzar con PAGINAS_CAPGEMINI_JSON.
/// Si no se encuentra el archivo se usan los datos de emergencia
/// incrustados en DatosEmergencia.cs.
/// </summary>
internal static class Program
{
    private const string NombrePrograma = "Páginas Amarillas de la empresa Capgemini";
    private const string Version = "1.0.0";

    private sealed class Contacto
    {
        public string Id { get; set; } = "";
        public string Nombre { get; set; } = "";
        public string Tipo { get; set; } = "";
        public string Cargo { get; set; } = "";
        public string PersonaReferencia { get; set; } = "";
        public string Area { get; set; } = "";
        public string Grupo { get; set; } = "";
        public string Telefono { get; set; } = "";
        public string Email { get; set; } = "";
        public string Direccion { get; set; } = "";
        public string Web { get; set; } = "";
        public string Horario { get; set; } = "";
        public string Notas { get; set; } = "";
        public string PalabrasClave { get; set; } = "";

        public string TextoBuscable() => Normalizar(string.Join(" ",
            Id, Nombre, Tipo, Cargo, PersonaReferencia, Area, Grupo, Telefono, Email, Direccion, Web, Notas, PalabrasClave));
    }

    private sealed class ArchivoDatos
    {
        public List<Contacto>? Contactos { get; set; }
    }

    private static readonly List<Contacto> Contactos = new();
    private static string _origenDatos = "(sin cargar)";

    private static int Main(string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8;
        CargarDatos();

        bool json = args.Contains("--json");
        var pos = args.Where(a => a != "--json").ToList();
        if (pos.Count == 0)
        {
            return json ? ImprimirJson(Contactos) : Interactivo();
        }

        string cmd = pos[0].ToLowerInvariant();
        string resto = pos.Count > 1 ? string.Join(" ", pos.Skip(1)) : "";

        return cmd switch
        {
            "--help" or "-h" or "help" or "ayuda" => Ayuda(),
            "--version" or "-v" or "version" => VersionCmd(),
            "--listar" or "listar" or "lista" or "todos" => Listar(json),
            "--buscar" or "buscar" or "-b" => BuscarYMostrar(resto, json, "todos"),
            "--area" or "area" or "área" => BuscarYMostrar(resto, json, "area"),
            "--cargo" or "cargo" => BuscarYMostrar(resto, json, "cargo"),
            "--grupo" or "grupo" or "--ciudad" or "ciudad" or "--provincia" or "provincia" =>
                BuscarYMostrar(resto, json, "grupo"),
            "--personas" or "personas" or "--contactos" or "contactos" => MostrarTipo("persona", json),
            "--oficinas" or "oficinas" or "--sedes" or "sedes" => MostrarTipo("oficina", json),
            "--id" => Listar(PorId(resto.Trim()), json),
            "--probar" or "probar" or "--test" => Probar() ? 0 : 1,
            _ => BuscarYMostrar(string.Join(" ", pos), json, "todos"),
        };
    }

    // ------------------------------------------------------------------ carga

    private static void CargarDatos()
    {
        string? ruta = BuscarArchivoDatos();
        try
        {
            string contenido;
            if (ruta is not null)
            {
                contenido = File.ReadAllText(ruta, Encoding.UTF8);
                _origenDatos = Path.GetFullPath(ruta);
            }
            else
            {
                contenido = DatosEmergencia.Json;
                _origenDatos = "datos incrustados de emergencia (DatosEmergencia.cs)";
            }
            var opciones = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            var archivo = JsonSerializer.Deserialize<ArchivoDatos>(contenido, opciones);
            if (archivo?.Contactos is not null) Contactos.AddRange(archivo.Contactos);
            Contactos.Sort((a, b) => string.Compare(Normalizar(a.Nombre), Normalizar(b.Nombre), StringComparison.Ordinal));
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Aviso: no se pudieron leer los datos externos ({ex.Message}); se usan los incrustados.");
            try
            {
                var opciones = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                var archivo = JsonSerializer.Deserialize<ArchivoDatos>(DatosEmergencia.Json, opciones);
                if (archivo?.Contactos is not null) Contactos.AddRange(archivo.Contactos);
                _origenDatos = "datos incrustados de emergencia";
            }
            catch (Exception ex2)
            {
                Console.Error.WriteLine($"ERROR: tampoco funcionan los datos incrustados: {ex2.Message}");
            }
        }
    }

    private static string? BuscarArchivoDatos()
    {
        var candidatos = new List<string>();
        string? env = Environment.GetEnvironmentVariable("PAGINAS_CAPGEMINI_JSON");
        if (!string.IsNullOrWhiteSpace(env)) candidatos.Add(env);

        void Agregar(string baseDir)
        {
            candidatos.Add(Path.Combine(baseDir, "datos", "datos.json"));
            candidatos.Add(Path.Combine(baseDir, "datos.json"));
        }

        Agregar(Directory.GetCurrentDirectory());
        var dir = new DirectoryInfo(Directory.GetCurrentDirectory());
        for (int i = 0; i < 4 && dir is not null; i++)
        {
            Agregar(dir.FullName);
            dir = dir.Parent;
        }
        string exeDir = AppContext.BaseDirectory;
        for (int i = 0; i < 4 && !string.IsNullOrEmpty(exeDir); i++)
        {
            Agregar(exeDir);
            exeDir = Path.GetDirectoryName(exeDir.TrimEnd(Path.DirectorySeparatorChar,
                Path.AltDirectorySeparatorChar)) ?? "";
        }

        var vistos = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (string c in candidatos)
        {
            try
            {
                string abs = Path.GetFullPath(c);
                if (vistos.Add(abs) && File.Exists(abs)) return abs;
            }
            catch { /* ruta inválida: se ignora */ }
        }
        return null;
    }

    // ------------------------------------------------------------------ búsqueda

    private static string Normalizar(string? s)
    {
        if (string.IsNullOrEmpty(s)) return "";
        string nfd = s.Normalize(NormalizationForm.FormD);
        return Regex.Replace(nfd, @"\p{Mn}+", "").ToLowerInvariant().Trim();
    }

    private static List<Contacto> Buscar(string consulta, string campo = "todos")
    {
        string q = Normalizar(consulta);
        var resultado = new List<Contacto>();
        if (q.Length == 0) return resultado;
        string[] tokens = q.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        foreach (var c in Contactos)
        {
            string texto = campo switch
            {
                "area" => Normalizar(c.Area),
                "cargo" => Normalizar($"{c.Cargo} {c.Area} {c.Tipo}"),
                "grupo" => Normalizar(c.Grupo),
                "tipo" => Normalizar(c.Tipo),
                _ => c.TextoBuscable(),
            };
            if (tokens.All(t => texto.Contains(t))) resultado.Add(c);
        }
        return resultado;
    }

    private static List<Contacto> PorTipo(string fragmento)
    {
        string f = Normalizar(fragmento);
        return Contactos.Where(c => Normalizar(c.Tipo).Contains(f)).ToList();
    }

    private static List<Contacto> PorId(string id) =>
        Contactos.Where(c => string.Equals(c.Id, id, StringComparison.OrdinalIgnoreCase)).ToList();

    private static int BuscarYMostrar(string consulta, bool json, string campo)
    {
        if (string.IsNullOrWhiteSpace(consulta))
        {
            Console.Error.WriteLine("Escribe qué quieres buscar. Ejemplo: --buscar madrid");
            return 2;
        }
        var r = Buscar(consulta, campo);
        if (json) ImprimirJson(r);
        else
        {
            Console.WriteLine($"Búsqueda ({campo}): «{consulta}» — {r.Count} resultado(s)");
            ImprimirLista(r);
        }
        return 0;
    }

    private static int MostrarTipo(string fragmento, bool json)
    {
        var r = PorTipo(fragmento);
        if (json) ImprimirJson(r);
        else
        {
            Console.WriteLine($"Filtro por tipo «{fragmento}» — {r.Count} resultado(s)");
            ImprimirLista(r);
        }
        return 0;
    }

    // ------------------------------------------------------------------ salida

    private static int Listar(bool json) => Listar(Contactos, json);

    private static int Listar(List<Contacto> lista, bool json)
    {
        if (json) ImprimirJson(lista);
        else ImprimirLista(lista);
        return 0;
    }

    private static int VersionCmd()
    {
        Console.WriteLine($"{NombrePrograma} v{Version}");
        return 0;
    }

    private static void ImprimirLista(List<Contacto> lista)
    {
        if (lista.Count == 0)
        {
            Console.WriteLine("Sin resultados. Pruebe con --listar o con otra palabra (sin acentos también vale).");
            return;
        }
        for (int i = 0; i < lista.Count; i++)
        {
            var c = lista[i];
            Console.WriteLine("--------------------------------------------------");
            Console.WriteLine($"{i + 1}. {c.Nombre} [{(string.IsNullOrEmpty(c.Tipo) ? "Contacto" : c.Tipo)}]");
            if (!string.IsNullOrWhiteSpace(c.Cargo))
                Console.WriteLine($"   Cargo/área: {c.Cargo}" + (!string.IsNullOrWhiteSpace(c.Area) ? $" — {c.Area}" : ""));
            if (!string.IsNullOrWhiteSpace(c.PersonaReferencia))
                Console.WriteLine($"   Persona de referencia: {c.PersonaReferencia}");
            if (!string.IsNullOrWhiteSpace(c.Grupo)) Console.WriteLine($"   Localidad/provincia: {c.Grupo}");
            if (!string.IsNullOrWhiteSpace(c.Telefono)) Console.WriteLine($"   Teléfono: {c.Telefono}");
            if (!string.IsNullOrWhiteSpace(c.Email)) Console.WriteLine($"   Correo: {c.Email}");
            if (!string.IsNullOrWhiteSpace(c.Direccion)) Console.WriteLine($"   Dirección: {c.Direccion}");
            if (!string.IsNullOrWhiteSpace(c.Web)) Console.WriteLine($"   Web: {c.Web}");
            if (!string.IsNullOrWhiteSpace(c.Horario)) Console.WriteLine($"   Horario: {c.Horario}");
            if (!string.IsNullOrWhiteSpace(c.Notas)) Console.WriteLine($"   Notas: {c.Notas}");
        }
        Console.WriteLine("--------------------------------------------------");
        Console.WriteLine($"{lista.Count} contacto(s). Fuente de datos: {_origenDatos}");
    }

    private static int ImprimirJson(List<Contacto> lista)
    {
        var opciones = new JsonSerializerOptions { WriteIndented = true, PropertyNamingPolicy = JsonNamingPolicy.CamelCase };
        Console.WriteLine(JsonSerializer.Serialize(lista, opciones));
        return 0;
    }

    private static int Ayuda()
    {
        Console.WriteLine($"{NombrePrograma}  v{Version}  (Windows / .NET 8)");
        Console.WriteLine("Busca datos de contacto y personas de referencia de Capgemini en España.");
        Console.WriteLine("Datos públicos y verificables; no se inventan teléfonos ni correos personales.");
        Console.WriteLine();
        Console.WriteLine("Uso:");
        Console.WriteLine("  PaginasAmarillasCapgemini --listar                  Lista todos los contactos");
        Console.WriteLine("  PaginasAmarillasCapgemini --buscar <texto>          Busca por nombre, cargo, área o palabras clave");
        Console.WriteLine("  PaginasAmarillasCapgemini --oficinas                Lista solo las oficinas");
        Console.WriteLine("  PaginasAmarillasCapgemini --personas                Lista solo las personas de referencia");
        Console.WriteLine("  PaginasAmarillasCapgemini --area <texto>            Filtra por área (ej.: Oficinas, Comunicación, Dirección)");
        Console.WriteLine("  PaginasAmarillasCapgemini --cargo <texto>           Filtra por cargo (ej.: CEO, prensa, director)");
        Console.WriteLine("  PaginasAmarillasCapgemini --grupo <texto>           Filtra por localidad/provincia (ej.: Madrid, Asturias; --ciudad y --provincia son iguales)");
        Console.WriteLine("  PaginasAmarillasCapgemini --id <id>                 Muestra un contacto por su identificador");
        Console.WriteLine("  PaginasAmarillasCapgemini --probar                  Ejecuta la autoprueba");
        Console.WriteLine("  PaginasAmarillasCapgemini --version                 Muestra la versión");
        Console.WriteLine("  PaginasAmarillasCapgemini                          Modo interactivo");
        Console.WriteLine("  Añade --json a --listar/--buscar/--oficinas/--personas para obtener JSON.");
        Console.WriteLine();
        Console.WriteLine("Sin archivo datos/datos.json se usan los datos incrustados de emergencia.");
        Console.WriteLine("Datos externos (opcional): variable PAGINAS_CAPGEMINI_JSON=ruta/a/datos.json");
        Console.WriteLine("Fuentes públicas: https://www.capgemini.com/es-es/locations/ y https://www.capgemini.com/es-es/contactenos/");
        Console.WriteLine("Teléfono central publicado de la sede de Madrid: +34 912 153 700. Prevalecen las fuentes oficiales.");
        return 0;
    }

    // ------------------------------------------------------------------ interactivo

    private static int Interactivo()
    {
        Console.WriteLine($"{NombrePrograma}  v{Version}");
        Console.WriteLine("Escriba «buscar <texto>», «listar», «oficinas», «personas», «area <texto>», «ayuda» o «salir».");
        string? linea;
        while ((linea = Console.ReadLine()) is not null)
        {
            linea = linea.Trim();
            if (linea.Length == 0) continue;
            string bajo = linea.ToLowerInvariant();
            if (bajo is "salir" or "exit" or "fin") break;
            if (bajo is "ayuda" or "help" or "--help") { Ayuda(); continue; }
            if (bajo is "listar" or "lista" or "todos") { ImprimirLista(Contactos); continue; }
            if (bajo is "oficinas" or "sedes") { ImprimirLista(PorTipo("oficina")); continue; }
            if (bajo is "personas" or "contactos") { ImprimirLista(PorTipo("persona")); continue; }
            if (bajo.StartsWith("buscar ")) { ImprimirLista(Buscar(linea[7..])); continue; }
            if (bajo.StartsWith("area ") || bajo.StartsWith("área ")) { ImprimirLista(Buscar(linea[5..], "area")); continue; }
            if (bajo.StartsWith("grupo ")) { ImprimirLista(Buscar(linea[6..], "grupo")); continue; }
            if (bajo.StartsWith("ciudad ")) { ImprimirLista(Buscar(linea[7..], "grupo")); continue; }
            if (bajo.StartsWith("provincia ")) { ImprimirLista(Buscar(linea[10..], "grupo")); continue; }
            if (bajo.StartsWith("cargo ")) { ImprimirLista(Buscar(linea[6..], "cargo")); continue; }
            ImprimirLista(Buscar(linea));
        }
        return 0;
    }

    // ------------------------------------------------------------------ autoprueba

    private static bool Probar()
    {
        var fallos = new List<string>();
        Console.WriteLine($"== Autoprueba: {NombrePrograma} (.NET) ==");
        Console.WriteLine($"Origen de datos: {_origenDatos}");
        Console.WriteLine($"Contactos cargados: {Contactos.Count}");
        if (Contactos.Count < 45) fallos.Add($"se esperaban al menos 45 contactos y hay {Contactos.Count}");

        void Verificar(string descripcion, bool ok)
        {
            Console.WriteLine((ok ? "  OK   " : "  FALLO ") + descripcion);
            if (!ok) fallos.Add(descripcion);
        }

        Verificar("buscar 'madrid' encuentra la sede y la oficina de Madrid (>=2)",
            Buscar("madrid").Count >= 2);
        Verificar("buscar 'barcelona' encuentra oficina y Sogeti (>=2)",
            Buscar("barcelona").Count >= 2);
        Verificar("buscar 'asturias' (sin acento) encuentra Asturias y Oviedo (>=2)",
            Buscar("asturias").Count >= 2);
        Verificar("buscar 'laurent perea' encuentra al CEO",
            Buscar("laurent perea").Any(c => c.Id == "direccion-laurent-perea"));
        Verificar("buscar 'perea' (una palabra) también encuentra al CEO",
            Buscar("perea").Any(c => c.Id == "direccion-laurent-perea"));
        Verificar("buscar 'angeles garcia' (sin acento) encuentra la portavoz de prensa",
            Buscar("angeles garcia").Any(c => c.Id == "prensa-angeles-garcia-molero"));
        Verificar("buscar 'invent' encuentra Capgemini Invent España",
            Buscar("invent").Any(c => c.Id == "capgemini-invent-espana"));
        Verificar("buscar 'sogeti' encuentra la oficina de Sogeti",
            Buscar("sogeti").Any(c => c.Id == "oficina-sogeti-espana-barcelona"));
        Verificar("buscar 'paris' encuentra la sede global",
            Buscar("paris").Any(c => c.Id == "sede-global-capgemini-paris"));
        Verificar("buscar 'arancha' encuentra la referencia de presidencia",
            Buscar("arancha").Any(c => c.Id == "direccion-arancha-torres"));
        Verificar("filtro --oficinas devuelve 19 oficinas",
            PorTipo("oficina").Count == 19);
        Verificar("filtro --personas devuelve al menos 20 personas",
            PorTipo("persona").Count >= 20);
        Verificar("área 'oficinas' filtra por área (19)",
            Buscar("oficinas", "area").Count == 19);
        Verificar("grupo/localidad 'madrid' filtra por provincia (>=2)",
            Buscar("madrid", "grupo").Count >= 2);
        Verificar("texto inexistente da 0 resultados (sin romper)",
            Buscar("zz-no-existe-999").Count == 0);
        Verificar("teléfono central +34 912 153 700 presente",
            Contactos.Any(c => c.Telefono.Replace(" ", "").Contains("34912153700")));

        if (fallos.Count == 0)
        {
            Console.WriteLine($"RESULTADO: TODAS LAS PRUEBAS SUPERADAS ({Contactos.Count} contactos)");
            return true;
        }
        Console.WriteLine("RESULTADO: FALLOS:");
        foreach (string f in fallos) Console.WriteLine($"  - {f}");
        return false;
    }
}
