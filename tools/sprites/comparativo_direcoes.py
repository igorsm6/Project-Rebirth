#!/usr/bin/env python3
"""Quadros comparativos de consistência: uma imagem por família com as 8 direções lado a lado.

Uso: python3 comparativo_direcoes.py PASTA_SAIDA [--quadro primeiro|todos]

Para cada família do catálogo (game/content/animations/fox.json) gera
  comparativo/<família>.png       — 1º quadro das 8 direções, em HD (128 px), sobre uma linha de chão comum
  comparativo/<família>_quadros.png — todos os quadros de cada direção, uma linha por direção (HD)
Cada célula mostra: direção, estado (cor), origem/versão, quadros × duração, altura e área da silhueta
(em px do jogo 64) e a marca do pivô dos pés. Nada é alterado nos sprites: só leitura.
"""
import json
import os
import sys

import numpy as np
from PIL import Image, ImageDraw, ImageFont

REPO = os.path.abspath(os.path.join(os.path.dirname(__file__), '..', '..'))
FOX = os.path.join(REPO, 'game', 'assets', 'characters', 'fox')
CATALOGO = os.path.join(REPO, 'game', 'content', 'animations', 'fox.json')
FONTE = os.path.join(REPO, 'game', 'assets', 'fonts')
DIRS = ['S', 'SE', 'L', 'NE', 'N', 'NO', 'O', 'SO']
FUNDO = (20, 37, 31, 255)        # Verde Ancestral
CELULA = (30, 50, 42, 255)
OURO = (216, 188, 128, 255)
MARFIM = (240, 228, 202, 255)
CINZA = (150, 160, 150, 255)
CORES = {'aprovado': (120, 150, 106, 255), 'variante': (110, 150, 210, 255),
         'espelhado_provisorio': (216, 160, 70, 255), 'faltando': (180, 70, 70, 255)}
NOMES = {'aprovado': 'aprovado', 'variante': 'variante', 'espelhado_provisorio': 'espelho provisório',
         'faltando': 'faltando'}


def fonte(tam, negrito=False):
    nome = 'Inter-SemiBold.otf' if negrito else 'Inter-Regular.otf'
    for n in (nome, 'Inter-SemiBold.otf', 'Inter-Regular.otf'):
        p = os.path.join(FONTE, n)
        if os.path.exists(p):
            return ImageFont.truetype(p, tam)
    return ImageFont.load_default()


def versao(e):
    origem = e.get('origem', '')
    nome = os.path.splitext(os.path.basename(origem))[0]
    return nome.replace('DIR-00', 'D').replace('_', ' ')[:26]


def medidas_jogo(fam, e):
    """Altura e área da silhueta do 1º quadro no tamanho do jogo (64 px)."""
    w, _ = fam['quadro_jogo']
    a = np.array(Image.open(os.path.join(FOX, e['arquivo_jogo'])).convert('RGBA'))[:, :w, 3] > 0
    ys = np.where(a.any(1))[0]
    return (int(ys.max() - ys.min() + 1) if len(ys) else 0), int(a.sum())


