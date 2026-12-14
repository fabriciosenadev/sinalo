# Teste de ponta a ponta — operador do Sinalo

Revisão: 14/12/2026. Candidata local não publicada; roteiro para execução local.
Objetivo: operar do preparo ao encerramento, não apenas conferir que telas abrem.
Use momento seguro para áudio/projeção. Não faça o primeiro teste durante um culto.

## 0. Preparar a máquina e executar a candidata certa

1. Use o código atual, não o instalador público. No Visual Studio, abra
   `Sinalo.slnx`, escolha `Sinalo.App` como inicialização e execute. Alternativa,
   na pasta `E:\_projetos\_iasd\Sinalo`:

   ```powershell
   dotnet run --project .\src\Sinalo.App\Sinalo.App.csproj --configuration Debug
   ```

2. A versão ainda aparece como 1.6.0 porque não foi feito release/versionamento.
   A presença do menu **Liturgia** e dos botões por resultado identifica esta
   candidata. Feche outra instância do Sinalo antes de iniciar o teste.
3. Separe o `.ja` da igreja, um MP4 local, um link de vídeo curto escolhido por
   você e duas músicas com títulos distintos no catálogo do Flute. Para testar
   instrumental, prepare uma que tenha playback disponível.
4. Preserve seu roteiro antes de substituir: com o app fechado, copie os arquivos
   `liturgia.json`, `liturgia.json.bak` e `liturgia-experimento.json`, se existirem, de
   `%LocalAppData%\Sinalo\data` para uma pasta de segurança. Não apague o banco.
5. Instale/prepare o Louvor JA **Flute**, não Classic/Violin/Piano. Baixe nele o
   acervo musical necessário antes do teste sem internet; listar música não
   garante que seus arquivos já estejam disponíveis offline.

**Esperado:** a candidata abre e nenhuma mídia começa sozinha. Os testes de
instalação/upgrade por instalador ficam pendentes até gerar uma candidata para isso.

## 1. Configurar conexão e saídas

1. Em **Configurações → Integrações**, habilite **Louvor JA Flute** e salve.
2. Na tela **Louvor JA Flute**, abra **Configuração da conexão** se necessário,
   confira executável e porta e salve. Caminho padrão:
   `%LocalAppData%\Programs\Louvor JA\Louvor JA Flute.exe` ou `Louvor JA.exe` na
   mesma pasta (versões anteriores); porta padrão `7071`.
3. Use **Abrir Louvor JA Flute**. No Flute, em **Configurações → Transmissão
   (OBS / vMix)**, ative o servidor usando Localhost e a mesma porta. Ao fechar
   e abrir o Flute, pode ser necessário ativar o servidor novamente.
4. Aguarde “servidor acessível”; use Reconectar se necessário. Isso não confirma
   que o catálogo ou a abertura de músicas funcionam.
5. Configure a tela de projeção de música **no Flute**. Configure a tela de
   vídeos/cronômetros/sorteio **no Sinalo**. São saídas independentes.

**Esperado:** conexão pronta sem tocar música. Se não conectar, conferir servidor,
porta e edição do programa antes de continuar.

## 1A. Testar a Liturgia manual com o Flute 2.1.6

1. Se o Flute mudou de pasta, selecione o executável instalado e use **Salvar
   caminho e porta**. Não restaure o padrão se seu caminho personalizado funciona.
2. Com o Flute fechado ou com o servidor desligado, abra **Liturgia** e adicione
   **Música no Flute** com título e observação, sem vínculo. Salve e selecione o
   item. Use **Abrir Flute para operação manual**. O Flute deve abrir (ou já estar
   aberto), mas não tocar e não marcar ou avançar o item.
3. Procure e projete o hino pelo próprio Flute. Encerre-o antes de abrir um
   vídeo ou ferramenta na Liturgia. Com servidor desligado e Flute aberto, confira
   se cancelar a confirmação impede a ação e se confirmar a saída livre permite
   uma tentativa. A confirmação não deve valer para a próxima ação.
4. Feche e reabra o Sinalo. Confira o item manual e um vínculo antigo no roteiro.
   Com o servidor ativo, inicie uma música no próprio Flute e veja se o Sinalo
   mostra seu estado e volume; se a API não informar volume válido, só o controle
   de volume deve ficar desabilitado.

