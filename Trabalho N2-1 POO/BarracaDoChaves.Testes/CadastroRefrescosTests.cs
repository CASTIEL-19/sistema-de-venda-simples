using Xunit;

public class CadastroRefrescosTests
{
    [Fact]
    public void AdicionarProduto_CadastraComCodigoAutomatico()
    {
        CadastroRefrescos cadastro = new CadastroRefrescos();
        produto limao = cadastro.AdicionarProduto("Refresco de limao", "Gelado", 5, 12);
        produto tamarindo = cadastro.AdicionarProduto("Refresco de tamarindo", "Gelado", 6, 10);

        Assert.Equal(1, limao.codigo);
        Assert.Equal(2, tamarindo.codigo);
        Assert.Equal(2, cadastro.produtos.Count);
    }

    [Fact]
    public void AlterarProduto_AtualizaOsDados()
    {
        CadastroRefrescos cadastro = new CadastroRefrescos();
        produto limao = cadastro.AdicionarProduto("Refresco de limao", "Gelado", 5, 12);

        bool alterou = cadastro.AlterarProduto(limao.codigo, "Limao especial", "Com gelo", 7, 15);

        Assert.True(alterou);
        Assert.Equal("Limao especial", limao.nome);
        Assert.Equal(7.0, limao.preco);
        Assert.Equal(15, limao.estoque);
    }

    [Fact]
    public void RemoverProduto_ExcluiDaLista()
    {
        CadastroRefrescos cadastro = new CadastroRefrescos();
        produto groselha = cadastro.AdicionarProduto("Refresco de groselha", "Gelado", 7, 8);

        bool removeu = cadastro.RemoverProduto(groselha.codigo);

        Assert.True(removeu);
        Assert.Equal(0, cadastro.produtos.Count);
    }
}
