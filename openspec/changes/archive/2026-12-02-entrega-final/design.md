# Design

## Contexto

O `main` volta ao fim da fase 5, a interface do MVP. Esta change traz numa só feature o que ficou das experiências de interface pós-MVP: caixa de criação central, mural em alvenaria, prioridade por cor, nota só com descrição e categoria sem nome. Em cima disso, troca a barra lateral por um header e o tema claro por um tema escuro.

## Objetivos / Não objetivos

**Objetivos:**
- Ficar perto do Google Keep (caixa de criação, mural de cartões, tema escuro), só que mais limpo: sem barra lateral, com a navegação no header.
- Manter tudo funcionando sem JavaScript.
- Contraste AA, foco visível, conforto a partir de 360 px.

**Não objetivos:**
- Quadro em colunas, arrastar e soltar, ordem manual (já experimentados e descartados).
- Alternar entre tema claro e escuro.
- Cores por nota, lembretes, imagens e outros recursos do Keep fora do PRD.

## Decisões

### Tema escuro por tokens

Os tokens de `:root` em `site.css` passam a ser escuros e o `<html>` recebe `data-bs-theme="dark"`, para os controles do Bootstrap 5.3 (campos, selects, checkboxes, botão de fechar) seguirem o tema. O `site.css` é carregado depois do Bootstrap e sobrescreve as variáveis `--bs-*`.

| Token | Valor | Uso |
|---|---|---|
| `--fundo` | `#1e1f22` | página e header |
| `--superficie` | `#28292d` | cartões, caixa de criação, formulários |
| `--superficie-suave` | `#313236` | hover, chips, busca |
| `--linha` / `--linha-forte` | `#3a3b40` / `#55575d` | bordas |
| `--texto` / `--texto-suave` / `--texto-fraco` | `#e8eaed` / `#bdc1c6` / `#9aa0a6` | texto (todos AA sobre as superfícies) |
| `--acao` | `#c58af9` | roxo: botão principal (texto escuro), links, foco |
| `--acao-fundo` | `#3a2a4d` | chip e seção selecionados |
| prioridade | `#f28b82` / `#8ab4f8` / `#81c995` | vermelho, azul e verde claros, legíveis no escuro |

Alternativa descartada: só o fundo escuro com cartões brancos (o usuário escolheu o tema escuro completo).

### Header numa linha só

- Uma única linha `sticky`, centralizada: a marca e as seções Notas e Arquivadas como pílulas `.chip` (2,25rem com borda; a atual em roxo, com `aria-current`). Em telas estreitas, a marca vira só o ponto roxo e as seções viram ícones com `aria-label`.
- Sem campo de busca, a pedido do usuário. O filtro do domínio continua aceitando `?busca=`, mas a interface não o oferece mais.

### Categorias removidas

A primeira versão desta change tinha uma faixa de chips de categoria no header e a categoria sem nome. A pedido do usuário, ficou mais perto do Keep: as categorias saem por inteiro (domínio, aplicação, infraestrutura, telas e tabelas). A migration `RemoveCategorias` apaga as tabelas; as categorias já cadastradas se perdem, e as notas continuam.

Alternativa descartada: trocar as categorias por marcadores no estilo do Keep, que fica como ideia futura.

### O que sai

- A barra lateral (`offcanvas`), o botão de menu, a preferência `nk-lateral` no `localStorage` e o script do `<head>` que a aplicava.
- O campo de busca do header e o atalho "/".
- O CSS de `.lateral` e `.indice`.
- Todo o módulo de categorias: `CategoriasController`, views, view models, `ServicoCategoria`, `Categoria`, o repositório e o mapeamento.

## Riscos / Trade-offs

- **Roxo como cor de ação:** sobre o roxo, o texto do botão precisa ser escuro (`#202124`). Os links em roxo sobre o fundo escuro passam de 6:1.
- **Perda das categorias:** a migration `RemoveCategorias` apaga as categorias cadastradas. O `Down` recria as tabelas vazias.
- **Reescrita do histórico:** o `main` é reconstruído. O estado anterior fica na tag local `backup/antes-da-reorganizacao`, e o envio ao GitHub (force push) depende de permissão do usuário.
