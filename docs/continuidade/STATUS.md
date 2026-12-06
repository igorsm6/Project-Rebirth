# Checkpoint oficial — 05/12/2026
## Comece aqui ao abrir novo chat
Leia AGENTS.md, PROTOCOLO.md, DECISOES.md, docs/GDD_Master.md, README.md, CHANGELOG.md, docs/arte/PROMPTS_REGENERACAO.md e consulte o head atual. Este checkpoint não substitui nem reescreve o GDD histórico.

## Identidade
Project Rebirth: fantasia medieval em pixel art, animais antropomórficos, simulação de vida/agricultura + Action RPG; mundo Aetheryn, Primeiro Eco, Vael, Ressonância, Legado Vivo, Fios do Destino, cinco protagonistas planejados, 35 módulos conceituais. PC primeiro, Godot .NET/C#, offline. P01–P20 aprovadas conceitualmente, marca final pendente. Vertical slice Ecos de um Novo Começo. Excelência antes de quantidade.

## Engenharia
D00 auditoria histórica não certificada como completa; D00.04 auditoria de testes era a próxima etapa histórica. Repositório antigo capsula-monstrinhos preservado. D01 mínimo + D02 Animation Lab funcional, não fundação completa. D03–D13 permanecem roadmap do GDD. CI inicial 47411650978 passou. Head observado 31bedbc0603c1ebd9ff5aff03765f1a563002cc5 corrige exportação sem C# (Rebirth.Game.sln e checagem data_*); verificar execução mais recente antes de afirmar resultado. O CHANGELOG registra integração NE, teste de catálogo 43/48, demais sprites preservados e teste de transições. Validação jogável humana ainda pendente.
CI 47482797551 (head 8a9bcf5, 05/12/2026) passou: 33 testes do domínio, Lab com prints (ramo ci-prints: 08_parado_nordeste, 15–17 parado N/NE/L) e, pela primeira vez, o jogo **exportado** rodando o teste automático. O .exe anterior (CI 47411650978) saía sem o código C# e não abria; o novo artefato ProjectRebirth-AnimationLab-Windows inclui a pasta data_Rebirth.Game_windows_x86_64 e um LEIA-ME. A execução no Windows ainda não foi confirmada por Igor.

## Arte
DIR-001 V02 referência obrigatória: raposa robusta, focinho branco saliente, nariz preto triangular, olhos castanhos, sem topete grande, capa cinza dourada, mochila, camisa branca, tiras, broche, luvas, botas, bolsinha esquerda anatômica, uma cauda. Sem espelhos finais. A direção deve permanecer fixa, oito poses genuínas para idle, fundo transparente, pés ancorados. 
DIR-R01: 28 regenerações no plano revisto. 1/28 aprovada visualmente e integrada (Idle NE V01); 0/28 aprovadas jogavelmente. Faltam Idle NO, corrida N e SE, todas as 8 esquivas, 8 ataques leves e 8 pesados (27 restantes). Total de 43/48 disponíveis para protótipo, não arte final.
DIR-002 Idle NE V01: aprovada visualmente por Igor em 05/12; 8 quadros 150ms, loop 1200ms; mestre 192x280 por quadro, jogo 48x70, HD 96x140. GIF e folhas em art-source/characters/fox/integradas/DIR-002_Idle_Nordeste_V01/ conforme CHANGELOG. Imagem original gerada a partir do Model Sheet V02, oito poses 4x2, traseira três quartos olhando para direita; respiração/cauda/orelhas suaves, sem arma ou espelho. Oscilação horizontal estimada 2,7px em jogo; conferir no Lab. Testar respiração, loop, pés, 64/128px, transição N-NE-L, caminhada NE para idle NE, erros na Godot.
Próxima produção: DIR-002 Idle Noroeste V01, 8 quadros, traseira três quartos olhando para cima/esquerda, sem espelhar, mesmo personagem; aguardar aprovação de início de Igor. Em paralelo validar NE com executável corrigido. Não avançar categorias sem aprovação.

## Recuperação histórica REC-001
GDD Master, backup artístico 75 arquivos (62 GIF/13 PNG), 13 referências, inventário e catálogo íntegros. Arquivos privados de conversa em Word (3 partes e ideia: 971 imagens incorporadas), Bíblia Volume I, manifesto histórico D00.09 e texto Claude preservados por Igor no ChatGPT; OCR integral e cruzamento ainda pendentes. Não assumir completude. Especificações detalhadas P11–P17, listas e outras lacunas descritas no GDD exigem recuperação. Não publicar transcrições privadas em repo público.

## Atualização DIR-002 — Idle Noroeste V01 (05/12/2026)
Produção autorizada por Igor e candidato gerado sem espelhamento; aguarda aprovação visual. GIF 8 quadros, 150 ms, loop 1200 ms, ficha e prompt em `art-source/characters/fox/candidatas/DIR-002_Idle_Noroeste_V01/`. Ainda não integrado; 1/28 aprovadas visualmente, 0/28 jogáveis. Próximo passo: avaliação visual Noroeste, preparar integração após aprovação; testar Nordeste no Lab. Não considerar a proposta anterior de início pendente.

## Aprovação visual Idle Noroeste (05/12/2026)
Igor aprovou V01; 2/28 aprovadas visualmente, 1/28 integrada, 0/28 validadas jogavelmente; 43/48 no catálogo ativo. Folhas mestre, HD e jogo e patch NO publicados na pasta candidata indicada acima. Claude deve integrar apenas NO, testar 44/48 e exportar build. Próxima produção após autorização: corrida Norte (12 quadros); validar NE e NO no Lab.

## Primeiro teste Windows — QA-LAB-001
Igor confirmou execução jogável no Windows e relatou esquiva lenta/travada. Evidência privada: gravação de 49,73s; ver docs/qualidade/QA-LAB-001.md. Investigação de timing e controle pendente, sem alterar código ou validar definitivamente as animações. Próxima produção artística continua corrida Norte após autorização.

## DIR-004 Corrida Norte V01 — produção candidata (05/12/2026)
Igor autorizou produção enquanto Claude investiga QA-LAB-001. GIF 12 quadros 60ms, loop 720ms experimental, referência e prompt em art-source/characters/fox/candidatas/DIR-004_Corrida_Norte_V01/. Aguarda aprovação visual. Catálogo observado 43/48; Idle NO ainda não integrada. Próximo passo avaliar corrida Norte; não alterar esquiva nem integrar candidato antes de aprovação.

## QA-LAB-001 (esquiva) — 05/12/2026
Investigação técnica concluída por Claude (ver docs/qualidade/QA-LAB-001.md). Esquiva padrão 600 ms (antes o GIF inteiro, 1,3–1,6 s), 80 px, recuperação a partir de 80%. CI 47484596652 passou e mediu 603 ms/80 px na Godot. Lab com teste A/B nas teclas 1/2/3 (0,50/0,60/0,70 s). Aguardando teste jogável do Igor para fixar a duração.

## Caminhada Noroeste — 05/12/2026
Teste humano do Igor: andando para NO a raposa deslizava sem animação (correndo, não). A variante 40 do backup não é caminhada. Substituída por espelho provisório da caminhada NE (CHANGELOG 0.0.4); folhas antigas preservadas. **Nova pendência de arte: caminhada NO genuína**, fora da lista das 28 do DIR-R01 — decisão de incluí-la cabe ao Igor.

## Aprovação Corrida Norte e atualização QA (05/12/2026)
3/28 aprovadas visualmente; catálogo observado 43/48, Idle NO pendente de integração. Corrida Norte V01 padronizada com redução uniforme 11,36% do alvo por área para caber no quadro; entrega em art-source/characters/fox/candidatas/DIR-004_Corrida_Norte_V01/. Integrar apenas corrida.N; validação humana pendente. Claude relata QA-LAB-001 corrigida, 603ms/80px, 39 testes; aguarda avaliação de Igor. Próxima produção após autorização: Corrida Sudeste V01 (12 quadros, sem espelho).

## DIR-004 Corrida Sudeste V01 — candidata (05/12/2026)
Igor autorizou produção; 12 quadros de 60ms, 720ms experimental, sem espelho. GIF e ficha em art-source/characters/fox/candidatas/DIR-004_Corrida_Sudeste_V01/. 4/28 produzidas, 3/28 aprovadas visualmente no plano original; catálogo observado 43/48. Sudeste aguarda avaliação; conferir perspectiva frontal diagonal versus Leste e contorno. Após aprovação padronizar e integrar com Claude. Não substituir espelho provisório antes disso.

## DIR-R01 — Adendo 001 (05/12/2026)
Igor aprovou incluir DIR-003 Caminhada Noroeste genuína (8 quadros, sem espelho, Model Sheet V02). Total vigente 29: idle 2, caminhada 1, corrida 2, esquiva 8, ataque leve 8, ataque pesado 8. 4/29 produzidas, 3/29 aprovadas visualmente; corrida SE V01 aguarda aprovação. Próxima produção após finalizar avaliação e entrega da corrida SE: caminhada NO. Substituir espelho provisório só após aprovação e integração; validar no Lab. O total 28 acima é histórico, não vigente. Não altera catálogo ativo.

## Corrida Sudeste V01 — aprovação visual (05/12/2026)
4/29 produzidas e aprovadas visualmente. Sudeste padronizada e publicada na pasta candidata, aguardando integração Claude e validação humana. Escala reduzida 3,94% do alvo para manter quadro/pivô. Próxima produção após autorização: DIR-003 Caminhada Noroeste V01, 8 quadros genuínos, sem espelho; depois DIR-005. Não afirmar integração de SE até catálogo ativo confirmar.

## DIR-004 Corrida Sudeste V01 — integração técnica (Claude, 05/12/2026)
Integrada conforme CHANGELOG 0.0.5 a partir do commit c265746; espelho provisório substituído e preservado em `substituidas/`. Só corrida.SE mudou (conferido pixel a pixel). Validação jogável pendente (Igor): escala ≈ 7% menor em área, distinção L × SE, pernas/braços, transições.

## Ideias futuras (05/12/2026)
Igor apresentou propostas de itens narrativos, registros históricos reais, ficha de identidade, XP e árvores profissionais com três missões de mestre e mistério da fusão humana/animal com decisão final. Registradas como propostas não canônicas em docs/game-design/propostas/GD-021-023_IDEIAS_FUTURAS.md. Não alterar escopo atual nem roadmap DIR-R01. Caminhada NO V01 candidata preservada em branch arte/caminhada-noroeste-v01; main ainda não incorporou o candidato. Amadurecer ideias antes de qualquer aprovação.

