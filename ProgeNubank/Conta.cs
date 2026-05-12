class Conta
{
    public string Numero { get; set; }
    public decimal Saldo { get; set; }
    public decimal Limite { get; set; }

    public Conta(string numero, decimal saldo, decimal limite)
    {
        Numero = numero;
        Saldo = saldo;
        Limite = limite;
    }

    public bool VerificarSaldo(decimal valor)
    {
        // aqui ele ve se tem dinhero ou limite pra pagar
        decimal totalDisponivel = Saldo + Limite;

        if (totalDisponivel >= valor)
        {
            return true;
        }
        else
        {
            return false;
        }
    }
    public void DebitarValor(decimal valor)
    {
        // aqui tira o valor da conta
        if (Saldo >= valor)
        {
            Saldo = Saldo - valor;
        }
        else
        {
            // se o saldo não der usa o limite
            decimal valorRestante = valor - Saldo;

            Saldo = 0;
            Limite = Limite - valorRestante;
        }
    }
}