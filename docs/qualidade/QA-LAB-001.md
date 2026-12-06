# QA-LAB-001 — Primeiro teste humano Windows
05/12/2026. Igor confirmou que o Animation Lab abriu e jogou no Windows; gravação de 49,73 s preservada privadamente. Feedback: animação da rolagem visualmente legal, mas lenta, travada e pouco fluida. Não constitui aprovação definitiva de NE ou demais animações. Catálogo observado: esquiva 16 quadros, NE/N/NO 1280ms; SE/SO 1440ms; L/O 1600ms; S ausente; espelhos provisórios L/SO. Hipótese: duração e bloqueio de estado; investigar código e deslocamento antes de concluir causa. Proposta de teste, não decisão de balanceamento: duração total 0,45–0,65s, comparação 0,50/0,60/0,70s, sincronizar avanço com poses, recuperar controle rapidamente; preservar fonte e não alterar outras famílias. Claude deve revisar estado, input buffer, transições e velocidade; medir tempo efetivo, distância, FPS e resposta, testar todas direções disponíveis, manter modo inspeção original; validar com Igor. Arte de esquiva continua na fila DIR-R01. Não publicar gravação privada no Git público.

## Investigação técnica — Claude, 05/12/2026 (commits fed5215 e f09d0f3; CI 47484596652)
Status: **integrada e testada automaticamente**; aprovação jogável pendente (Igor).

| Ponto | Antes | Agora |
|---|---|---|
| 1. Duração do estado | igual ao GIF inteiro: 1280 ms (N/NE/NO), 1440 ms (SE/SO), 1600 ms (L/O) | `DodgeDurationMs`, padrão 600 ms; a animação toca acelerada (2,1–2,7×), todos os 16 quadros, sem pular e sem alterar GIFs |
| 2. Sincronia animação × deslocamento | deslocamento pela curva de progresso do próprio clipe | mantido: deslocamento preso ao progresso da animação (curva que sai rápido e desacelera), então pose e avanço continuam juntos em qualquer duração |
| 3. Velocidade e distância | 72 px em 1,3–1,6 s (≈ 45–55 px/s, mais lenta que a corrida de 120 px/s) | 80 px em 0,6 s (≈ 133 px/s médio, pico no início) |
| 4. Bloqueio de comandos | direção e comandos travados até o fim; botão apertado guardado por 300 ms | mesmo buffer de 300 ms; travado só até 80% da esquiva |
| 5. Recuperação/transição | só no último quadro | a partir de 80% (`DodgeCancelAt`): direcional sai andando/correndo e comando guardado começa na hora; sem direcional, vai até o fim |
| 6. Responsividade do input | leitura por quadro de render (`_Process`), esquiva começa no mesmo quadro do botão | sem mudança: não era a causa |

Medição no motor (Godot, teste automático): **603 ms, 80 px** para alvo de 600 ms/80 px. O Lab mostra a medição de cada esquiva (ms, px, FPS).

Teste A/B para o Igor: no modo Jogar, teclas/botões **1 = 0,50 s, 2 = 0,60 s, 3 = 0,70 s**; o controle "Duração" permite outros valores (300–1600 ms). Testar todas as direções disponíveis (S ausente usa a vizinha; L e SO são espelhos provisórios). O modo Inspecionar continua no tempo original dos GIFs.

Limitações: o FPS do Lab no Windows ainda não foi medido pelo Igor (aparece no painel após cada esquiva). Um quadro a cada ~37 ms em 0,6 s pode parecer corrido demais se a arte nova tiver menos quadros; reavaliar quando a esquiva for regenerada (DIR-R01).

Próximo passo: Igor testa 1/2/3 e escolhe a duração; registrar a decisão em DECISOES.md e fixar o valor padrão.

## Retorno de Claude (relato encaminhado por Igor, 05/12/2026)
Causa relatada: bloqueio durante GIF 1,3–1,6s, distância 72px. Implementação relatada: 0,60s padrão, opções 0,50/0,60/0,70s, 16 quadros, avanço 80px com aceleração inicial e desaceleração, retorno de movimento a partir de 80%, ataque em buffer executado conforme transição. Medição relatada 603ms/80px e 39 testes passaram. Aguardar verificação humana de Igor; não encerrar QA. Não afirmar validação Windows do novo build.

