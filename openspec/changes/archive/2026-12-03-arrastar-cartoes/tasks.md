# Tarefas

## 1. Domínio e persistência

- [x] 1.1 `Nota.Posicao` e `Categoria.Posicao`, com `DefinirPosicao`
- [x] 1.2 `OrdenacaoNotas.Personalizada` no `FiltroNotas` (posição; no empate, a mais recente)
- [x] 1.3 `OrdemManual.Reordenar` (troca só entre as posições dos cartões enviados)
- [x] 1.4 Migration `AdicionaOrdemManual`

## 2. Aplicação

- [x] 2.1 `ServicoNota.ReordenarAsync` e `ServicoCategoria.ReordenarAsync`
- [x] 2.2 Categorias listadas pela posição (no empate, o nome); novas no fim

## 3. Interface

- [x] 3.1 Rotas `POST /notas/reordenar` e `/categorias/reordenar`
- [x] 3.2 Opção "Personalizada" no seletor; murais com `data-ordenavel`
- [x] 3.3 `site.js`: arrastar com mouse, toque e teclado; fantasma, animação e salvamento

## 4. Testes e documentos

- [x] 4.1 Testes de domínio, aplicação e integração
- [x] 4.2 Verificação no navegador (mouse, teclado e toque)
- [x] 4.3 PRD, TDD, README e specs
