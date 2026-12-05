# RechKeeper — PRD (Product Requirements Document)

> Documento vivo. Registra a visão do produto, o escopo do MVP e os requisitos funcionais.
> Decisões técnicas ficam em [tdd.md](tdd.md).
> Última atualização: 03/12/2026: as **categorias voltam**, com nome e cor, numa tela própria no estilo da tela de Notas; a nota pode ter várias, e o mural de notas pode ser filtrado por categoria. A edição da nota abre num modal no próprio mural.

---

## 1. Visão

O **RechKeeper** (antes NoteKeeper) é uma aplicação web para criar e organizar anotações. Cada nota tem **título** e/ou **descrição** e uma **prioridade**, pode ser arquivada e pode ter **categorias** (nome e cor), que agrupam notas relacionadas.

### Objetivos

- Registrar notas de forma rápida e simples.
- Encontrar notas com facilidade: categorias, ordenação por prioridade ou por data e arquivamento do que não está em uso.

### Fora do escopo (MVP)

- Autenticação e multiusuário (uso único; pode entrar numa versão futura).
- Soft delete / lixeira.
- Anexos, compartilhamento, lembretes.

---

## 2. Conceitos do domínio

### Nota

| Campo | Regras |
|---|---|
| Título | Opcional, até 100 caracteres |
| Descrição | Opcional, até 1000 caracteres |
| Título, descrição ou lista | Pelo menos um dos três é obrigatório |
| Cor | Padrão do tema ou uma de 11 cores escuras |
| Lista de tarefas | Opcional: até 50 itens, cada um com texto (até 200 caracteres) e marcação de concluído |
| Prioridade | Obrigatória: Baixa, Média ou Alta |
| Arquivada | Padrão: não arquivada |
| Data de criação | Definida na criação, imutável |
| Data de atualização | Atualizada a cada edição |
| Categorias | De nenhuma a várias, sem repetir |

### Categoria

| Campo | Regras |
|---|---|
| Nome | Obrigatório, de 2 a 50 caracteres, único (sem diferenciar maiúsculas/minúsculas) |
| Cor | Padrão do tema ou uma de 11 cores escuras (a mesma paleta das notas) |
| Data de criação | Definida na criação |

---

## 3. Regras de negócio

| # | Regra |
|---|---|
| RN01 | A nota deve ter título, descrição ou pelo menos um item na lista; nota vazia é recusada com "Informe um título, uma descrição ou um item da lista.". Sem título, a nota é exibida pelo início da descrição (ou, só com lista, pelo primeiro item). |
| RN02 | Título da nota: até 100 caracteres. Descrição: até 1000. |
| RN03 | Nome da categoria: de 2 a 50 caracteres, sem espaços nas pontas. |
| RN04 | Não podem existir duas categorias com o mesmo nome (comparação sem diferenciar maiúsculas/minúsculas e ignorando espaços nas pontas). |
| RN05 | Uma nota pode ter de 0 a N categorias, sem repetir a mesma categoria. |
| RN06 | A exclusão de nota é física. No mural, o cartão some na hora e o aviso oferece "Desfazer" por alguns segundos; só depois a nota é excluída. Sem JavaScript, a exclusão acontece depois de confirmação na tela. |
| RN07 | A exclusão de categoria desvincula as notas associadas (as notas continuam). No mural, tem "Desfazer", como a de nota (RN06); a página de confirmação informa quantas notas ativas perdem a categoria. |
| RN08 | Notas arquivadas não aparecem na listagem padrão, só na visão "Arquivadas", que tem a mesma ordenação. Podem ser desarquivadas. |
| RN09 | A data de criação é definida automaticamente; a data de atualização é atualizada a cada edição, mudança de arquivamento, fixação, troca de cor ou marcação de item. |
| RN10 | Itens da lista mantêm a ordem informada; itens sem texto são ignorados. Excluir a nota exclui os itens. |
| RN11 | Categorias são criadas só na tela de Categorias. A nota apenas escolhe categorias que já existem. |
| RN12 | Só notas ativas podem ser fixadas; arquivar uma nota fixada a desafixa. |
| RN13 | Avisos só aparecem quando há o que desfazer (arquivar, desarquivar, excluir) ou quando algo dá errado; criar e editar não mostram aviso, pois a nota no mural já confirma. |

---

## 4. Funcionalidades (MVP)

### 4.1 Categorias

Removidas na entrega final e recriadas em 03/12/2026, agora com cor.

| ID | Funcionalidade | Critérios de aceite |
|---|---|---|
| RF01 | Cadastrar categoria | Pela caixa "Criar uma categoria…" (nome e cor) no topo da tela de Categorias. Valida RN03 e RN04. |
| RF02 | Editar categoria | Clicar no cartão abre a categoria num modal (nome e cor), como na nota; a unicidade ignora a própria categoria. A cor também muda pelo ícone de paleta do cartão. |
| RF03 | Excluir categoria | Pelo ícone de lixeira do cartão ou do modal, com "Desfazer" por alguns segundos (RN07). Sem JavaScript, pela confirmação que mostra quantas notas perdem a categoria. |
| RF04 | Listar categorias | Mural de cartões na cor de cada categoria, na ordem arrastada pelo usuário (RF18; no empate e até ser arrastada, alfabética), com as 3 notas ativas mais recentes e a quantidade de notas ativas; a quantidade leva às notas da categoria. |

