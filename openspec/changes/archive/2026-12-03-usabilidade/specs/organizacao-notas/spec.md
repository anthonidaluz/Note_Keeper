## ADDED Requirements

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
