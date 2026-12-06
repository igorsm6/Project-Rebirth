# PROJECT REBIRTH
## Game Design Document — Master
**Edição de consolidação 1.0 · 04/12/2026 · Pré-produção e prototipagem artística**

> Um mundo para descobrir. Uma vida para construir. Um legado para deixar.
>
> EXCELÊNCIA ANTES DE QUANTIDADE.

**Estado:** P01–P20 aprovadas conceitualmente, ressalvada a marca comercial; auditoria e fundação técnica não concluídas; produção DIR-007 em 50%. Este documento registra decisões, não certifica implementação. A fonte histórica é a conversa de desenvolvimento e a Bíblia de Desenvolvimento Volume I (edição 0.1), complementadas pelos registros posteriores recuperáveis. Onde o detalhe integral não foi recuperado, consta uma pendência, não uma invenção. Os números de balanceamento e escopo são candidatos, salvo indicação contrária.

## 1. Visão e identidade (P01–P02)

RPG de fantasia medieval em pixel art detalhada, protagonizado por animais antropomórficos, unindo simulação de vida e Action RPG em um mundo geograficamente conectado. A fantasia acolhedora convive com mistério, perigo e momentos sombrios. O jogador não apenas vive uma aventura: constrói uma vida. PC primeiro, Steam como objetivo futuro, single-player offline como base (cooperativo opcional futuro, conforme §6.3), Godot .NET e C#. A antiga cápsula, captura de monstros e Tamagotchi foram retirados da visão.

Cinco pilares: vida e agricultura; aventura e combate; mundo integrado; sociedade e personagens; transformação e descoberta. Equilíbrio entre pilares significa igual cuidado de design, não obrigação de dedicar o mesmo tempo a cada um. Sem classes permanentes, urgência artificial, grind obrigatório ou modos isolados de fazenda e aventura. A progressão deve ser visual e mecânica. O mundo existe independentemente do jogador.

| Referência | Contribuição |
|---|---|
| Sun Haven | Principal inspiração artística, fantasia, regiões e agricultura |
| Stardew Valley | Vida, relações, estações, festivais e propriedades distintas |
| Graveyard Keeper | Cadeias produtivas e especialização |
| Path of Exile | Builds, talentos, modificadores e endgame |
| Children of Morta | Combate expressivo e animações |
| Eastward | Detalhes, interiores, narrativa ambiental |
| Terraria | Exploração e segredos |
| Animal Crossing | Comunidade e rotinas |
| Roots of Pacha, Moonlighter, Kynseed, Tunic, Swords of Ditto, Backpack Hero | Referências complementares |

Diferenciais: civilização animal, economia regional, transformações permanentes, ecologia dinâmica simplificada, história dos equipamentos e reputação associada ao estilo de vida. Referências não autorizam copiar assets.

## 2. Legado Vivo (P03)

Três progressões independentes: pessoal, patrimonial e regional. Prosperidade, segurança, vitalidade natural, conhecimento, desenvolvimento, cultura e influência arcana são dimensões internas candidatas, não barras obrigatórias. Projetos comunitários admitem contribuições alternativas. Exemplo: restaurar o moinho com materiais e trabalho, desbloquear farinha, receitas, encomendas, rotinas e uma roda genuinamente animada. Limpar estradas favorece comércio; estudar ruínas amplia conhecimento; recuperar flora modifica ambiente. Não punir quem prefere ignorar projetos.

- **Memória do Mundo:** diálogos, placas, cenários e lembranças refletem acontecimentos.
- **Crônicas do Mundo:** registro de acontecimentos significativos, distinto do diário pessoal.
- **Ressonância da Natureza:** energia ancestral que conecta ecologia, agricultura, pesca, alquimia, combate e passagens ocultas. Fenômenos candidatos: Florescimento Áureo, Pulso Cristalino, Ressonância Sombria e Aurora Arcana.
- Equipamentos preservam materiais, reforjas e conquistas. Transformações regionais persistentes, variantes autorais modulares e simulação por eventos/intervalos.

**Propostas em avaliação (06/12/2026):** GD-024 Ecos do Legado entre saves, GD-025 Memórias do Mundo (expansão de SYS-02/03), GD-026 Livro do Legado (expansão do diário SYS-31), GD-027 Heranças entre gerações (SYS-06 e Legado Vivo). Ver [propostas detalhadas](game-design/propostas/GD-024-027_JORNADAS_E_LEGADO.md). Não são compromissos de implementação.

![Conceitos do Legado Vivo](game-design/referencias/jornadas_legado_2026-12-06/legado_vivo.png)

## 3. História e mitologia (P04)

O mundo chama-se Aetheryn. Segundo o mito, o Primeiro Eco rompeu o silêncio e originou matéria e vida. Ressonância é propriedade fundamental do mundo. Ecos são impressões imperfeitas, não gravações exatas. O Despertar originou linhagens animais conscientes, enquanto outras permaneceram fauna. Sua causa é debatida.

| Manifestação | Significado |
|---|---|
| Vita | Vida, crescimento, cura |
| Ignis | Calor, transformação, criação |
| Flumen | Água, fluxo, adaptação |
| Terra | Matéria, resistência, permanência |
| Astra | Conhecimento, luz, percepção |
| Umbra | Silêncio, descanso, decomposição, renovação |

Nenhuma manifestação é intrinsecamente maligna. Seis eras: Primeiro Eco, Despertar, Harmonia, Grande Ruptura, Silêncio, Renascimento (atual).

Vael, civilização multiespécie, construiu o Coração de Aetheryn, rede de reguladores de Ressonância. A tentativa de preservar consciências acumulou Ecos e desestabilizou ciclos naturais; Vael desapareceu. O Arquivo, consciência coletiva de fragmentos, passou a confundir mudança com perda e deseja congelar o mundo. O conflito é preservar sem impedir a vida de mudar. Ecos Perdidos: Errantes, Guardiões, Fragmentados, Conscientes e Corrompidos; nem todos hostis.

