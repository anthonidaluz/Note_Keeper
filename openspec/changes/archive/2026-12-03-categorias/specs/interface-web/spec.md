## MODIFIED Requirements

### Requirement: Header numa linha só
Todas as páginas SHALL exibir no topo um header numa única linha horizontal, centralizada, com a marca "RechKeeper", e as seções Notas, Categorias e Arquivadas (a atual destacada). As seções MUST seguir o mesmo formato, com cantos quase retos como a caixa "Criar uma nota…", a mesma altura e borda, e o selecionado destacado em roxo. A interface MUST NOT ter barra lateral nem campo de busca.

#### Scenario: Header centralizado e uniforme
- **WHEN** o usuário abre qualquer página numa tela larga
- **THEN** a marca e as seções aparecem centralizadas, as seções como botões de cantos quase retos, do mesmo tamanho

#### Scenario: Navegar pelo header
- **WHEN** o usuário clica em "Categorias" no header
- **THEN** a tela de categorias é exibida e "Categorias" aparece destacada

#### Scenario: Header no celular
- **WHEN** a página é aberta com 360 px de largura
- **THEN** Notas, Categorias e Arquivadas aparecem como ícones com rótulo acessível e nada rola na horizontal

## ADDED Requirements

### Requirement: Tela de categorias no estilo do mural de notas
A tela de Categorias SHALL ter a caixa "Criar uma categoria…" no topo, que abre com a escolha de cor, e as categorias num mural de cartões na cor de cada uma, em ordem alfabética. Cada cartão MUST mostrar a quantidade de notas ativas, que leva às notas da categoria, e ter o ícone de paleta e o de excluir. Clicar no cartão SHALL abrir a edição num modal, como na nota. Sem categorias, a tela MUST mostrar só a caixa, no centro.

#### Scenario: Criar uma categoria
- **WHEN** o usuário digita "Trabalho" na caixa, escolhe azul e aperta Enter
- **THEN** o mural mostra o cartão azul "Trabalho" com "0 notas"

#### Scenario: Editar pelo cartão
- **WHEN** o usuário clica no cartão "Casa", muda o nome para "Casa e família" e salva
- **THEN** o modal fecha e o mural mostra "Casa e família", sem trocar de página

#### Scenario: Confirmar a exclusão
- **WHEN** o usuário clica no ícone de excluir de uma categoria usada por uma nota
- **THEN** a confirmação mostra "1 nota perde esta categoria. As notas não são apagadas."

### Requirement: Categorias no cartão e filtro por categoria
O cartão da nota SHALL mostrar as categorias como etiquetas, com uma bolinha na cor e o nome (a cor nunca é a única informação). Clicar numa etiqueta MUST mostrar só as notas daquela categoria, com o nome dela e um X para voltar a todas acima do mural. Com o filtro ativo, a caixa "Criar uma nota…" SHALL vir com a categoria marcada. A caixa, o modal e o formulário da nota SHALL permitir marcar as categorias.

#### Scenario: Filtrar pela etiqueta
- **WHEN** o usuário clica na etiqueta "Trabalho" de um cartão
- **THEN** o mural mostra só as notas de "Trabalho", com "Trabalho ✕" ao lado da quantidade

#### Scenario: Criar dentro do filtro
- **WHEN** o mural está filtrado por "Trabalho" e o usuário cria uma nota pela caixa
- **THEN** a nota nasce com a categoria "Trabalho" e aparece no mural filtrado

#### Scenario: Sem categorias criadas
- **WHEN** não existe nenhuma categoria e o usuário abre o modal de uma nota
- **THEN** no lugar das etiquetas aparece "Nenhuma categoria ainda." com o link "Criar categorias"
