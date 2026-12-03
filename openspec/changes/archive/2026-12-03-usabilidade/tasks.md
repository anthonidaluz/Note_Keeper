# Tarefas

## 1. Domínio e persistência

- [x] 1.1 `Nota.Fixada` e `DefinirFixacao` (recusa nota arquivada); arquivar desafixa
- [x] 1.2 Coluna `Fixada` e migration `AdicionaNotaFixada`
- [x] 1.3 `IRepositorioCategoria.SelecionarNotasRecentesPorCategoriaAsync` e `ResumoNota`

## 2. Aplicação

- [x] 2.1 `ServicoNota.FixarAsync` / `DesafixarAsync`; `NotaDto.Fixada`
- [x] 2.2 `CategoriaDto.NotasRecentes` (até 3 notas ativas)

## 3. Interface

- [x] 3.1 Rotas `/notas/fixar/{id}` e `/notas/desafixar/{id}`; arquivar, desarquivar e excluir respondem `204` pelo JavaScript
- [x] 3.2 Criar e editar sem `TempData`
- [x] 3.3 `_Cartao` com alfinete e `data-id`; `_Listagem` com linha de categorias, seções "Fixadas"/"Outras" e trecho `data-mural`
- [x] 3.4 `site.js`: `atualizarMural`, ações com "Desfazer", modal salva sem recarregar
- [x] 3.5 CSS: caixa sem piscar, rodapé por cima do cartão, quadradinho da categoria, header, prévia da categoria

## 4. Testes e documentos

- [x] 4.1 Testes de domínio, aplicação e integração da fixação e das notas recentes
- [x] 4.2 Verificação no navegador (Chrome sem interface)
- [x] 4.3 PRD, TDD e specs
