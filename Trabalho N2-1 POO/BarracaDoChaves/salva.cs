using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;

public static class PersistenciaDados
{
    public static void SalvarProdutos(string caminhoArquivo, List<produto> produtos)
    {
        List<string> linhas = new List<string>();

        foreach (produto p in produtos)
        {
            string precoFormatado = p.preco.ToString(CultureInfo.InvariantCulture);
            string linha = $"{p.codigo};{p.nome};{p.descricao};{precoFormatado};{p.estoque}";
            linhas.Add(linha);
        }

        File.WriteAllLines(caminhoArquivo, linhas);
    }

    public static void CarregarProdutos(string caminhoArquivo, CadastroRefrescos cadastro)
    {
        if (!File.Exists(caminhoArquivo))
        {
            return;
        }

        cadastro.produtos.Clear();
        string[] linhas = File.ReadAllLines(caminhoArquivo);
        int maiorCodigo = 0;

        foreach (string linha in linhas)
        {
            if (string.IsNullOrWhiteSpace(linha))
            {
                continue;
            }

            string[] partes = linha.Split(';');
            if (partes.Length < 5)
            {
                continue;
            }

            produto p = new produto
            {
                codigo = int.Parse(partes[0], CultureInfo.InvariantCulture),
                nome = partes[1],
                descricao = partes[2],
                preco = double.Parse(partes[3], CultureInfo.InvariantCulture),
                estoque = int.Parse(partes[4], CultureInfo.InvariantCulture)
            };

            cadastro.produtos.Add(p);
            if (p.codigo > maiorCodigo)
            {
                maiorCodigo = p.codigo;
            }
        }

        cadastro.SincronizarProximoCodigo(maiorCodigo + 1);
    }

    public static void SalvarVendas(string caminhoArquivo, List<Venda> vendas)
    {
        List<string> linhas = new List<string>();

        foreach (Venda v in vendas)
        {
            List<string> itensFormatados = new List<string>();

            foreach (ItemVenda item in v.itens)
            {
                string totalItemStr = item.TotalItem.ToString(CultureInfo.InvariantCulture);
                string nomeLimpo = (item.NomeProduto ?? "").Replace(";", ",").Replace("|", "/");
                itensFormatados.Add($"{item.CodigoProduto}:{nomeLimpo}:{item.QuantidadeVendida}:{totalItemStr}");
            }

            string itensStr = string.Join("|", itensFormatados);
            string totalStr = v.totalVenda.ToString(CultureInfo.InvariantCulture);
            string trocoStr = v.troco.ToString(CultureInfo.InvariantCulture);
            string pagLimpo = (v.dadosPagamento ?? "").Replace(";", ",");

            string linha = $"{v.codigo};{v.cancelada};{v.paga};{totalStr};{trocoStr};{v.parcelas};{pagLimpo};{itensStr}";
            linhas.Add(linha);
        }

        File.WriteAllLines(caminhoArquivo, linhas);
    }

    public static List<Venda> CarregarVendas(string caminhoArquivo, CadastroRefrescos cadastro, ref int proximoCodigoVenda)
    {
        List<Venda> vendasCarregadas = new List<Venda>();

        if (!File.Exists(caminhoArquivo))
        {
            return vendasCarregadas;
        }

        string[] linhas = File.ReadAllLines(caminhoArquivo);
        int maiorCodigo = 0;

        foreach (string linha in linhas)
        {
            if (string.IsNullOrWhiteSpace(linha))
            {
                continue;
            }

            string[] partes = linha.Split(';');
            if (partes.Length < 7)
            {
                continue;
            }

            Venda v = new Venda
            {
                codigo = int.Parse(partes[0], CultureInfo.InvariantCulture),
                cancelada = bool.Parse(partes[1]),
                totalVenda = double.Parse(partes[3], CultureInfo.InvariantCulture),
                troco = double.Parse(partes[4], CultureInfo.InvariantCulture),
                parcelas = int.Parse(partes[5], CultureInfo.InvariantCulture),
                dadosPagamento = partes[6]
            };

            bool estaPaga = bool.Parse(partes[2]);
            v.DefinirPaga(estaPaga);

            if (partes.Length >= 8 && !string.IsNullOrWhiteSpace(partes[7]))
            {
                string[] itensBrutos = partes[7].Split('|');
                foreach (string itemStr in itensBrutos)
                {
                    string[] camposItem = itemStr.Split(':');
                    if (camposItem.Length < 4)
                    {
                        continue;
                    }

                    int codProd = int.Parse(camposItem[0], CultureInfo.InvariantCulture);
                    string nomeProd = camposItem[1];
                    int qtd = int.Parse(camposItem[2], CultureInfo.InvariantCulture);
                    double totalItem = double.Parse(camposItem[3], CultureInfo.InvariantCulture);

                    produto prodEncontrado = cadastro.BuscarPorCodigo(codProd);
                    if (prodEncontrado == null)
                    {
                        prodEncontrado = new produto
                        {
                            codigo = codProd,
                            nome = nomeProd,
                            preco = qtd > 0 ? totalItem / qtd : 0,
                            estoque = 0
                        };
                    }

                    ItemVenda item = new ItemVenda
                    {
                        Produto = prodEncontrado,
                        CodigoProduto = codProd,
                        NomeProduto = nomeProd,
                        QuantidadeVendida = qtd,
                        TotalItem = totalItem
                    };

                    v.itens.Add(item);
                }
            }

            vendasCarregadas.Add(v);
            if (v.codigo > maiorCodigo)
            {
                maiorCodigo = v.codigo;
            }
        }

        if (maiorCodigo >= proximoCodigoVenda)
        {
            proximoCodigoVenda = maiorCodigo + 1;
        }

        return vendasCarregadas;
    }
}