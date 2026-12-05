# Registro de mudanças

## 0.0.3 — Esquiva mais rápida (05/12/2026)
- Teste do Igor no .exe: a esquiva estava lenta e travada. Os GIFs da esquiva duram 1280–1600 ms; agora a animação toca acelerada (todos os quadros, sem pular) para durar **560 ms**, e a distância subiu de 72 para 80 px.
- Animation Lab: novo controle "Duração" da esquiva (300–1600 ms) para ajustar ao vivo; o painel mostra a velocidade de reprodução. Distância da esquiva agora aparece em px (antes dizia px/s por engano).
- Ajuste de jogabilidade em teste, não decisão de arte; valores finais dependem da validação do Igor.

## 0.0.2 — DIR-002 Idle Nordeste V01 (05/12/2026)
- Arte: integrado o **parado Nordeste** (DIR-002 Idle Nordeste V01, DIR-R01), 8 quadros de 150 ms (loop de 1200 ms), no quadro e pivô atuais da família (mestre 192×280, jogo 48×70, HD 96×140). Aprovado visualmente; **validação jogável no Animation Lab pendente** (`validacao_jogavel: "pendente"` no `fox.json`).
- Os demais 42 sprites e o restante do catálogo ficaram idênticos (conferido pixel a pixel).
- `processar_sprites.py`: novo bloco `INTEGRADAS` — direções que chegam já padronizadas são copiadas sem reprocessar, com conferência de tamanho do quadro e alfa duro, e não alteram o quadro comum nem a escala das outras famílias. GIF original, folhas e LEIA-ME guardados em `art-source/characters/fox/integradas/DIR-002_Idle_Nordeste_V01/`.
- Testes: catálogo com 43/48; parado NE sem fallback; transição caminhada NE → parado NE; fallback agora verificado no parado Noroeste.
- **Correção do .exe que não abria:** faltava `game/Rebirth.Game.sln`, então a exportação saía sem o código C# e o jogo fechava ao iniciar. Agora o CI roda o teste no jogo exportado e falha se a pasta de dados do C# não vier junto.
- Lab/CI: prints do parado N, NE e L; LEIA-ME junto do .exe.

## 0.0.1 — Animation Lab (04/12/2026)
- Fundação mínima: solução com `Rebirth.Domain` (sem Godot) e testes xUnit; projeto Godot `Rebirth.Game`; CI com testes, Lab rodando com prints e .exe para Windows.
- Domínio: oito direções, catálogo de animações com fallback para a direção vizinha, máquina de estados de locomoção (parado, caminhada, corrida, esquiva, ataque leve e pesado).
- Animation Lab: modos Jogar e Inspecionar, velocidades ajustáveis, grade, pés, contorno do quadro, comparação 64 px × HD e matriz das 48 animações.
- Arte: 42 de 48 animações da raposa padronizadas a partir do backup (escala, pés, limpeza); 6 faltando e 3 famílias marcadas para regeneração (DIR-R01).
