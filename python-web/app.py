"""
Hello World Container (Web) - Flask App
========================================
Aplicación web que lee un archivo CSV con datos de clientes
y los muestra en una página HTML. Demuestra la exposición
de puertos en un contenedor.
"""

import csv
import os

from flask import Flask, render_template

app = Flask(__name__)

DATA_FILE = os.path.join(os.path.dirname(__file__), "data", "clientes.csv")


def leer_clientes() -> list[dict]:
    """Lee el archivo CSV de clientes y retorna una lista de diccionarios."""
    clientes = []
    with open(DATA_FILE, mode="r", encoding="utf-8") as archivo:
        lector = csv.DictReader(archivo)
        for fila in lector:
            fila["credito"] = f"{float(fila['credito']):,.2f}"
            clientes.append(fila)
    return clientes


@app.route("/")
def index():
    clientes = leer_clientes()
    return render_template("index.html", clientes=clientes)


if __name__ == "__main__":
    app.run(host="0.0.0.0", port=5000)
