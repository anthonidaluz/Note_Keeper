// NoteKeeper: pequenas melhorias de uso. Sem JavaScript, tudo continua funcionando.
(() => {
    const raiz = document.documentElement;
    const telaLarga = window.matchMedia('(min-width: 992px)');

    // Barra lateral: em telas largas, recolhe/expande e lembra a escolha; em telas estreitas, abre a gaveta.
    const botaoLateral = document.querySelector('[data-alternar-lateral]');
    const lateral = document.getElementById('lateral');

    const atualizarEstadoBotao = () => {
        const aberta = telaLarga.matches ? !raiz.classList.contains('lateral-recolhida') : lateral?.classList.contains('show');
        botaoLateral?.setAttribute('aria-expanded', String(Boolean(aberta)));
    };

    botaoLateral?.addEventListener('click', () => {
        if (telaLarga.matches) {
            const recolhida = raiz.classList.toggle('lateral-recolhida');

            try {
                localStorage.setItem('nk-lateral', recolhida ? 'recolhida' : 'aberta');
            } catch {
                // Sem armazenamento local: a escolha vale só para esta página.
            }
        } else if (lateral && window.bootstrap) {
            bootstrap.Offcanvas.getOrCreateInstance(lateral).toggle();
        }

        atualizarEstadoBotao();
    });

    // Com a barra recolhida (só ícones), "Nova categoria" primeiro expande a barra para mostrar o campo.
    document.addEventListener('click', evento => {
        const resumo = evento.target instanceof Element && evento.target.closest('[data-nova-categoria] > summary');

        if (resumo && telaLarga.matches && raiz.classList.contains('lateral-recolhida')) {
            raiz.classList.remove('lateral-recolhida');

            try {
                localStorage.setItem('nk-lateral', 'aberta');
            } catch {
                // Sem armazenamento local: vale só para esta página.
            }

            atualizarEstadoBotao();
        }
    });

    lateral?.addEventListener('shown.bs.offcanvas', atualizarEstadoBotao);
    lateral?.addEventListener('hidden.bs.offcanvas', atualizarEstadoBotao);
    telaLarga.addEventListener('change', atualizarEstadoBotao);
    atualizarEstadoBotao();

    // Caixa "Criar uma nota…": fechada mostra só o título; abre ao clicar ou focar.
    document.querySelectorAll('[data-captura]').forEach(caixa => {
        const titulo = caixa.querySelector('.captura-titulo');
        const descricao = caixa.querySelector('.captura-descricao');
        const vazia = () => !titulo.value.trim() && !descricao.value.trim();

        const abrir = () => caixa.classList.remove('recolhida');
        const fechar = () => {
            caixa.classList.add('recolhida');
            caixa.reset();
        };

        caixa.classList.add('recolhida');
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

        // Sair da caixa pelo teclado também a fecha, se nada foi escrito.
        caixa.addEventListener('focusout', evento => {
            if (!caixa.contains(evento.relatedTarget) && evento.relatedTarget && vazia()) {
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

    // Quadro em alvenaria: cada cartão ocupa as linhas de 1px que a sua altura mais o espaçamento pedem,
    // sem lacunas entre cartões de alturas diferentes. A ordem do HTML (a da ordenação) continua sendo
    // lida por linha. Sem JavaScript, o quadro fica num grid simples.
    document.querySelectorAll('[data-alvenaria]').forEach(quadro => {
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
    });

    // Formulários com data-envio-automatico são enviados ao mudar um <select> (ordenação da lista).
    document.querySelectorAll('form[data-envio-automatico]').forEach(formulario => {
        formulario.querySelectorAll('select').forEach(campo => {
            campo.addEventListener('change', () => formulario.requestSubmit());
        });
    });

    // Avisos de ação somem depois de alguns segundos, ou ao clicar em fechar.
    document.querySelectorAll('.notificacao').forEach(notificacao => {
        const fechar = () => {
            notificacao.classList.add('saindo');
            setTimeout(() => notificacao.remove(), 200);
        };

        notificacao.querySelector('.btn-close')?.addEventListener('click', fechar);
        setTimeout(fechar, 5000);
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

    // "/" leva o cursor para a busca, quando a página tem uma.
    document.addEventListener('keydown', evento => {
        const busca = document.getElementById('busca');
        const alvo = evento.target;
        const digitando = alvo instanceof HTMLElement
            && (alvo.isContentEditable || ['INPUT', 'TEXTAREA', 'SELECT'].includes(alvo.tagName));

        if (evento.key === '/' && busca && !digitando && !evento.ctrlKey && !evento.metaKey && !evento.altKey) {
            evento.preventDefault();
            busca.focus();
            busca.select();
        }
    });
})();
