# Tarefas

## 1. Domínio e persistência

- [x] 1.1 Enum `Cor` e `Nota.DefinirCor`, com validação da cor
- [x] 1.2 `ItemChecklist` e `DadosItemChecklist`; a nota substitui a lista mantendo o registro dos itens existentes
- [x] 1.3 `Nota.AlternarItem`; nota válida com título, descrição ou item; limites de 50 itens e 200 caracteres
- [x] 1.4 Busca também nos itens (`FiltroNotas`)
- [x] 1.5 Mapeamento `OwnsMany` (`ItensChecklist`) e migration `AdicionaCorEListaDeTarefas`

## 2. Aplicação

- [x] 2.1 `DadosNotaDto` e `NotaDto` com cor e itens
- [x] 2.2 `DefinirCorAsync` e `AlternarItemAsync`

## 3. Interface

- [x] 3.1 Ícone de paleta no cartão (`_MenuCor`, com `<details>`) e troca de cor sem recarregar
- [x] 3.2 Escolha de cor no formulário (`_EscolhaCor`), com a folha na cor escolhida
- [x] 3.3 Editor da lista (`_EditorLista`) no formulário e na caixa de criação, com "Nova lista"
- [x] 3.4 Itens marcáveis no cartão e nos detalhes (`_ListaCartao`), sem recarregar
- [x] 3.5 Cartão só com lista: título derivado escondido, só para leitores de tela

## 4. Testes e documentação

- [x] 4.1 Testes de domínio, de aplicação e de integração (cor, itens, busca, exclusão em cascata)
- [x] 4.2 PRD, TDD e specs
