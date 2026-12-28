# Liturgia — guia do operador (candidata local)

Esta evolução da Liturgia ainda não foi publicada.
A candidata inclui Liturgia em Debug e Release, sem exigir Visual Studio no
produto final. Instalação e aceite na igreja ainda precisam de teste manual.

## Preparar o roteiro

Abra **Liturgia** na navegação. Escolha **Novo roteiro** para criar sem arquivo,
ou **Importar .ja…** para ler a liturgia existente. Importar substitui o roteiro
e seus vínculos após confirmação, sem alterar o `.ja` original ou apagar mídias.
Existe um roteiro por perfil, com os dias da semana, não uma agenda por data.

Use **Adicionar item**, escolha o tipo e preencha o título. Para vídeo, carregue
a Biblioteca e selecione um cadastro. Para música, habilite a integração em
Configurações e conecte o **Louvor JA Flute**. A busca funciona como na tela
do Flute: digite o nome, número do hino ou trecho da letra; Enter ou **Pesquisar**
consulta imediatamente. No resultado, clique **Vincular ao roteiro**.
Selecionar a linha não vincula nem toca, e mudar a busca não desfaz a música
já escolhida no rascunho. Confira o vínculo e use **Salvar item**.
Os números importados do `.ja` não são associados automaticamente a músicas.
Anotações e separadores são texto para o operador, não comandos de projeção.

Se a busca não estiver disponível, selecione **Música no Flute**, preencha o
título e salve sem vincular. Se já houver um vínculo, editar o título ou a
observação o preserva; só escolher outro resultado troca a música vinculada.

**Salvar item** confirma a inclusão/vinculação/edição. **Cancelar edição**
descarta o rascunho. Ao navegar com rascunho, escolha Salvar, Descartar ou
Continuar editando. O formulário tem rolagem própria; os botões ficam fixos.
Editar título/observação não renomeia o arquivo nem a música do catálogo.

Selecione uma ocorrência e use **Subir/Descer** para ordenar. **Remover item**
retira somente essa ocorrência: não apaga vídeo, música ou outras repetições.
Editar/remover enquanto uma mídia toca não a interrompe. Controle o vídeo
ativo pelo painel global e a música pelos controles do Flute.

## Usar durante o culto

- Selecionar um item mostra seus detalhes, mas não inicia nada.
- **Usar como atual**, **Anterior item** e **Próximo item** só movem o marcador.
- **Reproduzir / abrir ferramenta** inicia o vídeo/música solicitado ou abre
  os controles de uma ferramenta na aba **Em operação**.
- **Abrir Flute para operação manual** vale para músicas com ou sem vínculo.
  Com a integração habilitada e o executável salvo, abre o Flute se estiver
  fechado, sem esperar o servidor. Procure e inicie a música nele. Esse botão
  não confirma reprodução, não marca o item atual e não avança o roteiro.
- Encerre o som e a projeção no Flute antes de voltar à saída do Sinalo. Na
  Liturgia, se não for possível consultar a saída, confirme que ela está livre
  para aquela ação. Se houver apresentação ativa confirmada, o bloqueio permanece.
- Abrir ferramenta não inicia cronômetro nem sorteia ninguém. Use **Aplicar
  configuração do item aberto** com a ferramenta parada, depois inicie nos
  controles compartilhados. Presets não substituem uma sessão ativa.
- Cronômetro, Cronômetro de Culto e Sorteio são as mesmas sessões das telas
  individuais. Duas ocorrências não criam dois cronômetros simultâneos.
- O sorteio utiliza os participantes da sessão atual. Participantes/resultados
  não são salvos no roteiro. Prepare-os novamente quando necessário.
- **Fechar projeção** não para a contagem. No Cronômetro de Culto, **Desligar**
  para contagem e áudio; **Parar áudio** interrompe somente o player de avisos.
- Encerre um recurso conflitante antes de iniciar outro. O Sinalo não fecha
  o Flute nem substitui ferramentas automaticamente. Fim de vídeo ou contagem
  não inicia o próximo item. Reiniciar o app também não inicia nada.

O vídeo usa a tela selecionada no Sinalo. A música e seus slides usam a saída
configurada no Flute. Perder a conexão não significa que a música parou:
reconecte ou encerre diretamente no Flute. “Abrir vídeo” na conversa com o operador
significava abrir música/projeção; o contrato musical existente atende esse fluxo.
A busca e a abertura remotas no Flute 2.1.6 podem falhar por um problema no
catálogo do Flute. Use a operação manual enquanto aguarda a
[correção no Flute](https://github.com/louvorja/flute-app/issues/2).

## Vídeos por link

Consulte o link, escolha qualidade/destino e adicione à fila como antes. Após a
validação, use **Reproduzir agora** ou **Ver na biblioteca**, em Downloads ou no
resumo do último vídeo disponível na tela de link. Concluir não toca o vídeo.
Um vídeo já cadastrado pode oferecer os mesmos atalhos sem novo download.
Abrir na Biblioteca limpa filtros para localizar o cadastro por ID, mesmo fora
da primeira página. Mídia apagada/inválida não é aberta pelo arquivo temporário.

## Dados e disponibilidade

O roteiro fica em `%LocalAppData%\Sinalo\data\liturgia.json`; a última versão
válida é preservada em `.bak` ao substituir. Quando só existe o experimental,
ele é migrado sem ser apagado. Definitivo existente tem precedência; versão
desconhecida/corrupção bloqueia escrita para preservar os dados. Corrija/restaure
o arquivo com suporte e reabra, sem apagar dados por tentativa.

Vídeo vinculado não significa arquivo garantido: o serviço valida ao reproduzir.
Fixe na Biblioteca o que precisa proteger da limpeza. Flute fechado não impede
editar títulos/observações de vínculos existentes, criar itens manuais ou usar
vídeo local; buscas remotas de música requerem conexão. Prepare o acervo no Flute antes de
ficar sem internet. Não há download automático ao abrir ou importar Liturgia.