## Caminhada NO V02 (05/12/2026)
Igor autorizou refinamento da cabeça/focinho; V01 e V02 preservadas em `arte/caminhada-noroeste-v01`, commit V02 5d91ec318cdf122cc28c570aa79940132878456e. V02 com oito quadros 120ms, um focinho à esquerda, transparência corrigida; aguarda avaliação visual. 5/29 direções produzidas, 4/29 aprovadas visualmente. Não substituir assets ativos nem contar revisão como nova direção. Incorporar branch por revisão segura após aprovação.

## QA-LAB-002 — caminhada lateral
Igor detectou mudança de estilo em caminhada L/O no teste Windows; Sul pode permanecer. Relatório docs/qualidade/QA-LAB-002.md. Proposta de adicionar duas regenerações (29→31), ainda não aprovada; plano vigente 29. Caminhada NO V02 ainda aguarda avaliação. Não alterar ativos.

## DIR-R01 — Adendo 002 aprovado (05/12/2026)
Igor aprovou Leste e Oeste da caminhada (8 quadros cada), total vigente 31: idle 2, caminhada 3, corrida 2, esquiva 8, ataque leve 8, ataque pesado 8. Preservar Sul e demais direções. Model Sheet V02 obrigatório; sem espelhos finais. 5/31 produzidas (NO V02 candidata, branch arte/caminhada-noroeste-v01), 4/31 aprovadas visualmente. Próximo: avaliar NO V02, depois L e O com aprovação individual, antes de esquivas. QA-LAB-002 aberto. Totais anteriores são históricos; nenhuma alteração dos sprites ativos.

## Caminhada NO V02 aprovada (05/12/2026)
5/31 produzidas e aprovadas visualmente. V02 padronizada em branch arte/caminhada-noroeste-v01, commit eafa22cc54d4f60d103b40adbdac0e9718e31525; Claude deve copiar somente pasta candidata V02 (e preservar V01 no histórico), sem sobrescrever documentação posterior da main. Integração e validação pendentes. Próxima produção após autorização: Caminhada Leste, 8 quadros; depois Oeste. Evidência visual adicional QA-LAB-002 em docs/qualidade/evidencias/QA-LAB-002_comparativo.webp mostra diferenças também em diagonais, não autoriza expansão; preservar Sul.

## DIR-003 Caminhada Noroeste V02 — integração técnica (Claude, 05/12/2026)
Integrada conforme CHANGELOG 0.0.6 (só a pasta da branch arte/caminhada-noroeste-v01). Só caminhada.NO mudou; Sul intacta. Ponto de atenção medido: centro horizontal varia ≈ 10 px entre quadros em 64 px (NE ≈ 2 px) e pés ≈ 2 px abaixo do pivô. Validação jogável pendente (Igor).

## Caminhada Leste V01 — candidata (05/12/2026)
Igor autorizou geração conforme QA-LAB-002. 6/31 produzidas, 5/31 aprovadas visualmente. GIF 8 quadros 110ms, loop 880ms; referência Idle Leste e Model Sheet V02. Pasta art-source/characters/fox/candidatas/DIR-003_Caminhada_Leste_V01/. Aguardar avaliação visual, depois padronizar; próxima Oeste. Não alterar Sul nem ativo.

## Caminhada Leste V01 aprovada (05/12/2026)
6/31 produzidas e aprovadas visualmente. Leste padronizada, publicada em art-source/characters/fox/candidatas/DIR-003_Caminhada_Leste_V01/; redução 2,97% da escala calculada, um pixel solto removido, sem recorte. Integração e validação pendentes. Catálogo atual confirma Caminhada NO V02 integrada, validação jogável pendente. Próxima produção após autorização: Caminhada Oeste V01, 8 quadros, Idle Oeste e Model Sheet V02 obrigatórios. Preservar Sul. QA-LAB-002 aberto.

## Caminhada Oeste V01 candidata (05/12/2026)
Igor autorizou geração; 7/31 produzidas e 6/31 aprovadas visualmente. GIF 8 quadros 120ms, loop 960ms; pasta art-source/characters/fox/candidatas/DIR-003_Caminhada_Oeste_V01/. Referências Model Sheet V02, Idle Oeste e movimento antigo; transparência corrigida. Aguarda avaliação visual e integração. Após aprovação, revisar locomoção no Lab (QA-LAB-002) antes de esquiva Sul. Preservar Sul.

## DIR-003 Caminhada Leste V01 — integração técnica (Claude, 05/12/2026)
Integrada conforme CHANGELOG 0.0.7 (commit b625fa9); só caminhada.L mudou, Sul intacta. Centro e pés estáveis e alinhados ao idle L. Observação para QA-LAB-002: a corrida L mantém o estilo antigo (contorno grosso, focinho curto), então o contraste agora aparece na passagem caminhada → corrida. Validação jogável pendente (Igor).

## Caminhada Oeste V01 aprovada (05/12/2026)
7/31 produzidas e aprovadas visualmente. Oeste padronizada na pasta art-source/characters/fox/candidatas/DIR-003_Caminhada_Oeste_V01/, redução 1,99% do alvo, sem recorte. Integração e validação pendentes. Correções de locomoção visualmente concluídas; revisar Lab QA-LAB-002 após integração de L/O e demais aprovadas; próxima produção proposta DIR-005 Esquiva Sul (16 quadros), após autorização. Preservar Sul, não ampliar escopo sem aprovação.

## Esquiva Sul V01 candidata (05/12/2026)
Igor autorizou geração DIR-005. 8/31 produzidas, 7/31 aprovadas visualmente. 16 quadros, 600ms experimental, pasta art-source/characters/fox/candidatas/DIR-005_Esquiva_Sul_V01/. Aguarda avaliação visual; conferir rotação/aterrissagem e contornos. QA-LAB-001 e QA-LAB-002 continuam pendentes de validação humana. Não integrar até aprovação.

## Esquiva Sul V01 aprovada (05/12/2026)
8/31 produzidas e aprovadas visualmente. Sul padronizada, publicada em art-source/characters/fox/candidatas/DIR-005_Esquiva_Sul_V01/; margem sem recorte, escala -1%, 16 quadros 600ms. Integração e validação humana pendentes. Próxima produção após autorização: Esquiva Sudeste V01, 16 quadros genuínos, Model Sheet V02. QA-LAB-001/002 independentes; não alterar código de esquiva ou ativos existentes.

## Esquiva Sudeste V01 candidata (05/12/2026)
Igor autorizou produção. 9/31 produzidas, 8/31 aprovadas visualmente. GIF 16 quadros distintos, 600ms experimental, pasta art-source/characters/fox/candidatas/DIR-005_Esquiva_Sudeste_V01/. Aguarda aprovação visual; verificar transição da rotação e contorno. Nenhum ativo alterado. Próximo: padronizar após aprovação, depois Esquiva Leste mediante autorização. QA-LAB-001/002 ainda pendentes de validação humana.

## Esquiva Sudeste V03 aprovada (05/12/2026)
Igor solicitou revisão da mão do quadro 11 (V02) e postura do quadro 10 (V03), aprovou V03 visualmente. 9/31 produzidas e aprovadas; folhas e histórico em art-source/characters/fox/candidatas/DIR-005_Esquiva_Sudeste_V03/. Integração Claude e validação jogável pendentes; escala 0,914474, 16 quadros/600ms. Próxima produção: Esquiva Leste V01 após autorização. Nenhum ativo alterado.

## DIR-005 Esquiva Sudeste V03 — integração técnica (Claude, 05/12/2026)
Integrada conforme CHANGELOG 0.0.8 (commit 1766a0a). Só esquiva.SE mudou; SO segue espelho provisório do Sudeste antigo. Mecânica inalterada. Pontos para o Lab: quadros 10/11, pés do último quadro ≈ 3 px acima do pivô, cabeça encostando na borda no quadro 16 (64 px). Validação jogável pendente (Igor); QA-LAB-001/002 abertos.

## Esquiva Leste V01 candidata (05/12/2026)
Igor autorizou produção. 10/31 produzidas, 9/31 aprovadas visualmente. 16 quadros distintos, 600ms experimental, folha original e GIF em art-source/characters/fox/candidatas/DIR-005_Esquiva_Leste_V01/. Avaliar perfil, transição 7–11 e contornos; padronizar após aprovação. Próxima NE mediante autorização. Não alterar ativos nem gameplay.

## Esquiva Leste V02 aprovada (05/12/2026)
Igor detectou cauda duplicada no quadro 8 da V01, corrigida na V02 e aprovada visualmente. 10/31 produzidas e aprovadas. Folhas e histórico em art-source/characters/fox/candidatas/DIR-005_Esquiva_Leste_V02/; escala 0,914474, 16 quadros/600ms, zero pixels desconectados, sem recorte mestre. Integração Claude e validação jogável pendentes. Próxima Nordeste após autorização. Nenhum ativo alterado.

## DIR-005 Esquiva Leste V02 — integração técnica (Claude, 05/12/2026)
Integrada conforme CHANGELOG 0.0.9 (commit 4a8f286). Só esquiva.L mudou; espelho anterior preservado. Mecânica inalterada. Pontos para o Lab: quadro 8 (cauda única), tamanho do perfil vs SE V03, transições SE/L/NE. Validação jogável pendente (Igor); QA-LAB-001/002 abertos.

## Esquiva Nordeste V01 candidata (05/12/2026)
Igor autorizou produção. 11/31 produzidas, 10/31 aprovadas visualmente. 16 quadros distintos, 600ms experimental, original e GIF em art-source/characters/fox/candidatas/DIR-005_Esquiva_Nordeste_V01/. Revisar possível cauda duplicada quadro 6, orientação 8–10 e contornos. Não integrar antes da aprovação. Próxima Norte após autorização.

## Esquiva Nordeste V03 aprovada (05/12/2026)
Igor solicitou correções de cauda quadro 6, orientação 8–9 e pernas flexionadas 8–9. V03 aprovada visualmente. 11/31 produzidas e aprovadas. Folhas e histórico em art-source/characters/fox/candidatas/DIR-005_Esquiva_Nordeste_V03/; escala 0,914474, 16 quadros/600ms, zero pixels desconectados, sem recorte nas três resoluções. Integração Claude e validação jogável pendentes. Próxima Norte após autorização. Nenhum ativo alterado.

## DIR-005 Esquiva Nordeste V03 — integração técnica (Claude, 05/12/2026)
Integrada conforme CHANGELOG 0.0.10 (commit 048683d). Só esquiva.NE mudou; anterior preservada. Mecânica inalterada. Ponto para o Lab: salto de tamanho/posição entre os quadros 7 e 8; transições L/NE/N. Validação jogável pendente (Igor); QA-LAB-001/002 abertos.

