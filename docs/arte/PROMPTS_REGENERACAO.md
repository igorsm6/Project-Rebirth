# Project Rebirth — Regeneração das animações fora do estilo e das direções que faltam

Este material **não redesenha nada**: ele orienta a próxima rodada de geração para que tudo fique no estilo da **DIR-001 V02** e já saia no padrão técnico que o jogo precisa.

## O problema (ver `comparativo_estilo.png`)

Parado e parte da caminhada e corrida seguem a DIR-001 V02: focinho branco saliente, nariz preto triangular, orelhas pontudas com interior claro e rosto de raposa.

**Esquiva (DIR-005), ataque leve (DIR-006) e ataque pesado (DIR-007)** saíram em outro estilo, mais chibi: topete grande caindo na testa, rosto achatado quase sem focinho, olhos maiores e traço mais grosso. No jogo, a raposa trocaria de rosto toda vez que esquivasse ou atacasse.

O **movimento** dessas animações (poses, tempo e trajetória da espada) está bom e pode ser reaproveitado como **referência de movimento**. O que precisa mudar é o **desenho do personagem**.

## Como usar com o ChatGPT (ou outra IA de imagem)

Em cada pedido, anexe estes **três arquivos**, nesta ordem:

1. `DIR-001/Model_sheet_V02_candidato_70.png` — **referência de personagem** (obrigatória).
2. O quadro 1 da animação **parado** na mesma direção, em `mestre/parado/` — referência de rosto e proporção naquela direção.
3. O GIF atual da animação, em `previa_gif/<família>/` — **somente referência de movimento**.

Depois cole o **bloco de regras** e, em seguida, o **pedido específico**. Gere **uma direção por vez** e aprove antes de seguir (excelência antes de quantidade).

### Bloco de regras (colar sempre)

```
REGRAS FIXAS — PROJECT REBIRTH
- Personagem: a raposa da DIR-001 V02 (1ª imagem anexada). Ela é a referência OBRIGATÓRIA de rosto, proporção e roupa.
- Rosto: focinho branco SALIENTE e alongado, nariz preto triangular, olhos castanhos detalhados, expressão marretinha, orelhas pontudas com interior claro. SEM topete grande caindo na testa. SEM rosto achatado. NÃO é estilo chibi.
- Corpo robusto, mesma proporção cabeça/corpo da DIR-001 V02 (a cabeça NÃO pode ficar maior).
- Roupa: camisa branca, tiras cruzadas, broche circular dourado, luvas marrons, capa cinza com bordas douradas, mochila com equipamento enrolado, bolsinha no lado esquerdo do corpo dela, calça cinza, botas marrons, UMA única cauda laranja com ponta branca.
- Espada medieval inicial: sempre a mesma, com comprimento e formato constantes, na mão DIREITA dela (exceto no ataque pesado, que usa as duas mãos).
- A 3ª imagem anexada serve APENAS como referência de movimento e tempo. NÃO copie o desenho do personagem dela.
- Pixel art original, traço de contorno escuro fino como na DIR-001 V02, mesma paleta.
- Fundo 100% transparente, sem pixels soltos, sem sombra no chão, sem efeitos mágicos, sem texto.
- Câmera fixa em três quartos (top-down 3/4), o personagem não pode girar a câmera nem mudar de tamanho durante a animação.
- Os pés tocam o chão na mesma altura no primeiro e no último quadro.
- Entregar como GIF animado com o número de quadros pedido, todos do mesmo tamanho, em loop.
```

## Ordem sugerida (do que mais aparece no jogo para o que menos aparece)

### 1. Direções ausentes ou espelhadas provisoriamente

| # | Animação | Direção | Quadros | Observação |
|---|---|---|---|---|
| 1 | Parado (DIR-002) | Nordeste ↗ | 8 | Costas em 3/4, olhando para cima e para a direita. Use parado Norte + Leste como referência. |
| 2 | Parado (DIR-002) | Noroeste ↖ | 8 | Vista traseira esquerda genuína, sem espelhar; bolsinha no lado esquerdo anatômico. |
| 3 | Corrida (DIR-004) | Norte ↑ | 12 | De costas, correndo para cima. Use corrida Nordeste/Noroeste como referência de movimento. |
| 3b | Corrida (DIR-004) | Sudeste ↘ | 12 | Hoje é o Sudoeste espelhado (bolsinha do lado errado). Use corrida Sudoeste + parado Sudeste como referência. |
| 3c | Caminhada (DIR-003) | Noroeste ↖ | 8 | Novo desenho genuíno; a direção atual é espelho de NE. Usar Model Sheet V02, Idle NO e caminhada NE apenas como referência de movimento. Produzir após corrida SE. |
| 4 | Esquiva (DIR-005) | Sul ↓ | 16 | Cambalhota contínua vindo na direção da câmera, no estilo da DIR-001 V02. |
| 5 | Ataque pesado (DIR-007) | Sudeste ↘ | 20 | É a DIR-007.05 que estava na fila. Especificação completa no GDD, seção 18.3. |
| 6 | Ataque pesado (DIR-007) | Sudoeste ↙ | 20 | DIR-007.06. |

