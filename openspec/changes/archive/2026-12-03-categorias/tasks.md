# Tarefas

## 1. Domínio

- [x] 1.1 Entidade `Categoria` (nome de 2 a 50 caracteres, cor, data de criação) e `IRepositorioCategoria`
- [x] 1.2 `Nota.Categorias` sem repetir; `Atualizar` sem categorias mantém as atuais
- [x] 1.3 `FiltroNotas.CategoriaId`

## 2. Persistência

- [x] 2.1 `MapeadorCategoriaEmOrm` e N:N `NotaCategoria` com cascata nas duas pontas
- [x] 2.2 `RepositorioCategoriaEmOrm` (nome único, seleção por ids, contagem de notas ativas); notas carregadas com as categorias
- [x] 2.3 Migration `AdicionaCategoriasComCor`

## 3. Aplicação

- [x] 3.1 `ServicoCategoria` (cadastrar, editar, cor, excluir, listar em ordem alfabética com contagem)
- [x] 3.2 `ServicoNota` resolve os ids das categorias; `NotaDto` traz as categorias

## 4. Interface

- [x] 4.1 Seção "Categorias" no header
- [x] 4.2 Tela de categorias: caixa "Criar uma categoria…", mural de cartões, paleta, excluir e edição em modal (`_ModalCategoria`), com páginas de cadastro, edição e exclusão sem JavaScript
- [x] 4.3 `_MenuCor` e `_EscolhaCor` em `Shared`, para notas e categorias
- [x] 4.4 Escolha de categorias (`_EscolhaCategorias`) na caixa de criação, no modal e no formulário da nota
- [x] 4.5 Etiquetas no cartão e nos detalhes (`_EtiquetasCategorias`) e filtro `?categoria=` com o X para sair

## 5. Testes e documentação

- [x] 5.1 Testes de domínio, de aplicação e de integração
- [x] 5.2 Verificação no navegador, num banco temporário
- [x] 5.3 PRD, TDD, README e specs
