# Tarefas

## 1. Servidor

- [x] 1.1 `GET /notas/editar/{id}` devolve o trecho `_ModalEdicao` quando pedido pelo `site.js` (`X-Requested-With: fetch`); `404` se a nota não existe
- [x] 1.2 `POST /notas/editar/{id}` responde ao `site.js` com `204` ao salvar e com o trecho e status `422` quando há erro de validação

## 2. Interface

- [x] 2.1 `_ModalEdicao.cshtml`: nota ampliada na própria cor, com título e descrição sem moldura, lista, prioridade, paleta, Excluir, Cancelar e Salvar
- [x] 2.2 `site.js`: abrir o modal pelo cartão (`data-abrir-edicao`), enviar em segundo plano, recarregar o mural ao salvar e voltar à página de edição se algo falhar
- [x] 2.3 Fechar com Esc, clique fora ou Cancelar, perguntando antes de descartar alterações; Ctrl+Enter salva
- [x] 2.4 Editor da lista, menu de cores e cor da folha passam a funcionar também no conteúdo carregado depois
- [x] 2.5 `site.css`: modal no alto da tela, rolagem só no texto, paleta abrindo para cima, tela cheia no celular e movimento reduzido respeitado

## 3. Verificação e documentação

- [x] 3.1 Testes existentes passando; verificação no navegador (abrir, Esc, descarte, paleta, erro de validação, celular)
- [x] 3.2 PRD, TDD e spec `interface-web`
