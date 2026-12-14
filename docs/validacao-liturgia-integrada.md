# Validação da frente Liturgia/Flute — candidata local

Data inicial: 22/11/2026. Revisão: 24/11/2026. Sem commit, push, mudança de versão ou publicação.
Base: `a89b9d7`. As alterações de planejamento anteriores foram preservadas.

## Evidências e fronteiras

- Baseline: 586 testes Debug aprovados antes da implementação.
- Migração/store versionado, editor e tipos/presets acrescentados; janela
  experimental substituída por workspace central em ambas as configurações.
- Reprodução usa Biblioteca/player global, sessão Flute e ferramentas existentes.
  Não houve alteração do código ou dados do Flute instalado.
- Pacote instalado consultado somente para leitura: Flute 2.0.2, executável e
  `resources/app.asar`. Bundle `dist-electron/main.js` contém `open-song`,
  `search-songs`, controles de slides/volume/pausa/fechamento e status.
  Correção em 24/11/2026: o pedido era abrir a música e sua projeção, não um
  MP4 separado. O contrato musical já atende o pedido; não há pendência de
  outro endpoint. Não iniciada mídia real para essa análise.
- Testes automatizados usam fixtures e diretórios isolados; WPF cobre workspace,
  formulário compacto, tema e navegação sem tocar músicas da igreja.
- Capturas de teste ficam em `.release/liturgia-validation` quando solicitado
  por variável de ambiente. Render não equivale a teste manual instalado.

Rodada histórica Debug de 22/11: 621 testes aprovados, 88,18% de linhas e 75,84% de branches.
Rodada histórica Release de 22/11, incluindo proteções de identidade e campo importado longo:
**623 testes aprovados**, 88,33% de linhas e 75,60% de branches. Gate global de
75% preservado, sem novas exclusões de cobertura. O teste adicional confirmou
que abrir os controles compartilhados não reinicia o cronômetro em execução.

Revisão de 24/11 — incremento S2.1–S2.5:

- Corrigido o escopo do ponto 2: música/projeção no Flute, sem requisito de MP4.
- Botão por resultado usa o ID clicado e o modo escolhido; selecionar não toca.
- Abertura protegida contra duplicação desde a leitura inicial do estado até
  confirmação/cancelamento e conclusão. Falha libera a proteção sem alegar sucesso.
- Testes dos três modos, resultado diferente da seleção, modo indisponível,
  repetição, cancelamento e falha; bindings WPF verificados em claro/640 e
  escuro/1100, incluindo habilitação do instrumental e legenda de abertura.
- Corrigida uma corrida no coletor de estados de um teste de sessão: fila
  concorrente em vez de lista enumerada enquanto recebia eventos. Não mudou a
  regra de conexão do produto.
- Debug final: **631 testes aprovados**, **88,31% de linhas / 75,82% de branches**.
- Release final: **631 testes aprovados**, **88,21% de linhas / 75,84% de branches**.
  Meta global de 75% preservada nos dois modos, sem novas exclusões.
- Roteiro completo entregue em [Teste do operador](teste-operador-ponta-a-ponta.md).

Instalação limpa, atualização instalada, DPI real, projetor e HD da igreja:
**pendentes**, não aprovados implicitamente por build ou teste unitário.

## Acompanhamento das tarefas

Revisão da busca na Liturgia: **633 testes Release aprovados**, com
**88,13% de linhas e 75,91% de ramificações**. A interface em janela compacta
foi exercitada digitando na busca compartilhada e vinculando pelo botão do
resultado. Também foi verificado que a resposta antiga não substitui a busca
nova, que selecionar a linha não vincula e que salvar não inicia execução.
O aceite com o catálogo real permanece manual.

| Tarefas | Estado desta execução |
| --- | --- |
| L1.1 | Baseline conferida e testes de base aprovados |
| L1.2–L1.5 | Candidata implementada, com testes isolados e renders; aceite físico não substituído |
| L1.6 | Instalação limpa/upgrade isolado e teste da igreja pendentes; não foi gerado novo instalador |
| L1.7 | Guias, site em prévia, arquitetura e roadmap atualizados; nenhuma publicação |
| F2.1 | Pacote instalado 2.0.2 lido; contrato musical atende o escopo corrigido; aceite de operação ao vivo pendente |
| F2.2–F2.4 | Músicas em candidata com confirmação, estado ativo e controles compartilhados |
| F2.5 | Testes isolados aprovados; áudio real/Flute na igreja pendentes |
| F2.6 | Terminologia corrigida em 24/11; candidata musical aguardando aceite, sem bloqueio de protocolo |
| S2.1–S2.3 | Specs corrigidas, abertura explícita por resultado e proteção de concorrência implementadas |
| S2.4 | Testes de comando e bindings WPF em ambos os temas aprovados; conferência de som/projeção reais pendente |
| S2.5 | Guia operacional ponta a ponta entregue; execução/aceite do operador pendentes |
| V3.1–V3.4 | Resultado por ID, atalhos e navegação com paginação implementados |
| V3.5 | Automação isolada aprovada; novo download escolhido pelo operador e uso instalado pendentes |
| V3.6 | Guias/site/changelog/roadmap revisados |
| E4.1–E4.5 | Editor, tipos, rascunho, ordenação e remoção por ocorrência implementados |
| E4.6 | Testes isolados aprovados; edição instalada com o `.ja` da igreja pendente |
| E4.7 | Guia e limites documentados, sem marcar execução automática como entregue |
| O5.1–O5.5 | Despacho explícito e controles sobre sessões existentes; configuração e execução separadas |
| O5.6 | Testes isolados e proteção do timer aprovados; áudio/projetor reais pendentes |
| O5.7 | Guia de operação e distinção de fechar projeção/parar áudio documentados |

