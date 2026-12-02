# Spec Delta

## MODIFIED Requirements

### Requirement: Caixa de criação central no quadro
A página de notas ativas SHALL exibir no topo do quadro, centralizada, a caixa "Criar uma nota…", que mostra só o título enquanto fechada e se abre ao clicar ou focar, revelando descrição, prioridade por cor e categorias. Sem JavaScript, a caixa MUST ficar sempre aberta. A nota MUST poder ser salva só com título ou só com descrição.

#### Scenario: Abrir a caixa
- **WHEN** o usuário clica em "Criar uma nota…"
- **THEN** a caixa se expande mostrando descrição, prioridade, categorias e os botões "Fechar" e "Salvar nota"

#### Scenario: Salvar pela caixa
- **WHEN** o usuário preenche o título e pressiona Enter ou clica em "Salvar nota"
- **THEN** a nota é criada e aparece no quadro, na coluna de cada categoria escolhida ou em "Sem categoria"

#### Scenario: Salvar só com descrição
- **WHEN** o usuário deixa o título vazio, escreve uma descrição e salva
- **THEN** a nota é criada e o cartão mostra o início da descrição no lugar do título

#### Scenario: Fechar a caixa
- **WHEN** o usuário pressiona Esc ou clica em "Fechar"
- **THEN** a caixa volta ao estado fechado e os campos são limpos

#### Scenario: Categoria do filtro já marcada
- **WHEN** a lista está filtrada por uma categoria e o usuário abre a caixa
- **THEN** essa categoria já vem selecionada

### Requirement: Quadro vazio mostra só a caixa no centro
Quando não houver notas ativas, nem categorias, nem filtro aplicado, a página de notas SHALL exibir somente a caixa de criação, centralizada vertical e horizontalmente na área de conteúdo, sem busca, ordenação ou mensagens extras. Havendo categorias, as colunas MUST aparecer mesmo vazias.

#### Scenario: Primeiro acesso
- **WHEN** o usuário abre a página de notas sem notas ativas, sem categorias e sem filtro
- **THEN** apenas a caixa "Criar uma nota…" aparece, no centro da área de conteúdo

#### Scenario: Categorias sem notas
- **WHEN** existem categorias mas nenhuma nota ativa
- **THEN** a caixa fica no topo e as colunas aparecem vazias, cada uma com "+ Adicionar nota"

#### Scenario: Filtro sem resultado
- **WHEN** há filtro de busca ou categoria e nenhuma nota corresponde
- **THEN** a caixa fica no topo e uma mensagem curta orienta a tentar outro termo ou categoria, com opção de limpar os filtros

### Requirement: Notas exibidas em quadro de cartões
As notas ativas SHALL aparecer num quadro de colunas, uma por categoria mais a coluna "Sem categoria", lado a lado com rolagem horizontal. Cada cartão MUST mostrar a cor da prioridade, o título (ou o início da descrição, ou "Sem título") com link para os detalhes, o início da descrição, a data de criação, as outras categorias da nota e as ações de arquivar e "Mover para…". A visão "Arquivadas" SHALL continuar como quadro de cartões em alvenaria.

#### Scenario: Colunas por categoria
- **WHEN** o usuário abre a página de notas com as categorias "Casa" e "Trabalho"
- **THEN** o quadro mostra as colunas "Casa", "Trabalho" e "Sem categoria", cada uma com seus cartões e contador

#### Scenario: Nota com duas categorias
- **WHEN** uma nota tem as categorias "Casa" e "Trabalho"
- **THEN** o cartão aparece nas duas colunas

#### Scenario: Conteúdo do cartão
- **WHEN** o usuário vê um cartão
- **THEN** ele mostra a cor da prioridade, título, início da descrição, data, as outras categorias e as ações de arquivar e mover

#### Scenario: Ordem de leitura acessível
- **WHEN** o usuário navega pelo quadro com teclado ou leitor de tela
- **THEN** as colunas são percorridas na ordem do quadro e os cartões na ordem da coluna

#### Scenario: Cartões de tamanhos diferentes
- **WHEN** o usuário abre "Arquivadas" com notas de descrições de tamanhos variados
- **THEN** os cartões ficam encaixados sem lacunas, com espaçamento uniforme, como antes

### Requirement: Indicador de prioridade discreto
A prioridade SHALL ser exibida por cor acompanhada do rótulo em texto: alta em vermelho, média em laranja e baixa em verde. Na escolha (caixa de criação, "+ Adicionar nota" e formulário de edição) MUST haver uma bolinha da cor de cada prioridade com o nome visível. A informação MUST NOT depender só da cor.

#### Scenario: Prioridade no cartão
- **WHEN** uma nota de prioridade alta aparece no quadro
- **THEN** o cartão mostra uma faixa vermelha e o texto "Alta"

#### Scenario: Escolha de prioridade no formulário
- **WHEN** o usuário escolhe a prioridade na caixa de criação ou no formulário de edição
- **THEN** ele clica numa bolinha vermelha, laranja ou verde, cada uma com o nome ao lado, e a escolhida fica marcada

### Requirement: Ordenação compacta acima do quadro
Quando houver notas ou filtro ativo, a página SHALL exibir acima do quadro um controle compacto de ordenação (manual, por prioridade, mais recentes, mais antigas), em que a ordem manual é a padrão e vale dentro de cada coluna. Se houver filtro ativo, a página MUST exibir um resumo do filtro com a quantidade de notas e o link "Limpar filtros".

#### Scenario: Trocar a ordenação
- **WHEN** o usuário escolhe "Mais recentes"
- **THEN** o quadro é recarregado com as notas mais novas primeiro em cada coluna, mantendo busca e categoria

#### Scenario: Reordenar fora da ordem manual
- **WHEN** a ordenação não é a manual ou há busca ativa
- **THEN** arrastar dentro da mesma coluna fica desativado e um aviso curto explica como voltar à ordem manual, mas mover entre colunas continua disponível

### Requirement: Barra lateral recolhível
A interface SHALL manter a barra lateral com Quadro (notas), Arquivadas, as colunas (categorias, com contador de notas e incluindo "Sem categoria"), "+ Nova coluna" e "Gerenciar categorias", em grupos com títulos claros. Em telas largas ela MUST recolher para uma faixa só de ícones e expandir pelo botão do menu, lembrando a escolha entre visitas; em telas estreitas MUST abrir como gaveta sobreposta.

#### Scenario: Recolher em tela larga
- **WHEN** o usuário recolhe a barra lateral e depois recarrega a página
- **THEN** a barra continua recolhida, mostrando só os ícones, sem piscar aberta durante o carregamento

#### Scenario: Gaveta no celular
- **WHEN** o usuário toca no botão do menu numa tela estreita
- **THEN** a barra lateral abre sobre o conteúdo e pode ser fechada

#### Scenario: Ir para uma coluna
- **WHEN** o usuário clica numa categoria na barra lateral
- **THEN** o quadro passa a mostrar só a coluna dessa categoria
