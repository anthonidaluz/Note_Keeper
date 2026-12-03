## ADDED Requirements

### Requirement: Cor escolhida pelo cartão
Cada cartão SHALL ter um ícone de paleta, ao lado do botão de arquivar, que abre as amostras de cor ali mesmo. Escolher uma amostra MUST pintar o cartão na hora, sem recarregar a página, e a cor atual MUST aparecer marcada. O formulário de nota SHALL ter a mesma escolha de cor e já mostrar a folha na cor escolhida. Sobre qualquer cor, o texto MUST manter contraste AA.

#### Scenario: Trocar a cor pelo cartão
- **WHEN** o usuário clica no ícone de paleta de um cartão e escolhe "Verde"
- **THEN** o cartão fica verde na hora, a paleta fecha e a cor continua depois de recarregar a página

#### Scenario: Fechar a paleta
- **WHEN** a paleta está aberta e o usuário clica fora dela ou aperta Esc
- **THEN** a paleta fecha sem mudar a cor

### Requirement: Editor da lista de tarefas
A caixa "Criar uma nota…" SHALL ter o botão "Nova lista", que abre a caixa já com a lista de tarefas; o formulário de nota SHALL ter o mesmo editor. A última linha MUST ficar sempre vazia ("Item da lista"): escrever nela cria o item e abre outra linha. Enter MUST ir para o próximo item e Backspace num item vazio MUST removê-lo.

#### Scenario: Criar uma lista pela caixa
- **WHEN** o usuário clica em "Nova lista", digita "Pão", Enter, "Leite" e salva
- **THEN** o mural mostra um cartão com as caixas "Pão" e "Leite" desmarcadas

### Requirement: Itens marcáveis no cartão
No cartão, os itens da lista SHALL aparecer com caixas de seleção, os pendentes primeiro e os concluídos riscados no fim. Marcar a caixa MUST salvar na hora, sem recarregar a página nem abrir a edição. Clicar no texto do item abre a edição, como o resto do cartão.

#### Scenario: Marcar no cartão
- **WHEN** o usuário marca a caixa de "Pão" no cartão
- **THEN** o item fica riscado na hora, sem recarregar a página nem abrir a edição

#### Scenario: Lista sem título
- **WHEN** a nota tem só a lista, sem título nem descrição
- **THEN** o cartão mostra só os itens, e o leitor de tela anuncia o link do cartão pelo primeiro item
