using System;
using System.Collections.Generic;
using System.IO;

string arquivoProdutos = "produtos.txt";
string arquivoVendas = "vendas.txt";

CadastroRefrescos cadastro = new CadastroRefrescos();
List<produto> produtos = cadastro.produtos;
List<Venda> vendas = new List<Venda>();
int proximoCodigoVenda = 1;

PersistenciaDados.CarregarProdutos(arquivoProdutos, cadastro);
vendas = PersistenciaDados.CarregarVendas(arquivoVendas, cadastro, ref proximoCodigoVenda);

if (produtos.Count == 0 && !File.Exists(arquivoProdutos))
{
    cadastro.AdicionarProduto("Refresco de limao", "Parece tamarindo, mas tem gosto de groselha.", 5.00, 12);
    cadastro.AdicionarProduto("Refresco de tamarindo", "Parece groselha, mas tem gosto de limao.", 6.00, 10);
    cadastro.AdicionarProduto("Refresco de groselha", "Parece limao, mas tem gosto de tamarindo.", 7.00, 8);
    PersistenciaDados.SalvarProdutos(arquivoProdutos, produtos);
}

Console.WriteLine("Bem vindo a Barraca de Refrescos do Chaves!");

string menu = "";
while (menu != "4")
{
    Console.WriteLine("\n=== BARRACA DE REFRESCOS DO CHAVES ===");
    Console.WriteLine("1-Cadastrar produtos");
    Console.WriteLine("2-Listar produtos");
    Console.WriteLine("3-Vendas");
    Console.WriteLine("4-Sair");
    menu = Console.ReadLine();

    if (menu == "1")
    {
        MenuCadastro();
    }
    else if (menu == "2")
    {
        ListarProdutos();
    }
    else if (menu == "3")
    {
        MenuVendas();
    }
    else if (menu == "4")
    {
        Console.WriteLine("Ate a proxima!");
    }
    else
    {
        Console.WriteLine("Opcao invalida! Escolha uma opcao do menu.");
    }
}

void MenuCadastro()
{
    string submenu = "";
    while (submenu != "4")
    {
        Console.WriteLine("\n=== CADASTRO DE REFRESCOS ===");
        Console.WriteLine("1-Adicionar refresco");
        Console.WriteLine("2-Alterar refresco");
        Console.WriteLine("3-Remover refresco");
        Console.WriteLine("4-Voltar");
        submenu = Console.ReadLine();

        if (submenu == "1")
        {
            Console.WriteLine("Nome do refresco:");
            string nome = Console.ReadLine();
            Console.WriteLine("Descricao do refresco:");
            string descricao = Console.ReadLine();
            double preco = LerPreco();
            int estoque = LerEstoque();

            produto novo = cadastro.AdicionarProduto(nome, descricao, preco, estoque);
            if (novo != null)
            {
                Console.WriteLine("Refresco cadastrado! Codigo: " + novo.codigo);
            }
            else
            {
                Console.WriteLine("Nao foi possivel cadastrar. Confira os dados.");
            }
        }
        else if (submenu == "2")
        {
            AlterarRefresco();
        }
        else if (submenu == "3")
        {
            ListarProdutos();
            int codigo = LerInteiro("Codigo do refresco que deseja remover:");
            Console.WriteLine("Confirmar remocao? (S/N)");
            string confirmar = Console.ReadLine();

            if (confirmar == "S" || confirmar == "s")
            {
                if (cadastro.RemoverProduto(codigo))
                {
                    Console.WriteLine("Refresco removido!");
                }
                else
                {
                    Console.WriteLine("Produto nao encontrado.");
                }
            }
        }
        else if (submenu != "4")
        {
            Console.WriteLine("Opcao invalida!");
        }
    }
}

