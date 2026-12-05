# Proposta

## Por quê

A aplicação se chama RechKeeper desde a entrega final, mas a solução, os projetos, as pastas e os namespaces ainda usam o nome antigo NoteKeeper. O código deve ter o mesmo nome que o usuário vê.

## O que muda

- **Solução:** `NoteKeeper.slnx` passa a ser `RechKeeper.slnx`.
- **Projetos e pastas:** `RechKeeper.Dominio`, `RechKeeper.Aplicacao`, `RechKeeper.Infraestrutura`, `RechKeeper.WebApp` e os três projetos de teste `RechKeeper.*.Testes`.
- **Namespaces e usings:** `NoteKeeper.*` vira `RechKeeper.*`, inclusive nas views e nas migrations.
- **DbContext:** `NoteKeeperDbContext` vira `RechKeeperDbContext` (e o snapshot das migrations acompanha). O histórico de migrations do EF guarda só o identificador de cada migration, então nada é reaplicado.
- **Testes de integração:** banco temporário `RechKeeperTestes_{guid}` e variável `RECHKEEPER_TESTES_SQLSERVER`.
- **Documentação:** README, PRD e TDD com os novos nomes.

## Fora do escopo

- **Banco `NoteKeeperDb`:** mantém o nome, para continuar usando as notas já cadastradas (decisão do usuário).
- **Repositório no GitHub e pasta local** `Note_Keeper`: não mudam.
- Changes já arquivadas: são histórico e ficam como estão.

## Capacidades

### Novas capacidades

Nenhuma.

### Capacidades modificadas

Nenhuma: é uma renomeação técnica, sem mudança de comportamento.

## Refinamento visual e de uso (mesma branch)

A pedido do usuário, o acabamento visual e alguns ajustes de uso entraram nesta mesma mudança, sem abrir outra:

- **Cores dos cartões** em tons escuros pouco saturados, de luminosidade parecida; a marquinha da categoria usa a versão viva da cor (`--cor-ponto`).
- **Mural** com a largura das colunas ocupadas e centralizado, alinhado à linha de categorias, à quantidade e à ordenação.
- **Header** com abas sem moldura (só a atual preenchida); linhas do header e do rodapé de borda a borda (a faixa da barra de rolagem deixou de ser reservada; o modal compensa a largura dela).
- **Etiquetas e filtro de categoria** sem borda; **data do cartão** mais discreta.
- **Caixa de criação**: descrição cresce com o texto, sem alça de redimensionar; dica alinhada aos campos.
- **Textos**: "Cancelar" e "Criar nota" / "Criar categoria" nas caixas de criação; "Cancelar" e "Salvar" nos modais.
- **Modal da nota sem lista**: o editor fica escondido até "Adicionar lista".
- **Uso**: atalho N para criar nota; progresso da lista no cartão ("2 de 6 concluídos"); no celular, a linha de categorias esmaece na borda.
- **Correção**: o fundo dos botões do canto do cartão cobria parte do texto mesmo sem o mouse por cima.

### Capacidades modificadas

- `interface-web`: header, caixa de criação, mural, editor de lista no modal e itens marcáveis no cartão (spec principal atualizada).
