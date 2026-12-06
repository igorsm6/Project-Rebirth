"""Padronização das sprites da raposa (Project Rebirth).

- limpa pixels soltos (componentes pequenos desconectados do personagem)
- encontra os pés no 1º quadro (linhas largas mais baixas; ignora a ponta fina da espada)
- normaliza a escala para o corpo ter a mesma altura em todas as animações
- alinha todos os quadros pelo ponto dos pés, num quadro de tamanho fixo por família
- exporta: mestre (corpo = 256 px), jogo_64 (corpo = 64 px), GIFs de prévia e JSON de metadados

O movimento interno de cada animação é preservado: o alinhamento é um único deslocamento
por arquivo (calculado no 1º quadro), não por quadro.

Direções INTEGRADAS chegam já padronizadas (folhas mestre/jogo/HD prontas, no quadro e pivô
da família). O script não as reprocessa: copia as folhas como estão, confere o tamanho do quadro
e não as usa para calcular o quadro comum nem a escala de referência — assim uma direção nova
nunca mexe nos sprites já aprovados.
"""
import json, os, sys, glob, math
import numpy as np
from PIL import Image
from scipy import ndimage

OUT = sys.argv[1] if len(sys.argv) > 1 else 'saida'
SRC = sys.argv[2] if len(sys.argv) > 2 else 'backup_sprites'   # pasta extraída do Project_Rebirth_Backup_Sprites.zip
MASTER_BODY = 256          # altura do corpo (pés às orelhas) no "mestre"
GAME_BODY = 64             # altura do corpo na versão de jogo
HD_BODY = 128              # versão HD usada no Animation Lab para comparação
DIRS = ['S', 'SE', 'L', 'NE', 'N', 'NO', 'O', 'SO']
DIR_NAMES = {'S': 'Sul', 'SE': 'Sudeste', 'L': 'Leste', 'NE': 'Nordeste', 'N': 'Norte', 'NO': 'Noroeste', 'O': 'Oeste', 'SO': 'Sudoeste'}
MIRROR = {'L': 'O', 'O': 'L', 'SE': 'SO', 'SO': 'SE', 'NE': 'NO', 'NO': 'NE', 'N': 'N', 'S': 'S'}

V = 'Revisao_e_variantes/'
def var(n): return glob.glob(f'{SRC}/{V}{n}_*')[0][len(SRC) + 1:]

# família -> direção -> (arquivo, estado)   | estado: aprovado, variante, espelho:<dir>, faltando
FAMILIES = {
    'parado': {'S': 'DIR-002/Sul_69.gif', 'N': 'DIR-002/Norte_31.gif', 'L': 'DIR-002/Leste_65.gif', 'O': 'DIR-002/Oeste_27.gif',
               'SE': 'DIR-002/Sudeste_68.gif', 'SO': 'DIR-002/Sudoeste_candidato_61.gif'},
    'caminhada': {'NE': 'DIR-003/Nordeste_51.gif', 'N': 'DIR-003/Norte_47.gif', 'O': 'DIR-003/Oeste_48.gif',
                  'SE': 'DIR-003/Sudeste_25.gif', 'SO': 'DIR-003/Sudoeste_60.gif', 'S': var('38')},
                  # todas as 8 direções vêm de INTEGRADAS; as entradas abaixo (O, SE, SO, NE, N e a variante S) ficam só para o quadro comum. Histórico do L: DIR-003/Leste_52.gif (QA-LAB-002, estilo divergente do idle).
                  # Histórico do NO: var('40') era pose quase parada; depois espelho provisório do NE
    'corrida': {'L': 'DIR-004/Leste_03.gif', 'NE': 'DIR-004/Nordeste_32.gif', 'NO': 'DIR-004/Noroeste_46.gif', 'O': 'DIR-004/Oeste_19.gif',
                'SO': 'DIR-004/Sudoeste_21.gif', 'S': 'DIR-004/Sul_44.gif'},   # SE: INTEGRADAS (antes espelho:SO)
    'esquiva': {'NE': 'DIR-005/Nordeste_candidato_20.gif', 'NO': 'DIR-005/Noroeste_06.gif', 'N': 'DIR-005/Norte_candidato_00.gif',
                # SE, L, NE, N, NO e O: a saída vem de INTEGRADAS (as entradas abaixo seguem só para o quadro comum e os espelhos). Sudeste_V02_71 continua aqui só como fonte do espelho provisório do SO;
                # 'espelho:O' do L fica só para manter o quadro comum da família igual
                'O': 'DIR-005/Oeste_62.gif', 'SE': 'DIR-005/Sudeste_V02_71.gif', 'L': 'espelho:O',
                # 'Sudoeste_11.gif' rola para a DIREITA (duplicata do Sudeste); o Sudoeste real não existe
                'SO': 'espelho:SE'},
    'ataque_leve': {'L': 'DIR-006/Leste_V02_74.gif', 'NE': 'DIR-006/Nordeste_candidato_45.gif', 'NO': 'DIR-006/Noroeste_V02_01.gif',
                    'N': 'DIR-006/Norte_05.gif', 'O': 'DIR-006/Oeste_04.gif', 'SE': 'DIR-006/Sudeste_53.gif', 'S': var('12'), 'SO': 'espelho:SE'},
    'ataque_pesado': {'S': 'DIR-007/01_Sul_29.gif', 'N': 'DIR-007/02_Norte_63.gif', 'L': 'DIR-007/03_Leste_50.gif', 'O': 'DIR-007/04_Oeste_72.gif',
                      'NO': var('14'), 'NE': 'espelho:NO'},
}
# fator de pose do 1º quadro (o 1º quadro de corrida/ataque já é agachado); ajustado por inspeção visual
POSE = {'parado': 1.0, 'caminhada': 1.0, 'corrida': 1.0, 'esquiva': 1.0, 'ataque_leve': 1.0, 'ataque_pesado': 1.0}
REF_AREA = []

