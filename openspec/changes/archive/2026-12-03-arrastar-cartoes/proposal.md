# Proposta

## Por quê

A pessoa quer arrumar o mural do jeito dela: pôr uma nota ao lado de outra relacionada, ou deixar as categorias mais usadas no começo. Hoje a ordem só vem do seletor (prioridade ou data) e, nas categorias, é sempre alfabética.

## O que muda

- **Arrastar cartões** de notas e de categorias. Mouse: segurar e mover. Toque: segurar um instante e mover (deslizar continua rolando a página). Teclado: Alt+setas.
- **Notas:** a ordem arrastada vira a nova ordenação "Personalizada". Arrastar em outra ordenação passa o mural para ela; as outras continuam no seletor. Notas novas entram no topo. Num mural filtrado ou numa seção ("Fixadas"/"Outras"), só os cartões mostrados trocam de lugar entre si.
- **Categorias:** a ordem arrastada substitui a alfabética em toda parte (mural, linha de filtro, etiquetas). Categorias novas entram no fim.
- Migration `AdicionaOrdemManual` (coluna `Posicao` em `Notas` e `Categorias`).

## Capacidades

### Novas capacidades

Nenhuma.

### Capacidades modificadas

- `organizacao-notas`: ordem manual de notas e categorias.
- `interface-web`: arrastar cartões e a ordenação "Personalizada".
