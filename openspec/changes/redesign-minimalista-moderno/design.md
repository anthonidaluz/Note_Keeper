# Design: redesign minimalista e moderno

## Contexto

A interface é ASP.NET Core MVC com Razor, Bootstrap 5 (só grid, offcanvas e utilitários) e um único `wwwroot/css/site.css` de cerca de 1.500 linhas, que sobrepõe o Bootstrap com tokens próprios. O tema atual é o "caderno": fundo `#f5f6f3`, Source Serif 4 nos títulos, Public Sans no texto e prioridade como marca-texto. Parte do CSS é de telas que já não existem (`.lista-notas`, `.nota-item`, `.anotar`, `.resumo-texto`, `.secao-titulo`).

O comportamento progressivo fica em `wwwroot/js/site.js`: barra lateral recolhível com `localStorage`, caixa de criação que abre e fecha, envio automático do formulário de busca e avisos que somem sozinhos. Tudo funciona sem JavaScript, e esse princípio continua. A motivação está em `proposal.md`; os requisitos, em `specs/interface-web/spec.md`.

## Objetivos e não objetivos

**Objetivos**
- Trocar a linguagem visual inteira com um conjunto pequeno de tokens, reescrevendo o `site.css` do zero em vez de remendá-lo.
- Concentrar a ousadia num único elemento, a caixa de criação, e deixar o resto quieto.
- Manter o HTML semântico e o funcionamento sem JavaScript.

**Não objetivos**
- Tema escuro.
- Trocar o Bootstrap ou adotar outro framework de CSS ou de JavaScript.
- Edição de nota dentro do próprio cartão; a edição continua na página "Editar".
- Mudanças em controllers, além de expor à barra superior o contexto atual (ação e categoria).

## Decisões

### 1. Tokens visuais

| Token | Valor | Uso |
|---|---|---|
| `--fundo` | `#f4f5f7` | fundo da página, cinza frio (não creme) |
| `--superficie` | `#ffffff` | caixa de criação, cartões, formulários |
| `--linha` | `#e3e6eb` | contorno de cartões e divisórias |
| `--texto` | `#16191f` | texto principal |
| `--texto-suave` | `#5b626d` | datas, metadados (contraste 6,1:1 sobre o branco) |
| `--acao` | `#2347b5` | única cor de ação: links, botão principal, foco |
| `--prio-alta` / `--prio-media` / `--prio-baixa` | `#d92d20` / `#e0a106` / `#98a2b3` | só no ponto de prioridade |

O ponto de prioridade é um elemento de 8 px. O rótulo ao lado é escrito na cor `--texto-suave`, e por isso o amarelo não precisa ter contraste de texto.

Alternativa descartada: manter o fundo "papel" `#f5f6f3` levemente quente. Ele é o que dá o ar de caderno que o usuário quer deixar para trás.

### 2. Tipografia: uma família, Instrument Sans

A Instrument Sans é uma fonte variável (licença OFL), geométrica com leve personalidade, e substitui as duas famílias atuais. O arquivo `.woff2` (latin, eixo `wght`) fica em `wwwroot/lib/fontes/` e é carregado com `preload`. A escala tem razão 1,2 (13 / 15 / 16 / 19 / 23 / 28 px). A hierarquia vem de peso e tamanho, sem caixa alta nem espaçamento largo em rótulos. Números de datas usam `font-variant-numeric: tabular-nums`.

Alternativas: Inter (padrão demais) e manter a Public Sans sozinha (segura, mas com ar institucional). Se o arquivo da Instrument Sans não puder ser obtido, o plano B é a Public Sans, que já está no projeto. A Source Serif 4 é removida.

### 3. Hierarquia por elevação: caixa elevada, cartões planos

