## MODIFIED Requirements

### Requirement: Cartão abre a edição
Clicar em qualquer parte de um cartão, fora dos botões (arquivar, paleta e caixas dos itens), SHALL abrir a edição da nota num modal por cima do mural, na cor da nota, sem trocar de página. Ao salvar, o mural MUST recarregar com a mesma ordenação e mostrar o aviso; fechar com alterações não salvas MUST pedir confirmação. Sem JavaScript, o cartão SHALL levar à página de edição, que volta para a mesma lista.

#### Scenario: Clicar no cartão abre a edição
- **WHEN** o usuário clica num cartão do mural
- **THEN** a nota abre num modal sobre o mural, com o cursor no título, e a URL da página não muda

#### Scenario: Salvar pelo modal
- **WHEN** o usuário altera a descrição no modal e clica em "Salvar" (ou aperta Ctrl+Enter)
- **THEN** o modal fecha, o mural mostra a nota atualizada na mesma ordenação e aparece o aviso de sucesso

#### Scenario: Erro de validação no modal
- **WHEN** o usuário apaga o título, a descrição e os itens e clica em "Salvar"
- **THEN** o modal continua aberto e mostra "Informe um título, uma descrição ou um item da lista."

#### Scenario: Fechar sem salvar
- **WHEN** o usuário aperta Esc, clica fora da nota ou em "Cancelar"
- **THEN** sem alterações, o modal fecha na hora; com alterações, o rodapé pergunta "Descartar as alterações?", com "Continuar editando" e "Descartar"

#### Scenario: Ordem de leitura acessível
- **WHEN** o usuário navega pelo mural com teclado ou leitor de tela
- **THEN** os cartões são percorridos na ordem definida pela ordenação escolhida, e ao fechar o modal o foco volta para o cartão de onde ele foi aberto
