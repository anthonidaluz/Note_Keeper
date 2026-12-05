# interface-web Specification

## Purpose

Define a interface web do RechKeeper: tema escuro minimalista no estilo Google Keep, header numa linha só com a marca e as seções (sem barra lateral, busca nem categorias), caixa de criação central, mural de cartões, prioridade por cor e acessibilidade.

## Requirements

### Requirement: Tema escuro minimalista
A interface SHALL usar tema escuro: fundo cinza escuro, cartões e superfícies num cinza um pouco mais claro com borda sutil, texto claro, uma única família tipográfica sans-serif servida localmente e o roxo como única cor de ação (links, botão principal, foco, item selecionado). Os controles de formulário MUST seguir o tema escuro. A interface MUST NOT usar gradientes, brilhos ou animações que não sejam resposta a uma ação do usuário.

#### Scenario: Página carregada sem decoração
- **WHEN** o usuário abre qualquer página da aplicação
- **THEN** nenhum elemento exibe gradiente, brilho ou animação de entrada automática
- **AND** o fundo é cinza escuro, os cartões são um cinza um pouco mais claro e o botão principal usa o roxo

#### Scenario: Fontes sem dependência externa
- **WHEN** a página é carregada sem acesso à internet
- **THEN** a tipografia é exibida corretamente a partir dos arquivos servidos pela própria aplicação

### Requirement: Header numa linha só
Todas as páginas SHALL exibir no topo um header numa única linha horizontal, centralizada, com a marca "RechKeeper", e as seções Notas, Categorias e Arquivadas (a atual destacada). As seções MUST seguir o mesmo formato, como abas sem moldura, com cantos quase retos como a caixa "Criar uma nota…" e a mesma altura, e só a selecionada preenchida em roxo. A linha do header e a do rodapé MUST ir de uma borda à outra da janela. Os nomes das seções MUST continuar visíveis até a largura de celular. A interface MUST NOT ter barra lateral nem campo de busca.

#### Scenario: Header centralizado e uniforme
- **WHEN** o usuário abre qualquer página numa tela larga
- **THEN** a marca e as seções aparecem centralizadas, as seções como abas sem moldura do mesmo tamanho, só a atual preenchida

#### Scenario: Navegar pelo header
- **WHEN** o usuário clica em "Categorias" no header
- **THEN** a tela de categorias é exibida e "Categorias" aparece destacada

#### Scenario: Header em tela média
- **WHEN** a página é aberta com 800 px de largura
- **THEN** as seções mostram ícone e nome

#### Scenario: Header no celular
- **WHEN** a página é aberta com 360 px de largura
- **THEN** Notas, Categorias e Arquivadas aparecem como ícones com rótulo acessível e nada rola na horizontal

### Requirement: Caixa de criação central no mural
A página de notas ativas SHALL exibir no topo do mural, centralizada, a caixa "Criar uma nota…", que mostra só o título enquanto fechada e se abre ao clicar ou focar, revelando descrição e prioridade por cor. Com JavaScript, a caixa MUST já aparecer fechada ao carregar a página, sem se abrir e recolher. Clicar na prioridade com a caixa ainda vazia MUST NOT fechá-la. Sem JavaScript, a caixa MUST ficar sempre aberta. A nota MUST poder ser salva só com título ou só com descrição, sem aviso de sucesso. A tecla N, fora de um campo e sem modal aberto, MUST levar o cursor para a caixa. A descrição MUST crescer com o texto, sem alça de redimensionar, e a dica de teclado MUST ficar alinhada aos campos.

#### Scenario: Abrir a caixa
- **WHEN** o usuário clica em "Criar uma nota…"
- **THEN** a caixa se expande mostrando descrição, prioridade e os botões "Cancelar" e "Criar nota"

#### Scenario: Atalho de teclado
- **WHEN** o usuário aperta N com o foco fora de qualquer campo
- **THEN** o cursor vai para "Criar uma nota…" e a caixa se abre

#### Scenario: Carregar sem piscar
- **WHEN** a página de notas carrega
- **THEN** a caixa aparece fechada desde o primeiro quadro

#### Scenario: Salvar pela caixa
- **WHEN** o usuário preenche o título e pressiona Enter ou clica em "Criar nota"
- **THEN** a nota é criada e aparece no mural de cartões, sem aviso

#### Scenario: Salvar só com descrição
- **WHEN** o usuário deixa o título vazio, escreve uma descrição e salva
- **THEN** a nota é criada e o cartão mostra o início da descrição no lugar do título