## Esquiva Norte V01 candidata (05/12/2026)
Igor autorizou produção. 12/31 produzidas, 11/31 aprovadas visualmente. 16 quadros distintos, GIF 600ms, original em art-source/characters/fox/candidatas/DIR-005_Esquiva_Norte_V01/. Revisar possível duplicação de cauda quadro 7 e orientação dos quadros 9–15 (tendência a Nordeste). Não integrar antes da aprovação. Próxima NO após autorização.

## Esquiva Norte V02 aprovada (05/12/2026)
Igor solicitou refazer quadros 8–10 e aprovou V02 visualmente. 12/31 produzidas e aprovadas. Folhas em art-source/characters/fox/candidatas/DIR-005_Esquiva_Norte_V02/; escala 0,914474, 16 quadros/600ms, zero pixels desconectados, sem recorte. Ressalvas: orientação 11–14, cauda quadro 7 e pés 2px acima no último quadro em jogo. Integração Claude e validação jogável pendentes. Próxima Noroeste após autorização. Nenhum ativo alterado.

## DIR-005 Esquiva Norte V02 — integração técnica (Claude, 05/12/2026)
Integrada conforme CHANGELOG 0.0.11 (commit b1ad20f). Só esquiva.N mudou; anterior preservada. Mecânica inalterada. Pontos para o Lab: cauda no 7, fluidez 8–10, orientação 11–14, pés finais 2 px acima, e altura ≈ 10% menor que NE/NO no 1º quadro. Validação jogável pendente (Igor); QA-LAB-001/002 abertos.

## Esquiva Noroeste V01 candidata (05/12/2026)
Igor autorizou produção. 13/31 produzidas, 12/31 aprovadas visualmente. Duas tentativas preservadas em art-source/characters/fox/candidatas/DIR-005_Esquiva_Noroeste_V01/. Primeira descartada por orientação NE em 7–15; segunda orientada NO, porém pixel art mais grossa e limites de células 11/12/15/16 tocados, possível recorte. GIF 16 quadros distintos/600ms, revisão necessária antes de integração. Não alterar ativos. Próxima Oeste após aprovação e autorização.

## QA-LAB-002 — diagonais e Esquiva NO V05 (05/12/2026)
Igor apontou discrepância das caminhadas diagonais direita/esquerda; proposta SE/SO (31→33) aguarda aprovação e confirmação no Lab. Restante preservado. Esquiva NO V04 ainda não aprovada: cauda dos quadros 8/9 não acompanha quadril e rosto frontal indevido. V05 gerada para avaliação, publicação da folha pendente. 12/31 aprovações mantidas.

## Adendo 003 e Esquiva Noroeste V05 aprovados (05/12/2026)
Igor aprovou ampliar DIR-R01 de 31 para 33 direções, somente caminhadas SE/SO, 8 quadros genuínos cada, Model Sheet V02 e idle correspondente. Preservar demais direções. V05 Esquiva NO aprovada e padronizada, histórico em art-source/characters/fox/candidatas/DIR-005_Esquiva_Noroeste_V05/. 13/33 produzidas e aprovadas visualmente; integração e validação pendentes. Ordem proposta: completar esquivas O/SO, depois caminhar SE/SO, antes ataques. Nenhum ativo alterado. QA-LAB-002 aberto.

## DIR-005 Esquiva Noroeste V05 — integração técnica (Claude, 05/12/2026)
Integrada conforme CHANGELOG 0.0.12 (commit 9a33763). Só esquiva.NO mudou; anterior preservada; caminhadas intactas (Adendo 003 aguarda produção). Mecânica inalterada. Pontos para o Lab: fluidez 8–9, cauda acompanhando o quadril, centro ≈ 3 px entre primeira e última pose, quadros 8–12 acima do chão, transições N/NO/O. Validação jogável pendente (Igor); QA-LAB-001/002 abertos.

## Esquiva Oeste V01 candidata (05/12/2026)
Igor autorizou produção. 14/33 produzidas, 13/33 aprovadas visualmente. 16 quadros distintos, GIF 600ms, original em art-source/characters/fox/candidatas/DIR-005_Esquiva_Oeste_V01/. Grade uniforme toca limites nos quadros 6,14,15,16; revisar separação de poses antes de padronizar. Conferir anatomia e orientação 8–9. Não integrar antes de aprovação. Próxima SO.

## Esquiva Oeste V01 aprovada (05/12/2026)
Igor aprovou visualmente. Separação corrigida por 16 componentes conectados da folha original, sem recorte nas três resoluções. 14/33 produzidas e aprovadas. Escala 0,914474, 16 quadros/600ms, pés inicial/final 70/70 jogo. Integração Claude e validação jogável pendentes. Próxima SO após autorização. Nenhum ativo alterado.

## DIR-005 Esquiva Oeste V01 — integração técnica (Claude, 05/12/2026)
Integrada conforme CHANGELOG 0.0.13 (commit 6c2d36c). Só esquiva.O mudou; anterior preservada. Mecânica inalterada. Pontos para o Lab: fluidez 8–9, salto de ≈ 4 px no centro nos quadros 10–11, rolagem rente ao chão (as outras esquivas novas sobem), transições NO/O/SO (SO ainda é espelho do Sudeste antigo). Validação jogável pendente (Igor); QA-LAB-001/002 abertos.

## Comparativos automáticos (Claude, 05/12/2026)
Cada build publica em `ci-prints/comparativo/` os quadros das 8 direções por família (CHANGELOG 0.0.14), para o ChatGPT e o Igor conferirem escala, estilo e contato com o chão antes das aprovações. Decisão pendente com o Igor: adotar a Esquiva Oeste V01 como referência de contato com o chão (recomendação artística do ChatGPT); nenhuma animação aprovada foi alterada.

## Esquiva Sudoeste V01 candidata e feedback Claude (05/12/2026)
Igor autorizou produção. 15/33 produzidas, 14/33 aprovadas visualmente. 16 componentes separados, GIF 600ms, original em art-source/characters/fox/candidatas/DIR-005_Esquiva_Sudoeste_V01/. Referência Oeste para contato com chão, padrão definitivo pendente. Claude relatou esquivas SE/L/NE/N/NO elevados 8–13px nos quadros 8–12, N V02 menor (59px vs 63–65), NO V05 poses 8–9 semelhantes. Comparativos automáticos 8 direções no ci-prints implementados por Claude (f87c1f9), execução não verificada. Sul e caminhada O aguardavam integração segundo mensagem, verificar catálogo atual. Não alterar ativos antes de aprovação. Próxima caminhada SE.

## Esquiva Sudoeste V01 e decisões QA aprovadas (05/12/2026)
Igor aprovou visualmente SO V01, padronizada em art-source/characters/fox/candidatas/DIR-005_Esquiva_Sudoeste_V01/; 15/33 produzidas e aprovadas, 8/8 esquivas visualmente aprovadas. Integração e validação jogável independentes. Igor quer testar rolagem rente ao chão vs elevada antes de fixar padrão; autorizou integração Sul e caminhada Oeste se pendentes, aprovou comparativos automáticos. Claude deve verificar catálogo, preparar A/B mantendo 600ms/80px/saída 80% e preservar originais, não substituir padrão até decisão. Próxima caminhada SE após autorização. Nenhum ativo alterado por ChatGPT.

## Decisão do Igor: caminhadas no mesmo traço (05/12/2026, registrado por Claude)
Igor, ao ver `ci-prints/comparativo/caminhada.png`: "quero que as caminhadas fiquem todas no mesmo traço". Situação: L V01, NO V02 e O V01 novas e integradas; SE e SO no Adendo 003 (a produzir); **NE (Nordeste_51), N (Norte_47) e S (variante 38) seguem no estilo antigo e não estão no roadmap**. A S tinha instrução de ficar intacta; pela decisão do Igor ela também deve entrar. Próximo passo (ChatGPT): registrar o adendo em DIR-R01/DECISOES e produzir NE, N e S. Claude não alterou nenhum documento de roadmap.

## DIR-003 Caminhada Oeste V01 — integração técnica (Claude, 05/12/2026)
Integrada conforme CHANGELOG 0.0.15. Só caminhada.O mudou; Sul intacta. Ponto para o Lab: centro alterna ≈ 6 px entre pares de quadros. Validação jogável pendente (Igor); QA-LAB-002 aberto.

## Adendo 004 — uniformização das oito caminhadas (05/12/2026)
Decisão de Igor registrada por Claude no commit 5014e14 e confirmada pelo encaminhamento de Igor: todas as caminhadas no mesmo traço. DIR-R01 33→36, acrescentar NE, N e S (8 quadros cada), além de SE/SO do Adendo 003. Revogada preservação intacta da caminhada S. Preservar L/NO/O aprovadas. 15/36 produzidas e aprovadas visualmente; 21 restantes. Ordem proposta SE, SO, NE, N, S, ataques leves e pesados. Model Sheet V02 e idle correspondente obrigatórios, sem espelho. Comparativo ci-prints/comparativo/caminhada.png. Nenhum ativo alterado neste adendo. Esquivas Sul/SO visualmente aprovadas, verificar integração atual; QA-LAB-001 A/B pendente.

## Caminhada Sudeste V01 candidata (05/12/2026)
Igor autorizou produção. 16/36 produzidas, 15/36 aprovadas visualmente. Primeira tentativa descartada por perfil Leste; segunda preservada em art-source/characters/fox/candidatas/DIR-003_Caminhada_Sudeste_V01/. 8 quadros distintos, 110ms cada, 880ms; alfa binário. Conferir alternância real dos apoios e continuidade do ciclo, poses semelhantes 2–5 e 1/8. Não integrar antes de aprovação. Próxima SO.

## Caminhada Sudeste V02 aprovada (05/12/2026)
Igor aprovou V02 após revisão de alternância. 16/36 produzidas e aprovadas; folhas em art-source/characters/fox/candidatas/DIR-003_Caminhada_Sudeste_V02/, 8 quadros 110ms, escala 0,6006, zero pixels desconectados, sem recorte. Conferir alternância e loop, variação vertical 2px jogo. Integração Claude e validação pendentes. Próxima SO após autorização. Nenhum ativo alterado.

## Caminhada Sudoeste V01 candidata (05/12/2026)
Igor autorizou produção. 17/36 produzidas, 16/36 aprovadas visualmente. 8 quadros distintos, 110ms cada, 880ms; original e GIF em art-source/characters/fox/candidatas/DIR-003_Caminhada_Sudoeste_V01/. Conferir alternância real e continuidade, poses semelhantes entre fileiras. Não integrar antes da aprovação. Próxima NE.