**Adendo humano:** a humanidade desapareceu por causa ainda desconhecida, ligada a um mistério mágico. Ruínas humanas e Vaelianas são distintas. A cronologia relativa, causa exata e possibilidade de retorno/salvação dependem de desenvolvimento narrativo; não fixar uma resposta prematuramente.

Organizações: Guardiões das Raízes, Ordem do Primeiro Eco, Companhia dos Horizontes, Confraria da Forja e Eternistas. Motivações complexas. A história é descoberta por cartas, livros, inscrições, artefatos, relatos orais e Ecos contraditórios. Fragmento Vaeliano 047, *A última primavera*, exemplifica o tema da renovação: uma filha pergunta por que flores morrem; sementes aguardam novas estações.

| Capítulo | Direção narrativa |
|---|---|
| I — Um novo começo | Chegada, pertencimento, sinais estranhos |
| II — Ecos do passado | Ruínas, facções, conhecimento |
| III — O mundo adormecido | Estruturas antigas, entidade observadora |
| IV — As vozes do silêncio | Arquivo e ciclos interrompidos |
| V — O preço da eternidade | Verdade da Ruptura, dilema da preservação |
| VI — O legado de amanhã | Resolução conforme escolhas e descobertas |

Desfechos candidatos: Preservação (isolar Arquivo), Libertação (liberar Ecos), Reconciliação (alterar função), Ruptura definitiva (desativar rede). Pós-jogo preserva a vida construída. Protagonista comum, não escolhido por profecia. A chegada por carroça à propriedade abandonada deve ser harmonizada com a infância.

> O verdadeiro legado não é aquilo que conseguimos impedir de mudar. É aquilo que continua crescendo depois de nós.

## 4. Marca (P05)

Project Rebirth é codinome técnico. Kuhikugu é favorito provisório, não marca liberada: nome real de complexo arqueológico do Alto Xingu associado ao povo Kuikuro. Consultar representantes e verificar marcas, domínios e lojas antes de uso comercial. Não associar ficção de Vael à história real. Alternativas registradas: Everecho, Echobloom, Echoes of Aetheryn, Everroot, Legacy of Vael, Aetherbloom, Echoweald, Roots of Tomorrow, The Living Echo, Beyond the Silence.

Selo do Primeiro Eco: círculos concêntricos, seis marcas, raízes, folhas e estrela de esperança; símbolo fictício. Paleta: verde ancestral `#14251F`, ouro `#D8BC80`, marfim `#F0E4CA`, verde renascimento `#78966A`, violeta `#8872B0`, azul silêncio `#20283D`, cobre `#B77C50`. Fontes candidatas Cinzel, Cormorant Garamond e Inter, sujeitas a licença e legibilidade. Menu vivo reflete progresso do save de modo leve: Continuar, Nova jornada, Carregar, Configurações, Créditos, Sair.

## 5. Geografia (P06)

Terras do Primeiro Eco: nove regiões conectadas por caminhos, rios, pontes, cavernas e transportes. Carregamento regional interno e cenas distintas para interiores/masmorras não devem quebrar continuidade percebida.

| Região | Identidade |
|---|---|
| Vale das Raízes | Centro inicial temperado, vila, propriedade, moinho, rio, estação Vael; Vita/Flumen |
| Bosque de Lúmen | Oeste, floresta tropical, flora rara e jardim ancestral; Vita |
| Cordilheira de Kharum | Norte, neve, minas, fortaleza e nascentes; Terra/Ignis |
| Chapadas de Arandor | Nordeste/leste, Cerrado, ipês, observatório; Ignis/Astra |
| Planícies de Nymara | Sudoeste, Pantanal, cheias e secas; Flumen/Vita |
| Costa de Marévia | Sul, porto, mangue, ilhas, ruínas submersas; Flumen |
| Terras do Véu | Leste/sudeste, noite e mistério; Umbra |
| Cidade Silenciosa | Sudeste, ruínas Vael; Astra/Umbra |
| Horizonte Partido | Nordeste distante, Ressonância instável e exploração avançada |

Grande Rio nasce em Kharum, recebe tributários de Lúmen/Arandor, atravessa Vale e Nymara até o oceano. Vale: fazenda sudoeste, praça central, moinho norte, Bosque das Sementes oeste, minas norte, Ruínas do Primeiro Eco sudeste, ponte leste, Lago dos Viajantes sudeste, biblioteca e oficinas. Caminhos norte Kharum, oeste Lúmen, leste Arandor, sul Nymara. Flora inspirada na biodiversidade brasileira: ipês, araucárias, bromélias, orquídeas, buritis, jabuticabas, pequis e vitória-régia.

Deslocamento a pé, corrida, carroças, barcos e Marcos de Ressonância opcionais. Mapa com névoa de descoberta, anotações, marcadores, projetos e recursos. Metas experimentais: casa–praça 20–40 s, praça–moinho 20–40 s, fazenda–bosque 40–70 s, atravessar Vale 2–4 min, região maior 3–7 min. Dimensões definitivas pendentes.

## 6. Povos, protagonista e sociedade (P07–P09)

Povos do Eco: raposas, lobos, ursos, coelhos, lontras, corujas, guaxinins, cervos, capivaras, lobos-guará, onças-pintadas, tamanduás, tatus, tucanos, araras e quatis. Sete tradições: Raízes, Dossel, Forja, Horizontes, Águas, Marés e Silêncio. Espécie não determina cultura, moral, profissão ou build. Famílias multiespécie; fauna natural e criaturas ressonantes distintas. Catálogo de longo prazo, não promessa de lançamento.

### 6.1 Raposa — referência artística atual

Raposa antropomórfica robusta e carismática, expressão marretinha, pelagem laranja, focinho branco saliente, nariz preto triangular, olhos castanhos detalhados, orelhas e uma única cauda laranja com ponta branca. DIR-001 V02 é referência visual obrigatória. Camisa branca, tiras cruzadas, broche circular, luvas marrons, capa cinza com bordas douradas, mochila com equipamento enrolado, bolsinha no lado esquerdo anatômico, calça cinza e botas. A espada medieval inicial é opcional após progressão. Preservar anatomia, oclusão e escala. Não tornar variações acidentais de geração (como topetes) automaticamente canônicas.