void AlterarRefresco()
{
    ListarProdutos();
    int codigo = LerInteiro("Digite o codigo do refresco:");
    produto escolhido = cadastro.BuscarPorCodigo(codigo);

    if (escolhido == null)
    {
        Console.WriteLine("Refresco nao encontrado!");
        return;
    }

    string opcao = "";
    while (opcao != "5")
    {
        Console.WriteLine("\nAlterando: " + escolhido.nome);
        Console.WriteLine("1-Alterar nome");
        Console.WriteLine("2-Alterar descricao");
        Console.WriteLine("3-Alterar preco");
        Console.WriteLine("4-Alterar estoque");
        Console.WriteLine("5-Voltar");
        opcao = Console.ReadLine();

        string nome = escolhido.nome;
        string descricao = escolhido.descricao;
        double preco = escolhido.preco;
        int estoque = escolhido.estoque;

        if (opcao == "1")
        {
            Console.WriteLine("Novo nome:");
            nome = Console.ReadLine();
        }
        else if (opcao == "2")
        {
            Console.WriteLine("Nova descricao:");
            descricao = Console.ReadLine();
        }
        else if (opcao == "3")
        {
            preco = LerPreco();
        }
        else if (opcao == "4")
        {
            estoque = LerEstoque();
        }
        else if (opcao != "5")
        {
            Console.WriteLine("Opcao invalida!");
        }

        if (opcao == "1" || opcao == "2" || opcao == "3" || opcao == "4")
        {
            if (cadastro.AlterarProduto(codigo, nome, descricao, preco, estoque))
            {
                Console.WriteLine("Refresco alterado!");
            }
            else
            {
                Console.WriteLine("Nao foi possivel alterar. Confira os dados.");
            }
        }
    }
}

void ListarProdutos()
{
    Console.WriteLine("\n=== REFRESCOS DO CHAVES ===");

    if (produtos.Count == 0)
    {
        Console.WriteLine("Nenhum refresco cadastrado.");
    }
    else
    {
        foreach (produto p in produtos)
        {
            Console.WriteLine($"Codigo: {p.codigo} | {p.nome} | R$ {p.preco:F2} | Estoque: {p.estoque}");
            Console.WriteLine(p.descricao);
        }
    }
}

void MenuVendas()
{
    string opcao = "";
    while (opcao != "5")
    {
        Console.WriteLine("\n=== VENDAS DA BARRACA ===");
        Console.WriteLine("1-Nova venda");
        Console.WriteLine("2-Listar vendas");
        Console.WriteLine("3-Continuar venda aberta");
        Console.WriteLine("4-Cancelar venda");
        Console.WriteLine("5-Voltar");
        opcao = Console.ReadLine();

        if (opcao == "1")
        {
            Venda venda = new Venda();
            venda.codigo = proximoCodigoVenda;
            proximoCodigoVenda++;
            vendas.Add(venda);
            AtenderVenda(venda);
        }
        else if (opcao == "2")
        {
            if (vendas.Count == 0)
            {
                Console.WriteLine("Nenhuma venda cadastrada.");
            }
            else
            {
                foreach (Venda venda in vendas)
                {
                    venda.ListarVenda();
                }
            }
        }
        else if (opcao == "3")
        {
            int codigo = LerInteiro("Codigo da venda:");
            Venda venda = vendas.Find(v => v.codigo == codigo);

            if (venda == null)
            {
                Console.WriteLine("Venda nao encontrada.");
            }
            else if (venda.paga || venda.cancelada)
            {
                Console.WriteLine("Essa venda nao esta aberta.");
            }
            else
            {
                AtenderVenda(venda);
            }
        }
        else if (opcao == "4")
        {
            int codigo = LerInteiro("Codigo da venda que deseja cancelar:");
            Venda venda = vendas.Find(v => v.codigo == codigo);

            if (venda == null)
            {
                Console.WriteLine("Venda nao encontrada.");
            }
            else
            {
                Console.WriteLine("Confirmar cancelamento? (S/N)");
                string confirmar = Console.ReadLine();
                if (confirmar == "S" || confirmar == "s")
                {
                    if (venda.CancelarVenda())
                    {
                        Console.WriteLine("Venda cancelada!");
                    }
                    else
                    {
                        Console.WriteLine("Essa venda ja foi cancelada.");
                    }
                }
            }
        }
        else if (opcao != "5")
        {
            Console.WriteLine("Opcao invalida!");
        }
    }
}

