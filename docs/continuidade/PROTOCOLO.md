# Protocolo permanente de preservação — PR-CONT-001
Aprovado pelo diretor criativo em 05/12/2026.

## Fonte oficial e responsabilidades
Igor: visão, aprovações, teste visual/jogável. ChatGPT: design, documentação, arte candidata, análise técnica e checkpoints. Claude: integração e engenharia, CI e correções; ambos podem trabalhar no repo após consultar o estado atual. A comunicação se dá por documentos, commits e mensagens encaminhadas por Igor; não há canal direto garantido entre assistentes.

## Registro de cada etapa
- ID, versão, data, fase e responsável; objetivo e escopo.
- Requisitos e contexto, decisões aprovadas, rejeitadas e alternativas (não confundir sugestões com decisões).
- Referências com caminho, origem e licença/permita publicação; anexar imagens próprias autorizadas, preservar originais e variantes.
- Prompt completo quando aplicável, arquivos produzidos, hash/commit, dimensões, quadros, timings, pivôs e formato.
- Checklist de qualidade, testes executados e evidências, falhas conhecidas, aprovação visual separada da jogável.
- Próximas tarefas em ordem, bloqueios e dependências.
- Atualizar GDD/roadmap/changelog quando mudar seu conteúdo; atualizar STATUS e DECISOES sempre que ocorrer decisão.
- Commits pequenos e descritivos; conferir estado antes de editar e depois de publicar; evitar force push, apagar histórico ou sobrescrever alterações de outro colaborador. Usar PR para mudanças de risco e seguir CI. 
- Ao fim de sessões importantes registrar um checkpoint legível sem qualquer conversa anterior. Preferir novo chat antes de longas acumulações; não há indicador confiável do limite exato.
- Git público não é backup privado: guardar documentos de conversa, originais volumosos e materiais com dados pessoais separadamente; não publicar sem autorização específica. Backups locais independentes são recomendados. Artefatos de Actions expiram; preservar releases/arquivos necessários quando autorizados.
- Se uma fonte estiver ausente, marcar não recuperado; jamais completar lacunas por invenção.

## Modelo de ficha
ID/versão | data | status (proposta, aprovada conceitualmente, produzida, aprovada visualmente, integrada, testada automaticamente, aprovada jogavelmente) | objetivo | fontes/referências | decisões | arquivos | testes | limitações | dependências | próxima ação.

## QA de transparência — reforço 05/12/2026
Antes de publicar cada candidata padronizada, contar pixels quase pretos opacos por quadro (RGB máximo <10, alfa≥128), investigar discrepâncias, inspecionar original e três escalas em fundos contrastantes claros e coloridos; conectividade sozinha não detecta fundo opaco conectado. Verificar componentes após cada redução, margens e preservação dos quadros não alterados; registrar métricas, evidências e qualquer limpeza. Contagens são sinal de investigação, não limiar universal de aprovação.

## QA de consistência artística — Adendo 005 (05/12/2026)
Consultar comparativo automático e alertas da família antes da aprovação: diferença de área média >15% ou altura do primeiro quadro >8% frente à mediana das outras direções sinaliza investigação; não é rejeição automática. Aceitar pequenas diferenças naturais, rejeitar divergência de identidade, anatomia, escala ou traço relevantes. Preservar versões ativas até substituição aprovada, validada tecnicamente e integrada.


## Reparação de integridade — Leste V02 e Nordeste V01 (06/12/2026)
Os 12 PNGs truncados identificados por Claude foram recuperados a partir dos arquivos locais originais, sem regeneração ou alteração de pixels. Todos abriram e passaram verify/load do Pillow; o envio em segmentos de leitura de 180.000 bytes recompostos em base64 integral produziu blobs com SHA Git idêntico ao local. A verificação da existência do commit, isoladamente, não detectava truncamento. A partir de agora conferir tamanho, SHA local/remoto e decodificação antes de declarar publicação íntegra; preservar a checagem de imagens no CI de Claude. Nenhum ativo do jogo alterado; integração ainda pendente. Manifesto com bytes e SHA em docs/qualidade/QA-INTEGRIDADE-001.json. Sudeste V01 continua aprovada e aguardando integração.
