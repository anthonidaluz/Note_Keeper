## ADDED Requirements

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