## DIR-003 Caminhada Sudeste V02 — integração técnica (Claude, 05/12/2026)
Integrada conforme CHANGELOG 0.0.16 (commit ac6d874). Só caminhada.SE mudou. Caminhadas no traço novo: L, NO, O, SE; faltam SO, NE, N, S (Adendos 003/004). Observação para QA-LAB-002: caminhada SE V02 combina com o idle SE; a corrida SE V01 tem focinho mais longo e ângulo mais lateral — conferir na transição caminhada → corrida. Validação jogável pendente (Igor).


## Retomada — Caminhada Sudoeste V03 candidata (05/12/2026)
Igor pediu corrigir exclusivamente a bota do quadro 8 da V02 transparente, sem regenerar a folha. Tentativas de regeneração integral rejeitadas por alteração dos demais quadros. ChatGPT gerou somente a bota isolada (marrom, dois detalhes dourados, ponta orientada sudoeste), montou localmente na região x=1211–1322, y=847–958 da folha RGBA 1536×1024; comparação RGBA comprovou quadros 1–7 idênticos e nenhuma alteração fora dessa região, 8 componentes conectados com alfa≥128. Candidata DIR-003_Caminhada_Sudoeste_V03.png, SHA256 7b49d5ec19bedad1337ca5abc2a9d4a1a4b7af096bcebcd65e07b4dbde9824b5; arquivo preservado privadamente, publicação binária e padronização pendentes. Aguardando aprovação visual de Igor; 17/36 produzidas, 16/36 aprovadas, sem alterar catálogo ativo. Timing alvo 8×110ms (880ms), ainda não testado em movimento. Sem avanço para NE antes de aprovação. QA-LAB-002 e PR-CONT-001 vigentes.


## Caminhada Sudoeste V04 candidata (05/12/2026)
Igor pediu novo refinamento apenas da bota do quadro 8 da V03. ChatGPT gerou bota isolada tomando quadros 1 e 5 como referência, ponta arredondada orientada sudoeste, calcanhar levemente elevado, couro marrom e tiras douradas, sem regenerar personagem ou folha. Montagem localizada; comparação RGBA V03→V04: 7864 pixels diferentes, todos em x1211–1322/y839–952, quadros 1–7 idênticos, 8 componentes alfa≥128. PNG 1536×1024, candidata DIR-003_Caminhada_Sudoeste_V04.png SHA256 402beb3be63f4532739afa2b09943b6a67b06c0f5ddff077ece6a3bfd6c40313, arquivo preservado privadamente; publicação binária, padronização e validação de movimento pendentes. 17/36 produzidas, 16/36 aprovadas. Aguardar aprovação visual de Igor, nenhuma alteração de ativos. PR-CONT-001/QA-LAB-002.


## Caminhada Sudoeste V04 aprovada visualmente (05/12/2026)
Igor aprovou V04. 17/36 produzidas e aprovadas visualmente; 5/8 caminhadas. Candidata padronizada em art-source/characters/fox/candidatas/DIR-003_Caminhada_Sudoeste_V04/; escala 0,6006, 8×110 ms, 880 ms, zero pixels soltos removidos, sem recorte, um componente por quadro em três escalas. Quadros 1–7 da fonte preservados pixel a pixel na revisão localizada. Integração Claude via INTEGRADAS somente caminhada.SO; validação jogável pendente. Próxima NE após autorização. Nenhum ativo do motor alterado.

## DIR-003 Caminhada Sudoeste V04 — integração BLOQUEADA (Claude, 05/12/2026)
Não integrada. Defeito no **quadro 8**: retângulo preto opaco em volta da bota esquerda (sobra do recorte da edição localizada). Está no próprio `original_V04.png` (célula linha 2, coluna 4: faixa preta opaca ≈ 240 × 180 px) e passa para as três folhas (mestre ≈ 1.700 px pretos a mais que os outros quadros; jogo ≈ 470 px pretos no quadro). Como encosta na bota, o teste de componentes conectados não o acusa. Evidência: `docs/qualidade/evidencias/QA-LAB-002_sudoeste_V04_quadro8_defeito.png`. Demais quadros sem problema aparente; catálogo e assets ativos intactos (Sudoeste_60 segue no jogo). Próximo passo (ChatGPT/Igor): corrigir o quadro 8 e reaprovar; Claude integra em seguida.


## REC-001 — Auditoria de continuidade (05/12/2026)
Ver `docs/continuidade/REC-001_AUDITORIA_CONTINUIDADE.md` (f74c29c). Inventário privado de 78 itens; OCR das 971 imagens históricas processado e preservado privadamente; recuperadas 18 profissões e cinco graus de P12 com fontes. OCR não é transcrição certificada e P15–P17 continuam com lacunas. Sem alteração de cânone ou ativos. Integração SO V04 segue bloqueada conforme QA de Claude; corrigir/reaprovar antes de integrar. NE aguarda autorização individual. 17/36 aprovadas visualmente, sem confundir integração/CI/validação humana.


## Caminhada SO V05 — correção técnica de alfa (05/12/2026)
Igor encaminhou alerta Claude 5be6f39 e pediu continuidade. Corrigido somente canal alfa da região x1211–1322/y839–958 do quadro 8, reconstruído a partir da transparência original e máscara da bota gerada; RGB de V04 integralmente idêntico, quadros 1–7 RGBA idênticos. Removidos seis pixels isolados da máscara. 8 componentes alfa≥128; pixels quase pretos opacos (RGB máximo <10, alfa≥128) por quadro: 6993,7052,7055,6988,7248,6757,7130,6514 (V04 quadro 8: 10729). Fundo verde contrastante inspecionado, retângulo ausente. Candidata V05 preservada privadamente, SHA256 6f6967d9521b1aa5080529c2ce602eb4354227d8374a8018cf221bf1a7475955. Reaprovação visual, republicação, padronização e integração pendentes; não modificar catálogo ativo. Novo procedimento QA: contar pixels pretos opacos por quadro e inspecionar sobre fundos contrastantes, inclusive quando conectividade passa. Manter documentação de ideias e mudanças atualizada.


## Caminhada Sudoeste V05 reaprovação e padronização (05/12/2026)
Igor reaprova V05. 17/36 produzidas e aprovadas visualmente; correção técnica do alfa verificada nas três escalas, quadros 1–7 idênticos à V04; um pixel isolado removido apenas após redução jogo. Q8 quase preto original 6514, mestre 2356, HD 600, jogo 149, retângulo ausente sobre verde e branco. Pasta candidata DIR-003_Caminhada_Sudoeste_V05 com GIF, folhas e QA. Claude pode revisar e integrar somente caminhada.SO; validação jogável pendente. Próxima NE após autorização.

## Auditoria do repositório (Claude, 05/12/2026)
A pedido do Igor, após o limite de conversas do ChatGPT. Resultado: nada registrado se perdeu. Integradas 4 aprovadas que estavam fora do jogo (Idle NO V01, Corrida N V01, Esquiva S V01, Esquiva SO V01) — CHANGELOG 0.0.17. Parado, caminhada, corrida e esquiva completos nas 8 direções (caminhadas NE, N, S, SO ainda no estilo antigo; SO V04 bloqueada; SO V05 reaprovada, a integrar). Backup original e Model Sheet V02 agora no Git (`art-source/characters/fox/backup_original_2026-12-04/`), reprodução dos sprites conferida. Caminhada NO V01 trazida da branch de arte. Continuam só na pasta privada, de propósito (repo público): conversas .docx, ideia.docx, Bíblia Vol. I, pacote de referências de terceiros, extração OCR. Recomendação ao Igor: cópia dessa pasta fora do notebook. Lacunas antigas (listas P15–P17) seguem registradas no GDD/REC-001. Validação jogável pendente; QA-LAB-001/002 abertos.

## DIR-003 Caminhada Sudoeste V05 — integração técnica (Claude, 05/12/2026)
Integrada conforme CHANGELOG 0.0.18. Caminhadas no traço novo: L, NO, O, SE, SO. Faltam NE, N e S (Adendo 004); Igor notou no teste jogável a diferença da NE e da SO (SO resolvida). Próxima produção (ChatGPT): caminhada NE, aguardando autorização do Igor. Validação jogável pendente; QA-LAB-002 aberto.

## Teste do Igor e alertas de tamanho (Claude, 05/12/2026)
No teste do .exe, Igor apontou como "muito diferentes do resto": caminhada NE (backup, já no Adendo 004) e **corrida N V01** (integrada na auditoria; área ≈ 21% menor que as outras corridas, corpo e mochila mais finos). Critério dele: pequenas diferenças aceitáveis, grandes refazer. Sugerida ao ChatGPT uma **Corrida Norte V02** — aguarda aprovação do Igor. Comparativo automático agora gera alertas de tamanho (CHANGELOG 0.0.19, `ci-prints/comparativo/alertas.md`); usar antes de aprovar novas direções.

## Adendo 005 aprovado (05/12/2026)
Igor aprovou oficialmente revisão extraordinária DIR-004 Corrida Norte V02 e critério de consistência artística/alertas automáticos. 36 combinações únicas, 37 entregas planejadas, 17 aprovadas visualmente, 20 pendentes. Ordem: Caminhada NE, N, S; Corrida Norte V02; ataques leves e pesados. V01 ativa até substituição aprovada/integrada. Área média 1425 vs 1800 px² (−21%), corpo/mochila finos; comparar NE/NO, Model Sheet V02. Próxima NE após autorização individual; sem alteração de assets ou jogabilidade.

## Caminhada Nordeste V01 candidata (05/12/2026)
Igor autorizou produção individual. Candidata 8 poses distintas, GIF 8×110ms, 880ms; Model Sheet V02/Idle NE/Nordeste_51 como referências. Original, GIF e evidência em art-source/characters/fox/candidatas/DIR-003_Caminhada_Nordeste_V01/. 8 componentes alfa≥128, sem retângulo visível em verde; alternância de membros entre fileiras precisa avaliação. 18/37 produzidas, 17 aprovadas visualmente. Padronização/alertas de proporção no tamanho do jogo e integração pendentes. Não alterar ativos; próxima N somente após aprovação e autorização.

## Caminhada Nordeste V01 aprovada (05/12/2026)
Igor aprovou visualmente. 18/37 entregas aprovadas (6/8 caminhadas). Padronizada escala 0,64, 8×110ms, 880ms, três escalas sem recortes ou pixels soltos. Área média jogo 1662,375 vs mediana 1733 (−4,08%); altura 65 vs 66 (−1,52%). QA verde/branco e métricas publicados na pasta candidata. Claude integra exclusivamente caminhada.NE; validação jogável pendente. Próxima caminhada N após autorização.

## DIR-003 Caminhada Nordeste V01 — integração técnica (Claude, 05/12/2026)
Integrada conforme CHANGELOG 0.0.20 (commit f885b5c). Caminhadas no traço novo: L, NO, O, SE, SO, NE (6/8). Faltam N e S (Adendo 004). Sem alertas de tamanho. Validação jogável pendente (Igor); QA-LAB-002 aberto.


