#!/usr/bin/env python3
"""Confere se todas as imagens versionadas (PNG/GIF/JPG) abrem inteiras.

Uso: python3 tools/verificar_imagens.py [ARQUIVO_RELATORIO]
Lista as que não abrem (ex.: upload truncado). Só avisa: não altera nada e sai com código 0,
para não travar o build por causa de uma candidata; o relatório vai para o ramo ci-prints.
"""
import os
import subprocess
import sys

from PIL import Image

arquivos = subprocess.run(['git', 'ls-files', '*.png', '*.gif', '*.jpg', '*.jpeg'], capture_output=True, text=True).stdout.split()
ruins = []
for f in arquivos:
    try:
        with Image.open(f) as im:
            im.load()
    except Exception as e:  # noqa: BLE001 — qualquer falha de leitura é relevante
        ruins.append((f, os.path.getsize(f), type(e).__name__))
linhas = ['# Imagens que não abrem', '', f'{len(arquivos)} imagens conferidas; {len(ruins)} com problema.', '']
if ruins:
    linhas += ['| Arquivo | Bytes | Erro |', '|---|---|---|'] + [f'| {f} | {b} | {e} |' for f, b, e in ruins]
texto = '\n'.join(linhas) + '\n'
print(texto)
if len(sys.argv) > 1:
    open(sys.argv[1], 'w', encoding='utf-8').write(texto)
