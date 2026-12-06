# QA-LAB-002 — Consistência visual da caminhada lateral
05/12/2026 — Igor observou em vídeo de 18,33s que a raposa muda visualmente ao caminhar Leste/Oeste em comparação com idle. Caminhada frontal Sul pode permanecer por enquanto. Capturas mostram focinho mais curto, olhos maiores, traço mais grosso e mudança de silhueta; diagnóstico preliminar de inconsistência de desenho, não apenas escala. Catálogo: idle Leste_65.gif e Oeste_27.gif; caminhada Leste_52.gif e Oeste_48.gif, 8 quadros, 110/120ms respectivamente. Proposta: refazer L e O independentemente, Model Sheet V02 e quadro idle correspondente como identidade, sem espelhar, 8 quadros cada; comparar transições idle/caminhada/corrida e os dois lados em 64/128px. Não alterar Sul nem demais direções. Adendo 002 proposto: DIR-R01 de 29 para 31 direções, após concluir caminhada NO; aprovação de Igor pendente. Não publicar vídeo privado. Nenhum asset ativo alterado.

## Aprovação de escopo — 05/12/2026
Igor aprovou Adendo 002 (31 direções). Corrigir L/O, preservar Sul, Model Sheet V02 obrigatório. Ainda não produzido nem integrado; QA permanece aberto até avaliação visual e teste jogável.

## Evidência adicional — quadro comparativo enviado por Igor
![Comparativo idle, caminhada e corrida](evidencias/QA-LAB-002_comparativo.webp)
Quadro evidencia mudança de focinho, olhos, contorno e textura principalmente L/O e também diferenças em diagonais. Não é catálogo atual (NO idle e N corrida ausentes na imagem); usar como evidência histórica. Preservar Sul; outras direções apenas observar, sem ampliar escopo sem aprovação. Comparar o novo L/O com o idle correspondente e Model Sheet V02.

## Integração técnica da Caminhada Leste V01 — Claude, 05/12/2026
Integrada (CHANGELOG 0.0.7). Quadro comparativo HD, mesma linha de chão: ![Idle, caminhada V01, caminhada antiga e corrida L](evidencias/QA-LAB-002_leste_quadros_hd.png)
Observações técnicas (avaliação artística é do Igor): caminhada V01 próxima do idle L em focinho longo, contorno fino, mangas brancas e proporção; centro horizontal estável (variação ≈ 1 px em 64 px) e alinhado ao idle; pés no pivô. A corrida L segue no estilo antigo (contorno grosso, focinho curto, cabeça maior), então a mudança de identidade passou para a transição caminhada → corrida. Prints da sequência Idle → Caminhada → Corrida no ramo `ci-prints` (transicao_L_*). Validação jogável pendente.

## Entrega visual — 05/12/2026
Leste V01 e Oeste V01 foram aprovadas visualmente e padronizadas. Integração e comparação humana ainda pendentes; testar alternância L/O, idle→walk→run, 64/128px, focinho/olhos/corpo/contornos, pés e fluidez; preservar Sul. Não fechar QA até Igor validar.

## Novo teste humano — diagonais (05/12/2026)
Igor relatou discre­pância forte nas caminhadas diagonais direita/esquerda, demais direções podem permanecer. Gravação privada 36,5s revisada; amostras mostram caminhada frontal diagonal com focinho curto, olhos grandes e contorno grosso. Hipótese prioritária SE/SO; confirmar direção exata no Lab, sem ampliar escopo automaticamente. Proposta Adendo 003: adicionar caminhada SE e SO genuínas, 8 quadros cada, Model Sheet V02 e idle correspondente, DIR-R01 31→33 somente após aprovação. Preservar demais ativos, não publicar vídeo privado. Em paralelo NO esquiva V05 solicitada: quadros 8/9 cauda acompanhar quadril superior, rosto frontal não visível, anatomia compacta.

## Adendo 003 aprovado (05/12/2026)
Igor aprovou regenerar caminhadas Sudeste e Sudoeste, 8 quadros genuínos cada, sem espelhar, Model Sheet V02 e idle correspondente. DIR-R01 31→33; preservar todas as demais direções. Produção individual ainda requer autorização. QA-LAB-002 permanece aberto até teste jogável.

## Adendo 004 — decisão do Igor (05/12/2026)
Conforme STATUS.md commit 5014e14, uniformizar as oito caminhadas. Adicionar NE, N e S (8 quadros cada), total DIR-R01 36; manter SE/SO já planejadas e preservar L/NO/O aprovadas. A restrição histórica de preservar S intacta está revogada. Comparativo ci-prints/comparativo/caminhada.png evidencia diferença de focinho, contorno e silhueta. Model Sheet V02 e idle da direção como referência, sem espelho. Conferir as oito direções, escala, pivô, transições idle/caminhada/corrida; QA aberto. Nenhum ativo alterado.

## Caminhada SE V02 — aprovação visual (05/12/2026)
Padronizada e aprovada por Igor. Conferir identidade Idle SE / caminhada / corrida, ciclo e alternância de apoio no Lab. Integrar somente SE; demais direções preservadas. 4/8 caminhadas aprovadas no Adendo 004. QA aberto.

## Integração técnica da Caminhada Sudeste V02 — Claude, 05/12/2026
Integrada (CHANGELOG 0.0.16). ![Idle, caminhada V02, caminhada antiga e corrida SE](evidencias/QA-LAB-002_sudeste_quadros_hd.png)
Observações técnicas (avaliação artística é do Igor): V02 próxima do idle SE em cabeça, pelo, capa e proporção; centro estável e pés sobre a linha. A corrida SE V01 lê-se mais lateral, com focinho mais longo — o contraste passa para caminhada → corrida. Prints no `ci-prints`: transicao_SE_*, caminhada_giro_* e comparativo/caminhada*.png. Validação jogável pendente.

## Caminhada SO V04 — aprovação visual (05/12/2026)
Igor aprovou V04. 5/8 caminhadas aprovadas no Adendo 004. Folhas padronizadas, um componente por quadro, sem recorte, escala SE V02. Conferir apoios, loop e transições S–SO–O, idle/caminhada/corrida; integrar somente SO. QA aberto.

