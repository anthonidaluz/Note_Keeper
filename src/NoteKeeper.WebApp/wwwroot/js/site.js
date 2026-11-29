// Formulários marcados com data-envio-automatico são enviados ao mudar um <select>
// (ex.: filtro de categoria e ordenação da listagem de notas). O botão continua
// funcionando para quem navega pelo teclado ou sem JavaScript.
document.querySelectorAll('form[data-envio-automatico]').forEach(formulario => {
    formulario.querySelectorAll('select').forEach(campo => {
        campo.addEventListener('change', () => formulario.requestSubmit());
    });
});