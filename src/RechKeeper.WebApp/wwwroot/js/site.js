// RechKeeper: pequenas melhorias de uso. Sem JavaScript, tudo continua funcionando.
(() => {
    // Editor da lista de tarefas: a última linha fica sempre vazia ("Item da lista"); escrever nela cria
    // o item e outra linha vazia aparece. Enter vai para o próximo item; Backspace num item vazio o remove.
    // Os índices dos campos (Itens[0].Texto…) são refeitos a cada mudança, para o ASP.NET ler a lista inteira.
    const iniciarEditorLista = editor => {
        const lista = editor.querySelector(".editor-itens");
        const modelo = lista.querySelector(".item-novo").cloneNode(true);
        modelo.querySelectorAll("input").forEach(campo => {
            campo.value = campo.type === "checkbox" ? "true" : "";
            campo.checked = false;
        });

        const renumerar = () => [...lista.children].forEach((linha, indice) => {
            linha.querySelectorAll("[name]").forEach(campo => {
                campo.name = campo.name.replace(/^Itens\[[^\]]*\]/, `Itens[${indice}]`);
            });
        });

        const novaLinha = () => {
            const linha = modelo.cloneNode(true);
            linha.querySelector("[data-remover-item]").hidden = false;
            lista.append(linha);
            renumerar();
            return linha;
        };

        const garantirLinhaNova = () => {
            if (!lista.lastElementChild?.classList.contains("item-novo")) {
                novaLinha();
            }
        };

        const remover = (linha, focarAnterior) => {
            const vizinha = focarAnterior
                ? linha.previousElementSibling ?? linha.nextElementSibling
                : linha.nextElementSibling ?? linha.previousElementSibling;
            linha.remove();
            garantirLinhaNova();
            renumerar();
            const campo = vizinha?.isConnected ? vizinha.querySelector(".item-campo") : lista.querySelector(".item-campo");
            campo?.focus();
        };

        lista.querySelectorAll("[data-remover-item]").forEach(botao => botao.hidden = false);

        lista.addEventListener("input", evento => {
            const linha = evento.target.closest(".item-novo");

            if (linha && evento.target.classList.contains("item-campo") && evento.target.value.trim()) {
                linha.classList.remove("item-novo");
                linha.querySelector(".item-campo").setAttribute("aria-label", "Item da lista");
                garantirLinhaNova();
            }
        });

        lista.addEventListener("click", evento => {
            const botao = evento.target.closest("[data-remover-item]");

            if (botao) {
                remover(botao.closest(".item-editor"), false);
            }
        });

        lista.addEventListener("keydown", evento => {
            if (!evento.target.classList.contains("item-campo") || evento.ctrlKey || evento.metaKey) {
                return;
            }

            const linha = evento.target.closest(".item-editor");

            if (evento.key === "Enter") {
                evento.preventDefault();
                (linha.nextElementSibling ?? null)?.querySelector(".item-campo").focus();
            }

            if (evento.key === "Backspace" && !evento.target.value && !linha.classList.contains("item-novo")) {
                evento.preventDefault();
                remover(linha, true);
            }
        });

        // A caixa de criação pede para limpar a lista ao fechar.
        editor.addEventListener("limpar-lista", () => {
            lista.replaceChildren();
            novaLinha();
        });

        editor.closest("form")?.addEventListener("submit", renumerar);
    };

    document.querySelectorAll("[data-editor-lista]").forEach(iniciarEditorLista);

    // Quadro em alvenaria: cada cartão ocupa as linhas de 1px que a sua altura mais o espaçamento pedem,
    // sem lacunas entre cartões de alturas diferentes. A ordem do HTML (a da ordenação) continua sendo
    // lida por linha. Sem JavaScript, o quadro fica num grid simples.
    const iniciarAlvenaria = quadro => {
        // O espaçamento vertical passa a ser somado ao span de cada cartão, igual ao horizontal.
        const espaco = parseFloat(getComputedStyle(quadro).columnGap) || 0;
        quadro.classList.add('alvenaria');

        const ajustar = cartao => {
            const altura = cartao.getBoundingClientRect().height;
            cartao.style.gridRowEnd = `span ${Math.ceil(altura + espaco)}`;
        };

        const ajustarTodos = () => quadro.querySelectorAll(':scope > .cartao').forEach(ajustar);

        if ('ResizeObserver' in window) {
            const observador = new ResizeObserver(entradas => entradas.forEach(entrada => ajustar(entrada.target)));
            quadro.querySelectorAll(':scope > .cartao').forEach(cartao => observador.observe(cartao));
        } else {
            window.addEventListener('resize', ajustarTodos);
        }

        ajustarTodos();
        document.fonts?.ready.then(ajustarTodos);
    };

    document.querySelectorAll('[data-alvenaria]').forEach(iniciarAlvenaria);

    const iniciarEnvioAutomatico = raiz => raiz.querySelectorAll('form[data-envio-automatico]').forEach(formulario => {
        formulario.querySelectorAll('select').forEach(campo => {
            campo.addEventListener('change', () => formulario.requestSubmit());
        });
    });

    // Avisos (canto inferior esquerdo). Os do servidor (TempData) e os criados aqui, como o de "Desfazer".
    const caixaAvisos = () => document.querySelector('.notificacoes')
        ?? document.body.appendChild(Object.assign(document.createElement('div'), { className: 'notificacoes' }));

    const fecharAviso = aviso => {
        if (!aviso?.isConnected || aviso.classList.contains('saindo')) {
            return;
        }

        aviso.classList.add('saindo');
        setTimeout(() => aviso.remove(), 200);
    };

    const prepararAviso = (aviso, duracao) => {
        aviso.querySelector('.btn-close')?.addEventListener('click', () => fecharAviso(aviso));
        setTimeout(() => fecharAviso(aviso), duracao);
    };

    const mostrarAviso = (texto, { erro = false, desfazer = null } = {}) => {
        const aviso = document.createElement('div');
        aviso.className = `notificacao${erro ? ' notificacao-erro' : ''}`;
        aviso.setAttribute('role', erro ? 'alert' : 'status');
        aviso.innerHTML = `<i class="bi ${erro ? 'bi-exclamation-circle' : 'bi-check2'}" aria-hidden="true"></i><p></p>`;
        aviso.querySelector('p').textContent = texto;

        if (desfazer) {
            const botao = document.createElement('button');
            botao.type = 'button';
            botao.className = 'btn btn-desfazer';
            botao.textContent = 'Desfazer';
            botao.addEventListener('click', desfazer);
            aviso.append(botao);
        }

        aviso.insertAdjacentHTML('beforeend', '<button type="button" class="btn-close" aria-label="Fechar aviso"></button>');
        caixaAvisos().append(aviso);

        // O aviso com "Desfazer" fecha junto com a ação pendente; os outros, sozinhos.
        if (!desfazer) {
            prepararAviso(aviso, 5000);
        }

        return aviso;
    };

    // Mural atualizado no lugar (RF06): depois de salvar no modal, fixar, arquivar ou excluir, a página é
    // pedida de novo em segundo plano e só o trecho data-mural (filtros, quantidade e cartões) é trocado.
    // A caixa de criação não é tocada, e a rolagem fica onde estava. Se falhar, recarrega a página.
    const cartaoPorId = id => document.querySelector(`[data-mural] .cartao[data-id="${id}"]`);
    let pendente = null;

    const atualizarMural = async () => {
        const atual = document.querySelector('[data-mural]');

        try {
            const resposta = await fetch(location.href, { headers: { 'X-Requested-With': 'mural' } });

            if (!atual || !resposta.ok) {
                throw new Error(resposta.statusText);
            }

            const pagina = new DOMParser().parseFromString(await resposta.text(), 'text/html');
            const novo = pagina.querySelector('[data-mural]');
            const paginaNova = pagina.querySelector('[data-pagina-quadro]');

            if (!novo) {
                throw new Error('Mural não encontrado');
            }

            const focoId = document.activeElement?.closest?.('.cartao[data-id]')?.dataset.id;
            atual.replaceWith(novo);

            if (paginaNova) {
                document.querySelector('[data-pagina-quadro]')?.setAttribute('class', paginaNova.getAttribute('class'));
            }

            // Uma ação com "Desfazer" ainda pendente continua escondendo o seu cartão.
            if (pendente) {
                cartaoPorId(pendente.id)?.setAttribute('hidden', '');
            }

            novo.querySelectorAll('[data-alvenaria]').forEach(iniciarAlvenaria);
            iniciarEnvioAutomatico(novo);

            if (focoId) {
                cartaoPorId(focoId)?.querySelector('.cartao-titulo a')?.focus({ preventScroll: true });
            }
        } catch {
            location.reload();
        }
    };

    const tokenAntifalsificacao = () => document.querySelector('input[name="__RequestVerificationToken"]')?.value;

    // Ações com "Desfazer" (arquivar, desarquivar, excluir): o cartão some na hora e o aviso oferece
    // "Desfazer" por alguns segundos; só depois o pedido vai ao servidor. Uma nova ação, ou sair da
    // página, conclui a anterior na hora. Sem JavaScript, continuam as páginas e os avisos de antes.
    const duracaoDesfazer = 6000;

    const concluirPendente = () => {
        if (!pendente) {
            return;
        }

        const { id, url, corpo, aviso, timer } = pendente;
        pendente = null;
        clearTimeout(timer);
        fecharAviso(aviso);

        return fetch(url, { method: 'POST', body: corpo, headers: { 'X-Requested-With': 'fetch' }, keepalive: true })
            .then(resposta => {
                if (!resposta.ok) {
                    throw new Error(resposta.statusText);
                }

                cartaoPorId(id)?.remove();
                return atualizarMural();
            })
            .catch(() => {
                cartaoPorId(id)?.removeAttribute('hidden');
                mostrarAviso('Não foi possível concluir a ação. Tente de novo.', { erro: true });
            });
    };

    const acaoComDesfazer = ({ id, url, corpo, texto }) => {
        concluirPendente();

        const cartao = cartaoPorId(id);
        cartao?.setAttribute('hidden', '');

        const desfazer = () => {
            if (pendente?.id !== id) {
                return;
            }

            clearTimeout(pendente.timer);
            fecharAviso(pendente.aviso);
            pendente = null;
            const restaurado = cartaoPorId(id);
            restaurado?.removeAttribute('hidden');
            restaurado?.querySelector('.cartao-titulo a')?.focus({ preventScroll: true });
        };

        const aviso = mostrarAviso(texto, { desfazer });
        aviso.querySelector('.btn-close').addEventListener('click', concluirPendente);
        pendente = { id, url, corpo, aviso, timer: setTimeout(concluirPendente, duracaoDesfazer) };
        aviso.querySelector('.btn-desfazer').focus({ preventScroll: true });
    };

    window.addEventListener('pagehide', concluirPendente);

    // Arquivar/desarquivar pelo botão do cartão.
    document.addEventListener('submit', evento => {
        const formulario = evento.target;
        const id = formulario.dataset?.desfazer ? formulario.closest('[data-mural] .cartao[data-id]')?.dataset.id : null;

        if (!id) {
            return;
        }

        evento.preventDefault();
        acaoComDesfazer({ id, url: formulario.action, corpo: new FormData(formulario), texto: formulario.dataset.desfazer });
    });

    // Arrastar cartões (RF18). Mouse: segurar e mover mais de 6px. Toque: segurar ~350 ms e então mover
    // (um toque rápido continua abrindo o cartão, e deslizar continua rolando a página). Um "fantasma" do
    // cartão segue o ponteiro, e o lugar dele no mural acompanha. Ao soltar, a ordem do mural vai ao
    // servidor; nas notas, fora da ordem "Personalizada", a página passa para ela. Teclado: Alt+setas.
    const reduzirMovimento = () => matchMedia('(prefers-reduced-motion: reduce)').matches;
    const idsDoQuadro = quadro => [...quadro.querySelectorAll(':scope > .cartao[data-id]')].map(cartao => cartao.dataset.id);
    let arraste = null;
    let ignorarClique = false;

    // Os outros cartões deslizam até o lugar novo (FLIP), em vez de saltar.
    const animarTroca = (quadro, mover) => {
        const cartoes = [...quadro.querySelectorAll(':scope > .cartao')];
        const antes = new Map(cartoes.map(cartao => [cartao, cartao.getBoundingClientRect()]));
        mover();

        if (reduzirMovimento()) {
            return;
        }

        cartoes.forEach(cartao => {
            const anterior = antes.get(cartao);
            const atual = cartao.getBoundingClientRect();
            const dx = anterior.left - atual.left;
            const dy = anterior.top - atual.top;

            if (dx || dy) {
                cartao.animate([{ transform: `translate(${dx}px, ${dy}px)` }, { transform: 'none' }], { duration: 160, easing: 'ease-out' });
            }
        });
    };

    const salvarOrdem = async quadro => {
        const corpo = new FormData();
        corpo.append('__RequestVerificationToken', tokenAntifalsificacao() ?? '');
        idsDoQuadro(quadro).forEach(id => corpo.append('ids', id));

        try {
            const resposta = await fetch(quadro.dataset.ordenavel, { method: 'POST', body: corpo, headers: { 'X-Requested-With': 'fetch' } });

            if (!resposta.ok) {
                throw new Error(resposta.statusText);
            }

            // A ordem que se vê virou a "Personalizada": a página passa a mostrá-la (e o seletor a marca).
            if (quadro.dataset.personalizada !== 'true') {
                const url = new URL(location.href);
                url.searchParams.set('ordenacao', 'Personalizada');
                history.replaceState(history.state, '', url);
                await atualizarMural();
            }
        } catch {
            mostrarAviso('Não foi possível salvar a nova ordem.', { erro: true });
            await atualizarMural();
        }
    };

    const iniciarArraste = () => {
        const { cartao } = arraste;
        const caixa = cartao.getBoundingClientRect();
        const fantasma = cartao.cloneNode(true);

        fantasma.classList.add('cartao-fantasma');
        fantasma.removeAttribute('data-id');
        fantasma.setAttribute('aria-hidden', 'true');
        fantasma.inert = true;
        fantasma.querySelectorAll('[id]').forEach(elemento => elemento.removeAttribute('id'));
        Object.assign(fantasma.style, { left: `${caixa.left}px`, top: `${caixa.top}px`, width: `${caixa.width}px`, height: `${caixa.height}px` });
        document.body.append(fantasma);

        Object.assign(arraste, { fantasma, ativo: true });
        cartao.classList.add('arrastando');
        document.documentElement.classList.add('arrastando-cartao');

        try {
            cartao.setPointerCapture(arraste.ponteiro);
        } catch {
            // O ponteiro já foi solto: o pointerup encerra o arraste.
        }
    };

    const encerrarArraste = () => {
        if (!arraste) {
            return;
        }

        const { ativo, cartao, quadro, fantasma, timer, retomada, ordemInicial } = arraste;
        clearTimeout(timer);
        clearTimeout(retomada);
        arraste = null;

        if (!ativo) {
            return;
        }

        // O clique que vem logo depois de soltar não abre a edição.
        ignorarClique = true;
        setTimeout(() => ignorarClique = false, 0);
        document.documentElement.classList.remove('arrastando-cartao');

        const terminar = () => {
            fantasma.remove();
            cartao.classList.remove('arrastando');
        };

        if (reduzirMovimento()) {
            terminar();
        } else {
            // O fantasma pousa no lugar novo do cartão.
            const destino = cartao.getBoundingClientRect();
            fantasma.style.transition = 'transform 0.14s ease-out';
            fantasma.style.transform = `translate(${destino.left - parseFloat(fantasma.style.left)}px, ${destino.top - parseFloat(fantasma.style.top)}px)`;
            setTimeout(terminar, 140);
        }

        if (idsDoQuadro(quadro).join() !== ordemInicial.join()) {
            salvarOrdem(quadro);
        }
    };

    // O cartão sob o ponteiro cede o lugar. Depois de uma troca, espera os cartões assentarem antes da
    // próxima (evita vaivém) e, se o ponteiro parou nesse meio-tempo, tenta de novo ao fim da espera.
    const tentarTroca = () => {
        if (!arraste?.ativo || !arraste.ultimo) {
            return;
        }

        const espera = arraste.pausa - performance.now();

        if (espera > 0) {
            clearTimeout(arraste.retomada);
            arraste.retomada = setTimeout(tentarTroca, espera);
            return;
        }

        const alvo = document.elementFromPoint(arraste.ultimo.x, arraste.ultimo.y)?.closest('.cartao[data-id]');

        if (!alvo || alvo === arraste.cartao || alvo.parentElement !== arraste.quadro) {
            return;
        }

        const irmaos = [...arraste.quadro.children];
        const depois = irmaos.indexOf(alvo) > irmaos.indexOf(arraste.cartao);
        animarTroca(arraste.quadro, () => alvo[depois ? 'after' : 'before'](arraste.cartao));
        arraste.pausa = performance.now() + 170;
    };

    // Ponto de partida: o cartão, fora dos botões, campos e links próprios (etiquetas, contagem).
    const cartaoArrastavel = alvo => alvo.closest?.('[data-ordenavel] > .cartao[data-id]')
        && !alvo.closest('button, input, select, textarea, label, summary, .paleta, a:not([data-abrir-edicao])')
        ? alvo.closest('.cartao')
        : null;

    document.addEventListener('pointerdown', evento => {
        const cartao = !arraste && evento.isPrimary && evento.button === 0 ? cartaoArrastavel(evento.target) : null;

        if (!cartao) {
            return;
        }

        arraste = {
            cartao,
            quadro: cartao.parentElement,
            ponteiro: evento.pointerId,
            x: evento.clientX,
            y: evento.clientY,
            toque: evento.pointerType !== 'mouse',
            ativo: false,
            pausa: 0,
            ordemInicial: idsDoQuadro(cartao.parentElement)
        };

        if (arraste.toque) {
            arraste.timer = setTimeout(iniciarArraste, 350);
        }
    });

    document.addEventListener('pointermove', evento => {
        if (!arraste || evento.pointerId !== arraste.ponteiro) {
            return;
        }

        if (!arraste.ativo) {
            const distancia = Math.hypot(evento.clientX - arraste.x, evento.clientY - arraste.y);

            // No toque, mover antes de segurar o tempo todo é rolar a página.
            if (arraste.toque) {
                if (distancia > 8) {
                    clearTimeout(arraste.timer);
                    arraste = null;
                }

                return;
            }

            if (distancia < 6) {
                return;
            }

            iniciarArraste();
        }

        evento.preventDefault();
        arraste.fantasma.style.transform = `translate(${evento.clientX - arraste.x}px, ${evento.clientY - arraste.y}px)`;

        // Perto da borda da janela, a página rola.
        if (evento.clientY < 60) {
            scrollBy(0, -12);
        } else if (evento.clientY > innerHeight - 60) {
            scrollBy(0, 12);
        }

        arraste.ultimo = { x: evento.clientX, y: evento.clientY };
        tentarTroca();
    }, { passive: false });

    document.addEventListener('pointerup', evento => evento.pointerId === arraste?.ponteiro && encerrarArraste());
    document.addEventListener('pointercancel', evento => evento.pointerId === arraste?.ponteiro && encerrarArraste());

    // Durante o arraste: a página não rola pelo toque, o menu do toque longo não abre, e o clique de
    // soltar não abre a edição. Links dos cartões não são arrastados pelo navegador.
    document.addEventListener('touchmove', evento => arraste?.ativo && evento.preventDefault(), { passive: false });
    document.addEventListener('contextmenu', evento => arraste && evento.target.closest?.('[data-ordenavel]') && evento.preventDefault());
    document.addEventListener('dragstart', evento => evento.target.closest?.('[data-ordenavel]') && evento.preventDefault());
    document.addEventListener('click', evento => {
        if (ignorarClique) {
            evento.preventDefault();
            evento.stopPropagation();
        }
    }, true);

    // Teclado: com o cartão focado, Alt+← / Alt+↑ o levam uma casa para trás, Alt+→ / Alt+↓ para a frente.
    document.addEventListener('keydown', evento => {
        const setas = { ArrowLeft: true, ArrowUp: true, ArrowRight: false, ArrowDown: false };
        const cartao = evento.altKey && evento.key in setas ? evento.target.closest?.('[data-ordenavel] > .cartao[data-id]') : null;

        if (!cartao) {
            return;
        }

        const paraTras = setas[evento.key];
        const vizinho = paraTras ? cartao.previousElementSibling : cartao.nextElementSibling;
        evento.preventDefault();

        if (!vizinho) {
            return;
        }

        animarTroca(cartao.parentElement, () => vizinho[paraTras ? 'before' : 'after'](cartao));
        evento.target.focus({ preventScroll: true });
        salvarOrdem(cartao.parentElement);
    });

    // Caixa "Criar uma nota…": fechada mostra só o título; abre ao clicar ou focar.
    document.querySelectorAll('[data-captura]').forEach(caixa => {
        const titulo = caixa.querySelector('.captura-titulo');
        // Na caixa de categorias só há o nome: descrição e lista são opcionais aqui.
        const descricao = caixa.querySelector('.captura-descricao');
        const itensVazios = () => [...caixa.querySelectorAll(".item-campo")].every(campo => !campo.value.trim());
        const vazia = () => !titulo.value.trim() && !descricao?.value.trim() && itensVazios();

        const abrir = () => caixa.classList.remove('recolhida');
        const fechar = () => {
            caixa.classList.add('recolhida');
            caixa.classList.remove("com-lista");
            caixa.reset();
            caixa.querySelector("[data-editor-lista]")?.dispatchEvent(new Event("limpar-lista"));
        };

        caixa.dataset.comScript = "";
        caixa.classList.add('recolhida');

        // "Nova lista": abre a caixa já com a lista de tarefas e o cursor no primeiro item.
        const botaoLista = caixa.querySelector("[data-nova-lista]");

        if (botaoLista) {
            botaoLista.hidden = false;
            botaoLista.addEventListener("click", evento => {
                evento.stopPropagation();
                abrir();
                caixa.classList.add("com-lista");
                caixa.querySelector(".captura-lista .item-campo")?.focus();
            });
        }
        caixa.addEventListener('focusin', abrir);
        caixa.addEventListener('click', evento => {
            abrir();

            // Clicar em qualquer ponto da linha (ícone, margem) leva o cursor para o título.
            if (evento.target instanceof Element && evento.target.closest('.captura-linha')) {
                titulo.focus();
            }
        });

        caixa.querySelector('[data-fechar-captura]')?.addEventListener('click', evento => {
            evento.stopPropagation();
            fechar();
            titulo.blur();
        });

        // Sair da caixa pelo teclado também a fecha, se nada foi escrito. Clicar num rótulo da caixa (como
        // a prioridade) manda o foco para o <main>, que contém a caixa: isso não conta como sair dela.
        caixa.addEventListener('focusout', evento => {
            const destino = evento.relatedTarget;

            if (destino && !caixa.contains(destino) && !destino.contains(caixa) && vazia()) {
                caixa.classList.add('recolhida');
            }
        });

        // Clicar fora fecha a caixa, mas só se nada foi escrito (não perde o texto).
        document.addEventListener('pointerdown', evento => {
            if (!caixa.contains(evento.target) && vazia()) {
                caixa.classList.add('recolhida');
            }
        });

        caixa.addEventListener('keydown', evento => {
            if (evento.key === 'Escape' && vazia()) {
                fechar();
                titulo.blur();
            }

            // Ctrl+Enter salva de qualquer campo, inclusive da descrição.
            if (evento.key === 'Enter' && (evento.ctrlKey || evento.metaKey)) {
                evento.preventDefault();
                caixa.requestSubmit();
            }
        });
    });

    // Ações no próprio cartão (cor e itens da lista): enviadas em segundo plano, e o cartão muda no lugar,
    // sem recarregar a página nem perder a rolagem. Se o envio falhar, o formulário vai do jeito normal.
    // "2 de 6 concluídos", embaixo da lista do cartão: some quando nenhum item está marcado.
    const atualizarProgresso = lista => {
        const progresso = lista?.parentElement.querySelector('[data-progresso-lista]');

        if (!progresso) {
            return;
        }

        const concluidos = lista.querySelectorAll('.item-lista.concluido').length;
        progresso.textContent = `${concluidos} de ${progresso.dataset.total} concluídos`;
        progresso.hidden = concluidos === 0;
    };

    const atualizarCartao = {
        fixar: () => atualizarMural(),
        item(formulario) {
            const botao = formulario.querySelector(".caixa-item");
            const marcado = botao.getAttribute("aria-checked") !== "true";
            botao.setAttribute("aria-checked", String(marcado));
            botao.querySelector(".bi").className = `bi ${marcado ? "bi-check-square" : "bi-square"}`;
            formulario.closest(".item-lista").classList.toggle("concluido", marcado);
            atualizarProgresso(formulario.closest(".lista-cartao"));
        },
        cor(formulario, botao) {
            const alvo = formulario.closest(".cartao");
            alvo?.classList.remove(...[...alvo.classList].filter(classe => classe === "com-cor" || classe.startsWith("cor-")));
            alvo?.classList.add(...botao.dataset.classe.split(" ").filter(Boolean));
            formulario.querySelectorAll(".amostra-cor").forEach(amostra => {
                amostra.setAttribute("aria-pressed", String(amostra === botao));
            });
            const menu = formulario.closest("details");
            menu.open = false;
            menu.querySelector("summary").focus();
        }
    };

    document.addEventListener("submit", async evento => {
        const formulario = evento.target;
        const tipo = formulario.dataset?.acaoRapida;

        if (!tipo || formulario.dataset.envioNormal) {
            return;
        }

        evento.preventDefault();
        const botao = evento.submitter;

        try {
            const resposta = await fetch(formulario.action, {
                method: "POST",
                body: new FormData(formulario, botao),
                headers: { "X-Requested-With": "fetch" }
            });

            if (!resposta.ok) {
                throw new Error(resposta.statusText);
            }

            atualizarCartao[tipo](formulario, botao);
        } catch {
            formulario.dataset.envioNormal = "true";
            formulario.requestSubmit(botao);
        }
    });

    // Menu de cores (nos cartões e no modal de edição): um aberto por vez; fecha ao clicar fora ou com Esc.
    // Os eventos ficam no documento, para valer também para o modal, que chega depois de a página carregar.
    const menusAbertos = () => document.querySelectorAll("[data-menu-cor][open]");

    const fecharMenu = (menu, focar) => {
        menu.open = false;

        if (focar) {
            menu.querySelector("summary").focus();
        }
    };

    document.addEventListener("toggle", evento => {
        const menu = evento.target;

        if (menu.matches?.("[data-menu-cor]") && menu.open) {
            menusAbertos().forEach(outro => outro !== menu && fecharMenu(outro, false));
        }
    }, true);

    document.addEventListener("pointerdown", evento => {
        menusAbertos().forEach(menu => !menu.contains(evento.target) && fecharMenu(menu, false));
    });

    document.addEventListener("keydown", evento => {
        const menu = evento.key === "Escape" ? document.querySelector("[data-menu-cor][open]") : null;

        if (menu) {
            // No modal, o Esc fecha só a paleta, não o modal.
            evento.preventDefault();
            fecharMenu(menu, true);
        }
    });

    // Formulário de nota: a folha já mostra a cor escolhida (no modal, a paleta fecha em seguida).
    document.addEventListener("change", evento => {
        const formulario = evento.target.closest("form[data-cor-alvo]");

        if (!formulario || evento.target.name !== "Cor") {
            return;
        }

        formulario.classList.remove(...[...formulario.classList].filter(classe => classe === "com-cor" || classe.startsWith("cor-")));
        formulario.classList.add(...evento.target.dataset.classe.split(" ").filter(Boolean));

        const menu = evento.target.closest("[data-menu-cor]");

        if (menu) {
            fecharMenu(menu, true);
        }
    });

    // Edição em modal (RF06): clicar no cartão abre a nota ampliada por cima do mural, sem trocar de página.
    // O formulário vem do servidor (o mesmo GET da página de edição, com X-Requested-With: fetch) e é enviado
    // em segundo plano; com erro de validação, o servidor devolve o formulário com as mensagens (422) e o
    // modal continua aberto. Salvo, o modal fecha e o mural é atualizado no lugar. Se algo falhar, ou
    // sem JavaScript, o cartão leva à página de edição, como antes.
    const modal = document.createElement("dialog");
    modal.className = "modal-nota";
    modal.setAttribute("aria-labelledby", "modal-nota-rotulo");
    document.body.append(modal);

    let origemModal = null;
    let estadoInicial = "";
    let carregando = false;

    const formularioModal = () => modal.querySelector("form[data-formulario-modal]");

    const estadoAtual = () => {
        const formulario = formularioModal();
        return formulario ? new URLSearchParams(new FormData(formulario)).toString() : "";
    };

    // A lista sempre tem uma linha vazia no fim: ela não conta como alteração.
    const alterado = () => estadoAtual() !== estadoInicial;

    // Ao abrir, guarda o estado da nota salva; depois de um erro de validação, o formulário volta com o que
    // foi digitado, e a comparação continua sendo com a nota salva.
    const prepararConteudo = (html, abrindo) => {
        modal.innerHTML = html;
        const formulario = formularioModal();
        formulario.querySelectorAll("[data-editor-lista]").forEach(iniciarEditorLista);

        // A descrição cresce com o texto. Onde o CSS não faz isso sozinho (field-sizing), ajusta aqui.
        const descricao = formulario.querySelector(".modal-descricao");

        if (descricao && !CSS.supports("field-sizing", "content")) {
            const crescer = () => {
                descricao.style.height = "auto";
                descricao.style.height = `${descricao.scrollHeight}px`;
            };
            descricao.addEventListener("input", crescer);
            requestAnimationFrame(crescer);
        }

        if (abrindo) {
            estadoInicial = estadoAtual();
        }

        return formulario;
    };

    const focarPrimeiroCampo = formulario => {
        const comErro = formulario.querySelector(".text-danger:not(:empty)");
        const campo = comErro?.previousElementSibling?.matches("input, textarea")
            ? comErro.previousElementSibling
            : formulario.querySelector(".modal-titulo");
        campo.focus();
        campo.setSelectionRange?.(campo.value.length, campo.value.length);
    };

    const perguntarDescarte = perguntar => {
        const formulario = formularioModal();
        formulario.querySelector("[data-acoes-modal]").hidden = perguntar;
        formulario.querySelector("[data-descartar-modal]").hidden = !perguntar;
        formulario.querySelector(perguntar ? "[data-continuar-modal]" : "button[type=submit]").focus();
    };

    const fecharModal = () => {
        modal.classList.add("saindo");

        const terminar = () => {
            modal.classList.remove("saindo");
            modal.close();
            modal.replaceChildren();
            origemModal?.focus();
        };

        if (matchMedia("(prefers-reduced-motion: reduce)").matches) {
            terminar();
        } else {
            setTimeout(terminar, 120);
        }
    };

    // Fechar sem salvar: se algo mudou, pergunta antes, no rodapé do próprio modal.
    const pedirFechamento = () => {
        if (formularioModal() && alterado()) {
            perguntarDescarte(true);
        } else {
            fecharModal();
        }
    };

    const abrirModal = async link => {
        if (carregando) {
            return;
        }

        carregando = true;
        origemModal = link;

        try {
            const resposta = await fetch(link.href, { headers: { "X-Requested-With": "fetch" } });

            if (!resposta.ok) {
                throw new Error(resposta.statusText);
            }

            const formulario = prepararConteudo(await resposta.text(), true);
            modal.showModal();
            focarPrimeiroCampo(formulario);
        } catch {
            location.assign(link.href);
        } finally {
            carregando = false;
        }
    };

    // Excluir (no modal ou no cartão da categoria): fecha o modal e exclui com "Desfazer". Sem o cartão
    // na página, ou com Ctrl/Cmd, o link leva à página de confirmação, como sem JavaScript.
    document.addEventListener("click", evento => {
        const link = evento.target.closest?.("a[data-excluir]");
        const token = tokenAntifalsificacao();

        if (!link || evento.button !== 0 || evento.ctrlKey || evento.metaKey || evento.shiftKey || evento.altKey
            || !cartaoPorId(link.dataset.id) || !token) {
            return;
        }

        evento.preventDefault();
        const corpo = new FormData();
        corpo.append("__RequestVerificationToken", token);

        if (modal.open) {
            fecharModal();
        }

        acaoComDesfazer({ id: link.dataset.id, url: link.href, corpo, texto: link.dataset.excluir });
    });

    document.addEventListener("click", evento => {
        const link = evento.target.closest?.("a[data-abrir-edicao]");

        // Ctrl/Cmd/Shift ou o botão do meio continuam abrindo a página de edição em outra aba.
        if (!link || evento.button !== 0 || evento.ctrlKey || evento.metaKey || evento.shiftKey || evento.altKey) {
            return;
        }

        evento.preventDefault();
        abrirModal(link);
    });

    modal.addEventListener("submit", async evento => {
        const formulario = evento.target;

        if (!formulario.matches("[data-formulario-modal]") || formulario.dataset.envioNormal) {
            return;
        }

        evento.preventDefault();
        const salvar = formulario.querySelector("button[type=submit]");
        salvar.disabled = true;

        try {
            const resposta = await fetch(formulario.action, {
                method: "POST",
                body: new FormData(formulario),
                headers: { "X-Requested-With": "fetch" }
            });

            if (resposta.status === 422) {
                focarPrimeiroCampo(prepararConteudo(await resposta.text(), false));
                return;
            }

            if (!resposta.ok) {
                throw new Error(resposta.statusText);
            }

            // Salvo: fecha o modal e atualiza só o mural, sem recarregar a página nem mostrar aviso. O foco
            // volta para o cartão editado, que foi trocado pelo novo.
            const id = origemModal?.closest(".cartao[data-id]")?.dataset.id;
            fecharModal();
            await atualizarMural();
            setTimeout(() => cartaoPorId(id)?.querySelector(".cartao-titulo a")?.focus({ preventScroll: true }), 130);
        } catch {
            formulario.dataset.envioNormal = "true";
            salvar.disabled = false;
            formulario.requestSubmit();
        }
    });

    // Clique no fundo escurecido (fora da folha). Só conta se começou no fundo: arrastar uma seleção de
    // texto para fora da folha não fecha o modal.
    let toqueNoFundo = false;
    modal.addEventListener("pointerdown", evento => toqueNoFundo = evento.target === modal);

    modal.addEventListener("click", evento => {
        if (evento.target === modal) {
            if (!toqueNoFundo) {
                return;
            }

            pedirFechamento();
            return;
        }

        if (evento.target.closest("[data-fechar-modal]")) {
            pedirFechamento();
        } else if (evento.target.closest("[data-continuar-modal]")) {
            perguntarDescarte(false);
            focarPrimeiroCampo(formularioModal());
        } else if (evento.target.closest("[data-descartar-confirmar]")) {
            fecharModal();
        }
    });

    modal.addEventListener("keydown", evento => {
        // Ctrl+Enter salva de qualquer campo.
        if (evento.key === "Enter" && (evento.ctrlKey || evento.metaKey)) {
            evento.preventDefault();
            formularioModal()?.requestSubmit();
        }
    });

    // Esc: com a pergunta de descarte à mostra, volta a editar; senão, pede para fechar.
    modal.addEventListener("cancel", evento => {
        evento.preventDefault();
        const pergunta = modal.querySelector("[data-descartar-modal]");

        if (pergunta && !pergunta.hidden) {
            perguntarDescarte(false);
            focarPrimeiroCampo(formularioModal());
        } else {
            pedirFechamento();
        }
    });

    // Formulários com data-envio-automatico são enviados ao mudar um <select> (ordenação da lista).
    iniciarEnvioAutomatico(document);

    // Avisos vindos do servidor somem depois de alguns segundos, ou ao clicar em fechar.
    document.querySelectorAll('.notificacao').forEach(aviso => prepararAviso(aviso, 5000));

    // Imagem em janela (link "Academia do Programador" do rodapé): a imagem sozinha no centro, com a legenda
    // embaixo, num <dialog>. Abre quando a imagem já carregou (sem saltos); fecha com Esc, com o X ou clicando
    // fora da imagem, com um esmaecer curto. Ctrl/Cmd+clique abre a imagem em outra aba.
    const janelaImagem = document.createElement('dialog');
    janelaImagem.className = 'modal-imagem';
    janelaImagem.setAttribute('aria-labelledby', 'modal-imagem-titulo');
    document.body.append(janelaImagem);
    let origemImagem = null;

    const fecharImagem = () => {
        if (!janelaImagem.open || janelaImagem.classList.contains('saindo')) {
            return;
        }

        const terminar = () => {
            janelaImagem.classList.remove('saindo');
            janelaImagem.close();
        };

        if (reduzirMovimento()) {
            terminar();
        } else {
            janelaImagem.classList.add('saindo');
            setTimeout(terminar, 120);
        }
    };

    janelaImagem.addEventListener('click', evento => {
        if (!evento.target.closest('.imagem-figura img, .modal-imagem-vazia') || evento.target.closest('[data-fechar-imagem]')) {
            fecharImagem();
        }
    });

    janelaImagem.addEventListener('cancel', evento => {
        evento.preventDefault();
        fecharImagem();
    });

    janelaImagem.addEventListener('close', () => {
        janelaImagem.replaceChildren();
        origemImagem?.focus();
    });

    document.addEventListener('click', evento => {
        const link = evento.target.closest?.('a[data-abrir-imagem]');

        if (!link || evento.button !== 0 || evento.ctrlKey || evento.metaKey || evento.shiftKey || evento.altKey) {
            return;
        }

        evento.preventDefault();
        origemImagem = link;
        const titulo = link.dataset.tituloImagem || link.textContent.trim();

        janelaImagem.innerHTML = `
            <button type="button" class="btn btn-icone btn-fechar-imagem" data-fechar-imagem aria-label="Fechar imagem">
                <i class="bi bi-x-lg"></i>
            </button>
            <figure class="imagem-figura">
                <figcaption>
                    <span class="imagem-legenda" id="modal-imagem-titulo"></span>
                    <span class="imagem-dica">Esc ou clique fora para fechar</span>
                </figcaption>
            </figure>`;
        janelaImagem.querySelector('.imagem-legenda').textContent = titulo;

        const figura = janelaImagem.querySelector('.imagem-figura');
        const mostrar = () => {
            janelaImagem.showModal();
            janelaImagem.querySelector('[data-fechar-imagem]').focus();
        };

        const imagem = new Image();
        imagem.alt = titulo;
        imagem.addEventListener('load', () => {
            figura.prepend(imagem);
            mostrar();
        }, { once: true });
        imagem.addEventListener('error', () => {
            const aviso = document.createElement('p');
            aviso.className = 'modal-imagem-vazia';
            aviso.textContent = 'A imagem ainda não foi adicionada.';
            figura.prepend(aviso);
            mostrar();
        }, { once: true });
        imagem.src = link.href;
    });

    // Contador de caracteres: <span data-contador="id-do-campo">, usando o maxlength do campo.
    document.querySelectorAll('[data-contador]').forEach(contador => {
        const campo = document.getElementById(contador.dataset.contador);
        const limite = Number(campo?.getAttribute('maxlength'));

        if (!campo || !limite) {
            return;
        }

        const atualizar = () => {
            contador.textContent = `${campo.value.length} de ${limite}`;
            contador.classList.toggle('perto-do-limite', campo.value.length >= limite * 0.9);
        };

        campo.addEventListener('input', atualizar);
        atualizar();
    });

    // Atalho N: leva o cursor para "Criar uma nota…" (ou "Criar uma categoria…"), se não estiver digitando
    // em outro campo nem com um modal aberto.
    document.addEventListener('keydown', evento => {
        if (evento.key.toLowerCase() !== 'n' || evento.ctrlKey || evento.metaKey || evento.altKey || evento.repeat) {
            return;
        }

        const alvo = evento.target;
        const digitando = alvo instanceof Element && alvo.closest('input, textarea, select, [contenteditable]');
        const campo = document.querySelector('[data-captura] .captura-titulo');

        if (digitando || !campo || document.querySelector('dialog[open]')) {
            return;
        }

        evento.preventDefault();
        campo.focus();
    });

    // Modal da nota sem lista: "Adicionar lista" mostra o editor e leva o cursor ao primeiro item.
    document.addEventListener('click', evento => {
        const botao = evento.target.closest?.('[data-adicionar-lista]');
        const lista = botao?.closest('form')?.querySelector('[data-lista-modal]');

        if (!lista) {
            return;
        }

        lista.hidden = false;
        botao.remove();
        lista.querySelector('.item-campo')?.focus();
    });

    // Largura da barra de rolagem, para o modal compensar quando trava a rolagem da página (ver site.css).
    // É medida antes de cada interação, enquanto nenhum modal está aberto.
    const medirBarraRolagem = () => {
        if (!document.querySelector('dialog[open]')) {
            const largura = window.innerWidth - document.documentElement.clientWidth;
            document.documentElement.style.setProperty('--barra-rolagem', `${largura}px`);
        }
    };

    ['pointerdown', 'keydown'].forEach(tipo => document.addEventListener(tipo, medirBarraRolagem, true));
    window.addEventListener('resize', medirBarraRolagem);
    medirBarraRolagem();
})();