#### Scenario: Fechar a caixa
- **WHEN** o usuário pressiona Esc com a caixa vazia ou clica em "Cancelar"
- **THEN** a caixa volta ao estado fechado e os campos são limpos

### Requirement: Mural vazio mostra só a caixa no centro
Quando não houver notas ativas, a página de notas SHALL exibir somente a caixa de criação, centralizada vertical e horizontalmente na área de conteúdo, sem quantidade, ordenação ou mensagens extras.

#### Scenario: Primeiro acesso
- **WHEN** o usuário abre a página de notas sem nenhuma nota ativa e sem filtro
- **THEN** apenas a caixa "Criar uma nota…" aparece, no centro da área de conteúdo

### Requirement: Notas exibidas em mural de cartões
As notas SHALL aparecer em cartões organizados em colunas que se ajustam à largura da tela, com cartões de alturas diferentes encaixados sem lacunas de linha. O mural MUST ter só a largura das colunas ocupadas (nunca menos que a caixa de criação) e ficar centralizado, com a linha de categorias, a quantidade e a ordenação alinhadas às bordas dos cartões. As cores de cartão MUST ser tons escuros pouco saturados, de luminosidade parecida, e a marquinha de cada categoria MUST usar a versão viva da cor. Cada cartão MUST mostrar prioridade, título (ou o início da descrição, quando não há título), início da descrição, a lista de tarefas (quando houver), data de criação, o alfinete (só nas notas ativas), o ícone de cor e a ação de arquivar ou desarquivar. Com mouse, o ícone de cor e o de arquivar MUST aparecer por cima do canto do cartão ao passar o mouse ou focar, sem reservar espaço vazio embaixo; em telas de toque, ficam sempre à vista.

#### Scenario: Cartões de tamanhos diferentes
- **WHEN** o mural tem notas com descrições de tamanhos variados
- **THEN** cada coluna empilha os cartões com espaçamento uniforme, sem espaços vazios alinhados por linha

#### Scenario: Conteúdo do cartão
- **WHEN** o usuário vê um cartão
- **THEN** ele mostra prioridade, título, início da descrição, os itens da lista, data, o ícone de paleta e o botão de arquivar ou desarquivar, na cor escolhida para a nota

#### Scenario: Ações sem faixa vazia
- **WHEN** o usuário passa o mouse sobre um cartão
- **THEN** a paleta e o arquivar aparecem no canto inferior, e a altura do cartão não muda

### Requirement: Cartão abre a edição
Clicar em qualquer parte de um cartão, fora dos botões (alfinete, arquivar, paleta e caixas dos itens), SHALL abrir a edição da nota num modal por cima do mural, na cor da nota, sem trocar de página. Ao salvar, o modal MUST fechar e só o mural MUST ser atualizado, com a mesma ordenação, sem recarregar a página nem mostrar aviso; fechar com alterações não salvas MUST pedir confirmação. Sem JavaScript, o cartão SHALL levar à página de edição, que volta para a mesma lista.

#### Scenario: Clicar no cartão abre a edição
- **WHEN** o usuário clica num cartão do mural
- **THEN** a nota abre num modal sobre o mural, com o cursor no título, e a URL da página não muda

#### Scenario: Salvar pelo modal
- **WHEN** o usuário altera a descrição no modal e clica em "Salvar" (ou aperta Ctrl+Enter)
- **THEN** o modal fecha, o mural mostra a nota atualizada na mesma ordenação sem recarregar a página, e o foco volta para o cartão

#### Scenario: Erro de validação no modal
- **WHEN** o usuário apaga o título, a descrição e os itens e clica em "Salvar"
- **THEN** o modal continua aberto e mostra "Informe um título, uma descrição ou um item da lista."

#### Scenario: Fechar sem salvar
- **WHEN** o usuário aperta Esc, clica fora da nota ou em "Cancelar"
- **THEN** sem alterações, o modal fecha na hora; com alterações, o rodapé pergunta "Descartar as alterações?", com "Continuar editando" e "Descartar"

#### Scenario: Ordem de leitura acessível
- **WHEN** o usuário navega pelo mural com teclado ou leitor de tela
- **THEN** os cartões são percorridos na ordem definida pela ordenação escolhida, e ao fechar o modal o foco volta para o cartão de onde ele foi aberto

### Requirement: Cor escolhida pelo cartão
Cada cartão SHALL ter um ícone de paleta, ao lado do botão de arquivar, que abre as amostras de cor ali mesmo. Escolher uma amostra MUST pintar o cartão na hora, sem recarregar a página, e a cor atual MUST aparecer marcada. O formulário de nota SHALL ter a mesma escolha de cor e já mostrar a folha na cor escolhida. Sobre qualquer cor, o texto MUST manter contraste AA.

