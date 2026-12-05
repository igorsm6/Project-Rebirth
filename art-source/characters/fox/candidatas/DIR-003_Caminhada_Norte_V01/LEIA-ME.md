# DIR-003 Caminhada Norte V01 — candidata
05/12/2026 | ChatGPT | Etapa 19/37 | aprovação inicial por Igor; aprovação visual pendente.

Igor autorizou a produção individual DIR-003 Caminhada Norte V01; candidata com 8 quadros renderizados distintos, sem espelho aplicado, 110 ms cada (880 ms). Primeira tentativa preservada e descartada por falta de alternância e névoa alfa; segunda corrige a perna oposta. Original RGBA 1536×1024, 4×2, 61,5% alfa zero; um componente por quadro em alfa≥128, pixels quase pretos 8654–9084, margens livres, GIF com máscaras conferidas. Aguardar aprovação visual; padronização nas três escalas, alertas de área/altura e validação jogável pendentes. 19/37 produzidas, 18 aprovadas; 6/8 caminhadas aprovadas. Nenhum ativo alterado; próximos S e Corrida Norte V02 somente após autorização.

## Referências próprias do projeto
- `art-source/characters/fox/backup_original_2026-12-04/DIR-001/Model_sheet_V02_candidato_70.png` (vista traseira obrigatória).
- `art-source/characters/fox/mestre/parado/parado_N.png` (quadro 1, recorte).
- `art-source/characters/fox/candidatas/DIR-003_Caminhada_Nordeste_V01/QA_verde.png` (estilo, não direção).
- PR-CONT-001, QA-LAB-002, Adendo 005. Base a24d347.

## Arquivos e testes
- tentativa_01.png: fonte bruta não selecionada: mesma perna em ambas as fileiras e névoa alfa.
- original_V01.png: segunda tentativa selecionada para avaliação, preservada sem alteração.
- GIF: corte 384×512 por célula, alfa binário ≥128, 8×110 ms, loop infinito, ordem linha a linha; máscaras do GIF idênticas ao alfa limiarizado da fonte em todos os quadros.
- QA_original.json: métricas, hashes de quadro, componentes e margens. QA_verde.png / QA_branco.png: inspeção visual em fundos contrastantes, sem retângulo evidente.
- A alternância melhora na segunda fileira, mas continuidade 4→5 e 8→1, balanço vertical e transições Idle N/corrida N e NE/N/NO ainda precisam da revisão visual e Lab. Não afirmar que hash distinto comprova cinemática perfeita. Não há padronização definitiva nem medição de proporção em 64px nesta etapa.

## Prompts completos (geração de imagem integrada)
### Tentativa 1
Create the Project Rebirth original fox RPG sprite sheet, DIR-003 Walking North V01. Reference 1 is the approved model sheet: use ONLY top-left straight rear pose as exact identity. Reference 2 is the actual North idle sprite, match this character's broad head, two tall orange ears seen from back, orange cheek tufts, broad brown bedroll backpack with central gold square buckle, charcoal gray cloak with ochre gold trim, cream sleeves, brown gloves and brown boots, gray trousers, ONE orange tail with cream-white tip. Reference 3 gives the already-approved adjacent Northeast walking art style and restrained coloring, not direction. DRAW EXACTLY EIGHT genuine sequential walking poses in a 4-column by 2-row grid, evenly spaced, each with full body and transparent gutters. Camera fixed straight from behind, moving up screen, no face or muzzle visible, no diagonal, no rotation. Preserve stout body, same scale and visual style as model; hand-painted detailed pixel-art RPG sprite, warm muted colors, dark crisp outlines, no bright glow. Gait: frame 1 left forward right back, 2 weight on left right toe off, 3 right foot lifts passes left, 4 right swings forward, 5 right forward left back, 6 weight on right left toe off, 7 left passes right, 8 left swings forward into frame 1. Opposite arm swings, subtle cape and tail secondary motion, no hopping. Clear alternating boot positions from back, not repeated identical poses or mirrored generated cells. Keep backpack broad, head centered, feet stable. Actual transparent RGBA background everywhere, no black rectangle, no ground, no shadows, no labels, no borders. Landscape 1536x1024, exactly 8 sprites.

### Tentativa 2
Edit this original Project Rebirth rear-view sprite sheet. Critical correction ONLY the bottom four sprites (frames 5-8): draw the opposite half of the walking gait, with the LEFT boot (viewer left) clearly lifted and sole visible toward camera in frames 6-7, LEFT arm swinging forward (partly hidden by cape), RIGHT arm swinging visibly back. In frame 5 left foot far back and right foot planted farther ahead; frame 8 left foot returns toward ground. Preserve top four sprites, exact original art style, all head shapes, backpack, centered straight rear view, single orange white tail, palette and grid. Do not mirror images. Do not change the character identity. Transparent alpha background, no visible shadows, no ground, no text. Exactly 4 columns x 2 rows.
