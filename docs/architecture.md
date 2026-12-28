# Arquitetura do Sinalo

## Objetivo

O Sinalo e um aplicativo Windows para preparar e exibir, sem dependencia de internet durante o culto, videos das fontes Informativo das Missoes, Provai e Vede e Minuto de Saude. O conteudo e sincronizado antecipadamente, organizado por data e trimestre, e reproduzido do disco local.

## Principios

- Operacao offline: a reproducao usa somente arquivos locais validados.
- Inicializacao imediata: nenhuma chamada de rede bloqueia a tela inicial.
- Simplicidade operacional: sem contas, permissao por usuario ou servidor proprio no MVP.
- Conteudo verificavel: um video so fica disponivel apos concluir o download e validar integridade.
- Disco rigido consciente: downloads e miniaturas ocorrem em segundo plano; nunca durante a reproducao.
- A descoberta automática consome páginas e arquivos disponibilizados pelas fontes configuradas. Uma tela separada aceita um link de vídeo informado manualmente pelo operador e permite escolher o programa de destino.

## Visao geral

```text
URLs das fontes configuradas
          |
          v
Conectores de descoberta ----> catalogo local (SQLite)
                                     |
                                     v
Fila unica de sincronizacao ----> arquivos .part ----> validacao SHA-256
          |                                                |
          v                                                v
      SQLite local <-------------------------- biblioteca local por trimestre
          |
          v
      Interface WPF ----> MPV persistente ----> tela principal / projetor
```

Os conectores identificam os itens publicados nas URLs configuradas e montam um catalogo local. O video e baixado para armazenamento local antes do uso. Pelo botão Adicionar vídeo no cabeçalho, o operador abre Vídeo por link; colar o link inicia a consulta de formatos. Depois ele escolhe a categoria, a qualidade e a data de uso e confirma o pedido na mesma fila de downloads, sem depender da página trimestral.

## Componentes

### Navegação compacta — entrega 1.7.0

Biblioteca e Programação ficam fora da rolagem temática dos grupos. Expanders
agrupam programas, categorias, ferramentas e integrações. O último grupo só
aparece com integração habilitada; expandir não cria outra sessão Flute.
Seleção usa chave de workspace/ID de categoria e marca cabeçalhos recolhidos
como ativos. Alterações de catálogo com a mesma chave não reabrem grupos.

`INavigationPreferenceStore` persiste somente os quatro estados de expansão em
`data/navigation-preferences.json`, independente de clipboard, fontes e Flute.
Ausência usa Programas aberto e demais fechados. Escritas são serializadas por
perfil/serviço e enfileiradas na UI; a última escolha vence. Falha de leitura usa
os padrões sem sobrescrever arquivo corrompido. Encerramento aguarda gravação
pendente por no máximo dois segundos e cancela o restante.

O botão global Adicionar vídeo chama o mesmo fluxo da Biblioteca e dos programas,
revalida categorias e preserva link/consulta/qualidade. Conflito com o destino de
um rascunho pede confirmação. Consulta automática continua no coordenador já
existente; nenhum download é iniciado pela navegação.

### Sugestão por clipboard — entrega 1.7.0

Somente a ativação da janela principal solicita leitura textual via
`IClipboardTextReader`, na thread STA. `ClipboardVideoSuggestion` valida
localmente hosts/ID, limita texto a 8 KiB UTF-8 e guarda até 100 IDs em memória.
Não há polling, consulta HTTP, logs de conteúdo ou download na detecção.
O adapter WPF pode materializar o texto antes da checagem de tamanho; não lê
imagens, arquivos ou HTML nem escreve no clipboard.

`ClipboardSuggestionPreference` persiste um booleano isolado por perfil em
`data/clipboard-suggestions.json`, por substituição atômica. Arquivo ausente
significa false. Falha de leitura mantém detecção desligada e não sobrescreve
configuração corrompida nas Configurações.
Reprodução, apresentação, ferramentas ativas e janelas filhas suprimem o aviso.
Aceitar respeita edição da Biblioteca/rascunho e preenche o fluxo existente.
O campo dispara a consulta de metadados após uma pausa de 350 ms, tanto na colagem
quanto ao aceitar a sugestão. Categoria e confirmação do download continuam explícitas.
`LinkedVideoInspectionCoordinator` acompanha URL/workspace, cancela consultas
obsoletas e ignora respostas atrasadas. Sair da tela, trocar o contexto ou fechar
descarta o coordenador/consulta; resultados já prontos são mantidos na navegação.
Não há retentativa automática após falha; Consultar novamente reutiliza o mesmo serviço.

