# Registro de mudanças

## 0.0.28 — Adendo 006: corridas L/NE/NO/O/SO revisadas, esquiva 600/800/923 ms e piloto do ataque leve Sul V02 (06/12/2026)
- **PR #3** (snapshot 3686285 + handoff 1852336) incorporado à main pelo merge 2f90138. Conflito só nos apêndices de STATUS/QA-LAB-002; os dois lados foram mantidos.
- **Integridade:** o `manifesto.json` do handoff confere em 92/92 arquivos (bytes e SHA Git), e as árvores Git das 6 pastas são idênticas às do manifesto. Os SHA256SUMS das 5 corridas e o QA-INTEGRIDADE-001 do Sul V02 também conferem. Todas as 681 imagens do repositório abrem.
- **Corridas integradas (via `INTEGRADAS`):** L V02, NE V03, NO V03, O V02 e SO V02.
  - 12 × 80 ms = 960 ms, o mesmo timing das corridas do backup que substituem.
  - Os backups antigos estão preservados em `substituidas/corrida_*_backup_*`.
  - N V02, S (backup) e SE V01 não foram tocadas; N e SE continuam com 12 × 60 ms.
  - As saídas são idênticas, pixel a pixel, às candidatas.
  - QA técnico (jogo/HD/mestre): alfa duro, 1 componente, margens livres, 12 quadros distintos, sem anomalia de pixels escuros.
  - Tamanho: com as 8 corridas no traço novo, o comparativo **não tem mais nenhum alerta** na corrida. O NE de −18,87% era medido contra as corridas antigas.
- **Piloto ataque leve Sul V02:** entra como *alternativa* no catálogo (`alternativas.V02`, estado `piloto`, arquivo `ataque_leve_S_V02.png`). **A Sul V01 continua oficial** e é o controle.
  - Pipeline: novo `PILOTOS` em `processar_sprites.py`.
  - Domínio: `ClipState.Pilot`, `AnimationClip.Alternatives` e `Resolve(família, direção, alternativa)`.
- **Avanço real experimental (domínio, `LocomotionTuning`):**
  - Parâmetros: `LightAttackPilot` (null = baseline), `PilotLunge` (0/4/8 px) e janela `PilotLungeFromFrame/ToFrame` = Q10–12.
  - Curva suave dentro da janela (720 → 960 ms). O avanço sai do deslocamento real do personagem, não de um offset visual, e o personagem fica onde chegou.
  - O baseline (`AttackLunge` 6 px, curva atual) segue igual para todas as outras direções e para o ataque pesado.
- **Lab:**
  - Teclas **1/2/3** = esquiva 0,60 / 0,80 / 0,923 s (1,00× / 0,75× / 0,65×). A distância de 80 px, a curva e o cancelamento em 80% não mudam; o padrão continua 600 ms.
  - Teclas **4/5/6/7** = ataque leve Sul V01·6 px (atual) / V02·0 / V02·4 / V02·8 px, com medição do último ataque (ms e px).
  - Opção **"Parede de teste"**: obstáculo 5 px à frente dos pés. O Lab não tem física; a colisão é resolvida eixo a eixo no ponto dos pés.
  - O rótulo "Teste A/B" que ficava espremido foi para uma linha própria.
- **Testes:** 93 (+22), cobrindo:
  - as corridas novas e o piloto como alternativa;
  - a esquiva 800/923 ms, com e sem cancelamento, nas 8 direções;
  - o piloto 0/4/8 px: só nos Q10–12, sem recuo nem teleporte, repetição acumulando, buffer, só no Sul, ataque pesado intacto.
- **Smoke:** corridas novas em jogo, esquiva medida na Godot em 3 durações, piloto 0/4/8 px medido, Sudeste intacto com o piloto ligado, colisão com a parede (ataque e esquiva) e prints dos quadros.
- **Não mudou:** idle, caminhada, esquiva (arte), corridas N/S/SE, os outros ataques, o ataque pesado e o GD-028 (branch do ChatGPT, intocado). DIR-007 continua bloqueada.