## Caminhada SO V05 — correção técnica e reaprovação (05/12/2026)
V04 bloqueada por retângulo opaco conectado. V05 reaprova a arte com alfa corrigido; RGB da fonte e quadros 1–7 preservados. Novo checklist: contagem de pixels RGB máximo <10, alfa≥128, por quadro; inspeção em verde/branco nas três escalas; comparação pixel a pixel dos não alterados; componentes e margens. Evidências QA_transparencia.json e PNGs na pasta candidata V05. Q8 mestre 3844→2356, HD 974→600, jogo 244→149. Um pixel isolado removido pós-redução jogo; sem recorte. Claude deve rever e integrar apenas SO. QA aberto.

## Adendo 005 — consistência de proporções (05/12/2026)
Igor aprovou Corrida Norte V02 após teste jogável e comparativo (área média −21%, 1425 vs 1800 px²). Manter V01 ativa até revisão. Comparar silhueta, mochila, traço, altura, ancoragem e transições com corridas NE/NO; alertas >15% área média ou >8% altura inicial, sempre investigar visualmente. Pequenas diferenças naturais aceitáveis. QA permanece aberto.

## Caminhada NE V01 — aprovação visual (05/12/2026)
Igor aprova V01; seis caminhadas aprovadas. Área média 1662,375 vs 1733 (−4,08%), altura 65 vs 66 (−1,52%); sem alertas; fundo verde/branco inspecionado, sem recorte, zero pixels soltos. Validar alternância, loop e transições N–NE–L, idle/caminhada/corrida no Lab. Integrar somente NE; QA aberto.

## Integração técnica da Caminhada Nordeste V01 — Claude, 05/12/2026
Integrada (CHANGELOG 0.0.20). ![Idle, caminhada V01, caminhada antiga e corrida NE](evidencias/QA-LAB-002_nordeste_quadros_hd.png)
Observações técnicas (avaliação artística é do Igor): V01 próxima do idle NE (cabelo, capa, mochila, proporção); pés na linha em todos os quadros; centro estável (≈ 1,6 px); sem alertas. A corrida NE do backup é mais lateral e de traço mais grosso. Prints no `ci-prints`: transicao_NE_*, caminhada_giro_NE_* e comparativo/caminhada*.png. Validação jogável pendente.


## Caminhada Norte V01 — aprovação visual (05/12/2026)
Igor aprovou visualmente Norte V01 em 05/12/2026. Padronização uniforme 0,60, 8×110ms, 880ms; mestre 232×288 pivô (116,270), HD 116×144 (58,135), jogo 58×72 (29,67). Alfa duro, zero componentes soltos removidos nas três escalas, um componente por quadro, sem recorte; fundo verde/branco inspecionado. Pixels quase pretos: original 8654–9084, mestre 3112–3265, HD 759–820, jogo 173–215; sem retângulo visível. Área média jogo 1535,25 vs mediana 1724,875 (−10,99%), altura Q1 65 vs 66 (−1,52%), sem alerta Adendo 005. Comparação contra as sete direções ativas no head fae4ea4, NE conferida pixel a pixel. Base dos pés y=66, centro horizontal 28,17–29,03; Q3 mais baixo, verificar balanço, transições 4→5 e 8→1, idle/caminhada/corrida N e giro NO/N/NE no Lab. 19/37 aprovadas visualmente, 7/8 caminhadas. Integração e validação jogável pendentes. Claude deve integrar só caminhada.N via INTEGRADAS, preservar Norte_47.gif e folhas anteriores, conferir catálogo e CI, sem alterar demais direções. Próxima Sul V01 mediante autorização individual.
QA aberto.

## Integração técnica da Caminhada Norte V01 — Claude, 05/12/2026
Integrada (CHANGELOG 0.0.21). ![Idle, caminhada V01, caminhada antiga e corrida N](evidencias/QA-LAB-002_norte_quadros_hd.png)
Observações técnicas (avaliação artística é do Igor): V01 com pés na linha em todos os quadros, centro estável (< 1 px), pernas alternando, sem alertas. Traço e porte iguais aos da corrida N V01; ambos mais estreitos que o idle N (backup). Prints no `ci-prints`: transicao_N_*, caminhada_giro_N_*. Validação jogável pendente.


## Reteste Corrida Norte V01 — 05/12/2026
05/12/2026 — Igor testou após a integração da Caminhada Norte V01 e relatou que a Corrida Norte V01 ainda está um pouco diferente. Gravação privada de 22,37s revisada por amostragem: percebe-se alteração de desenho da mochila/capa, textura e largura aparente na transição; sem nova medição de escala no vídeo. Mantém-se a revisão extraordinária V02 do Adendo 005, sem aumento do escopo. Acrescentar Caminhada Norte V01 integrada como referência de identidade e continuidade junto de Model Sheet V02, Idle N e corridas NE/NO. Preservar mecânica, 12 quadros genuínos, sem espelho, comparar transição idle/caminhada/corrida e alertas. V01 permanece ativa; produção V02 após autorização individual, após caminhada S na ordem atual. Não publicar vídeo privado. QA-LAB-002 aberto.


## Caminhada Sul V01 — aprovação visual (05/12/2026)
Igor aprovou visualmente Sul V01 em 05/12/2026. Padronização uniforme 0,60, 8×110ms, 880ms; mestre 232×288 pivô (116,270), HD 116×144 (58,135), jogo 58×72 (29,67). Alfa duro, um componente por quadro, zero pixels soltos removidos nas três escalas, sem recorte; fundo verde/branco inspecionado. Pixels quase pretos: original 9285–10107, mestre 3387–3655, HD 827–909, jogo 198–231; sem retângulo visível. Área média jogo 1703 vs mediana 1698,25 (+0,28%), altura Q1 65 vs 65 (0%), sem alerta Adendo 005. Sete direções ativas conferidas por hash ou igualdade RGBA no head 6a189bc. Base y=66, centro horizontal 28,61–29,00. Q1/Q5 quase idênticos visualmente, testar possível pausa, alternância e transições idle/caminhada/corrida S, SO/S/SE. 20/37 aprovadas visualmente, 8/8 caminhadas; integração Sul e validação jogável pendentes. Claude integra exclusivamente caminhada.S via INTEGRADAS, preserva variante anterior e demais ativos, confere catálogo e CI. Próxima Corrida Norte V02 após autorização, com reteste registrado no commit 6250782.
QA aberto até validação jogável.