### Aplicativo desktop

- **.NET 10 / C#**: runtime e logica do aplicativo.
- **WPF / XAML**: interface nativa Windows, adequada a computadores modestos e multiplos monitores.
- **Tema visual**: o operador pode escolher claro, escuro ou acompanhar o Windows; a preferencia fica salva no SQLite e e aplicada a todas as janelas.
- **MVVM com CommunityToolkit.Mvvm**: separa interface, estado e comandos.
- **SQLite**: banco local de catalogo, estado de sincronizacao, configuracoes e historico basico.
- **MPV**: processo externo embutido, pré-aquecido e controlado por IPC para reprodução ágil de arquivos locais. O aplicativo exige confirmação da saída e não abre automaticamente players externos que não a verificam.
- **FFmpeg/ffprobe**: leitura de metadados e geracao sob demanda de miniaturas.

O FFmpeg incluído para mesclagem nos downloads por link é fixado por versão,
URL, SHA-256 do arquivo e do executável em `eng/prepare-video-download-tools.ps1`.
O pacote e sua licença usam a mesma definição. O build atual usa o
`9.1 essentials` do Gyan (Windows x64 GPL), em um release versionado
em vez de um autobuild rotativo. O ZIP é verificado também quando
o executável já está presente, pois é necessário para a licença.
Não resolver `latest` automaticamente nem atualizar ferramentas no computador do
usuário fora do instalador. Se a origem remover a release, a compilação falha;
selecionar outra versão explicitamente, conferir hashes, licença e testes antes
de publicar. O cache acelera builds, mas não garante reconstrução histórica.

### Descoberta e catalogo local

`ProvaiEVedeDiscoveryConnector` reconhece páginas trimestrais diretas pelo slug
com ano, trimestre e sufixo opcional `-libras`. Reutiliza o HTML já obtido e lê
cada linha MP4 isoladamente; datas inválidas ou de outro trimestre são ignoradas.
Na página base, seleciona o link convencional do trimestre operacional por padrão.
O fragmento `#libras` seleciona somente o link em Libras desse trimestre e ano,
sem montar URLs presumidas, trocar de versão ou recorrer a períodos anteriores.
O fragmento é um seletor local do Sinalo, não uma página trimestral nem um filtro
do servidor; o conector lê os links publicados no HTML da página base.
IDs convencionais permanecem `provai-e-vede-AAAA-MM-DD`; Libras usa
`provai-e-vede-libras-AAAA-MM-DD` e prefixo `libras-` no arquivo gerenciado.
Não há migração de esquema ou reidentificação dos registros legados.
A fila passa os IDs da descoberta ao sincronizador de Provai e Vede e cruza a
seleção manual com esses IDs. O pré-cálculo de espaço usa a mesma descoberta,
sem incluir outras versões ou trimestres pendentes do catálogo.

O MVP nao depende de um catalogo remoto ou de uma API propria. Na tela de configuracoes, o operador informa a URL de cada fonte. Conectores especificos leem essas paginas em segundo plano, identificam os itens publicados e gravam o catalogo no SQLite local.

Cada item descoberto precisa ter data de referencia e uma URL de arquivo autorizada para poder ser baixado. Se a fonte oferecer somente uma pagina ou video online, o item pode ser listado, mas permanecera `OnlineSomente`.

## Estrutura da solucao

```text
Sinalo.sln
src/
  Sinalo.App/              WPF, ViewModels, Views e composicao de DI
  Sinalo.Application/      casos de uso e interfaces
  Sinalo.Domain/           entidades, regras e enums
  Sinalo.Infrastructure/   SQLite, download, arquivos, mpv, FFmpeg e catalogo
tests/
  Sinalo.Tests/
    Unit/                   regras puras e ViewModels
    Integration/            SQLite, armazenamento e conectores
    EndToEnd/               fluxo completo do aplicativo em ambiente isolado
```

As dependencias seguem somente para dentro:

```text
App -> Application -> Domain
Infrastructure -> Application + Domain
```

## Cobertura de testes

O projeto exige cobertura minima de **75% de linhas e branches** nos assemblies de producao. A meta e medida no conjunto da solucao, mas deve ser composta por tres niveis:

