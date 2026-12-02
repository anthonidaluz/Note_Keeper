# organizacao-notas Specification

## Purpose

Define o mínimo que uma nota e uma categoria precisam ter para existir: a nota precisa de título ou descrição, e a categoria pode ficar sem nome.

## Requirements

### Requirement: Título ou descrição obrigatório na nota
Uma nota SHALL ser válida quando tiver título ou descrição preenchidos. Nenhum dos dois é obrigatório sozinho. Uma nota sem título e sem descrição MUST ser recusada com a mensagem "Informe um título ou uma descrição.".

#### Scenario: Só descrição
- **WHEN** o usuário salva uma nota sem título e com a descrição "Comprar pão"
- **THEN** a nota é criada

#### Scenario: Nota vazia
- **WHEN** o usuário tenta salvar uma nota sem título e sem descrição
- **THEN** a nota não é criada e aparece "Informe um título ou uma descrição."

### Requirement: Categoria sem nome
Uma categoria SHALL poder ser criada e mantida sem nome, aparecendo como "Sem nome", e MUST continuar selecionável nas notas e como filtro. Nomes preenchidos MUST continuar únicos, sem diferenciar maiúsculas de minúsculas; várias categorias sem nome são permitidas.

#### Scenario: Criar categoria sem nome
- **WHEN** o usuário cria uma categoria sem digitar nome
- **THEN** a categoria é criada e aparece como "Sem nome" na barra lateral e nas opções da nota

#### Scenario: Duas sem nome
- **WHEN** já existe uma categoria sem nome e o usuário cria outra sem nome
- **THEN** a segunda também é criada

#### Scenario: Nome repetido
- **WHEN** já existe a categoria "Casa" e o usuário cria "casa"
- **THEN** a criação é recusada com a mensagem de título duplicado
