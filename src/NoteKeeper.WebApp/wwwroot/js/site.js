// RechKeeper: pequenas melhorias de uso. Sem JavaScript, tudo continua funcionando.
(() => {
    // Editor da lista de tarefas: a última linha fica sempre vazia ("Item da lista"); escrever nela cria
    // o item e outra linha vazia aparece. Enter vai para o próximo item; Backspace num item vazio o remove.
    // Os índices dos campos (Itens[0].Texto…) são refeitos a cada mudança, para o ASP.NET ler a lista inteira.
    document.querySelectorAll("[data-editor-lista]").forEach(editor => {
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
    });

    // Caixa "Criar uma nota…": fechada mostra só o título; abre ao clicar ou focar.
    document.querySelectorAll('[data-captura]').forEach(caixa => {
        const titulo = caixa.querySelector('.captura-titulo');
        const descricao = caixa.querySelector('.captura-descricao');
        const itensVazios = () => [...caixa.querySelectorAll(".item-campo")].every(campo => !campo.value.trim());
        const vazia = () => !titulo.value.trim() && !descricao.value.trim() && itensVazios();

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

    // Ações no próprio cartão (cor e itens da lista): enviadas em segundo plano, e o cartão muda no lugar,
    // sem recarregar a página nem perder a rolagem. Se o envio falhar, o formulário vai do jeito normal.
    const atualizarCartao = {
        item(formulario) {
            const botao = formulario.querySelector(".caixa-item");
            const marcado = botao.getAttribute("aria-checked") !== "true";
            botao.setAttribute("aria-checked", String(marcado));
            botao.querySelector(".bi").className = `bi ${marcado ? "bi-check-square" : "bi-square"}`;
            formulario.closest(".item-lista").classList.toggle("concluido", marcado);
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

    // Menu de cores: um aberto por vez; fecha ao clicar fora ou com Esc.
    const menusCor = document.querySelectorAll("[data-menu-cor]");

    menusCor.forEach(menu => menu.addEventListener("toggle", () => {
        if (menu.open) {
            menusCor.forEach(outro => outro !== menu && (outro.open = false));
        }
    }));

    document.addEventListener("pointerdown", evento => {
        menusCor.forEach(menu => {
            if (menu.open && !menu.contains(evento.target)) {
                menu.open = false;
            }
        });
    });

    document.addEventListener("keydown", evento => {
        const menu = evento.key === "Escape" ? document.querySelector("[data-menu-cor][open]") : null;

        if (menu) {
            menu.open = false;
            menu.querySelector("summary").focus();
        }
    });

    // Formulário completo: a folha já mostra a cor escolhida.
    document.querySelectorAll("form[data-cor-alvo]").forEach(formulario => {
        formulario.addEventListener("change", evento => {
            if (evento.target.name !== "Cor") {
                return;
            }

            formulario.classList.remove(...[...formulario.classList].filter(classe => classe === "com-cor" || classe.startsWith("cor-")));
            formulario.classList.add(...evento.target.dataset.classe.split(" ").filter(Boolean));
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
})();
