class Cliente
{
    public string Nome { get; set; }
    public string Cpf { get; set; }
    public string Email { get; set; }

    private string Senha { get; set; }

    public Cliente(string nome, string cpf, string email, string senha)
    {
        Nome = nome;
        Cpf = cpf;
        Email = email;

        // guarda a senha do usuario
        Senha = senha;
    }

    public bool Autenticar(string senhaDigitada)
    {
        // aqui compara a senha digitada com a senha salva
        if (Senha == senhaDigitada)
        {
            return true;
        }
        else
        {
            return false;
        }
    }
}