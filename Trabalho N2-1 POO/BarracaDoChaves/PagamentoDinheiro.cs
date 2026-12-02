using System;

public class PagamentoDinheiro : IPagamento
{
    public double ValorRecebido { get; set; }
    public bool Confirmado { get; set; }

    public bool RealizarPagamento(Venda venda)
    {
        if (Confirmado == false || ValorRecebido < venda.totalVenda)
        {
            return false;
        }

        venda.troco = ValorRecebido - venda.totalVenda;
        venda.parcelas = 0;
        venda.dadosPagamento = "Dinheiro";
        Console.WriteLine($"Valor da venda: R$ {venda.totalVenda:F2}");
        Console.WriteLine($"Troco: R$ {venda.troco:F2}");
        return true;
    }
}