void AtenderVenda(Venda venda)
{
    string opcao = "";
    while (opcao != "4" && venda.paga == false && venda.cancelada == false)
    {
        Console.WriteLine("\n=== VENDA " + venda.codigo + " ===");
        Console.WriteLine("1-Adicionar ou alterar refresco");
        Console.WriteLine("2-Ver itens da venda");
        Console.WriteLine("3-Pagar");
        Console.WriteLine("4-Voltar");
        opcao = Console.ReadLine();

        if (opcao == "1")
        {
            EscolherRefresco(venda);
        }
        else if (opcao == "2")
        {
            venda.ListarVenda();
        }
        else if (opcao == "3")
        {
            PagarVenda(venda);
        }
        else if (opcao != "4")
        {
            Console.WriteLine("Opcao invalida!");
        }
    }
}

void EscolherRefresco(Venda venda)
{
    while (true)
    {
        ListarProdutos();
        Console.WriteLine("Digite o codigo ou o nome do refresco (0 para voltar):");
        string escolha = Console.ReadLine();

        if (escolha == "0")
        {
            return;
        }

        produto refresco = null;
        int codigo;
        if (int.TryParse(escolha, out codigo))
        {
            refresco = cadastro.BuscarPorCodigo(codigo);
        }
        else
        {
            refresco = cadastro.BuscarPorNome(escolha);
        }

        if (refresco == null)
        {
            Console.WriteLine("Refresco nao encontrado!");
        }
        else
        {
            ItemVenda existente = venda.itens.Find(i => i.CodigoProduto == refresco.codigo);
            bool somar = false;

            if (existente != null)
            {
                string modo = "";
                while (modo != "1" && modo != "2" && modo != "3")
                {
                    Console.WriteLine("Esse refresco ja esta na venda com " + existente.QuantidadeVendida + " unidade(s).");
                    Console.WriteLine("1-Somar mais unidades");
                    Console.WriteLine("2-Substituir a quantidade");
                    Console.WriteLine("3-Escolher outro refresco");
                    modo = Console.ReadLine();
                    if (modo != "1" && modo != "2" && modo != "3")
                    {
                        Console.WriteLine("Opcao invalida!");
                    }
                }

                if (modo == "3")
                {
                    continue;
                }
                somar = modo == "1";
            }

            bool trocar = false;
            while (trocar == false)
            {
                Console.WriteLine("Quantidade desejada (Enter para 1; 0 para remover item):");
                string texto = Console.ReadLine();
                int quantidade = 1;

                if (texto != "" && int.TryParse(texto, out quantidade) == false)
                {
                    Console.WriteLine("Digite uma quantidade inteira!");
                    continue;
                }

                if (quantidade < 0)
                {
                    Console.WriteLine("A quantidade nao pode ser negativa!");
                    continue;
                }

                if (quantidade == 0 && existente == null)
                {
                    Console.WriteLine("Esse refresco ainda nao esta na venda.");
                    return;
                }

                int quantidadeFinal = quantidade;
                if (somar && existente != null && quantidade > 0)
                {
                    quantidadeFinal += existente.QuantidadeVendida;
                }

                if (quantidadeFinal > refresco.estoque)
                {
                    Console.WriteLine("Estoque insuficiente! Disponivel: " + refresco.estoque);
                    string opcao = "";
                    while (opcao != "1" && opcao != "2")
                    {
                        Console.WriteLine("1-Corrigir quantidade");
                        Console.WriteLine("2-Escolher outro refresco");
                        opcao = Console.ReadLine();
                        if (opcao != "1" && opcao != "2")
                        {
                            Console.WriteLine("Opcao invalida!");
                        }
                    }
                    if (opcao == "2")
                    {
                        trocar = true;
                    }
                }
                else
                {
                    ItemVenda item = new ItemVenda();
                    item.Produto = refresco;
                    item.CodigoProduto = refresco.codigo;
                    item.NomeProduto = refresco.nome;
                    item.QuantidadeVendida = quantidade;

                    if (venda.AdicionarItem(item, somar))
                    {
                        Console.WriteLine(quantidade == 0 ? "Item removido!" : "Item adicionado ou atualizado!");
                    }
                    else
                    {
                        Console.WriteLine("Nao foi possivel alterar o item.");
                    }
                    return;
                }
            }
        }
    }
}