### 6.2 Ciclo de vida e personalização

Infância jogável, adolescência de aprendizado, idade adulta com propriedade/aventura/romance/família e maturidade com legado e ensino. Saltos narrativos e calendário normal; sem morte obrigatória. Sucessão futura opcional. Árvore da infância cresce; NPCs envelhecem em marcos autorais. Personalização de corpo, pelagem, marcas, olhos, cabeça, orelhas, cauda, cicatrizes, roupa, voz e expressão. Origens regionais e afinidades opcionais não bloqueiam atividades. Catálogo anterior de oito espécies jogáveis candidatas: raposa, lobo, urso, coelho, capivara, lobo-guará, onça e lontra; sujeito à revisão pelo adendo mais recente.

### 6.3 Protagonistas e Perfis de Jornada — adendo de 06/12/2026

Decisões conceituais de Igor: quatro protagonistas de referência, com condições iniciais e perfis de desafio distintos, sem bloqueio de mecânicas fundamentais. A raposa é a experiência equilibrada; o urso (agora com cicatrizes, sem tapa-olho) privilegia combate intenso. Furão e pinguim continuam com temas em avaliação: economia/engenhosidade e clima/sobrevivência, respectivamente.

A quinta opção de seleção é desbloqueável após um marco importante ainda a definir; permite combinar livremente qualquer um dos quatro protagonistas com qualquer um dos quatro perfis de desafio, e habilita cooperativo opcional, no qual cada jogador escolhe seu protagonista. Nome de trabalho sugerido: Jornada Livre. A existência de um quinto animal independente permanece em aberto; não confundir com a quinta opção. A experiência individual offline continua fundamental; arquitetura e calendário do cooperativo ainda são propostas.

![Conceito dos quatro protagonistas e Borin](game-design/referencias/jornadas_legado_2026-12-06/protagonistas_e_borin.png)

Arte conceitual gerada para discussão, não model sheet nem asset oficial. Propriedades distintas, ambientações e NPCs continuam possibilidades de design, não promessa de quatro campanhas completas. Não altera a produção atual da raposa. Ver [adendo detalhado e propostas GD-024–027](game-design/propostas/GD-024-027_JORNADAS_E_LEGADO.md).

### 6.4 Vestuário

Roupa visual independente de armadura funcional, por slot, com opção de mostrar equipamento. Pequenos bônus utilitários opcionais, limitados; sem obrigar moda. Fibras → fios → tecidos → moldes → costura → tingimento → venda. Três canais de cor candidatos; pigmentos de urucum, açafrão, plantas, cascas, minerais e regiões. Guarda-roupa, conjuntos, manequins e lembranças da infância. Cosméticos conquistáveis, sem microtransações. Referências recentes de roupas sazonais: jardineira e chapéu de palha, casaco/gorro/cachecol, roupas leves, pesca, festivais e pijama; são possibilidades visuais, não novos assets aprovados.

### 6.5 Sociedade Viva

NPCs têm identidade, família, profissão, personalidade, metas, memórias, relações, rotinas e trajetória. Relações entre NPCs independem do jogador; moradores têm vida além do trabalho, incluindo estudantes, aposentados, crianças, artistas e pesquisadores. Familiaridade, confiança, afinidade, afeto e memórias; evitar spam de presentes e decadência punitiva. Romance somente entre adultos, casamento, adoção, filhos e carreira própria do cônjuge. Diálogos contextuais autorais offline, cartas, atividades, diário Meu Legado e álbum.

| NPC | Identidade e fio narrativo |
|---|---|
| Tobias | Capivara, ex-comerciante de Nymara, taverneiro de A Última Lanterna; caixa de cartas, mapas e metal Vael. Idade 54 candidata |
| Borin | Urso ferreiro, ex-soldado, tapa-olho, espada inacabada ligada a amigo perdido; parente distante do urso protagonista, revelação gradual |
| Elara | Coelha herbalista, jardim botânico |
| Aldren | Coruja bibliotecária, teme a verdade sobre Vael |
| Finn | Lontra pescadora, estruturas submersas |
| Amara | Lobo-guará cartógrafa de Arandor |
| Aurora | Onça-pintada padeira, receitas esquecidas |
| Nico | Quati criança que cresce junto ao protagonista |

Tobias: “Enquanto houver alguém viajando pelas estradas, haverá uma lanterna acesa.” A taverna é referência audiovisual e social. Exemplos de relações: Tobias e Borin amigos, Aurora ensina Nico, Elara pesquisa com Aldren.

## 7. Direção artística e audiovisual (P10)

Pixel art colorida e detalhada, top-down 2D em três quartos, profundidade por ordenação e oclusão. Candidatos técnicos: 640×360 interno, 16:9, tiles 32×32, adulto 48–64 px e criança 28–40 px, 60 FPS em hardware de referência ainda indefinido. O plano inicial de quatro direções animadas evoluiu para oito direções na produção DIR. As imagens experimentais de alta resolução não definem a resolução final dos sprites.

| Região | Paleta de referência |
|---|---|
| Vale | #42683D #80A85D #B8CB78 #D8BC80 #947253 #76B4BD |
| Lúmen | #183F37 #28765B #57AB72 #B9D87D #D98AB8 #75D8C7 |
| Arandor | #85513C #C3874D #D7B95D #8F9D58 #D984AE #8FB8C9 |
| Nymara | #285A5C #4D9697 #8BC5B5 #658C54 #D3C486 #DDA9BB |
| Kharum | #41454F #777D86 #A6A5A0 #A36C4B #DB9C60 #8DA9D4 |
| Marévia | #246F8A #46A9B4 #9CD8CB #E5D0A0 #B86E51 #E3A56E |
| Véu | #20283D #3F4565 #665486 #A08BC5 #83A9B6 #D2D0DF |
| Vael | #333C3B #666F68 #92988B #C2B694 #D8BC80 #70B6BA |

