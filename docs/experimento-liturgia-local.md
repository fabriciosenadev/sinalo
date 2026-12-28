# Liturgia — experimento local

> Registro histórico do protótipo `a89b9d7`. A candidata local atual o substitui
> pela tela oficial; consulte o [guia da Liturgia](guia-liturgia.md). A evolução
> ainda não foi publicada; as instruções abaixo descrevem somente o protótipo.

Disponível no menu **Liturgia · teste local** somente em Debug. Não faz parte
do instalador publicado e não requer modificar o Flute. A programação de vídeos
da sessão continua separada.

1. Inicie o Sinalo em Debug, abra **Liturgia · teste local** e use **Importar .ja…**.
2. Selecione o dia no menu da janela. O roteiro mantém a ordem indicada na
   seção Geral, inclusive referências que não puderam ser resolvidas.
3. Para um vídeo MP4, carregue a Biblioteca e escolha o cadastro correspondente.
   Para uma música, habilite/conecte a integração Flute antes de abrir a Liturgia,
   ajuste o termo de busca e confirme o resultado. IDs musicais do arquivo não
   são tratados como IDs confirmados do catálogo.
4. Use **Reproduzir selecionado** explicitamente. O Sinalo reproduz o vídeo
   validado da Biblioteca; o Flute toca a música no modo cantado. Encerre uma
   apresentação antes de passar à outra. A janela oferece comandos de parada;
   o player externo pode exigir parada na própria janela.
5. Feche e reabra para conferir a persistência de ordem e vínculos.

É salvo um roteiro de teste por perfil em
`%LocalAppData%\Sinalo\data\liturgia-experimento.json`. Reimportar pede confirmação
antes de substituir o roteiro. Nenhum caminho ou link importado é aberto, nem
há download automático. Slides PPTX, outros arquivos e categorias aparecem
como referências ou separadores, sem execução. O arquivo original permanece
intacto e não é copiado para o repositório. Catálogo nativo e letras sincronizadas
ficam fora deste experimento.
