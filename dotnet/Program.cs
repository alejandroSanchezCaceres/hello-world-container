// ============================================================
// Hello World Container - Lectura de datos de Clientes (.NET)
// ============================================================
// Aplicación simple que lee un archivo CSV con datos de clientes
// y los imprime en consola. Diseñada para demostrar el
// empaquetamiento en un contenedor con Podman/Docker.
// ============================================================

using System.Globalization;
using System.Text;

Console.OutputEncoding = Encoding.UTF8;

var dataFile = Path.Combine(AppContext.BaseDirectory, "data", "clientes.csv");

if (!File.Exists(dataFile))
{
    Console.WriteLine($"❌ Error: No se encontró el archivo '{dataFile}'");
    Environment.Exit(1);
}

Console.WriteLine("\n🚀 Iniciando aplicación Hello World Container (.NET)...\n");

var lines = File.ReadAllLines(dataFile, Encoding.UTF8);

if (lines.Length < 2)
{
    Console.WriteLine("⚠️  El archivo no contiene datos de clientes.");
    Environment.Exit(0);
}

// Parse header
var headers = lines[0].Split(',');
var clientes = new List<Dictionary<string, string>>();

for (int i = 1; i < lines.Length; i++)
{
    if (string.IsNullOrWhiteSpace(lines[i])) continue;

    var valores = lines[i].Split(',');
    var cliente = new Dictionary<string, string>();
    for (int j = 0; j < headers.Length && j < valores.Length; j++)
    {
        cliente[headers[j].Trim()] = valores[j].Trim();
    }
    clientes.Add(cliente);
}

// Print report
var separador = new string('=', 60);

Console.WriteLine(separador);
Console.WriteLine("  📋  REPORTE DE CLIENTES");
Console.WriteLine(separador);
Console.WriteLine($"  Total de clientes: {clientes.Count}");
Console.WriteLine(separador);

for (int i = 0; i < clientes.Count; i++)
{
    var c = clientes[i];
    var credito = double.Parse(c["credito"], CultureInfo.InvariantCulture);

    Console.WriteLine($"\n  👤 Cliente #{i + 1}");
    Console.WriteLine($"     Nombre      : {c["nombre"]}");
    Console.WriteLine($"     Tipo Cliente : {c["tipo_cliente"]}");
    Console.WriteLine($"     Crédito      : ${credito:N2}");
    Console.WriteLine($"     Fecha Alta   : {c["fecha_alta"]}");
    Console.WriteLine($"     Edad         : {c["edad"]} años");
    Console.WriteLine($"  {new string('-', 40)}");
}

Console.WriteLine($"\n{separador}");
Console.WriteLine("  ✅ Lectura finalizada exitosamente");
Console.WriteLine(separador);
