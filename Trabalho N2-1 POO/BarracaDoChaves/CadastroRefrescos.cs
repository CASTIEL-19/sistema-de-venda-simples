using System.Collections.Generic;

public class CadastroRefrescos
{
    public List<produto> produtos = new List<produto>();
    private int proximoCodigo = 1;

    public produto AdicionarProduto(string nome, string descricao, double preco, int estoque)
    {
        if (nome == null || nome == "" || preco <= 0 || estoque < 0)
        {
            return null;
        }

        produto novo = new produto();
        novo.codigo = proximoCodigo;
        novo.nome = nome;
        novo.descricao = descricao;
        novo.preco = preco;
        novo.estoque = estoque;

        produtos.Add(novo);
        proximoCodigo++;
        return novo;
    }

    public produto BuscarPorCodigo(int codigo)
    {
        return produtos.Find(p => p.codigo == codigo);
    }

    public produto BuscarPorNome(string nome)
    {
        if (nome == null)
        {
            return null;
        }

        foreach (produto p in produtos)
        {
            if (p.nome.ToLower() == nome.ToLower())
            {
                return p;
            }
        }
        return null;
    }

    public bool AlterarProduto(int codigo, string nome, string descricao, double preco, int estoque)
    {
        produto encontrado = BuscarPorCodigo(codigo);
        if (encontrado == null || nome == null || nome == "" || preco <= 0 || estoque < 0)
        {
            return false;
        }

        encontrado.nome = nome;
        encontrado.descricao = descricao;
        encontrado.preco = preco;
        encontrado.estoque = estoque;
        return true;
    }

    public bool RemoverProduto(int codigo)
    {
        produto encontrado = BuscarPorCodigo(codigo);
        if (encontrado == null)
        {
            return false;
        }

        produtos.Remove(encontrado);
        return true;
    }

    public void SincronizarProximoCodigo(int novoProximoCodigo)
    {
        if (novoProximoCodigo > proximoCodigo)
        {
            proximoCodigo = novoProximoCodigo;
        }
    }
}