void PagarVenda(Venda venda)
{
    if (venda.itens.Count == 0)
    {
        Console.WriteLine("Adicione um refresco antes de pagar.");
        return;
    }

    string opcao = "";
    while (opcao != "4" && venda.paga == false)
    {
        Console.WriteLine($"\nTotal da venda: R$ {venda.totalVenda:F2}");
        Console.WriteLine("1-Dinheiro");
        Console.WriteLine("2-Cartao de credito");
        Console.WriteLine("3-Cartao de debito");
        Console.WriteLine("4-Voltar a venda");
        opcao = Console.ReadLine();

        if (opcao == "1")
        {
            PagamentoDinheiro pagamento = new PagamentoDinheiro();
            pagamento.ValorRecebido = LerNumeroDecimal("Valor recebido:");
            if (pagamento.ValorRecebido < venda.totalVenda)
            {
                Console.WriteLine("O valor recebido nao e suficiente.");
            }
            else
            {
                Console.WriteLine($"Troco: R$ {pagamento.ValorRecebido - venda.totalVenda:F2}");
                pagamento.Confirmado = ConfirmarPagamento();
                venda.Pagar(pagamento);
            }
        }
        else if (opcao == "2")
        {
            PagamentoCredito pagamento = new PagamentoCredito();
            pagamento.QuantidadeParcelas = LerInteiro("Quantidade de parcelas (1 a 12):");
            if (pagamento.QuantidadeParcelas < 1 || pagamento.QuantidadeParcelas > 12)
            {
                Console.WriteLine("Escolha de 1 a 12 parcelas!");
            }
            else
            {
                Console.WriteLine($"Valor de cada parcela: R$ {venda.totalVenda / pagamento.QuantidadeParcelas:F2}");
                pagamento.Confirmado = ConfirmarPagamento();
                venda.Pagar(pagamento);
            }
        }
        else if (opcao == "3")
        {
            PagamentoDebito pagamento = new PagamentoDebito();
            Console.WriteLine("Operacao aprovada? (S/N)");
            string resposta = Console.ReadLine();
            pagamento.Aprovado = resposta == "S" || resposta == "s";
            venda.Pagar(pagamento);
        }
        else if (opcao != "4")
        {
            Console.WriteLine("Opcao invalida!");
        }

        if (venda.paga == false && opcao != "4")
        {
            Console.WriteLine("Venda ainda aberta. Escolha outra forma de pagamento ou tente novamente.");
        }
    }
}

int LerInteiro(string mensagem)
{
    int numero;
    Console.WriteLine(mensagem);
    while (int.TryParse(Console.ReadLine(), out numero) == false)
    {
        Console.WriteLine("Digite um numero inteiro:");
    }
    return numero;
}

double LerNumeroDecimal(string mensagem)
{
    double numero;
    Console.WriteLine(mensagem);
    while (double.TryParse(Console.ReadLine(), out numero) == false)
    {
        Console.WriteLine("Digite um valor numerico:");
    }
    return numero;
}

double LerPreco()
{
    double preco = LerNumeroDecimal("Preco do refresco:");
    while (preco <= 0)
    {
        Console.WriteLine("O preco deve ser maior que zero.");
        preco = LerNumeroDecimal("Preco do refresco:");
    }
    return preco;
}

int LerEstoque()
{
    int estoque = LerInteiro("Quantidade em estoque:");
    while (estoque < 0)
    {
        Console.WriteLine("O estoque nao pode ser negativo.");
        estoque = LerInteiro("Quantidade em estoque:");
    }
    return estoque;
}

bool ConfirmarPagamento()
{
    Console.WriteLine("Confirmar pagamento? (S/N)");
    string confirmar = Console.ReadLine();
    return confirmar == "S" || confirmar == "s";
}