# família -> direção -> folhas já padronizadas (caminho relativo à raiz do repositório)
REPO = os.path.abspath(os.path.join(os.path.dirname(__file__), '..', '..'))
INTEGRADAS = {
    'ataque_leve': {
        # DIR-006 Ataque Leve Sul V01 — aprovado visualmente em 05/12/2026 (commit 6f0b94a); 16 quadros genuínos,
        # 80 ms (1280 ms, mesmo tempo das outras direções). Substitui a variante 12 na saída (segue como entrada do quadro comum).
        'S': {'origem': 'DIR-006/DIR-006_Ataque_Leve_Sul_V01.gif',
              'pasta': 'art-source/characters/fox/candidatas/DIR-006_Ataque_Leve_Sul_V01',
              'quadros': 16, 'duracoes_ms': [80] * 16, 'validacao_jogavel': 'pendente'},
        # DIR-006 Ataque Leve Sudeste V01 — aprovado em 05/12/2026 (commit f6d5566); 16 × 80 ms. Substitui o sprite anterior na saída.
        'SE': {'origem': 'DIR-006/DIR-006_Ataque_Leve_Sudeste_V01.gif',
              'pasta': 'art-source/characters/fox/candidatas/DIR-006_Ataque_Leve_Sudeste_V01',
              'quadros': 16, 'duracoes_ms': [80] * 16, 'validacao_jogavel': 'pendente'},
        # DIR-006 Ataque Leve Leste V02 — aprovado em 06/12/2026 (commit f8dbdfc; PNGs restaurados em 5bfd6bc); 16 × 80 ms. Substitui o sprite anterior na saída.
        'L': {'origem': 'DIR-006/DIR-006_Ataque_Leve_Leste_V02.gif',
              'pasta': 'art-source/characters/fox/candidatas/DIR-006_Ataque_Leve_Leste_V02',
              'quadros': 16, 'duracoes_ms': [80] * 16, 'validacao_jogavel': 'pendente'},
        # DIR-006 Ataque Leve Nordeste V02 — revisão corretiva aprovada em 06/12/2026 (commit 2efec40): pés plantados, sem levantar a perna.
        # Substitui a V01 (preservada em substituidas/ataque_leve_NE_V01). 16 × 80 ms.
        'NE': {'origem': 'DIR-006/DIR-006_Ataque_Leve_Nordeste_V02.gif',
              'pasta': 'art-source/characters/fox/candidatas/DIR-006_Ataque_Leve_Nordeste_V02',
              'quadros': 16, 'duracoes_ms': [80] * 16, 'validacao_jogavel': 'pendente'},
        # DIR-006 Ataque Leve Norte V02 — revisão corretiva aprovada em 06/12/2026 (commit 18c6d5a): pés plantados, sem levantar a perna.
        # Substitui a V01 (preservada em substituidas/ataque_leve_N_V01). 16 × 80 ms.
        'N': {'origem': 'DIR-006/DIR-006_Ataque_Leve_Norte_V02.gif',
              'pasta': 'art-source/characters/fox/candidatas/DIR-006_Ataque_Leve_Norte_V02',
              'quadros': 16, 'duracoes_ms': [80] * 16, 'validacao_jogavel': 'pendente'},
        # DIR-006 Ataque Leve Noroeste V03 — revisão corretiva aprovada em 06/12/2026 (commit 579ec2f, PR #1): espada contínua na
        # mão direita anatômica (corrige a troca Q5→Q6 da V02). Substitui a V02 (preservada em substituidas/ataque_leve_NO_V02). 16 × 80 ms.
        'NO': {'origem': 'DIR-006/DIR-006_Ataque_Leve_Noroeste_V03.gif',
               'pasta': 'art-source/characters/fox/candidatas/DIR-006_Ataque_Leve_Noroeste_V03',
               'quadros': 16, 'duracoes_ms': [80] * 16, 'validacao_jogavel': 'pendente'},
        # DIR-006 Ataque Leve Oeste V01 — aprovado em 06/12/2026 (commit 799d9c5); 16 × 80 ms. Substitui Oeste_04 (backup).
        'O': {'origem': 'DIR-006/DIR-006_Ataque_Leve_Oeste_V01.gif',
              'pasta': 'art-source/characters/fox/candidatas/DIR-006_Ataque_Leve_Oeste_V01',
              'quadros': 16, 'duracoes_ms': [80] * 16, 'validacao_jogavel': 'pendente'},
        # DIR-006 Ataque Leve Sudoeste V01 — aprovado em 06/12/2026 (commits 6e1d02c/a3587b7); 16 × 80 ms. Substitui o espelho do Sudeste antigo.
        'SO': {'origem': 'DIR-006/DIR-006_Ataque_Leve_Sudoeste_V01.gif',
               'pasta': 'art-source/characters/fox/candidatas/DIR-006_Ataque_Leve_Sudoeste_V01',
               'quadros': 16, 'duracoes_ms': [80] * 16, 'validacao_jogavel': 'pendente'},
    },
    'parado': {
        # DIR-R01 — aprovado visualmente em 05/12/2026; validação jogável no Animation Lab pendente
        'NE': {'origem': 'DIR-002/DIR-002_Idle_Nordeste_V01.gif',
               'pasta': 'art-source/characters/fox/integradas/DIR-002_Idle_Nordeste_V01',
               'quadros': 8, 'duracoes_ms': [150] * 8, 'validacao_jogavel': 'pendente'},
        # DIR-002 Idle Noroeste V01 — aprovada visualmente em 05/12/2026; integrada na auditoria (antes: faltando)
        'NO': {'origem': 'DIR-002/DIR-002_Idle_Noroeste_V01.gif',
               'pasta': 'art-source/characters/fox/candidatas/DIR-002_Idle_Noroeste_V01',
               'quadros': 8, 'duracoes_ms': [150] * 8, 'validacao_jogavel': 'pendente'},
    },
    'caminhada': {
        # DIR-003 Caminhada Noroeste V02 — aprovada visualmente em 05/12/2026; substitui o espelho provisório do NE.
        # Escala 1,99% abaixo do alvo para margem sem recorte (LEIA-ME da pasta).
        'NO': {'origem': 'DIR-003/DIR-003_Caminhada_Noroeste_V02.gif',
               'pasta': 'art-source/characters/fox/candidatas/DIR-003_Caminhada_Noroeste_V02',
               'quadros': 8, 'duracoes_ms': [120] * 8, 'validacao_jogavel': 'pendente'},
        # DIR-003 Caminhada Leste V01 — aprovada visualmente em 05/12/2026 (QA-LAB-002); substitui Leste_52.
        # Escala 2,97% abaixo do alvo para preservar quadro e pivô; 1 pixel solto removido na padronização.
        'L': {'origem': 'DIR-003/DIR-003_Caminhada_Leste_V01.gif',
              'pasta': 'art-source/characters/fox/candidatas/DIR-003_Caminhada_Leste_V01',
              'quadros': 8, 'duracoes_ms': [110] * 8, 'validacao_jogavel': 'pendente',
              'pixels_soltos_removidos': 1},
        # DIR-003 Caminhada Oeste V01 — aprovada visualmente em 05/12/2026; substitui Oeste_48 na saída
        # (Oeste_48 segue como entrada só para o quadro comum). Escala 1,99% abaixo do alvo, sem recorte.
        'O': {'origem': 'DIR-003/DIR-003_Caminhada_Oeste_V01.gif',
              'pasta': 'art-source/characters/fox/candidatas/DIR-003_Caminhada_Oeste_V01',
              'quadros': 8, 'duracoes_ms': [120] * 8, 'validacao_jogavel': 'pendente'},
        # DIR-003 Caminhada Sudeste V02 — aprovada visualmente em 05/12/2026 (commit ac6d874; Adendo 003);
        # substitui Sudeste_25 na saída (Sudeste_25 segue como entrada só para o quadro comum). Escala da L V01.
        'SE': {'origem': 'DIR-003/DIR-003_Caminhada_Sudeste_V02.gif',
               'pasta': 'art-source/characters/fox/candidatas/DIR-003_Caminhada_Sudeste_V02',
               'quadros': 8, 'duracoes_ms': [110] * 8, 'validacao_jogavel': 'pendente'},
        # DIR-003 Caminhada Sudoeste V05 — reaprovada em 05/12/2026 (alfa do quadro 8 corrigido; V04 bloqueada em 5be6f39);
        # substitui Sudoeste_60 na saída (Sudoeste_60 segue como entrada só para o quadro comum).
        'SO': {'origem': 'DIR-003/DIR-003_Caminhada_Sudoeste_V05.gif',
               'pasta': 'art-source/characters/fox/candidatas/DIR-003_Caminhada_Sudoeste_V05',
               'quadros': 8, 'duracoes_ms': [110] * 8, 'validacao_jogavel': 'pendente',
               'pixels_soltos_removidos': 1},
        # DIR-003 Caminhada Nordeste V01 — aprovada visualmente em 05/12/2026 (commit f885b5c; Adendo 004/005);
        # substitui Nordeste_51 na saída (Nordeste_51 segue como entrada só para o quadro comum). Escala 0,64.
        'NE': {'origem': 'DIR-003/DIR-003_Caminhada_Nordeste_V01.gif',
               'pasta': 'art-source/characters/fox/candidatas/DIR-003_Caminhada_Nordeste_V01',
               'quadros': 8, 'duracoes_ms': [110] * 8, 'validacao_jogavel': 'pendente'},
        # DIR-003 Caminhada Norte V01 — aprovada visualmente em 05/12/2026 (commit b05a803; Adendos 004/005);
        # substitui Norte_47 na saída (Norte_47 segue como entrada só para o quadro comum).
        'N': {'origem': 'DIR-003/DIR-003_Caminhada_Norte_V01.gif',
              'pasta': 'art-source/characters/fox/candidatas/DIR-003_Caminhada_Norte_V01',
              'quadros': 8, 'duracoes_ms': [110] * 8, 'validacao_jogavel': 'pendente'},
        # DIR-003 Caminhada Sul V01 — aprovada visualmente em 05/12/2026 (commit 2918561; Adendo 004, revoga "preservar Sul");
        # substitui a variante 38 na saída (a variante segue como entrada só para o quadro comum).
        'S': {'origem': 'DIR-003/DIR-003_Caminhada_Sul_V01.gif',
              'pasta': 'art-source/characters/fox/candidatas/DIR-003_Caminhada_Sul_V01',
              'quadros': 8, 'duracoes_ms': [110] * 8, 'validacao_jogavel': 'pendente'},
    },
    'esquiva': {
        # DIR-005 Esquiva Sudeste V03 — aprovada visualmente em 05/12/2026 (commit 1766a0a); 16 quadros genuínos, 600 ms.
        # Substitui Sudeste_V02_71 na saída; o SO segue espelho provisório do Sudeste_V02_71 (inalterado).
        'SE': {'origem': 'DIR-005/DIR-005_Esquiva_Sudeste_V03.gif',
               'pasta': 'art-source/characters/fox/candidatas/DIR-005_Esquiva_Sudeste_V03',
               'quadros': 16, 'duracoes_ms': [40, 40, 30, 40] * 4, 'validacao_jogavel': 'pendente'},
        # DIR-005 Esquiva Leste V02 — aprovada visualmente em 05/12/2026 (commit 4a8f286); 16 quadros genuínos, 600 ms,
        # mesma escala da SE V03. Substitui o espelho provisório do Oeste na saída.
        'L': {'origem': 'DIR-005/DIR-005_Esquiva_Leste_V02.gif',
              'pasta': 'art-source/characters/fox/candidatas/DIR-005_Esquiva_Leste_V02',
              'quadros': 16, 'duracoes_ms': [40, 40, 30, 40] * 4, 'validacao_jogavel': 'pendente'},
        # DIR-005 Esquiva Nordeste V03 — aprovada visualmente em 05/12/2026 (commit 048683d); 16 quadros genuínos,
        # 600 ms, mesma escala de L V02 e SE V03. Substitui Nordeste_candidato_20 na saída.
        'NE': {'origem': 'DIR-005/DIR-005_Esquiva_Nordeste_V03.gif',
               'pasta': 'art-source/characters/fox/candidatas/DIR-005_Esquiva_Nordeste_V03',
               'quadros': 16, 'duracoes_ms': [40, 40, 30, 40] * 4, 'validacao_jogavel': 'pendente'},
        # DIR-005 Esquiva Norte V02 — aprovada visualmente em 05/12/2026 (commit b1ad20f); 16 quadros genuínos,
        # 600 ms, mesma escala de NE/L/SE. Substitui Norte_candidato_00 na saída.
        'N': {'origem': 'DIR-005/DIR-005_Esquiva_Norte_V02.gif',
              'pasta': 'art-source/characters/fox/candidatas/DIR-005_Esquiva_Norte_V02',
              'quadros': 16, 'duracoes_ms': [40, 40, 30, 40] * 4, 'validacao_jogavel': 'pendente'},
        # DIR-005 Esquiva Noroeste V05 — aprovada visualmente em 05/12/2026 (commit 9a33763); 16 quadros genuínos,
        # 600 ms, mesma escala de N/NE/L/SE. Substitui Noroeste_06 na saída.
        'NO': {'origem': 'DIR-005/DIR-005_Esquiva_Noroeste_V05.gif',
               'pasta': 'art-source/characters/fox/candidatas/DIR-005_Esquiva_Noroeste_V05',
               'quadros': 16, 'duracoes_ms': [40, 40, 30, 40] * 4, 'validacao_jogavel': 'pendente'},
        # DIR-005 Esquiva Oeste V01 — aprovada visualmente em 05/12/2026 (commit 6c2d36c); 16 quadros genuínos,
        # 600 ms, escala das demais esquivas novas. Substitui Oeste_62 na saída (Oeste_62 segue como entrada do quadro comum).
        'O': {'origem': 'DIR-005/DIR-005_Esquiva_Oeste_V01.gif',
              'pasta': 'art-source/characters/fox/candidatas/DIR-005_Esquiva_Oeste_V01',
              'quadros': 16, 'duracoes_ms': [40, 40, 30, 40] * 4, 'validacao_jogavel': 'pendente'},
        # DIR-005 Esquiva Sul V01 — aprovada visualmente em 05/12/2026; integrada na auditoria (antes: faltando)
        'S': {'origem': 'DIR-005/DIR-005_Esquiva_Sul_V01.gif',
              'pasta': 'art-source/characters/fox/candidatas/DIR-005_Esquiva_Sul_V01',
              'quadros': 16, 'duracoes_ms': [40, 40, 30, 40] * 4, 'validacao_jogavel': 'pendente'},
        # DIR-005 Esquiva Sudoeste V01 — aprovada visualmente em 05/12/2026; substitui o espelho do Sudeste antigo
        'SO': {'origem': 'DIR-005/DIR-005_Esquiva_Sudoeste_V01.gif',
               'pasta': 'art-source/characters/fox/candidatas/DIR-005_Esquiva_Sudoeste_V01',
               'quadros': 16, 'duracoes_ms': [40, 40, 30, 40] * 4, 'validacao_jogavel': 'pendente'},
    },
    'corrida': {
        # DIR-004 Corrida Norte V02 — aprovada visualmente em 05/12/2026 (commit 7d6685b; revisão extraordinária, Adendo 005).
        # Substitui a V01 (integrada na auditoria, área ≈ 21% menor; preservada em candidatas/ e substituidas/).
        'N': {'origem': 'DIR-004/DIR-004_Corrida_Norte_V02.gif',
              'pasta': 'art-source/characters/fox/candidatas/DIR-004_Corrida_Norte_V02',
              'quadros': 12, 'duracoes_ms': [60] * 12, 'validacao_jogavel': 'pendente'},
        # DIR-004 Corrida Sudeste V01 — aprovada visualmente em 05/12/2026; substitui o espelho provisório do SO.
        # Escala 3,94% abaixo do alvo para caber no quadro/pivô existentes sem recorte (LEIA-ME da pasta).
        'SE': {'origem': 'DIR-004/DIR-004_Corrida_Sudeste_V01.gif',
               'pasta': 'art-source/characters/fox/candidatas/DIR-004_Corrida_Sudeste_V01',
               'quadros': 12, 'duracoes_ms': [60] * 12, 'validacao_jogavel': 'pendente'},
        # Adendo 006 (06/12/2026, PR #3, snapshot 3686285): cinco corridas revisadas para o traço do idle/caminhada,
        # aprovadas visualmente pelo Igor. 12 × 80 ms = 960 ms, o mesmo timing das corridas do backup que substituem
        # (preservadas em substituidas/corrida_*_backup). Validação jogável pendente.
        'L': {'origem': 'DIR-004/DIR-004_Corrida_Leste_V02.gif',
              'pasta': 'art-source/characters/fox/candidatas/DIR-004_Corrida_Leste_V02',
              'quadros': 12, 'duracoes_ms': [80] * 12, 'validacao_jogavel': 'pendente'},
        # NE V03: área −18,87% vs. corridas antigas (alerta do Adendo 005); com as novas integradas a diferença cai (ver QA-LAB-002).
        'NE': {'origem': 'DIR-004/DIR-004_Corrida_Nordeste_V03.gif',
               'pasta': 'art-source/characters/fox/candidatas/DIR-004_Corrida_Nordeste_V03',
               'quadros': 12, 'duracoes_ms': [80] * 12, 'validacao_jogavel': 'pendente'},
        'NO': {'origem': 'DIR-004/DIR-004_Corrida_Noroeste_V03.gif',
               'pasta': 'art-source/characters/fox/candidatas/DIR-004_Corrida_Noroeste_V03',
               'quadros': 12, 'duracoes_ms': [80] * 12, 'validacao_jogavel': 'pendente'},
        'O': {'origem': 'DIR-004/DIR-004_Corrida_Oeste_V02.gif',
              'pasta': 'art-source/characters/fox/candidatas/DIR-004_Corrida_Oeste_V02',
              'quadros': 12, 'duracoes_ms': [80] * 12, 'validacao_jogavel': 'pendente'},
        'SO': {'origem': 'DIR-004/DIR-004_Corrida_Sudoeste_V02.gif',
               'pasta': 'art-source/characters/fox/candidatas/DIR-004_Corrida_Sudoeste_V02',
               'quadros': 12, 'duracoes_ms': [80] * 12, 'validacao_jogavel': 'pendente'},
    },
}

