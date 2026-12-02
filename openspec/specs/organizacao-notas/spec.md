# organizacao-notas Specification

## Purpose

Organiza as notas ativas em colunas por categoria, com ordem manual persistida e movimentação de notas entre colunas e de colunas entre si, no estilo do Trello.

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
Uma categoria SHALL poder ser criada e mantida sem nome, aparecendo como "Sem nome", e MUST continuar selecionável nas notas e como coluna. Nomes preenchidos MUST continuar únicos, sem diferenciar maiúsculas de minúsculas; várias categorias sem nome são permitidas.

#### Scenario: Criar coluna sem nome
- **WHEN** o usuário clica em "+ Adicionar coluna" e confirma sem digitar nome
- **THEN** uma coluna "Sem nome" é criada no fim do quadro

#### Scenario: Duas sem nome
- **WHEN** já existe uma categoria sem nome e o usuário cria outra sem nome
- **THEN** a segunda também é criada

#### Scenario: Nome repetido
- **WHEN** já existe a categoria "Casa" e o usuário cria "casa"
- **THEN** a criação é recusada com a mensagem de título duplicado

### Requirement: Ordem manual persistida
Cada coluna SHALL guardar a ordem dos seus cartões, e o quadro SHALL guardar a ordem das colunas, com "Sem categoria" sempre por último. Notas e colunas novas MUST entrar no fim. A ordem MUST continuar igual depois de recarregar a página.

#### Scenario: Recarregar mantém a ordem
- **WHEN** o usuário reordena os cartões de uma coluna e recarrega a página
- **THEN** os cartões aparecem na nova ordem

#### Scenario: Nota nova entra no fim
- **WHEN** o usuário cria uma nota na coluna "Casa"
- **THEN** ela aparece como último cartão de "Casa"

### Requirement: Arrastar e soltar cartões
O usuário SHALL poder arrastar um cartão, com mouse ou toque, para outra posição na mesma coluna ou para outra coluna. Durante o arrasto, MUST haver um marcador do lugar onde o cartão vai cair e a coluna de destino destacada. Ao mover entre colunas, a nota MUST perder o vínculo com a coluna de origem e ganhar o da coluna de destino, mantendo as demais categorias. Se a nota já estiver na coluna de destino, o cartão da origem some sem duplicar.

#### Scenario: Reordenar na coluna
- **WHEN** o usuário arrasta o terceiro cartão de "Casa" para o topo da coluna
- **THEN** ele passa a ser o primeiro de "Casa" e a ordem fica salva

#### Scenario: Mover entre colunas
- **WHEN** o usuário arrasta uma nota de "Casa" para "Trabalho"
- **THEN** a nota deixa de ter "Casa", passa a ter "Trabalho" e aparece na posição em que foi solta

#### Scenario: Mover para Sem categoria
- **WHEN** o usuário arrasta para "Sem categoria" uma nota cuja única categoria é "Casa"
- **THEN** a nota fica sem categorias e aparece em "Sem categoria"

#### Scenario: Falha ao salvar
- **WHEN** o servidor recusa a movimentação (por exemplo, a nota foi excluída em outra aba)
- **THEN** o cartão volta para onde estava e um aviso de erro explica o motivo

#### Scenario: Toque no celular
- **WHEN** o usuário segura um cartão por um instante na tela de toque e arrasta
- **THEN** o cartão se move sem disparar a rolagem da página

### Requirement: Mover sem arrastar
Cada cartão do quadro SHALL oferecer "Mover para…", com a lista de colunas, que faz a mesma movimentação do arrastar e coloca a nota no fim da coluna escolhida. Isso MUST funcionar por teclado e sem JavaScript.

#### Scenario: Mover pelo menu
- **WHEN** o usuário escolhe "Mover para… Trabalho" num cartão da coluna "Casa"
- **THEN** a nota passa de "Casa" para "Trabalho" e aparece no fim de "Trabalho"

### Requirement: Criar e renomear no quadro
Cada coluna SHALL ter "+ Adicionar nota" no rodapé, que cria a nota já com a categoria da coluna, e o quadro SHALL ter "+ Adicionar coluna" depois da última coluna. O nome da coluna MUST poder ser alterado clicando no cabeçalho, e salvar vazio deixa a coluna "Sem nome".

#### Scenario: Adicionar nota na coluna
- **WHEN** o usuário clica em "+ Adicionar nota" na coluna "Casa", escreve "Pagar luz" e confirma
- **THEN** a nota é criada com a categoria "Casa", no fim da coluna

#### Scenario: Renomear no cabeçalho
- **WHEN** o usuário clica no nome da coluna "Sem nome", digita "Viagem" e pressiona Enter
- **THEN** a coluna passa a se chamar "Viagem"

### Requirement: Reordenar colunas
O usuário SHALL poder arrastar uma coluna pelo cabeçalho para outra posição, e a nova ordem MUST ficar salva. "Sem categoria" MUST permanecer como a última coluna.

#### Scenario: Trocar colunas de lugar
- **WHEN** o usuário arrasta a coluna "Trabalho" para antes de "Casa"
- **THEN** "Trabalho" passa a aparecer primeiro, também na barra lateral, depois de recarregar
