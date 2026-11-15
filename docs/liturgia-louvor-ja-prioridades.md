# Lista de execução — Liturgia e Louvor JA Flute

**Prioridade:** primeira frente do [roadmap](roadmap.md).

**Revisado em:** 15/11/2026.

| Ordem | Entrega | Situação | Versão publicada desta entrega |
| --- | --- | --- | --- |
| 1 — Crítica | Oficializar a integração e a Liturgia | Parcial: integração opcional publicada na 1.6.0; Liturgia só em Debug | — |
| 2 — Alta | Simplificar a reprodução pelo Louvor JA Flute | Parcial: controle de músicas disponível; operação e suporte a vídeo pendentes | — |
| 3 — Alta | Facilitar a reprodução de vídeos adicionados por link | Parcial: fila, download e reprodução pela Biblioteca disponíveis; faltam atalhos ao concluir | — |
| 4 — Alta | Editar a Liturgia e adicionar novos itens | Pendente: o experimento importa e vincula mídias; não oferece edição livre da sequência | — |
| 5 — Alta | Acionar mídias e ferramentas direto da Liturgia | Parcial: o experimento já aciona vídeo local e música no Flute; faltam ferramentas e fluxo de operação | — |

## 1. Oficializar a integração e a Liturgia

- **Falta:** manter a integração identificada como Louvor JA Flute e opcional;
  promover a Liturgia para uma tela própria no app instalado. Preservar o roteiro
  e os vínculos do [experimento local](experimento-liturgia-local.md), sem alterar
  o `.ja` de origem. A tela precisa abrir e funcionar com mídias locais mesmo
  sem Flute instalado, aberto ou conectado.
- **Validar:** em instalação real, importar um `.ja`, fechar e reabrir o Sinalo,
  conferir ordem e vínculos, reproduzir um MP4 local offline e acionar uma música
  com o Flute disponível. Confirmar que reabrir não inicia nenhuma mídia.

## 2. Simplificar a reprodução pelo Louvor JA Flute

- **Falta:** tornar **Reproduzir**, o estado atual e **Encerrar** fáceis de encontrar.
  Separar o fluxo de músicas, já suportado, do fluxo de vídeos do Flute: verificar
  quais ações o servidor local realmente oferece antes de definir essa parte da
  entrega. Se não houver suporte, registrar a limitação e a decisão de escopo;
  não apresentar o vídeo local do Sinalo como se fosse controlado pelo Flute.
- **Validar:** selecionar, iniciar e encerrar uma música sem navegar entre telas;
  confirmar o feedback ao perder a conexão. Para vídeo, testar somente as ações
  que a versão instalada do Flute confirmar como suportadas.

## 3. Facilitar a reprodução de vídeos adicionados por link

- **Falta:** oferecer **Reproduzir agora** e **Ver na biblioteca** junto ao download
  concluído, levando ao vídeo certo. Habilitar a reprodução somente quando o
  arquivo local estiver completo e validado. Não alterar a fila ou iniciar
  reprodução automaticamente.
- **Validar:** acompanhar um download da fila até a conclusão, acessar o vídeo
  na categoria escolhida e reproduzi-lo sem rede. Quando falhar, for cancelado
  ou o arquivo estiver indisponível, não tratá-lo como pronto para reproduzir.

## 4. Editar a Liturgia e adicionar novos itens

- **Falta:** adicionar, remover e reordenar vídeos da Biblioteca, músicas do
  Flute, anotações e separadores. Persistir a edição no roteiro do Sinalo e
  permitir editar itens já conhecidos sem o Flute aberto.
- **Validar:** alterar a sequência, incluir os tipos previstos e conferir o
  resultado após reabrir. Remover um item não pode apagar a mídia nem modificar
  o arquivo importado.

## 5. Acionar mídias e ferramentas direto da Liturgia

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