## Corrida Norte V02 — aprovação visual (05/12/2026)
Igor aprovou visualmente Corrida Norte V02 em 05/12/2026. Padronização uniforme 0,88 (0,89 experimental rejeitada por margem insuficiente após redução), 12×60ms, 720ms; mestre 280×296 pivô (140,269), HD 140×148 (70,134), jogo 70×74 (35,67). Alfa duro, um componente por quadro, zero pixels soltos removidos, margens livres; inspeção verde/branco sem retângulo. Pixels quase pretos: original 1792–1999, mestre 1374–1605, HD 339–388, jogo 84–115. Área média jogo 1534,4167 vs mediana das sete corridas ativas 1800,5 (−14,78%, próximo ao limite 15%); altura Q1 65 vs 63 (+3,17%). V01 1425,25 px²; aumento 7,66%. Todas as oito referências ativas conferidas pelo hash Git no head 3735eb0. Base y=66, centro x=33,82–35,14. Q12 compacto; testar loop Q12→Q1, alternância e transições idle/caminhada/corrida N, NO/N/NE. 21/37 aprovadas visualmente, revisões de locomoção 21/21; integração V02 e validação jogável pendentes, Sul caminhada ainda não confirmada integrada no head consultado. Claude integra somente corrida.N via INTEGRADAS, preserva V01 e demais ativos, confere catálogo e CI, sem alteração de mecânica. Próxima DIR-006 ataque leve Sul, 16 quadros, após autorização individual.
QA aberto até validação jogável.

## Integração técnica da Corrida Norte V02 e da Caminhada Sul V01 — Claude, 05/12/2026
Integradas (CHANGELOG 0.0.22). ![Norte: idle, caminhada, corrida V02 e V01](evidencias/QA-LAB-002_corrida_norte_V02_quadros_hd.png) ![Sul: idle, caminhada V01, caminhada antiga e corrida](evidencias/QA-LAB-002_sul_quadros_hd.png)
Observações técnicas (avaliação artística é do Igor): corrida N V02 mais larga e próxima do idle N que a V01; quadro 12 com topo ≈ 5 px abaixo dos demais (emenda do loop). Caminhada S V01 coerente com o idle S; a corrida S do backup tem cabeça maior e traço mais grosso. Com isso as 8 direções das quatro famílias de locomoção estão no jogo; QA-LAB-002 fica para a validação jogável do conjunto.


## Ataque Leve Sul V01 — aprovação e entrega (05/12/2026)
Igor aprovou visualmente em 05/12/2026. 22/37 produzidas e aprovadas visualmente, 1/8 ataques leves; 15 entregas restantes. Escala uniforme 0,90; 16×80ms = 1280ms; mestre 328×288 pivô (164,269), HD 164×144 (82,134), jogo 82×72 (41,67). Âncora horizontal original x170, bases dos pés por quadro na ficha QA; Q12/Q13 espada abaixo dos pés (não usada para ancoragem). Alfa binário, um componente por quadro, zero pixels soltos removidos, margens livres, inspeção verde/branco nas três escalas sem retângulo visível. Quase pretos original 2962–3494, mestre 2480–2835, HD 608–711, jogo 158–206. Área média jogo 1794,1875 vs mediana das sete direções ativas 1804,75 (−0,59%), altura Q1 60 vs 62 (−3,23%): sem alertas Adendo 005. Área inclui espada; não substitui avaliação artística. Fonte preservada blob 9d5c0030ebf2b32ecd7e416d45222c666b468b52, base 4d15c21f1821b93604544c10185f4fbc967ea240. Claude integra exclusivamente ataque_leve.S via INTEGRADAS, preserva variante anterior, verifica demais ativos, catálogo, CI e exportação; não alterar timings, hitbox ou mecânica. Testar Q5→6 e Q10→11 (mudança rápida de ângulo da lâmina), comprimento aparente da espada, Q12/Q13 ponta abaixo dos pés, recuperação Q16→idle, legibilidade 64/128 e transições S/SE/SO. Integração e validação jogável pendentes. Locomoção 32/32 integrada conforme CHANGELOG 0.0.22. Próxima DIR-006 Ataque Leve Sudeste V01, 16 quadros genuínos, após autorização individual.
Pasta: art-source/characters/fox/candidatas/DIR-006_Ataque_Leve_Sul_V01/

## Integração técnica do Ataque Leve Sul V01 — Claude, 05/12/2026
Integrado (CHANGELOG 0.0.23). ![Idle S, ataque leve S V01 e variante antiga, quadros numerados](evidencias/QA-LAB-002_ataque_leve_sul_quadros_hd.png)
Observações técnicas (avaliação artística é do Igor): traço coerente com o idle S (a variante antiga era agachada e de outro estilo); centro estável; espada inteira nas três escalas, ponta tocando a linha dos pés em 12–13 sem sair do quadro. Atenção: espada presente desde o quadro 1 (idle sem espada), golpe após ≈ 0,8 s de preparação. Validação jogável pendente.


## Ataque Leve Sudeste V01 — aprovação e entrega (05/12/2026)
Igor aprovou visualmente em 05/12/2026. 23/37 produzidas e aprovadas visualmente, 2/8 ataques leves novos; 14 entregas restantes. Escala uniforme 0,90; 16×80ms = 1280ms; mestre 328×288 pivô (164,269), HD 164×144 (82,134), jogo 82×72 (41,67). Âncora horizontal original x167, bases dos pés por quadro registradas na ficha QA, Q1 ponta da espada abaixo dos pés (não usada como âncora). Alfa binário, um componente por quadro, zero pixels soltos removidos, margens livres, inspeção verde/branco nas três escalas sem retângulo visível. Quase pretos original 2499–2799, mestre 2066–2285, HD 518–572, jogo 109–169. Área média jogo 1747,9375 vs mediana sete direções ativas 1804,75 (−3,15%), altura Q1 61 vs 62 (−1,61%): sem alertas Adendo 005. Todas as oito referências ativas e original conferidas por hash Git no head 01d8ee8b7d9648fc8b9297e311b8350e03588e87; área inclui espada. Claude integra exclusivamente ataque_leve.SE via INTEGRADAS, preserva anterior e SO espelhado provisório (não atualizar SO), verifica demais ativos, catálogo, CI e exportação; sem alteração de timing ou mecânica. Testar Q5→6 e Q10→11 (mudança rápida de ângulo), comprimento aparente da espada, recuperação Q16→idle, transições S/SE/L e legibilidade 64/128. Integração e validação jogável pendentes. Sul V01 já integrado (3838fa4). Próxima DIR-006 Ataque Leve Leste V01, 16 quadros genuínos, após autorização individual.
Pasta: art-source/characters/fox/candidatas/DIR-006_Ataque_Leve_Sudeste_V01/


