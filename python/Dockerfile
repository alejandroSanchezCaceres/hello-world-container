# ============================================================
# Hello World Container - Dockerfile
# Empaqueta la aplicación Python con los datos de clientes
# ============================================================

FROM python:3.12-slim

LABEL maintainer="gen-ai-alex"
LABEL description="Hello World Container - Lectura de datos de Clientes"

# Directorio de trabajo dentro del contenedor
WORKDIR /app

# Copiar los archivos de la aplicación y los datos
COPY app.py .
COPY data/ ./data/

# Comando de ejecución
CMD ["python", "app.py"]
