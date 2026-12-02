using NoteKeeper.Dominio.ModuloCategoria;
using NoteKeeper.Dominio.ModuloNota;

namespace NoteKeeper.Dominio.Testes.ModuloNota;

[TestClass]
public sealed class NotaTestes
{
    [TestMethod]
    public void Deve_ser_valida_com_dados_corretos()
    {
        Nota nota = new("Reunião", "Pauta da semana", Prioridade.Alta);

        Assert.IsEmpty(nota.Validar());
    }

    [TestMethod]
    public void Deve_iniciar_nao_arquivada_com_data_de_criacao_e_sem_data_de_atualizacao()
    {
        DateTime antes = DateTime.Now;

        Nota nota = new("Reunião", null, Prioridade.Media);

        Assert.IsFalse(nota.Arquivada);
        Assert.IsGreaterThanOrEqualTo(antes, nota.DataCriacao);
        Assert.IsNull(nota.DataAtualizacao);
        Assert.IsEmpty(nota.Categorias);
    }

    [TestMethod]
    [DataRow("")]
    [DataRow("   ")]
    [DataRow(null)]
    public void Deve_exigir_titulo_ou_descricao(string? titulo)
    {
        Nota nota = new(titulo, "   ", Prioridade.Baixa);

        List<string> erros = nota.Validar();

        Assert.HasCount(1, erros);
        Assert.AreEqual(Nota.MensagemTituloOuDescricao, erros[0]);
    }

    [TestMethod]
    public void Deve_aceitar_nota_so_com_descricao()
    {
        Nota nota = new(null, "Comprar pão", Prioridade.Baixa);

        Assert.IsEmpty(nota.Validar());
        Assert.AreEqual(string.Empty, nota.Titulo);
    }

    [TestMethod]
    public void Deve_rejeitar_titulo_maior_que_o_maximo()
    {
        Nota nota = new(new string('a', Nota.TamanhoMaximoTitulo + 1), null, Prioridade.Baixa);

        Assert.HasCount(1, nota.Validar());
    }

    [TestMethod]
    [DataRow(1)]
    [DataRow(Nota.TamanhoMaximoTitulo)]
    public void Deve_aceitar_titulo_nos_limites(int tamanho)
    {
        Nota nota = new(new string('a', tamanho), null, Prioridade.Baixa);

        Assert.IsEmpty(nota.Validar());
    }

    [TestMethod]
    public void Deve_aceitar_descricao_no_limite()
    {
        Nota nota = new("Reunião", new string('a', Nota.TamanhoMaximoDescricao), Prioridade.Baixa);

        Assert.IsEmpty(nota.Validar());
    }

    [TestMethod]
    public void Deve_rejeitar_descricao_maior_que_o_maximo()
    {
        Nota nota = new("Reunião", new string('a', Nota.TamanhoMaximoDescricao + 1), Prioridade.Baixa);

        Assert.HasCount(1, nota.Validar());
    }

    [TestMethod]
    [DataRow("")]
    [DataRow("   ")]
    public void Deve_tratar_descricao_em_branco_como_vazia(string descricao)
    {
        Nota nota = new("Reunião", descricao, Prioridade.Baixa);

        Assert.IsNull(nota.Descricao);
    }

    [TestMethod]
    public void Deve_remover_espacos_nas_pontas_do_titulo_e_da_descricao()
    {
        Nota nota = new("  Reunião  ", "  Pauta  ", Prioridade.Baixa);

        Assert.AreEqual("Reunião", nota.Titulo);
        Assert.AreEqual("Pauta", nota.Descricao);
    }

    [TestMethod]
    public void Deve_rejeitar_prioridade_invalida()
    {
        Nota nota = new("Reunião", null, (Prioridade)99);

        Assert.HasCount(1, nota.Validar());
    }

    [TestMethod]
    public void Nao_deve_repetir_categorias()
    {
        Categoria trabalho = new("Trabalho");

        Nota nota = new("Reunião", null, Prioridade.Alta, [trabalho, trabalho]);

        Assert.HasCount(1, nota.Categorias);
    }

    [TestMethod]
    public void Atualizar_deve_alterar_dados_e_definir_data_de_atualizacao()
    {
        Nota nota = new("Reunião", null, Prioridade.Baixa);
        DateTime dataCriacao = nota.DataCriacao;

        nota.Atualizar("Reunião geral", "Nova pauta", Prioridade.Alta, []);

        Assert.AreEqual("Reunião geral", nota.Titulo);
        Assert.AreEqual("Nova pauta", nota.Descricao);
        Assert.AreEqual(Prioridade.Alta, nota.Prioridade);
        Assert.AreEqual(dataCriacao, nota.DataCriacao);
        Assert.IsNotNull(nota.DataAtualizacao);
        Assert.IsGreaterThanOrEqualTo(dataCriacao, nota.DataAtualizacao.Value);
    }

    [TestMethod]
    public void Atualizar_deve_sincronizar_categorias_mantendo_as_que_continuam()
    {
        Categoria trabalho = new("Trabalho");
        Categoria pessoal = new("Pessoal");
        Categoria estudos = new("Estudos");
        Nota nota = new("Reunião", null, Prioridade.Baixa, [trabalho, pessoal]);
        List<Categoria> listaOriginal = nota.Categorias;

        nota.Atualizar("Reunião", null, Prioridade.Baixa, [pessoal, estudos]);

        CollectionAssert.AreEquivalent(new[] { pessoal, estudos }, nota.Categorias);
        Assert.AreSame(listaOriginal, nota.Categorias);
    }

