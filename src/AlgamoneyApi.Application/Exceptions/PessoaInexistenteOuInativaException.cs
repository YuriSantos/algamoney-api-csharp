namespace AlgamoneyApi.Application.Exceptions;

public class PessoaInexistenteOuInativaException : Exception
{
    public PessoaInexistenteOuInativaException()
        : base("Pessoa inexistente ou inativa")
    {
    }

    public PessoaInexistenteOuInativaException(string message)
        : base(message)
    {
    }
}
