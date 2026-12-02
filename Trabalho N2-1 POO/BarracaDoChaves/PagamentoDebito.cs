using System;

public class PagamentoDebito : IPagamento
{
    public bool Aprovado { get; set; }

    public bool RealizarPagamento(Venda venda)
    {
        if (Aprovado == false)
        {
            return false;
        }

        venda.troco = 0;
        venda.parcelas = 0;
        venda.dadosPagamento = "Cartao de debito";
        Console.WriteLine($"Valor da venda: R$ {venda.totalVenda:F2}");
        Console.WriteLine("Pagamento no debito aprovado!");
        return true;
    }
}