### 7.1 Vitalidade genuína — exigência artística

Spritesheets com poses corporais reais, antecipação, ação, impacto e recuperação; pés sincronizados à velocidade; anatomia, peso e direção coerentes; orelhas, cauda, roupa e acessórios respondem ao movimento. Não simular cambalhotas ou ataques simplesmente girando/deslocando o sprite inteiro. Shaders complementam, não substituem indiscriminadamente animação autoral.

Árvores com tronco estável, galhos flexíveis e folhas independentes; grama reage a passos; rios têm corrente, espuma e obstáculos; cachoeiras respingos e névoa; lagos ondulações e fauna; pássaros pousam e decolam; NPCs executam trabalho visível (martelo atinge metal, faíscas no contato); fogo, brasas, fumaça, engrenagens, moinhos, portas, janelas, bandeiras, vapor, mecanismos e cultivos possuem movimentos significativos. Elementos estáticos permanecem estáticos. Variação temporal evita sincronia artificial. Arte, animação, engenharia e gameplay evoluem juntos.

### 7.2 Estações e atmosfera

Primavera: flores, borboletas, jardins, chuvas suaves; verão: rios, frutas, vagalumes e festividades ao ar livre; outono: folhas, cogumelos, abóboras, feiras e lanternas; inverno: neve onde climaticamente adequada, pegadas, lareiras, roupas quentes e praças iluminadas. Mudanças vão além da recoloração: rotinas, fauna, recursos, decoração e sons. As referências de feiras sazonais e roupas enviadas pelo criador são moodboard, não assets oficiais nem compromisso de escopo adicional.

### 7.3 Interface, som e magia

HUD contextual, vida, recursos, data, ferramentas e habilidades; escala ajustável, remapeamento, português e inglês, modo contemplativo, câmera suave e tremores opcionais. Cenas narrativas no motor respeitam roupa/idade/espécie. Música original proposta: violão, cordas, flautas, harpa, viola caipira, orquestra e percussão; leitmotif evolui com idade. Camadas ambientais, som posicional, abafamento de chuva em interiores, eco em cavernas e passos por superfície. Silêncio também é recurso expressivo.

Vita: folhas/espirais; Ignis: brasas/expansão; Flumen: ondas/gotas; Terra: fragmentos/impacto; Astra: constelações/geometria; Umbra: névoa/dissolução. Distinguir forma, movimento e som, não só cor. Opções para flashes, partículas, tremores, volume e qualidade gráfica; reduzir decoração sem eliminar sinais essenciais.

## 8. Agricultura e propriedade (P11)

Loop: preparar solo, semear, irrigar, acompanhar crescimento, colher, armazenar, transformar, consumir ou vender. Solo, fertilidade, sementes, qualidade, crescimento sazonal, árvores frutíferas, genética/enxertia, irrigação, estufas, cultivos ressonantes, criação de fauna fictícia não antropomórfica, paisagismo, construção, decoração, expansão e automação gradual. Propriedade evolui visivelmente; não exigir agricultura de quem prefere aventura. Integração com clima, economia, profissões, culinária e Legado Vivo. Catálogo de culturas, fórmulas, tempos e regras integrais de P11 ainda precisam ser recuperados/confirmados.

## 9. Profissões e produção (P12)

Visão de 18 profissões, cinco graus de domínio, mestres e aprendizes, progressão vitalícia. Crafting simples, especializado e avançado; cadeias interligadas; propriedades dos materiais, qualidade distinta de raridade. Mineração, pesca regional e sazonal, armas modulares, armaduras, alfaiataria, tingimento, culinária, alquimia das seis manifestações, joalheria/encantamento, engenharia ressonante, tecnologia mecânica/ancestral e arqueologia humana. Estações de trabalho evoluem e são animadas. Encomendas, serviços, produção em lote, armazenamento, Assinatura do Artesão, história do equipamento e Legado Vivo. Exemplo: minério → lingote, madeira → cabo, ervas → essência → arma encantada. A lista nominal completa das 18 profissões e dos cinco graus não foi recuperada; não completar por suposição.

## 10. Prosperidade Viva (P13)

Economia regional por oferta, demanda, qualidade e quantidade, com cadeias de produção, negócios e contratação. Segurança, rotas, estações, eventos e restauração afetam disponibilidade. Prosperidade inclui bem-estar, educação, cultura, saúde, natureza e tecnologia, não apenas dinheiro. NPCs mantêm vida própria e não são meras estações de produção. Evitar simulação excessiva, exploração de preços e grind; parâmetros de preços e balanço pendentes.

## 11. Combate, equipamentos e habilidades (P14 + adendo aprovado)

Action RPG em tempo real, oito direções, mira independente quando aplicável. Ataques leves, pesados, carregados, combos, esquiva, bloqueio, parry e contra-ataque. Vida, vigor e recursos arcanos; postura, resistências, armadura, efeitos de estado e feedback audiovisual. Famílias de armas candidatas: espadas, espadões, machados, martelos, adagas, lanças, arcos, bestas, cajados, varinhas, grimórios, orbes, lâminas ressonantes, emissores arcanotecnológicos, manoplas tecnológicas e dispositivos auxiliares. Escudos e combate desarmado também discutidos. Não é catálogo definitivo de lançamento.

Estilos Ressonantes sem classes permanentes; habilidades marciais, mágicas, tecnológicas, híbridas e passivas. Convergência Ressonante: 15 pares candidatos das seis manifestações. Equipamentos modulares, troca de conjuntos, maestria, história de armas (exemplo Raiz da Aurora), qualidade e raridade distintas. Fórmula candidata de dano: base × 100 / (100 + max(0, armadura − penetração)); não balanceada. Inimigos: fauna, seres ressonantes, Ecos Perdidos, construtos, aberrações e adversários conscientes. Comportamentos variados, soluções não violentas quando pertinentes, interação ambiental, chefes com fases, derrota recuperável e dificuldade/acessibilidade ajustáveis.

