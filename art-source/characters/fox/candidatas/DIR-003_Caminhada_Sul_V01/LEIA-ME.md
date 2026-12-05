# DIR-003 Caminhada Sul V01 — candidata
05/12/2026 | ChatGPT | Etapa 20/37

Igor autorizou produção individual Caminhada Sul V01, etapa 20/37. Candidata frontal 8 quadros 110ms (880ms), original RGBA 1536×1024 4×2, 54,84% alfa zero, um componente alfa≥128 por quadro, margens livres, pixels quase pretos 9285–10107, inspeção verde/branco sem retângulo evidente. GIF com máscaras e duração conferidas. Oito hashes distintos porém poses neutras Q1/Q5 quase idênticas (diferença de 327 pixels na máscara); alternância aparece nas duas fileiras, verificar fluidez e possível pausa no ciclo. Aguardando aprovação visual; padronização e alertas Adendo 005 após aprovação. 20/37 produzidas, 19 aprovadas; 7/8 caminhadas aprovadas. Nenhum ativo alterado. Próxima Corrida Norte V02 após aprovação da Sul e autorização individual.

## Referências próprias
- art-source/characters/fox/mestre/parado/parado_S.png (Q1)
- art-source/characters/fox/backup_original_2026-12-04/DIR-001/Model_sheet_V02_candidato_70.png (frontal inferior esquerda)
- art-source/characters/fox/candidatas/DIR-003_Caminhada_Sudoeste_V05/ (estilo, não direção)
- PR-CONT-001, QA-LAB-002, Adendo 005. Base 6250782.

## Arquivos
- original_V01.png preservado sem alteração.
- GIF: recortes 384×512, alfa binário ≥128, ordem linha a linha, oito quadros 110ms, loop; máscaras idênticas à fonte limiarizada.
- QA_original.json, QA_verde.png e QA_branco.png: métricas e evidências. Sem padronização definitiva nem medição de área em tamanho de jogo nesta etapa.

## Prompt completo (geração integrada)
Create original Project Rebirth fox RPG sprite sheet DIR-003 Caminhada Sul V01. Reference 1 is actual South Idle: match exactly frontal face, brown eyes, triangular black nose, white muzzle, orange cheek tufts, two pointed ears, short forelock, gray cape gold trim circular gold brooch, cream sleeves, leather gloves, diagonal strap, golden belt buckle, dark gray trousers, brown boots with gold trim, visible shoulder bedroll ends, pouch on viewer left and single white-tipped tail on viewer right. Reference 2 approved Model Sheet V02 bottom left frontal pose, proportions and identity. Reference 3 approved Southwest walk only for art style and gait, NOT camera direction. Fixed straight-on front view facing bottom of screen, no diagonal or rotation. Exactly 8 full-body individually drawn poses 4 columns × 2 rows, equal cells, transparent gutters, wide landscape 1536x1024. First row clearly viewer-left boot moves forward, opposite right arm swings forward, then passing/contact; second row viewer-right boot moves forward, opposite left arm swings forward, passing/contact, seamless repeat. Draw each pose independently, no mirror, no duplicated frames, keep asymmetric pouch and tail on same side. Natural WALK not run or march; clear alternate feet, subtle vertical bob, slightly moving cape/tail. Match dark fine outline, warm restrained colors, textured pixel art, robust chibi body, no glow, no overbright saturation. Real transparent RGBA background, no shadow, no haze, no floor, no black rectangle, no text, no frame borders. All sprites completely contained with generous margins.


## Aprovação visual e entrega padronizada — 05/12/2026
Igor aprovou visualmente Sul V01 em 05/12/2026. Padronização uniforme 0,60, 8×110ms, 880ms; mestre 232×288 pivô (116,270), HD 116×144 (58,135), jogo 58×72 (29,67). Alfa duro, um componente por quadro, zero pixels soltos removidos nas três escalas, sem recorte; fundo verde/branco inspecionado. Pixels quase pretos: original 9285–10107, mestre 3387–3655, HD 827–909, jogo 198–231; sem retângulo visível. Área média jogo 1703 vs mediana 1698,25 (+0,28%), altura Q1 65 vs 65 (0%), sem alerta Adendo 005. Sete direções ativas conferidas por hash ou igualdade RGBA no head 6a189bc. Base y=66, centro horizontal 28,61–29,00. Q1/Q5 quase idênticos visualmente, testar possível pausa, alternância e transições idle/caminhada/corrida S, SO/S/SE. 20/37 aprovadas visualmente, 8/8 caminhadas; integração Sul e validação jogável pendentes. Claude integra exclusivamente caminhada.S via INTEGRADAS, preserva variante anterior e demais ativos, confere catálogo e CI. Próxima Corrida Norte V02 após autorização, com reteste registrado no commit 6250782.

Método: recorte por célula, alfa≥128, escala uniforme nearest-neighbor, centro das orelhas no eixo e base y=269 no mestre; redução 1/2 e 1/4. Sem redesenho ou espelho. QA_padronizacao.json e evidências QA_padronizado_verde/branco.png. catalogo_patch.json é entrada a aplicar na integração, não estado ativo. Original e GIF intactos. Changelog a atualizar após integração.