Não considerar a candidata integralmente aceita: C6/aceite operacional depende
dos testes abaixo. As specs registram pendências em vez de marcar validações
manuais como concluídas por inferência.

## Cenários para o operador testar

| # | Ação | Resultado esperado |
| --- | --- | --- |
| 1 | Abrir Liturgia sem habilitar Flute | Tela funciona, não inicia aplicativo/mídia |
| 2 | Importar o `.ja` da igreja; cancelar uma segunda importação | Dias/ordem preservados; cancelamento não substitui o roteiro nem o original |
| 3 | Usar perfil isolado com `liturgia-experimento.json` e sem definitivo | Migração mantém vínculos/ordem e arquivo experimental; reabertura não duplica IDs |
| 4 | Vincular vídeo da Biblioteca e música confirmada no Flute; reabrir | Vínculos persistem, nada toca sozinho |
| 5 | Criar vazio; adicionar vídeo, música, anotação e separador | Salvar confirma; título do roteiro não renomeia mídia |
| 6 | Editar e navegar; testar Salvar/Descartar/Continuar editando | Rascunho tratado sem perda silenciosa |
| 7 | Repetir mídia, mover e remover só uma ocorrência | Só a ocorrência muda; arquivo/cadastro/reprodução existente preservados |
| 8 | Testar dia vazio e remover seu último item | Continua possível adicionar e restaurar o dia |
| 9 | Reproduzir vídeo sem internet na tela selecionada | Arquivo validado, controles globais disponíveis; mídia ausente gera aviso |
| 10 | Buscar música enquanto outra toca; trocar/cancelar, pausar, volume e slides | Ativo é distinto da seleção; troca exige confirmação e estado observado |
| 11 | Fechar/desconectar Flute durante consulta/reprodução | UI informa limite; música pode continuar no Flute; nenhum replay na reconexão |
| 12 | Baixar link escolhido e usar atalhos em Downloads e na tela de link | Só habilita após publicar/validar; encontra cadastro correto, sem autoplay |
| 13 | Repetir link já pronto, mudar categoria/nome e abrir com filtros ativos | Sem novo download indevido; lookup por ID e página correta |
| 14 | Adicionar três ferramentas, abrir controles e aplicar preset parada | Abrir/selecionar não inicia; os controles são das mesmas sessões individuais |
| 15 | Iniciar/parar cronômetros, ajustes e áudio manual/automático do Culto | Áudio controlável; Desligar para áudio/contagem; fechar projeção não promete parar |
| 16 | Preparar nomes/números e sortear pelo roteiro | Somente comando explícito, sem nova rodada automática ou duplicação de sessões |
| 17 | Marcar atual e avançar por notas/separadores e fim do dia | Marcador muda sem tocar, projetar, sortear ou saltar de dia |
| 18 | Tentar sobrepor vídeo, música e ferramentas | Bloqueio visível; nenhum processo morto ou mídia substituída silenciosamente |
| 19 | Alterar monitor, desconectar saída, Esc/Alt+F4 na projeção | Aviso correto e atualização do estado; não perde controle do áudio |
| 20 | Claro/escuro, janela compacta, DPI 150%, teclado, roda e arraste | Botões acessíveis, salvar/cancelar fixos, rolagem funcional |
| 21 | Fechar/atualizar com edição ou operação em andamento | Pede decisão/aguardo sem perder roteiro nem iniciar instalador antes de resolver |
| 22 | Instalar limpa e atualizar perfil anterior em ambiente isolado; depois HD/projetor | Mesmos fluxos fora do VS, sem perda de acervo/configuração |

Não simular disco cheio no disco real ou corromper o perfil de uso da igreja.
Falhas desse tipo são cobertas por testes isolados; para teste manual use cópia
de perfil. Som real e projeção devem ser testados pelo operador no momento seguro.
