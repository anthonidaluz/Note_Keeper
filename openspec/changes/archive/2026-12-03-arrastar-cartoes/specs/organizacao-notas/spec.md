## ADDED Requirements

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