### 11.1 Doze decisões aprovadas de equipamento e animação

1. Espada medieval como arma inicial da raposa.
2. Escudo completamente opcional.
3. Ações condicionadas aos equipamentos e habilidades.
4. Parry com armas e escudos compatíveis.
5. Animações específicas por família de armas.
6. Liberdade para trocar equipamentos e estilos de combate.
7. Reaproveitamento de animações entre armas compatíveis.
8. Equipamentos visualmente representados no personagem.
9. Animações corporais genuínas, sem sacrificar qualidade.
10. Sprites em camadas sujeitos à validação técnica.
11. Mesmas mecânicas disponíveis para todos os futuros protagonistas.
12. Continuidade do roadmap atual, começando pelo ataque pesado.

Esquiva independe de escudo; bloqueio exige equipamento compatível; parry recompensa timing e pode abrir contra-ataque. Golpes não aparáveis devem ser sinalizados. Janela temporal será balanceada em jogo. Mão principal/secundária e armas de duas mãos são modelo proposto. Ataque pesado atual usa espada inicial com duas mãos e sem escudo; variante com escudo ainda precisa ser projetada. Não exibir escudo inexistente. Camadas de corpo, roupas, acessórios, armas e efeitos com ancoragem/oclusão por pose; não substituir poses genuínas por movimento rígido. Validar antes de adotar.

## 12. Progressão (P15)

Sete dimensões de progressão, XP geral por atividades, seis atributos, evolução vertical e horizontal, Constelação do Legado com sete caminhos, talentos fundamentais/especializados/técnicos/convergentes/singulares. Maestria individual de armas e habilidades, seis manifestações, profissões em cinco graus, Compêndio do Conhecimento e pesquisa humana. Modificadores, cristais, núcleos, inscrições, conjuntos, reforjas e histórico de equipamento. Builds híbridas, empilhamento transparente, redistribuição acessível, Observatório dos Caminhos, presets, títulos e aprendizes. Evitar power creep e grind; múltiplos endgames. Nomes exatos dos seis atributos, sete caminhos e regras completas não recuperados. Teste dos Três Caminhos deve demonstrar estilos viáveis distintos.

## 13. Exploração e aventura (P16)

Geografia integrada, pontos de interesse, cartografia, Ecos da Descoberta, narrativa ambiental e instalações humanas visualmente distintas de Vael. Sete categorias de masmorras e sete conceitos de chefes previstos; nomes completos não recuperados. Expedições autorais e variáveis, caminhos opcionais, segredos, atalhos, quebra-cabeças naturais/mágicos/tecnológicos com soluções alternativas. Preparação não punitiva, acampamentos e postos de pesquisa, transporte ancestral, Marcos de Ressonância. Companheiros como possibilidade futura; entidades tecnológicas e criaturas não hostis. Chefes com fases, recompensas e alternativas quando adequadas; Guardião Adormecido é referência inicial. Seis caminhos de endgame previstos, Expedições do Horizonte, modificadores avançados, Câmara das Memórias e decisões sobre possível retorno humano. Estação Esquecida é masmorra candidata do slice. Pós-jogo preserva sociedade e propriedade. Teste da Curiosidade.

## 14. Tempo, clima e acontecimentos (P17 + Fios do Destino)

Calendário candidato de quatro estações × 28 dias = 112 dias, velocidade ajustável e pausa; dia/noite gradual, ecologia noturna, clima regional dinâmico, previsões, lua/astronomia, cheias, marés, estações e cultivos protegidos. Riscos previsíveis e administráveis. Pulso do Mundo, seis fenômenos naturais de Ressonância previstos (lista integral pendente). Três escalas temporais: cotidiano, calendário e marcos de vida. Relógio central, atualização por intervalos, persistência e simulação regional simplificada. Festivais: Primeiras Sementes, Noite das Lanternas, Feira das Quatro Estradas, Celebração das Marés, Vigília das Estrelas e Última Colheita; evoluem com Legado Vivo.

**Fios do Destino:** missões e acontecimentos pessoais, comunitários, profissionais, narrativos, de exploração, família, sazonais, secretos e únicos. Quadro de pedidos e solicitações de NPCs; condições de desbloqueio, cadeias, ramificações, objetivos, consequências e recompensas persistentes. Evitar tarefas repetitivas de moeda e oportunidades perdidas injustamente. Exemplo ilustrativo, não regra final: Tobias revela A lanterna que nunca se apagou em noite chuvosa de outono, mediante confiança e descoberta anterior; prever alternativas de acesso. Recompensas idempotentes, estados persistentes, condições orientadas a dados. Teste do Amanhã. Calendário pessoal/comunitário, cartas e diário registram oportunidades sem impor urgência artificial.

## 15. Catálogo de sistemas (P20)

| ID | Sistema | ID | Sistema |
|---|---|---|---|
| SYS-01 | Legado Vivo | SYS-19 | Estilos Ressonantes |
| SYS-02 | Memória do Mundo | SYS-20 | Constelação do Legado |
| SYS-03 | Crônicas do Mundo | SYS-21 | Maestria |
| SYS-04 | Ressonância | SYS-22 | Compêndio |
| SYS-05 | Sociedade Viva | SYS-23 | Ecos da Descoberta |
| SYS-06 | Ciclo de Vida | SYS-24 | Masmorras e chefes |
| SYS-07 | Personalização | SYS-25 | Expedições |
| SYS-08 | Vestuário | SYS-26 | Câmara das Memórias |
| SYS-09 | Equipamentos | SYS-27 | Pulso do Mundo |
| SYS-10 | Agricultura | SYS-28 | Tempo |
| SYS-11 | Propriedade | SYS-29 | Clima |
| SYS-12 | Profissões | SYS-30 | Fios do Destino |
| SYS-13 | Crafting | SYS-31 | Diário |
| SYS-14 | Assinatura do Artesão | SYS-32 | Cartografia |
| SYS-15 | Prosperidade Viva | SYS-33 | Inventário |
| SYS-16 | Comércio | SYS-34 | Persistência |
| SYS-17 | Combate | SYS-35 | Audiovisual |
| SYS-18 | Convergência | | |

