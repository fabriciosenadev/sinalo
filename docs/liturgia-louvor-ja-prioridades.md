# Lista de execução — Liturgia e Louvor JA Flute

**Prioridade:** primeira frente do [roadmap](roadmap.md).

**Revisado em:** 24/11/2026.

**Execução coordenada:** [plano integrado dos pontos 1–5](../../Sinalo-specs/plano-integrado-liturgia-flute.md).
Reúne as 33 tarefas em C0–C6. Implementação local candidata em 22/11/2026,
sem publicação/commit. Ver [evidências e cenários de aceite](validacao-liturgia-integrada.md).
Instalação/igreja permanecem pendentes. O ponto 2 foi corrigido: “vídeo” era a
abertura de música/projeção pelo Flute, não um recurso MP4 separado.

| Ordem | Entrega | Situação | Versão publicada desta entrega |
| --- | --- | --- | --- |
| 1 — Crítica | Oficializar a integração e a Liturgia | Candidata local com workspace Release/migração; aceite instalado pendente | — |
| 2 — Alta | Simplificar a reprodução pelo Louvor JA Flute | Candidata com busca/abertura musical; atalho por resultado e proteção contra clique repetido; aceite manual pendente | — |
| 3 — Alta | Facilitar a reprodução de vídeos adicionados por link | Candidata com atalhos e lookup por ID; aceite manual pendente | — |
| 4 — Alta | Editar a Liturgia e adicionar novos itens | Candidata com inclusão/edição/ordenação/remoção; aceite manual pendente | — |
| 5 — Alta | Acionar mídias e ferramentas direto da Liturgia | Candidata com sessões compartilhadas e ação manual; áudio/projetor reais pendentes | — |

## 1. Oficializar a integração e a Liturgia

- **Planejamento:** [spec de oficialização](../../Sinalo-specs/liturgia-oficial-integracao-flute.md),
  tasks L1.1–L1.7, carga grande. Candidata implementada; aceite instalado pendente.
- **Falta:** manter a integração identificada como Louvor JA Flute e opcional;
  promover a Liturgia para uma tela própria no app instalado. Preservar o roteiro
  e os vínculos do [experimento local](experimento-liturgia-local.md), sem alterar
  o `.ja` de origem. A tela precisa abrir e funcionar com mídias locais mesmo
  sem Flute instalado, aberto ou conectado.
- **Validar:** em instalação real, importar um `.ja`, fechar e reabrir o Sinalo,
  conferir ordem e vínculos, reproduzir um MP4 local offline e acionar uma música
  com o Flute disponível. Confirmar que reabrir não inicia nenhuma mídia.

## 2. Simplificar a reprodução pelo Louvor JA Flute

- **Planejamento:** [spec de operação simplificada](../../Sinalo-specs/louvor-ja-reproducao-usabilidade.md),
  tasks F2.1–F2.6 e incremento S2.1–S2.5 de 24/11/2026. Carga média/grande.
  Abertura musical já suportada; sem alteração necessária no Flute.
- **Candidata:** busca e botão explícito no resultado, usando o modo escolhido;
  controle ativo separado da seleção e confirmação de substituição.
- **Validar:** selecionar, iniciar e encerrar uma música sem navegar entre telas;
  confirmar o feedback ao perder a conexão, os três modos e o bloqueio de
  cliques repetidos. Não considerar o aceite instalado concluído por testes isolados.

## 3. Facilitar a reprodução de vídeos adicionados por link

- **Planejamento:** [spec de acesso direto ao vídeo](../../Sinalo-specs/video-link-acesso-reproducao.md),
  tasks V3.1–V3.6, carga média. Candidata local; aceite instalado pendente.
- **Falta:** oferecer **Reproduzir agora** e **Ver na biblioteca** junto ao download
  concluído, levando ao vídeo certo. Habilitar a reprodução somente quando o
  arquivo local estiver completo e validado. Não alterar a fila ou iniciar
  reprodução automaticamente.
- **Validar:** acompanhar um download da fila até a conclusão, acessar o vídeo
  na categoria escolhida e reproduzi-lo sem rede. Quando falhar, for cancelado
  ou o arquivo estiver indisponível, não tratá-lo como pronto para reproduzir.

## 4. Editar a Liturgia e adicionar novos itens

- **Planejamento:** [spec do editor da Liturgia](../../Sinalo-specs/liturgia-edicao-itens.md),
  tasks E4.1–E4.7, carga grande. Planejado em 22/11/2026; depende do item 1,
  candidata local aguardando aceite manual.
- **Falta:** adicionar, remover e reordenar vídeos da Biblioteca, músicas do
  Flute, anotações e separadores. Persistir a edição no roteiro do Sinalo e
  permitir editar itens já conhecidos sem o Flute aberto.
- **Validar:** alterar a sequência, incluir os tipos previstos e conferir o
  resultado após reabrir. Remover um item não pode apagar a mídia nem modificar
  o arquivo importado.

## 5. Acionar mídias e ferramentas direto da Liturgia

- **Planejamento:** [spec de operação pelo roteiro](../../Sinalo-specs/liturgia-operacao-recursos.md),
  tasks O5.1–O5.7, carga grande. Depende dos itens 1 e 4; planejado em
  22/11/2026, candidata local. Avanço manual não dispara recursos; aceite físico pendente.
- **Falta:** oferecer ações por item para reproduzir, encerrar e abrir ferramentas
  como cronômetros e sorteio. Indicar item atual e próximo. Reutilizar os comandos
  existentes, com avanço manual nesta etapa e indicação clara do que não pode
  ser acionado.
- **Validar:** operar um roteiro misto sem sair da Liturgia, alternando vídeo,
  música e ferramenta sem iniciar a próxima ação automaticamente. Testar na tela
  de apresentação e confirmar que o operador não perde o controle da mídia ativa.

## Ordem e acompanhamento

- Os itens 2 e 3 podem avançar em paralelo. O item 5 depende do roteiro editável
  e dos comandos de reprodução; não exige fila de reprodução automática.
- Esta frente não inclui catálogo nativo, controle de versões diferentes do
  Flute, nem suporte ao `.llja`. Ao retomar **Roteiro de evento em blocos**, revisar
  o que já foi entregue aqui antes de planejar estruturas ou fluxos duplicados.
- Ao fechar cada entrega, registrar o que foi implementado, como foi validado e
  em qual versão foi publicado. Distinguir validação em Debug de aceite no app
  instalado. Verificar o guia público, o changelog e as specs relacionadas ao
  final de cada ciclo.