## Caminhada Norte V01 candidata (05/12/2026)
Igor autorizou a produção individual DIR-003 Caminhada Norte V01; candidata com 8 quadros renderizados distintos, sem espelho aplicado, 110 ms cada (880 ms). Primeira tentativa preservada e descartada por falta de alternância e névoa alfa; segunda corrige a perna oposta. Original RGBA 1536×1024, 4×2, 61,5% alfa zero; um componente por quadro em alfa≥128, pixels quase pretos 8654–9084, margens livres, GIF com máscaras conferidas. Aguardar aprovação visual; padronização nas três escalas, alertas de área/altura e validação jogável pendentes. 19/37 produzidas, 18 aprovadas; 6/8 caminhadas aprovadas. Nenhum ativo alterado; próximos S e Corrida Norte V02 somente após autorização.
Pasta: art-source/characters/fox/candidatas/DIR-003_Caminhada_Norte_V01/


## Caminhada Norte V01 aprovada (05/12/2026)
Igor aprovou visualmente Norte V01 em 05/12/2026. Padronização uniforme 0,60, 8×110ms, 880ms; mestre 232×288 pivô (116,270), HD 116×144 (58,135), jogo 58×72 (29,67). Alfa duro, zero componentes soltos removidos nas três escalas, um componente por quadro, sem recorte; fundo verde/branco inspecionado. Pixels quase pretos: original 8654–9084, mestre 3112–3265, HD 759–820, jogo 173–215; sem retângulo visível. Área média jogo 1535,25 vs mediana 1724,875 (−10,99%), altura Q1 65 vs 66 (−1,52%), sem alerta Adendo 005. Comparação contra as sete direções ativas no head fae4ea4, NE conferida pixel a pixel. Base dos pés y=66, centro horizontal 28,17–29,03; Q3 mais baixo, verificar balanço, transições 4→5 e 8→1, idle/caminhada/corrida N e giro NO/N/NE no Lab. 19/37 aprovadas visualmente, 7/8 caminhadas. Integração e validação jogável pendentes. Claude deve integrar só caminhada.N via INTEGRADAS, preservar Norte_47.gif e folhas anteriores, conferir catálogo e CI, sem alterar demais direções. Próxima Sul V01 mediante autorização individual.
Pasta: art-source/characters/fox/candidatas/DIR-003_Caminhada_Norte_V01/

## DIR-003 Caminhada Norte V01 — integração técnica (Claude, 05/12/2026)
Integrada conforme CHANGELOG 0.0.21 (commit b05a803). Caminhadas no traço novo: 7/8 (falta S). Corrida N V01 não alterada (V02 planejada). Observação para o Igor antes da V02: a nova caminhada N tem o mesmo porte da corrida N V01; o contraste que ele viu pode ter vindo em parte da caminhada N antiga. Validação jogável pendente; QA-LAB-002 aberto.


## Reteste Corrida Norte V01 — 05/12/2026
05/12/2026 — Igor testou após a integração da Caminhada Norte V01 e relatou que a Corrida Norte V01 ainda está um pouco diferente. Gravação privada de 22,37s revisada por amostragem: percebe-se alteração de desenho da mochila/capa, textura e largura aparente na transição; sem nova medição de escala no vídeo. Mantém-se a revisão extraordinária V02 do Adendo 005, sem aumento do escopo. Acrescentar Caminhada Norte V01 integrada como referência de identidade e continuidade junto de Model Sheet V02, Idle N e corridas NE/NO. Preservar mecânica, 12 quadros genuínos, sem espelho, comparar transição idle/caminhada/corrida e alertas. V01 permanece ativa; produção V02 após autorização individual, após caminhada S na ordem atual. Não publicar vídeo privado. QA-LAB-002 aberto.


## Caminhada Sul V01 candidata (05/12/2026)
Igor autorizou produção individual Caminhada Sul V01, etapa 20/37. Candidata frontal 8 quadros 110ms (880ms), original RGBA 1536×1024 4×2, 54,84% alfa zero, um componente alfa≥128 por quadro, margens livres, pixels quase pretos 9285–10107, inspeção verde/branco sem retângulo evidente. GIF com máscaras e duração conferidas. Oito hashes distintos porém poses neutras Q1/Q5 quase idênticas (diferença de 327 pixels na máscara); alternância aparece nas duas fileiras, verificar fluidez e possível pausa no ciclo. Aguardando aprovação visual; padronização e alertas Adendo 005 após aprovação. 20/37 produzidas, 19 aprovadas; 7/8 caminhadas aprovadas. Nenhum ativo alterado. Próxima Corrida Norte V02 após aprovação da Sul e autorização individual.
Pasta: art-source/characters/fox/candidatas/DIR-003_Caminhada_Sul_V01/


## Caminhada Sul V01 aprovada (05/12/2026)
Igor aprovou visualmente Sul V01 em 05/12/2026. Padronização uniforme 0,60, 8×110ms, 880ms; mestre 232×288 pivô (116,270), HD 116×144 (58,135), jogo 58×72 (29,67). Alfa duro, um componente por quadro, zero pixels soltos removidos nas três escalas, sem recorte; fundo verde/branco inspecionado. Pixels quase pretos: original 9285–10107, mestre 3387–3655, HD 827–909, jogo 198–231; sem retângulo visível. Área média jogo 1703 vs mediana 1698,25 (+0,28%), altura Q1 65 vs 65 (0%), sem alerta Adendo 005. Sete direções ativas conferidas por hash ou igualdade RGBA no head 6a189bc. Base y=66, centro horizontal 28,61–29,00. Q1/Q5 quase idênticos visualmente, testar possível pausa, alternância e transições idle/caminhada/corrida S, SO/S/SE. 20/37 aprovadas visualmente, 8/8 caminhadas; integração Sul e validação jogável pendentes. Claude integra exclusivamente caminhada.S via INTEGRADAS, preserva variante anterior e demais ativos, confere catálogo e CI. Próxima Corrida Norte V02 após autorização, com reteste registrado no commit 6250782.
Pasta: art-source/characters/fox/candidatas/DIR-003_Caminhada_Sul_V01/


## Corrida Norte V02 candidata (05/12/2026)
Igor autorizou Corrida Norte V02, etapa 21/37 (revisão extraordinária Adendo 005, reteste 6250782). Candidata 12 quadros 60ms, ciclo 720ms preservado, original RGBA 1536×1024 4×3, 70,18% alfa zero, um componente por quadro, margens livres, pixels quase pretos 1792–1999, verde/branco sem retângulo evidente. GIF com máscaras/duração conferidas. Alternância visível (Q3–7 esquerda, Q8–12 e Q1–2 direita em fases diferentes); conferir continuidade Q12→Q1 e postura Q12 mais compacta. Simulação não definitiva com escala uniforme 0,89 e ancoragem inferior: área média 1571px² vs referência histórica 1800 (−12,72%), melhora sobre 1425 da V01; validar com sete direções ativas na padronização, não confundir com QA final. 21/37 produzidas, 20 aprovadas visualmente; V01 permanece ativa. Aguardar aprovação visual, depois padronizar e integrar somente corrida.N. Próxima DIR-006 ataque leve Sul após autorização. Sul caminhada aprovada, integração ainda não confirmada no head consultado.
Pasta: art-source/characters/fox/candidatas/DIR-004_Corrida_Norte_V02/


## Corrida Norte V02 aprovada (05/12/2026)
Igor aprovou visualmente Corrida Norte V02 em 05/12/2026. Padronização uniforme 0,88 (0,89 experimental rejeitada por margem insuficiente após redução), 12×60ms, 720ms; mestre 280×296 pivô (140,269), HD 140×148 (70,134), jogo 70×74 (35,67). Alfa duro, um componente por quadro, zero pixels soltos removidos, margens livres; inspeção verde/branco sem retângulo. Pixels quase pretos: original 1792–1999, mestre 1374–1605, HD 339–388, jogo 84–115. Área média jogo 1534,4167 vs mediana das sete corridas ativas 1800,5 (−14,78%, próximo ao limite 15%); altura Q1 65 vs 63 (+3,17%). V01 1425,25 px²; aumento 7,66%. Todas as oito referências ativas conferidas pelo hash Git no head 3735eb0. Base y=66, centro x=33,82–35,14. Q12 compacto; testar loop Q12→Q1, alternância e transições idle/caminhada/corrida N, NO/N/NE. 21/37 aprovadas visualmente, revisões de locomoção 21/21; integração V02 e validação jogável pendentes, Sul caminhada ainda não confirmada integrada no head consultado. Claude integra somente corrida.N via INTEGRADAS, preserva V01 e demais ativos, confere catálogo e CI, sem alteração de mecânica. Próxima DIR-006 ataque leve Sul, 16 quadros, após autorização individual.
Pasta: art-source/characters/fox/candidatas/DIR-004_Corrida_Norte_V02/


## Ataque Leve Sul V01 candidata (05/12/2026)
Igor autorizou DIR-006 Ataque Leve Sul V01, etapa 22/37. Candidata 16 quadros 80ms (1280ms, duração histórica preservada), fonte RGBA 1254×1254 4×4, 47,61% alfa zero. 16 hashes distintos; um componente por quadro em alfa≥128, zero pixels fora do maior componente, margens livres; pixels quase pretos 2962–3494, inspeção verde/branco sem retângulo evidente. GIF com máscaras e duração conferidas. Corte descendente único, espada na mão direita anatômica (esquerda da tela), sem escudo ou VFX; Q10→11 mudança rápida da lâmina, conferir fluidez e comprimento aparente da espada antes da integração. Padronização e comparação Adendo 005 pendentes; métrica de área inclui espada, interpretar com cautela. 22/37 produzidas, 21 aprovadas visualmente; nenhum ativo alterado. Aguardar aprovação visual; depois padronizar e encaminhar a Claude; próxima DIR-006 SE mediante autorização individual. Sul caminhada e corrida N V02 ainda sem integração confirmada no head consultado.
Pasta: art-source/characters/fox/candidatas/DIR-006_Ataque_Leve_Sul_V01/

## Corrida Norte V02 e Caminhada Sul V01 — integração técnica (Claude, 05/12/2026)
Integradas conforme CHANGELOG 0.0.22. **Locomoção completa no jogo: parado, caminhada, corrida e esquiva com 32/32 direções aprovadas**, sem variante, espelho ou fallback. Pontos para o teste jogável do Igor: emenda 12 → 1 da corrida N V02 (quadro 12 ≈ 5 px mais baixo), caminhada → corrida no Sul (corrida S do backup tem cabeça maior), e as transições já listadas no QA-LAB-002. Próxima etapa (ChatGPT): DIR-006 ataques leves. Validação jogável pendente; QA-LAB-001/002 abertos.


