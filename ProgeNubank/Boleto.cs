class Boleto
{
    public string CodigoBarras { get; set; }
        public decimal Valor { get; set; }
    public string Vencimento { get; set; }

    public string Beneficiario { get; set; }

    public Boleto(string codigoBarras, decimal valor, string vencimento, string beneficiario)
    {
        CodigoBarras = codigoBarras;

        Valor = valor;
        Vencimento = vencimento;
        Beneficiario = beneficiario;
    }

    public bool ValidarBoleto()
    {
        // aqui ver se o boleto ta certo
        if (CodigoBarras.Length >= 10 && Valor > 0)
        {
            return true;
        }
        else
        {
            return false;
        }
    }
}