#### Scenario: Trocar a cor pelo cartão
- **WHEN** o usuário clica no ícone de paleta de um cartão e escolhe "Verde"
- **THEN** o cartão fica verde na hora, a paleta fecha e a cor continua depois de recarregar a página

#### Scenario: Fechar a paleta
- **WHEN** a paleta está aberta e o usuário clica fora dela ou aperta Esc
- **THEN** a paleta fecha sem mudar a cor

### Requirement: Editor da lista de tarefas
A caixa "Criar uma nota…" SHALL ter o botão "Nova lista", que abre a caixa já com a lista de tarefas; o formulário de nota SHALL ter o mesmo editor. No modal de uma nota sem lista, o editor MUST ficar escondido até o botão "Adicionar lista", que o mostra com o cursor no primeiro item. A última linha MUST ficar sempre vazia ("Item da lista"): escrever nela cria o item e abre outra linha. Enter MUST ir para o próximo item e Backspace num item vazio MUST removê-lo.

#### Scenario: Criar uma lista pela caixa
- **WHEN** o usuário clica em "Nova lista", digita "Pão", Enter, "Leite" e salva
- **THEN** o mural mostra um cartão com as caixas "Pão" e "Leite" desmarcadas

#### Scenario: Adicionar lista a uma nota pelo modal
- **WHEN** o usuário abre no modal uma nota sem lista
- **THEN** não aparece linha "Item da lista"; ao clicar em "Adicionar lista", o editor aparece com o cursor no primeiro item

### Requirement: Itens marcáveis no cartão
No cartão, os itens da lista SHALL aparecer com caixas de seleção, os pendentes primeiro e os concluídos riscados no fim. Marcar a caixa MUST salvar na hora, sem recarregar a página nem abrir a edição. Clicar no texto do item abre a edição, como o resto do cartão. Com ao menos um item marcado, o cartão MUST mostrar o progresso ("1 de 2 concluídos"), atualizado ao marcar.

#### Scenario: Marcar no cartão
- **WHEN** o usuário marca a caixa de "Pão" no cartão
- **THEN** o item fica riscado na hora e o cartão mostra "1 de 2 concluídos", sem recarregar a página nem abrir a edição

#### Scenario: Lista sem título
- **WHEN** a nota tem só a lista, sem título nem descrição
- **THEN** o cartão mostra só os itens, e o leitor de tela anuncia o link do cartão pelo primeiro item

### Requirement: Indicador de prioridade discreto
A prioridade SHALL ser exibida como um ponto colorido acompanhado do rótulo em texto: alta em vermelho, média em azul e baixa em verde. Na escolha (caixa de criação e formulário de edição) MUST haver uma bolinha da cor de cada prioridade com o nome visível. A informação MUST NOT depender só da cor.

#### Scenario: Prioridade no cartão
- **WHEN** uma nota de prioridade alta aparece no mural
- **THEN** o cartão mostra um ponto vermelho e o texto "Alta"

#### Scenario: Escolha de prioridade no formulário
- **WHEN** o usuário escolhe a prioridade na caixa de criação ou no formulário de edição
- **THEN** ele clica numa bolinha vermelha, azul ou verde, cada uma com o nome ao lado, e a escolhida fica marcada

### Requirement: Ordenação compacta acima do mural
Quando houver notas, a página SHALL exibir acima do mural a quantidade de notas e um controle compacto de ordenação (por prioridade, mais recentes, mais antigas e "Personalizada", a ordem arrastada).

#### Scenario: Trocar a ordenação
- **WHEN** o usuário escolhe "Mais recentes"
- **THEN** o mural é recarregado com as notas mais novas primeiro

#### Scenario: Voltar à ordem arrastada
- **WHEN** o usuário arrumou as notas arrastando, escolheu "Por prioridade" e depois "Personalizada"
- **THEN** o mural volta à ordem que ele arrastou

### Requirement: Páginas secundárias na mesma linguagem
Os formulários de cadastro e edição, os detalhes da nota, as confirmações de exclusão, os avisos de ação e a página de erro SHALL seguir a mesma linguagem visual, com conteúdo numa coluna central de leitura confortável. Avisos MUST aparecer só quando há o que desfazer (arquivar, desarquivar, excluir) ou quando algo dá errado.

#### Scenario: Aviso após ação
- **WHEN** o usuário arquiva ou exclui algo
- **THEN** um aviso discreto confirma a ação e some sozinho, podendo ser fechado antes

#### Scenario: Sem aviso ao criar ou editar
- **WHEN** o usuário cria ou edita uma nota ou categoria
- **THEN** nenhum aviso aparece

