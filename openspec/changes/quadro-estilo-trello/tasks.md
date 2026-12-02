# Tarefas

## 1. Domínio

- [x] 1.1 `Nota`: título ou descrição obrigatório (mensagem "Informe um título ou uma descrição."), sem mínimo de caracteres, e `PosicaoSemCategoria` (ticks). Atualizar `NotaTestes` e verificar com `dotnet test --filter NotaTestes`
- [x] 1.2 `Nota.MoverEntreCategorias`, com testes de domínio: entre colunas, destino onde já está, para e de "Sem categoria", recusas. Verificar com `dotnet test --filter NotaTestes`
- [x] 1.3 `Categoria`: título opcional e `Posicao` (ticks). Nova classe `NotaCategoria` (`Posicao` em ticks) e `OrdenacaoNotas.Manual` (no `FiltroNotas`, ordena por data). Atualizar `CategoriaTestes` e `FiltroNotasTestes` e verificar com `dotnet test tests/NoteKeeper.Dominio.Testes`

## 2. Persistência

- [x] 2.1 Mapear `UsingEntity<NotaCategoria>` com `Posicao`, as novas colunas e o índice filtrado. Verificar com `dotnet build`
- [x] 2.2 Migration `AdicionaOrganizacaoDoQuadro`, com preenchimento por `ROW_NUMBER()`. Verificar com `dotnet ef migrations script` que o SQL contém as três colunas, o `UPDATE` e o índice filtrado
- [x] 2.3 Repositórios:
  - `IRepositorioNota.SelecionarPosicoesAsync` e `DefinirOrdemAsync`, considerando vínculos ainda não salvos;
  - categorias ordenadas por `Posicao`;
  - `IRepositorioCategoria.DefinirOrdemAsync`.

  Testes de integração: posições persistidas, nota nova no fim, várias categorias sem título. Verificar com `dotnet test tests/NoteKeeper.Infraestrutura.Testes`

## 3. Aplicação

- [x] 3.1 `ServicoCategoria`: título opcional, duplicidade só com título e `ReordenarAsync`. Atualizar `ServicoCategoriaTestes` e os fakes, e verificar com `dotnet test --filter ServicoCategoriaTestes`
- [x] 3.2 `ServicoNota.MoverAsync` (`MoverNotaDto`) e `SelecionarQuadroAsync` (`QuadroDto`/`ColunaDto`). Testes de reordenar, mover, nota inexistente, nota arquivada, categoria inexistente e montagem das colunas na ordem manual e por prioridade. Verificar com `dotnet test tests/NoteKeeper.Aplicacao.Testes`

## 4. Web: rotas e formulários

- [x] 4.1 View models sem `[Required]` no título, com a validação "título ou descrição" na nota, e extensões `NomeExibicao`/`TituloExibicao` aplicadas nas views existentes (detalhes, exclusão, etiquetas, categorias, avisos). Verificar com `dotnet build` e abrindo uma nota sem título
- [x] 4.2 Rotas:
  - `POST /notas/mover` (JSON) e `POST /notas/mover-para/{id}` (formulário);
  - `POST /categorias/reordenar` (JSON);
  - `urlRetorno` local em cadastrar nota, cadastrar categoria e editar categoria.

  `ListagemNotasViewModel` com ordenação padrão `Manual` no quadro e meta antiforgery no layout. Verificar por HTTP: 204 ao mover, 404 com nota inexistente e 400 com categoria inexistente ou sem antiforgery

## 5. Web: quadro, prioridade e barra lateral

- [x] 5.1 Views do quadro (`_Quadro`, `_Coluna`, `_CartaoQuadro`), com cabeçalho editável, menu da coluna, "+ Adicionar nota", "+ Adicionar coluna" e o menu do cartão com "Mover para…" e arquivar. Index passa a usar o quadro; Arquivadas continua com `_Listagem`. Verificar sem JavaScript que criar nota na coluna, criar ou renomear coluna e "Mover para…" funcionam
- [x] 5.2 Prioridade por bolinhas (vermelho, laranja, verde) em `_EscolhaPrioridade` e cores novas no CSS. Verificar visualmente na caixa, no "+ Adicionar nota" e na edição
- [x] 5.3 CSS do quadro: colunas, cartões com faixa de prioridade, rolagem horizontal com snap no celular, fantasma, inclinação e coluna de destino destacada. Verificar com capturas em 1280 e 360 px, sem rolagem horizontal da página
- [x] 5.4 SortableJS local e `quadro.js`: arrastar cartões e colunas, `sort: false` fora da ordem manual, `fetch` com antiforgery, recarga do quadro, reversão e aviso em caso de erro. Verificar com puppeteer: reordenar, mover entre colunas, mover para "Sem categoria", recarregar e conferir a ordem
- [x] 5.5 Barra lateral reorganizada (grupos, ícones, contadores, "+ Nova coluna"), recolhendo para ícones. Verificar em 1280 px aberta e recolhida (preferência mantida ao recarregar) e a gaveta em 360 px

## 6. Documentação e verificação final

- [x] 6.1 Atualizar o PRD (regras de negócio: título ou descrição, categoria sem nome, ordem manual; funcionalidades: mover, quadro; cores) e o TDD (junção explícita, posições em ticks, rotas JSON, SortableJS). Verificar que nenhum dos dois menciona prioridade média amarela ou título obrigatório
- [x] 6.2 `dotnet build` sem avisos e `dotnet test` completo passando
- [x] 6.3 Verificação manual com puppeteer contra um banco temporário (apagado no fim): teclado e foco visível, contraste AA, nota sem título, nota vazia recusada, celular em 360 px
- [x] 6.4 Commit em português, push da branch, merge `--no-ff` no `main` e push. Verificar com `git log --oneline -3`

## Acompanhamento do fluxo

- Arquivar a change com `/openspec-archive-change` depois do merge.
