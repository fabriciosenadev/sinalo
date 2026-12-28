# Validar navegação compacta — versão 1.7.0 em preparação

Branch: feature/clipboard-video-suggestion. Sem Liturgia. O commit 0fc30a5 de
sugestão/consulta automática e o 1151ec7 de navegação foram preservados.
Preparação conjunta da 1.7.0 autorizada após o aceite manual; publicação pendente.

Abra PowerShell no checkout desta candidata:

```powershell
cd C:\Users\fabri\.codex\worktrees\sinalo-clipboard\Sinalo
dotnet run --project src/Sinalo.App/Sinalo.App.csproj --configuration Release
```

## Fluxos principais

1. Confira Biblioteca e Programação desta sessão no topo da lateral. Expanda
   Programas de vídeo, Minhas categorias e Ferramentas; role os grupos e confirme
   que os dois acessos fixos não saem da tela.
2. Em um perfil sem preferência, Programas começa aberto, demais recolhidos.
   Abra vários grupos, feche o aplicativo e reabra: expansão deve ser preservada.
   Nenhum grupo deve iniciar reprodução, busca, download ou Flute ao expandir.
3. Navegue nos três programas, nas ferramentas e em uma categoria. Confira
   seleção única e grupo aberto. Recolha o grupo ativo: seu cabeçalho indica
   ativo/ativa e não reabre só porque a lista foi atualizada.
4. Sem categorias, expanda Minhas categorias: aviso de lista vazia e Criar /
   gerenciar categorias continuam disponíveis. Crie/renomeie/exclua apenas uma
   categoria de teste vazia. Categoria com exclusão pendente mantém esse aviso.
5. Abra Programação desta sessão e feche: a página anterior permanece selecionada.
6. Habilite/desabilite Flute nas Configurações: Integrações deve aparecer/sumir
   sem deixar um grupo vazio. Isso preserva os caminhos personalizados existentes.

## Adicionar vídeo

1. Use Adicionar vídeo no cabeçalho a partir de um programa ou categoria.
   Confira o destino sugerido. Cole URL válida: a consulta começa automaticamente;
   download só depois de escolher a qualidade e confirmar Adicionar à fila.
2. Com um rascunho já preparado, abra outro programa e use Adicionar vídeo.
   Cancelar a confirmação deve preservar página e rascunho. Confirmar muda só
   a categoria, mantendo link, consulta e qualidade; pedidos enfileirados não mudam.
3. Na Biblioteca geral/ferramenta, Adicionar vídeo mantém o destino válido já
   escolhido; sem escolha válida, é necessário selecionar uma categoria.
4. Teste a sugestão de clipboard aprovada anteriormente, inclusive com grupos
   recolhidos. Aceitar ainda abre a mesma tela, consulta o link e permite escolher
   qualquer destino válido.
5. Edite metadados na Biblioteca antes de navegar; confirme salvar/descartar/
   continuar editando. Navegação cancelada não deve perder a edição.

## Visual

- Claro, escuro e tema do Windows; escalas 100%, 125% e 150%.
- Janela compacta e maximizada; player ativo e parado.
- Nomes completos, botões de tamanho consistente, foco por teclado, Tab/Enter/
  Espaço nos grupos e rolagem suave sem deslocar os acessos fixos.
- O botão do cabeçalho informa que é vídeo por link. Importação local continua
  na Biblioteca; nenhuma mídia/categoria é migrada pela mudança visual.

Preferência: %LocalAppData%/Sinalo/data/navigation-preferences.json. Não editar
ou apagar configurações reais para testar falhas; testes automatizados usam
diretórios isolados. Aceite manual aprovado; publicação depende de autorização.

## Resultado automatizado

- Suíte completa final: 644 testes aprovados, sem falhas ou ignorados.
- Cobertura total na preparação da 1.7.0: 89,79% de linhas e 78,81% de branches.
- Testes direcionados de navegação, categorias e layout passaram; imagens de
  claro/escuro e escala maior foram geradas e revisadas.
- Corrigidos os rótulos de exclusão pendente e a altura de 40 px da ação global.
- Uma execução intermediária abortou no runtime do host WPF. A repetição final
  concluiu normalmente e gerou o relatório de cobertura, sem reduzir critérios.
- Teste manual aprovado pelo operador em 28/12/2026. Navegação registrada no
  commit 1151ec7; preparação da feature 1.7.0 autorizada. Publicação não realizada.