- **Unitarios**: regras de dominio, calculos de calendario, selecao e priorizacao.
- **Integracao**: SQLite, sistema de arquivos, downloads, validacao e conectores de fontes, usando diretorios e bancos temporarios.
- **Ponta a ponta**: inicializacao do aplicativo e fluxo operador-configura-fonte-sincroniza-reproduz, em ambiente isolado e sem depender de fontes externas reais.

O script `eng/test-coverage.ps1` executa a suite com a meta de cobertura. Uma alteracao nao esta pronta enquanto esse comando nao passar.

## Modelo de dominio inicial

- `ContentSource`: Missoes, ProvaiEVede ou MinutoDeSaude.
- `ContentItem`: id estavel, titulo, fonte, data sugerida, trimestre, descricao, URL da pagina e lista de arquivos.
- `MediaAsset`: URL de download autorizada, nome local, tamanho esperado, SHA-256, resolucao e duracao.
- `SyncState`: Pendente, Baixando, Validando, Pronto, Falhou ou OnlineSomente.
- `Quarter`: ano e trimestre, por exemplo `2026-T3`.
- `AvailabilityPolicy`: `QuarterlyFull`, `MonthlyFull` ou `RollingSaturday`.
- `StoragePolicy`: limite em GB, trimestre atual, periodo de tolerancia e itens fixados.

Contrato inicial de um item no catalogo:

```json
{
  "id": "missoes-2026-08-08",
  "source": "missions",
  "title": "Informativo Mundial das Missoes - 08/08/2026",
  "scheduledDate": "2026-08-08",
  "quarter": "2026-T3",
  "pageUrl": "https://origem-oficial/exemplo",
  "assets": [
    {
      "id": "video-1080p",
      "downloadUrl": "https://origem-oficial/video.mp4",
      "fileName": "missoes-2026-08-08-1080p.mp4",
      "sizeBytes": 0,
      "sha256": ""
    }
  ]
}
```

Campos de integridade sao obrigatorios antes da distribuicao automatica de qualquer arquivo. Enquanto uma fonte nao fornecer arquivo baixavel autorizado, seu item permanece `OnlineSomente` e nao promete uso offline.

## Politica de disponibilidade por fonte

O Sinalo nao aplica uma unica regra de download a todas as fontes. Cada fonte declara a sua politica no catalogo:

- **`QuarterlyFull`**: baixa todo o trimestre assim que os arquivos oficiais estiverem disponiveis. Esta e a regra do Provai e Vede.
- **`MonthlyFull`**: se todos os videos do mes corrente estiverem publicados e disponiveis, baixa o mes completo de uma vez.
- **`RollingSaturday`**: quando o mes ainda nao estiver completo, mantem uma janela de tres sabados: o anterior, o atual e o proximo. A cada semana, baixa o novo proximo item e remove o mais antigo, salvo se estiver fixado.

O Informativo das Missoes e o Minuto de Saude podem usar `MonthlyFull` quando a fonte disponibilizar todo o mes; caso contrario, usam `RollingSaturday`. O operador sempre pode solicitar a sincronizacao manual de um item ou marcar um item como fixado.

Independentemente da politica da fonte, a rotina operacional calcula tres datas: o sabado anterior, o sabado atual e o proximo sabado. Ela sincroniza nessa ordem: anterior, atual e proximo, desde que cada item ja esteja publicado e tenha arquivo baixavel autorizado. Assim, nao depende de um calendario previamente cadastrado e nunca tenta baixar um video futuro ainda indisponivel.

## Persistencia e arquivos

Dados de aplicacao:

```text
%LocalAppData%\Sinalo\
  data\sinalo.db
  content\2026-T3\missions\missoes-2026-08-08.mp4
  content\2026-T3\provai-e-vede\...
  content\2026-T3\health\...
  cache\thumbnails\...
  temp\downloads\<asset-id>.part
  logs\...
```

Videos nunca sao armazenados no SQLite. O banco guarda caminho, hash, tamanho, estado, ultima verificacao e referencia ao item do catalogo.

O aplicativo sera instalado em `C:\Program Files\Sinalo`, como o MidiaDeck. Dados gravaveis ficam por padrao em `%LocalAppData%\Sinalo`; o operador pode redirecionar somente `content` para outro disco, como `D:\ConteudosSinalo`. Antes da primeira sincronizacao, o app valida permissao de escrita e espaco livre no destino escolhido.

