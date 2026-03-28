# 🐳 Hello World Container

Aplicación simple que lee un archivo CSV con datos de clientes y los muestra en consola o en una página web. Diseñada para demostrar el empaquetamiento y ejecución en contenedores con **Podman**.

El proyecto incluye cuatro implementaciones:

| Versión | Carpeta | Lenguaje | Tipo | Puerto | Imagen base |
|---------|---------|----------|------|--------|-------------|
| Python (consola) | `python/` | Python 3.12 | CLI | — | `python:3.12-slim` |
| .NET (consola) | `dotnet/` | C# (.NET 8) | CLI | — | `dotnet/runtime:8.0` |
| Python (web) | `python-web/` | Python 3.12 + Flask | Web | 5000 | `python:3.12-slim` |
| .NET (web) | `dotnet-web/` | C# (ASP.NET 8) | Web | 8080 | `dotnet/aspnet:8.0` |

---

## 📁 Estructura del proyecto

```
hello-world-container/
├── README.md
├── python/                  # Versión consola Python
│   ├── app.py
│   ├── Dockerfile
│   └── data/clientes.csv
├── dotnet/                  # Versión consola .NET
│   ├── Program.cs
│   ├── HelloWorldContainer.csproj
│   ├── Dockerfile
│   └── data/clientes.csv
├── python-web/              # Versión web Python (Flask)
│   ├── app.py
│   ├── requirements.txt
│   ├── Dockerfile
│   └── templates/index.html
│   └── data/clientes.csv
└── dotnet-web/              # Versión web .NET (ASP.NET 8)
    ├── Program.cs
    ├── HelloWorldContainerWeb.csproj
    ├── Dockerfile
    └── data/clientes.csv
```

---

## 🐍 Versión Python

### Construir la imagen

```bash
podman build -t hello-world-python ./python
```

### Ejecutar el contenedor

```bash
podman run --rm hello-world-python
```

### Ejecutar localmente (sin contenedor)

```bash
cd python
python3 app.py
```

---

## 🟣 Versión .NET (C#)

### Construir la imagen

```bash
podman build -t hello-world-dotnet ./dotnet
```

> **Nota:** El Dockerfile usa un **multi-stage build** — compila con la imagen SDK y empaqueta únicamente el runtime, manteniendo la imagen final ligera.

### Ejecutar el contenedor

```bash
podman run --rm hello-world-dotnet
```

### Ejecutar localmente (sin contenedor)

```bash
cd dotnet
dotnet run
```

---

## 🌐 Versión Python Web (Flask)

Demuestra la **exposición de puertos**. La app Flask sirve una página HTML con los datos de clientes.

### Construir la imagen

```bash
podman build -t hello-world-python-web ./python-web
```

### Ejecutar el contenedor

```bash
podman run --rm -p 5000:5000 hello-world-python-web
```

Abrir en el navegador: **http://localhost:5000**

---

## 🌐 Versión .NET Web (ASP.NET 8)

Demuestra la **exposición de puertos**. ASP.NET sirve una página HTML con los datos de clientes.

### Construir la imagen

```bash
podman build -t hello-world-dotnet-web ./dotnet-web
```

> **Nota:** Multi-stage build — compila con SDK, empaqueta solo el runtime ASP.NET.

### Ejecutar el contenedor

```bash
podman run --rm -p 8080:8080 hello-world-dotnet-web
```

Abrir en el navegador: **http://localhost:8080**

---

## 📊 Datos de ejemplo

El archivo `data/clientes.csv` contiene 10 registros inventados con los campos:

| Campo | Descripción | Ejemplo |
|-------|-------------|---------|
| `nombre` | Nombre completo | María García López |
| `tipo_cliente` | Categoría | Premium, Estándar, Básico |
| `credito` | Monto de crédito | 150000.00 |
| `fecha_alta` | Fecha de registro | 2023-01-15 |
| `edad` | Edad en años | 34 |

> El archivo CSV se empaqueta **dentro de la imagen** durante el build (no se monta como volumen).

---

## 🔧 Comandos útiles de Podman

```bash
# Listar imágenes construidas
podman images --filter "reference=hello-world-*"

# Eliminar una imagen
podman rmi hello-world-python
podman rmi hello-world-dotnet
podman rmi hello-world-python-web
podman rmi hello-world-dotnet-web

# Eliminar todas las imágenes del proyecto
podman rmi hello-world-python hello-world-dotnet hello-world-python-web hello-world-dotnet-web
```

---

## 👤 Autor

**Alejandro Sánchez** — Solutions Architect

## 📌 Versión

`v2.0.0` — Febrero 2026
