# Liturgia — guia do operador (candidata local)

Esta evolução ainda não foi publicada. A versão pública continua sendo 1.6.0.
A candidata inclui Liturgia em Debug e Release, sem exigir Visual Studio no
produto final. Instalação e aceite na igreja ainda precisam de teste manual.

## Preparar o roteiro

Abra **Liturgia** na navegação. Escolha **Novo roteiro** para criar sem arquivo,
ou **Importar .ja…** para ler a liturgia existente. Importar substitui o roteiro
e seus vínculos após confirmação, sem alterar o `.ja` original ou apagar mídias.
Existe um roteiro por perfil, com os dias da semana, não uma agenda por data.

Use **Adicionar item**, escolha o tipo e preencha o título. Para vídeo, carregue
a Biblioteca e selecione um cadastro. Para música, habilite a integração em
Configurações e conecte o **Louvor JA Flute**, pesquise e confirme o resultado.
Os números importados do `.ja` não são associados automaticamente a músicas.
Anotações e separadores são texto para o operador, não comandos de projeção.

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
Não é necessário modificar o Flute para esse uso.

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
editar títulos/observações de vínculos existentes ou usar vídeo local; novas
buscas de música requerem conexão. Prepare o acervo musical no Flute antes de
ficar sem internet. Não há download automático ao abrir ou importar Liturgia.
