using System;

class Comprovante
{
    public DateTime DataEmissao { get; set; }
    public Pagamento Pagamento { get; set; }

    public Comprovante(Pagamento pagamento)
    {
        DataEmissao = DateTime.Now;
        Pagamento = pagamento;
    }

    public void GerarComprovante()
    {
        Console.WriteLine("\n========== COMPROVANTE ==========");
        Console.WriteLine($"Cliente: {Pagamento.Cliente.Nome}");
        Console.WriteLine($"Beneficiário: {Pagamento.Boleto.Beneficiario}");
        Console.WriteLine($"Valor pago: R$ {Pagamento.Boleto.Valor:F2}");
        Console.WriteLine($"Data do pagamento: {DataEmissao:dd/MM/yyyy HH:mm:ss}");
        Console.WriteLine($"Status: {Pagamento.Status}");
        Console.WriteLine("==================================-=");
    }
}