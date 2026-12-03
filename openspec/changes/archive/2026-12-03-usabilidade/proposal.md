# Proposta

## Por quê

Com categorias e edição em modal prontas, o uso diário ainda tinha atritos: uma página inteira só para confirmar a exclusão, a tela piscando ao salvar no modal, avisos a cada edição, o filtro por categoria escondido nas etiquetas e nenhuma forma de deixar uma nota importante à vista. No visual, a caixa de criação piscava ao carregar, os cartões reservavam uma faixa vazia para os ícones, a cor da categoria se confundia com a da prioridade, o cartão de categoria era vazio e o header escondia os nomes das seções cedo demais.

## O que muda

- **"Desfazer" no lugar da confirmação:** arquivar, desarquivar e excluir (nota pelo modal, categoria pelo cartão ou modal) acontecem na hora no mural, com um aviso que oferece "Desfazer" por alguns segundos. Sem JavaScript, continuam a confirmação e o aviso de antes.
- **Salvar sem recarregar:** salvar no modal fecha o modal e atualiza só o mural, sem recarregar a página.
- **Menos avisos:** criar e editar não mostram mais aviso.
- **Linha de categorias:** acima do mural, "Todas" e cada categoria filtram com um clique (substitui o "Trabalho ✕").
- **Notas fixadas:** alfinete no cartão; as fixadas ficam na seção "Fixadas", no topo, e as demais em "Outras". Arquivar desafixa. Migration `AdicionaNotaFixada`.
- **Visual:** a caixa de criação nasce fechada (sem piscar); as ações do cartão aparecem por cima do canto ao passar o mouse; a cor da categoria vira um quadradinho; o cartão de categoria mostra as 3 notas mais recentes; o header mantém os nomes das seções até a largura de celular; a descrição se chama "Descrição" na caixa e no modal.

## Capacidades

### Novas capacidades

Nenhuma.

### Capacidades modificadas

- `organizacao-notas`: a nota pode ser fixada.
- `interface-web`: "Desfazer", mural atualizado no lugar, menos avisos, linha de categorias, seções de fixadas e os ajustes visuais.
