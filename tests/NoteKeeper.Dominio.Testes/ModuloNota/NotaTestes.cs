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
    public void Atualizar_deve_alterar_dados_e_definir_data_de_atualizacao()
    {
        Nota nota = new("Reunião", null, Prioridade.Baixa);
        DateTime dataCriacao = nota.DataCriacao;

        nota.Atualizar("Reunião geral", "Nova pauta", Prioridade.Alta);

        Assert.AreEqual("Reunião geral", nota.Titulo);
        Assert.AreEqual("Nova pauta", nota.Descricao);
        Assert.AreEqual(Prioridade.Alta, nota.Prioridade);
        Assert.AreEqual(dataCriacao, nota.DataCriacao);
        Assert.IsNotNull(nota.DataAtualizacao);
        Assert.IsGreaterThanOrEqualTo(dataCriacao, nota.DataAtualizacao.Value);
    }

    [TestMethod]
    public void Definir_posicao_nao_deve_contar_como_atualizacao()
    {
        Nota nota = new("Reunião", null, Prioridade.Baixa);

        nota.DefinirPosicao(4);

        Assert.AreEqual(4, nota.Posicao);
        Assert.IsNull(nota.DataAtualizacao);
    }

    [TestMethod]
    public void Deve_iniciar_nao_fixada()
    {
        Nota nota = new("Reunião", null, Prioridade.Baixa);

        Assert.IsFalse(nota.Fixada);
    }

    [TestMethod]
    public void Fixar_deve_marcar_a_nota_e_definir_data_de_atualizacao()
    {
        Nota nota = new("Reunião", null, Prioridade.Baixa);

        Assert.IsTrue(nota.DefinirFixacao(true));

        Assert.IsTrue(nota.Fixada);
        Assert.IsNotNull(nota.DataAtualizacao);
    }

    [TestMethod]
    public void Desafixar_deve_tirar_a_nota_do_topo()
    {
        Nota nota = new("Reunião", null, Prioridade.Baixa);
        nota.DefinirFixacao(true);

        Assert.IsTrue(nota.DefinirFixacao(false));

        Assert.IsFalse(nota.Fixada);
    }

    [TestMethod]
    public void Fixar_nota_ja_fixada_nao_deve_alterar_a_data_de_atualizacao()
    {
        Nota nota = new("Reunião", null, Prioridade.Baixa);
        nota.DefinirFixacao(true);
        DateTime? atualizacao = nota.DataAtualizacao;

        nota.DefinirFixacao(true);

        Assert.AreEqual(atualizacao, nota.DataAtualizacao);
    }

    [TestMethod]
    public void Nota_arquivada_nao_pode_ser_fixada()
    {
        Nota nota = new("Reunião", null, Prioridade.Baixa);
        nota.Arquivar();

        Assert.IsFalse(nota.DefinirFixacao(true));

        Assert.IsFalse(nota.Fixada);
    }

    [TestMethod]
    public void Arquivar_deve_desafixar_a_nota()
    {
        Nota nota = new("Reunião", null, Prioridade.Baixa);
        nota.DefinirFixacao(true);

        nota.Arquivar();

        Assert.IsFalse(nota.Fixada);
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
    public void Deve_aceitar_nota_so_com_lista()
    {
        Nota nota = new(null, null, Prioridade.Media, itens: [new(null, "Pão"), new(null, "Leite")]);

        Assert.IsEmpty(nota.Validar());
        Assert.HasCount(2, nota.Itens);
    }

    [TestMethod]
    public void Deve_ignorar_itens_sem_texto_e_guardar_a_ordem()
    {
        Nota nota = new("Mercado", null, Prioridade.Baixa, itens: [new(null, " Pão "), new(null, "  "), new(null, "Café", true)]);

        List<ItemChecklist> itens = nota.Itens.OrderBy(i => i.Ordem).ToList();

        Assert.HasCount(2, itens);
        Assert.AreEqual("Pão", itens[0].Texto);
        Assert.AreEqual(0, itens[0].Ordem);
        Assert.AreEqual("Café", itens[1].Texto);
        Assert.AreEqual(1, itens[1].Ordem);
        Assert.IsTrue(itens[1].Concluido);
    }

    [TestMethod]
    public void Atualizar_deve_manter_o_registro_dos_itens_existentes_e_remover_os_ausentes()
    {
        Nota nota = new("Mercado", null, Prioridade.Baixa, itens: [new(null, "Pão"), new(null, "Leite")]);
        ItemChecklist pao = nota.Itens.Single(i => i.Texto == "Pão");

        nota.Atualizar("Mercado", null, Prioridade.Baixa, Cor.Padrao, [new(null, "Café"), new(pao.Id, "Pão francês", true)]);

        List<ItemChecklist> itens = nota.Itens.OrderBy(i => i.Ordem).ToList();
        Assert.HasCount(2, itens);
        Assert.AreEqual("Café", itens[0].Texto);
        Assert.AreSame(pao, itens[1]);
        Assert.AreEqual("Pão francês", pao.Texto);
        Assert.IsTrue(pao.Concluido);
        Assert.AreEqual(1, pao.Ordem);
    }

    [TestMethod]
    public void AlternarItem_deve_marcar_e_desmarcar_o_item()
    {
        Nota nota = new(null, null, Prioridade.Baixa, itens: [new(null, "Pão")]);
        ItemChecklist item = nota.Itens.Single();

        Assert.IsTrue(nota.AlternarItem(item.Id));
        Assert.IsTrue(item.Concluido);
        Assert.IsNotNull(nota.DataAtualizacao);

        Assert.IsTrue(nota.AlternarItem(item.Id));
        Assert.IsFalse(item.Concluido);
    }

    [TestMethod]
    public void AlternarItem_de_outra_nota_deve_retornar_falso()
    {
        Nota nota = new(null, null, Prioridade.Baixa, itens: [new(null, "Pão")]);

        Assert.IsFalse(nota.AlternarItem(Guid.NewGuid()));
        Assert.IsNull(nota.DataAtualizacao);
    }

    [TestMethod]
    public void Deve_rejeitar_item_maior_que_o_maximo()
    {
        Nota nota = new(null, null, Prioridade.Baixa, itens: [new(null, new string('a', ItemChecklist.TamanhoMaximoTexto + 1))]);

        Assert.HasCount(1, nota.Validar());
    }

    [TestMethod]
    public void Deve_rejeitar_lista_maior_que_o_maximo()
    {
        IEnumerable<DadosItemChecklist> itens = Enumerable.Range(0, Nota.QuantidadeMaximaItens + 1)
            .Select(i => new DadosItemChecklist(null, $"Item {i}"));

        Nota nota = new("Lista longa", null, Prioridade.Baixa, itens: itens);

        Assert.HasCount(1, nota.Validar());
    }

    [TestMethod]
    public void DefinirCor_deve_trocar_a_cor_e_contar_como_atualizacao()
    {
        Nota nota = new("Reunião", null, Prioridade.Media);

        Assert.AreEqual(Cor.Padrao, nota.Cor);

        nota.DefinirCor(Cor.Verde);

        Assert.AreEqual(Cor.Verde, nota.Cor);
        Assert.IsNotNull(nota.DataAtualizacao);
    }

    [TestMethod]
    public void Deve_rejeitar_cor_invalida()
    {
        Nota nota = new("Reunião", null, Prioridade.Media, (Cor)99);

        Assert.HasCount(1, nota.Validar());
    }
}