# Alternativas experimentais (pilotos): NÃO substituem a direção oficial. Saem com o sufixo da versão
# (ex.: ataque_leve_S_V02.png) e entram no catálogo em 'alternativas' da direção, para o Lab comparar A/B.
PILOTOS = {
    'ataque_leve': {
        # DIR-006 Ataque Leve Sul V02 — piloto do Adendo 006, aprovado visualmente em 06/12/2026 (PR #3, commit fe8d6fd).
        # Corpo, capa e passo genuínos; 16 × 80 ms. A Sul V01 continua oficial (controle). Validação jogável pendente.
        'S': {'V02': {'origem': 'DIR-006/DIR-006_Ataque_Leve_Sul_V02.gif',
                      'pasta': 'art-source/characters/fox/candidatas/DIR-006_Ataque_Leve_Sul_V02',
                      'quadros': 16, 'duracoes_ms': [80] * 16, 'validacao_jogavel': 'pendente'}},
    },
}


def load(path):
    im = Image.open(f'{SRC}/{path}')
    frames, durs = [], []
    for i in range(getattr(im, 'n_frames', 1)):
        im.seek(i)
        frames.append(np.array(im.convert('RGBA')))
        durs.append(int(im.info.get('duration', 100) or 100))
    return frames, durs


def clean(a):
    """Remove pixels soltos: mantém o maior bloco e blocos grandes ou colados nele."""
    mask = a[:, :, 3] > 0
    lab, n = ndimage.label(mask, structure=np.ones((3, 3)))
    if n <= 1:
        return a, 0
    sizes = ndimage.sum(mask, lab, range(1, n + 1))
    main = int(np.argmax(sizes)) + 1
    near = ndimage.binary_dilation(lab == main, iterations=4)
    keep = np.zeros(n + 1, bool)
    keep[main] = True
    removed = 0
    for i in range(1, n + 1):
        if i == main:
            continue
        comp = lab == i
        if sizes[i - 1] >= 0.02 * sizes[main - 1] or (comp & near).any():
            keep[i] = True
        else:
            removed += int(sizes[i - 1])
    out = a.copy()
    out[~keep[lab]] = 0
    return out, removed


