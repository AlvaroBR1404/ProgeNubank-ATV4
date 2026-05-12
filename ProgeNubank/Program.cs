using System;

class Program
{
    static void Main()
    {
        Console.WriteLine(" Sistema Nu - Pagamento de Boleto ");

        // criando o cliente aqui mesmo
        Cliente cliente = new Cliente(
            "Álvaro Messias",
            "000.000.000-00",
            "alvaro@email.com",
            "1234"
        );

        // conta do usuario
        Conta conta = new Conta(
            "0001",
            500.00m,
            300.00m
        );

        Console.WriteLine("\nCliente logado com suscesso.");
        Console.WriteLine($"Nome do usuario: {cliente.Nome}");
        Console.WriteLine($"Saldo desponivel: R$ {conta.Saldo:F2}");
            Console.WriteLine($"Limite desponivel: R$ {conta.Limite:F2}");

        Console.WriteLine("\nAgora digite os dados do boleto para paga:");

        Console.Write("Codigo de barras: ");
        string codigoBoleto = Console.ReadLine();

        Console.Write("Valor do boleto R$: ");
        decimal valorBoleto = decimal.Parse(Console.ReadLine());

        Console.Write("Data de vencimento do boleto: ");
        string dataVencimento = Console.ReadLine();

        Console.Write("Nome do beneficiario: ");
        string nomeBeneficiario = Console.ReadLine();

        // criando o boleto com as informação digitada
        Boleto boleto = new Boleto(
            codigoBoleto,
            valorBoleto,
            dataVencimento,
            nomeBeneficiario
        );

        // aqui vai iniciar o pagamento do boleto
        Pagamento pagar = new Pagamento(cliente, conta, boleto);

        Console.WriteLine("\nIniciando o proceso de pagamento...");
        pagar.ProcessarPagamento();

        Console.WriteLine("\nFim do sistema.");
        Console.WriteLine("Aperte qualquer tecla para fecha...");
        Console.ReadKey();
    }
}