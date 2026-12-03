# Proposta

## Por quê

As categorias saíram na entrega final para deixar o RechKeeper mais perto do Keep. Agora elas voltam, a pedido: a pessoa quer agrupar notas relacionadas (trabalho, casa, estudos) e chegar rápido às notas de um grupo. A tela de categorias deve ter a mesma linguagem da tela de Notas: caixa de criação no topo, mural de cartões e edição em modal.

## O que muda

- **Categoria com nome e cor:** nome de 2 a 50 caracteres, único sem diferenciar maiúsculas/minúsculas, e a mesma paleta de cores das notas.
- **Tela de Categorias** (`/categorias`), com a seção "Categorias" no header, entre Notas e Arquivadas:
  - a caixa "Criar uma categoria…" no topo, que abre com a escolha de cor;
  - o mural de cartões na cor de cada categoria, em ordem alfabética, com a quantidade de notas ativas (que leva às notas dela);
  - o ícone de paleta e o de excluir no cartão;
  - clicar no cartão abre a edição num modal, como na nota. Sem categorias, a tela mostra só a caixa, no centro.
- **Excluir categoria:** uma confirmação mostra quantas notas perdem a categoria. As notas continuam.
- **Categorias na nota:** a nota pode ter várias. A escolha é por etiquetas marcáveis na caixa "Criar uma nota…", no modal de edição e no formulário. Categorias são criadas só na tela de Categorias; sem nenhuma, o formulário mostra o caminho até lá.
- **Etiquetas no cartão:** cada categoria aparece como etiqueta (bolinha na cor e o nome). Clicar nela filtra o mural.
- **Filtro por categoria** (`/notas?categoria={id}`): acima do mural ficam o nome da categoria e um X para voltar a todas. A caixa de criação já vem com a categoria marcada. Vale também em "Arquivadas".

## Capacidades

### Novas capacidades

Nenhuma.

### Capacidades modificadas

- `organizacao-notas`: a nota pode ter categorias, e as categorias têm regras próprias.
- `interface-web`: o header ganha "Categorias", e entram a tela de categorias, as etiquetas no cartão e o filtro.

## Impacto

- **Domínio:** a entidade `Categoria`, `IRepositorioCategoria`, `Nota.Categorias` e `FiltroNotas.CategoriaId`.
- **Aplicação:** o `ServicoCategoria`, `CategoriaDto` e `DadosCategoriaDto`. O `ServicoNota` resolve os ids das categorias, e `NotaDto` traz as categorias.
- **Infraestrutura:** o mapeamento N:N `NotaCategoria` com cascata, o `RepositorioCategoriaEmOrm` e a migration `AdicionaCategoriasComCor`.
- **WebApp:**
  - o `CategoriasController` e as views de categoria;
  - as partials `_MenuCor` e `_EscolhaCor` vão para `Shared`, para servir às duas telas;
  - as partials novas `_EscolhaCategorias` e `_EtiquetasCategorias`;
  - o filtro na listagem.
