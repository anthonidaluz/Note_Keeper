# Proposta: quadro estilo Trello

## Por quê

O quadro em alvenaria mostra as notas, mas não deixa o usuário **mexer** nelas: a organização depende de filtros e de abrir o formulário de edição. O usuário quer uma experiência mais fluida e visual, como no Trello: colunas por categoria, prioridade por cor e cartões que se movem com o mouse ou com o dedo, com a ordem salva.

## O que muda

- **Quadro de colunas.** A página de notas ativas passa a mostrar uma coluna por categoria, mais a coluna fixa "Sem categoria", com rolagem horizontal. Uma nota com várias categorias aparece em cada coluna dela. A caixa central "Criar uma nota…" continua no topo.
- **Arrastar e soltar.** Os cartões podem ser reordenados dentro da coluna e movidos entre colunas, com feedback visual de onde vão cair. Mover entre colunas troca só o vínculo da coluna de origem pelo da de destino. A ordem fica salva. As colunas também podem ser reordenadas.
- **Alternativa acessível.** "Mover para…" no cartão faz o mesmo sem arrastar: por teclado, no celular e sem JavaScript.
- **Prioridade por cor:** alta vermelho, média **laranja**, baixa **verde**, escolhida por bolinhas coloridas. **BREAKING (visual):** média deixa de ser amarela e baixa deixa de ser cinza.
- **Título e nome opcionais.** Uma nota precisa de título **ou** descrição. Uma categoria pode ficar sem nome ("Sem nome") e continua selecionável. Nomes preenchidos continuam únicos.
- **Criação no quadro.** "+ Adicionar nota" no rodapé de cada coluna e "+ Adicionar coluna" depois da última, com renomeação do cabeçalho no próprio lugar.
- **Barra lateral reorganizada.** Grupos claros, contadores por coluna e "+ Nova coluna". Recolhida no desktop, mostra só os ícones.
- **Ordenação.** Nova ordem "Manual", que é a padrão do quadro. As ordens por prioridade e por data continuam valendo dentro de cada coluna.
- **Mantido:** "Arquivadas" (quadro em alvenaria), busca, filtro por categoria, detalhes, edição, exclusão, arquivamento e página de categorias.

## Capacidades

### Novas capacidades
- `organizacao-notas`: organização das notas em colunas por categoria, a ordem manual persistida e a movimentação de notas entre colunas e de colunas entre si.

### Capacidades modificadas
- `interface-web`:
  - o quadro de cartões passa a ser de colunas;
  - o indicador de prioridade ganha as novas cores;
  - a barra lateral é reorganizada e recolhe para ícones;
  - o estado vazio considera as colunas;
  - a caixa de criação aceita nota sem título.

## Impacto

- **Domínio:** regras de validação de `Nota` e `Categoria`, nova junção `NotaCategoria` com posição, posições em `Nota` e `Categoria` e ordenação `Manual`.
- **Banco:** migration com três colunas novas, preenchidas com a ordem atual, e índice único de título de categoria filtrado.
- **Aplicação:** `ServicoNota.MoverAsync`, `ServicoCategoria.ReordenarAsync` e consulta do quadro.
- **Web:**
  - rotas JSON `POST /notas/mover` e `POST /categorias/reordenar` (com antiforgery) e `urlRetorno` em categorias;
  - novas views do quadro e reescrita da barra lateral;
  - SortableJS servida localmente.
- **Testes:** atualização dos testes de título obrigatório e novos testes de movimentação, ordem e índice filtrado.
- **Documentação:** PRD (regras e funcionalidades) e TDD.