def feet(a):
    """(x dos pés, linha da base, topo) do personagem no quadro."""
    alpha = a[:, :, 3] > 0
    rows = alpha.sum(1)
    ys = np.nonzero(rows)[0]
    top, bottom = ys[0], ys[-1]
    wide = rows >= 0.22 * rows.max()
    base = np.nonzero(wide)[0][-1]
    band = alpha[max(top, base - int(0.07 * (base - top))):base + 1]
    xs = np.nonzero(band.any(0))[0]
    return (xs[0] + xs[-1]) / 2.0, base, top


def scale_frames(frames, s):
    out = []
    for a in frames:
        im = Image.fromarray(a)
        w, h = max(1, round(im.width * s)), max(1, round(im.height * s))
        r = np.array(im.resize((w, h), Image.LANCZOS))
        r[:, :, 3] = np.where(r[:, :, 3] >= 128, 255, 0)   # borda dura, sem halo
        r[r[:, :, 3] == 0] = 0
        out.append(r)
    return out


def copiar_integrada(fam, d, integ, fam_meta, sufixo=''):
    """Copia as folhas já padronizadas de uma direção integrada e confere o quadro da família.
    Com sufixo (ex.: '_V02'), grava como alternativa sem tocar na folha oficial da direção."""
    fonte = f'{fam}_{d}'
    base = f'{fam}_{d}{sufixo}'
    n = integ['quadros']
    for sub, key in [('mestre', 'quadro_mestre'), ('jogo_64', 'quadro_jogo'), ('hd_128', 'quadro_hd')]:
        src = os.path.join(REPO, integ['pasta'], sub, fam, fonte + '.png')
        im = Image.open(src).convert('RGBA')
        w, h = fam_meta[key]
        if im.size != (w * n, h):
            raise SystemExit(f'{src}: tamanho {im.size}, esperado {(w * n, h)} ({n} quadros de {w}x{h})')
        alpha = np.unique(np.array(im)[:, :, 3])
        if not set(alpha.tolist()) <= {0, 255}:
            raise SystemExit(f'{src}: alfa precisa ser duro (0/255)')
        os.makedirs(f'{OUT}/{sub}/{fam}', exist_ok=True)
        im.save(f'{OUT}/{sub}/{fam}/{base}.png')
        if sub == 'mestre':
            W, H = w, h
            prev = []
            for i in range(n):
                c = im.crop((i * W, 0, (i + 1) * W, H)).resize((W // 2, H // 2), Image.LANCZOS)
                arr = np.array(c); arr[:, :, 3] = np.where(arr[:, :, 3] >= 128, 255, 0); prev.append(Image.fromarray(arr))
            os.makedirs(f'{OUT}/previa_gif/{fam}', exist_ok=True)
            prev[0].save(f'{OUT}/previa_gif/{fam}/{base}.gif', save_all=True, append_images=prev[1:], duration=integ['duracoes_ms'], loop=0, disposal=2)
    return {'estado': 'aprovado', 'origem': integ['origem'], 'quadros': n, 'duracoes_ms': integ['duracoes_ms'],
            'arquivo_mestre': f'mestre/{fam}/{base}.png', 'arquivo_jogo': f'jogo_64/{fam}/{base}.png', 'arquivo_hd': f'hd_128/{fam}/{base}.png',
            'pixels_soltos_removidos': integ.get('pixels_soltos_removidos', 0), 'integrada': True, 'validacao_jogavel': integ['validacao_jogavel']}


def process():
    os.makedirs(OUT, exist_ok=True)
    meta = {'versao': 2, 'corpo_mestre_px': MASTER_BODY, 'corpo_jogo_px': GAME_BODY, 'corpo_hd_px': HD_BODY, 'direcoes': DIRS, 'familias': {}}
    report = []
    data = {}
    # 1) carrega, limpa, mede, escala
    for fam, table in FAMILIES.items():
        data[fam] = {}
        for d in DIRS:
            src = table.get(d)
            if src is None or src.startswith('espelho:'):
                continue
            frames, durs = load(src)
            cleaned, removed = [], 0
            for a in frames:
                c, r = clean(a)
                cleaned.append(c); removed += r
            fx, base, top = feet(cleaned[0])
            body = base - top + 1
            area = float(np.median([(c[:, :, 3] > 0).sum() for c in cleaned]))
            if fam == 'parado':
                s = MASTER_BODY / body                      # o "parado" define o tamanho de referência
                REF_AREA.append(area * s * s)
            else:
                s = math.sqrt(np.mean(REF_AREA) / area) * POSE[fam]   # mesma área de corpo que o parado
            scaled = scale_frames(cleaned, s)
            data[fam][d] = dict(frames=scaled, durs=durs, pivot=(fx * s, base * s), src=src,
                                state='aprovado' if src.startswith('DIR-') else 'variante', removed=removed, scale=s)
            report.append(f'{fam:14s} {d:3s} {src:48s} quadros={len(frames):2d} corpo={body:4d}px area={int(area)} escala={s:.3f} pixels_soltos_removidos={removed}')
        # espelhos
        for d in DIRS:
            src = table.get(d)
            if src and src.startswith('espelho:'):
                o = data[fam][src.split(':')[1]]
                fr = [a[:, ::-1].copy() for a in o['frames']]
                w = o['frames'][0].shape[1]
                data[fam][d] = dict(frames=fr, durs=o['durs'], pivot=(w - 1 - o['pivot'][0], o['pivot'][1]), src=o['src'] + ' (espelhado)',
                                    state='espelhado_provisorio', removed=0, scale=o['scale'])
                report.append(f'{fam:14s} {d:3s} espelho de {src.split(":")[1]} (provisório)')

    # 2) quadro comum por família, alinhado pelos pés
    for fam in FAMILIES:
        left = right = up = down = 0
        for d, e in data[fam].items():
            px, py = e['pivot']
            for a in e['frames']:
                ys, xs = np.nonzero(a[:, :, 3])
                if len(xs) == 0:
                    continue
                left = max(left, px - xs.min()); right = max(right, xs.max() - px)
                up = max(up, py - ys.min()); down = max(down, ys.max() - py)
        half = math.ceil(max(left, right) + 4)
        W = int(math.ceil(2 * half / 8) * 8)
        H = int(math.ceil((up + down + 10) / 8) * 8)
        piv = (W // 2, int(math.ceil(up + 4)))
        fam_meta = {'quadro_mestre': [W, H], 'pe_mestre': list(piv), 'quadro_jogo': [W * GAME_BODY // MASTER_BODY, H * GAME_BODY // MASTER_BODY],
                    'pe_jogo': [piv[0] * GAME_BODY // MASTER_BODY, piv[1] * GAME_BODY // MASTER_BODY],
                    'quadro_hd': [W * HD_BODY // MASTER_BODY, H * HD_BODY // MASTER_BODY],
                    'pe_hd': [piv[0] * HD_BODY // MASTER_BODY, piv[1] * HD_BODY // MASTER_BODY], 'direcoes': {}}
        for d in DIRS:
            integ = INTEGRADAS.get(fam, {}).get(d)
            if integ is not None:
                fam_meta['direcoes'][d] = copiar_integrada(fam, d, integ, fam_meta)
                report.append(f'{fam:14s} {d:3s} {integ["origem"]:48s} INTEGRADA (folhas prontas, copiadas sem reprocessar)')
                continue
            e = data[fam].get(d)
            if e is None:
                fam_meta['direcoes'][d] = {'estado': 'faltando'}
                continue
            n = len(e['frames'])
            strip = Image.new('RGBA', (W * n, H), (0, 0, 0, 0))
            cells = []
            for i, a in enumerate(e['frames']):
                cell = Image.new('RGBA', (W, H), (0, 0, 0, 0))
                ox = int(round(piv[0] - e['pivot'][0])); oy = int(round(piv[1] - e['pivot'][1]))
                cell.alpha_composite(Image.fromarray(a), (ox, oy)) if (ox >= 0 and oy >= 0) else cell.paste(Image.fromarray(a), (ox, oy), Image.fromarray(a))
                cells.append(cell)
                strip.paste(cell, (i * W, 0))
            base = f'{fam}_{d}'
            for sub in ['mestre', 'jogo_64', 'hd_128', 'previa_gif']:
                os.makedirs(f'{OUT}/{sub}/{fam}', exist_ok=True)
            strip.save(f'{OUT}/mestre/{fam}/{base}.png')
            # versão de jogo
            gw, gh = fam_meta['quadro_jogo']
            gstrip = Image.new('RGBA', (gw * n, gh), (0, 0, 0, 0))
            for i, c in enumerate(cells):
                g = np.array(c.resize((gw, gh), Image.LANCZOS))
                g[:, :, 3] = np.where(g[:, :, 3] >= 128, 255, 0); g[g[:, :, 3] == 0] = 0
                gstrip.paste(Image.fromarray(g), (i * gw, 0))
            gstrip.save(f'{OUT}/jogo_64/{fam}/{base}.png')
            hw, hh = fam_meta['quadro_hd']
            hstrip = Image.new('RGBA', (hw * n, hh), (0, 0, 0, 0))
            for i, c in enumerate(cells):
                g = np.array(c.resize((hw, hh), Image.LANCZOS))
                g[:, :, 3] = np.where(g[:, :, 3] >= 128, 255, 0); g[g[:, :, 3] == 0] = 0
                hstrip.paste(Image.fromarray(g), (i * hw, 0))
            hstrip.save(f'{OUT}/hd_128/{fam}/{base}.png')
            # prévia GIF (mestre reduzido à metade, fundo transparente)
            prev = [c.resize((W // 2, H // 2), Image.LANCZOS) for c in cells]
            pal = []
            for p in prev:
                q = p.copy(); arr = np.array(q); arr[:, :, 3] = np.where(arr[:, :, 3] >= 128, 255, 0); pal.append(Image.fromarray(arr))
            pal[0].save(f'{OUT}/previa_gif/{fam}/{base}.gif', save_all=True, append_images=pal[1:], duration=e['durs'], loop=0, disposal=2)
            fam_meta['direcoes'][d] = {'estado': e['state'], 'origem': e['src'], 'quadros': n, 'duracoes_ms': e['durs'],
                                       'arquivo_mestre': f'mestre/{fam}/{base}.png', 'arquivo_jogo': f'jogo_64/{fam}/{base}.png', 'arquivo_hd': f'hd_128/{fam}/{base}.png',
                                       'pixels_soltos_removidos': e['removed']}
        for d, alts in PILOTOS.get(fam, {}).items():
            if fam_meta['direcoes'].get(d, {}).get('estado', 'faltando') == 'faltando':
                raise SystemExit(f'piloto {fam}/{d}: a direção oficial precisa existir')
            for versao, integ in alts.items():
                alt = copiar_integrada(fam, d, integ, fam_meta, sufixo=f'_{versao}')
                alt['estado'] = 'piloto'
                fam_meta['direcoes'][d].setdefault('alternativas', {})[versao] = alt
                report.append(f'{fam:14s} {d:3s} {integ["origem"]:48s} PILOTO {versao} (alternativa; a oficial continua)')
        meta['familias'][fam] = fam_meta
    json.dump(meta, open(f'{OUT}/sprites.json', 'w'), ensure_ascii=False, indent=1)
    open(f'{OUT}/relatorio_processamento.txt', 'w').write('\n'.join(report) + '\n')
    return meta, data


if __name__ == '__main__':
    meta, data = process()
    for fam, m in meta['familias'].items():
        st = {d: v['estado'][:4] for d, v in m['direcoes'].items()}
        print(fam, m['quadro_mestre'], m['quadro_jogo'], st)
