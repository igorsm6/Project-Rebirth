# DIR-002 — Idle Nordeste V01 — candidato aprovado visualmente

Aprovação do diretor criativo: 05/12/2026. Validação no Animation Lab pendente.

Pacote isolado para o Claude integrar. Não substitui os demais sprites. O catálogo fox.json é uma cópia da versão consultada no GitHub com apenas parado.NE alterado; antes de aplicar, mesclar essa entrada com a versão atual e não sobrescrever alterações paralelas. Incluir o GIF original no backup e mapear NE na família parado do script processar_sprites.py. Copiar as três folhas para os diretórios correspondentes do repositório conforme README. Não marcar validação jogável concluída antes do teste.

8 quadros, 150 ms cada, loop de 1200 ms. Canvas por quadro mestre 192x280, jogo 48x70, HD 96x140. Altura de referência 256/64/128 px. Pivôs iguais ao catálogo existente. Sem recorte da silhueta; zero pixels soltos removidos pelo algoritmo do projeto. Alinhamento único por animação, preservando o movimento original. A posição horizontal estimada dos pés varia 19 px na origem (~2,7 px na escala de jogo); vertical 1 px (~0,14 px). Testar se há oscilação perceptível, continuidade do loop e consistência com Norte/Leste. A etiqueta aprovado do catálogo significa aprovação visual, não aprovação definitiva.

Executar testes do domínio, importar recursos, testar NE no Lab, comparar HD e 64 px e verificar transições Idle N/NE/L e caminhada NE → Idle NE. Preservar o original para futuras revisões.