    [TestMethod]
    public void Arquivar_deve_marcar_como_arquivada_e_definir_data_de_atualizacao()
    {
        Nota nota = new("Reunião", null, Prioridade.Baixa);

        nota.Arquivar();

        Assert.IsTrue(nota.Arquivada);
        Assert.IsNotNull(nota.DataAtualizacao);
    }

    [TestMethod]
    public void Desarquivar_deve_tornar_a_nota_ativa_e_atualizar_a_data()
    {
        Nota nota = new("Reunião", null, Prioridade.Baixa);
        nota.Arquivar();
        DateTime dataArquivamento = nota.DataAtualizacao!.Value;
        Thread.Sleep(5);

        nota.Desarquivar();

        Assert.IsFalse(nota.Arquivada);
        Assert.IsGreaterThan(dataArquivamento, nota.DataAtualizacao!.Value);
    }

    [TestMethod]
    public void Arquivar_nota_ja_arquivada_nao_deve_alterar_a_data_de_atualizacao()
    {
        Nota nota = new("Reunião", null, Prioridade.Baixa);
        nota.Arquivar();
        DateTime? dataArquivamento = nota.DataAtualizacao;
        Thread.Sleep(5);

        nota.Arquivar();

        Assert.IsTrue(nota.Arquivada);
        Assert.AreEqual(dataArquivamento, nota.DataAtualizacao);
    }

    [TestMethod]
    public void Desarquivar_nota_ativa_nao_deve_alterar_nada()
    {
        Nota nota = new("Reunião", null, Prioridade.Baixa);

        nota.Desarquivar();

        Assert.IsFalse(nota.Arquivada);
        Assert.IsNull(nota.DataAtualizacao);
    }

    [TestMethod]
    public void Atualizar_com_lista_vazia_deve_remover_todas_as_categorias()
    {
        Nota nota = new("Reunião", null, Prioridade.Baixa, [new Categoria("Trabalho")]);

        nota.Atualizar("Reunião", null, Prioridade.Baixa, []);

        Assert.IsEmpty(nota.Categorias);
    }

    [TestMethod]
    public void Mover_entre_colunas_deve_trocar_so_o_vinculo_da_origem()
    {
        Categoria casa = new("Casa");
        Categoria trabalho = new("Trabalho");
        Categoria estudos = new("Estudos");
        Nota nota = new("Reunião", null, Prioridade.Baixa, [casa, estudos]);

        List<string> erros = nota.MoverEntreCategorias(casa, trabalho);

        Assert.IsEmpty(erros);
        CollectionAssert.AreEquivalent(new[] { estudos.Id, trabalho.Id }, nota.Categorias.Select(c => c.Id).ToArray());
        Assert.IsNotNull(nota.DataAtualizacao);
    }

    [TestMethod]
    public void Mover_para_coluna_onde_ja_esta_deve_apenas_sair_da_origem()
    {
        Categoria casa = new("Casa");
        Categoria trabalho = new("Trabalho");
        Nota nota = new("Reunião", null, Prioridade.Baixa, [casa, trabalho]);

        List<string> erros = nota.MoverEntreCategorias(casa, trabalho);

        Assert.IsEmpty(erros);
        Assert.HasCount(1, nota.Categorias);
        Assert.AreEqual(trabalho.Id, nota.Categorias[0].Id);
    }

    [TestMethod]
    public void Mover_de_sem_categoria_deve_adicionar_o_destino()
    {
        Categoria casa = new("Casa");
        Nota nota = new("Reunião", null, Prioridade.Baixa);

        List<string> erros = nota.MoverEntreCategorias(null, casa);

        Assert.IsEmpty(erros);
        Assert.AreEqual(casa.Id, nota.Categorias.Single().Id);
    }

    [TestMethod]
    public void Mover_para_sem_categoria_deve_remover_a_unica_categoria_e_ir_para_o_fim()
    {
        Categoria casa = new("Casa");
        Nota nota = new("Reunião", null, Prioridade.Baixa, [casa]);
        nota.DefinirPosicaoSemCategoria(0);

        List<string> erros = nota.MoverEntreCategorias(casa, null);

        Assert.IsEmpty(erros);
        Assert.IsEmpty(nota.Categorias);
        Assert.IsGreaterThan(0L, nota.PosicaoSemCategoria);
    }

    [TestMethod]
    public void Mover_para_sem_categoria_com_outras_categorias_deve_ser_recusado()
    {
        Categoria casa = new("Casa");
        Categoria trabalho = new("Trabalho");
        Nota nota = new("Reunião", null, Prioridade.Baixa, [casa, trabalho]);

        List<string> erros = nota.MoverEntreCategorias(casa, null);

        Assert.AreEqual(Nota.MensagemOutrasCategorias, erros.Single());
        Assert.HasCount(2, nota.Categorias);
    }

    [TestMethod]
    public void Mover_de_coluna_em_que_a_nota_nao_esta_deve_ser_recusado()
    {
        Categoria casa = new("Casa");
        Categoria trabalho = new("Trabalho");
        Nota nota = new("Reunião", null, Prioridade.Baixa, [trabalho]);

        List<string> erros = nota.MoverEntreCategorias(casa, trabalho);

        Assert.AreEqual(Nota.MensagemForaDaColuna, erros.Single());
        Assert.IsNull(nota.DataAtualizacao);
    }

    [TestMethod]
    public void Mover_para_a_mesma_coluna_nao_deve_alterar_nada()
    {
        Categoria casa = new("Casa");
        Nota nota = new("Reunião", null, Prioridade.Baixa, [casa]);

        Assert.IsEmpty(nota.MoverEntreCategorias(casa, casa));
        Assert.IsNull(nota.DataAtualizacao);
    }
}