## Sincronizacao

1. O app consulta as fontes configuradas em tarefa de fundo, com timeout curto.
2. Os conectores atualizam o catalogo local com os itens efetivamente publicados.
3. Para fontes configuradas por sábado, aplica as datas selecionadas pelo operador entre anterior, atual e próximo; quando nenhuma data estiver selecionada, usa o trimestre completo. Os itens são enfileirados na ordem anterior, atual e próximo.
4. Enfileira somente arquivos ausentes, alterados ou corrompidos. Uma nova descoberta preserva o estado offline de um vídeo cujo arquivo local ainda existe; se ele for excluído, volta a ficar elegível conforme a configuração da fonte.
5. Baixa para `.part`, com suporte a retomada HTTP Range quando a origem permitir.
6. Valida tamanho e SHA-256; somente entao move o arquivo de modo atomico para `content`.
7. Marca o item como `Pronto` no SQLite e gera miniatura sob demanda.

Downloads devem ter baixa concorrencia (padrao: um por vez), limite configuravel de banda e pausa automatica enquanto houver reproducao.

### Fila de sincronizacao

Os pedidos do operador entram em uma fila unica da sessao. Cada pedido guarda a fonte e sua configuracao no instante em que foi solicitado, atualiza o catalogo e baixa os videos aplicaveis antes de iniciar o proximo pedido. A fila nao aceita a mesma fonte duas vezes enquanto ela estiver aguardando ou em execucao. Uma falha em uma fonte nao interrompe as seguintes; o operador pode cancelar a tarefa ativa e todas as pendentes. A interface mostra fonte, estado, progresso e resultado. Ao fechar o aplicativo, pedidos pendentes nao sao retomados automaticamente.

## Politica trimestral

- Itens `QuarterlyFull` sincronizam primeiro todo o catalogo do novo trimestre.
- A limpeza trimestral so fica elegivel depois que o novo trimestre estiver completo.
- Itens `MonthlyFull` sao removidos ao fim do periodo de retencao mensal configurado.
- Itens `RollingSaturday` mantem somente a janela anterior/atual/proximo por padrao.
- Por padrao, preserva o trimestre anterior por 14 dias apos a sincronizacao completa do novo.
- Itens fixados pelo operador nao sao apagados automaticamente.
- A limpeza respeita um limite configuravel de armazenamento e sempre apresenta o que sera removido.

## Reproducao e telas

- A tela principal abre a Biblioteca geral; programas e ferramentas têm workspaces próprios.
- Um item `Pronto` abre seu arquivo local no MPV, sem requisicao de rede. O
  `FallbackPlaybackLauncher` faz até três tentativas por solicitação quando a
  falha de inicialização/conexão é elegível (`AllowsFallback`). Após as três
  falhas, exibe a indisponibilidade sem iniciar VLC ou o player padrão, que
  não permitem confirmar a saída antes de abrir o vídeo nesse fluxo.
  Sucesso, cancelamento ou falha não elegível interrompem as retentativas.
  Erros da mídia e falhas durante uma sessão não abrem outro player automaticamente.
  O pré-aquecimento na abertura é independente e não consome essas três tentativas.
  As chamadas são sequenciais e assíncronas, sem mudar os timeouts de cada tentativa;
  a espera total até o erro pode aumentar em computadores lentos.

- O MPV permanece ocioso entre vídeos e recebe a troca de arquivo por IPC.
  `MpvOutputWindow` hospeda a janela filha do MPV via `--wid`, em uma thread STA
  independente da interface principal. A janela é preparada oculta na saída
  selecionada; só é exibida após confirmar o monitor e a janela filha do player.
  A mídia carrega pausada e aguarda a confirmação antes de tocar. Se uma mudança
  de saída for detectada durante a reprodução, a janela é ocultada e a sessão
  encerrada, sem troca automática de monitor. Não compartilhar sua janela com
  cronômetros/sorteio nem migrar a configuração do monitor.
- A UI exige uma tela de saida para a reproducao. Uma configuracao de tela
  existente e preservada; instalacoes legadas sem tela definida usam a tela
  principal informada pelo Windows. O operador pode escolher outra tela a
  qualquer momento.
- A identificacao da tela combina uma chave estavel do monitor com o numero
  legado da tela. Assim, uma configuracao existente continua funcional e a
  escolha permanece mais confiavel quando a ordem dos monitores muda.
