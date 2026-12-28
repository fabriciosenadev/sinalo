# Roadmap do Sinalo

**Versão atual:** 1.6.0 — série estável, publicada
**Revisado em:** 24/11/2026

Este roadmap separa o que já foi entregue das melhorias futuras. A série 1.x
continua recebendo correções e novas funcionalidades compatíveis.

## Prioridade atual — Liturgia e integração com Louvor JA Flute

Esta frente vem **antes das demais melhorias futuras**. A [lista de execução](liturgia-louvor-ja-prioridades.md)
mantém a ordem interna, o status, as pendências, a validação e a versão publicada
de cada entrega. A integração opcional com o Flute já publicada na 1.6.0 é a base;
a Liturgia foi promovida a candidata local em Debug/Release, sem publicação.
As cinco frentes têm implementação candidata; o item 2 significa abrir música/projeção no Flute. Consulte o
[relatório e os cenários de teste](validacao-liturgia-integrada.md).
Aceite instalado/igreja continua pendente. Foi retirada a falsa pendência de
outro contrato de vídeos: o usuário confirmou que se referia à abertura de música.

Contingência em validação local: a Liturgia permite música manual, sem perder
vínculos; o executável pode ter o nome novo ou antigo. Busca e abertura remotas
no Flute 2.1.6 ainda dependem da [correção no Flute](https://github.com/louvorja/flute-app/issues/2).

Ordem de execução e validação no [plano integrado da frente](../../Sinalo-specs/plano-integrado-liturgia-flute.md):
C0 preparação → C1 oficialização → C2 Flute (músicas) → C3 vídeo por link →
C4 editor → C5 operação → C6 aceite conjunto. São 33 tarefas já especificadas,
sem duplicar serviços; contrato musical do Flute já disponível. Plano criado em 22/11/2026,
com implementação local em validação; ciclos não equivalem automaticamente a releases.

Item 1 detalhado em [Liturgia oficial e integração Flute](../../Sinalo-specs/liturgia-oficial-integracao-flute.md),
tasks L1.1–L1.7, carga grande: tela oficial, migração do experimento, operação
manual e aceite instalado. Candidata local em 22/11/2026; aceite instalado pendente.

Item 2 detalhado em [Operação simplificada pelo Flute](../../Sinalo-specs/louvor-ja-reproducao-usabilidade.md),
tasks F2.1–F2.6: busca/seleção e controle ativo acessível, sem duplicar sessão.
Carga média/grande. Escopo corrigido em 24/11/2026: pesquisar/abrir música e sua
projeção pelo contrato existente. Incremento S2.1–S2.5: abrir diretamente pelo
resultado com o modo escolhido e impedir duplicação. Candidata não publicada.

Item 3 detalhado em [Vídeo por link — acesso à reprodução](../../Sinalo-specs/video-link-acesso-reproducao.md),
tasks V3.1–V3.6, carga média: correlação por ID, atalhos após publicação validada,
reprodução global e localização direta na Biblioteca. Independente do Flute e
da Liturgia; não inicia vídeo automaticamente. Candidata local, não publicada.

Item 4 detalhado em [Editor da Liturgia](../../Sinalo-specs/liturgia-edicao-itens.md),
tasks E4.1–E4.7, carga grande: roteiro vazio ou importado, inclusão/edição de
vídeos, músicas, notas e separadores; remoção só da ocorrência e ordenação
persistida. Depende do item 1, sem exigir fila automática. Candidata local, não publicada.

Item 5 detalhado em [Operação de recursos pela Liturgia](../../Sinalo-specs/liturgia-operacao-recursos.md),
tasks O5.1–O5.7, carga grande: mídias, cronômetros e sorteio pelo roteiro,
controles compartilhados, áudio visível e atual/próximo sem autoplay. Depende
dos itens 1 e 4; conciliar com o roteiro em blocos futuro. Candidata local; aceite físico pendente.

O primeiro marco é operar no Sinalo instalado: importar um `.ja`, reabrir o app
sem perder roteiro e vínculos, reproduzir um vídeo local e acionar uma música no
Flute. Depois vêm a edição do roteiro e a operação das ferramentas direto dele.
O restante do roadmap fica mantido, com suas dependências e ordem relativa.

## Entrega 1.6.0 — integração local com Louvor JA Flute

- Exclusiva do projeto `louvorja/flute-app`, usado nos testes. Não inclui o
  Louvor JA legado; menu, configuração e guias devem explicitar essa distinção.

- Fluxo de abertura/conexão, detecção de fechamento e busca musical dinâmica
  implementado na branch experimental e aprovado pelo operador até aqui.
- Incremento implementado localmente em 02/11/2026: habilitação explícita nas
  Configurações, padrão desligado, menu e monitoramento condicionados à escolha,
  preservando caminho/porta e sem fechar Flute ou interromper músicas. A opção
  identifica exclusivamente o Louvor JA Flute e exclui compatibilidade com o legado.
- Planejamento: `Sinalo-specs/louvor-ja-habilitacao-configuracoes.md`, tasks
  C1–C5, carga média. Pré-requisito direto: integração já implementada; não depende
  das evoluções da Biblioteca. Implementação real promovida para Debug e Release;
  580 testes aprovados em Debug e em Release, cobertura total 89,31% de linhas e 78,52% de
  branches. Testes isolados de habilitar/desabilitar, persistência, falhas,
  cancelamento de prontidão, navegação e temas aprovados. Guia/site/changelog
  atualizados para 1.6.0. O operador aprovou os testes manuais deste incremento
  em 02/11/2026 e autorizou retomar o release. Publicada em 02/11/2026: CI,
  GitHub Pages e workflow Release aprovados. Instalador e checksum disponíveis
  e conferidos; latest usada pelo atualizador é v1.6.0. Guia do Flute publicado.

## Entrega 1.5.0 — Minuto de Saúde: YouTube com aprovação

- Consulta opt-in do canal Vida e Saúde UCB, até quatro recentes já publicados,
  com exclusão de agendados e aprovação explícita antes de entrar na fila.
- Qualidade máxima configurável, identidade global para evitar duplicação,
  publicação separada do uso no culto e preservação de acervo/categorias.
- Interface e consulta aprovadas pelo usuário em 28/10/2026; teste físico de
  download/reprodução na máquina da igreja não exercitado nesta execução.
- Publicada em 28/10/2026 com instalador e checksum conferidos; CI, release
  e GitHub Pages aprovados. Foi a versão latest na publicação dessa entrega.
  Ver [relatório de validação](validacao-minuto-saude-youtube.md).

## Entrega 1.4.0 — compatibilidade de Provai e Vede

- Página base preservada e suporte a páginas trimestrais diretas convencionais
  ou em Libras; identidades e arquivos distintos, sem apagar o acervo existente.
- Página base com `#libras` acompanha dinamicamente o trimestre e ano atuais,
  sem exigir troca de endereço ou substituir silenciosamente a versão escolhida.
- Downloads limitados à descoberta do pedido, mantendo as regras de sábados e
  trimestre e a seleção manual. Somente o link trimestral direto permanece fixo.
- Documentação e guia do site atualizados no código. Consulta real das duas
  páginas e da base com `#libras` aprovada; validação final com SDK 10.0.403:
  463 testes aprovados, cobertura total de 89,10% de linhas e 78,30% de branches no preparo do instalador. Interrupção pela
  atualização do ambiente resolvida; teste manual aprovado pelo usuário e
  instalador 1.4.0 gerado e conferido em 27/10/2026. Release publicada com
  instalador e checksum; CI, publicação e GitHub Pages aprovados. Ver
  [relatório de validação](validacao-provai-e-vede-libras.md).

## Correção 1.3.1

- Reprodução: até três tentativas sequenciais de iniciar o MPV por solicitação
  antes de recorrer ao VLC, apenas em falhas elegíveis de inicialização/conexão.
  Sucesso, cancelamento e erros da mídia encerram as retentativas. Pré-aquecimento
  independente; timeouts existentes mantidos. Aceite no computador da igreja pendente.
  Validação de 24/10/2026: 435 testes aprovados; cobertura total de 88,91% de
  linhas e 77,83% de branches no preparo do release. Ajuste compatível,
  incluído como PATCH na 1.3.1;
  não afirma resolução definitiva da causa no computador da igreja sem reteste.
- Empacotamento: FFmpeg fixado na build `autobuild-2026-10-24-17-20`, com hashes
  do pacote e executável e licença correspondente. Corrige o download removido
  da origem; próximas atualizações continuam manuais, sem seguir `latest`.

## Entregue

O Sinalo está em uso com descoberta, sincronização e reprodução offline para as
três fontes configuráveis:

- Provai e Vede.
- Informativo das Missões.
- Minuto de Saúde, usando a coleção trimestral oficial de downloads.

Também estão concluídos:

- Seleção manual de vídeos publicados antes de enfileirar os downloads, mantendo
  disponível o fluxo automático por configuração.
- Verificação de espaço livre antes e durante a sincronização.
- Diagnósticos de sincronização para falhas de rede, site, acesso, estrutura,
  armazenamento, arquivos e operações locais, com detalhes para suporte e logs
  sanitizados.
- Reprodução local com MPV incluído no instalador, fallback para VLC e escolha
  persistida da tela de saída.
- Cronômetro simples, Cronômetro de Culto com avisos sonoros e controles de áudio,
  sorteio e saída na tela de apresentação configurada.
- Exclusão de vídeos baixados e limpeza automática mensal com período de retenção
  configurável; vídeos fixados são preservados.
- Instalador self-contained para `win-x64`, atualização automática na abertura e
  durante a execução, e publicação de releases pelo GitHub Actions.
- Guia do operador publicado no GitHub Pages.
- Vídeo por link, separado da descoberta automática, com escolha entre os três
  programas, data de uso, qualidades MP4, fila única de downloads e retomada de
  arquivos parciais.

## Entrega 1.2.0

- **Controle completo do MPV:** pausar/continuar, parar, reiniciar, posição,
  volume e mudo com estado confirmado por IPC; painel global comum a programas,
  Biblioteca e ferramentas. Não inclui fila automática de reprodução.
- **Biblioteca geral — vídeos MP4:** importação por arquivo/pasta com cópia ou
  referência, pesquisa, detalhes, edição protegida, localização de ausentes,
  histórico e remoção segura. Áudio e imagens continuam futuros.
- **UX/UI:** planos 00–17 executados e revisados com MPV e Biblioteca.
  Componentes, monitor, confirmações e downloads compartilhados; ajustes para
  janelas compactas e escala de 150%, inclusive com vídeo ativo.
- [Revisão integrada por tela](ux-ui/revisao-integrada.md). As três entregas
  estão integradas na main local e os commits já foram enviados ao GitHub
  (377094b). A entrega **1.2.0** é minor por acrescentar funcionalidades
  compatíveis. CI da integração aprovado; publicação pelo workflow de release.
- **Acabamento para 1.2.0:** rolagem suave e rápida na roda do mouse, com barra
  direta e virtualização preservada; programação acessível pela navegação.
  Novo teste manual do scroll aprovado pelo operador em 11/10/2026,
  com autorização para publicar a versão.
- Os testes isolados e renders não substituem o aceite conjunto em instalação
  legada, projetor, DPI real e computador com HD. Esses cenários permanecem
  no roteiro de validação operacional; a aprovação do scroll não presume todos eles.

## Entrega 1.3.0

### Destinos e categorias personalizados — implementado

- Estabilização de usabilidade implementada localmente em 16/10/2026: controles
  alinhados, comandos condicionais, confirmação de categoria vazia, escolhas
  explícitas para mídias e tratamento de falhas/reentrância.
- Menu de categorias corrigido e gerenciamento com seleção da categoria aberta
  por ID, sem herdar filtros de outros workspaces. Sem alteração do banco do usuário.
- Erro de thread na confirmação identificado no bootstrap e corrigido com estado
  seguro de ocupação, sem acesso à janela pela tarefa de exclusão.
- 421 testes aprovados; 88,68% linhas / 77,77% branches na rodada final de estabilização.
  Confirmação/cancelamento, bloqueios e nova tentativa cobertos em dados isolados.
  O usuário confirmou que a exclusão funcionou em 16/10/2026 e autorizou publicação.
  Cenários físicos não exercitados continuam no roteiro operacional; ver
  `docs/validacao-estabilizacao-categorias-2026-10-16.md`.

- Planejado em `Sinalo-specs/destinos-categorias-personalizados.md`, K1–K6.
- Criar/renomear/ordenar categorias por nome, com acesso no menu e escolha de
  destino nos fluxos existentes de importação e Vídeo por link. Preservar os três
  programas e suas regras de descoberta; personalizadas não criam novas fontes.
- Separar categoria de origem: transferência conserva IDs, caminhos, metadados,
  histórico, fixação e vínculos, sem copiar/mover fisicamente os arquivos.
- Excluir categoria oferece transferir todas as mídias para outro destino ou
  excluí-las definitivamente: apagar arquivos gerenciados, remover somente
  cadastros/vínculos dos referenciados, nunca os originais externos.
- Confirmar impacto, bloquear conflitos ativos e recuperar falhas parciais por
  journal; remover categoria apenas ao concluir. A descoberta não deve desfazer
  classificação manual e a limpeza precisa respeitar a nova organização.
- Ciclo EK concluído para MP4 na 1.3.0, sem depender de coletâneas/fila,
  áudio/imagens, FFmpeg ou miniaturas. Preserva dados e configurações da 1.2.0.

## Minuto de Saúde: YouTube com aprovação — entregue na 1.5.0

- Publicado na 1.5.0: fonte secundária pelo canal Vida e Saúde UCB,
  preservando o site, o endereço atual e suas regras de sábados/trimestre.
- Consultar a aba Vídeos, excluir agendados/indisponíveis e listar os quatro
  recentes já publicados, confirmando metadados individuais e ordenando por
  publicação. Episódio ajuda na identificação, não comprova disponibilidade.
- Seleção inicialmente desmarcada; download somente dos itens selecionados
  após confirmação explícita, pela fila existente. Sem baixar automaticamente
  por abrir a tela, habilitar a fonte ou consultar; sem mapear postagem a sábado.
- Já baixados permanecem entre os quatro, sem repor posições com episódios
  antigos. Preservar IDs, histórico, nomes, fixação e categorias; arquivo ausente
  pode ser baixado novamente com aprovação. Acervo anterior não é apagado.
- Evidência de 28/10: consulta real identificou EP 132–135 agendados; título/EP
  e posição visual não bastam. Nenhuma mídia foi baixada na análise.
- Reutiliza vídeo por link, identidade/categorias, fila, diagnóstico e Biblioteca;
  não depende de coletâneas, miniaturas ou fila de reprodução. Y0–Y6 no plano
  `../Sinalo-specs/minuto-saude-fonte-secundaria-youtube.md`.
- Substitui o plano anterior de playlist com N downloads automáticos.
  Consulta real sem mídia confirmada em 28/10. Testes automatizados e migração
  em dados isolados; validação de download real e reprodução em HD ainda pendente
  de autorização/aceite. Ver `docs/validacao-minuto-saude-youtube.md`.
  Consulta/interface aprovadas e publicação autorizada em 28/10/2026.

## Melhorias futuras

### Sugestões pelo site — prioridade proposta média, implementação média

- Planejado, não implementado. Spec específica:
  `Sinalo-specs/sugestoes-usuarios-site.md`, fases S0–S3.
- Formulário no próprio site, sem redirecionamento ou conta do visitante;
  recebimento e armazenamento privados com Worker e banco D1 da Cloudflare.
- Plano sem orçamento: apenas serviços gratuitos, cotas e retenção controladas,
  com indisponibilidade segura ao esgotar recursos, sem upgrade automático.
- Segurança é pré-requisito de publicação, com criticidade alta: Turnstile
  validado no servidor a cada envio, domínio/action, limites de frequência,
  idempotência, proteção de dados, teto global e suspensão administrativa.
  Não prometer ausência absoluta de bots ou spam; validação não comprova identidade.
- Preservar texto em falhas e confirmar somente após gravação. Sem anexos,
  mural público, e-mails automáticos ou painel customizado na primeira entrega.
- Independente das evoluções da Biblioteca/player e do plano mestre de mídia;
  acopla apenas site, deploy e serviços externos. Contas administrativas,
  limites e retenção devem ser definidos antes da implantação. Atalho no desktop
  é opcional futuro, não parte desta spec nem motivo para novo instalador agora.

### Organização e reprodução completas inspiradas no MidiaDeck — implementação grande, por etapas

O Sinalo já tem catálogo SQLite de vídeos offline, três programas de origem,
MPV persistente, escolha de monitor, fallback para VLC e uma programação simples
em memória. Esses componentes serão preservados. A fila de sincronização atual
é exclusiva de descoberta/download: não deve ser reaproveitada como fila de
reprodução. A evolução abaixo deve manter os vídeos existentes, as configurações
de saída e o funcionamento offline das instalações atuais.

1. **Biblioteca geral e importação local — vídeos entregues na 1.2.0;
   expansão futura, prioridade alta.** Ampliar o
   catálogo para vídeos, áudios e imagens adicionados pelo operador, mantendo
   os três programas como origem/atributo dos vídeos atuais. Definir e mostrar
   se cada importação referencia o arquivo original ou copia para o conteúdo
   gerenciado; detectar arquivos movidos, ausentes ou inválidos. Preservar IDs,
   caminhos, fixação e histórico de reprodução já gravados no SQLite.
   Spec: `Sinalo-specs/biblioteca-geral-importacao-local.md`. A primeira entrega
   cobre vídeos e usa a reprodução atual, sem depender do controle completo do
   MPV; áudio e imagem tornam-se operacionais nos ciclos dos serviços dedicados.
   Expansão agora especificada em `Sinalo-specs/biblioteca-audio.md` e
   `Sinalo-specs/biblioteca-imagens.md`, ambas de carga grande. Áudio depende
   da base das dependências de mídia; imagens não dependem de FFmpeg.
2. **Coletâneas e operação persistente — prioridade alta.** Permitir coletâneas
   criadas pelo usuário, independentes dos programas de origem, com busca,
   filtros e ordenação. Criar uma operação global e ordenável de itens preparados,
   admitindo o mesmo vídeo mais de uma vez. Migrar a programação atual, hoje
   apenas em memória, para esse modelo sem duplicar os arquivos físicos.
   Carga grande; spec `Sinalo-specs/coletaneas-operacao-persistente.md`.
   Coletânea é lista reutilizável; Programação é o snapshot preparado e persistido.
   Depende só da Biblioteca existente, não da futura fila ou de miniaturas.
3. **Controle completo do player — entregue na 1.2.0.**
   Base para evoluções futuras, sem fila automática de reprodução.
4. **Fila de reprodução separada — prioridade alta, depende do player.** Ao
   implementar, usar a base integrada e confirmar seu estado remoto antes de
   criar outra branch; não repetir o desenvolvimento dos contratos. Salvar
   ordem, destino, item atual e estado da fila; oferecer modo manual e automático.
   Avançar automaticamente apenas após término confirmado de mídia iniciada pela
   fila. Validar o arquivo local antes de cada reprodução; imagens devem ficar
   visíveis até uma ação explícita, não avançar como vídeos temporizados.
   Carga grande; spec `Sinalo-specs/fila-reproducao.md`.
   Coletâneas são integração recomendada, não requisito para enfileirar mídia avulsa.
   Reinício não reproduz automaticamente; fallback não controlável opera manualmente.
5. **Roteiro de evento em blocos — prioridade média, depende da biblioteca e da
   reprodução.** Criar eventos, blocos e itens ordenáveis que referenciem mídias
   da biblioteca e ferramentas já existentes (cronômetros e sorteio). Acrescentar
   tipos externos, como PDF, apresentação, site e links, por adaptadores próprios,
   sem tratá-los artificialmente como vídeos. Distinguir o roteiro completo da
   operação rápida e da fila que está efetivamente em execução.
   Carga muito grande; spec `Sinalo-specs/roteiro-evento-blocos.md`.
   R1 cobre MP4 e ferramentas nativas, após programação persistente e integração
   com fila. Antes de iniciar R1, conciliar o escopo com o que já tiver sido
   entregue pela Liturgia, reutilizando o modelo e os comandos onde fizer sentido.
   A operação manual da Liturgia não depende dessa fila futura.
   R2 cobre adaptadores externos com capacidades/limitações explícitas.
   Não exigir áudio/imagens para começar; não avançar ferramentas interativas
   automaticamente nem prometer controle de aplicativo externo que não existe.
6. **Paridade avançada — prioridade condicionada, após o núcleo.** Adicionar
   serviço dedicado para áudio, visualizador persistente de imagens e importação/
   exportação portátil de coletâneas com validação de integridade. Avaliar duas
   saídas simultâneas de vídeo somente após medir CPU, memória e disco no
   computador da igreja; duas instâncias do MPV não são requisito da reprodução
   normal em uma tela.
   Áudio e imagens são as mesmas specs da expansão da Biblioteca, não nova entrega
   duplicada. Pacotes: `Sinalo-specs/pacotes-portateis-coletaneas.md`, carga grande,
   dependem de coletâneas/importação validada. Duas saídas:
   `Sinalo-specs/video-duas-saidas.md`, carga muito grande e benchmark obrigatório
   antes de aprovar a implementação completa; mesmo vídeo em dois monitores.

Planejamento integrado em `Sinalo-specs/organizacao-operacao-midia.md`, revisado
em 12/10/2026. Ordem recomendada: coletâneas/programação persistente → fila →
áudio e imagens → roteiro → pacotes. Duas saídas ficam condicionadas ao resultado
do teste físico. Dependências e miniaturas seguem trilha independente; dependências
também sustentam áudio. Essas propostas estão planejadas, não implementadas.

Execução coordenada em `Sinalo-specs/plano-mestre-execucao.md`: ciclos E0, EK e E1–E10,
benchmark condicional X, responsabilidades compartilhadas e gates de validação,
aceite instalado, documentação, integração e publicação. A ordem padrão não
transforma recomendações em dependências técnicas nem define versões antecipadamente.

O modelo comum mantém IDs de mídias e cria IDs próprios para cada ocorrência;
persistência não inicia reprodução após reinício. Sessões de reprodução, áudio e
apresentação têm responsáveis explícitos para evitar avanço duplicado, som órfão
ou sobrescrita de ferramenta em uso. Arquivos de listas salvas não ficam protegidos
da limpeza para sempre: manter fixação explícita e proteção temporária da operação.

Em cada etapa, criar migrações SQLite reversíveis quando possível, testes
unitários/de integração/de ponta a ponta e validação manual em computador lento.
Não alterar a regra de que só arquivos locais completos e validados aparecem
como prontos para uso offline. A implementação deve preservar a separação
`App -> Application -> Domain`, com `Infrastructure` implementando os contratos.

### Dependências de mídia — prioridade média, implementação grande

- Planejamento em `Sinalo-specs/empacotamento-atualizacao-dependencias-midia.md`.
- MPV completo e FFmpeg de versão fixa já são distribuídos. Centralizar manifesto,
  hashes/origem/avisos, incluir ffprobe do mesmo build e resolver ferramentas por
  caminhos geridos; não duplicar o FFmpeg usado pelos downloads por link.
- VLC continua externo nesta entrega, preservando a contingência; não instalar
  nem atualizar programas externos automaticamente.
- Componentes são atualizados junto do instalador do Sinalo, sem download de
  ferramentas na abertura ou durante o uso. Verificar distribuição/licenças dos
  builds, checkout frio, instalação limpa, atualização legada e operação offline.
- Executar D1–D4 antes da entrega das miniaturas. Não depende de coletâneas,
  programação persistente ou fila de reprodução; preservar o controle MPV atual.

### Miniaturas reais — prioridade baixa, implementação grande

- Gerar miniaturas dos vídeos locais com FFmpeg em segundo plano, mantendo os
  itens funcionais quando a geração falhar. Aplicar à Biblioteca, aos três
  programas e aos detalhes, preservando listas, temas e rolagem da 1.2.0.
- Spec revisada em 12/10/2026: `Sinalo-specs/miniaturas-reais-ffmpeg.md`.
- Cache gerido, extração unitária de baixa prioridade, demanda visível primeiro,
  cancelamento por reprodução/atualização e integração com exclusão, limpeza,
  localização e migração da pasta. Regeneração explícita sem apagar vídeos.
- Executar M1–M6 após a base D1–D4 das dependências, sem depender das demais
  evoluções da Biblioteca. Não declarar concluído só ao gerar JPEG isolado.

### Bíblia offline e apresentação de passagens — prioridade ainda não definida

- Primeiro identificar uma edição e obter confirmação de que sua licença permite
  busca, projeção e redistribuição offline pelo instalador.
- Não reutilizar automaticamente banco/texto do Desktop ou conteúdo de terceiros
  sem confirmar a licença da tradução.
- Após resolver a licença, especificar armazenamento, busca por referência/texto
  e integração com a tela de apresentação.

### Distribuição confiável no Windows — depende de decisão externa

- Avaliar alternativas sustentáveis para reduzir avisos do SmartScreen, incluindo
  Microsoft Store/MSIX ou assinatura gratuita caso o projeto atenda aos critérios
  de uma iniciativa de assinatura.
- Manter a decisão em aberto até confirmar requisitos, elegibilidade e custos.

## Itens fora do roadmap ativo

Não há outra fonte oficial confirmada para o Minuto de Saúde além da coleção
trimestral já integrada. Uma nova fonte só deve ser planejada se houver uma fonte
oficial identificável e conteúdo que o Sinalo possa acessar.

## Revisão ao encerrar uma implementação

Ao concluir cada melhoria, atualizar este roadmap e verificar se o guia público,
as notas de versão ou outras especificações também precisam de atualização.
