# DIR-006 — Ataque Leve Norte V01

Aprovada visualmente por Igor em 06/12/2026. Candidata para integração, não integrada.

Referências: Model Sheet V02 (raposa superior esquerda), Idle Norte, ataques Sul/Sudeste/Leste/Nordeste aprovados; PR-CONT-001, QA-LAB-002, Adendo 005 e QA-INTEGRIDADE-001.

Vista de costas, espada medieval inicial na mão direita, golpe único com antecipação, execução, recuperação. Primeira tentativa arquivada em tentativa_reprovada.png: fundo sem transparência real, **não usar**. Segunda geração corrigiu o fundo e foi aprovada. Original aprovado preservado integralmente. A ligeira lateralização Q11–13 é ponto de atenção no Lab, não correção automática.


## Ataque Leve Norte V01 — aprovação e entrega (06/12/2026)
Igor autorizou produção e aprovou visualmente V01. 26/37 produzidas e aprovadas visualmente, 5/8 ataques leves novos; 11 restantes. Escala 0,90; 16×80ms = 1280ms; mestre 328×288 pivô (164,269), HD 164×144 (82,134), jogo 82×72 (41,67). Âncora original x151; bases dos pés por quadro na ficha QA. Original RGBA com 60,84% alfa zero; folhas com alfa binário, 16 hashes distintos, um componente por quadro (8 vizinhos), zero pixels soltos, margens livres. Quase pretos RGB máx <10, alfa≥128: original 2476–2901, mestre 1999–2434, HD 482–619, jogo 123–166. GIF com máscaras e duração conferidas. Área média jogo 1679,875 vs mediana 1802,1875 (−6,79%); altura Q1 61 vs 62 (−1,61%): sem alertas Adendo 005; referências ativas conferidas por hash no head 7c86c8c0da0b3aa3f369da8ee24234f83161f8ad. Área inclui espada. QA-INTEGRIDADE-001: manifesto por arquivo com bytes e SHA Git/SHA256; todos os blobs comparados ao local antes do commit, revalidação pós-push obrigatória. Claude integra exclusivamente ataque_leve.N via INTEGRADAS, preserva anterior e demais ativos, testa Q11–13 (leve lateralização), visibilidade e timing da espada, Q16→idle, transições NO/N/NE. Não alterar mecânica nem timing. Integração e validação jogável pendentes. SE, L, NE já integrados no head de referência. Próxima DIR-006 Noroeste após autorização individual.
Pasta: art-source/characters/fox/candidatas/DIR-006_Ataque_Leve_Norte_V01/

## Entrega
- Original, GIF, mestre, HD, jogo, oito evidências branco/verde, relatório QA e manifesto de integridade.
- Aplicar catalogo_patch.json somente à direção N. Preservar os ativos anteriores e verificar catálogo e CI.
