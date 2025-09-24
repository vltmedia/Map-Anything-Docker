# syntax=docker/dockerfile:1.7

# ---------- base (shared) ----------
FROM uaisoftwareinc/ai-cuda:latest AS base



# Use the venv baked into your base image
ENV VIRTUAL_ENV=/opt/venv
ENV PATH="$VIRTUAL_ENV/bin:$PATH"

# git clone https://github.com/facebookresearch/map-anything.git
RUN git clone https://github.com/facebookresearch/map-anything.git /map-anything && cd  /map-anything && pip install -e .
# Python deps (installed once, reused by dev/prod)
# RUN /opt/venv/bin/pip install --no-cache-dir voxcpm openai-whisper

WORKDIR /data
EXPOSE 5000

# ---------- dev ----------
FROM base AS dev
ENTRYPOINT ["/usr/bin/tini", "--"]
# keep-alive shell; override with `docker run ... <your-cmd>` when needed
CMD ["sleep", "infinity"]

# ---------- prod ----------
FROM base AS prod
# bring your app in only for the prod image
COPY . /data
ENTRYPOINT ["/usr/bin/tini", "--"]
CMD ["python", "script/gradio_app.py"]
