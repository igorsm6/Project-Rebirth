# GD-028 — Santuários das Estações (nome provisório)
06/12/2026 | Origem: ideia de Igor | Estado: proposta registrada, não autorizada para implementação.

## Conceito do diretor criativo
O calendário anual de Kuhikugu tem primavera, verão, outono e inverno. Cada estação possui cultivos, peixes e recursos coletáveis próprios. Cada estação terá uma masmorra correspondente, desbloqueada por entregas de conjuntos de recursos sazonais. Exemplo: entregar quatro ou cinco variedades de cultivos da primavera abre a masmorra; entregar os peixes da primavera abre outro estágio; entregar recursos coletáveis abre outro estágio. Repete-se o princípio nas quatro estações. Masmorras contêm níveis, chefe final e recompensa exclusiva. A qualidade dos itens entregues influencia o nível/dificuldade da masmorra. Inspiração funcional: progressão por conjuntos de doações do centro comunitário de Stardew Valley; apresentação, regras, narrativa e recompensas serão próprias de Kuhikugu.

## Proposta de detalhamento (ChatGPT, pendente de aprovação)
Cada santuário possui três selos independentes: Colheita, Águas e Natureza. Colheita abre a entrada; Águas e Natureza abrem alas adicionais; concluir todos e vencer desafios abre o chefe final. Entregas persistem entre estações e anos, sem perda de progresso. Qualidade normal/rara/épica define dificuldade opcional ou nível de ressonância, com indicação prévia de risco e recompensa; não tornar qualidade máxima requisito obrigatório para concluir a história. Acesso após desbloqueio preferencialmente permanente; ciclos futuros podem oferecer desafios opcionais. Recompensas exemplificativas: sementes especiais, receitas, ferramentas, equipamento sazonal, fragmentos de lore e benefícios vinculados à região; nenhuma lista definitiva.

| Estação | Tema ilustrativo | Conjuntos |
|---|---|---|
| Primavera | Ruínas tomadas por raízes | Cultivos, peixes, recursos silvestres |
| Verão | Santuário solar | Cultivos, peixes, recursos silvestres |
| Outono | Cripta de folhas e fungos | Cultivos, peixes, recursos silvestres |
| Inverno | Ruínas glaciais | Recursos cultiváveis de inverno, peixes, recursos silvestres |

## Integração
SYS-10 Agricultura, SYS-12 Profissões, SYS-24 Masmorras e chefes, SYS-28 Tempo, SYS-29 Clima, SYS-01 Legado Vivo, SYS-04 Ressonância. Definições orientadas a dados com IDs estáveis, progresso persistente, entrega atômica e recompensa idempotente. Evitar duplicar Fios do Destino ou projetos comunitários. Começar, se aprovado futuramente, com uma masmorra protótipo antes de quatro.

## Decisões pendentes
Quantidade de níveis e itens, regras de qualidade (média, mínimo ou pontuação), entrega parcial, dificuldade, repetibilidade, recompensas, acesso fora da estação, alternativas a pesca/agricultura, lore, coop e escopo do vertical slice. Nenhum recurso, chefe ou nome definitivo aprovado. Não alterar DIR-R01 ou DIR-006.

## Adendo 001 — Reexploração permanente e Masmorra Suprema (06/12/2026)
Decisões conceituais de Igor: uma vez desbloqueada, cada masmorra/ala permanece aberta, inclusive após sua primeira conclusão, para farmar XP, tentar novamente drops não obtidos e extrair minérios próprios daquela masmorra. Os conjuntos sazonais de cultivos, peixes e coletáveis continuam desbloqueando estágios progressivamente. A entrega de todos os itens exigidos pelos conjuntos das quatro masmorras sazonais desbloqueia uma quinta masmorra, a Masmorra Suprema (nome provisório), conteúdo de endgame e o maior desafio entre elas. Nela se encontra o complemento final do plot twist da história, ligado ao desaparecimento humano e à narrativa já estabelecida; não definir a revelação antecipadamente nem substituir o arco principal sem nova decisão. O requisito expresso é completar as entregas, não obrigatoriamente derrotar todos os chefes sazonais (este requisito adicional não foi aprovado).

Sugestões para avaliação posterior: separar recompensas únicas de primeira vitória de drops repetíveis; renovar inimigos e depósitos de minério por ciclos equilibrados, sem duplicar recompensas únicas ou permitir exploração de economia por reinício; oferecer tabelas de drop específicas por ala/dificuldade; registrar desbloqueios persistentes e apresentar progresso global dos conjuntos. Acessos permanentes não exigem repetir doações. Definir respawn, taxas de drop, XP, checkpoints, dificuldade, coop e requisitos narrativos com Igor e Claude. Não implementar agora nem alterar a DIR-006.

## Adendo 002 — Coleção e desbloqueio integrados (06/12/2026)
Igor esclarece que GD-028 combina coleção/catalogação de itens (biblioteca/museu) e entregas de conjuntos que liberam conteúdo jogável. Doações registradas no Compêndio (SYS-22) também desbloqueiam estágios de masmorras, novos conteúdos, recursos, itens e minérios próprios. Evitar doações duplicadas em sistemas paralelos. Sugestão pendente: distinguir item descoberto de item entregue; uma entrega válida registra a coleção e atualiza o conjunto numa única transação persistente. Recursos desbloqueados alimentam novas coleções e receitas sem dependências circulares. Nomes, UI e balanceamento a definir. Arte conceitual original, não layout nem boss definitivo:

![Masmorra Suprema](../referencias/masmorras_sazonais/masmorra_suprema.png)

## Adendo 003 — Liberdade de jornada e ausência de prazo (06/12/2026)
Diretriz conceitual explícita de Igor: GD-028 é conteúdo opcional, sem prazo obrigatório ou penalidade por não completar conjuntos no primeiro, segundo ou qualquer ano. O jogador pode dedicar-se exclusivamente à agricultura, colheita, relações, profissões ou outras atividades, sem obrigação de entrar em masmorras. O calendário, as estações e acontecimentos do mundo continuam normalmente; entregas parciais, coleções e desbloqueios persistem indefinidamente. Recursos sazonais necessários voltam a ficar disponíveis nos ciclos seguintes; nenhuma oportunidade essencial se perde permanentemente pela passagem do tempo. O jogador pode retomar quando desejar, beneficiando-se naturalmente de fazenda, ferramentas e recursos melhorados. A Masmorra Suprema e a revelação narrativa complementar permanecem opcionais, não condicionam a liberdade de continuar vivendo no mundo. Não confundir mudanças naturais de estação com punição por atraso. Critérios futuros: testar mudança de estação/ano, save/load, retorno após vários anos, ausência de reset ou penalidade, e viabilidade de uma jornada sem completar GD-028. Sem implementação nem alteração da DIR-006.