def comparativo_familia(nome, fam, saida):
    cw, ch = fam['quadro_hd']
    px, py = fam['pe_hd']
    col = max(cw, 150) + 16
    topo, rodape = 34, 70
    lin = topo + ch + rodape
    img = Image.new('RGBA', (col * 8 + 20, lin + 72), FUNDO)
    d = ImageDraw.Draw(img)
    d.text((10, 8), f'{nome} — 1º quadro, HD 128 px (escala 1:1), mesma linha de chão', fill=MARFIM, font=fonte(16, True))
    chao = 46 + topo + py
    for j, dd in enumerate(DIRS):
        x0 = 10 + j * col
        d.rounded_rectangle((x0 + 2, 46, x0 + col - 4, 46 + lin - 6), 8, fill=CELULA)
        e = fam['direcoes'][dd]
        est = e.get('estado', 'faltando')
        d.text((x0 + 10, 52), dd, fill=MARFIM, font=fonte(16, True))
        d.rectangle((x0 + 44, 58, x0 + col - 12, 63), fill=CORES.get(est, CINZA))
        cx = x0 + col // 2
        if est != 'faltando':
            sh = Image.open(os.path.join(FOX, e['arquivo_hd'])).convert('RGBA').crop((0, 0, cw, ch))
            img.alpha_composite(sh, (cx - px, chao - py))
        d.line((x0 + 6, chao, x0 + col - 8, chao), fill=OURO, width=1)
        d.polygon([(cx, chao - 3), (cx + 3, chao), (cx, chao + 3), (cx - 3, chao)], fill=(230, 110, 110, 255))
        ty = 46 + topo + ch + 8
        d.text((x0 + 10, ty), NOMES.get(est, est), fill=CORES.get(est, CINZA), font=fonte(12, True))
        if est != 'faltando':
            alt, area = medidas_jogo(fam, e)
            d.text((x0 + 10, ty + 16), versao(e), fill=MARFIM, font=fonte(11))
            d.text((x0 + 10, ty + 31), f"{e['quadros']} q · {sum(e['duracoes_ms'])} ms", fill=CINZA, font=fonte(11))
            d.text((x0 + 10, ty + 46), f'jogo: {alt} px alt · {area} px²', fill=CINZA, font=fonte(11))
    pw, ph = fam['pe_jogo']
    d.text((10, lin + 50), f"quadro jogo {fam['quadro_jogo'][0]}×{fam['quadro_jogo'][1]} pé ({pw},{ph}) · "
           f"HD {cw}×{ch} pé ({px},{py}) · losango = pivô dos pés", fill=CINZA, font=fonte(11))
    img.save(os.path.join(saida, f'{nome}.png'))


def quadros_familia(nome, fam, saida):
    cw, ch = fam['quadro_hd']
    px, py = fam['pe_hd']
    n = max(e.get('quadros', 0) for e in fam['direcoes'].values())
    passo = cw // 2 + 8
    esq = 130
    lin = ch // 2 + 14
    img = Image.new('RGBA', (esq + passo * n + 10, 40 + lin * 8), FUNDO)
    d = ImageDraw.Draw(img)
    d.text((10, 8), f'{nome} — todos os quadros (HD reduzido 50%), linha de chão comum por direção', fill=MARFIM, font=fonte(15, True))
    for i, dd in enumerate(DIRS):
        y0 = 40 + i * lin
        e = fam['direcoes'][dd]
        est = e.get('estado', 'faltando')
        d.text((10, y0 + lin // 2 - 16), dd, fill=MARFIM, font=fonte(15, True))
        d.text((10, y0 + lin // 2 + 2), NOMES.get(est, est), fill=CORES.get(est, CINZA), font=fonte(11))
        chao = y0 + py // 2 + 2
        d.line((esq, chao, esq + passo * n, chao), fill=OURO, width=1)
        if est == 'faltando':
            continue
        sh = Image.open(os.path.join(FOX, e['arquivo_hd'])).convert('RGBA')
        for k in range(e['quadros']):
            fr = sh.crop((k * cw, 0, (k + 1) * cw, ch)).resize((cw // 2, ch // 2), Image.NEAREST)
            img.alpha_composite(fr, (esq + k * passo, chao - py // 2))
    img.save(os.path.join(saida, f'{nome}_quadros.png'))


def main():
    if len(sys.argv) < 2:
        raise SystemExit(__doc__)
    saida = os.path.join(sys.argv[1], 'comparativo')
    os.makedirs(saida, exist_ok=True)
    cat = json.load(open(CATALOGO, encoding='utf-8'))
    for nome, fam in cat['familias'].items():
        comparativo_familia(nome, fam, saida)
        quadros_familia(nome, fam, saida)
    print(f'comparativos em {saida}: {", ".join(sorted(os.listdir(saida)))}')


if __name__ == '__main__':
    main()
