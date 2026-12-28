# Sugestão de vídeo copiado — versão 1.7.0 em preparação

Abra a solução da branch feature/clipboard-video-suggestion, não o checkout
antigo da main. Não exige Flute nem Liturgia. Publicação da 1.7.0 pendente.

Para executar sem instalar, abra PowerShell nesta pasta e use:

```powershell
dotnet run --project src/Sinalo.App/Sinalo.App.csproj --configuration Release
```

1. Inicie sem habilitar a opção. Copie um link e volte: nenhum aviso.
2. Em Configurações → Vídeos por link, habilite “Sugerir vídeos copiados ao
   voltar ao Sinalo” e salve. Cancelar/descartar não aplica.
3. Fora do app, copie um link de vídeo HTTPS do YouTube e volte.
   O aviso não deve abrir página, consultar metadados nem baixar.
4. Aceite. Confira o link preenchido na tela Vídeo por link: a consulta começa
   sozinha após uma breve pausa. Colar diretamente no campo deve fazer o mesmo.
   Selecione uma categoria de sistema ou personalizada, escolha qualidade
   e só então confirme o download pelo fluxo manual existente.
5. Copie outro vídeo com um rascunho já preenchido: cancelar a substituição
   deve preservar o rascunho; aceitar não altera downloads já enfileirados.
6. Copie novamente o mesmo vídeo (inclusive link curto/longo): não repetir
   aviso nessa sessão. Reiniciar o app permite nova sugestão.
7. Ignore ou desative pelo aviso. Ao desativar, reinicie e confirme que a opção
   continua desligada. Verifique também cancelamento e salvamento nas Configurações.
8. Com apresentação/reprodução/cronômetro ativo ou diálogo aberto, não mostrar aviso.
   Depois de encerrar, saia e volte para verificar outro link.
9. Texto comum, canal, playlist sem vídeo, host parecido e múltiplos links:
   nenhum aviso. Sem internet, a detecção funciona; a consulta ao preencher o campo
   informa falha e permite Consultar novamente. Não iniciar download.
10. Conferir claro/escuro/Windows, escala 125%/150%, janela compacta e teclado.

11. Cole um link e troque rapidamente por outro: só o resultado do último deve
    permanecer. Limpe o campo ou saia da tela durante a consulta: ela deve ser
    cancelada. Voltar com informações já prontas não consulta novamente.

Preferência por perfil: %LocalAppData%/Sinalo/data/clipboard-suggestions.json.
Não registra o conteúdo copiado em disco ou em logs.
O Windows/WPF pode materializar o texto antes de rejeitar texto maior que o limite.

## Validação automatizada da candidata

- Suíte completa após o incremento de consulta automática: 634 testes aprovados;
  cobertura total de 89,61% de linhas e 78,38% de branches. Os testes não usam
  o clipboard real nem baixam vídeos.
- Regressão corrigida durante o desenvolvimento: margem do shell em escala 150%;
  testes de layout da Biblioteca e do player voltaram a passar sem reduzir critérios.
- Testes de operação: ligar/desligar, persistir/recarregar, falha de gravação,
  host inválido, texto extenso, ID repetido, troca de clipboard, seleção de destino,
  rascunho com confirmação/cancelamento e salvar/descartar Configurações.
- O operador aprovou o teste manual da sugestão e da consulta automática.
  Preparação conjunta da versão 1.7.0 autorizada, incluindo navegação compacta.
- Os 30 testes direcionados de sugestão/consulta automática também passaram.
