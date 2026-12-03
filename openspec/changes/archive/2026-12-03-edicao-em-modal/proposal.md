# Proposta

## Por quê

Clicar num cartão leva para outra página (`/notas/editar/{id}`), e a pessoa perde o mural de vista. No Google Keep, a nota abre por cima do mural e volta para ele ao fechar. A edição deve ser assim: rápida, no mesmo lugar e sem trocar de tela.

## O que muda

- **Edição em modal:** clicar no cartão abre a nota ampliada num `<dialog>` por cima do mural, na cor da nota. Título e descrição ficam sem moldura, como na caixa de criação, seguidos da lista de tarefas. No rodapé ficam a prioridade, a paleta de cores (abre para cima), Excluir, Cancelar e Salvar.
- **Salvar sem sair da tela:** o envio é feito em segundo plano. Com erro de validação, o modal continua aberto e mostra a mensagem no campo. Ao salvar, o mural recarrega no mesmo ponto e mostra o aviso de sucesso.
- **Fechar com cuidado:** Esc, clique fora ou Cancelar fecham na hora quando nada mudou. Se algo mudou, o rodapé pergunta "Descartar as alterações?" antes de fechar.
- **Atalhos:** Ctrl+Enter salva. Ctrl+clique ou o botão do meio continuam abrindo a página de edição em outra aba.
- **Celular:** o modal ocupa a tela toda.
- **Sem JavaScript, ou se o carregamento falhar,** o cartão continua levando à página de edição de antes.

## Capacidades

### Capacidades modificadas

- `interface-web`: o requisito "Cartão abre a edição" passa a abrir a edição em modal no próprio mural.

## Impacto

- `NotasController`: `GET` e `POST /notas/editar/{id}` respondem ao `site.js` (cabeçalho `X-Requested-With: fetch`) com o trecho `_ModalEdicao` (422 quando há erro de validação), com `204` ao salvar e com `404` para uma nota inexistente.
- Views: novo `_ModalEdicao.cshtml`; os links dos cartões ganham `data-abrir-edicao`.
- `site.js`: modal, editor da lista reaproveitável e menu de cores e cor da folha por delegação de eventos; `site.css`: estilos do modal.
- Domínio, aplicação e banco não mudam.
