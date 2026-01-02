namespace AlgamoneyApi.Application.Exceptions;

public class RecursoNaoEncontradoException : Exception
{
    public RecursoNaoEncontradoException()
        : base("Recurso não encontrado")
    {
    }

    public RecursoNaoEncontradoException(string message)
        : base(message)
    {
    }
}
