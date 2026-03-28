# ============================================================
# Hello World Container (Web) - Python Flask
# ============================================================

FROM python:3.12-slim

LABEL maintainer="gen-ai-alex"
LABEL description="Hello World Container (Web) - Python Flask"

WORKDIR /app

COPY requirements.txt .
RUN pip install --no-cache-dir -r requirements.txt

COPY . .

EXPOSE 5000

CMD ["python", "app.py"]
