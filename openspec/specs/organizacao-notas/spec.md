# organizacao-notas Specification

## Purpose

Define o mínimo que uma nota precisa ter para existir (título, descrição ou lista) e o que ela pode ter além disso: cor do cartão e lista de tarefas.

## Requirements

### Requirement: Título ou descrição obrigatório na nota
Uma nota SHALL ser válida quando tiver título, descrição ou pelo menos um item na lista de tarefas. Nenhum deles é obrigatório sozinho. Uma nota sem nenhum dos três MUST ser recusada com a mensagem "Informe um título, uma descrição ou um item da lista.".

#### Scenario: Só descrição
- **WHEN** o usuário salva uma nota sem título e com a descrição "Comprar pão"
- **THEN** a nota é criada

#### Scenario: Só lista
- **WHEN** o usuário salva uma nota sem título nem descrição, com os itens "Pão" e "Leite"
- **THEN** a nota é criada com os dois itens

#### Scenario: Nota vazia
- **WHEN** o usuário tenta salvar uma nota sem título, sem descrição e sem itens
- **THEN** a nota não é criada e aparece "Informe um título, uma descrição ou um item da lista."

### Requirement: Cor do cartão
Cada nota SHALL ter uma cor de cartão: a padrão do tema ou uma de 11 cores escuras (vermelho, laranja, amarelo, verde, turquesa, azul, azul-escuro, roxo, rosa, marrom e cinza). Uma cor fora da lista MUST ser recusada. Trocar a cor conta como atualização da nota.

#### Scenario: Nota nova
- **WHEN** o usuário cria uma nota sem escolher cor
- **THEN** a nota fica com a cor padrão

#### Scenario: Trocar a cor
- **WHEN** o usuário escolhe a cor verde para uma nota
- **THEN** a nota passa a ter a cor verde e a data de atualização muda

### Requirement: Lista de tarefas na nota
Uma nota SHALL poder ter uma lista de tarefas com até 50 itens, cada um com texto de até 200 caracteres e a marcação de concluído. Os itens MUST manter a ordem em que foram informados; itens sem texto MUST ser ignorados. Marcar ou desmarcar um item conta como atualização da nota. Excluir a nota exclui os itens.

#### Scenario: Marcar um item
- **WHEN** o usuário marca o item "Pão" de uma lista
- **THEN** o item fica concluído e continua na lista

#### Scenario: Editar a lista
- **WHEN** o usuário edita a nota, muda o texto de um item, apaga outro e inclui um novo
- **THEN** a lista salva tem os itens na nova ordem, o item alterado mantém a marcação e o item apagado deixa de existir

#### Scenario: Busca pelos itens
- **WHEN** o filtro de busca procura "pilhas" e uma nota tem o item "Pilhas AA"
- **THEN** a nota aparece no resultado

### Requirement: Categorias com nome e cor
Uma categoria SHALL ter nome e cor. O nome MUST ter de 2 a 50 caracteres, sem espaços nas pontas, e MUST ser único sem diferenciar maiúsculas de minúsculas. A cor SHALL ser a padrão do tema ou uma das 11 cores das notas. Excluir uma categoria MUST manter as notas e só remover o vínculo.

#### Scenario: Nome repetido
- **WHEN** já existe a categoria "Trabalho" e o usuário cria "trabalho"
- **THEN** a categoria não é criada e aparece "Já existe uma categoria com este nome."

#### Scenario: Excluir uma categoria usada
- **WHEN** o usuário exclui a categoria "Trabalho", usada por duas notas
- **THEN** a categoria deixa de existir e as duas notas continuam, sem essa categoria

### Requirement: Categorias da nota
Uma nota SHALL poder ter de nenhuma a várias categorias, sem repetir a mesma. A nota MUST escolher só categorias que já existem; ids que não existem são ignorados. Editar a nota com outra seleção MUST substituir as categorias dela.

#### Scenario: Nota com duas categorias
- **WHEN** o usuário cria uma nota marcando "Trabalho" e "Estudos"
- **THEN** a nota fica com as duas categorias

#### Scenario: Tirar as categorias
- **WHEN** o usuário edita a nota e desmarca todas as categorias
- **THEN** a nota fica sem categoria

### Requirement: Nota fixada
Uma nota ativa SHALL poder ser fixada e desafixada. Uma nota arquivada MUST NOT ser fixada, e arquivar uma nota fixada MUST desafixá-la. Fixar e desafixar contam como atualização.

#### Scenario: Fixar uma nota
- **WHEN** o usuário fixa a nota "Mercado"
- **THEN** a nota fica marcada como fixada e a data de atualização muda

#### Scenario: Arquivar desafixa
- **WHEN** o usuário arquiva uma nota fixada
- **THEN** a nota vai para "Arquivadas" sem a fixação, e desarquivada volta para "Outras"

#### Scenario: Nota arquivada não é fixada
- **WHEN** se tenta fixar uma nota arquivada
- **THEN** a nota continua sem fixação e aparece "Notas arquivadas não podem ser fixadas."

### Requirement: Ordem manual
Notas e categorias SHALL guardar uma posição na ordem manual. Notas sem posição definida MUST vir antes das já arrumadas, a mais recente primeiro; categorias novas MUST entrar no fim. Reordenar só parte dos registros (um mural filtrado ou uma seção) MUST trocá-los apenas entre as posições que eles já ocupavam, sem mover os demais. Mudar a posição não conta como atualização da nota.

#### Scenario: Reordenar parte das notas
- **WHEN** a ordem é A, B, C, D e o mural filtrado mostra só B e D, e o usuário põe D antes de B
- **THEN** a ordem passa a ser A, D, C, B

#### Scenario: Nota nova na ordem personalizada
- **WHEN** o usuário cria uma nota depois de ter arrumado o mural
- **THEN** a nota aparece em primeiro lugar na ordem "Personalizada"

#### Scenario: Categoria nova
- **WHEN** o usuário cria uma categoria depois de ter arrumado as categorias
- **THEN** ela aparece no fim