## Ataque Leve Leste V02 — aprovação e entrega (06/12/2026)
Igor solicitou refinamento dos quadros 6–16 da V01, pela falta de golpe coerente, e aprovou visualmente V02. V01 preservada; V02 regenerou também os primeiros cinco quadros (poses semelhantes, não identidade pixel a pixel). 24/37 produzidas e aprovadas visualmente, 3/8 ataques leves novos, 13 entregas restantes. Escala 0,90; 16×80ms = 1280ms, mestre 328×288 pivô (164,269), HD 164×144 (82,134), jogo 82×72 (41,67). Âncora original x159; pés por quadro na ficha QA; alfa binário nas folhas; 16 hashes distintos, zero componentes soltos em conectividade 8, margens livres; inspeção branco/verde nas quatro resoluções sem retângulo visível. Quase pretos (RGB máx <10, alfa≥128): original 2979–3305, mestre 2422–2681, HD 608–690, jogo 142–183. Área média jogo 1833,375 vs mediana 1802,1875 (+1,73%); altura Q1 64 vs 62 (+3,23%); sem alertas Adendo 005, referências ativas obtidas da main 635fa07. Área inclui espada. Claude integra exclusivamente ataque_leve.L via INTEGRADAS, preserva anterior e demais ativos; testar Q9→10, extensão Q11–12, apoio dos pés, retorno Q16→idle e transições SE/L/NE. Não alterar timing ou mecânica. Integração e validação jogável pendentes; próxima DIR-006 Nordeste após autorização individual.\nPasta: art-source/characters/fox/candidatas/DIR-006_Ataque_Leve_Leste_V02/\n

## Ataque Leve Nordeste V01 — aprovação e entrega (06/12/2026)
Igor autorizou produção e aprovou visualmente V01. 25/37 produzidas e aprovadas visualmente, 4/8 ataques leves novos; 12 entregas restantes. Escala 0,90; 16×80ms = 1280ms; mestre 328×288 pivô (164,269), HD 164×144 (82,134), jogo 82×72 (41,67). Âncora original x169, pés por quadro na ficha QA; alfa binário nas folhas, 16 hashes distintos, um componente por quadro (8 vizinhos), zero pixels soltos, margens livres, GIF com máscaras e timing verificados. Quase pretos RGB máx <10, alfa≥128: original 3073–3400, mestre 2465–2826, HD 618–736, jogo 142–198. Inspeção branco/verde nas quatro resoluções sem retângulo visível. Área média jogo 1826,25 vs mediana 1802,1875 (+1,34%), altura Q1 64 vs 62 (+3,23%), sem alertas Adendo 005; oito referências ativas conferidas por hash no head f8dbdfc44cec7d0ab89c6ced62d9fcae67add404. Área inclui espada. Claude integra somente ataque_leve.NE via INTEGRADAS; preservar anterior e demais ativos; testar apoio dos pés Q8–11, golpe Q10–12, recuperação Q16→idle e transições N/NE/L. Manter timing e mecânica; integração e validação jogável pendentes. Próxima DIR-006 Norte após autorização individual.
Pasta: art-source/characters/fox/candidatas/DIR-006_Ataque_Leve_Nordeste_V01/


## Reparação de integridade — Leste V02 e Nordeste V01 (06/12/2026)
Os 12 PNGs truncados identificados por Claude foram recuperados a partir dos arquivos locais originais, sem regeneração ou alteração de pixels. Todos abriram e passaram verify/load do Pillow; o envio em segmentos de leitura de 180.000 bytes recompostos em base64 integral produziu blobs com SHA Git idêntico ao local. A verificação da existência do commit, isoladamente, não detectava truncamento. A partir de agora conferir tamanho, SHA local/remoto e decodificação antes de declarar publicação íntegra; preservar a checagem de imagens no CI de Claude. Nenhum ativo do jogo alterado; integração ainda pendente. Manifesto com bytes e SHA em docs/qualidade/QA-INTEGRIDADE-001.json. Sudeste V01 continua aprovada e aguardando integração.

## Integração técnica dos ataques leves SE V01, L V02 e NE V01 — Claude, 06/12/2026
Integrados (CHANGELOG 0.0.24). ![Idle e ataque leve S, SE, L e NE](evidencias/QA-LAB-002_ataques_leves_S_SE_L_NE_hd.png)
Observações técnicas (avaliação artística é do Igor): os quatro ataques novos seguem o traço dos respectivos idles; pés na linha e centro estável em todos. Leste V02 com avanço do tronco no golpe. Validação jogável pendente.


## Ataque Leve Norte V01 — aprovação e entrega (06/12/2026)
Igor autorizou produção e aprovou visualmente V01. 26/37 produzidas e aprovadas visualmente, 5/8 ataques leves novos; 11 restantes. Escala 0,90; 16×80ms = 1280ms; mestre 328×288 pivô (164,269), HD 164×144 (82,134), jogo 82×72 (41,67). Âncora original x151; bases dos pés por quadro na ficha QA. Original RGBA com 60,84% alfa zero; folhas com alfa binário, 16 hashes distintos, um componente por quadro (8 vizinhos), zero pixels soltos, margens livres. Quase pretos RGB máx <10, alfa≥128: original 2476–2901, mestre 1999–2434, HD 482–619, jogo 123–166. GIF com máscaras e duração conferidas. Área média jogo 1679,875 vs mediana 1802,1875 (−6,79%); altura Q1 61 vs 62 (−1,61%): sem alertas Adendo 005; referências ativas conferidas por hash no head 7c86c8c0da0b3aa3f369da8ee24234f83161f8ad. Área inclui espada. QA-INTEGRIDADE-001: manifesto por arquivo com bytes e SHA Git/SHA256; todos os blobs comparados ao local antes do commit, revalidação pós-push obrigatória. Claude integra exclusivamente ataque_leve.N via INTEGRADAS, preserva anterior e demais ativos, testa Q11–13 (leve lateralização), visibilidade e timing da espada, Q16→idle, transições NO/N/NE. Não alterar mecânica nem timing. Integração e validação jogável pendentes. SE, L, NE já integrados no head de referência. Próxima DIR-006 Noroeste após autorização individual.
Pasta: art-source/characters/fox/candidatas/DIR-006_Ataque_Leve_Norte_V01/