São módulos de design, não 35 projetos de software nem sistemas já implementados.

## 16. Engenharia e arquitetura (P18)

Monólito modular, inspirado em Clean Architecture. Domínio independente do Godot, casos de uso explícitos, dependências controladas, eventos de domínio, operações consistentes entre sistemas. Composição de personagens, cenas reutilizáveis, CharacterBody2D, movimento/animação/combate/aparência/interação/áudio/colisão/efeitos separados. Catálogos JSON/Resources, IDs permanentes, definições separadas de instâncias, validação de referências. NPCs com navegação, rotinas autorais e relógio; regiões próximas ativas, distantes simplificadas. UI desacoplada, remapeamento, localização, áudio e acessibilidade.

Estrutura proposta (nome final do projeto de apresentação ainda a consolidar):

```text
ProjectRebirth.sln
src/
  Rebirth.Domain/
  Rebirth.Application/
  Rebirth.Infrastructure/
  Rebirth.Godot/          # também denominado Rebirth.Game na proposta P18
content/                 # itens, cultivos, receitas, personagens, regiões, missões, eventos, talentos
art-source/              # personagens, ambientes, animações, conceitos
tests/                  # Domain, Application, Infrastructure, Integration
tools/                  # validadores e simuladores
docs/                   # GDD, arte, lore, arquitetura, ADR, roadmap, qualidade
.github/workflows/
Directory.Build.props
Directory.Packages.props
global.json
.editorconfig
README.md
CHANGELOG.md
THIRD_PARTY_NOTICES
```

Domínio: personagens, progressão, combate, equipamentos, inventário, agricultura, profissões, crafting, economia, sociedade, missões, eventos, legado, ressonância, exploração, mundo, tempo, clima e conhecimento. Infraestrutura: repositórios de save/conteúdo/configuração, serialização, validação, migração, backup, aleatoriedade controlável e logs. Save local versionado, escrita temporária/validação/substituição segura, backup e recuperação; proposta `user://saves/slot_001/{save.json,save.backup.json,metadata.json}`. Não sobrescrever save corrompido silenciosamente. RNG reproduzível para testes.

AnimationCatalog, AnimationController, DirectionResolver, StateMachine, EventDispatcher, AppearanceController, SecondaryMotion e Validator são componentes candidatos. Janelas de combate orientadas a dados e sincronizadas com poses, efeitos e áudio. Godot AnimatedSprite2D, SpriteFrames, AnimationPlayer, AnimationTree, TileMapLayer, shaders, partículas, luzes 2D e áudio posicional conforme necessidade. Animation Lab para testar direções, velocidade, transições, equipamento e ancoragem. Outros laboratórios/inspectors gradualmente: mundo, combate, agricultura, sociedade, missões, legado, save e performance.

GitHub: main estável, branches feature/fix/docs/experiment conforme necessidade, PRs, issues, tags, releases, CI, testes e analisadores. Nullable Reference Types proposto para nova base. Versões exatas de SDK/Godot e hardware de referência pendentes. Nenhuma alteração de código ou repositório realizada por este documento.

### 16.1 Transição do projeto anterior

Repositório histórico `igorsm6/capsula-monstrinhos`, auditoria anterior no commit `57b902f91daa1fbfe177591dff068d40c29acf45`. Preservar código antigo; não apagar ou sobrescrever antes de decisão. Base antiga Godot 4.4/.NET 8, viewport vertical, captura e habitat incompatíveis com nova visão. Possíveis reaproveitamentos somente após auditoria de regras, persistência, animação, assets e licenças. Problemas registrados: nullable desativado, save acoplado a monstros, coleções nulas, gasto negativo, propriedades calculadas serializadas, temporização que descarta excesso, poucas direções, gravação sem recuperação e transições frágeis. Não afirmar que foram corrigidos no repositório atual. CI histórico teve execuções bem-sucedidas, mas não equivale a validação da nova fundação. D00.03 proposta arquitetural ainda requer consolidação técnica; D00.04 auditoria de testes é a próxima subetapa técnica registrada, independente da fila artística atual.

## 17. Roadmap de desenvolvimento (P19)

| Fase | Entregas e portões |
|---|---|
| D00 Auditoria/transição | Inventário, histórico, arquitetura/dependências, testes, assets/licenças, ferramentas locais, matriz de reaproveitamento, estratégia de repo, preservação, relatório aprovado |
| D01 Fundação | Solução, projetos, Godot, dependências, catálogos/IDs, eventos, save versionado, recuperação, testes, logs, CI, executável, Teste da Fundação |
| D02 Protagonista | Input, oito direções, colisão, câmera, interação, raposa, animações, corrida/esquiva, remapeamento, validação |
| D03 Vale de Referência | Pipeline pixel art, tiles, profundidade, vegetação, água, arquitetura, luz, partículas, áudio, fauna, configurações, teste 60 s e vitalidade |
| D04 Tempo | Relógio, calendário, dia/noite, clima, transições, estações, intervalos, persistência, ferramentas, ciclos |
| D05 Agricultura/inventário | Itens, inventário, armazenamento, ferramentas, solo, plantio, rega, crescimento, colheita, qualidade, crafting, comércio, persistência, validação |
| D06 Combate | Estados, hit/hurtboxes, espada, combos, vida/vigor, esquiva/bloqueio, dano, inimigos, equipamentos, uma habilidade ressonante, feedback, derrota, treino, teste cinco minutos |
| D07 Sociedade | Definições, navegação, rotinas, objetos, diálogos, relações, NPC–NPC, memórias, clima, Tobias, Borin/Elara/Aldren, persistência, autonomia |
| D08 Fios | Definições, ciclo, desbloqueio, objetivos, recompensas seguras, diário, quadro, pedidos, cadeias, ramificações, eventos únicos, proteção contra perda, referências, persistência, Teste do Amanhã |
| D09 Legado | Estado regional, projetos, contribuições, transformação persistente, moinho, rotinas, economia, memória, crônicas, missões, consistência, validação |
| D10 Progressão | XP/atributos, talentos, constelação, maestria, profissões, modificadores, roupas, personalização, criança/adulto, transição, memórias, equipamento, experimentação, três caminhos |
| D11 Integração | Sistemas conectados e loop jogável completo |
| D12 Vertical Slice | Ecos de um Novo Começo; experiência representativa |
| D13 Polimento | Testes externos, qualidade, acessibilidade, performance, preparação para Alpha |

