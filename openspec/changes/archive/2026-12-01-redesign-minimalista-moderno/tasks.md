# Tarefas

## 1. Preparação

- [x] 1.1 Criar a branch `feature/redesign-minimalista-moderno` a partir do `main` e confirmar com `git branch --show-current`
- [x] 1.2 Baixar a Instrument Sans variável (latin, `wght`, `.woff2`) e a licença OFL para `wwwroot/lib/fontes/`. Verificar que o arquivo abre e tem menos de 60 KB. Se não for possível obtê-la, registrar a troca pelo plano B (Public Sans) no `design.md`

## 2. Base visual (tokens, tipografia e estrutura)

- [x] 2.1 Reescrever o início do `site.css` com `@font-face` da Instrument Sans, os tokens do design (cores, escala 1,2 e raios 16/10/8), a base e o foco visível. Verificar abrindo `/notas`: fonte nova aplicada, sem gradiente ou sombra decorativa
- [x] 2.2 Atualizar o `_Layout.cshtml` com o `preload` da nova fonte, `theme-color` `#f4f5f7` e sem a referência à serifa. Verificar que nenhuma requisição a `source-serif-4*` aparece na aba Rede
- [x] 2.3 Reescrever no CSS a estrutura com a barra lateral recolhível (larga) e em gaveta (estreita), mantendo `site.js` e `localStorage`. Verificar que recolher, recarregar e continuar recolhida funciona sem piscar, e que em 360 px a gaveta abre e fecha

## 3. Barra superior com busca

- [x] 3.1 Criar o view component `BarraSuperior` e o ViewModel que resolve o destino da busca (`Notas/Index` ou `Notas/Arquivadas`) e os campos ocultos `categoria` e `ordenacao` a partir da rota e da query. Verificar com `dotnet build` sem avisos
- [x] 3.2 Renderizar a barra superior no `_Layout` (menu, marca e busca GET) e estilizar; abaixo de 576 px a busca ocupa a largura toda. Verificar por HTTP que `/notas?busca=x&categoria=<id>` traz o campo oculto `categoria`, que em `/notas/arquivadas` o formulário aponta para Arquivadas e que em `/categorias` ele aponta para `/notas`
- [x] 3.3 Remover a busca de `_Listagem.cshtml` e criar o formulário compacto de ordenação acima do quadro (com `busca` e `categoria` ocultos e `data-envio-automatico`), mantendo o resumo de filtro e "Limpar filtros". Verificar que trocar a ordenação mantém busca e categoria na URL

## 4. Caixa de criação e quadro de cartões

- [x] 4.1 Estilizar a caixa "Criar uma nota…" como elemento elevado (raio 16, uma sombra, máximo 600 px, contorno azul no foco), com a abertura animada desligada sob `prefers-reduced-motion`. Verificar que clicar abre, Esc e "Fechar" limpam e fecham, Enter salva, e que sem JavaScript a caixa fica aberta
- [x] 4.2 Manter o estado `somente-criar` centralizado na vertical e na horizontal. Verificar com o banco sem notas que só a caixa aparece no centro, e que com filtro sem resultado a caixa fica no topo com a mensagem e "Limpar filtros"
- [x] 4.3 Estilizar os cartões planos (contorno de 1 px, raio 10, sem sombra; ao passar o mouse, só o contorno muda), mostrando prioridade, título, resumo, data em `tabular-nums`, categorias e o botão de arquivar. Verificar visualmente na lista e em Arquivadas
- [x] 4.4 Implementar a alvenaria: grid base e, no `site.js`, `grid-auto-rows: 4px` com `span` calculado por cartão, recalculado com `ResizeObserver` e em `document.fonts.ready`. Verificar com notas de descrições variadas que não há lacunas, que a ordem visual por linha segue a ordenação, e que sem JavaScript o grid continua legível
- [x] 4.5 Trocar o marca-texto pelo indicador de prioridade (ponto de 8 px e rótulo) em `_BadgePrioridade` e `_EscolhaPrioridade`. Verificar que Alta, Média e Baixa mostram ponto vermelho, amarelo e cinza com o texto, também na caixa e no formulário de edição

## 5. Páginas secundárias

- [x] 5.1 Aplicar a linguagem a `Cadastrar`, `Editar`, `_Formulario` e `Detalhes` de notas, em coluna central. Verificar criando, editando e abrindo uma nota sem elementos sem estilo, com as mensagens de validação visíveis
- [x] 5.2 Aplicar a linguagem às páginas de categorias (caixa "Criar uma categoria…" central, cartões e estado vazio só com a caixa) e às duas confirmações de exclusão. Verificar o fluxo completo de categoria e a exclusão de nota
- [x] 5.3 Aplicar a linguagem aos avisos (`_Alertas`) e à página de erro. Verificar que salvar uma nota mostra o aviso que some sozinho, e que `/nao-existe` mostra o erro em português com link para as notas

## 6. Limpeza, documentação e verificação final

- [x] 6.1 Remover do CSS as regras mortas (`.lista-notas`, `.nota-item`, `.anotar`, `.resumo-texto`, `.secao-titulo`, `view-transition`) e apagar os arquivos e licenças da Source Serif 4 e da Public Sans que não forem mais usados. Verificar com `grep` que nenhuma classe do CSS ficou sem uso nas views e vice-versa
- [x] 6.2 Atualizar a seção "Interface" e as cores de prioridade no `docs/prd.md` e as decisões de UI no `docs/tdd.md`. Verificar que nenhum dos dois menciona serifa, papel ou marca-texto
- [x] 6.3 Rodar `dotnet build` e `dotnet test` (unitários e integração) sem falhas
- [x] 6.4 Fazer a verificação manual tela a tela em 1280 px e 360 px: navegação só por teclado com foco visível, contraste AA do texto suave e nenhuma rolagem horizontal
- [x] 6.5 Fazer o commit em português (`feat: redesign minimalista e moderno`), push da branch, merge `--no-ff` no `main` e push do `main`. Verificar com `git log --oneline -3`

## Acompanhamento do fluxo

- Arquivar a change com `/openspec-archive-change` depois do merge, para criar `openspec/specs/interface-web/spec.md`.