## Integração técnica do Ataque Leve Norte V01 — Claude, 06/12/2026
Integrado (CHANGELOG 0.0.25). ![Idle N, ataque leve N V01, antigo, NO do backup e NE V01](evidencias/QA-LAB-002_ataque_leve_norte_hd.png)
Observações técnicas (avaliação artística é do Igor): traço coerente com o idle N e o NE V01; pés na linha; centro estável. Espada em corte lateral para a direita nos quadros 11–13. O ataque NO (backup) destoa dos novos. Validação jogável pendente.


## Ataque Leve Noroeste V02 — aprovação e entrega (06/12/2026)
Igor aprovou visualmente V02 após revisão da mão da espada e margens Q11–12. 27/37 aprovadas visualmente, 6/8 ataques leves novos; 10 restantes. V01 preservada como histórico, não usar. V02 regenerada a partir de V01 e Norte V01, sem espelhamento. Compensação uniforme 1,23 (arte menor na célula original); 16×80ms = 1280ms; mestre 328×288 pivô (164,269), HD 164×144 (82,134), jogo 82×72 (41,67). Âncora original x160, bases por quadro na ficha QA. Original RGBA 71,96% alfa zero; folhas alfa binário, 16 hashes distintos, um componente por quadro (8 vizinhos), zero pixels soltos, margens livres; GIF máscaras e timing conferidos. Quase pretos RGB máx <10, alfa≥128: original 809–1053, mestre 1220–1569, HD 309–407, jogo 75–104. Área média jogo 1788 vs mediana 1802,1875 (−0,79%), altura Q1 60 vs 62 (−3,23%): sem alertas Adendo 005; oito referências ativas conferidas por hash no head 4e2f3e7f42530f5a0a84764c2b0da94057bbed68. QA-INTEGRIDADE-001: bytes e hashes Git/SHA256 no manifesto; blobs comparados ao local antes do commit e revalidação pós-push obrigatória. Claude integra somente ataque_leve.NO via INTEGRADAS, preserva anterior e demais ativos; testar espada oculta Q1, transições rápidas Q4–6, recuperação Q16→idle, direção do golpe e transições O/NO/N. Manter timing/mecânica. Norte já integrado. Validação jogável e integração NO pendentes. Próxima DIR-006 Oeste após autorização individual.
Pasta: art-source/characters/fox/candidatas/DIR-006_Ataque_Leve_Noroeste_V02/

## Integração técnica do Ataque Leve Noroeste V02 — Claude, 06/12/2026
Integrado (CHANGELOG 0.0.26). ![Idle NO, ataque leve NO V02, antigo, O do backup e N V01](evidencias/QA-LAB-002_ataque_leve_noroeste_hd.png) ![Quadros 1, 4, 5, 6 e 16](evidencias/QA-LAB-002_ataque_leve_noroeste_quadros_1_4_5_6_16.png)
Observações técnicas (avaliação artística é do Igor): traço coerente; pés na linha. Quadro 1 sem espada (bom para sair do idle); entre 5 e 6 a espada passa da mão do lado da câmera para trás da mochila, do outro lado — possível troca de mão. Validação jogável pendente.


## Ataque Leve Oeste V01 — aprovação e entrega (06/12/2026)
Igor autorizou produção e aprovou visualmente V01. 28/37 aprovadas visualmente, 7/8 ataques leves novos; 9 restantes. Escala uniforme 1,07; 16×80ms = 1280ms; mestre 328×288 pivô (164,269), HD 164×144 (82,134), jogo 82×72 (41,67). Âncora original x160, bases por quadro na ficha QA. Original RGBA 65,59% alfa zero; folhas alfa binário, 16 hashes distintos, um componente por quadro (8 vizinhos), zero pixels soltos, margens livres; GIF máscaras e timing conferidos. Quase pretos RGB máx <10, alfa≥128: original 1321–1623, mestre 1514–1884, HD 343–492, jogo 88–123. Área média jogo 1799,4375 vs mediana 1794,1875 (+0,29%), altura Q1 61 vs 61 (0%): sem alertas Adendo 005; oito referências ativas conferidas por hash no head 6ee75ec3dbc4b84d86b48dabd479f673571e40f1. QA-INTEGRIDADE-001: bytes e hashes Git/SHA256 no manifesto; blobs comparados ao local antes do commit e revalidação pós-push obrigatória. Noroeste já integrado, Claude apontou possível troca de mão Q5–6 no NO, manter observação aberta no Lab. Claude integra somente ataque_leve.O via INTEGRADAS, preserva anterior e demais ativos, inclusive SO espelho provisório; testar inclinação Q11–13, continuidade da espada na mão direita, recuperação Q16→idle, transições SO/O/NO. Manter timing/mecânica. Validação jogável e integração O pendentes. Próxima DIR-006 Sudoeste após autorização individual.
Pasta: art-source/characters/fox/candidatas/DIR-006_Ataque_Leve_Oeste_V01/


## Ataque Leve Sudoeste V01 — aprovação e entrega (06/12/2026)
Igor autorizou produção e aprovou visualmente V01. 29/37 entregas com aprovação visual histórica, 8/8 ataques leves produzidos; não equivale a aprovação jogável. Pendências de revisão do teste do Igor registrado em 0de9c35: NE V02 e N V02 (pés plantados ou passo curto, sem elevar perna), NO V03 (espada contínua mesma mão); S/SE/L bons; O e SO aguardam integração/teste. Priorizar essas revisões antes de fechar DIR-006 e avançar para DIR-007, mediante autorização individual. Escala uniforme 1,03; 16×80ms = 1280ms; mestre 328×288 pivô (164,269), HD 164×144 (82,134), jogo 82×72 (41,67). Âncora original x160; bases por quadro na ficha QA. Original RGBA 53,41% alfa zero; folhas alfa binário, 16 hashes distintos, um componente por quadro (8 vizinhos), zero pixels soltos, margens livres; GIF máscaras e timing conferidos. Quase pretos RGB máx <10, alfa≥128: original 1255–1508, mestre 1292–1590, HD 310–410, jogo 77–108. Área média jogo 1856,875 vs mediana 1794,1875 (+3,49%), altura Q1 61 vs 61 (0%): sem alertas Adendo 005; oito referências ativas conferidas por hash no head 0de9c35098f2ff08315e1963ae688fc33258ab59 (O ainda backup). QA-INTEGRIDADE-001: bytes e hashes Git/SHA256 no manifesto; blobs comparados ao local antes do commit e revalidação pós-push obrigatória. Claude integra somente ataque_leve.SO via INTEGRADAS após conferir autorização e ordem de integração com Igor, preserva anterior e demais ativos; testar distinção SO/O, apoio dos pés, continuidade da espada, recuperação Q16→idle e transições S/SO/O. Manter timing/mecânica. Validação jogável e integração SO pendentes; substituir espelho provisório somente na integração.
Pasta: art-source/characters/fox/candidatas/DIR-006_Ataque_Leve_Sudoeste_V01/


