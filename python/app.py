"""
Hello World Container - Lectura de datos de Clientes
=====================================================
Aplicación simple que lee un archivo CSV con datos de clientes
y los imprime en consola. Diseñada para demostrar el empaquetamiento
en un contenedor con Podman/Docker.
"""

import csv
import os
import sys


DATA_FILE = os.path.join(os.path.dirname(__file__), "data", "clientes.csv")


def leer_clientes(ruta_archivo: str) -> list[dict]:
    """Lee el archivo CSV de clientes y retorna una lista de diccionarios."""
    if not os.path.exists(ruta_archivo):
        print(f"❌ Error: No se encontró el archivo '{ruta_archivo}'")
        sys.exit(1)

    clientes = []
    with open(ruta_archivo, mode="r", encoding="utf-8") as archivo:
        lector = csv.DictReader(archivo)
        for fila in lector:
            clientes.append(fila)
    return clientes


def imprimir_clientes(clientes: list[dict]) -> None:
    """Imprime la información de los clientes en consola con formato legible."""
    separador = "=" * 60
    print(separador)
    print("  📋  REPORTE DE CLIENTES")
    print(separador)
    print(f"  Total de clientes: {len(clientes)}")
    print(separador)

    for i, cliente in enumerate(clientes, start=1):
        print(f"\n  👤 Cliente #{i}")
        print(f"     Nombre      : {cliente['nombre']}")
        print(f"     Tipo Cliente : {cliente['tipo_cliente']}")
        print(f"     Crédito      : ${float(cliente['credito']):,.2f}")
        print(f"     Fecha Alta   : {cliente['fecha_alta']}")
        print(f"     Edad         : {cliente['edad']} años")
        print(f"  {'-' * 40}")

    print(f"\n{separador}")
    print("  ✅ Lectura finalizada exitosamente")
    print(separador)


def main():
    print("\n🚀 Iniciando aplicación Hello World Container...\n")
    clientes = leer_clientes(DATA_FILE)
    imprimir_clientes(clientes)


if __name__ == "__main__":
    main()
