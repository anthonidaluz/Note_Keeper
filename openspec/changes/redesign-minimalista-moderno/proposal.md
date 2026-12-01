# Proposta: redesign minimalista e moderno

## Por quê

O visual atual (tema "caderno": papel claro, títulos em serifa e prioridade como marca-texto) funciona, mas soa datado e decorativo. O usuário quer uma interface **minimalista porém moderna**. Os dois pontos que já funcionam bem continuam: criar a nota direto no quadro de cartões e o cartão de criação no centro da tela.

## O que muda

- **Nova linguagem visual.** Uma família sans-serif moderna, fundo neutro frio em vez do "papel", superfícies brancas e hierarquia feita com espaçamento e peso de fonte, sem bordas pesadas. O azul `#2347b5` continua sendo a única cor de ação. Sem gradientes, brilhos ou animações decorativas.
- **Prioridade discreta.** O marca-texto colorido dá lugar a um indicador pequeno (ponto colorido + rótulo). As cores continuam: alta vermelho, média amarelo, baixa cinza.
- **Barra superior moderna.** Barra fina com a marca, o botão do menu e a **busca integrada**, no estilo do Keep. A busca sai do corpo da página; a ordenação fica num controle compacto acima do quadro.
- **Quadro de cartões em alvenaria.** Cartões de alturas variáveis encaixados em colunas, como no Keep, em vez da grade de linhas de altura fixa.
- **Preservado:** a caixa "Criar uma nota…" fica no topo do quadro, centralizada, e se abre ao clicar. Sem notas, ela fica sozinha no centro da tela. O mesmo vale para "Criar uma categoria…".
- **Preservado:** barra lateral recolhível com Notas, Arquivadas e filtros por categoria, que lembra a escolha do usuário.
- Formulários, detalhes, confirmação de exclusão, avisos e página de erro passam para a nova linguagem.
- Remoção de CSS morto do tema anterior (`.lista-notas`, `.nota-item`, `.anotar`, `.resumo-texto`, `.secao-titulo`) e das fontes Source Serif 4 se deixarem de ser usadas.

Nenhuma mudança em regras de negócio, rotas, banco de dados ou contratos da camada de aplicação.

**Suposição registrada:** "criar no quadro" foi entendido como a caixa de criação no topo do quadro de cartões, e não como um novo modo de edição dentro de um cartão existente.

## Capacidades

### Novas capacidades
- `interface-web`: estrutura e comportamento visual da interface web. Cobre a barra superior com busca, a barra lateral recolhível, a caixa de criação central, o quadro de cartões, o indicador de prioridade e os requisitos de acessibilidade e responsividade.

### Capacidades modificadas
Nenhuma: ainda não há specs em `openspec/specs/`.

## Impacto

- **Código:** `src/NoteKeeper.WebApp/wwwroot/css/site.css` (reescrita), `wwwroot/js/site.js` (busca na barra superior), `Views/Shared/_Layout.cshtml`, `Views/Notas/*` (`_Listagem`, `_Captura`, `_BadgePrioridade`, `Detalhes`, formulários), `Views/Categorias/*`, `Views/Erro/Index.cshtml`, `Views/Shared/_Alertas.cshtml` e `Components/BarraLateral`.
- **Dependências:** troca de fonte local em `wwwroot/lib/fontes/` (fonte de licença OFL servida localmente, sem CDN).
- **Testes:** sem mudança no domínio ou na aplicação. Os testes MSTest atuais continuam valendo e a verificação visual é manual, nas larguras desktop e celular.
- **Documentação:** atualizar a seção "Interface" do `docs/prd.md` e as decisões de UI do `docs/tdd.md`.
