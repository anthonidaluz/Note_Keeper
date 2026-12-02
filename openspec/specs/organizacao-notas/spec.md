# organizacao-notas Specification

## Purpose

Define o mínimo que uma nota precisa ter para existir: título ou descrição.

## Requirements

### Requirement: Título ou descrição obrigatório na nota
Uma nota SHALL ser válida quando tiver título ou descrição preenchidos. Nenhum dos dois é obrigatório sozinho. Uma nota sem título e sem descrição MUST ser recusada com a mensagem "Informe um título ou uma descrição.".

#### Scenario: Só descrição
- **WHEN** o usuário salva uma nota sem título e com a descrição "Comprar pão"
- **THEN** a nota é criada

#### Scenario: Nota vazia
- **WHEN** o usuário tenta salvar uma nota sem título e sem descrição
- **THEN** a nota não é criada e aparece "Informe um título ou uma descrição."