## Ataque Leve Sul V01 — aprovação e entrega (05/12/2026)
Igor aprovou visualmente em 05/12/2026. 22/37 produzidas e aprovadas visualmente, 1/8 ataques leves; 15 entregas restantes. Escala uniforme 0,90; 16×80ms = 1280ms; mestre 328×288 pivô (164,269), HD 164×144 (82,134), jogo 82×72 (41,67). Âncora horizontal original x170, bases dos pés por quadro na ficha QA; Q12/Q13 espada abaixo dos pés (não usada para ancoragem). Alfa binário, um componente por quadro, zero pixels soltos removidos, margens livres, inspeção verde/branco nas três escalas sem retângulo visível. Quase pretos original 2962–3494, mestre 2480–2835, HD 608–711, jogo 158–206. Área média jogo 1794,1875 vs mediana das sete direções ativas 1804,75 (−0,59%), altura Q1 60 vs 62 (−3,23%): sem alertas Adendo 005. Área inclui espada; não substitui avaliação artística. Fonte preservada blob 9d5c0030ebf2b32ecd7e416d45222c666b468b52, base 4d15c21f1821b93604544c10185f4fbc967ea240. Claude integra exclusivamente ataque_leve.S via INTEGRADAS, preserva variante anterior, verifica demais ativos, catálogo, CI e exportação; não alterar timings, hitbox ou mecânica. Testar Q5→6 e Q10→11 (mudança rápida de ângulo da lâmina), comprimento aparente da espada, Q12/Q13 ponta abaixo dos pés, recuperação Q16→idle, legibilidade 64/128 e transições S/SE/SO. Integração e validação jogável pendentes. Locomoção 32/32 integrada conforme CHANGELOG 0.0.22. Próxima DIR-006 Ataque Leve Sudeste V01, 16 quadros genuínos, após autorização individual.
Pasta: art-source/characters/fox/candidatas/DIR-006_Ataque_Leve_Sul_V01/

## DIR-006 Ataque Leve Sul V01 — integração técnica (Claude, 05/12/2026)
Integrado conforme CHANGELOG 0.0.23 (commit 6f0b94a). Mecânica e timing mantidos (1280 ms); não existe hitbox no código ainda. Pontos para o teste jogável: espada surgindo no início/sumindo na volta ao idle, preparação longa (≈ 0,8 s até o golpe), escorço da espada em 10–11, quadros 12–13. Ataque leve: S, SE, L, NE, N, NO, O aprovados; SO espelho provisório. Validação jogável pendente; QA-LAB-002 aberto.


## Ataque Leve Sudeste V01 — produção candidata (05/12/2026)
Igor autorizou produção DIR-006 Ataque Leve Sudeste V01, etapa 23/37. Candidata RGBA 1254×1254 em 4×4, 16 quadros genuínos distintos, 80ms cada (1280ms histórico, prévia em loop); 59,90% alfa zero, um componente por quadro em alfa≥128, zero pixels desconectados, margens livres, quase pretos 2499–2799, inspeção verde/branco sem retângulo visível. GIF 313×313, máscaras e duração conferidas. Perspectiva frontal diagonal direita, corte descendente único, espada na direita anatômica, sem espelho ou efeitos. Conferir mudança rápida de ângulo Q5→6 e Q10→11, comprimento aparente da espada, recuperação Q16→idle. Padronização e Adendo 005 quantitativo pendentes após aprovação visual. 23/37 produzidas, 22 aprovadas; 1/8 ataques leves novos aprovados. Sul integrado por Claude (3838fa4), base b276aa49; nenhum ativo alterado nesta produção. Aguardar aprovação visual e depois padronizar; próxima DIR-006 Leste mediante autorização individual.
Pasta: art-source/characters/fox/candidatas/DIR-006_Ataque_Leve_Sudeste_V01/


## Ataque Leve Sudeste V01 — aprovação e entrega (05/12/2026)
Igor aprovou visualmente em 05/12/2026. 23/37 produzidas e aprovadas visualmente, 2/8 ataques leves novos; 14 entregas restantes. Escala uniforme 0,90; 16×80ms = 1280ms; mestre 328×288 pivô (164,269), HD 164×144 (82,134), jogo 82×72 (41,67). Âncora horizontal original x167, bases dos pés por quadro registradas na ficha QA, Q1 ponta da espada abaixo dos pés (não usada como âncora). Alfa binário, um componente por quadro, zero pixels soltos removidos, margens livres, inspeção verde/branco nas três escalas sem retângulo visível. Quase pretos original 2499–2799, mestre 2066–2285, HD 518–572, jogo 109–169. Área média jogo 1747,9375 vs mediana sete direções ativas 1804,75 (−3,15%), altura Q1 61 vs 62 (−1,61%): sem alertas Adendo 005. Todas as oito referências ativas e original conferidas por hash Git no head 01d8ee8b7d9648fc8b9297e311b8350e03588e87; área inclui espada. Claude integra exclusivamente ataque_leve.SE via INTEGRADAS, preserva anterior e SO espelhado provisório (não atualizar SO), verifica demais ativos, catálogo, CI e exportação; sem alteração de timing ou mecânica. Testar Q5→6 e Q10→11 (mudança rápida de ângulo), comprimento aparente da espada, recuperação Q16→idle, transições S/SE/L e legibilidade 64/128. Integração e validação jogável pendentes. Sul V01 já integrado (3838fa4). Próxima DIR-006 Ataque Leve Leste V01, 16 quadros genuínos, após autorização individual.
Pasta: art-source/characters/fox/candidatas/DIR-006_Ataque_Leve_Sudeste_V01/

## Teste jogável do Igor — locomoção (05/12/2026, relatado a Claude com vídeo)
Igor: corrida, caminhada e rolagem "perfeitas" visualmente nas 8 direções. Pendência dele: **a rolagem está rápida demais** (padrão atual 600 ms, 80 px; antes 1280–1600 ms era lenta) — "precisamos ver isso depois". QA-LAB-001 segue aberto para definir a duração; validação jogável formal da locomoção ainda não registrada (aguarda Igor). Nenhuma mudança de mecânica feita.


## Ataque Leve Leste V01 — produção candidata (05/12/2026)
Igor autorizou produção DIR-006 Ataque Leve Leste V01, etapa 24/37. Candidata RGBA 1254×1254 em 4×4, 16 quadros distintos, 80ms cada (1280ms histórico, prévia em loop); 52,55% alfa zero, um componente por quadro em alfa≥128, zero pixels desconectados, margens livres, quase pretos 3040–3431, inspeção verde/branco sem retângulo visível. GIF 313×313, máscaras e duração conferidas. Perfil lateral direito genuíno, corte único, espada na mão direita anatômica, sem espelho ou efeitos. Conferir trajetória Q10–13 (mudança rápida Q12→13), recuperação Q14–16, comprimento aparente da lâmina e relação com Idle L. Padronização e Adendo 005 quantitativo pendentes após aprovação visual. 24/37 produzidas, 23 aprovadas; 2/8 ataques leves novos aprovados. Sul integrado, Sudeste entregue e integração não confirmada no head de referência. Base 811979e; preservado relato de Igor sobre locomoção e rolagem rápida. Nenhum ativo alterado; próxima DIR-006 Nordeste mediante aprovação e autorização individual.
Pasta: art-source/characters/fox/candidatas/DIR-006_Ataque_Leve_Leste_V01/


## Ataque Leve Leste V02 — aprovação e entrega (06/12/2026)
Igor solicitou refinamento dos quadros 6–16 da V01, pela falta de golpe coerente, e aprovou visualmente V02. V01 preservada; V02 regenerou também os primeiros cinco quadros (poses semelhantes, não identidade pixel a pixel). 24/37 produzidas e aprovadas visualmente, 3/8 ataques leves novos, 13 entregas restantes. Escala 0,90; 16×80ms = 1280ms, mestre 328×288 pivô (164,269), HD 164×144 (82,134), jogo 82×72 (41,67). Âncora original x159; pés por quadro na ficha QA; alfa binário nas folhas; 16 hashes distintos, zero componentes soltos em conectividade 8, margens livres; inspeção branco/verde nas quatro resoluções sem retângulo visível. Quase pretos (RGB máx <10, alfa≥128): original 2979–3305, mestre 2422–2681, HD 608–690, jogo 142–183. Área média jogo 1833,375 vs mediana 1802,1875 (+1,73%); altura Q1 64 vs 62 (+3,23%); sem alertas Adendo 005, referências ativas obtidas da main 635fa07. Área inclui espada. Claude integra exclusivamente ataque_leve.L via INTEGRADAS, preserva anterior e demais ativos; testar Q9→10, extensão Q11–12, apoio dos pés, retorno Q16→idle e transições SE/L/NE. Não alterar timing ou mecânica. Integração e validação jogável pendentes; próxima DIR-006 Nordeste após autorização individual.\nPasta: art-source/characters/fox/candidatas/DIR-006_Ataque_Leve_Leste_V02/\n

## Ataque Leve Nordeste V01 — aprovação e entrega (06/12/2026)
Igor autorizou produção e aprovou visualmente V01. 25/37 produzidas e aprovadas visualmente, 4/8 ataques leves novos; 12 entregas restantes. Escala 0,90; 16×80ms = 1280ms; mestre 328×288 pivô (164,269), HD 164×144 (82,134), jogo 82×72 (41,67). Âncora original x169, pés por quadro na ficha QA; alfa binário nas folhas, 16 hashes distintos, um componente por quadro (8 vizinhos), zero pixels soltos, margens livres, GIF com máscaras e timing verificados. Quase pretos RGB máx <10, alfa≥128: original 3073–3400, mestre 2465–2826, HD 618–736, jogo 142–198. Inspeção branco/verde nas quatro resoluções sem retângulo visível. Área média jogo 1826,25 vs mediana 1802,1875 (+1,34%), altura Q1 64 vs 62 (+3,23%), sem alertas Adendo 005; oito referências ativas conferidas por hash no head f8dbdfc44cec7d0ab89c6ced62d9fcae67add404. Área inclui espada. Claude integra somente ataque_leve.NE via INTEGRADAS; preservar anterior e demais ativos; testar apoio dos pés Q8–11, golpe Q10–12, recuperação Q16→idle e transições N/NE/L. Manter timing e mecânica; integração e validação jogável pendentes. Próxima DIR-006 Norte após autorização individual.
Pasta: art-source/characters/fox/candidatas/DIR-006_Ataque_Leve_Nordeste_V01/

