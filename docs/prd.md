# NoteKeeper — PRD (Product Requirements Document)

> Documento vivo. Registra a visão do produto, o escopo do MVP e os requisitos funcionais.
> Decisões técnicas ficam em [tdd.md](tdd.md).
> Última atualização: 02/12/2026: quadro estilo Trello (colunas por categoria, arrastar e soltar, ordem manual).

---

## 1. Visão

O **NoteKeeper** é uma aplicação web para criar e organizar anotações. Cada nota tem **título** e/ou **descrição** e uma **prioridade**, e pode ser classificada em nenhuma, uma ou várias **categorias**. As notas ativas aparecem num **quadro em colunas**, no estilo do Trello: cada categoria é uma coluna, e os cartões podem ser arrastados para reordenar ou mudar de coluna.

### Objetivos

- Registrar notas de forma rápida e simples.
- Organizar notas com categorias flexíveis (relação muitos-para-muitos).
- Encontrar notas com facilidade: filtro por categoria, busca por texto e ordenação manual, por prioridade ou por data.
- Organizar visualmente: arrastar cartões entre colunas e reordenar cartões e colunas.

### Fora do escopo (MVP)

- Autenticação e multiusuário (uso único; pode entrar numa versão futura).
- Filtro por várias categorias ao mesmo tempo.
- Soft delete / lixeira.
- Anexos, compartilhamento, lembretes.

---

## 2. Conceitos do domínio

### Nota

| Campo | Regras |
|---|---|
| Título | Opcional, até 100 caracteres |
| Descrição | Opcional, até 1000 caracteres |
| Título ou descrição | Pelo menos um dos dois é obrigatório |
| Prioridade | Obrigatória: Baixa, Média ou Alta |
| Arquivada | Padrão: não arquivada |
| Data de criação | Definida na criação, imutável |
| Data de atualização | Atualizada a cada edição |
| Categorias | 0..N, cada vínculo com a posição da nota naquela coluna |
| Posição em "Sem categoria" | Ordem da nota na coluna "Sem categoria" |

### Categoria

| Campo | Regras |
|---|---|
| Título | Opcional, até 50 caracteres; vazio aparece como **"Sem nome"**. Quando preenchido, é **único** (sem diferenciar maiúsculas/minúsculas) |
| Posição | Ordem da coluna no quadro |
| Notas | 0..N |

### Relacionamento

- Uma nota pode ter várias categorias, e uma categoria pode estar em várias notas. No quadro, uma nota com duas categorias aparece nas duas colunas.
- **Excluir uma categoria desvincula as notas:** as notas continuam existindo.
- **Excluir uma nota** remove os vínculos dela; as categorias continuam existindo.

---

## 3. Regras de negócio

| # | Regra |
|---|---|
| RN01 | A nota deve ter título ou descrição; nota vazia é recusada com "Informe um título ou uma descrição.". Sem título, a nota é exibida pelo início da descrição. |
| RN02 | Título da nota: até 100 caracteres. Descrição: até 1000. |
| RN03 | Título da categoria: opcional, até 50 caracteres. Categoria sem título aparece como "Sem nome". |
| RN04 | Não podem existir duas categorias com o mesmo título preenchido (comparação sem diferenciar maiúsculas/minúsculas e ignorando espaços nas pontas). Várias categorias sem nome são permitidas. |
| RN05 | Uma nota pode ter de 0 a N categorias, sem repetir a mesma categoria. |
| RN06 | A exclusão de nota é física, depois de confirmação na tela. |
| RN07 | A exclusão de categoria desvincula as notas associadas (sem bloquear). A tela de confirmação informa quantas notas serão afetadas. |
| RN08 | Notas arquivadas não aparecem na listagem padrão, só na visão "Arquivadas", que tem a mesma busca, filtro e ordenação. Podem ser desarquivadas. |
| RN09 | A data de criação é definida automaticamente; a data de atualização é atualizada a cada edição ou mudança de arquivamento. |
| RN10 | Categorias são criadas na tela de categorias ou pelo "+ Adicionar coluna" do quadro. O formulário de nota apenas seleciona categorias que já existem. |
| RN11 | Ordem manual: cada coluna guarda a ordem dos seus cartões e o quadro guarda a ordem das colunas. "Sem categoria" é sempre a última coluna. Notas e colunas novas entram no fim. |
| RN12 | Mover uma nota entre colunas tira o vínculo com a coluna de origem e cria o da coluna de destino, mantendo as demais categorias. Se a nota já estiver no destino, o cartão da origem some sem duplicar. Notas arquivadas não podem ser movidas. |

---

## 4. Funcionalidades (MVP)

### 4.1 Categorias

| ID | Funcionalidade | Critérios de aceite |
|---|---|---|
| RF01 | Cadastrar categoria | Valida RN01, RN03 e RN04; mostra mensagem de sucesso/erro. |
| RF02 | Editar categoria | Mesmas validações; a unicidade ignora a própria categoria. |
| RF03 | Excluir categoria | Confirmação mostrando a quantidade de notas vinculadas; desvincula (RN07). |
| RF04 | Listar categorias | Na ordem das colunas do quadro, com a quantidade de notas de cada uma. |

### 4.2 Notas