A [falha no catálogo remoto da 2.1.6](https://github.com/louvorja/flute-app/issues/2)
não impede o teste manual. Para declarar sucesso nos testes de busca/abertura
remotas abaixo, use uma versão do Flute com esse fluxo funcional.

## 2. Buscar e abrir música pelo Sinalo — ponto 2 corrigido

“Abrir vídeo” neste pedido significa **abrir música e sua projeção no Flute**.
Não existe um requisito adicional de MP4 ou alteração do Flute.

1. Pesquise pelo nome/número/trecho e aguarde o fim da busca. Só selecionar um
   resultado não deve tocar. Enter na pesquisa apenas consulta.
2. Escolha **Cantado** no modo de abertura. Clique **Reproduzir no Flute** no
   resultado desejado. Também existe o botão da música selecionada abaixo da lista.
3. Confirme áudio, letra/projeção e o título no painel **Em execução**. Pesquise
   outra música: o painel deve continuar acompanhando a que está tocando.
4. Clique no botão de outro resultado. Cancele a confirmação: a música anterior
   deve continuar. Repita e confirme: o Flute deve abrir a música do botão clicado,
   não outra que estava selecionada. Não há transferência de arquivo pelo Sinalo;
   o comando usa ID/modo e o Flute resolve o conteúdo.
5. Durante a abertura, tente clicar repetidamente: os botões ficam indisponíveis
   enquanto o pedido é conferido, sem duas aberturas. Depois devem voltar.
6. Teste pausar/continuar, slides anterior/próximo e volume solicitado + Aplicar.
   Encerre explicitamente no painel ao concluir.
7. Repita em **Instrumental**, com música que declare esse recurso. Para outra
   sem instrumental, o botão fica desabilitado, sem substituir por cantado.
8. Repita em **Sem áudio** (somente letra). Deve exibir letra sem iniciar áudio; o botão muda
   para **Exibir letra no Flute**. Estado pausado/sem áudio pode ser ambíguo no
   protocolo: confirme a projeção e o som no Flute, não apenas a mensagem HTTP.

**Esperado:** música certa, modo escolhido, controles sempre acessíveis. Mensagem
de “recebido, não confirmado” não conta como sucesso: conferir o Flute antes de
repetir. Títulos iguais limitam a confirmação de identidade; use títulos distintos
neste teste. Não usar loop de cliques para tentar vencer erro.

## 3. Preparar e editar a Liturgia — pontos 1 e 4

1. Encerre as mídias. Abra **Liturgia → Importar .ja…** e escolha seu arquivo.
   Leia a confirmação se houver roteiro existente. Confira dias e ordem.
2. Para o vídeo, selecione a ocorrência → **Editar / vincular** → carregar
   Biblioteca → escolher MP4 → **Salvar item**.
3. Para a música, selecione a ocorrência → **Editar / vincular** → digite no
   campo de busca com o Flute conectado. Confira a busca automática e o atalho
   Enter. Clique **Vincular ao roteiro** no resultado correto → **Salvar item**.
   A música não deve tocar. Um ID do
   arquivo importado não deve ligar uma música diferente automaticamente.
4. Adicione nota/separador; adicione outra ocorrência do mesmo vídeo ou música.
   Suba/desça uma e remova só a repetição. Confira que o arquivo e o cadastro
   continuam na Biblioteca, e que o `.ja` original não foi modificado.
5. Edite sem salvar e tente trocar dia/tela: teste Salvar, Descartar e Continuar
   editando. Em janela pequena, Salvar/Cancelar continuam visíveis no rodapé.
6. Se desejar testar **Novo roteiro**, faça isso após preservar o roteiro atual:
   a confirmação substitui só o roteiro local. Adicione a um dia vazio, remova
   o último item e inclua novamente.
7. Feche/reabra o Sinalo. Confira ordem, títulos e vínculos, sem execução automática.

**Esperado:** edição persistente e reversão de rascunho sem perda silenciosa.
Um item “vinculado” ainda exige disponibilidade real da mídia ao reproduzir.

## 4. Operar o roteiro — pontos 1 e 5

1. Use **Usar como atual** e **Próximo/Anterior item**, incluindo notas e
   separadores. O marcador muda, mas não deve tocar, projetar ou sortear nada.
2. Selecione vídeo vinculado → **Reproduzir / abrir ferramenta**. Confira saída
   do Sinalo e painel global. Encerre o vídeo antes do recurso seguinte.
3. Selecione música vinculada e execute. Neste fluxo inicial da Liturgia, a
   música abre no modo cantado; os três modos são validados na tela Flute acima.
   Confira projeção do Flute e encerre pelo painel na aba **Em operação**.
4. Adicione um **Cronômetro**, prepare duração/formato e salve. Abra-o pelo roteiro:
   isso só mostra controles. Com tudo parado, use **Aplicar configuração do item
   aberto** e só depois Iniciar. Teste pausa, retomada, parada/zero e projeção.
5. Feche a projeção: isso não promete parar a contagem. Reabra controles de um
   cronômetro em andamento: ele não deve zerar só por abrir a tela.
6. Repita com **Cronômetro de Culto**: duração/hora futura, alertas, ligar, ajustes,
   tocar/pausar/continuar/parar áudio. **Desligar** deve parar contagem e áudio.
7. Adicione **Sorteio**, abra controles, prepare nomes/números e só então Sortear.
   Confira uma rodada por ação, sem repetição fora da regra. Teste confirmação
   de reiniciar/limpar. Participantes/resultados não são salvos no roteiro.

**Esperado:** as sessões são as mesmas das telas individuais, não cópias. Fim de
vídeo/cronômetro/sorteio não começa outro item. Trocar seleção não troca o recurso
ativo. Não aplicar preset sobre ferramenta ou mídia ativa.

## 5. Baixar e reproduzir vídeo por link — ponto 3

1. Encerre recursos ativos. Em **Vídeo por link**, consulte o link escolhido,
   escolha qualidade, destino e data quando aplicável; adicione à fila.
2. Acompanhe em Downloads: aguardando/baixando/validando não é pronto.
3. Ao concluir, use **Ver na biblioteca**: deve localizar o cadastro, inclusive
   se havia filtro ou outra página aberta. Confira categoria e título.
4. Use **Reproduzir agora** no pedido concluído ou no resumo do último vídeo
   disponível. O arquivo deve tocar só pelo clique, nunca ao terminar o download.
5. Consulte novamente um já pronto: use os atalhos sem novo download indevido.
   Se houver acesso a outro arquivo com outra categoria, confira o ID/destino
   correto pela Biblioteca. Renomear/transferir não deve abrir outro vídeo.

**Esperado:** atalhos ligados à mídia certa, validação e controle global mantidos.
O resumo de concluído é separado do link que você está consultando agora.

## 6. Falhas, modo offline e encerramento

- Com música ativa, desligue o servidor/feche o Flute: o Sinalo deve informar
  perda de controle. Desconexão não garante parada; encerre nele se necessário.
  Reabra, ative o servidor e reconecte: não deve repetir a música automaticamente.
- Tente iniciar outro recurso conflitante: receber orientação, sem matar processo
  ou substituir mídia silenciosamente. Para prosseguir, encerre/pare o anterior.
- Com os arquivos já preparados, desconecte a internet (sem desligar a rede local
  necessária ao seu ambiente) e repita vídeo local e música com acervo do Flute.
  Um download/consulta online não deve ser esperado funcionar sem internet.
- Desconecte o projetor antes de abrir nova apresentação: conferir orientação
  de saída indisponível. Teste Esc/Alt+F4, tema claro/escuro, DPI 150%, janela
  compacta, teclado, roda e arraste da barra.
- Feche com rascunho aberto e confira a decisão de salvar/descartar/cancelar.
  Depois reabra e verifique que nada toca sozinho. Não simule disco cheio ou
  corrompa arquivos no perfil de uso da igreja.

## 7. Como registrar o aceite

Para cada etapa, anote **passou/falhou**, título do item, modo, mensagem exibida,
versão do Flute, saída escolhida e, em falha visual, uma captura. Não inclua
dados pessoais desnecessários. Teste primeiro na máquina de desenvolvimento,
depois na candidata instalada e por fim no HD/projetor da igreja.

Os testes automatizados não constituem esse aceite. O [relatório da candidata](validacao-liturgia-integrada.md)
registra o que já foi executado e os testes instalados/físicos ainda pendentes.
