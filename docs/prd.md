# NoteKeeper — PRD (Product Requirements Document)

> Documento vivo. Registra a visão do produto, o escopo do MVP e os requisitos funcionais.
> Decisões técnicas ficam em [tdd.md](tdd.md).
> Última atualização: 01/12/2026: redesign minimalista e moderno da interface (MVP concluído nas fases 0 a 5).

---

## 1. Visão

O **NoteKeeper** é uma aplicação web para criar e organizar anotações. Cada nota tem **título**, **descrição** e **prioridade**, e pode ser classificada em nenhuma, uma ou várias **categorias**, que servem para filtrar as notas.

### Objetivos

- Registrar notas de forma rápida e simples.
- Organizar notas com categorias flexíveis (relação muitos-para-muitos).
- Encontrar notas com facilidade: filtro por categoria, busca por texto e ordenação por prioridade.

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
| Título | Obrigatório, 2 a 100 caracteres |
| Descrição | Opcional, até 1000 caracteres |
| Prioridade | Obrigatória: Baixa, Média ou Alta |
| Arquivada | Padrão: não arquivada |
| Data de criação | Definida na criação, imutável |
| Data de atualização | Atualizada a cada edição |
| Categorias | 0..N |

### Categoria

| Campo | Regras |
|---|---|
| Título | Obrigatório, 2 a 50 caracteres, **único** (sem diferenciar maiúsculas/minúsculas) |
| Notas | 0..N |

### Relacionamento

- Uma nota pode ter várias categorias, e uma categoria pode estar em várias notas.
- **Excluir uma categoria desvincula as notas:** as notas continuam existindo.
- **Excluir uma nota** remove os vínculos dela; as categorias continuam existindo.

---

## 3. Regras de negócio

| # | Regra |
|---|---|
| RN01 | Nota e categoria devem ter título. |
| RN02 | Título da nota: 2–100 caracteres. Descrição: até 1000. |
| RN03 | Título da categoria: 2–50 caracteres. |
| RN04 | Não podem existir duas categorias com o mesmo título (comparação sem diferenciar maiúsculas/minúsculas e ignorando espaços nas pontas). |
| RN05 | Uma nota pode ter de 0 a N categorias, sem repetir a mesma categoria. |
| RN06 | A exclusão de nota é física, depois de confirmação na tela. |
| RN07 | A exclusão de categoria desvincula as notas associadas (sem bloquear). A tela de confirmação informa quantas notas serão afetadas. |
| RN08 | Notas arquivadas não aparecem na listagem padrão, só na visão "Arquivadas", que tem a mesma busca, filtro e ordenação. Podem ser desarquivadas. |
| RN09 | A data de criação é definida automaticamente; a data de atualização é atualizada a cada edição ou mudança de arquivamento. |
| RN10 | Categorias são criadas só na tela de categorias. O formulário de nota apenas seleciona categorias que já existem. |

---

## 4. Funcionalidades (MVP)

### 4.1 Categorias

| ID | Funcionalidade | Critérios de aceite |
|---|---|---|
| RF01 | Cadastrar categoria | Valida RN01, RN03 e RN04; mostra mensagem de sucesso/erro. |
| RF02 | Editar categoria | Mesmas validações; a unicidade ignora a própria categoria. |
| RF03 | Excluir categoria | Confirmação mostrando a quantidade de notas vinculadas; desvincula (RN07). |
| RF04 | Listar categorias | Ordenadas por título, com a quantidade de notas de cada uma. |

### 4.2 Notas

| ID | Funcionalidade | Critérios de aceite |
|---|---|---|
| RF05 | Cadastrar nota | Título, descrição, prioridade e seleção múltipla de categorias que já existem (checkboxes, RN10). |
| RF06 | Editar nota | Permite alterar todos os campos, inclusive as categorias. |
| RF07 | Excluir nota | Exclusão física depois de confirmação. |
| RF08 | Visualizar nota | Mostra todos os campos, as categorias (badges) e as datas. |
| RF09 | Listar notas | Só notas não arquivadas; badge colorido para prioridade. |
| RF10 | Filtrar por categoria | Uma categoria por vez, ou a opção **"Sem categoria"**, ou **"Todas"**. |
| RF11 | Buscar por texto | Busca no título e na descrição, sem diferenciar maiúsculas/minúsculas; pode ser combinada com o filtro de categoria. |
| RF12 | Ordenar | Por prioridade (padrão: Alta → Baixa, desempate pela data de criação mais recente), pelas mais recentes ou pelas mais antigas. |
| RF13 | Arquivar / desarquivar | Ação na listagem e nos detalhes; visão separada "Arquivadas" com busca (RF11), filtro (RF10) e ordenação (RF12). |

---

## 5. Telas

| Tela | Funcionalidades |
|---|---|
| Lista de notas (filtro, busca, ordenação) | RF09–RF13 |
| Notas arquivadas | RF13 (+ RF10–RF12) |
| Cadastrar / Editar nota | RF05, RF06 |
| Detalhes da nota | RF08, RF13 |
| Confirmar exclusão de nota | RF07 |
| Lista de categorias | RF04 |
| Cadastrar / Editar categoria | RF01, RF02 |
| Confirmar exclusão de categoria | RF03 |
| Página de erro | Mensagem amigável em português para 404, 400, 405 e erros inesperados |

Cores da prioridade: **Alta** → vermelho, **Média** → amarelo, **Baixa** → cinza, exibidas como um ponto colorido ao lado do nome da prioridade (a cor nunca é a única informação).

**Interface:** minimalista e moderna, no estilo do Google Keep: fundo cinza neutro, superfícies brancas, uma única família tipográfica (Instrument Sans) e o azul `#2347b5` como única cor de ação, sem gradientes, brilhos ou animações decorativas. Uma barra superior traz o menu, a marca e a busca de notas, presente em todas as páginas. A página inicial é a lista de notas: uma caixa "Criar uma nota…" no topo do quadro, centralizada, que se abre ao clicar (título, descrição, prioridade e categorias); sem notas, a página mostra só essa caixa no centro da tela. As notas aparecem num quadro de cartões em alvenaria (alturas variáveis, sem lacunas), com a ordenação num controle compacto acima do quadro. Categorias seguem o mesmo padrão, com a caixa "Criar uma categoria…". Uma barra lateral recolhível dá acesso a Notas, Arquivadas e aos filtros por categoria.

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

### Ideias futuras (pós-MVP)

- Autenticação e notas por usuário.
- Filtro por várias categorias (lógica E/OU).
- Cor ou ícone por categoria.
- Paginação da listagem.
- Lixeira (soft delete) com restauração.

---

## 7. Questões resolvidas

- [x] Criar categoria pelo formulário de nota: **não**. Categorias são criadas só na tela de categorias; o formulário de nota apenas seleciona categorias que já existem.
- [x] Busca na visão de arquivadas: **sim**. A visão "Arquivadas" tem os mesmos recursos de busca, filtro por categoria e ordenação da listagem principal.

Não há questões em aberto no momento.