#### Scenario: Página de erro
- **WHEN** o usuário acessa um endereço inexistente
- **THEN** a página de erro aparece na mesma linguagem visual, com mensagem em português e link de volta para as notas

### Requirement: Acessibilidade e responsividade
A interface SHALL ter contraste mínimo AA (4,5:1 para texto), foco de teclado visível em todos os elementos interativos, o link "Pular para o conteúdo" e layout utilizável a partir de 360 px de largura. Animações em resposta a ações MUST respeitar a preferência de movimento reduzido.

#### Scenario: Navegação por teclado
- **WHEN** o usuário navega apenas com Tab
- **THEN** todo elemento interativo recebe um contorno de foco visível

#### Scenario: Tela de celular
- **WHEN** a página é aberta com 360 px de largura
- **THEN** o mural fica com uma coluna e não há rolagem horizontal

#### Scenario: Movimento reduzido
- **WHEN** o sistema do usuário pede movimento reduzido
- **THEN** a caixa de criação abre e fecha sem animação

### Requirement: Tela de categorias no estilo do mural de notas
A tela de Categorias SHALL ter a caixa "Criar uma categoria…" no topo, que abre com a escolha de cor, e as categorias num mural de cartões na cor de cada uma, na ordem arrastada pelo usuário (no empate, pelo nome). Cada cartão MUST mostrar até 3 notas ativas mais recentes da categoria e a quantidade de notas ativas, que leva às notas da categoria, e ter o ícone de paleta e o de excluir. Clicar no cartão SHALL abrir a edição num modal, como na nota. Excluir pelo cartão ou pelo modal MUST oferecer "Desfazer"; sem JavaScript, a confirmação mostra quantas notas perdem a categoria. Sem categorias, a tela MUST mostrar só a caixa, no centro.

#### Scenario: Criar uma categoria
- **WHEN** o usuário digita "Trabalho" na caixa, escolhe azul e aperta Enter
- **THEN** o mural mostra o cartão azul "Trabalho" com "0 notas"

#### Scenario: Prévia das notas
- **WHEN** a categoria "Casa" tem a nota ativa "Mercado"
- **THEN** o cartão "Casa" mostra "Mercado" acima de "1 nota"

#### Scenario: Editar pelo cartão
- **WHEN** o usuário clica no cartão "Casa", muda o nome para "Casa e família" e salva
- **THEN** o modal fecha e o mural mostra "Casa e família", sem trocar de página

#### Scenario: Excluir com Desfazer
- **WHEN** o usuário clica no ícone de excluir de uma categoria e depois em "Desfazer"
- **THEN** o cartão some, volta ao clicar em "Desfazer", e a categoria não é excluída

#### Scenario: Confirmar a exclusão
- **WHEN** sem JavaScript, o usuário clica no ícone de excluir de uma categoria usada por uma nota
- **THEN** a confirmação mostra "1 nota perde esta categoria. As notas não são apagadas."

### Requirement: Categorias no cartão e filtro por categoria
O cartão da nota SHALL mostrar as categorias como etiquetas, com um quadradinho na cor e o nome (a cor nunca é a única informação; o quadradinho não se confunde com a bolinha da prioridade). Acima do mural, uma linha com "Todas" e cada categoria SHALL filtrar com um clique e marcar a opção atual; clicar numa etiqueta do cartão MUST ter o mesmo efeito. Com o filtro ativo, a caixa "Criar uma nota…" SHALL vir com a categoria marcada. A caixa, o modal e o formulário da nota SHALL permitir marcar as categorias.

#### Scenario: Filtrar pela linha de categorias
- **WHEN** o usuário clica em "Casa" na linha acima do mural
- **THEN** o mural mostra só as notas de "Casa", e "Casa" aparece marcada na linha

#### Scenario: Filtrar pela etiqueta
- **WHEN** o usuário clica na etiqueta "Trabalho" de um cartão
- **THEN** o mural mostra só as notas de "Trabalho", e "Trabalho" aparece marcada na linha

#### Scenario: Voltar a todas
- **WHEN** o mural está filtrado e o usuário clica em "Todas"
- **THEN** o mural volta a mostrar todas as notas

#### Scenario: Criar dentro do filtro
- **WHEN** o mural está filtrado por "Trabalho" e o usuário cria uma nota pela caixa
- **THEN** a nota nasce com a categoria "Trabalho" e aparece no mural filtrado

#### Scenario: Sem categorias criadas
- **WHEN** não existe nenhuma categoria e o usuário abre o modal de uma nota
- **THEN** no lugar das etiquetas aparece "Nenhuma categoria ainda." com o link "Criar categorias"

