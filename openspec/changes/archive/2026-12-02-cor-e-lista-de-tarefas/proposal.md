# Proposta

## Por quê

Depois da entrega final, faltam dois recursos que o Google Keep tem e que o RechKeeper ainda não oferece: pintar o cartão de uma cor, para distinguir notas de relance, e fazer listas de tarefas com caixas de seleção, para marcar o que já foi feito sem editar a nota.

## O que muda

- **Cor do cartão:** cada cartão ganha um ícone de paleta, ao lado do botão de arquivar, com 11 cores escuras além da padrão. A cor muda na hora, sem recarregar a página. O formulário de nota tem a mesma escolha.
- **Lista de tarefas:** a nota pode ter uma lista de itens com caixa de seleção. A caixa "Criar uma nota…" ganha o botão "Nova lista"; o formulário ganha o editor da lista. No cartão, marcar um item salva na hora.
- **Regra de nota:** a nota precisa de título, descrição **ou** pelo menos um item.
- **Busca:** o filtro do domínio também procura no texto dos itens.
- **Banco:** a migration `AdicionaCorEListaDeTarefas` cria a coluna `Cor` em `Notas` e a tabela `ItensChecklist`.

## Capacidades

### Capacidades modificadas

- `organizacao-notas`: conteúdo mínimo da nota, cor do cartão e lista de tarefas.
- `interface-web`: ícone de paleta no cartão, "Nova lista" na caixa de criação, editor da lista e itens marcáveis no cartão.

## Impacto

- Domínio: enum `Cor`, entidade `ItemChecklist` (dependente da nota), `Nota.DefinirCor` e `Nota.AlternarItem`.
- Aplicação: `ServicoNota.DefinirCorAsync` e `AlternarItemAsync`; `DadosNotaDto` e `NotaDto` com cor e itens.
- Infraestrutura: `OwnsMany` dos itens e a migration.
- WebApp: rotas `POST /notas/cor/{id}` e `POST /notas/alternar-item/{id}/{itemId}`, partials `_MenuCor`, `_EscolhaCor`, `_ListaCartao` e `_EditorLista`, CSS e JavaScript.
