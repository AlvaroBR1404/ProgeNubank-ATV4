using System;

class Pagamento
{
    public Cliente Cliente { get; set; }
    public Conta Conta { get; set; }
    public Boleto Boleto { get; set; }
    public string Status { get; set; }

    public Pagamento(Cliente cliente, Conta conta, Boleto boleto)
    {
        Cliente = cliente;
        Conta = conta;
        Boleto = boleto;
        Status = "Aguardando";
    }

    public void ProcessarPagamento()
    {
        Console.WriteLine("\nValidando o boleto aguarde...");

        // aqui ele ver se o boleto esta certo
        if (!Boleto.ValidarBoleto())
        {
            Status = "Boleto invalido";
            Console.WriteLine("Erro: boleto invalido, tente novamente.");
            return;
        }

        Console.WriteLine("Boleto validado com suscesso.");
        Console.WriteLine($"Beneficiario: {Boleto.Beneficiario}");
        Console.WriteLine($"Valor que vai ser pago: R$ {Boleto.Valor:F2}");
        Console.WriteLine($"Vencimento dele: {Boleto.Vencimento}");

        Console.Write("\nDeseja confirma o pagamento? (s/n): ");
        string resposta = Console.ReadLine().ToLower();

        if (resposta != "s")
        {
            Status = "Pagamento canselado";
            Console.WriteLine("O pagamento foi canselado pelo usuario.");
            return;
        }

        Console.WriteLine("\nVerificando se tem saldo na conta...");

        //se não tiver saldo el para aqui
        if (!Conta.VerificarSaldo(Boleto.Valor))
        {
            Status = "Saldo insuficiente";
            Console.WriteLine("Erro: saldo insuficiente para pagar o boleto.");
            return;
        }

        Console.Write("\nDigite sua senha para altenticar: ");
        string senhaDigitada = Console.ReadLine();

        if (!Cliente.Autenticar(senhaDigitada))
        {
            Status = "Autenticação invalida";
            Console.WriteLine("Erro: senha errada, não foi possivel continuar.");
            return;
        }

        Console.WriteLine("\nProcessando pagamento com o banco, espere...");

        //aqui debita o valor da conta
        Conta.DebitarValor(Boleto.Valor);

        Status = "Pagamento concluido";

        // gera o comprovante do pagamento
        Comprovante comprovante = new Comprovante(this);
        comprovante.GerarComprovante();

        Console.WriteLine($"\nSaldo que sobrou na conta: R$ {Conta.Saldo:F2}");
        Console.WriteLine($"Limite que sobrou: R$ {Conta.Limite:F2}");
    }
}