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
