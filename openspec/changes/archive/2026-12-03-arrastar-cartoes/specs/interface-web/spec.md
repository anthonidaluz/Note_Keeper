## MODIFIED Requirements

### Requirement: Ordenação compacta acima do mural
Quando houver notas, a página SHALL exibir acima do mural a quantidade de notas e um controle compacto de ordenação (por prioridade, mais recentes, mais antigas e "Personalizada", a ordem arrastada).

#### Scenario: Trocar a ordenação
- **WHEN** o usuário escolhe "Mais recentes"
- **THEN** o mural é recarregado com as notas mais novas primeiro

#### Scenario: Voltar à ordem arrastada
- **WHEN** o usuário arrumou as notas arrastando, escolheu "Por prioridade" e depois "Personalizada"
- **THEN** o mural volta à ordem que ele arrastou

## ADDED Requirements

### Requirement: Arrastar cartões
Os cartões de notas e de categorias SHALL poder ser arrastados para mudar a ordem: com o mouse, segurando e movendo; no toque, segurando um instante e movendo (deslizar sem segurar MUST continuar rolando a página); pelo teclado, com Alt+setas no cartão focado. Enquanto arrasta, uma cópia do cartão MUST seguir o ponteiro e o lugar dele no mural acompanhar. Soltar MUST salvar a ordem sem recarregar a página e MUST NOT abrir a edição; um clique simples continua abrindo. Nas notas, arrastar fora da ordenação "Personalizada" MUST passar o mural para ela. Nas categorias, a ordem arrastada SHALL valer no mural, na linha de filtro e nas etiquetas.

#### Scenario: Arrastar uma nota
- **WHEN** o mural está "Por prioridade" e o usuário arrasta "Três" para antes de "Um"
- **THEN** "Três" fica em primeiro, o seletor mostra "Personalizada" e a ordem continua depois de recarregar

#### Scenario: Clique não arrasta
- **WHEN** o usuário clica num cartão sem mover o mouse
- **THEN** a edição abre no modal, e a ordem não muda

#### Scenario: Arrastar pelo toque
- **WHEN** no celular, o usuário segura um cartão por um instante e o arrasta para o topo
- **THEN** o cartão muda de lugar, a página não rola e a edição não abre

#### Scenario: Mover pelo teclado
- **WHEN** com o cartão focado, o usuário aperta Alt+→
- **THEN** o cartão troca de lugar com o seguinte, e a ordem é salva

#### Scenario: Arrastar uma categoria
- **WHEN** o usuário arrasta "Trabalho" para antes de "Casa" no mural de categorias
- **THEN** "Trabalho" aparece antes de "Casa" no mural, na linha de filtro acima das notas e nas etiquetas
