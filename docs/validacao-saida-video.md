# Validação: primeira reprodução na tela selecionada

Correção independente, iniciada na tag publicada `v1.6.0`. A versão
`1.6.1` não inclui a Liturgia nem novos recursos da integração Flute.

## Decisões da correção

- Manter o MPV do instalador e hospedar a imagem em uma janela do Sinalo,
  inicialmente oculta. Não trocar o monitor usando o índice interno do MPV.
- Manter até três tentativas para falhas de inicialização. Encerrar com
  mensagem, sem lançar VLC/player padrão se a saída não puder ser verificada.
- Manter a configuração e os dados existentes. Sem monitor disponível,
  não substituir a escolha pelo monitor principal.

## Aceite instalado

Execute fora do culto e com dois monitores em **Estender**. Use um vídeo
local curto com áudio. Não é necessário mudar a biblioteca para outro disco.

1. Configure a saída secundária. Feche e reabra o Sinalo. O primeiro
   quadro e o áudio devem começar na reprodução correta, sem imagem na
   tela do operador. Repita com o Sinalo em cada monitor, incluindo o
   projetor à esquerda da tela principal e monitores com escalas diferentes.
2. Pare, reproduza novamente e troque a saída no seletor entre dois
   vídeos. Teste também pela Biblioteca e pelo painel de reprodução.
3. Pause, retome, busque outro trecho, mude o volume e encerre. A saída
   não deve mudar durante esses controles.
4. Desconecte a saída configurada antes de reproduzir: o app deve avisar,
   sem iniciar áudio ou vídeo. Se desconectar durante a reprodução, a
   janela deve sumir e o áudio deve parar após a detecção, sem abrir
   outro player. Reconecte e tente novamente; reabra a aplicação se a
   lista de telas ainda não tiver sido atualizada.
5. Em uma instalação de teste isolada, simule MPV indisponível e confirme
   que, após as tentativas, o app mostra o erro sem abrir um player
   externo. Não altere os binários de uma estação em uso.
6. Em uma estação de teste com a versão 1.6.0, instale a candidata e
   verifique se a tela salva e o acervo continuam disponíveis.

Resultado esperado: **abrir somente na saída configurada ou avisar e não
tocar**. O teste automatizado consulta as janelas reais do sistema e a
identidade da tela; ele não substitui observar o primeiro quadro no
equipamento afetado nem desconectar fisicamente o projetor.

## Evidência local (05/12/2026)

- Dois monitores em modo estendido estavam disponíveis na sessão de testes.
  Com o mesmo executável do MPV da instalação 1.6.0, o teste automatizado
  verificou a janela real na secundária no primeiro vídeo, alternou a saída
  sem reiniciar o MPV, rejeitou um monitor ausente e verificou o encerramento
  quando a janela foi deslocada para outra saída.
- Suíte Release: 583 testes aprovados; 89,70% de linhas e 78,40% de
  ramificações. Não houve mudança no mínimo exigido.
- O relato não foi reproduzido visualmente na estação afetada. O primeiro
  quadro, diferenças de escala e a desconexão física permanecem itens de
  aceite, mesmo com a verificação automatizada da posição da janela.
- O operador confirmou a abertura direta na tela configurada após fechar
  todos os processos. O caso separado de um processo MPV remanescente no
  teste anterior não foi considerado corrigido por esse resultado.