## DIR-006 Ataque Leve Nordeste V02 — 06/12/2026
Igor aprovou visualmente V02. Revisão corretiva da V01: pés apoiados em especial Q7–11, espada na direita anatômica, orientação NE preservada. A revisão não aumenta a contagem histórica 29/37. Fonte RGBA 1338×1175, 4×4; escala uniforme 0,96, alfa binarizado em 128, maior componente 8-conexo preservado em cada escala. 16 hashes distintos por escala, margens livres, 16×80ms=1280ms; mestre 328×288 pivô (164,269), HD 164×144 (82,134), jogo 82×72 (41,67). Área média jogo 1749,75, altura Q1 62; comparação preliminar com mediana histórica 1802,1875 e altura 62, sem alerta (não recalculada contra ativos atuais). QA.json registra métricas. Inspeção HD branco sem retângulo visível; demais evidências disponíveis, revisão independente pendente. QA-INTEGRIDADE-001: hashes dos blobs conferidos antes de publicar; manifesto na candidata. Claude: conferir máscaras GIF, fundos e comparativos atuais, integrar exclusivamente ataque_leve.NE via INTEGRADAS após validação, preservar V01 e demais ativos; manter timing e mecânica. Testar apoio Q7–11, continuidade da lâmina e recuperação Q16→idle no Lab. Integração e aprovação jogável pendentes. Próxima revisão Norte V02 mediante autorização individual.
Pasta: art-source/characters/fox/candidatas/DIR-006_Ataque_Leve_Nordeste_V02/


## DIR-006 Ataque Leve Norte V02 — 06/12/2026
Igor aprovou visualmente V02. Revisão corretiva da V01: pés apoiados especialmente Q6–11, espada na direita anatômica, vista traseira Norte. Contagem histórica 29/37 inalterada. Fonte preservada, escala uniforme 0,96, alfa binarizado em 128 e maior componente 8-conexo por escala. 16 hashes distintos por escala, margens livres; 16×80ms=1280ms; mestre 328×288 pivô (164,269), HD 164×144 (82,134), jogo 82×72 (41,67). Área média jogo 1597,4375, altura Q1 59; comparação preliminar com mediana histórica 1802,1875 e altura 62, sem alerta (>15% área, >8% altura); recalcular contra ativos atuais. QA.json contém métricas. Inspeção HD branco e verde sem retângulo visível; demais evidências disponíveis. GIF 16 quadros, 80ms cada, máscaras idênticas à folha HD. QA-INTEGRIDADE-001: hashes dos blobs conferidos antes de publicar; manifesto na candidata. Claude: conferir QA e comparativos atuais, integrar exclusivamente ataque_leve.N via INTEGRADAS após validação, preservar V01 e demais ativos; manter timing/mecânica. Testar apoio Q6–11 e recuperação Q16→idle. Integração e aprovação jogável pendentes. Próxima revisão Noroeste V03 mediante autorização individual.
Pasta: art-source/characters/fox/candidatas/DIR-006_Ataque_Leve_Norte_V02/


## DIR-006 Ataque Leve Noroeste V03 — 06/12/2026
Igor aprovou visualmente V03. Revisão corretiva da V02: continuidade da espada na direita anatômica, especialmente Q5–6; orientação NO preservada, pés apoiados. Atenção Q10–11 e Q16→idle: oclusão da empunhadura pela cabeça e retorno da lâmina exigem teste jogável. Contagem histórica 29/37 inalterada. Fonte RGBA 1338×1175 preservada; escala 0,96, alfa binário limiar 128, maior componente 8-conexo em cada escala; 16 hashes distintos por escala, margens livres. 16×80ms=1280ms; mestre 328×288 pivô (164,269), HD 164×144 (82,134), jogo 82×72 (41,67). Área média jogo 1670,75, altura Q1 60; comparação histórica preliminar 1802,1875/62 sem alerta; recalcular contra ativos atuais. QA.json registra métricas. Inspeção HD branco e verde sem resíduos evidentes após tratamento. QA-INTEGRIDADE-001: hashes dos blobs conferidos antes de publicar; manifesto na candidata. Claude: conferir máscaras GIF, fundos e comparativos, integrar exclusivamente ataque_leve.NO via INTEGRADAS após validação, preservar V02 e demais ativos, manter timing/mecânica. Revisões NE/N/NO produzidas e aprovadas visualmente; integração e teste jogável permanecem pendentes. Confirmar integração O/SO e retestar família antes de avançar DIR-007.
Pasta: art-source/characters/fox/candidatas/DIR-006_Ataque_Leve_Noroeste_V03/

## Integração técnica — ataques leves NE V02, N V02, NO V03, O V01, SO V01 — 06/12/2026 (Claude)
- Integrados no jogo (CHANGELOG 0.0.27). Validação jogável: pendente (Igor), nas 8 direções.
- O que conferir no Lab:
  1. NE e N: pés plantados (antes a perna subia nos quadros 7–11).
  2. NO quadros 10–11: a espada passa por trás da cabeça e reaparece à esquerda; a mão fica oculta em Q11.
  3. NO Q16 → idle: a espada some, como nas outras direções.
  4. SO: se lê como diagonal ou quase como perfil Oeste.
  5. Transições entre direções vizinhas, agora todas no traço novo.
- Evidências: `evidencias/QA-LAB-002_ataques_leves_8_direcoes_hd.png`, `evidencias/QA-LAB-002_ataque_leve_noroeste_V03_quadros_5_6_9_12_16.png`.

## Resultado do teste jogável — build c7920ad — 06/12/2026 (Igor)
- Idle e caminhada: aprovados.
- Esquiva: aprovada no visual, ainda rápida (600 ms; avaliar ≈ 0,65–0,75).
- Corrida L/NE/NO/O/SO: fora do traço da caminhada (ainda do backup); S também é do backup.
- Ataque leve: aprovado no desenho, mas falta movimento de corpo (passo/pulinho para frente durante o golpe).
- Detalhes no STATUS.