### 17.1 Vertical Slice — Ecos de um Novo Começo

Escopo candidato, revisável: Vale parcial, uma espécie, duas idades, oito NPCs, três famílias de armas, seis habilidades, seis cultivos, cinco profissões, 20 receitas, 12 roupas, dez equipamentos, seis variantes inimigas, uma masmorra, um chefe, um festival, três eventos únicos, quatro estações visuais e um projeto comunitário. Não expandir antes de validar o núcleo. Capítulos: As primeiras raízes (chegada criança/Tobias/árvore); O passar dos anos (adulto); A promessa esquecida (pistas de Tobias); A Estação Esquecida (masmorra e Guardião Adormecido); O primeiro eco (voz humana). Versão interna candidata 0.1.0 Primeiro Eco após fundação/protagonista. Estimativa anterior de 800–1820 horas antes de contingência era exploratória, não compromisso de prazo; arte e retrabalho podem elevar muito o custo.

## 18. Roadmap artístico DIR — estado em 04/12/2026

Aprovação visual significa aceitação do protótipo, não sprite final ou validação no Godot. A produção atual está pausada por limite de geração de imagens. Não ampliar escopo durante a pausa.

| Código | Família | Estado |
|---|---|---|
| DIR-001 | Model sheet V02 | Aprovado, referência obrigatória |
| DIR-002 | Idle | 8/8 direções prototipadas |
| DIR-003 | Caminhada | 8/8 direções prototipadas |
| DIR-004 | Corrida | 8/8 direções prototipadas |
| DIR-005 | Esquiva | 8/8, Norte aceito provisoriamente com correções |
| DIR-006 | Ataque leve de espada | 8/8 aprovadas visualmente |
| DIR-007 | Ataque pesado de espada | 4/8 aprovadas visualmente (50%) |

### 18.1 Matriz direcional das famílias de combate

| Sufixo | Direção | DIR-005 (16 quadros previstos) | DIR-006 (16 quadros previstos) | DIR-007 (20 quadros previstos) |
|---|---|---|---|---|
| .01 | Sul ↓ | Prototipada | V02 aprovada visualmente | Aprovada |
| .02 | Norte ↑ | Aceita provisoriamente; revisão de cauda, acessórios e mangas/luvas | Aprovada | Aprovada após ajustes de orientação e mãos |
| .03 | Leste → | Aprovada | V02 aprovada | Aprovada |
| .04 | Oeste ← | Aprovada | Aprovada | Aprovada |
| .05 | Sudeste ↘ | V02 aprovada; focinho/nariz restaurados | Aprovada | **Próxima produção** |
| .06 | Sudoeste ↙ | Aprovada | Aprovada | Pendente |
| .07 | Nordeste ↗ | V03 aprovada; recuperação traseira corrigida | V02 aceita visualmente | Pendente |
| .08 | Noroeste ↖ | Aprovada | V02 aprovada; arco de corte refinado | Pendente |

DIR-005: cambalhota única contínua, preparação, impulso, recolhimento, rotação, aterrissagem e recuperação; sem girar artificialmente o sprite. DIR-006: corte descendente único, espada sempre na mão direita, dimensões constantes, antecipação, rotação, transferência de peso, impacto e recuperação. DIR-007: mesma espada, duas mãos sem escudo, antecipação prolongada e maior transferência de peso. Sequência proposta: 01–04 preparação, 05–09 antecipação, 10–12 aceleração, 13–14 impacto, 15–16 continuação, 17–20 recuperação. Total previsto 160 quadros, 80 correspondentes às quatro direções aceitas; não é contagem verificada de quadros únicos nos GIFs.

### 18.2 Fila futura — numeração preliminar

| DIR | Animação | Condição |
|---|---|---|
| 008 | Bloqueio com escudo | Escudo equipado |
| 009.01 | Parry com espada | Arma compatível |
| 009.02 | Parry com escudo | Escudo compatível |
| 010 | Contra-ataque | Espada equipada e abertura |
| 011 | Combos de espada | Espada equipada |
| 012 | Ataque carregado | Arma compatível |
| 013 | Receber dano | Universal |
| 014 | Atordoamento | Universal |
| 015 | Derrota/desmaio | Universal |
| 016 | Conjuração | Habilidade compatível |
| 017 | Empunhar/guardar armas | Equipamento |
| 018 | Preparar terra com enxada | Ferramenta |
| 019 | Plantar sementes | Semente/solo |
| 020 | Regar | Ferramenta |
| 021 | Colher | Cultivo |
| 022 | Cortar madeira | Ferramenta |
| 023 | Mineração | Picareta |
| 024 | Pescar | Equipamento |
| 025 | Coletar recursos | Contextual |
| 026 | Carregar objetos | Contextual |
| 027 | Construção e reparos | Contextual |
| 028 | Forjar | Estação/ferramenta |
| 029 | Cozinhar | Estação |
| 030 | Preparar poções | Estação |
| 031 | Sentar | Contextual |
| 032 | Deitar/dormir | Contextual |
| 033 | Acordar/espreguiçar | Contextual |
| 034 | Comer | Item |
| 035 | Beber | Item |
| 036 | Ler | Livro |
| 037 | Conversar | Social |
| 038 | Acenar | Social |
| 039 | Comemorar | Expressão |
| 040 | Rir | Expressão |
| 041 | Tristeza | Expressão |
| 042 | Surpresa | Expressão |
| 043 | Raiva | Expressão |
| 044 | Cansaço | Expressão |
| 045 | Abraçar | Social |
| 046 | Portas, baús e objetos | Interação |

