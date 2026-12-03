# RechKeeper — PRD (Product Requirements Document)

> Documento vivo. Registra a visão do produto, o escopo do MVP e os requisitos funcionais.
> Decisões técnicas ficam em [tdd.md](tdd.md).
> Última atualização: 02/12/2026: entrega final. A aplicação passa a se chamar RechKeeper, com interface no estilo Google Keep, tema escuro e header numa linha só. As **categorias foram removidas** do produto; a nota pode ter só descrição e a prioridade usa vermelho, azul e verde.

---

## 1. Visão

O **RechKeeper** (antes NoteKeeper) é uma aplicação web para criar e organizar anotações. Cada nota tem **título** e/ou **descrição** e uma **prioridade**, e pode ser arquivada. As categorias existiram até a entrega final e foram removidas.

### Objetivos

- Registrar notas de forma rápida e simples.
- Encontrar notas com facilidade: ordenação por prioridade ou por data e arquivamento do que não está em uso.

### Fora do escopo (MVP)

- Autenticação e multiusuário (uso único; pode entrar numa versão futura).
- Categorias (removidas na entrega final).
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

---

## 3. Regras de negócio

| # | Regra |
|---|---|
| RN01 | A nota deve ter título, descrição ou pelo menos um item na lista; nota vazia é recusada com "Informe um título, uma descrição ou um item da lista.". Sem título, a nota é exibida pelo início da descrição (ou, só com lista, pelo primeiro item). |
| RN02 | Título da nota: até 100 caracteres. Descrição: até 1000. |
| RN03–RN05 | *Removidas na entrega final* (regras de categoria). |
| RN06 | A exclusão de nota é física, depois de confirmação na tela. |
| RN07 | *Removida na entrega final* (exclusão de categoria). |
| RN08 | Notas arquivadas não aparecem na listagem padrão, só na visão "Arquivadas", que tem a mesma ordenação. Podem ser desarquivadas. |
| RN09 | A data de criação é definida automaticamente; a data de atualização é atualizada a cada edição, mudança de arquivamento, troca de cor ou marcação de item. |
| RN10 | Itens da lista mantêm a ordem informada; itens sem texto são ignorados. Excluir a nota exclui os itens. |
| RN10 | *Removida na entrega final* (criação de categorias). |

---

## 4. Funcionalidades (MVP)

### 4.1 Categorias

*Removidas na entrega final* (RF01–RF04: cadastrar, editar, excluir e listar categorias).

### 4.2 Notas

| ID | Funcionalidade | Critérios de aceite |
|---|---|---|
| RF05 | Cadastrar nota | Título, descrição e prioridade, pela caixa "Criar uma nota…" ou pelo formulário. |
| RF06 | Editar nota | Permite alterar todos os campos. Clicar no cartão abre a nota num modal por cima do mural, sem trocar de página; ao salvar, o mural recarrega no mesmo lugar, e fechar com alterações pede confirmação. O modal também oferece "Excluir". Sem JavaScript, abre a página de edição, que volta para a lista de onde veio. |
| RF07 | Excluir nota | Exclusão física depois de confirmação. |
| RF08 | Visualizar nota | Mostra todos os campos e as datas. |
| RF09 | Listar notas | Só notas não arquivadas, num mural de cartões; prioridade indicada pela cor e pelo nome. Sem título, o cartão mostra o início da descrição. |
| RF10 | Filtrar por categoria | *Removido na entrega final.* |
| RF11 | Buscar por texto | **Retirada da interface** (02/12/2026, a pedido): o header não tem mais campo de busca. O filtro do domínio ainda aceita `?busca=` no título, na descrição e nos itens da lista. |
| RF12 | Ordenar | Por prioridade (padrão: Alta → Baixa, desempate pela data de criação mais recente), pelas mais recentes ou pelas mais antigas. |
| RF13 | Arquivar / desarquivar | Ação na listagem e nos detalhes; visão separada "Arquivadas" com ordenação (RF12). |
| RF15 | Cor do cartão | Ícone de paleta em cada cartão, com 11 cores escuras além da padrão; a cor muda na hora, sem recarregar. Também no formulário. |
| RF16 | Lista de tarefas | Botão "Nova lista" na caixa de criação e editor de lista no formulário (Enter vai para o próximo item). No cartão, os itens têm caixas de seleção que salvam na hora; concluídos ficam riscados no fim. |


---

## 5. Telas

| Tela | Funcionalidades |
|---|---|
| Lista de notas (ordenação) | RF09, RF12, RF13, RF15, RF16 |
| Notas arquivadas | RF13 (+ RF12) |
| Cadastrar / Editar nota | RF05, RF06, RF15, RF16 |
| Detalhes da nota | RF08, RF13, RF16 |
| Confirmar exclusão de nota | RF07 |
| Página de erro | Mensagem amigável em português para 404, 400, 405 e erros inesperados |

Cores da prioridade: **Alta** → vermelho, **Média** → azul, **Baixa** → verde. Aparecem como bolinhas ao lado do nome da prioridade, na escolha e no cartão; a cor nunca é a única informação.

**Interface:** Google Keep melhorado, minimalista e moderno, em tema escuro: fundo cinza escuro, cartões num cinza um pouco mais claro com borda sutil, texto claro, uma única família tipográfica (Instrument Sans) e o roxo como única cor de ação, sem gradientes, brilhos ou animações decorativas. Não há barra lateral nem campo de busca: o header, numa linha só e centralizada, traz a marca e as seções Notas e Arquivadas em botões de cantos quase retos. A página inicial é a lista de notas: uma caixa "Criar uma nota…" no topo, centralizada, que se abre ao clicar (título, descrição e prioridade); sem notas, a página mostra só essa caixa no centro da tela. As notas aparecem num mural de cartões em alvenaria (alturas variáveis, sem lacunas), com a quantidade e a ordenação num controle compacto acima.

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

### Ideias futuras (pós-MVP)

- Autenticação e notas por usuário.
- Marcadores (como os do Google Keep), se a organização por tema voltar a ser necessária.
- Paginação da listagem.
- Lixeira (soft delete) com restauração.

---

## 7. Questões resolvidas

- [x] Categorias: **removidas** na entrega final (02/12/2026). As notas ficam só com título, descrição, prioridade e arquivamento.
- [x] Quadro em colunas no estilo do Trello: **não**. A página de notas é o mural de cartões.
- [x] Barra lateral: **não**. A navegação fica no header.
- [x] Busca na visão de arquivadas: **sim**, enquanto havia busca. A visão "Arquivadas" tem a mesma ordenação da listagem principal.
- [x] Campo de busca no header: **retirado** (02/12/2026). O header fica só com a marca e as seções.

Não há questões em aberto no momento.
