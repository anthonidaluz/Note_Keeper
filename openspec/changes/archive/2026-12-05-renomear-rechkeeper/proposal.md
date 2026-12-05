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