## Reteste jogável 06/12/2026 — v0.0.27 (Igor)
Idle e caminhada: aprovação jogável explícita das famílias, preservar 8/8 de cada. Corrida: L, NE, NO, O e SO divergem da caminhada correspondente (capa mais escura, mochila diferente e outros detalhes); preservar N, S, SE sem nova intervenção enquanto não apontado problema. Esquiva: arte aprovada, velocidade excessiva; Igor sugere testar 0,75× e 0,65× do padrão atual. Se aplicado à duração total de 600ms, alternativas ≈800ms e 923ms, conservar distância 80px e curva, sincronizar animação/movimento/recuperação; comparar com baseline 600ms, sem adotar automaticamente. Ataque leve: arte considerada muito boa, mas família não aprovada definitivamente em movimento por rigidez corporal; deseja pequenos movimentos de pernas, tronco, braço livre e impulso/passo curto para frente, com peso e recuperação, referência funcional de Stardew Valley (não copiar sprites). Distinguir pose desenhada de deslocamento real: evitar simples translação do sprite ou salto exagerado. Proposta: protótipo original em uma direção (Sul), 16 poses, timing histórico como controle, avaliar antecipação, impacto, recuperação, resposta a input, colisão e diferenças entre ataque leve/pesado. Claude avalia alternativa de deslocamento opcional 0/4/8px com colisão, sem alteração definitiva antes de decisão. Três vídeos privados analisados por amostragem (92,47s, 17s, 16,97s), não publicar. QA-LAB-001/002 permanecem abertos; DIR-007 aguarda validação. Proposta de adendo de escopo: cinco corridas e piloto de ataque, demais direções de ataque somente após piloto aprovado; 29/37 histórico mantido até aprovação formal do novo roadmap. Nenhum ativo ou mecânica alterado.


## Adendo do Igor — avanço real no ataque leve (06/12/2026)
O ataque leve deve combinar animação corporal genuína com pequeno deslocamento real do personagem na direção do golpe (avanço curto, não apenas offset visual). O personagem termina na posição alcançada, salvo bloqueio por colisão; não retornar artificialmente à origem. Referência funcional: vídeo privado de Stardew Valley, sem copiar sprites. Testar no piloto Sul distância 4 e 8 px, baseline 0 apenas para comparação; sincronizar fase de impulso com transferência de peso e golpe, normalizar diagonais, respeitar colisões, evitar teleporte, deslizamento ou salto exagerado. Distância final, curva, janelas e repetição de ataques dependem da validação jogável do Igor. Claude responsável pela implementação experimental; ChatGPT pela animação candidata. Não alterar a mecânica definitiva nem iniciar outras direções antes do piloto.


## Adendo 006 — refinamento aprovado (06/12/2026)
Igor aprova cinco corridas (L, NE, NO, O, SO), testes de esquiva 1,00×/0,75×/0,65×, e piloto Sul ataque leve com movimento corporal genuíno e avanço real direcional. Preservar idle/caminhada e arte de esquiva, demais corridas e ativos. Roadmap histórico 29/37; acrescentar seis entregas de revisão (5 corridas + 1 piloto), total 43, 29 aprovações históricas; demais ataques condicionados à validação do piloto. Claude prepara opções reversíveis de velocidade e avanço 0/4/8 px, sem fixar valores finais; ChatGPT produz piloto DIR-006 Sul V02, 16 quadros, referência idle/caminhada/ataque Sul aprovado; aprovação visual e integração separadas. DIR-007 permanece bloqueada até QA jogável.


## DIR-006 Sul V02 — piloto aprovado visualmente (06/12/2026)
Igor aprovou a candidata original com flexão, tronco, braço livre, passo e reação da capa; preservar Sul V01 como controle. 30/43 aprovações históricas incluindo piloto, não aprovação jogável. Fonte preservada; 16 quadros distintos, 80ms por quadro, 1280ms total; escala uniforme 0,96, alfa binário limiar 128, maior componente 8-conexo, margens livres; mestre 328×288 (164,269), HD 164×144 (82,134), jogo 82×72 (41,67). Área média jogo 1646,25 e altura Q1 59; comparar com ativos atuais. GIF 16 quadros e máscaras iguais à folha HD, 80ms cada; HD branco/verde inspecionados sem resíduos evidentes. QA.json e manifesto por arquivo. Claude: integrar como opção experimental apenas Sul via INTEGRADAS ou seletor A/B, sem sobrescrever V01; testar 0/4/8 px reais na direção, sincronizados com impulso Q10–12 e recuperação, colisão, repetição, ausência de retorno artificial; baseline 1280ms, sem fixar valores definitivos. Testar esquiva 600/800/923ms separadamente. Demais ataques aguardam validação do piloto. Pasta art-source/characters/fox/candidatas/DIR-006_Ataque_Leve_Sul_V02/


## DIR-004 Corrida Leste V02 — aprovação visual (06/12/2026)
Igor aprovou a revisão de identidade do Adendo 006: focinho, capa cinza dourada, mochila e proporções próximas do idle/caminhada Leste. 31/43 aprovações históricas (1/5 corridas do adendo); integração e validação jogável pendentes. Fonte 1448×1086 preservada, 12 quadros distintos, alfa binário limiar 128, maior componente 8-conexo, redução uniforme 0,87, âncora comum fonte (175,325), preservando fases aéreas Q4–5 (pés 6–7 px acima do pivô em jogo). Mestre 280×296 pivô (140,269), HD 140×148 (70,134), jogo 70×74 (35,67). 12×80ms=960ms, conserva timing da corrida L ativa, sem alteração mecânica; GIF com máscaras idênticas ao HD. Zero pixels soltos removidos, margens livres, inspeção branco/verde nas três escalas sem resíduos evidentes. Área média jogo 1603,33 vs mediana das outras sete corridas 1797,92 (−10,82%), altura Q1 64 vs 63 (+1,59%), sem alertas Adendo 005. Pixels quase pretos fonte 1165–1393, mestre 873–1077, HD 213–276, jogo 53–73. Claude: integrar exclusivamente corrida.L via INTEGRADAS, preservar Leste_03.gif e ativos anteriores, verificar transições idle/caminhada/corrida, Q4–5 voo e Q12→1, velocidade, ancoragem e CI; não alterar mecânica nem demais direções. Próxima corrida NE após autorização individual. Piloto Sul e esquiva em validação separada; DIR-007 bloqueada.
Pasta: art-source/characters/fox/candidatas/DIR-004_Corrida_Leste_V02/