- **Caixa de criação:** é o elemento de destaque. Raio de 16 px, uma única sombra suave e largura máxima de 600 px. Fechada, tem a altura de uma linha generosa (56 px); ao abrir, ganha um contorno azul fino no foco.
- **Cartões:** planos, com contorno de 1 px em `--linha`, raio de 10 px e sem sombra. Ao passar o mouse, só o contorno escurece.
- **Botões:** raio de 8 px. O raio muda conforme o papel do elemento, para fugir do visual de "kit de cartões" com o mesmo raio e a mesma sombra em tudo.

### 4. Quadro em alvenaria que preserva a ordem por linha

A ordenação (prioridade ou data) precisa ser lida da esquerda para a direita, linha a linha. Colunas CSS (`columns`) encheriam a primeira coluna de cima a baixo e embaralhariam essa leitura. Por isso:

- **Base sem JavaScript:** CSS Grid com `repeat(auto-fill, minmax(240px, 1fr))` e linhas de altura automática. Fica correto, só que com lacunas.
- **Melhoria com JavaScript:** `grid-auto-rows: 4px`, e um script pequeno calcula para cada cartão `grid-row-end: span N` a partir da altura real. Ele recalcula com `ResizeObserver` no quadro e quando as fontes terminam de carregar.
- A ordem do DOM continua sendo a da ordenação, então o teclado e o leitor de tela seguem a mesma ordem.

Alternativas descartadas: `grid-template-rows: masonry`, que tem suporte experimental, e uma biblioteca externa de alvenaria, porque o projeto não usa dependências de JavaScript além do Bootstrap e do jQuery de validação.

### 5. Busca na barra superior

O `_Layout` ganha um formulário GET na barra superior. O destino depende da página atual:
- Em `Notas/Index` e `Notas/Arquivadas`, envia para a própria ação e preserva `categoria` e `ordenacao` em campos ocultos.
- Em qualquer outra página (categorias, detalhes, formulários), envia para `Notas/Index`.

O contexto vem de `ViewContext.RouteData` e da query string, encapsulado num view component `BarraSuperior`, no mesmo padrão do `BarraLateral` que já existe. Assim o layout não ganha lógica. O formulário de busca some de `_Listagem.cshtml`. A ordenação fica num formulário próprio acima do quadro, com `busca` e `categoria` ocultos, e reaproveita o envio automático do `site.js`.

No celular (abaixo de 576 px), a busca ocupa a largura toda e a marca sai da barra; o botão de menu continua.

### 6. Movimento só como resposta

Só duas transições continuam: abrir e fechar a caixa de criação (altura de `0fr` para `1fr`, 180 ms) e a entrada e saída dos avisos. As duas ficam desligadas com `prefers-reduced-motion: reduce`. A troca suave de página por `view-transition` é removida.

### 7. Reescrita do CSS em vez de remendo

O `site.css` é reescrito em seções: tokens, base, estrutura, barra superior, barra lateral, caixa, quadro e cartões, formulários, páginas secundárias, avisos e utilitários. O CSS morto sai junto. A especificidade fica plana: uma classe por regra e nada de seletores por elemento disputando com as classes.

## Riscos e trocas

- **[Risco]** A alvenaria por JavaScript pode piscar no primeiro desenho. → Mitigação: o script roda logo após o quadro, antes da primeira pintura (inline ou `defer`), e o estado sem JavaScript já é um grid legível.
- **[Risco]** Classes de views removidas ou renomeadas podem deixar telas sem estilo. → Mitigação: a lista de tarefas percorre todas as 25 views e termina com uma verificação manual tela a tela, em 1280 px e 360 px.
- **[Troca]** Fonte nova acrescenta cerca de 40 KB. → Compensa porque substitui duas famílias (Public Sans e Source Serif 4, com itálico).
- **[Risco]** O amarelo do ponto de prioridade tem pouco contraste sobre o branco. → Mitigação: o ponto é complemento; o rótulo em texto carrega a informação, como pede a spec.

## Plano de migração

Mudança só de apresentação, sem migration de banco. É implementada na branch `feature/redesign-minimalista-moderno` e integrada com merge `--no-ff`. Para reverter, basta reverter o merge.
