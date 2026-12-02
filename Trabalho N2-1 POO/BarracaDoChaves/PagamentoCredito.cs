using System;

public class PagamentoCredito : IPagamento
{
    public int QuantidadeParcelas { get; set; }
    public bool Confirmado { get; set; }

    public bool RealizarPagamento(Venda venda)
    {
        if (Confirmado == false || QuantidadeParcelas < 1 || QuantidadeParcelas > 12)
        {
            return false;
        }

        venda.parcelas = QuantidadeParcelas;
        venda.troco = 0;
        venda.dadosPagamento = "Cartao de credito - " + QuantidadeParcelas + " parcela(s)";
        Console.WriteLine($"Valor da venda: R$ {venda.totalVenda:F2}");
        Console.WriteLine($"Valor por parcela: R$ {venda.totalVenda / QuantidadeParcelas:F2}");
        return true;
    }
}