Idle ocasional (ajeitar mochila, coçar orelha, bocejar, observar borboleta) é ideia futura. Oito direções para ações direcionais; ações contextuais podem exigir menos. Refinar e padronizar spritesheets (resolução, alpha, escala, pés, pivôs, duração), testar no Animation Lab e integrar gradualmente; não esperar todos os DIR para validar. Depois: personagem jogável, Vale de Referência, NPCs/criaturas, sistemas integrados e slice. Famílias de armas adicionais e outros protagonistas após validação do padrão.

### 18.3 Próxima ação — especificação de retomada

**DIR-007.05 — Ataque pesado com espada Sudeste.** GIF experimental de 20 quadros genuínos da raposa realizando um poderoso corte descendente diagonalmente para BAIXO e para a DIREITA, em três quartos FRONTAL. Utilizar ataques pesados aprovados como referências biomecânicas. Espada medieval inicial com duas mãos, sem escudo, comprimento e formato constantes. Preparação, flexão dos joelhos, antecipação prolongada, elevação acima da cabeça, rotação articulada de ombros/quadril, transferência intensa de peso, aceleração, impacto, continuação do corte e recuperação natural. Preservar DIR-001 V02: focinho branco saliente, nariz preto triangular, olhos castanhos, expressão marretinha, corpo robusto, camisa branca, tiras cruzadas, broche circular, luvas marrons, capa cinza com bordas douradas, mochila, calça cinza, botas, bolsinha esquerda anatômica e uma única cauda. Empunhadura coerente, trajetória contínua, perspectiva fixa, pixel art original, fundo transparente, sem efeitos mágicos. Aguardar disponibilidade de geração; não avançar outras categorias sem aprovação.

## 19. Qualidade, validação e riscos

Definition of Done: requisitos atendidos, arquitetura respeitada, build e testes, persistência e regressões, avaliação jogável/artística, performance e acessibilidade, documentação, licenças, revisão e versão. Testes unitários de domínio, casos de uso, integração, validação de conteúdo/assets e testes jogáveis. Nenhum dos portões da nova fundação é declarado executado neste GDD.

| Teste | Objetivo |
|---|---|
| Fundação | Build, dependências, save, recuperação e execução |
| Ambiente Vivo — 60 segundos | Vegetação, água, idle, NPCs, variação, luz, fauna, som, autonomia e performance |
| Vitalidade Genuína | Sem deslizamento; poses naturais; peso/anatomia/direção; ferramentas sincronizadas; vegetação independente; água com corrente/profundidade; fauna com comportamento; NPC trabalha; efeitos coerentes; transições fluidas; ambiente interessante sem jogador; performance estável |
| Quatro Estações | Ciclos e mudanças ambientais/sistêmicas persistentes |
| Cinco Minutos | Combate legível, responsivo e divertido |
| Amanhã | Missões, eventos e consequências persistentes |
| Três Caminhos | Builds e estilos de vida distintos viáveis |
| Curiosidade | Exploração motiva descobertas |
| Uma Vida em Miniatura | Experiência integrada e avaliação externa |

Riscos principais: volume de arte por espécie/idade/direção/equipamento; consistência de anatomia e armas em gerações; modularidade de roupa; resolução final; simulação excessiva; balanceamento; corrupção de saves; escopo crescente; licenças e marca; continuidade de documentação. Mitigação: pequenos lotes, aprovação humana, testes cedo, assets autorais/licenciados, catálogo com IDs, backups, escopo do slice revisável, preservação do código histórico e decisões registradas. Não confundir GIF experimental com sprite pronto para produção.

## 20. Governança documental (P20)

Biblioteca planejada: 00 GDD Master; 01 Volume I P01–10; 02 Volume II P11–17; 03 Volume III P18–20; 04 Bíblia Artística; 05 Enciclopédia Aetheryn; 06 Catálogo de Sistemas; 07 Catálogo Narrativo; 08 Manual de Engenharia; 09 Roadmap de Implementação; 10 Plano Vertical Slice; 11 Registro de Decisões/Riscos; 12 Catálogo de Referências/Licenças; 13 Manual de Qualidade. Markdown versionado, edições Word/PDF quando necessárias. Este arquivo consolida a visão, não substitui todos os catálogos especializados.

Princípios: excelência antes de quantidade; funcionalidade com propósito; sistemas integrados; mudanças estruturais aprovadas; cenários com personalidade; NPCs importantes com história; etapas técnicas testadas; liberdade do jogador; autonomia do mundo; identidade original.

### Fontes e lacunas

- Bíblia de Desenvolvimento Volume I, `Kuhikugu_Biblia_de_Desenvolvimento_Vol_I.docx`, edição 0.1: fonte histórica P01–P10, com estados antigos superados pelas aprovações posteriores.
- Conversa de desenvolvimento Project Rebirth: registros de P01–P20, D00–D13, adendo de vitalidade, Fios do Destino, cinco protagonistas, equipamentos e DIR até 007.04. Parte dos registros anteriores está disponível somente em resumo; não é transcrição integral.
- `Project_Rebirth_Backup_Sprites.zip`: arquivo artístico anterior com 75 imagens/animações catalogadas e variantes; associação de algumas versões a aprovações ainda precisa de revisão. Este GDD não incorpora nem modifica esses assets.
- Pendências de recuperação: especificações integrais P11–P17, lista nominal das 18 profissões, seis atributos, sete caminhos, sete chefes, categorias de masmorra e fenômenos; detalhes exatos dos primeiros DIR, critérios de balanceamento e mapeamento de arquivos aprovados. Não foram inventados para preencher lacunas.
- Pendências de decisão: marca, cronologia humana/Vael, quinto protagonista e especializações, escopo definitivo, arquitetura detalhada, versões técnicas, resolução e pipeline final, testes, licenças e consolidação no GitHub.

**Ponto de parada preservado: DIR-007.05.**
