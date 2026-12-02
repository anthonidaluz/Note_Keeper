# Tarefas

## 1. Regras de nota e remoção das categorias

- [x] 1.1 Nota com título opcional e a regra "título ou descrição" (domínio, aplicação, view models, testes)
- [x] 1.2 Remover o módulo de categorias (domínio, aplicação, infraestrutura, WebApp, testes) e o filtro por categoria
- [x] 1.3 Migration `RemoveCategorias`, que apaga as tabelas `NotaCategoria` e `Categorias`

## 2. Tema escuro

- [x] 2.1 Tokens escuros em `site.css`, `data-bs-theme="dark"` no layout e `theme-color`
- [x] 2.2 Trocar as cores fixas (sombras, foco, avisos, botão de perigo) por tokens

## 3. Header no lugar da barra lateral

- [x] 3.1 `_Layout` sem barra lateral; header com a marca e as seções
- [x] 3.2 Remover a `BarraLateralViewComponent` e a busca do header
- [x] 3.3 Remover o CSS e o JavaScript da barra lateral
- [x] 3.4 Cartão abre direto a edição (com `urlRetorno`) e a edição ganha "Excluir"
- [x] 3.5 Favicon "R" (`favicon.svg` e `favicon.ico`) e prioridade média em azul

## 4. Verificação e documentação

- [x] 4.1 Build sem avisos e todos os testes passando
- [x] 4.2 Verificação visual (1280 e 360 px, teclado, contraste) num banco temporário
- [x] 4.3 Atualizar PRD, TDD, README e o contexto do OpenSpec
