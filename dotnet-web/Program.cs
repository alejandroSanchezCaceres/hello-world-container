// ============================================================
// Hello World Container (Web) - ASP.NET Minimal API
// ============================================================

using System.Globalization;
using System.Text;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/", () =>
{
    var dataFile = Path.Combine(AppContext.BaseDirectory, "data", "clientes.csv");

    if (!File.Exists(dataFile))
        return Results.Text("<h1>Error: clientes.csv no encontrado</h1>", "text/html");

    var lines = File.ReadAllLines(dataFile, Encoding.UTF8);
    var headers = lines[0].Split(',');
    var clientes = new List<Dictionary<string, string>>();

    for (int i = 1; i < lines.Length; i++)
    {
        if (string.IsNullOrWhiteSpace(lines[i])) continue;
        var vals = lines[i].Split(',');
        var c = new Dictionary<string, string>();
        for (int j = 0; j < headers.Length && j < vals.Length; j++)
            c[headers[j].Trim()] = vals[j].Trim();
        clientes.Add(c);
    }

    int premium = clientes.Count(c => c["tipo_cliente"] == "Premium");
    int estandar = clientes.Count(c => c["tipo_cliente"] == "Estándar");
    int basico = clientes.Count(c => c["tipo_cliente"] == "Básico");

    var rows = new StringBuilder();
    int idx = 1;
    foreach (var c in clientes)
    {
        var credito = double.Parse(c["credito"], CultureInfo.InvariantCulture);
        string tipoCss = c["tipo_cliente"] switch
        {
            "Premium" => "tipo-premium",
            "Estándar" => "tipo-estandar",
            _ => "tipo-basico"
        };
        rows.Append($@"
        <tr>
          <td>{idx++}</td>
          <td>👤 {c["nombre"]}</td>
          <td><span class=""tipo {tipoCss}"">{c["tipo_cliente"]}</span></td>
          <td class=""credito"">${credito:N2}</td>
          <td>{c["fecha_alta"]}</td>
          <td>{c["edad"]} años</td>
        </tr>");
    }

    var html = $@"<!DOCTYPE html>
<html lang=""es"">
<head>
  <meta charset=""UTF-8"">
  <meta name=""viewport"" content=""width=device-width, initial-scale=1.0"">
  <title>Clientes - ASP.NET</title>
  <style>
    * {{ margin:0; padding:0; box-sizing:border-box; }}
    body {{
      font-family: 'Segoe UI', system-ui, sans-serif;
      background: #0f1117; color: #e2e8f0;
      min-height: 100vh; padding: 40px 24px;
    }}
    .container {{ max-width:960px; margin:0 auto; }}
    .header {{ text-align:center; margin-bottom:36px; }}
    .badge {{
      display:inline-block; background:#553c9a; color:#e9d8fd;
      font-size:.75rem; font-weight:700; padding:4px 14px;
      border-radius:20px; letter-spacing:1px; text-transform:uppercase; margin-bottom:12px;
    }}
    h1 {{ font-size:2rem; font-weight:700; color:#b794f4; margin-bottom:6px; }}
    .subtitle {{ color:#718096; font-size:.95rem; }}
    .stats {{ display:flex; gap:16px; justify-content:center; margin:24px 0; }}
    .stat-card {{
      background:linear-gradient(135deg,#1a202c,#2d3748);
      border:1px solid #4a5568; border-radius:12px; padding:16px 28px; text-align:center;
    }}
    .stat-card .num {{ font-size:1.6rem; font-weight:700; color:#b794f4; }}
    .stat-card .label {{ font-size:.75rem; color:#718096; text-transform:uppercase; letter-spacing:1px; margin-top:4px; }}
    table {{
      width:100%; border-collapse:collapse;
      background:linear-gradient(135deg,#1a202c,#2d3748);
      border-radius:12px; overflow:hidden; border:1px solid #4a5568;
    }}
    thead th {{
      background:#553c9a; color:#fff; text-align:left; padding:14px 18px;
      font-size:.8rem; text-transform:uppercase; letter-spacing:1px; font-weight:600;
    }}
    tbody td {{ padding:12px 18px; font-size:.9rem; border-bottom:1px solid #2d3748; color:#cbd5e0; }}
    tbody tr:hover {{ background:#2d374880; }}
    tbody tr:last-child td {{ border-bottom:none; }}
    .tipo {{ display:inline-block; padding:3px 10px; border-radius:12px; font-size:.75rem; font-weight:600; }}
    .tipo-premium {{ background:#2b6cb020; color:#63b3ed; border:1px solid #2b6cb0; }}
    .tipo-estandar {{ background:#27674920; color:#68d391; border:1px solid #276749; }}
    .tipo-basico {{ background:#9c400020; color:#ed8936; border:1px solid #9c4000; }}
    .credito {{ font-family:'Courier New',monospace; color:#68d391; font-weight:600; }}
    .footer {{ text-align:center; margin-top:32px; color:#4a5568; font-size:.8rem; }}
    .tech {{ color:#b794f4; font-weight:600; }}
  </style>
</head>
<body>
  <div class=""container"">
    <div class=""header"">
      <div class=""badge"">🟣 ASP.NET 8</div>
      <h1>📋 Reporte de Clientes</h1>
      <p class=""subtitle"">Hello World Container — Versión Web</p>
    </div>
    <div class=""stats"">
      <div class=""stat-card""><div class=""num"">{clientes.Count}</div><div class=""label"">Total Clientes</div></div>
      <div class=""stat-card""><div class=""num"">{premium}</div><div class=""label"">Premium</div></div>
      <div class=""stat-card""><div class=""num"">{estandar}</div><div class=""label"">Estándar</div></div>
      <div class=""stat-card""><div class=""num"">{basico}</div><div class=""label"">Básico</div></div>
    </div>
    <table>
      <thead><tr><th>#</th><th>Nombre</th><th>Tipo Cliente</th><th>Crédito</th><th>Fecha Alta</th><th>Edad</th></tr></thead>
      <tbody>{rows}</tbody>
    </table>
    <p class=""footer"">Servido por <span class=""tech"">ASP.NET 8 (C#)</span> dentro de un contenedor 🐳</p>
  </div>
</body>
</html>";

    return Results.Text(html, "text/html", Encoding.UTF8);
});

app.Run();