- `PresentationOutputService` e `PresentationWindow` formam a saida visual
  generica em tela cheia. Eles serao reutilizados por cronometro e sorteio,
  sem transportar a complexidade de thumbnails ou da reproducao de videos.
  A apresentacao e a reproducao de video nao usam a mesma saida ao mesmo tempo;
  a desconexao do monitor e verificada antes de abrir a apresentacao.
- O item pode ter pre-visualizacao em janela do operador, mas a exibicao no projetor e local.

## Biblioteca local (entrega 1.2.0)

`LibraryMedia` é independente de `ContentSource`. `library_media` acrescenta
metadados aos itens legados por vínculo único; caminho, histórico e fixação dos
programas continuam em `content_items`. A migração é aditiva e idempotente.
`ILibraryRepository`, classificador, validador e leitor de metadados têm contratos
na Application, implementados na Infrastructure. `LibraryViewModel` é separado
da Home e consulta páginas de 50 itens; a lista WPF é virtualizada.

A biblioteca usa duas abas (Vídeos e Importar vídeos). Na consulta, detalhes
contextuais ocupam uma coluna em áreas úteis >=1100 DIP, ou uma visão central
nas menores. O botão de reprodução fica fixo; o conteúdo de detalhes tem altura
útil e rolagem própria. A MainWindow libera a coluna da lateral e oculta a faixa
de sábados somente nesse workspace, preservando o seletor de monitor existente.
A fila segue acessível num diálogo ligado ao estado atual da Home. Layout não
gera consultas nem hashes; edição e mensagens de importação/ações são separadas.

Importação MP4 roda fora da UI, valida estrutura ISO BMFF, verifica hashes ao
copiar e registra um diário privado para recuperar interrupções. Essa validação
não promete decodificar todos os frames. Metadados técnicos opcionais não exigem
FFmpeg/ffprobe. Um gate coordena importação, downloads e alterações de arquivos;
blocos pesados aguardam a reprodução encerrar. A atualização cancela e aguarda
a importação antes de encerrar. A reprodução usa os contratos atuais da main,
sem importar a implementação de controle completo do MPV da outra branch.

### Controle de reprodução (entrega 1.2.0)

`IPlaybackController` publica snapshots imutáveis por sessão com mídia, saída,
player, estado, posição, duração, volume, mudo e capacidades. Comandos só são
confirmados após a resposta do MPV. `MpvIpcConnection` tem um leitor exclusivo,
escritas serializadas, correlação por `request_id`, cancelamento e timeout.
Eventos de término distinguem fim natural, parada, substituição, erro, fechamento
externo e encerramento do aplicativo, sem implementar ainda uma fila automática.

`PlaybackViewModel` permanece independente do filtro de catálogo e da navegação.
A posição é atualizada no máximo quatro vezes por segundo; a busca é enviada ao
soltar o controle ou concluir uma ação de teclado. O histórico só é registrado
após `file-loaded`; pausa, busca e reinício da sessão não incrementam a contagem.
Carregamento, reprodução e pausa mantêm downloads suspensos, sem liberar o gate
entre arquivos durante a substituição.

`PlaybackOutputCoordinator` é consultado centralmente antes da apresentação:
interrompe MPV na mesma saída e bloqueia sobreposição se um player externo não
oferece parada integrada. Os controles indisponíveis no player externo ficam
desabilitados. A seleção de monitor existente é preservada. Não há alteração
de esquema SQLite, retomada de posição gravada ou persistência de volume.

## Categorias personalizadas — entrega 1.3.0

`MediaCategory`/`IMediaCategoryService` separam organização de `ContentSource`.
SQLite mantém categorias, associação por identidade canônica da mídia e journal
de exclusão; refresh/descoberta não recriam sua classificação manual. A Biblioteca
consulta categoria e origem separadamente. Programas mostram também importados
alocados neles, usando a mesma reprodução da Biblioteca.

Downloads por link de categorias personalizadas publicam em `library_media`,
sem gravar uma fonte fictícia em `content_items`; o DTO legado de progresso continua
sendo apenas transporte. IDs de vídeo/provedor são registrados para deduplicação
mesmo após transferência. Os caminhos gerenciados usam IDs, não nomes do usuário.