### 4.2 Notas

| ID | Funcionalidade | Critérios de aceite |
|---|---|---|
| RF05 | Cadastrar nota | Título, descrição, prioridade e categorias, pela caixa "Criar uma nota…" ou pelo formulário. Com o mural filtrado por uma categoria, a caixa já vem com ela marcada. A tecla N leva o cursor para a caixa. |
| RF06 | Editar nota | Permite alterar todos os campos. Clicar no cartão abre a nota num modal por cima do mural, sem trocar de página; ao salvar, o modal fecha e só o mural é atualizado, sem recarregar a página, e fechar com alterações pede confirmação. O modal também oferece "Excluir" (RF07). Sem JavaScript, abre a página de edição, que volta para a lista de onde veio. |
| RF07 | Excluir nota | Pelo modal: o cartão some e o aviso oferece "Desfazer" por alguns segundos (RN06). Sem JavaScript, exclusão física depois de confirmação. |
| RF08 | Visualizar nota | Mostra todos os campos e as datas. |
| RF09 | Listar notas | Só notas não arquivadas, num mural de cartões; prioridade indicada pela cor e pelo nome, e as categorias como etiquetas. Sem título, o cartão mostra o início da descrição. |
| RF10 | Filtrar por categoria | Clicar numa etiqueta do cartão, ou na quantidade de notas no cartão da categoria, mostra só as notas dela (`?categoria=`). Acima do mural, uma linha com "Todas" e cada categoria filtra com um clique e marca a atual. Vale também em "Arquivadas". |
| RF11 | Buscar por texto | **Retirada da interface** (02/12/2026, a pedido): o header não tem mais campo de busca. O filtro do domínio ainda aceita `?busca=` no título, na descrição e nos itens da lista. |
| RF12 | Ordenar | Por prioridade (padrão: Alta → Baixa, desempate pela data de criação mais recente), pelas mais recentes, pelas mais antigas ou "Personalizada" (a ordem arrastada, RF18). |
| RF13 | Arquivar / desarquivar | Ação na listagem e nos detalhes; visão separada "Arquivadas" com ordenação (RF12). No mural, o cartão sai na hora e o aviso oferece "Desfazer". |
| RF15 | Cor do cartão | Ícone de paleta em cada cartão, com 11 cores escuras e pouco saturadas além da padrão; a cor muda na hora, sem recarregar. Também no formulário. |
| RF16 | Lista de tarefas | Botão "Nova lista" na caixa de criação e editor de lista no formulário (Enter vai para o próximo item). No cartão, os itens têm caixas de seleção que salvam na hora; concluídos ficam riscados no fim, com o progresso ("2 de 6 concluídos"). No modal, uma nota sem lista ganha uma com "Adicionar lista". |
| RF18 | Arrastar cartões | Notas e categorias são reordenadas arrastando o cartão (mouse: segurar e mover; toque: segurar um instante e mover; teclado: Alt+setas). Nas notas, a ordem arrastada vira a ordenação "Personalizada": arrastar em outra ordenação passa para ela, e as outras continuam disponíveis; notas novas entram no topo. Num mural filtrado ou numa seção ("Fixadas"/"Outras"), só os cartões mostrados trocam de lugar entre si. Nas categorias, a ordem arrastada substitui a alfabética em toda parte (mural, linha de filtro, etiquetas); categorias novas entram no fim. |
| RF17 | Fixar nota | Alfinete no canto do cartão (aparece ao passar o mouse; fica à vista na nota fixada). As notas fixadas ficam na seção "Fixadas", no topo do mural, e as demais em "Outras", cada seção com a ordenação escolhida (RN12). |


---

## 5. Telas

| Tela | Funcionalidades |
|---|---|
| Lista de notas (ordenação, filtro por categoria, fixadas, arrastar) | RF09, RF10, RF12, RF13, RF15, RF16, RF17, RF18 |
| Notas arquivadas | RF13 (+ RF10, RF12) |
| Categorias | RF01, RF02, RF03, RF04, RF18 |
| Confirmar exclusão de categoria | RF03 |
| Cadastrar / Editar nota | RF05, RF06, RF15, RF16 |
| Detalhes da nota | RF08, RF13, RF16 |
| Confirmar exclusão de nota | RF07 |
| Página de erro | Mensagem amigável em português para 404, 400, 405 e erros inesperados |

Cores da prioridade: **Alta** → vermelho, **Média** → azul, **Baixa** → verde. Aparecem como bolinhas ao lado do nome da prioridade, na escolha e no cartão; a cor nunca é a única informação. A cor da categoria aparece como um quadradinho, para não ser confundida com a prioridade.

