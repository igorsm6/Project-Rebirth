# Project Rebirth

RPG de fantasia em pixel art com animais antropomórficos: simulação de vida + Action RPG (ver `docs/GDD_Master.md`).
Godot .NET + C#, PC primeiro. Codinome técnico; a marca final ainda não foi definida.

> EXCELÊNCIA ANTES DE QUANTIDADE.

## Estado atual — D01 mínimo + D02 (Animation Lab)

O **Animation Lab** valida as animações da raposa dentro do motor:

- **Jogar:** andar, correr, esquivar e atacar em 8 direções, com velocidades ajustáveis para os pés não deslizarem.
- **Inspecionar:** qualquer animação e direção, com pausa, quadro a quadro, 0,25×/0,5×/1×, grade de 16/32 px, ponto dos pés, contorno do quadro e comparação 64 px × HD.
- **Matriz das 48 animações**, colorida por situação (aprovado, variante, espelho provisório, faltando). Quando uma direção falta, o Lab mostra a vizinha mais próxima e avisa na tela.

### Controles

| Ação | Teclado | Controle |
|---|---|---|
| Andar | WASD / setas | analógico esquerdo / direcional |
| Correr | Shift | RB ou B |
| Esquiva | Espaço | A |
| Ataque leve / pesado | J / K | X / Y |
| Trocar modo | Tab | Back |
| Pausa · quadro anterior/próximo | P · , . | — |
| Grade · comparação HD | G · H | — |

## Estrutura (segue a seção 16 do GDD)

```
ProjectRebirth.sln
src/Rebirth.Domain/          regras puras, sem Godot (direções, catálogo de animações, locomoção)
tests/Rebirth.Domain.Tests/  testes xUnit do domínio
game/                        projeto Godot (Rebirth.Game): cenas, desenho, entrada
  content/animations/        catálogo de animações (JSON gerado pela padronização)
  assets/characters/fox/     folhas 64 px (jogo) e 128 px (HD)
art-source/                  folhas mestre (256 px) e relatório da padronização
tools/sprites/               script que padroniza os GIFs (limpeza, escala, pés, folhas, JSON)
docs/                        GDD e material de arte (comparativo de estilo, prompts de regeneração)
.github/workflows/ci.yml     testes + Lab rodando com prints + .exe para Windows
```

## Como rodar

- **Sem instalar nada:** baixe o .exe em **Actions → execução mais recente → Artifacts**.
- **No editor:** instale o .NET SDK 8 e a Godot 4.4+ ".NET". Abra `game/project.godot`, clique em **Build** e depois em ▶.
- **Testes do domínio:** `dotnet test ProjectRebirth.sln`.

## Adicionar uma animação nova (fluxo do DIR-R01)

1. Gere o GIF com o ChatGPT usando `docs/arte/PROMPTS_REGENERACAO.md` e aprove pelo checklist.
2. Coloque o GIF na pasta do backup com o nome da direção e rode a padronização:
   `python3 tools/sprites/processar_sprites.py saida/ caminho/do/backup/`
3. Direções que chegam já padronizadas (ex.: DIR-002 Idle Nordeste V01) entram no bloco `INTEGRADAS` do script: as folhas ficam em `art-source/characters/fox/integradas/` e são copiadas como estão.
4. Copie `saida/jogo_64`, `saida/hd_128` e `saida/sprites.json` (renomeado para `fox.json`) para `game/`. Os testes e o Lab mostram na hora se ficou tudo certo.

## Código anterior

O repositório `igorsm6/capsula-monstrinhos` fica preservado como histórico, como pede o GDD (seção 16.1).