## 0.0.27 — DIR-006 concluída: ataques leves Nordeste V02, Norte V02, Noroeste V03, Oeste V01 e Sudoeste V01 (06/12/2026)
- Arte: integrados via `INTEGRADAS`, todos aprovados pelo Igor, 16 × 80 ms = 1280 ms cada (timing mantido):
  - revisões corretivas **Nordeste V02** (commit 2efec40), **Norte V02** (18c6d5a) e **Noroeste V03** (579ec2f, PR #1, incorporado à main por fast-forward);
  - **Oeste V01** (799d9c5) e **Sudoeste V01** (6e1d02c/a3587b7), que substituem o Oeste_04 do backup e o espelho provisório do Sudeste antigo.
- O **ataque leve agora tem as 8 direções genuínas**, sem espelho nem variante.
- Versões substituídas preservadas em `substituidas/`: `ataque_leve_NE_V01`, `ataque_leve_N_V01`, `ataque_leve_NO_V02`, `ataque_leve_O_Oeste04` e `ataque_leve_SO_espelho_Sudeste53` (jogo, HD e mestre + LEIA-ME).
- Só essas 5 direções mudaram. Conferido reprocessando a partir do backup no Git e comparando todas as saídas pixel a pixel. As saídas são idênticas, pixel a pixel, às folhas candidatas. No catálogo só mudam `origem`/`estado`/`integrada`/`validacao_jogavel` dessas 5.
- Integridade: os manifestos QA-INTEGRIDADE das 5 candidatas conferem (tamanho, SHA-256 e git SHA, 12–13 arquivos cada). Todas as 596 imagens do repositório abrem.
- Conferência técnica (jogo/HD/mestre): alfa duro, 1 componente por quadro, sem tocar bordas, sem anomalia de pixels escuros; base dos pés constante (66 no jogo) nos 16 quadros.
- **NE/N — perna:** a área de apoio no chão (4 linhas de baixo) quase não varia agora: NE 94–100 px e N 96–101 px. Antes caía para 84 e 92 px nos quadros 8–11, quando a perna subia. Pés plantados o golpe inteiro.
- **NO — espada:** contínua na mão direita anatômica de 1 a 10 (corrige a troca Q5→Q6 da V02).
  - Q10→Q11: a espada passa por trás da cabeça. Em Q11 a mão fica oculta e a lâmina reaparece à esquerda. Lê-se como corte em arco por cima da cabeça.
  - Em Q11 sobra uma tira de ≈ 2 px da lâmina à direita da cabeça, visível só no HD e no mestre; no jogo (64 px) ela não aparece (0 px).
  - Retorno ao idle: pé desloca 1,5 px e altura 4 px, dentro do que já ocorre nas direções aprovadas (S ≈ 3 px, L ≈ 5 px). A espada some no idle como nas outras 7 direções.
- **O/SO — atenção para o teste:** as silhuetas do O e do SO são mais parecidas entre si (84,5%) do que as de L e SE (76,5%) ou as do idle O e SO (79%). O SO pode ler quase como perfil; conferir no jogo.
- Evidências: `docs/qualidade/evidencias/QA-LAB-002_ataques_leves_8_direcoes_hd.png` (idle + 16 quadros nas 8 direções) e `QA-LAB-002_ataque_leve_noroeste_V03_quadros_5_6_9_12_16.png`.
- Testes: 71 (novos casos O/SO e `AtaqueLeveCompletoNasOitoDirecoesSemEspelho`; removida a checagem do SO espelhado). Teste da Godot: golpe e recuperação nas 8 direções; prints NO 1, 5, 6, 9–12, 16 e N/NE 7, 9, 11, 16.

## 0.0.26 — DIR-006 Ataque Leve Noroeste V02 (06/12/2026)
- Arte: integrado o **ataque leve Noroeste V02** (aprovado pelo Igor; commits e5a13aa e 74ed7dc), 16 × 80 ms = 1280 ms (timing mantido), via `INTEGRADAS`. Só a V02 (o `original_V01.png` fica como histórico). Substitui DIR-006/Noroeste_V02_01.gif do backup, preservado em `substituidas/ataque_leve_NO_anterior/`. Só ataque_leve.NO mudou (conferido pixel a pixel, reprocessando a partir do backup no Git); catálogo = patch + `integrada: true`.
- Integridade (checagem independente): 522/522 imagens do repositório abrem; mestre reduzida concorda 99,51% em silhueta com a HD.
- Conferência técnica (64 px): alfa duro, 1 componente por quadro, sem bordas, sem anomalia de pixels escuros; base 66 em todos; centro 38,9–42,4 (recua ≈ 3 px nos quadros 11–14, no avanço do golpe). Sem alertas de tamanho. Traço igual ao idle NO e aos ataques N e NE novos.
- **Continuidade da espada** (`docs/qualidade/evidencias/QA-LAB-002_ataque_leve_noroeste_quadros_1_4_5_6_16.png`): quadro 1 **sem espada** (combina com o idle); quadros 4–5 espada na mão do lado da câmera, apontando para a esquerda; **quadro 6 a espada aparece do outro lado, atrás da mochila, apontando para cima e à direita** — lê-se como troca de mão/salto entre 5 e 6; quadro 16 de volta na mão do lado da câmera, apontando para baixo. Conferir no jogo.
- O ataque Oeste ainda é do backup (estilo antigo): a transição O/NO é a que mais contrasta. Evidência geral: `QA-LAB-002_ataque_leve_noroeste_hd.png`.
- Teste da Godot: golpe e recuperação em S, SE, L, NE, N e NO; prints dos quadros 1, 4, 5, 6 e 16. Testes: 68.

## 0.0.25 — DIR-006 Ataque Leve Norte V01 (06/12/2026)
- Arte: integrado o **ataque leve Norte V01** (aprovado pelo Igor; commits 902b05b e 6555a97), 16 × 80 ms = 1280 ms (timing mantido), via `INTEGRADAS`. Substitui DIR-006/Norte_05.gif, preservado em `substituidas/ataque_leve_N_anterior/`. A `tentativa_reprovada.png` arquivada na pasta não foi usada. Só ataque_leve.N mudou (conferido pixel a pixel, reprocessando a partir do backup no Git); catálogo = patch + `integrada: true`.
- Integridade (checagem independente): 504/504 imagens do repositório abrem; folha mestre reduzida concorda 99,55% em silhueta com a HD.
- Conferência técnica (64 px): alfa duro, 1 componente por quadro, sem bordas, sem anomalia de pixels escuros; base 66 em todos; centro 41,8–43,0 (≈ 1 px à direita do pivô, estável). Sem alertas de tamanho. Traço igual ao idle N e ao ataque NE V01.
- Observação para o Igor: nos quadros 11–13 a espada vai para a **direita na horizontal** (corte lateral visto de costas), não para a frente/cima; conferir se o golpe "lê" como ataque para o Norte. O ataque NO ainda é do backup (estilo antigo), então a transição NO/N é a que mais contrasta.
- Evidência: `docs/qualidade/evidencias/QA-LAB-002_ataque_leve_norte_hd.png`. Teste da Godot: golpe e recuperação em S, SE, L, NE e N; prints dos quadros 11, 12, 13 e 16. Testes: 67.

## 0.0.24 — DIR-006 Ataques leves Sudeste V01, Leste V02 e Nordeste V01 (06/12/2026)
- Arte: integrados via `INTEGRADAS` os **ataques leves Sudeste V01** (commit f6d5566), **Leste V02** (f8dbdfc) e **Nordeste V01** (1c59079), aprovados pelo Igor, 16 × 80 ms = 1280 ms cada (mesmo tempo de antes). Substituem os do backup (Sudeste_53, Leste_V02_74, Nordeste_candidato_45), preservados em `substituidas/ataque_leve_{SE,L,NE}_anterior/`. Só esses três mudaram (conferido pixel a pixel, reprocessando a partir do backup no Git); catálogo = patches + `integrada: true`.
- Integridade: Leste V02 e Nordeste V01 ficaram suspensos em 57d50a4 (12 PNGs truncados em 786.444 bytes no envio); restaurados pelo ChatGPT em 5bfd6bc. Checagem independente: as 480 imagens do repositório abrem; folhas mestre restauradas concordam 99,5% em silhueta com as HD reduzidas.
- Conferência técnica (64 px): alfa duro, 1 componente por quadro, sem bordas, sem anomalia de pixels escuros; bases 66–67; centro SE 37,3–38,9, L 35,9–38,1 (quadro 8 recua ≈ 2 px no golpe), NE 36,8–37,9. Sem alertas de tamanho. A Leste V02 tem avanço do tronco no golpe (quadros 9–11), o que corrige a rigidez apontada na pré-análise da V01.
- Evidência: `docs/qualidade/evidencias/QA-LAB-002_ataques_leves_S_SE_L_NE_hd.png` (idle e ataque de cada direção). Ataque leve agora: S, SE, L, NE novos; N, NO, O do backup; SO espelho provisório.
- Teste da Godot: golpe e recuperação em SE, L e NE. Testes: 66.

## 0.0.23 — DIR-006 Ataque Leve Sul V01 (05/12/2026)
- Arte: integrado o **ataque leve Sul V01** (aprovado pelo Igor, commit 6f0b94a), 16 quadros genuínos × 80 ms = 1280 ms (mesmo tempo da variante anterior e das outras direções), via `INTEGRADAS` (primeira entrada da família ataque_leve). Substitui a variante 12 do backup, preservada em `substituidas/ataque_leve_S_variante12/`. Só ataque_leve.S mudou (conferido pixel a pixel, reprocessando a partir do backup no Git). Catálogo = `catalogo_patch.json` com `integrada: true` (o patch trazia `false`, valor de antes da integração).
- Mecânica, timing e avanço do golpe inalterados. Observação: o jogo **ainda não tem hitbox** — o golpe hoje é só animação + estado; o "manter hitbox" fica registrado para quando ela existir.
- Conferência técnica (64 px): alfa duro, 1 componente por quadro, sem bordas, sem anomalia de pixels escuros; centro 37,1–38,2; base 66–67 (quadros 12–13 com a ponta da espada na linha dos pés, sem passar do quadro). Maiores trocas: 10→11 (≈ 20%) e 13→14 (≈ 20%); 5→6 ≈ 13%.
- Pontos para o Lab: a espada já aparece no quadro 1 e some ao voltar ao Idle Sul (que não tem espada) — conferir início e recuperação; o comprimento aparente da espada encurta nos quadros 10–11 (escorço); o golpe só desce depois de ≈ 0,8 s de preparação (quadros 1–10), o que pode parecer lento para um ataque leve — mecânica mantida, decisão do Igor após o teste. Evidência: `docs/qualidade/evidencias/QA-LAB-002_ataque_leve_sul_quadros_hd.png`.
- Testes: 63 (tempo do golpe e recuperação para o Idle Sul). Teste da Godot: golpe Sul em jogo e prints dos quadros 5, 6, 10, 11, 12, 13 e 16.

## 0.0.22 — Corrida Norte V02 e Caminhada Sul V01: locomoção completa (05/12/2026)
- Arte: integradas via `INTEGRADAS`, catálogo idêntico aos patches, demais sprites intactos (conferido pixel a pixel, reprocessando a partir do backup no Git):
  - **Corrida Norte V02** (aprovada pelo Igor, commit 7d6685b; revisão extraordinária do Adendo 005), 12 × 60 ms (720 ms). Substitui a V01 da auditoria, preservada em `substituidas/corrida_N_V01/` (e a pasta candidata segue no lugar).
  - **Caminhada Sul V01** (aprovada pelo Igor, commit 2918561; Adendo 004, revoga "preservar Sul"), 8 × 110 ms (880 ms). Substitui a variante 38 do backup, preservada em `substituidas/caminhada_S_variante38/`.
- **Parado, caminhada, corrida e esquiva: 32/32 aprovadas, nenhuma variante, espelho ou fallback.** As 21 entregas da revisão de locomoção estão integradas.
- Conferência técnica: alfa duro, 1 componente por quadro, sem bordas nem anomalia de pixels escuros; bases 66 em todos os quadros nas duas. Corrida N V02: centro 33,8–35,1; **emenda 12 → 1:** o quadro 12 tem o topo 5 px mais baixo (altura 60 contra 65) e é a maior troca do ciclo junto com 11 → 12 (≈ 25% dos pixels) — conferir se o loop "afunda" no jogo. Caminhada S V01: centro 28,6–29,0; quadros 1 e 5 quase iguais (passagem neutra, já apontado pelo ChatGPT).
- Evidências: `docs/qualidade/evidencias/QA-LAB-002_corrida_norte_V02_quadros_hd.png` e `QA-LAB-002_sul_quadros_hd.png`. A corrida S (backup) tem cabeça maior e traço mais grosso que a caminhada S V01 — conferir caminhada → corrida no Sul.
- Teste da Godot: corrida N V02; parado S → caminhada S → corrida S; giro SO → S → SE; prints dos quadros 11, 12 e 1 da corrida N. Testes: 61 (locomoção inteira aprovada).

## 0.0.21 — DIR-003 Caminhada Norte V01 (05/12/2026)
- Arte: integrada a **caminhada Norte V01** (aprovada visualmente pelo Igor, commit b05a803; Adendos 004/005), 8 quadros de 110 ms (880 ms), via `INTEGRADAS`. Substitui DIR-003/Norte_47.gif, preservada em `art-source/characters/fox/substituidas/caminhada_N_Norte47/`. Só caminhada.N mudou (conferido pixel a pixel, reprocessando a partir do backup no Git); catálogo idêntico ao `catalogo_patch.json`. **Corrida Norte V01 intocada** (V02 planejada).
- Conferência técnica (64 px): alfa duro, 1 componente por quadro, sem bordas, sem anomalia de pixels escuros; base 66 em todos os quadros; centro 28,2–29,0 (< 1 px). Pernas alternam (quadros 2–4 e 6–7), cauda balança. Alertas de tamanho: nenhum.
- Evidência: `docs/qualidade/evidencias/QA-LAB-002_norte_quadros_hd.png`. Observação: a caminhada N V01 tem o mesmo traço e porte da corrida N V01 (ambas mais estreitas que o idle N do backup) — a passagem caminhada → corrida no Norte fica coerente; vale o Igor rever a corrida N no jogo antes de produzir a V02.
- Teste da Godot: parado N → caminhada N → corrida N e giro NO → N → NE com prints.

## 0.0.20 — DIR-003 Caminhada Nordeste V01 (05/12/2026)
- Arte: integrada a **caminhada Nordeste V01** (aprovada visualmente pelo Igor, commit f885b5c; Adendos 004/005), 8 quadros de 110 ms (880 ms), escala 0,64, via `INTEGRADAS`. Substitui DIR-003/Nordeste_51.gif, preservada em `art-source/characters/fox/substituidas/caminhada_NE_Nordeste51/`. Só caminhada.NE mudou (conferido pixel a pixel, reprocessando a partir do backup no Git); catálogo idêntico ao `catalogo_patch.json`.
- Conferência técnica (64 px): alfa duro, 1 componente por quadro, sem bordas, sem anomalia de pixels escuros; base 66 em todos os quadros; centro 27,0–28,6. Cauda branca íntegra sobre fundo escuro (risco do fundo branco da prévia descartado). Alertas de tamanho: nenhum.
- Evidência: `docs/qualidade/evidencias/QA-LAB-002_nordeste_quadros_hd.png` (idle NE, caminhada V01, caminhada antiga, corrida NE). A corrida NE (backup) fica mais lateral que a caminhada V01 — conferir caminhada → corrida.
- Teste da Godot: parado NE → caminhada NE → corrida NE e giro N → NE → L com prints.

## 0.0.19 — Alertas de tamanho nos comparativos (05/12/2026)
- Ideia aprovada pelo Igor: pequenas diferenças entre direções são aceitáveis ("parece feito à mão"); as que destoam muito devem ser refeitas. O comparativo automático agora marca com **moldura amarela** a direção que foge da mediana das outras da mesma família: **área média da silhueta > 15%** (todos os quadros, tamanho do jogo; 15% porque vistas de frente têm capa/mochila mais abertas) ou **altura do 1º quadro > 8%**. Lista em `ci-prints/comparativo/alertas.md`.
- Alertas atuais: corrida N V01 (área −21%), esquiva SE V03 (área +21%), esquiva N V02 (área −19%, altura −9%), esquiva SO V01 (área +16%), ataque leve NO do backup (altura −8%). Só sinalização: nenhum sprite alterado.

## 0.0.18 — DIR-003 Caminhada Sudoeste V05 (05/12/2026)
- Arte: integrada a **caminhada Sudoeste V05** (reaprovada pelo Igor; corrige o retângulo preto do quadro 8 que bloqueou a V04 em 5be6f39), 8 quadros de 110 ms (880 ms), via `INTEGRADAS`. Substitui DIR-003/Sudoeste_60.gif, preservada em `art-source/characters/fox/substituidas/caminhada_SO_Sudoeste60/`. Só caminhada.SO mudou (conferido pixel a pixel, reprocessando a partir do backup no Git); catálogo idêntico ao `catalogo_patch.json`.
- Conferência técnica: pixels escuros por quadro sem anomalia (mestre 5433–5677; quadro 8 = 5653), alfa duro, 1 componente por quadro, sem bordas, base 66 em todos os quadros (jogo). Inspeção sobre fundo verde: retângulo ausente.
- Teste da Godot: parado SO → caminhada SO → corrida SO e giro S → SO → O com prints. Igor relatou no teste do .exe as diagonais SO e NE "com sprite diferente": SO resolvida aqui; NE (Nordeste_51) segue no Adendo 004, a produzir.

## 0.0.17 — Auditoria do repositório: aprovadas pendentes e backup original (05/12/2026)
- Auditoria completa pedida pelo Igor (3 branches, 78 commits, todos os documentos e artes). Encontradas 4 artes aprovadas que nunca tinham sido integradas; agora no jogo via `INTEGRADAS`, catálogo idêntico aos patches:
  - **Idle Noroeste V01** (parado.NO, antes faltando), 8 × 150 ms;
  - **Corrida Norte V01** (corrida.N, antes faltando), 12 × 60 ms;
  - **Esquiva Sul V01** (esquiva.S, antes faltando), 16 quadros, 600 ms;
  - **Esquiva Sudoeste V01** (esquiva.SO, antes espelho do Sudeste antigo, preservado em `substituidas/esquiva_SO_espelho_SE_antigo/`), 16 quadros, 600 ms.
- Catálogo: 46/48 animações. **Parado, caminhada, corrida e esquiva completos nas 8 direções** (sem fallback). Faltam só ataque_pesado SE e SO.
- Conferência técnica das 4: alfa duro, 1 componente por quadro, sem bordas, sem retângulos opacos (nova checagem de pixels escuros por quadro; os picos da esquiva S/SO são botas e mochila, conferido visualmente).
- **Backup original no Git:** `art-source/characters/fox/backup_original_2026-12-04/` = `Project_Rebirth_Backup_Sprites.zip` byte a byte (75 arquivos + inventário; SHA256 conferidos), incluindo o **Model Sheet V02** (DIR-001). Reprocessar a partir dessa pasta reproduz exatamente todos os sprites e o catálogo atuais.
- **Caminhada Noroeste V01** (candidata) trazida da branch `arte/caminhada-noroeste-v01` para a main; a branch pode ser mantida ou apagada sem perda.
- Testes: 56 (fallback agora verificado no ataque pesado SE; esquiva a 2× com duração de 300 ms; famílias de locomoção completas). Teste da Godot: prints das 4 integradas e do ataque pesado SE faltando.

## 0.0.16 — DIR-003 Caminhada Sudeste V02 (05/12/2026)
- Arte: integrada a **caminhada Sudeste V02** (aprovada visualmente pelo Igor, commit ac6d874, Adendo 003), 8 quadros de 110 ms (880 ms), escala da caminhada L V01, via `INTEGRADAS`. Substitui DIR-003/Sudeste_25.gif, preservada em `art-source/characters/fox/substituidas/caminhada_SE_Sudeste25/`. Só caminhada.SE mudou (conferido pixel a pixel); catálogo idêntico ao `catalogo_patch.json`.
- Conferência técnica (64 px): 1 componente por quadro nas três escalas, alfa duro, sem tocar bordas; base 64–66 (pivô 67); centro horizontal estável (27,9–29,4). Quadros q e q+4 diferem 14–28% dos pixels (pernas 19–28%): há alternância, a confirmar no Lab.
- Evidência: `docs/qualidade/evidencias/QA-LAB-002_sudeste_quadros_hd.png` (idle SE, caminhada V02, caminhada antiga e corrida SE V01, todos os quadros em HD, chão comum).
- Teste da Godot: parado SE → caminhada SE → corrida SE e caminhada S → SE → L com prints; inspeção da caminhada SE. Comparativo automático atualizado no `ci-prints`.

## 0.0.15 — DIR-003 Caminhada Oeste V01 (05/12/2026)
- Arte: integrada a **caminhada Oeste V01** (aprovada visualmente pelo Igor), 8 quadros de 120 ms (960 ms), via `INTEGRADAS`. Substitui DIR-003/Oeste_48.gif, preservada em `art-source/characters/fox/substituidas/caminhada_O_Oeste48/`. Só caminhada.O mudou (conferido pixel a pixel); Sul intacta; catálogo idêntico ao `catalogo_O.patch.json`.
- Conferência técnica (64 px): 1 componente por quadro nas três escalas, alfa duro, sem tocar bordas; pés no pivô (67–68). Centro horizontal alterna entre ≈ 26,5 e ≈ 32 a cada par de quadros (≈ 6 px; caminhada L V01 varia ≈ 1 px) — conferir balanço no Lab.
- Teste da Godot: sequência parado O → caminhada O → corrida O com prints; inspeção da caminhada O.
- Decisão do Igor (05/12/2026, via chat com Claude): **todas as caminhadas no mesmo traço**. Situação: L, NO e O novas; SE e SO no Adendo 003; **NE, N e S ainda no estilo antigo e fora do roadmap** — a incluir pelo ChatGPT (S, antes "preservar intacta", entra pela decisão do Igor).

## 0.0.14 — Comparativos automáticos das 8 direções (05/12/2026)
- Proposta combinada com o ChatGPT: todo build gera `comparativo/<família>.png` (1º quadro das 8 direções em HD 1:1, linha de chão comum, estado, versão/origem, quadros × duração, altura e área no tamanho do jogo, pivô dos pés) e `comparativo/<família>_quadros.png` (todos os quadros por direção) no ramo `ci-prints`.
- Script `tools/sprites/comparativo_direcoes.py`, só leitura: não altera sprites nem catálogo. Roda também localmente: `python3 tools/sprites/comparativo_direcoes.py SAIDA`.

## 0.0.13 — DIR-005 Esquiva Oeste V01 (05/12/2026)
- Arte: integrada a **esquiva Oeste V01** (aprovada visualmente pelo Igor, commit 6c2d36c), 16 quadros genuínos, [40, 40, 30, 40] × 4 = 600 ms, escala das demais esquivas novas, via `INTEGRADAS`. Substitui DIR-005/Oeste_62.gif (1600 ms), preservada em `art-source/characters/fox/substituidas/esquiva_O_Oeste_62/`. Esquivas agora: SE, L, NE, N, NO e O novas; SO espelho provisório do Sudeste antigo; S falta.
- Só esquiva.O mudou (conferido pixel a pixel); quadro da família intacto; catálogo idêntico ao `catalogo_patch.json`. Mecânica inalterada (600 ms, 80 px, saída a 80%).
- Conferência técnica (64 px): 1 componente por quadro nas três escalas (zero pixels soltos), alfa duro, sem tocar bordas; pés no pivô do início ao fim e base entre 66 e 69 em todos os quadros (rola no chão, diferente das outras esquivas novas, que sobem 8–13 px). Centro horizontal 35,5–37,8, exceto quadros 10–11 (40,7/39,2, ≈ 4 px para a direita).
- Testes: a esquiva "lenta" usada para medir a aceleração passou a ser a do Sudoeste (espelho de 1440 ms), já que a do Oeste agora tem 600 ms. Teste da Godot: esquivas S → SE → L → NE → N → NO → O → SO em sequência; prints dos quadros 1, 8, 9, 10 e 16.

## 0.0.12 — DIR-005 Esquiva Noroeste V05 (05/12/2026)
- Arte: integrada a **esquiva Noroeste V05** (aprovada visualmente pelo Igor, commit 9a33763), 16 quadros genuínos, [40, 40, 30, 40] × 4 = 600 ms, mesma escala de N/NE/L/SE, via `INTEGRADAS`. Substitui DIR-005/Noroeste_06.gif, preservada em `art-source/characters/fox/substituidas/esquiva_NO_Noroeste_06/`. Com isso, as esquivas SE, L, NE, N e NO são novas; O é a do backup; SO segue espelho provisório; S falta.
- Só esquiva.NO mudou (conferido pixel a pixel); quadro da família intacto; catálogo idêntico ao `catalogo_patch.json`. Mecânica inalterada (600 ms, 80 px, saída a 80%).
- Conferência técnica (64 px): 1 componente por quadro nas três escalas (zero pixels soltos), alfa duro, sem tocar bordas; pés inicial/final no pivô (69/69). Centro horizontal 42,3 → 39,5 entre o 1º e o último quadro (≈ 3 px) e entre 35,5 e 42,3 ao longo da rolagem. Quadros 8–12 acima do chão (9: ≈ 13 px), como nas outras esquivas novas. Área do 1º quadro ≈ 1880 px² (NE 1730, SE 2220, N 1460).
- Adendo 003 da DIR-R01 (caminhadas SE e SO a produzir) registrado pelo ChatGPT; nenhuma caminhada alterada aqui.
- Teste da Godot: esquivas S → SE → L → NE → N → NO → O em sequência com medição; prints dos quadros 1, 7–10 e 16 no Inspecionar.

## 0.0.11 — DIR-005 Esquiva Norte V02 (05/12/2026)
- Arte: integrada a **esquiva Norte V02** (aprovada visualmente pelo Igor, commit b1ad20f), 16 quadros genuínos, [40, 40, 30, 40] × 4 = 600 ms, mesma escala de NE/L/SE, via `INTEGRADAS`. Substitui DIR-005/Norte_candidato_00.gif, preservada em `art-source/characters/fox/substituidas/esquiva_N_Norte_candidato_00/`.
- Só esquiva.N mudou (conferido pixel a pixel); quadro da família intacto; catálogo idêntico ao `catalogo_patch.json`. Mecânica inalterada (600 ms, 80 px, saída a 80%).
- Conferência técnica (64 px): 1 componente por quadro nas três escalas (zero pixels soltos), alfa duro, sem tocar bordas; quadros 3–4 com a bota no pivô; último quadro 2 px acima (como informado). **Tamanho:** 1º quadro com 59 px de altura e ≈ 1460 px² de área, contra 65 px/≈ 1730 px² da NE V03 e 63 px/≈ 2100 px² da NO (≈ 10% mais baixa) — conferir na troca NE/N/NO.
- Teste da Godot: esquivas S → SE → L → NE → N → NO em sequência com medição; prints dos quadros 1, 7–14 e 16 no Inspecionar.

## 0.0.10 — DIR-005 Esquiva Nordeste V03 (05/12/2026)
- Arte: integrada a **esquiva Nordeste V03** (aprovada visualmente pelo Igor, commit 048683d; corrige cauda duplicada, sentido da rotação e pernas esticadas), 16 quadros genuínos, [40, 40, 30, 40] × 4 = 600 ms, mesma escala de L V02 e SE V03, via `INTEGRADAS`. Substitui DIR-005/Nordeste_candidato_20.gif, preservada em `art-source/characters/fox/substituidas/esquiva_NE_Nordeste_candidato_20/`.
- Só esquiva.NE mudou (conferido pixel a pixel); quadro da família intacto; catálogo idêntico ao `catalogo_patch.json`. Mecânica inalterada (600 ms, 80 px, saída a 80%).
- Conferência técnica (64 px): 1 componente por quadro nas três escalas (zero pixels soltos), alfa duro, sem tocar bordas. Quadros 3–4 com a bota 1 px abaixo do pivô. **Quadros 7→8:** área cai ≈ 27% e o centro anda ≈ 4 px para a esquerda (enrolar da cambalhota) — conferir fluidez 7–10 no Lab.
- Teste da Godot: esquivas S → SE → L → NE → N em sequência com medição; prints dos quadros 7 a 10 no Inspecionar.

## 0.0.9 — DIR-005 Esquiva Leste V02 (05/12/2026)
- Arte: integrada a **esquiva Leste V02** (aprovada visualmente pelo Igor, commit 4a8f286; corrige a cauda duplicada do quadro 8 da V01), 16 quadros genuínos, [40, 40, 30, 40] × 4 = 600 ms, mesma escala da SE V03, via `INTEGRADAS`. Substitui o espelho provisório do Oeste, preservado em `art-source/characters/fox/substituidas/esquiva_L_espelho_O/`.
- Só esquiva.L mudou (conferido pixel a pixel); quadro da família intacto; catálogo idêntico ao `catalogo_patch.json`. Mecânica inalterada (600 ms, 80 px, saída a 80%).
- Conferência técnica (64 px): 1 componente por quadro nas três escalas (zero pixels soltos), alfa duro, sem tocar bordas; pés do 1º quadro no pivô, último 1 px acima. Silhueta lateral ≈ 4% mais baixa e ≈ 20% menor em área que o 1º quadro da SE V03 (vista de perfil é mais estreita) — conferir no Lab.
- Teste da Godot: esquivas S → SE → L → NE em sequência com medição; prints dos quadros 1, 8 e 16 no Inspecionar.

## 0.0.8 — DIR-005 Esquiva Sudeste V03 (05/12/2026)
- Arte: integrada a **esquiva Sudeste V03** (aprovada visualmente pelo Igor, commit 1766a0a), 16 quadros genuínos, durações [40, 40, 30, 40] × 4 = 600 ms, via `INTEGRADAS`. Substitui DIR-005/Sudeste_V02_71.gif, preservada em `art-source/characters/fox/substituidas/esquiva_SE_Sudeste_V02_71/`.
- O **Sudoeste continua espelho provisório do Sudeste antigo** (pixel a pixel igual); demais sprites e quadro da família intactos. Entrada do catálogo = `catalogo_patch.json` + `pixels_soltos_removidos: 0` (medido).
- Mecânica sem mudança: 600 ms, 80 px, recuperação a partir de 80%. Como o clipe já tem 600 ms, toca em velocidade 1× (os outros seguem acelerados).
- Conferência técnica (jogo 64 px): 1 componente por quadro nas duas escalas (zero pixels soltos); sem recorte, mas o topo da cabeça no quadro 16 encosta na borda superior do quadro de 64 px; pés do último quadro ≈ 3 px acima do pivô (primeiro quadro no pivô); área do 1º quadro ≈ 2,5% menor que a do Sudeste antigo, dentro da faixa das outras direções.
- Teste da Godot: esquivas S → SE → L em sequência com medição (600 ms/80 px); prints dos quadros 10, 11 e 16 no Inspecionar. Lab: `ShowFrame`/`Resume` para o teste automático.

## 0.0.7 — DIR-003 Caminhada Leste V01 (05/12/2026)
- Arte: integrada a **caminhada Leste V01** (aprovada visualmente pelo Igor, QA-LAB-002), 8 quadros de 110 ms (880 ms), via `INTEGRADAS`, a partir do commit b625fa9. Substitui DIR-003/Leste_52.gif, preservada em `art-source/characters/fox/substituidas/caminhada_L_Leste52/`. Caminhada Sul e demais sprites intactos (conferido pixel a pixel); entrada do catálogo idêntica ao `catalogo_L.patch.json`.
- Script: `INTEGRADAS` aceita `pixels_soltos_removidos` informado na padronização (aqui 1).
- Medição (jogo 64 px): centro horizontal estável entre quadros (24,9–26,0) e alinhado ao idle L (24,7); pés no pivô. Topo da cabeça a 1–3 px da borda do quadro (sem recorte).
- Teste da Godot: sequência Idle L → Caminhada L → Corrida L com prints; inspeção da caminhada L e do idle O. Quadro comparativo em `docs/qualidade/evidencias/QA-LAB-002_leste_quadros_hd.png`.

## 0.0.6 — DIR-003 Caminhada Noroeste V02 (05/12/2026)
- Arte: integrada a **caminhada Noroeste V02** (aprovada visualmente pelo Igor), 8 quadros de 120 ms (960 ms), no quadro e pivô atuais da caminhada. Substitui o espelho provisório do NE (0.0.4). Validação jogável pendente.
- Trazida da branch `arte/caminhada-noroeste-v01` (commit eafa22c) **só a pasta** `candidatas/DIR-003_Caminhada_Noroeste_V02/`; documentos da branch não foram mesclados. Entrada do catálogo idêntica ao `catalogo_NO.patch.json`; demais sprites e Sul intactos (conferido pixel a pixel).
- Medição (jogo 64 px): o centro horizontal da silhueta varia **≈ 10 px entre quadros** (21–31; na caminhada NE varia ≈ 2 px) e a base dos pés fica ≈ 2 px abaixo do pivô. Pode aparecer como balanço lateral/afundar no Lab — conferir.
- Espelho antigo preservado em `art-source/characters/fox/substituidas/caminhada_NO_espelho_NE/`.

## 0.0.5 — DIR-004 Corrida Sudeste V01 (05/12/2026)
- Arte: integrada a **corrida Sudeste** (DIR-004 V01, aprovada visualmente pelo Igor), 12 quadros de 60 ms (loop experimental de 720 ms), no quadro e pivô atuais da corrida (mestre 280×296, jogo 70×74, HD 140×148). Substitui o espelho provisório do Sudoeste. Validação jogável pendente.
- Escala 3,94% abaixo do alvo (definida pelo ChatGPT para não recortar); no jogo, área da silhueta ≈ 7% menor que as outras corridas — conferir no Lab.
- Integração pelo bloco `INTEGRADAS` do script, lendo direto de `art-source/characters/fox/candidatas/DIR-004_Corrida_Sudeste_V01/`; entrada do catálogo idêntica ao `catalogo_SE.patch.json`. Demais sprites e quadro da família idênticos (conferido pixel a pixel).
- Espelho antigo preservado em `art-source/characters/fox/substituidas/corrida_SE_espelho_SO/`.
- Testes: corrida SE aprovada, 12 × 60 ms; teste da Godot corre para Sudeste e tira prints da corrida L, SE e S.

## 0.0.4 — Caminhada Noroeste (05/12/2026)
- Igor viu a raposa subir em diagonal para a esquerda "sem animação" ao andar (correndo não acontecia). Causa: a caminhada NO usava a variante 40 do backup, que não é uma caminhada (pose quase parada, 300 ms por quadro), então parecia deslizar.
- Troca provisória: caminhada NO = espelho da caminhada NE (DIR-003/Nordeste_51), 8 quadros de 120 ms, marcada como espelho provisório no Lab (bolsinha troca de lado). Demais sprites idênticos. Folhas antigas preservadas em `art-source/characters/fox/substituidas/caminhada_NO_variante40/`.
- Pendência de arte: a caminhada NO verdadeira precisa ser gerada (não estava na lista das 28 do DIR-R01).

## 0.0.3 — Esquiva: investigação QA-LAB-001 (05/12/2026)
- Causa da esquiva lenta/travada: o estado durava o GIF inteiro (16 quadros, 1280–1600 ms) e travava comando e direção do início ao fim.
- Esquiva agora com duração configurável, padrão **600 ms**: a animação toca acelerada, com todos os quadros e sem alterar os GIFs. Distância 80 px (antes 72), deslocamento preso ao progresso da animação.
- Recuperação: a partir de 80% da esquiva, mover o direcional sai andando/correndo e um comando guardado começa na hora; sem direcional, a esquiva vai até o fim.
- Animation Lab: controle "Duração", botões e teclas **1/2/3 = 0,50/0,60/0,70 s** para o teste A/B, medição da última esquiva (ms, px, FPS); distância em px (antes dizia px/s).
- Testes: duração e distância em 0,50/0,60/0,70 s, cancelamento, todos os quadros exibidos; o teste da Godot mede a esquiva real no motor.
- Valores em teste, não decisão final: dependem dos testes jogáveis do Igor (QA-LAB-001). Modo Inspecionar mantém o tempo original dos GIFs.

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


## DIR-006 Ataque Leve Nordeste V02 — 06/12/2026
Igor aprovou visualmente V02. Revisão corretiva da V01: pés apoiados em especial Q7–11, espada na direita anatômica, orientação NE preservada. A revisão não aumenta a contagem histórica 29/37. Fonte RGBA 1338×1175, 4×4; escala uniforme 0,96, alfa binarizado em 128, maior componente 8-conexo preservado em cada escala. 16 hashes distintos por escala, margens livres, 16×80ms=1280ms; mestre 328×288 pivô (164,269), HD 164×144 (82,134), jogo 82×72 (41,67). Área média jogo 1749,75, altura Q1 62; comparação preliminar com mediana histórica 1802,1875 e altura 62, sem alerta (não recalculada contra ativos atuais). QA.json registra métricas. Inspeção HD branco sem retângulo visível; demais evidências disponíveis, revisão independente pendente. QA-INTEGRIDADE-001: hashes dos blobs conferidos antes de publicar; manifesto na candidata. Claude: conferir máscaras GIF, fundos e comparativos atuais, integrar exclusivamente ataque_leve.NE via INTEGRADAS após validação, preservar V01 e demais ativos; manter timing e mecânica. Testar apoio Q7–11, continuidade da lâmina e recuperação Q16→idle no Lab. Integração e aprovação jogável pendentes. Próxima revisão Norte V02 mediante autorização individual.
Pasta: art-source/characters/fox/candidatas/DIR-006_Ataque_Leve_Nordeste_V02/


## DIR-006 Ataque Leve Norte V02 — 06/12/2026
Igor aprovou visualmente V02. Revisão corretiva da V01: pés apoiados especialmente Q6–11, espada na direita anatômica, vista traseira Norte. Contagem histórica 29/37 inalterada. Fonte preservada, escala uniforme 0,96, alfa binarizado em 128 e maior componente 8-conexo por escala. 16 hashes distintos por escala, margens livres; 16×80ms=1280ms; mestre 328×288 pivô (164,269), HD 164×144 (82,134), jogo 82×72 (41,67). Área média jogo 1597,4375, altura Q1 59; comparação preliminar com mediana histórica 1802,1875 e altura 62, sem alerta (>15% área, >8% altura); recalcular contra ativos atuais. QA.json contém métricas. Inspeção HD branco e verde sem retângulo visível; demais evidências disponíveis. GIF 16 quadros, 80ms cada, máscaras idênticas à folha HD. QA-INTEGRIDADE-001: hashes dos blobs conferidos antes de publicar; manifesto na candidata. Claude: conferir QA e comparativos atuais, integrar exclusivamente ataque_leve.N via INTEGRADAS após validação, preservar V01 e demais ativos; manter timing/mecânica. Testar apoio Q6–11 e recuperação Q16→idle. Integração e aprovação jogável pendentes. Próxima revisão Noroeste V03 mediante autorização individual.
Pasta: art-source/characters/fox/candidatas/DIR-006_Ataque_Leve_Norte_V02/


## DIR-006 Ataque Leve Noroeste V03 — 06/12/2026
Igor aprovou visualmente V03. Revisão corretiva da V02: continuidade da espada na direita anatômica, especialmente Q5–6; orientação NO preservada, pés apoiados. Atenção Q10–11 e Q16→idle: oclusão da empunhadura pela cabeça e retorno da lâmina exigem teste jogável. Contagem histórica 29/37 inalterada. Fonte RGBA 1338×1175 preservada; escala 0,96, alfa binário limiar 128, maior componente 8-conexo em cada escala; 16 hashes distintos por escala, margens livres. 16×80ms=1280ms; mestre 328×288 pivô (164,269), HD 164×144 (82,134), jogo 82×72 (41,67). Área média jogo 1670,75, altura Q1 60; comparação histórica preliminar 1802,1875/62 sem alerta; recalcular contra ativos atuais. QA.json registra métricas. Inspeção HD branco e verde sem resíduos evidentes após tratamento. QA-INTEGRIDADE-001: hashes dos blobs conferidos antes de publicar; manifesto na candidata. Claude: conferir máscaras GIF, fundos e comparativos, integrar exclusivamente ataque_leve.NO via INTEGRADAS após validação, preservar V02 e demais ativos, manter timing/mecânica. Revisões NE/N/NO produzidas e aprovadas visualmente; integração e teste jogável permanecem pendentes. Confirmar integração O/SO e retestar família antes de avançar DIR-007.
Pasta: art-source/characters/fox/candidatas/DIR-006_Ataque_Leve_Noroeste_V03/


## DIR-004 Corrida Leste V02 — aprovação visual (06/12/2026)
Igor aprovou a revisão de identidade do Adendo 006: focinho, capa cinza dourada, mochila e proporções próximas do idle/caminhada Leste. 31/43 aprovações históricas (1/5 corridas do adendo); integração e validação jogável pendentes. Fonte 1448×1086 preservada, 12 quadros distintos, alfa binário limiar 128, maior componente 8-conexo, redução uniforme 0,87, âncora comum fonte (175,325), preservando fases aéreas Q4–5 (pés 6–7 px acima do pivô em jogo). Mestre 280×296 pivô (140,269), HD 140×148 (70,134), jogo 70×74 (35,67). 12×80ms=960ms, conserva timing da corrida L ativa, sem alteração mecânica; GIF com máscaras idênticas ao HD. Zero pixels soltos removidos, margens livres, inspeção branco/verde nas três escalas sem resíduos evidentes. Área média jogo 1603,33 vs mediana das outras sete corridas 1797,92 (−10,82%), altura Q1 64 vs 63 (+1,59%), sem alertas Adendo 005. Pixels quase pretos fonte 1165–1393, mestre 873–1077, HD 213–276, jogo 53–73. Claude: integrar exclusivamente corrida.L via INTEGRADAS, preservar Leste_03.gif e ativos anteriores, verificar transições idle/caminhada/corrida, Q4–5 voo e Q12→1, velocidade, ancoragem e CI; não alterar mecânica nem demais direções. Próxima corrida NE após autorização individual. Piloto Sul e esquiva em validação separada; DIR-007 bloqueada.
Pasta: art-source/characters/fox/candidatas/DIR-004_Corrida_Leste_V02/


## DIR-004 Corrida Nordeste V03 — aprovação visual (06/12/2026)
Igor solicitou corrigir a perna direita da V02, que levantava sem avançar; aprovou V03 com extensão mais visível nos Q2–4 e Q8. 32/43 aprovações históricas, 2/5 corridas do Adendo 006. Originais V02/V03 preservados. Fonte V03 1182×1330, 12 quadros distintos, alfa binário limiar 128, maior componente 8-conexo, escala uniforme 0,72, âncora fonte (149,410); mestre 280×296 pivô (140,269), HD 140×148 (70,134), jogo 70×74 (35,67). 12×80ms=960ms preservando timing ativo NE. GIF máscaras iguais HD, zero pixels soltos removidos, margens livres, inspeção branco/verde três escalas sem resíduos evidentes. Quase pretos fonte 1957–2254, mestre 959–1170, HD 244–296, jogo 56–82. Área média 1453,83 vs mediana de seis outras corridas ativas 1791,875 (−18,87%, alerta Adendo 005); altura Q1 64 vs 62,5 (+2,4%). Comparação com caminhada NE 1662 px² (−12,53%). Investigar proporção visual antes de integrar definitivamente; não ampliar automaticamente escala pois margem superior limitada. Claude: conferir comparativo das sete direções ativas, transições idle/caminhada/corrida NE, alternância direita/esquerda Q2–4/Q8, loop Q12→1 e pivô; integrar exclusivamente corrida.NE como candidata reversível após QA, preservar Nordeste_32.gif e demais ativos; manter timing/mecânica. Integração, CI e validação jogável pendentes. Próxima corrida NO após autorização. Piloto Sul/esquiva independentes, DIR-007 bloqueada.
Pasta: art-source/characters/fox/candidatas/DIR-004_Corrida_Nordeste_V03/