## DIR-004 Corrida Nordeste V03 — aprovação visual (06/12/2026)
Igor solicitou corrigir a perna direita da V02, que levantava sem avançar; aprovou V03 com extensão mais visível nos Q2–4 e Q8. 32/43 aprovações históricas, 2/5 corridas do Adendo 006. Originais V02/V03 preservados. Fonte V03 1182×1330, 12 quadros distintos, alfa binário limiar 128, maior componente 8-conexo, escala uniforme 0,72, âncora fonte (149,410); mestre 280×296 pivô (140,269), HD 140×148 (70,134), jogo 70×74 (35,67). 12×80ms=960ms preservando timing ativo NE. GIF máscaras iguais HD, zero pixels soltos removidos, margens livres, inspeção branco/verde três escalas sem resíduos evidentes. Quase pretos fonte 1957–2254, mestre 959–1170, HD 244–296, jogo 56–82. Área média 1453,83 vs mediana de seis outras corridas ativas 1791,875 (−18,87%, alerta Adendo 005); altura Q1 64 vs 62,5 (+2,4%). Comparação com caminhada NE 1662 px² (−12,53%). Investigar proporção visual antes de integrar definitivamente; não ampliar automaticamente escala pois margem superior limitada. Claude: conferir comparativo das sete direções ativas, transições idle/caminhada/corrida NE, alternância direita/esquerda Q2–4/Q8, loop Q12→1 e pivô; integrar exclusivamente corrida.NE como candidata reversível após QA, preservar Nordeste_32.gif e demais ativos; manter timing/mecânica. Integração, CI e validação jogável pendentes. Próxima corrida NO após autorização. Piloto Sul/esquiva independentes, DIR-007 bloqueada.
Pasta: art-source/characters/fox/candidatas/DIR-004_Corrida_Nordeste_V03/

## Adendo 006 — casos de teste da integração técnica — 06/12/2026 (Claude)
Ambiente: domínio em xUnit (93 testes); Godot 4.4.1 .NET com smoke em xvfb (software, ≈ 49 FPS). Os valores observados são os medidos no smoke local; o CI repete esse mesmo smoke.

| # | Caso | Esperado | Observado | Situação |
|---|---|---|---|---|
| 1 | Manifesto do handoff (6 pastas) | 92 arquivos com bytes e SHA Git iguais | 92/92 iguais; árvores Git idênticas | ok |
| 2 | Corridas L/NE/NO/O/SO no jogo | usam as V02/V03 | as 5 usam a versão nova (smoke) | ok |
| 3 | Demais ativos | sem mudança | só 10 folhas de corrida mudaram; resto igual pixel a pixel | ok |
| 4 | Tamanho da corrida (8 direções) | sem alerta >15% área / >8% altura Q1 | nenhum alerta | ok |
| 5 | Esquiva 600 ms (sem cancelar) | ≈600 ms, 80 px | 609 ms, 80,0 px | ok |
| 6 | Esquiva 800 ms | ≈800 ms, 80 px | 804 ms, 80,0 px | ok |
| 7 | Esquiva 923 ms | ≈923 ms, 80 px | 938 ms, 80,0 px (FPS baixo no xvfb) | ok |
| 8 | Esquiva com cancelamento em 80% (8 direções, 3 durações) | sai andando a 80% sem perder distância | ok nos 24 casos (xUnit) | ok |
| 9 | Ataque leve Sul baseline | V01, 1280 ms, 6 px | V01, 1288 ms, 6,00 px | ok |
| 10 | Piloto V02 · 0 px | V02, 1280 ms, 0 px | 1277 ms, 0,00 px | ok |
| 11 | Piloto V02 · 4 px | 4 px só em Q10–12, fica no lugar | 1278 ms, 4,00 px | ok |
| 12 | Piloto V02 · 8 px | 8 px só em Q10–12, fica no lugar | 1295 ms, 8,00 px | ok |
| 13 | Sem teleporte | passo contínuo | pico 0,42 px/quadro a 120 FPS (8 px) | ok |
| 14 | Repetição / buffer | acumula (3 × 8 = 24 px); 2º golpe emenda | ok (xUnit) | ok |
| 15 | Piloto só no Sul | SE com piloto ligado = V01 · 6 px | Sudeste V01, 6,00 px | ok |
| 16 | Ataque pesado | inalterado | não usa piloto (xUnit) | ok |
| 17 | Colisão: avanço 8 px contra parede a 5 px | para na parede | andou 5,00 px | ok |
| 18 | Colisão: esquiva contra a parede | não atravessa | não atravessou | ok |
| 19 | Validação jogável (Igor) | — | — | **pendente** |

**Ressalvas**
- O Lab não tem física de verdade. A colisão foi testada com uma parede simples, resolvida no ponto dos pés; não há hitbox nem dano, e nada foi inventado nesse sentido.
- O piloto não testa diagonais: só o Sul tem V02. A normalização da direção está coberta no domínio (vetor unitário).
- As corridas N e SE seguem com 12 × 60 ms (720 ms) e as outras 6 com 960 ms. Isso já existia antes; anotado para o Igor avaliar no teste.
- O FPS do teste em xvfb (≈ 49) é do ambiente de CI e não do jogo; as durações medidas incluem essa granularidade.

**Resultado do CI (commit 89f8469, run 47669515552): sucesso.** Teste automático verde no CI, incluindo o jogo exportado. Medidas no CI:
- esquiva: 600 ms/80 px, 805 ms/80 px e 924 ms/80 px;
- piloto: V01 6,00 px; V02 0,00 / 4,00 / 8,00 px (1280–1287 ms);
- Sudeste com o piloto ligado: V01, 6,00 px;
- parede: o ataque para em 4,99 px e a esquiva não atravessa.

Imagens: 698/698 abrem. Artefato Windows: https://github.com/igorsm6/Project-Rebirth/actions/runs/47669515552 (ProjectRebirth-AnimationLab-Windows). Próximo passo: validação jogável do Igor.

## Validação jogável — build 89f8469 — 06/12/2026 (Igor)
- Caso 19 da tabela do Adendo 006: **aprovado** para parado, caminhada, corrida e esquiva nas 8 direções.
- Esquiva: ainda rápida (detalhe); duração final em aberto.
- Piloto do ataque leve Sul (V01 × V02 com 0/4/8 px): ainda não avaliado.