## Ataques leves Leste V02 e Nordeste V01 — arquivos truncados no Git (Claude, 06/12/2026)
**Não integrados.** Nas pastas `candidatas/DIR-006_Ataque_Leve_Leste_V02/` e `candidatas/DIR-006_Ataque_Leve_Nordeste_V01/` (commits f8dbdfc e 1c59079), 6 arquivos de cada pasta estão **truncados em 786.444–786.445 bytes** e não abrem: `mestre/ataque_leve/*.png`, `original_V0x.png`, `QA_mestre_branco/verde.png`, `QA_original_branco/verde.png`. Os arquivos menores que isso (GIF, folhas jogo_64 e hd_128, QA de jogo/HD, JSON) estão íntegros. A Sudeste V01 (commit f6d5566, antes da pausa) tem arquivos de até 1,8 MB íntegros — o corte parece vir do envio a partir da retomada (limite ≈ 768 KiB por arquivo). Sem a folha mestre e o original, a integração quebraria a reprodução a partir do Git, então foi suspensa. Próximo passo (ChatGPT): reenviar esses 12 arquivos completos (se o envio tiver limite, compactar ou dividir) e conferir que abrem após o push. Novo: o build gera `ci-prints/imagens_corrompidas.md` listando qualquer imagem que não abra.


## Reparação de integridade — Leste V02 e Nordeste V01 (06/12/2026)
Os 12 PNGs truncados identificados por Claude foram recuperados a partir dos arquivos locais originais, sem regeneração ou alteração de pixels. Todos abriram e passaram verify/load do Pillow; o envio em segmentos de leitura de 180.000 bytes recompostos em base64 integral produziu blobs com SHA Git idêntico ao local. A verificação da existência do commit, isoladamente, não detectava truncamento. A partir de agora conferir tamanho, SHA local/remoto e decodificação antes de declarar publicação íntegra; preservar a checagem de imagens no CI de Claude. Nenhum ativo do jogo alterado; integração ainda pendente. Manifesto com bytes e SHA em docs/qualidade/QA-INTEGRIDADE-001.json. Sudeste V01 continua aprovada e aguardando integração.

## Ataques leves SE V01, L V02 e NE V01 — integração técnica (Claude, 06/12/2026)
Integrados conforme CHANGELOG 0.0.24, após a restauração dos PNGs (5bfd6bc) e checagem independente (480/480 imagens abrem). Timing e mecânica mantidos. Ataque leve: S, SE, L, NE novos; N, NO, O do backup; SO espelho. Pontos para o Lab: espada surgindo/sumindo na entrada e saída do idle, preparação longa antes do golpe, transições N/NE/L e S/SE/L. Validação jogável pendente; QA-LAB-002 aberto.


## Ataque Leve Norte V01 — aprovação e entrega (06/12/2026)
Igor autorizou produção e aprovou visualmente V01. 26/37 produzidas e aprovadas visualmente, 5/8 ataques leves novos; 11 restantes. Escala 0,90; 16×80ms = 1280ms; mestre 328×288 pivô (164,269), HD 164×144 (82,134), jogo 82×72 (41,67). Âncora original x151; bases dos pés por quadro na ficha QA. Original RGBA com 60,84% alfa zero; folhas com alfa binário, 16 hashes distintos, um componente por quadro (8 vizinhos), zero pixels soltos, margens livres. Quase pretos RGB máx <10, alfa≥128: original 2476–2901, mestre 1999–2434, HD 482–619, jogo 123–166. GIF com máscaras e duração conferidas. Área média jogo 1679,875 vs mediana 1802,1875 (−6,79%); altura Q1 61 vs 62 (−1,61%): sem alertas Adendo 005; referências ativas conferidas por hash no head 7c86c8c0da0b3aa3f369da8ee24234f83161f8ad. Área inclui espada. QA-INTEGRIDADE-001: manifesto por arquivo com bytes e SHA Git/SHA256; todos os blobs comparados ao local antes do commit, revalidação pós-push obrigatória. Claude integra exclusivamente ataque_leve.N via INTEGRADAS, preserva anterior e demais ativos, testa Q11–13 (leve lateralização), visibilidade e timing da espada, Q16→idle, transições NO/N/NE. Não alterar mecânica nem timing. Integração e validação jogável pendentes. SE, L, NE já integrados no head de referência. Próxima DIR-006 Noroeste após autorização individual.
Pasta: art-source/characters/fox/candidatas/DIR-006_Ataque_Leve_Norte_V01/

## DIR-006 Ataque Leve Norte V01 — integração técnica (Claude, 06/12/2026)
Integrado conforme CHANGELOG 0.0.25 (902b05b/6555a97), após checagem independente de integridade. Tentativa reprovada não usada. Ataque leve: S, SE, L, NE, N novos; NO e O do backup; SO espelho. Validação jogável pendente; QA-LAB-002 aberto.


## Ataque Leve Noroeste V02 — aprovação e entrega (06/12/2026)
Igor aprovou visualmente V02 após revisão da mão da espada e margens Q11–12. 27/37 aprovadas visualmente, 6/8 ataques leves novos; 10 restantes. V01 preservada como histórico, não usar. V02 regenerada a partir de V01 e Norte V01, sem espelhamento. Compensação uniforme 1,23 (arte menor na célula original); 16×80ms = 1280ms; mestre 328×288 pivô (164,269), HD 164×144 (82,134), jogo 82×72 (41,67). Âncora original x160, bases por quadro na ficha QA. Original RGBA 71,96% alfa zero; folhas alfa binário, 16 hashes distintos, um componente por quadro (8 vizinhos), zero pixels soltos, margens livres; GIF máscaras e timing conferidos. Quase pretos RGB máx <10, alfa≥128: original 809–1053, mestre 1220–1569, HD 309–407, jogo 75–104. Área média jogo 1788 vs mediana 1802,1875 (−0,79%), altura Q1 60 vs 62 (−3,23%): sem alertas Adendo 005; oito referências ativas conferidas por hash no head 4e2f3e7f42530f5a0a84764c2b0da94057bbed68. QA-INTEGRIDADE-001: bytes e hashes Git/SHA256 no manifesto; blobs comparados ao local antes do commit e revalidação pós-push obrigatória. Claude integra somente ataque_leve.NO via INTEGRADAS, preserva anterior e demais ativos; testar espada oculta Q1, transições rápidas Q4–6, recuperação Q16→idle, direção do golpe e transições O/NO/N. Manter timing/mecânica. Norte já integrado. Validação jogável e integração NO pendentes. Próxima DIR-006 Oeste após autorização individual.
Pasta: art-source/characters/fox/candidatas/DIR-006_Ataque_Leve_Noroeste_V02/

## DIR-006 Ataque Leve Noroeste V02 — integração técnica (Claude, 06/12/2026)
Integrado conforme CHANGELOG 0.0.26 (e5a13aa/74ed7dc), após checagem independente de integridade. Ponto de atenção: a espada parece trocar de lado/mão entre os quadros 5 e 6. Ataque leve: S, SE, L, NE, N, NO novos; O do backup; SO espelho. Validação jogável pendente; QA-LAB-002 aberto.


## Ataque Leve Oeste V01 — aprovação e entrega (06/12/2026)
Igor autorizou produção e aprovou visualmente V01. 28/37 aprovadas visualmente, 7/8 ataques leves novos; 9 restantes. Escala uniforme 1,07; 16×80ms = 1280ms; mestre 328×288 pivô (164,269), HD 164×144 (82,134), jogo 82×72 (41,67). Âncora original x160, bases por quadro na ficha QA. Original RGBA 65,59% alfa zero; folhas alfa binário, 16 hashes distintos, um componente por quadro (8 vizinhos), zero pixels soltos, margens livres; GIF máscaras e timing conferidos. Quase pretos RGB máx <10, alfa≥128: original 1321–1623, mestre 1514–1884, HD 343–492, jogo 88–123. Área média jogo 1799,4375 vs mediana 1794,1875 (+0,29%), altura Q1 61 vs 61 (0%): sem alertas Adendo 005; oito referências ativas conferidas por hash no head 6ee75ec3dbc4b84d86b48dabd479f673571e40f1. QA-INTEGRIDADE-001: bytes e hashes Git/SHA256 no manifesto; blobs comparados ao local antes do commit e revalidação pós-push obrigatória. Noroeste já integrado, Claude apontou possível troca de mão Q5–6 no NO, manter observação aberta no Lab. Claude integra somente ataque_leve.O via INTEGRADAS, preserva anterior e demais ativos, inclusive SO espelho provisório; testar inclinação Q11–13, continuidade da espada na mão direita, recuperação Q16→idle, transições SO/O/NO. Manter timing/mecânica. Validação jogável e integração O pendentes. Próxima DIR-006 Sudoeste após autorização individual.
Pasta: art-source/characters/fox/candidatas/DIR-006_Ataque_Leve_Oeste_V01/

## Teste jogável do Igor — ataques leves (06/12/2026, relatado a Claude com vídeo)
Igor: **S, SE e L "muito bons"** (ajustes finos só mais para frente). **NE e N: a raposa levanta a perna** para atacar (pé de trás sobe na preparação/golpe, ≈ quadros 7–11) — não aprovado no jogo. **NO "todo bugado"** — coincide com a troca de lado/mão da espada entre os quadros 5 e 6 apontada na integração (CHANGELOG 0.0.26). O e SO ainda são do backup/espelho. Próximo passo (ChatGPT, com aprovação do Igor): revisões NE V02, N V02 (pés plantados ou passo curto à frente, sem levantar a perna) e NO V03 (espada contínua na mesma mão); depois O e SO. Nada alterado no jogo.


## Ataque Leve Sudoeste V01 — aprovação e entrega (06/12/2026)
Igor autorizou produção e aprovou visualmente V01. 29/37 entregas com aprovação visual histórica, 8/8 ataques leves produzidos; não equivale a aprovação jogável. Pendências de revisão do teste do Igor registrado em 0de9c35: NE V02 e N V02 (pés plantados ou passo curto, sem elevar perna), NO V03 (espada contínua mesma mão); S/SE/L bons; O e SO aguardam integração/teste. Priorizar essas revisões antes de fechar DIR-006 e avançar para DIR-007, mediante autorização individual. Escala uniforme 1,03; 16×80ms = 1280ms; mestre 328×288 pivô (164,269), HD 164×144 (82,134), jogo 82×72 (41,67). Âncora original x160; bases por quadro na ficha QA. Original RGBA 53,41% alfa zero; folhas alfa binário, 16 hashes distintos, um componente por quadro (8 vizinhos), zero pixels soltos, margens livres; GIF máscaras e timing conferidos. Quase pretos RGB máx <10, alfa≥128: original 1255–1508, mestre 1292–1590, HD 310–410, jogo 77–108. Área média jogo 1856,875 vs mediana 1794,1875 (+3,49%), altura Q1 61 vs 61 (0%): sem alertas Adendo 005; oito referências ativas conferidas por hash no head 0de9c35098f2ff08315e1963ae688fc33258ab59 (O ainda backup). QA-INTEGRIDADE-001: bytes e hashes Git/SHA256 no manifesto; blobs comparados ao local antes do commit e revalidação pós-push obrigatória. Claude integra somente ataque_leve.SO via INTEGRADAS após conferir autorização e ordem de integração com Igor, preserva anterior e demais ativos; testar distinção SO/O, apoio dos pés, continuidade da espada, recuperação Q16→idle e transições S/SO/O. Manter timing/mecânica. Validação jogável e integração SO pendentes; substituir espelho provisório somente na integração.
Pasta: art-source/characters/fox/candidatas/DIR-006_Ataque_Leve_Sudoeste_V01/