Transferência de categoria é transacional em SQL e não altera arquivos. Exclusão
definitiva é journalizada por item, sem prometer atomicidade entre banco e disco:
originais referenciados nunca são apagados. Erros mantêm categoria bloqueada e
exigem nova tentativa explícita. Migração de pasta é bloqueada com exclusão pendente;
atualização aguarda o gate das operações. Listas futuras devem integrar a remoção
de vínculos apenas nesse fluxo de exclusão definitiva confirmado.

Exclusão validada pelo usuário em 16/10/2026, com autorização de publicação da
1.3.0. Cenários físicos não exercitados permanecem no roteiro operacional.

Estabilização de 16/10/2026: `CategoryManagerViewModel` mantém as pré-condições
dos comandos e captura categoria/revisão/impacto antes do diálogo. O estado do
fluxo impede reentrância desde a inspeção, sem reter o gate enquanto o operador
escolhe. `CategoryRemovalWindow`/ViewModel separam a escolha da persistência;
cancelamento não inicia remoção, e uma falha de refresh não desfaz o resultado
persistido. `MainWindow` assina/desassina eventos de categorias no seu ciclo de
vida e serializa refreshes para manter menu, filtros e destinos coerentes.
Não houve alteração de esquema para esta estabilização. Ver o diagnóstico e
o relatório de execução em `docs/validacao-estabilizacao-categorias-2026-10-16.md`.

O menu fornece a categoria diretamente ao template textual de navegação, sem
aninhamento de controles que seriam convertidos em texto. O gerenciamento
recebe opcionalmente o ID da categoria personalizada aberta e seleciona o registro
atualizado após carregar; em outros workspaces não herda filtros antigos.
Uma falha inicial permite retomar essa seleção na recarga, sem selecionar outra
categoria caso o ID não exista mais. Não exige migração de dados.

`CategoryOperationState` publica o estado de importação em um indicador com
leitura/escrita volátil e consulta o snapshot protegido por lock da fila.
O bootstrap conecta esse estado à Biblioteca e à fila, sem capturar propriedades
da janela no callback de exclusão. O serviço continua em segundo plano e confere
ocupação antes e depois do gate; não usa Dispatcher.Invoke dentro do gate.
A assinatura de alterações é desfeita ao fechar a janela principal.

## Fora do MVP

- Login, usuarios e permissao por igreja.
- API propria ou painel web.
- Edicao de catalogo dentro do app.
- Varredura genérica/automática de canais e playlists; a consulta opt-in do
  Minuto de Saúde abaixo não inicia downloads sem seleção e confirmação.
- Estatisticas centralizadas e sincronizacao entre computadores.

## Premissa para sincronizacao offline

O Sinalo so marca um item como offline depois de validar um arquivo local completo. A busca no site configurado e o download manual de um link do YouTube são caminhos distintos: um item ausente no site pode ser adicionado pelo operador por link. Esse download conserva arquivos parciais para retomada quando a origem permitir e não torna o vídeo pronto antes da validação.

## Experiência integrada

### Integração opcional com Louvor JA Flute — candidato em validação

Exclusiva do projeto `louvorja/flute-app`, não do Louvor JA legado. A preferência
`Enabled` em `louvor-ja-integration.json` é false por padrão, inclusive no JSON
legado. O store compartilhado serializa leitura/modificação/escrita de habilitação
e conexão, preservando os demais campos e substituindo o arquivo atomicamente.
Não há migração SQLite. Habilitar não exige instalação/servidor disponível.

`MainWindow.LouvorJa` só cria View/sessão quando habilitada; desativada não há
monitoramento de processo ou HTTP. Transições invalidam gerações e descartam
recursos sem manter o gate preso durante a espera de prontidão. Desativação
cancela buscas/conexão, oculta o menu e sai do workspace se aberto, preservando
o processo externo e sua música. Nenhum código do projeto externo foi copiado.
O runtime real está em Debug e Release; o simulador não é oferecido no menu.
Ver guia e relatório em `docs/experimento-louvor-ja.md` antes da publicação.

### Fonte secundária do Minuto de Saúde — entrega 1.5.0

`HealthYouTubeConfigurationService` persiste uma configuração independente,
desativada por padrão, em `health_youtube_configuration`: URL validada, ID/nome
do canal verificado, teto 480/720/1080p e revisão. Não altera as fontes do site.
`ChannelVideoService` reutiliza o runner empacotado do fluxo por link, somente
comandos de metadados, sem cookies, login ou atualização automática da ferramenta.