**Interface:** Google Keep melhorado, minimalista e moderno, em tema escuro: fundo cinza escuro, cartões num cinza um pouco mais claro com borda sutil, texto claro, uma única família tipográfica (Instrument Sans) e o roxo como única cor de ação, sem gradientes, brilhos ou animações decorativas. Não há barra lateral nem campo de busca: o header, numa linha só e centralizada, traz a marca e as seções Notas, Categorias e Arquivadas em abas sem moldura, de cantos quase retos, só a atual preenchida (no celular, só os ícones). A página inicial é a lista de notas: uma caixa "Criar uma nota…" no topo, centralizada, que se abre ao clicar (título, descrição e prioridade); sem notas, a página mostra só essa caixa no centro da tela. As notas aparecem num mural de cartões em alvenaria (alturas variáveis, sem lacunas), centralizado e com a largura das colunas ocupadas, com a linha de categorias, a quantidade e a ordenação acima. As ações do cartão (paleta, arquivar) aparecem por cima do canto ao passar o mouse, sem reservar espaço. A marca no header usa o mesmo símbolo do favicon (quadrado roxo com o "R") ao lado do nome "RechKeeper" numa palavra só, contínua e levemente inclinada; no celular, só o símbolo. Um rodapé discreto, no fim de todas as páginas, identifica o trabalho: "RechKeeper, por Anthoni da Luz – Trabalho do curso da Academia do Programador – Desenvolvimento Agêntico – ano". "Academia do Programador" é um link que abre a imagem da Academia (`wwwroot/img/academia-do-programador.png`) numa janela por cima da página.

---

## 6. Roadmap

| Fase | Entregas | Situação |
|---|---|---|
| **0. Setup** | Solução e projetos, referências entre camadas, banco de dados, layout base | ✅ Concluída |
| **1. Categorias** | CRUD completo de categorias, testes | ✅ Concluída |
| **2. Notas** | CRUD de notas com seleção de categorias, testes | ✅ Concluída |
| **3. Organização** | Filtro por categoria, busca por texto, ordenação por prioridade/data | ✅ Concluída |
| **4. Arquivamento** | Arquivar/desarquivar, visão de arquivadas | ✅ Concluída |
| **5. Polimento** | Mensagens de feedback, páginas de erro, revisão de UX e testes | ✅ Concluída |
| **Entrega final** | Novo nome (RechKeeper); interface estilo Google Keep em tema escuro, com header numa linha no lugar da barra lateral; nota só com descrição e cores novas de prioridade; **categorias removidas** (migration `RemoveCategorias`) | ✅ Concluída |
| **Cor e lista de tarefas** | Ícone de paleta no cartão (RF15) e listas com caixas de seleção (RF16); migration `AdicionaCorEListaDeTarefas` | ✅ Concluída |
| **Edição em modal** | A nota abre num modal no próprio mural (RF06) | ✅ Concluída |
| **Categorias** | Tela de Categorias no estilo da de Notas (RF01–RF04), categorias com cor, etiquetas nos cartões e filtro por categoria (RF10); migration `AdicionaCategoriasComCor` | ✅ Concluída |
| **Usabilidade** | "Desfazer" no lugar da confirmação (RN06, RN07), mural atualizado sem recarregar (RF06), menos avisos (RN13), linha de categorias (RF10), notas fixadas (RF17), prévia no cartão de categoria (RF04) e ajustes visuais; migration `AdicionaNotaFixada` | ✅ Concluída |
| **Arrastar cartões** | Notas e categorias reordenadas arrastando (RF18), ordenação "Personalizada" (RF12); migration `AdicionaOrdemManual` | ✅ Concluída |
| **Renomeação e refinamento** | Solução, projetos e namespaces com o nome RechKeeper (o banco mantém o nome `NoteKeeperDb` e as notas cadastradas); cores de cartão mais suaves, mural centralizado, header em abas, textos unificados, atalho N para criar nota (RF05), progresso da lista no cartão (RF16) e "Adicionar lista" no modal | ✅ Concluída |

### Ideias futuras (pós-MVP)

- Autenticação e notas por usuário.
- Paginação da listagem.
- Lixeira (soft delete) com restauração.

---

## 7. Questões resolvidas

- [x] Categorias: removidas na entrega final (02/12/2026) e **recriadas** em 03/12/2026, a pedido, com nome e cor, numa tela própria no estilo da de Notas; a nota pode ter várias.
- [x] Quadro em colunas no estilo do Trello: **não**. A página de notas é o mural de cartões.
- [x] Barra lateral: **não**. A navegação fica no header.
- [x] Busca na visão de arquivadas: **sim**, enquanto havia busca. A visão "Arquivadas" tem a mesma ordenação da listagem principal.
- [x] Campo de busca no header: **retirado** (02/12/2026). O header fica só com a marca e as seções.

Não há questões em aberto no momento.
