using Xunit;

public class VendaTests
{
    private produto CriarProduto()
    {
        produto tamarindo = new produto();
        tamarindo.codigo = 2;
        tamarindo.nome = "Refresco de tamarindo";
        tamarindo.preco = 6;
        tamarindo.estoque = 10;
        return tamarindo;
    }

    private ItemVenda CriarItem(produto refresco, int quantidade)
    {
        ItemVenda item = new ItemVenda();
        item.Produto = refresco;
        item.CodigoProduto = refresco.codigo;
        item.NomeProduto = refresco.nome;
        item.QuantidadeVendida = quantidade;
        return item;
    }

    [Fact]
    public void AdicionarItem_CalculaOTotalSemAbaterEstoque()
    {
        produto tamarindo = CriarProduto();
        Venda venda = new Venda();

        bool adicionou = venda.AdicionarItem(CriarItem(tamarindo, 2));

        Assert.True(adicionou);
        Assert.Equal(1, venda.itens.Count);
        Assert.Equal(12.0, venda.totalVenda);
        Assert.Equal(10, tamarindo.estoque);
    }

    [Fact]
    public void RemoverItem_QuantidadeZeroRetiraDaVenda()
    {
        produto tamarindo = CriarProduto();
        Venda venda = new Venda();
        venda.AdicionarItem(CriarItem(tamarindo, 2));

        bool removeu = venda.AdicionarItem(CriarItem(tamarindo, 0));

        Assert.True(removeu);
        Assert.Equal(0, venda.itens.Count);
        Assert.Equal(0.0, venda.totalVenda);
    }

    [Fact]
    public void AdicionarItem_SomandoRespeitaQuantidadeAnterior()
    {
        produto tamarindo = CriarProduto();
        Venda venda = new Venda();
        venda.AdicionarItem(CriarItem(tamarindo, 2));

        bool adicionou = venda.AdicionarItem(CriarItem(tamarindo, 3), true);

        Assert.True(adicionou);
        Assert.Equal(5, venda.itens[0].QuantidadeVendida);
        Assert.Equal(30.0, venda.totalVenda);
    }

    [Fact]
    public void AdicionarItem_SubstituindoNaoSoma()
    {
        produto tamarindo = CriarProduto();
        Venda venda = new Venda();
        venda.AdicionarItem(CriarItem(tamarindo, 2));

        bool alterou = venda.AdicionarItem(CriarItem(tamarindo, 3), false);

        Assert.True(alterou);
        Assert.Equal(3, venda.itens[0].QuantidadeVendida);
        Assert.Equal(18.0, venda.totalVenda);
    }

    [Fact]
    public void AdicionarItem_ComEstoqueInsuficienteNaoAlteraVenda()
    {
        produto tamarindo = CriarProduto();
        Venda venda = new Venda();

        bool adicionou = venda.AdicionarItem(CriarItem(tamarindo, 15));

        Assert.False(adicionou);
        Assert.Equal(0, venda.itens.Count);
        Assert.Equal(10, tamarindo.estoque);
    }

    [Fact]
    public void PagarDinheiro_DescontaEstoqueECalculaTroco()
    {
        produto tamarindo = CriarProduto();
        Venda venda = new Venda();
        venda.AdicionarItem(CriarItem(tamarindo, 2));
        PagamentoDinheiro pagamento = new PagamentoDinheiro();
        pagamento.ValorRecebido = 20;
        pagamento.Confirmado = true;

        bool pagou = venda.Pagar(pagamento);

        Assert.True(pagou);
        Assert.Equal(8, tamarindo.estoque);
        Assert.Equal(8.0, venda.troco);
    }

    [Fact]
    public void PagarCredito_RegistraParcelas()
    {
        produto tamarindo = CriarProduto();
        Venda venda = new Venda();
        venda.AdicionarItem(CriarItem(tamarindo, 3));
        PagamentoCredito pagamento = new PagamentoCredito();
        pagamento.QuantidadeParcelas = 3;
        pagamento.Confirmado = true;

        bool pagou = venda.Pagar(pagamento);

        Assert.True(pagou);
        Assert.Equal(3, venda.parcelas);
        Assert.Equal(7, tamarindo.estoque);
    }

    [Fact]
    public void PagarCredito_MaisDeDozeParcelasNaoConfirma()
    {
        produto tamarindo = CriarProduto();
        Venda venda = new Venda();
        venda.AdicionarItem(CriarItem(tamarindo, 2));
        PagamentoCredito pagamento = new PagamentoCredito();
        pagamento.QuantidadeParcelas = 13;
        pagamento.Confirmado = true;

        bool pagou = venda.Pagar(pagamento);

        Assert.False(pagou);
        Assert.False(venda.paga);
        Assert.Equal(10, tamarindo.estoque);
    }

    [Fact]
    public void PagarDebito_ConfirmadoDescontaEstoque()
    {
        produto tamarindo = CriarProduto();
        Venda venda = new Venda();
        venda.AdicionarItem(CriarItem(tamarindo, 2));
        PagamentoDebito pagamento = new PagamentoDebito();
        pagamento.Aprovado = true;

        bool pagou = venda.Pagar(pagamento);

        Assert.True(pagou);
        Assert.Equal(8, tamarindo.estoque);
    }

    [Fact]
    public void PagamentoRecusado_MantemVendaAberta()
    {
        produto tamarindo = CriarProduto();
        Venda venda = new Venda();
        venda.AdicionarItem(CriarItem(tamarindo, 2));
        PagamentoDebito pagamento = new PagamentoDebito();
        pagamento.Aprovado = false;

        bool pagou = venda.Pagar(pagamento);

        Assert.False(pagou);
        Assert.False(venda.paga);
        Assert.Equal(10, tamarindo.estoque);
    }

    [Fact]
    public void CancelarVendaPaga_DevolveEstoque()
    {
        produto tamarindo = CriarProduto();
        Venda venda = new Venda();
        venda.AdicionarItem(CriarItem(tamarindo, 2));
        PagamentoDinheiro pagamento = new PagamentoDinheiro();
        pagamento.ValorRecebido = 12;
        pagamento.Confirmado = true;
        venda.Pagar(pagamento);

        bool cancelou = venda.CancelarVenda();

        Assert.True(cancelou);
        Assert.True(venda.cancelada);
        Assert.Equal(10, tamarindo.estoque);
    }
}