A aba `/videos` tem janela limitada a 100 entradas. Estados de estreia/live são
excluídos; datas e formatos exigem metadados individuais. A ordem newest-first
do canal é conferida com um quinto publicado de fronteira; desordem detectada
expande a inspeção dentro da janela e sinaliza limitação. Erro parcial nunca é
declarado consulta completa. Cache em memória: 15 minutos, até 100 IDs. Cada
processo tem timeout de 90 segundos (cinco minutos para a consulta completa)
e saída de metadados limitada a 16 MiB;
fechar a janela cancela o processo. Não há varredura periódica em segundo plano.

`HealthYouTubeViewModel` apresenta até quatro candidatos por publicação, sem
repor já baixados com vídeos antigos. A janela mantém o rodapé fora da rolagem,
usa o tema compartilhado e gera requests apenas após seleção e confirmação.
O estado `IsBusy` controla painel de busca com progresso indeterminado,
texto de espera, bloqueio de atualizar/confirmar e ocultação dos resultados
anteriores. Ao concluir/falhar, a animação é encerrada e mostra resultados ou
estado vazio, sem inventar porcentagem. Títulos, painéis e botões usam os estilos
compartilhados; os resultados e a ajuda têm rolagem sem deslocar o rodapé.
`LinkedVideoExecutionService` é o executor compartilhado com o fluxo manual:
confere revisão/ID/formato novamente, deduplica globalmente e reutiliza fila,
espaço livre, pausa durante reprodução, `.part`, validação e hash existentes.
O gate de conteúdo só é adquirido na execução, nunca enquanto o usuário escolhe.
Falha crítica de espaço cancela os pendentes do mesmo lote aprovado, não outros
pedidos; falhas comuns ficam visíveis individualmente na fila. Não há substituição
silenciosa por outro vídeo ou formato, recodificação ou download automático.

`library_media.published_date` e `provider_channel_id` são colunas aditivas,
opcionais. Data de uso pode ser nula; publicação não inventa um sábado. A busca
inclui publicação e os detalhes distinguem sua origem. Identidade vinculada é
consultada em qualquer categoria, preservando ID, caminho gerenciado, nome,
histórico e fixação no redownload. Não toca originais externos referenciados.
Ver [validação](validacao-minuto-saude-youtube.md); teste de mídia real/HD ainda
não foi exercitado nesta execução. Consulta/interface aprovadas; publicação
da feature 1.5.0 autorizada pelo operador.

A camada App compartilha tokens e templates em `VisualIdentity.xaml`, com cores
semânticas atualizadas por `SystemThemeService`. `MainWindow` contém navegação,
workspace contextual, escolha de saída e indicadores globais; as ferramentas
estão em `Views`, sem duplicar os serviços de domínio.

`HomeWorkspaceState` guarda apenas estado de interface. Recarregar o catálogo
preserva ferramenta ativa, seleção por ID, programação em memória, consulta
por link, downloads e atualização. Configuração de monitor e regras existentes
continuam nos serviços originais. A revisão visual não exige reconfiguração;
a Biblioteca acrescenta metadados com migração aditiva descrita acima.
Escolhas trimestrais legadas continuam representadas por ausência
de sábados, agora com escolha explícita no formulário.

Downloads, programação, atualização e diagnósticos têm superfícies dedicadas.
A apresentação mantém a ferramenta que abriu sua cena, não a página atual do
operador, e usa fundo escuro de alto contraste independente do tema.

A Biblioteca compartilha shell, monitor, tema, downloads e confirmações. O player
é uma sessão global, não a seleção atual da lista. `LibraryPlaybackService`
atribui ID/título aos importados e valida arquivos antes do replay; o painel
recebe a estratégia de replay sem depender da camada Infrastructure.
Ver [revisão integrada](ux-ui/revisao-integrada.md) e pendências de validação física.

### Rolagem da interface

Listas continuam virtualizadas com reciclagem e unidade em pixels.
`SmoothScroll` interpola somente a roda do mouse por 110 ms usando o relógio
real e os frames do WPF, sem timer permanente, I/O ou consultas ao banco.
Gestos sucessivos acumulam o destino; inverter descarta o destino anterior.
Arraste da barra e teclado interrompem a interpolação e seguem nativos.
Áreas aninhadas não rolam juntas, e o evento de renderização é desligado ao
concluir/descarregar. Animações desativadas no Windows mantêm deslocamento direto.
