// NoteKeeper: quadro em colunas (arrastar e soltar com SortableJS).
// Sem JavaScript o quadro continua funcionando: "+ Adicionar nota", o nome da coluna e "Mover para…"
// são formulários comuns. Aqui ficam só as melhorias de uso.
(() => {
    const token = document.querySelector('meta[name="token-antiforgery"]')?.content ?? '';
    const mensagemPadrao = 'Não foi possível salvar a nova organização. Tente de novo.';

    // Envia JSON com o token antiforgery no header; erros viram exceção com a mensagem do servidor.
    const enviar = async (url, corpo) => {
        let resposta;

        try {
            resposta = await fetch(url, {
                method: 'POST',
                headers: { 'Content-Type': 'application/json', 'RequestVerificationToken': token },
                body: JSON.stringify(corpo)
            });
        } catch {
            throw new Error('Sem conexão com o servidor. A organização não foi salva.');
        }

        if (!resposta.ok) {
            let mensagem = mensagemPadrao;

            try {
                mensagem = (await resposta.json()).mensagem || mensagem;
            } catch {
                // Resposta sem JSON: fica a mensagem padrão.
            }

            throw new Error(mensagem);
        }
    };

    // Aviso no mesmo padrão dos avisos do servidor (_Alertas): some sozinho ou ao fechar.
    const avisar = (texto, erro = false) => {
        let area = document.querySelector('.notificacoes');

        if (!area) {
            area = document.createElement('div');
            area.className = 'notificacoes';
            document.body.append(area);
        }

        const aviso = document.createElement('div');
        aviso.className = erro ? 'notificacao notificacao-erro' : 'notificacao';
        aviso.setAttribute('role', erro ? 'alert' : 'status');
        aviso.innerHTML = `<i class="bi ${erro ? 'bi-exclamation-circle' : 'bi-check2'}"></i><p></p>`
            + '<button type="button" class="btn-close" aria-label="Fechar aviso"></button>';
        aviso.querySelector('p').textContent = texto;

        const fechar = () => {
            aviso.classList.add('saindo');
            setTimeout(() => aviso.remove(), 200);
        };

        aviso.querySelector('.btn-close').addEventListener('click', fechar);
        setTimeout(fechar, 6000);
        area.append(aviso);
    };

    // Depois de salvar, busca a própria página e troca o quadro e a barra lateral: contadores, etiquetas
    // de outras colunas e cartões repetidos ficam iguais ao servidor, sem repetir regras aqui.
    const recarregar = async () => {
        const resposta = await fetch(location.href, { headers: { 'X-Requested-With': 'fetch' } });

        if (!resposta.ok) {
            location.reload();
            return;
        }

        const pagina = new DOMParser().parseFromString(await resposta.text(), 'text/html');

        for (const seletor of ['[data-quadro]', '.indice']) {
            const novo = pagina.querySelector(seletor);
            const atual = document.querySelector(seletor);

            if (novo && atual) {
                atual.replaceWith(novo);
            }
        }

        iniciar();
    };

    const valorColuna = lista => lista.dataset.categoriaId || null;

    function iniciar() {
        const quadro = document.querySelector('[data-quadro]');

        if (!quadro || !window.Sortable) {
            return;
        }

        const podeReordenar = quadro.dataset.reordenar === 'true';
        const colunas = () => quadro.querySelectorAll('[data-coluna]');
        const limparDestino = () => colunas().forEach(c => c.classList.remove('coluna-destino'));

        // Opções comuns: arrasto por ponteiro (igual no mouse e no toque), com pequeno atraso só no toque
        // para não brigar com a rolagem, e rolagem automática perto das bordas.
        const comuns = {
            animation: 150,
            forceFallback: true,
            fallbackTolerance: 4,
            delay: 180,
            delayOnTouchOnly: true,
            scroll: true,
            scrollSensitivity: 90,
            scrollSpeed: 14,
            bubbleScroll: true
        };

        quadro.querySelectorAll('[data-cartoes]').forEach(lista => {
            Sortable.create(lista, {
                ...comuns,
                group: 'notas',
                sort: podeReordenar,
                draggable: '[data-cartao]',
                filter: '.menu-painel, .menu-painel *',
                preventOnFilter: false,
                ghostClass: 'cartao-fantasma',
                fallbackClass: 'cartao-arrastado',

                onStart: evento => {
                    quadro.classList.add('arrastando');
                    evento.item.querySelector('details[open]')?.removeAttribute('open');
                },

                onMove: evento => {
                    limparDestino();
                    evento.to.closest('[data-coluna]')?.classList.add('coluna-destino');
                },

                onEnd: async evento => {
                    quadro.classList.remove('arrastando');
                    limparDestino();

                    const { item, from, to, oldIndex, newIndex } = evento;

                    if (from === to && oldIndex === newIndex) {
                        return;
                    }

                    const notaId = item.dataset.notaId;

                    // Se a nota já estava na coluna de destino, vale a posição em que foi solta.
                    const ordemDestino = [...to.querySelectorAll(':scope > [data-cartao]')]
                        .filter(cartao => cartao === item || cartao.dataset.notaId !== notaId)
                        .map(cartao => cartao.dataset.notaId);

                    quadro.classList.add('salvando');

                    try {
                        await enviar(quadro.dataset.urlMover, {
                            notaId,
                            origemCategoriaId: valorColuna(from),
                            destinoCategoriaId: valorColuna(to),
                            ordemDestino
                        });

                        await recarregar();
                    } catch (erro) {
                        // Devolve o cartão para onde estava (na mesma coluna, subindo, o índice antigo andou uma casa).
                        const referencia = from === to && oldIndex > newIndex
                            ? from.children[oldIndex + 1]
                            : from.children[oldIndex];

                        from.insertBefore(item, referencia ?? null);
                        avisar(erro.message, true);
                    } finally {
                        quadro.classList.remove('salvando');
                    }
                }
            });
        });

        // Colunas: arrastar pela alça do cabeçalho. "Sem categoria" fica fora deste contêiner, sempre por último.
        const ordenaveis = quadro.querySelector('[data-colunas]');

        if (ordenaveis) {
            Sortable.create(ordenaveis, {
                ...comuns,
                handle: '[data-alca-coluna]',
                draggable: '[data-coluna]',
                direction: 'horizontal',
                ghostClass: 'coluna-fantasma',

                onStart: () => quadro.classList.add('arrastando'),

                onEnd: async evento => {
                    quadro.classList.remove('arrastando');

                    if (evento.oldIndex === evento.newIndex) {
                        return;
                    }

                    const ids = [...ordenaveis.querySelectorAll(':scope > [data-coluna]')]
                        .map(coluna => coluna.dataset.categoriaId);

                    try {
                        await enviar(quadro.dataset.urlReordenar, ids);
                        await recarregar();
                    } catch (erro) {
                        const referencia = ordenaveis.children[evento.oldIndex > evento.newIndex ? evento.oldIndex + 1 : evento.oldIndex];
                        ordenaveis.insertBefore(evento.item, referencia ?? null);
                        avisar(erro.message, true);
                    }
                }
            });
        }

        // Nome da coluna editável no lugar: Enter ou sair do campo salva (se mudou); Esc desfaz.
        quadro.querySelectorAll('[data-nome-coluna]').forEach(campo => {
            const original = campo.value;
            let cancelado = false;

            campo.addEventListener('keydown', evento => {
                if (evento.key === 'Escape') {
                    cancelado = true;
                    campo.value = original;
                    campo.blur();
                }
            });

            campo.addEventListener('focus', () => {
                cancelado = false;
            });

            campo.addEventListener('blur', () => {
                if (!cancelado && campo.value.trim() !== original.trim()) {
                    campo.form.requestSubmit();
                }
            });
        });

        quadro.querySelectorAll('[data-renomear-coluna]').forEach(botao => {
            botao.addEventListener('click', () => {
                const campo = botao.closest('[data-coluna]')?.querySelector('[data-nome-coluna]');

                botao.closest('details')?.removeAttribute('open');
                campo?.focus();
                campo?.select();
            });
        });

        // "+ Adicionar nota" e "+ Adicionar coluna": ao abrir, o cursor vai para o primeiro campo; Esc fecha.
        quadro.querySelectorAll('.coluna-adicionar, .coluna-nova').forEach(painel => {
            painel.addEventListener('toggle', () => {
                if (painel.open) {
                    painel.querySelector('input[type="text"]')?.focus();
                }
            });

            painel.addEventListener('keydown', evento => {
                if (evento.key === 'Escape') {
                    painel.removeAttribute('open');
                    painel.querySelector('summary')?.focus();
                }
            });
        });
    }

    // Um menu aberto fecha ao abrir outro ou ao clicar fora.
    document.addEventListener('click', evento => {
        document.querySelectorAll('[data-quadro] details.menu[open]').forEach(menu => {
            if (!menu.contains(evento.target)) {
                menu.removeAttribute('open');
            }
        });
    });

    iniciar();
})();