## 06/12/2026 — Protagonistas, Jornadas e Legado Vivo
Atualizado GDD Master §§2,6.3,6.5: decisões conceituais do Igor sobre quatro protagonistas, quinta opção desbloqueável, combinações livres, coop opcional e escolha individual de protagonista; urso cicatrizado, Borin tapa-olho e parentesco distante. Quinto animal e marco de desbloqueio pendentes. Sugestões Claude/ChatGPT e GD-024–027 preservadas em docs/game-design/propostas/GD-024-027_JORNADAS_E_LEGADO.md, com referências conceituais em docs/game-design/referencias/jornadas_legado_2026-12-06/README.md. Não autoriza implementação, não altera DIR-R01 nem pendências QA-LAB-002.


## DIR-006 Ataque Leve Nordeste V02 — 06/12/2026
Igor aprovou visualmente V02. Revisão corretiva da V01: pés apoiados em especial Q7–11, espada na direita anatômica, orientação NE preservada. A revisão não aumenta a contagem histórica 29/37. Fonte RGBA 1338×1175, 4×4; escala uniforme 0,96, alfa binarizado em 128, maior componente 8-conexo preservado em cada escala. 16 hashes distintos por escala, margens livres, 16×80ms=1280ms; mestre 328×288 pivô (164,269), HD 164×144 (82,134), jogo 82×72 (41,67). Área média jogo 1749,75, altura Q1 62; comparação preliminar com mediana histórica 1802,1875 e altura 62, sem alerta (não recalculada contra ativos atuais). QA.json registra métricas. Inspeção HD branco sem retângulo visível; demais evidências disponíveis, revisão independente pendente. QA-INTEGRIDADE-001: hashes dos blobs conferidos antes de publicar; manifesto na candidata. Claude: conferir máscaras GIF, fundos e comparativos atuais, integrar exclusivamente ataque_leve.NE via INTEGRADAS após validação, preservar V01 e demais ativos; manter timing e mecânica. Testar apoio Q7–11, continuidade da lâmina e recuperação Q16→idle no Lab. Integração e aprovação jogável pendentes. Próxima revisão Norte V02 mediante autorização individual.
Pasta: art-source/characters/fox/candidatas/DIR-006_Ataque_Leve_Nordeste_V02/


## DIR-006 Ataque Leve Norte V02 — 06/12/2026
Igor aprovou visualmente V02. Revisão corretiva da V01: pés apoiados especialmente Q6–11, espada na direita anatômica, vista traseira Norte. Contagem histórica 29/37 inalterada. Fonte preservada, escala uniforme 0,96, alfa binarizado em 128 e maior componente 8-conexo por escala. 16 hashes distintos por escala, margens livres; 16×80ms=1280ms; mestre 328×288 pivô (164,269), HD 164×144 (82,134), jogo 82×72 (41,67). Área média jogo 1597,4375, altura Q1 59; comparação preliminar com mediana histórica 1802,1875 e altura 62, sem alerta (>15% área, >8% altura); recalcular contra ativos atuais. QA.json contém métricas. Inspeção HD branco e verde sem retângulo visível; demais evidências disponíveis. GIF 16 quadros, 80ms cada, máscaras idênticas à folha HD. QA-INTEGRIDADE-001: hashes dos blobs conferidos antes de publicar; manifesto na candidata. Claude: conferir QA e comparativos atuais, integrar exclusivamente ataque_leve.N via INTEGRADAS após validação, preservar V01 e demais ativos; manter timing/mecânica. Testar apoio Q6–11 e recuperação Q16→idle. Integração e aprovação jogável pendentes. Próxima revisão Noroeste V03 mediante autorização individual.
Pasta: art-source/characters/fox/candidatas/DIR-006_Ataque_Leve_Norte_V02/


## DIR-006 Ataque Leve Noroeste V03 — 06/12/2026
Igor aprovou visualmente V03. Revisão corretiva da V02: continuidade da espada na direita anatômica, especialmente Q5–6; orientação NO preservada, pés apoiados. Atenção Q10–11 e Q16→idle: oclusão da empunhadura pela cabeça e retorno da lâmina exigem teste jogável. Contagem histórica 29/37 inalterada. Fonte RGBA 1338×1175 preservada; escala 0,96, alfa binário limiar 128, maior componente 8-conexo em cada escala; 16 hashes distintos por escala, margens livres. 16×80ms=1280ms; mestre 328×288 pivô (164,269), HD 164×144 (82,134), jogo 82×72 (41,67). Área média jogo 1670,75, altura Q1 60; comparação histórica preliminar 1802,1875/62 sem alerta; recalcular contra ativos atuais. QA.json registra métricas. Inspeção HD branco e verde sem resíduos evidentes após tratamento. QA-INTEGRIDADE-001: hashes dos blobs conferidos antes de publicar; manifesto na candidata. Claude: conferir máscaras GIF, fundos e comparativos, integrar exclusivamente ataque_leve.NO via INTEGRADAS após validação, preservar V02 e demais ativos, manter timing/mecânica. Revisões NE/N/NO produzidas e aprovadas visualmente; integração e teste jogável permanecem pendentes. Confirmar integração O/SO e retestar família antes de avançar DIR-007.
Pasta: art-source/characters/fox/candidatas/DIR-006_Ataque_Leve_Noroeste_V03/

## Integração DIR-006 completa — ataques leves NE V02, N V02, NO V03, O V01, SO V01 — 06/12/2026 (Claude)
Integradas as 5 versões aprovadas (CHANGELOG 0.0.27; PR #1 do Noroeste V03 entrou na main por fast-forward). Ataque leve com 8/8 direções genuínas, 16 × 80 ms cada, timing e mecânica inalterados; versões substituídas preservadas em `substituidas/`. Manifestos de integridade conferidos; só as 5 direções mudaram (pixel a pixel). NE/N com pés plantados (correção da perna confirmada nos dados). NO: espada contínua de 1 a 10; em Q10→11 passa por trás da cabeça (mão oculta em Q11, tira de ≈ 2 px só no HD); retorno ao idle dentro do padrão das direções aprovadas. Ponto de atenção: SO muito parecido com O (silhueta 84,5%). Testes: 71. **Pendente: teste jogável do Igor nas 8 direções** (QA-LAB-002) antes de DIR-007. Rolagem rápida (600 ms) continua pendente.

## Teste jogável do Igor — validação geral (build c7920ad) — 06/12/2026
- **Idle (8 direções):** aprovado no jogo ("magnífico").
- **Caminhada (8 direções):** aprovada no jogo ("magnífico").
- **Esquiva (8 direções):** aprovada visualmente ("perfeita").
  - Continua **rápida demais** a 600 ms.
  - Igor quer avaliar algo como "0,75× ou 0,65×" (em aberto: fator de velocidade ou duração em segundos), a confirmar no Lab.
  - Nenhuma mudança feita.
- **Corrida — reprovada no jogo em L, NE, NO, O e SO:** muito diferente da caminhada (capa mais escura, mochila diferente, "não está fiel").
  - Conferência do Claude: essas 5 ainda são do backup antigo (Leste_03, Nordeste_32, Noroeste_46, Oeste_19, Sudoeste_21). Mochila em rolos espirais, cabeça maior, capa mais escura: pixels escuros 35–36% contra 30–34% na caminhada.
  - Só SE V01 e N V02 são novas. A S (Sul_44) também é do backup, com o mesmo estilo antigo; Igor não a citou, mas convém avaliar junto.
  - Nenhum ativo alterado.
- **Ataque leve (8 direções):** desenhos "muito bons", mas o corpo fica **parado demais**: só o braço/espada se move.
  - Igor quer mais vida no corpo acompanhando o golpe, como na referência de Stardew Valley que mostrou: um pulinho ou passinho para frente, os outros membros reagindo.
  - A referência é um vídeo de terceiros e fica fora do repositório (PR-CONT-001).
  - Caminhos possíveis, a decidir:
    - (a) arte, com revisão do corpo nos quadros;
    - (b) motor, com um pequeno avanço de alguns px durante o golpe, sem redesenhar;
    - (c) os dois.
- Próximo passo: Igor encaminha ao ChatGPT. Nada implementado.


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

## Adendo 006 — integração técnica e build de teste — 06/12/2026 (Claude)
PR #3 incorporado (merge 2f90138). Manifesto conferido (92/92). Corridas L V02, NE V03, NO V03, O V02 e SO V02 integradas (960 ms, timing mantido; backups em `substituidas/`); corrida sem alertas de tamanho. Piloto ataque leve Sul V02 integrado como **alternativa** (V01 segue oficial); avanço real 0/4/8 px nos Q10–12 só no V02, selecionável no Lab (teclas 4–7). Esquiva com presets de teste 600/800/923 ms (teclas 1–3), padrão 600 ms. Parede de teste para colisão (o Lab não tem física). Testes 93; smoke local verde. **Nada foi promovido**: velocidade da esquiva, distância do avanço e expansão do piloto dependem da validação jogável do Igor. DIR-007 bloqueada. Detalhes e tabela de casos: QA-LAB-002; CHANGELOG 0.0.28.

## Validação jogável do Igor — locomoção completa — 06/12/2026 (build 89f8469)
- **Parado, caminhada, corrida e esquiva: aprovados no jogo nas 8 direções** (S, SE, L, NE, N, NO, O, SO). Nas palavras do Igor: "mais que aprovados, perfeitos". Vale também para as corridas do Adendo 006 (L V02, NE V03, NO V03, O V02, SO V02).
- Ressalva: a esquiva "ainda está rapidinha". É detalhe, sem bloqueio. A duração final ainda não foi escolhida; o padrão continua 600 ms e as opções 800/923 ms estão no Lab (teclas 1–3).
- Próximos: ataques leves (piloto Sul V02 com avanço 0/4/8 px aguardando avaliação) e ataques pesados (DIR-007, liberada só depois da validação do ataque leve).
