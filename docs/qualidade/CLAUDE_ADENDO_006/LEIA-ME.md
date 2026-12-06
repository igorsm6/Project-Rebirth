# Handoff técnico — Adendo 006 | 06/12/2026
Estado: autorizado preparo do pacote; seis candidatas aprovadas visualmente, integração experimental e QA jogável pendentes. Roadmap 35/43 (historicamente 29/37 + 6). Não confundir aprovação visual com jogável.
Base main 2f1c1aa295a972336c5467e0a8b65e9157391c6c; snapshot candidatos 3686285e090f83dd5c6f8156bea446653c7d44ef (PR #3). Conferir main e PR recentes antes de aplicar. Não sobrescrever trabalho paralelo.
## Escopo
Cinco corridas L V02, NE V03, NO V03, O V02, SO V02; piloto ataque_leve.S V02; testes de velocidade da esquiva sem substituir arte. Manter idle/caminhada 8/8, corrida N/S/SE e demais ataques intactos, preservar GD-028 e originais. DIR-007 permanece bloqueada.
## Inventário
- art-source/characters/fox/candidatas/DIR-004_Corrida_Leste_V02 (15 arquivos; ver manifesto)
- art-source/characters/fox/candidatas/DIR-004_Corrida_Nordeste_V03 (16 arquivos; ver manifesto)
- art-source/characters/fox/candidatas/DIR-004_Corrida_Noroeste_V03 (16 arquivos; ver manifesto)
- art-source/characters/fox/candidatas/DIR-004_Corrida_Oeste_V02 (15 arquivos; ver manifesto)
- art-source/characters/fox/candidatas/DIR-004_Corrida_Sudoeste_V02 (15 arquivos; ver manifesto)
- art-source/characters/fox/candidatas/DIR-006_Ataque_Leve_Sul_V02 (15 arquivos; ver manifesto)
## Integração
Conferir README/AGENTS, STATUS, PROTOCOLO, ROADMAP_DIR_R01, QA-LAB-001/002, QA-INTEGRIDADE-001 e instruções de cada candidata. Manifesto JSON fixa paths, bytes e SHA Git do snapshot. Verificar hashes, abrir PNG/GIF integralmente, quadros distintos, alfa, margens, componentes, pivôs e máscaras. Usar INTEGRADAS em tools/sprites/processar_sprites.py e catálogo game/content/animations/fox.json; copiar folhas sem redimensionamento adicional. 12×80ms corrida (960ms, loop), 16×80ms ataque (1280ms, sem loop). Corrida jogo 70×74 pivô 35,67; HD 140×148 pivô 70,134; ataque jogo 82×72 pivô 41,67; HD 164×144 pivô 82,134. Guardar baseline e permitir voltar a ela por seletor A/B ou build separado. Não promover automaticamente.
## QA corrida
Comparar em 64/128 e em movimento; verificar capa, mochila, focinho, proporção, alternância, contatos e voo, loop Q12→1, transições idle/walk/run, mudança direção. Atenção L Q4–5; NE Q2–4/Q8 (direita avança); NO alternância e braço esquerdo; O Q1/5/9; SO Q1/5/10/11. NE área −18,87% (comparativo seis outras; recalcular sete), SO −13,99% (próxima do limiar). Adendo 005: investigar área >15% ou altura Q1 >8%, sem ampliar automaticamente. Preservar velocidades 62/120 px/s atuais.
## QA esquiva
Presets 600/800/923 ms (1/0,75/0,65× relativos à velocidade atual), 80 px, curva existente, cancelamento 80% como controle; sincronizar playback, deslocamento e recuperação. Testar todas direções, teclado/controle, cancelamento e repetição, medir duração/distância/FPS sem cancelamento e separadamente com cancelamento. Atualizar rótulos e hotkeys do Lab (hoje 500/600/700 ms) apenas no cenário de teste. Não escolher valor definitivo.
## QA ataque leve Sul
V01 baseline; V02 com 0/4/8 px reais em direção Sul, impulso Q10–12, sem retorno à posição inicial. O código LocomotionTuning.AttackLunge já usa 6 px compartilhados entre ataques; preservar esse baseline e isolar parâmetros experimentais do leve Sul, não alterar pesado nem outras direções. Verificar implementação da curva de avanço atual antes de modificar; movimento físico, não offset visual; colisão, ausência de teleporte, repetição, buffer, recuperação, controle, normalização de direção e ausência de deslizamento. Se o Lab não tiver colisão física, registrar limitação e montar teste controlado antes de concluir. Não inventar hitboxes ou mudar dano. Comparar V01 6 px com V02 0/4/8; testar combinações independentes das velocidades da esquiva.
## Entrega do Claude
Executar dotnet test ProjectRebirth.sln, CI, smoke test e exportação Windows; registrar commit, resultado real, link do artefato, capturas e tabela de casos com esperado/observado/aprovado/pendente. Regressão: hashes dos ativos fora do escopo; idle/caminhada, corrida N/S/SE, demais ataques, controle e transições. Se falhar, preservar baseline e reportar. Entregar build de teste a Igor para aprovação jogável; só depois decidir velocidade, distância e expansão do piloto. Não iniciar DIR-007 nem novas direções sem aprovação.