### Requirement: Desfazer no lugar da confirmação
No mural, arquivar, desarquivar e excluir (a nota pelo modal; a categoria pelo cartão ou pelo modal) SHALL tirar o cartão na hora e mostrar um aviso com "Desfazer" por alguns segundos. "Desfazer" MUST devolver o cartão sem alterar nada no servidor. A ação MUST ser concluída ao fim do tempo, ao fechar o aviso, ao fazer outra ação com "Desfazer" ou ao sair da página. Se a conclusão falhar, o cartão MUST voltar e um aviso de erro aparece. Sem JavaScript, valem a página de confirmação e o aviso de antes.

#### Scenario: Arquivar e desfazer
- **WHEN** o usuário arquiva uma nota e clica em "Desfazer"
- **THEN** o cartão volta ao mural e a nota não aparece em "Arquivadas"

#### Scenario: Arquivar e esperar
- **WHEN** o usuário arquiva uma nota e espera o aviso sumir
- **THEN** a nota aparece em "Arquivadas"

#### Scenario: Excluir pelo modal
- **WHEN** o usuário clica em "Excluir" no modal de uma nota
- **THEN** o modal fecha, o cartão some, aparece "Nota excluída." com "Desfazer" e a URL não muda

#### Scenario: Sair antes do tempo
- **WHEN** o usuário exclui uma nota e navega para outra seção antes de o aviso sumir
- **THEN** a nota é excluída

### Requirement: Notas fixadas no topo do mural
Cada cartão de nota ativa SHALL ter um alfinete, que aparece ao passar o mouse e fica à vista quando a nota está fixada. Fixar ou desafixar MUST salvar na hora e atualizar o mural sem recarregar a página. Havendo notas fixadas, o mural SHALL mostrar a seção "Fixadas" no topo e as demais em "Outras", cada uma com a ordenação escolhida. Em "Arquivadas" não há alfinete.

#### Scenario: Fixar pelo cartão
- **WHEN** o usuário clica no alfinete do cartão "Mercado"
- **THEN** "Mercado" passa para a seção "Fixadas", no topo, e o alfinete fica preenchido

#### Scenario: Desafixar
- **WHEN** o usuário clica no alfinete de uma nota fixada, a única
- **THEN** a nota volta para o mural sem as seções "Fixadas" e "Outras"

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

### Requirement: Rodapé do trabalho
Todas as páginas SHALL terminar com um rodapé discreto, em texto pequeno e centralizado, com o símbolo da marca em miniatura, "RechKeeper, por Anthoni da Luz", "Trabalho do curso da Academia do Programador", "Desenvolvimento Agêntico" e o ano atual. "Academia do Programador" MUST ser um link que abre a imagem da Academia numa janela por cima da página, que fecha com Esc, com o X ou clicando fora; sem a imagem, a janela MUST avisar que ela ainda não foi adicionada. O rodapé MUST ficar no fim da tela mesmo com pouco conteúdo e MUST NOT fazer o mural vazio rolar.

#### Scenario: Rodapé numa tela larga
- **WHEN** o usuário abre qualquer página numa tela larga
- **THEN** o rodapé aparece no fim, numa linha só, com os trechos separados por "–" e o nome "Anthoni da Luz"

#### Scenario: Rodapé no celular
- **WHEN** a página de notas vazia é aberta com 360 px de largura
- **THEN** o rodapé mostra cada trecho numa linha, e a página não rola

#### Scenario: Ver a imagem da Academia
- **WHEN** o usuário clica em "Academia do Programador" no rodapé
- **THEN** a imagem aparece sozinha no centro, sem moldura de janela, sobre o fundo escurecido, com a legenda "Academia do Programador" embaixo; clicar na imagem não fecha, e Esc, o X ou clicar fora fecham e devolvem o foco ao link

### Requirement: Logo com o símbolo do favicon
O header SHALL mostrar como logo o mesmo símbolo do favicon (quadrado roxo de cantos arredondados com o "R" escuro) ao lado do nome "RechKeeper", numa palavra só, contínua e levemente inclinada. No celular, MUST aparecer só o símbolo. O logo leva às notas.

#### Scenario: Logo numa tela larga
- **WHEN** o usuário abre qualquer página numa tela larga
- **THEN** o header mostra o símbolo roxo com o "R" e "RechKeeper" ao lado

#### Scenario: Logo no celular
- **WHEN** a página é aberta com 390 px de largura
- **THEN** o header mostra só o símbolo, com rótulo acessível "RechKeeper, ir para as notas"
