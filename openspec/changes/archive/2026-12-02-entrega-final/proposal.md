# Proposta

## Por quê

Depois do MVP, a interface passou por várias mudanças em sequência: um redesign visual, um redesign minimalista, um quadro em colunas no estilo do Trello e a remoção desse quadro. O resultado ficou espalhado em muitas features e ainda não é o que se quer. A referência agora é o próprio Google Keep, melhorado: moderno, minimalista, com fundo cinza escuro e sem barra lateral. A navegação passa toda para o topo.

Esta mudança é a entrega final do projeto: junta numa única feature tudo o que fica da interface pós-MVP e a regra de nota que veio junto. Para ficar mais perto do Keep, as categorias saem do produto.

## O que muda

- **Tema escuro completo:** fundo cinza escuro, cartões e superfícies num cinza um pouco mais claro com borda sutil, texto claro e uma única cor de ação, o roxo do Keep. Os controles do Bootstrap seguem o tema escuro.
- **Novo nome:** a aplicação passa a se chamar **RechKeeper** (marca e título das páginas). Os nomes técnicos (solução, namespaces, banco) continuam `NoteKeeper`.
- **Header numa linha só, centralizada, no lugar da barra lateral:** a marca e as seções Notas e Arquivadas, no mesmo formato de pílula. Sem campo de busca. A barra lateral, a gaveta do celular e a preferência de recolher deixam de existir.
- **Página de notas no estilo Keep:** a caixa "Criar uma nota…" centralizada no topo e as notas num mural de cartões em alvenaria. Clicar no cartão abre direto a edição. Os formulários, os detalhes, as confirmações e a página de erro seguem a mesma linguagem.
- **Prioridade por cor:** alta em vermelho, média em azul e baixa em verde, com bolinhas na escolha e um ponto com o nome no cartão. A cor nunca é a única informação.
- **Regra de nota:** a nota precisa de título **ou** descrição. Sem título, o cartão mostra o início da descrição.
- **Categorias removidas:** saem a página de categorias, os chips de filtro, a seleção de categorias na nota, o filtro do domínio e as tabelas do banco. A nota fica só com título, descrição, prioridade e arquivamento.
- **Acessibilidade:** contraste AA no tema escuro, foco visível em todos os controles (inclusive nos botões de ícone), "Pular para o conteúdo" e uso confortável a partir de 360 px.

## Capacidades

### Novas capacidades

- `interface-web`: estrutura e comportamento visual da interface (tema, header numa linha, caixa de criação, mural de cartões, prioridade, páginas secundárias, acessibilidade).
- `organizacao-notas`: o mínimo que uma nota precisa ter (título ou descrição).

### Capacidades modificadas

Nenhuma.

## Impacto

- **WebApp:**
  - `_Layout` sem a `BarraLateralViewComponent`, e a `BarraSuperior`, que perde a busca e fica só com a marca e as seções.
  - `site.css` (tokens escuros, header, chips; sai todo o CSS da barra lateral) e `site.js` (sai a barra lateral).
  - As views de notas, a `ExibicaoExtensions` e os view models de formulário, já sem título obrigatório. Saem o `CategoriasController`, as views e os view models de categoria.
- **Domínio, aplicação e infraestrutura:** título opcional na nota com a regra "título ou descrição"; sai o módulo de categoria (entidade, serviço, repositório, mapeamento) e o filtro por categoria.
- **Banco:** uma migration, `RemoveCategorias`, que apaga as tabelas `NotaCategoria` e `Categorias`.
- **Documentação:** PRD, TDD e o contexto do OpenSpec, com a nova cor de ação e o tema escuro.