Pedido específico (exemplo para o item 1; troque animação, direção e quadros):

```
Gere a animação PARADO (idle, respiração suave, 8 quadros) da raposa da DIR-001 V02 na direção NORDESTE:
de costas em três quartos, olhando para cima e para a DIREITA da tela.
Use a 2ª imagem (parado Norte) e a 3ª (parado Leste) como referência de como ela fica de costas e de lado.
Movimento sutil: peito sobe e desce, orelhas e cauda balançam levemente, capa acompanha. Siga as REGRAS FIXAS.
```

### 2. Animações no estilo errado (precisam ser refeitas)

Para cada direção abaixo, o GIF atual entra **só como referência de movimento**:

| Família | Direções a refazer | Quadros |
|---|---|---|
| Caminhada (DIR-003) | L, O (Adendo 002; após NO) | 8 |
| Esquiva (DIR-005) | SE, L, NE, N, NO, O, SO (7; o Sul está na tabela 1) | 16 |
| Ataque leve (DIR-006) | S, SE, L, NE, N, NO, O, SO (8) | 16 |
| Ataque pesado (DIR-007) | S, N, L, O (refazer) + NE, NO (hoje só existem fora do estilo); SE e SO estão na tabela 1 | 20 |

Pedido específico (exemplo):

```
REFAÇA a animação ATAQUE LEVE com espada na direção LESTE (16 quadros).
O MOVIMENTO deve ser o mesmo da 3ª imagem (corte descendente único: antecipação, golpe, impacto e recuperação, espada na mão direita),
mas o PERSONAGEM deve ser desenhado exatamente como a DIR-001 V02 (1ª imagem) e como o parado Leste (2ª imagem):
focinho branco saliente, rosto de raposa, sem topete grande, mesma proporção de cabeça. Siga as REGRAS FIXAS.
```

## Depois de gerar

Publique os GIFs candidatos no GitHub, registre aprovação visual de Igor e encaminhe ao Claude. Ele roda o mesmo processo deste pacote (limpeza, escala, pés alinhados e folhas para a Godot) e atualiza o `sprites.json`. As versões espelhadas provisórias e as variantes são substituídas automaticamente.

## Conta rápida (sem repetir)

| Família | Gerações | Motivo |
|---|---|---|
| Parado | 2 | NE e NO não existem |
| Caminhada | 3 | NO é espelho provisório de NE; L e O apresentam mudança de identidade no teste jogável |
| Corrida | 2 | N não existe + SE hoje é espelho provisório do SO |
| Esquiva | 8 | 7 fora do estilo + S que não existe |
| Ataque leve | 8 | todas fora do estilo |
| Ataque pesado | 8 | 4 fora do estilo + 4 diagonais que não existem no estilo certo |
| **Total** | **31** | para fechar as 6 famílias nas 8 direções, todas no estilo da DIR-001 V02 e sem nenhum espelho |

Adendo DIR-R01-001 (05/12/2026): Igor aprovou acrescentar caminhada NO. A variante 40 não era caminhada; o espelho atual é provisório. A contagem anterior de 28 fica preservada no histórico Git. A fila do Adendo 001 tinha 29 direções únicas; não conta revisões V02 como novas direções.

Adendo 002 aprovado por Igor em 05/12/2026: regenerar caminhada Leste e Oeste separadamente, 8 quadros cada; preservar Sul. Model Sheet V02 e idle da direção como referências de identidade; GIF anterior somente movimento. Conferir focinho branco saliente, expressão, proporções, contorno, acessórios anatômicos, escala, pés, loop e transições idle/caminhada/corrida; comparar L/O em 64/128px. Não espelhar. Total vigente 31; revisões não aumentam número de direções. QA-LAB-002 permanece aberto até validação humana.
