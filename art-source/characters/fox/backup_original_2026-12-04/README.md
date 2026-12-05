# Backup artístico original — Project Rebirth (04/12/2026)

Cópia byte a byte de `Project_Rebirth_Backup_Sprites.zip` (75 GIFs/PNGs + catálogo visual, inventário e LEIA-ME), adicionada ao Git em 05/12/2026 a pedido do Igor para não depender só da pasta privada.

- `DIR-001/Model_sheet_V02_candidato_70.png` — **Model Sheet V02, referência visual obrigatória da raposa** (GDD Master).
- `DIR-002` a `DIR-007` — GIFs de onde saíram os sprites atuais (ver `origem` em `game/content/animations/fox.json` e `tools/sprites/processar_sprites.py`, que lê esta estrutura).
- `Revisao_e_variantes/` — variantes e arquivos sem identificação segura, guardados para não perder material.
- `Inventario.csv` — nome original, formato, quadros, dimensões e SHA256 de cada arquivo (conferidos na cópia: todos batem).
- `LEIA-ME.txt` e `Catalogo_visual.jpg` — do pacote original.

Nada aqui foi redesenhado, reprocessado ou renomeado. As pastas DIR agrupam correspondências prováveis e não certificam aprovação individual (ver LEIA-ME.txt). Conteúdo autoral do projeto; não incluir aqui referências de terceiros nem conversas privadas.

Para reprocessar: `python3 tools/sprites/processar_sprites.py SAIDA art-source/characters/fox/backup_original_2026-12-04`.
