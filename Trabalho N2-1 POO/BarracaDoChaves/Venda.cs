using System;
using System.Collections.Generic;

public class Venda
{
    public int codigo { get; set; }
    public bool cancelada { get; set; }
    public double totalVenda { get; set; }
    public List<ItemVenda> itens { get; set; } = new List<ItemVenda>();
    public bool paga { get; private set; }
    public string dadosPagamento { get; set; } = "";
    public double troco { get; set; }
    public int parcelas { get; set; }

    public bool AdicionarItem(ItemVenda item)
    {
        return AdicionarItem(item, false);
    }

    public bool AdicionarItem(ItemVenda item, bool somar)
    {
        if (cancelada || paga || item == null || item.Produto == null)
        {
            return false;
        }

        if (item.QuantidadeVendida < 0)
        {
            return false;
        }

        item.CodigoProduto = item.Produto.codigo;
        item.NomeProduto = item.Produto.nome;
        ItemVenda encontrado = itens.Find(i => i.CodigoProduto == item.CodigoProduto);

        if (item.QuantidadeVendida == 0)
        {
            if (encontrado == null)
            {
                return false;
            }

            itens.Remove(encontrado);
            AtualizarTotal();
            return true;
        }

        int quantidadeFinal = item.QuantidadeVendida;
        if (encontrado != null && somar)
        {
            quantidadeFinal += encontrado.QuantidadeVendida;
        }

        if (quantidadeFinal > item.Produto.estoque)
        {
            return false;
        }

        if (encontrado != null)
        {
            encontrado.QuantidadeVendida = quantidadeFinal;
            encontrado.TotalItem = encontrado.Produto.preco * quantidadeFinal;
        }
        else
        {
            item.QuantidadeVendida = quantidadeFinal;
            item.TotalItem = item.Produto.preco * quantidadeFinal;
            itens.Add(item);
        }

        AtualizarTotal();
        return true;
    }

    public void AtualizarTotal()
    {
        totalVenda = 0;
        foreach (ItemVenda item in itens)
        {
            totalVenda += item.TotalItem;
        }
    }

    public bool Pagar(IPagamento formaPagamento)
    {
        if (cancelada || paga || formaPagamento == null || itens.Count == 0)
        {
            return false;
        }

        foreach (ItemVenda item in itens)
        {
            if (item.QuantidadeVendida > item.Produto.estoque)
            {
                Console.WriteLine("Estoque insuficiente para pagar a venda!");
                return false;
            }
        }

        if (formaPagamento.RealizarPagamento(this) == false)
        {
            Console.WriteLine("Pagamento nao confirmado!");
            return false;
        }

        foreach (ItemVenda item in itens)
        {
            item.Produto.estoque -= item.QuantidadeVendida;
        }

        paga = true;
        Console.WriteLine("Venda paga com sucesso!");
        return true;
    }

    public bool CancelarVenda()
    {
        if (cancelada)
        {
            return false;
        }

        if (paga)
        {
            foreach (ItemVenda item in itens)
            {
                item.Produto.estoque += item.QuantidadeVendida;
            }
        }

        cancelada = true;
        return true;
    }

    public void ListarVenda()
    {
        Console.WriteLine($"Venda: {codigo} | Cancelada: {cancelada} | Paga: {paga}");
        foreach (ItemVenda item in itens)
        {
            Console.WriteLine($"{item.NomeProduto} - {item.QuantidadeVendida} unidade(s) - R$ {item.TotalItem:F2}");
        }
        Console.WriteLine($"Total: R$ {totalVenda:F2}");
        Console.WriteLine($"Pagamento: {dadosPagamento}");
    }
    public void DefinirPaga(bool valor)
    {
        paga = valor;
    }
}