| ID | Funcionalidade | Critérios de aceite |
|---|---|---|
| RF05 | Cadastrar nota | Título, descrição, prioridade e seleção múltipla de categorias que já existem (checkboxes, RN10). |
| RF06 | Editar nota | Permite alterar todos os campos, inclusive as categorias. |
| RF07 | Excluir nota | Exclusão física depois de confirmação. |
| RF08 | Visualizar nota | Mostra todos os campos, as categorias (badges) e as datas. |
| RF09 | Listar notas | Só notas não arquivadas, no quadro em colunas (RF14); prioridade indicada pela cor e pelo nome. |
| RF10 | Filtrar por categoria | Uma categoria por vez, ou a opção **"Sem categoria"**, ou **"Todas"**. |
| RF11 | Buscar por texto | Busca no título e na descrição, sem diferenciar maiúsculas/minúsculas; pode ser combinada com o filtro de categoria. |
| RF12 | Ordenar | Ordem manual (padrão no quadro, RN11), por prioridade (Alta → Baixa, desempate pela data de criação mais recente), pelas mais recentes ou pelas mais antigas. Fora da ordem manual, ou com busca, os cartões não são reordenados dentro da coluna, mas continuam podendo mudar de coluna. |
| RF13 | Arquivar / desarquivar | Ação no menu do cartão e nos detalhes; visão separada "Arquivadas" (lista de cartões) com busca (RF11), filtro (RF10) e ordenação (RF12). |

### 4.3 Quadro

| ID | Funcionalidade | Critérios de aceite |
|---|---|---|
| RF14 | Quadro em colunas | Uma coluna por categoria, na ordem salva, e "Sem categoria" por último. Cartão com faixa da cor da prioridade, título (ou início da descrição), resumo, outras categorias e data. |
| RF15 | Mover nota | Arrastar e soltar com mouse ou toque, dentro da coluna ou para outra (RN11, RN12), com marcador do lugar de destino, coluna de destino destacada e rolagem automática perto das bordas. Em caso de erro o cartão volta ao lugar e aparece um aviso. "Mover para…" no menu do cartão faz o mesmo por teclado e sem JavaScript, levando a nota para o fim da coluna. |
| RF16 | Reordenar colunas | Arrastar a coluna pela alça do cabeçalho; a ordem fica salva. |
| RF17 | Criar e renomear no quadro | "+ Adicionar nota" no rodapé de cada coluna cria a nota já com a categoria da coluna; "+ Adicionar coluna" cria uma categoria; o nome da coluna é editável no cabeçalho (vazio = "Sem nome"). |

---

## 5. Telas

| Tela | Funcionalidades |
|---|---|
| Quadro de notas (filtro, busca, ordenação) | RF09–RF17 |
| Notas arquivadas | RF13 (+ RF10–RF12) |
| Cadastrar / Editar nota | RF05, RF06 |
| Detalhes da nota | RF08, RF13 |
| Confirmar exclusão de nota | RF07 |
| Lista de categorias | RF04 |
| Cadastrar / Editar categoria | RF01, RF02 |
| Confirmar exclusão de categoria | RF03 |
| Página de erro | Mensagem amigável em português para 404, 400, 405 e erros inesperados |

Cores da prioridade: **Alta** → vermelho, **Média** → laranja, **Baixa** → verde. Aparecem como bolinhas ao lado do nome da prioridade (na escolha e no cartão) e como faixa no topo do cartão do quadro; a cor nunca é a única informação.

**Interface:** minimalista e moderna, no estilo do Google Keep: fundo cinza neutro, superfícies brancas, uma única família tipográfica (Instrument Sans) e o azul `#2347b5` como única cor de ação, sem gradientes, brilhos ou animações decorativas. Uma barra superior traz o menu, a marca e a busca de notas, presente em todas as páginas. A página inicial é o quadro: uma caixa "Criar uma nota…" no topo, centralizada, que se abre ao clicar (título, descrição, prioridade e categorias); sem notas nem categorias, a página mostra só essa caixa no centro da tela. Abaixo ficam as colunas lado a lado, com rolagem horizontal própria (no celular, uma coluna por vez, com encaixe), e a ordenação num controle compacto acima delas. Categorias seguem o mesmo padrão, com a caixa "Criar uma categoria…". Uma barra lateral dá acesso ao Quadro, às Arquivadas, às colunas (com contadores), a "+ Nova coluna" e a "Gerenciar categorias"; em telas largas ela recolhe para ícones (preferência mantida) e em telas estreitas vira gaveta.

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
| **Pós-MVP** | Redesign minimalista; quadro estilo Trello (RF14–RF17) | ✅ Concluída |

### Ideias futuras (pós-MVP)

- Autenticação e notas por usuário.
- Filtro por várias categorias (lógica E/OU).
- Cor ou ícone por categoria.
- Paginação da listagem.
- Lixeira (soft delete) com restauração.

---

## 7. Questões resolvidas

- [x] Criar categoria pelo formulário de nota: **não**. Categorias são criadas na tela de categorias ou como coluna no quadro; o formulário de nota apenas seleciona categorias que já existem.
- [x] Colunas do quadro: **as próprias categorias**, mantendo a relação N:N (uma nota com duas categorias aparece nas duas colunas).
- [x] Busca na visão de arquivadas: **sim**. A visão "Arquivadas" tem os mesmos recursos de busca, filtro por categoria e ordenação da listagem principal.

Não há questões em aberto no momento.