## Feedback Claude — consistência da esquiva (05/12/2026)
SE/L/NE/N/NO elevam 8–13px em jogo nos quadros 8–12 segundo Claude; Oeste rente ao chão. N V02 59px vs NE/NO 63–65px; NO V05 8–9 semelhantes. Proposta usar Oeste como referência de contato com chão, sem alterações até aprovação do Igor; distinguir pivô/alinhamento de salto real. CI comparativo 8 direções implementado por Claude (f87c1f9); verificar execução. Sul e caminhada Oeste aguardavam aviso de integração segundo Claude; verificar estado atual. QA aberto.

## Decisões Igor (05/12/2026)
Aprovado teste A/B de rolagem rente ao chão versus elevação atual, sem decisão sobre padrão final. Claude: comparar mesmas direções, mesma duração 600ms, distância 80px, curva e recuperação 80%; variar apenas ancoragem vertical visual, preservar originais, colisão e mecânica. Alternativas reversíveis no Lab, registrar capturas, altura por quadro e preferência do Igor. Não mudar padrão definitivo até aprovação. Autorizada integração Esquiva Sul e Caminhada Oeste caso pendentes; verificar catálogo primeiro. Comparativos automáticos aprovados, verificar CI. SO V01 aprovada visualmente, integrar separadamente; QA permanece aberto.


## Reteste jogável 06/12/2026 — v0.0.27 (Igor)
Idle e caminhada: aprovação jogável explícita das famílias, preservar 8/8 de cada. Corrida: L, NE, NO, O e SO divergem da caminhada correspondente (capa mais escura, mochila diferente e outros detalhes); preservar N, S, SE sem nova intervenção enquanto não apontado problema. Esquiva: arte aprovada, velocidade excessiva; Igor sugere testar 0,75× e 0,65× do padrão atual. Se aplicado à duração total de 600ms, alternativas ≈800ms e 923ms, conservar distância 80px e curva, sincronizar animação/movimento/recuperação; comparar com baseline 600ms, sem adotar automaticamente. Ataque leve: arte considerada muito boa, mas família não aprovada definitivamente em movimento por rigidez corporal; deseja pequenos movimentos de pernas, tronco, braço livre e impulso/passo curto para frente, com peso e recuperação, referência funcional de Stardew Valley (não copiar sprites). Distinguir pose desenhada de deslocamento real: evitar simples translação do sprite ou salto exagerado. Proposta: protótipo original em uma direção (Sul), 16 poses, timing histórico como controle, avaliar antecipação, impacto, recuperação, resposta a input, colisão e diferenças entre ataque leve/pesado. Claude avalia alternativa de deslocamento opcional 0/4/8px com colisão, sem alteração definitiva antes de decisão. Três vídeos privados analisados por amostragem (92,47s, 17s, 16,97s), não publicar. QA-LAB-001/002 permanecem abertos; DIR-007 aguarda validação. Proposta de adendo de escopo: cinco corridas e piloto de ataque, demais direções de ataque somente após piloto aprovado; 29/37 histórico mantido até aprovação formal do novo roadmap. Nenhum ativo ou mecânica alterado.


## Adendo 006 — refinamento aprovado (06/12/2026)
Igor aprova cinco corridas (L, NE, NO, O, SO), testes de esquiva 1,00×/0,75×/0,65×, e piloto Sul ataque leve com movimento corporal genuíno e avanço real direcional. Preservar idle/caminhada e arte de esquiva, demais corridas e ativos. Roadmap histórico 29/37; acrescentar seis entregas de revisão (5 corridas + 1 piloto), total 43, 29 aprovações históricas; demais ataques condicionados à validação do piloto. Claude prepara opções reversíveis de velocidade e avanço 0/4/8 px, sem fixar valores finais; ChatGPT produz piloto DIR-006 Sul V02, 16 quadros, referência idle/caminhada/ataque Sul aprovado; aprovação visual e integração separadas. DIR-007 permanece bloqueada até QA jogável.
