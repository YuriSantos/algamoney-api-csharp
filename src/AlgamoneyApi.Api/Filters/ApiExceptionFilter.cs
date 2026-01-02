using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using AlgamoneyApi.Application.Exceptions;

namespace AlgamoneyApi.Api.Filters;

public class ApiExceptionFilter : IExceptionFilter
{
    private readonly ILogger<ApiExceptionFilter> _logger;

    public ApiExceptionFilter(ILogger<ApiExceptionFilter> logger)
    {
        _logger = logger;
    }

    public void OnException(ExceptionContext context)
    {
        var exception = context.Exception;
        var statusCode = 500;
        var mensagemUsuario = "Erro interno do servidor";
        var mensagemDesenvolvedor = exception.Message;

        switch (exception)
        {
            case RecursoNaoEncontradoException:
                statusCode = 404;
                mensagemUsuario = exception.Message;
                break;

            case PessoaInexistenteOuInativaException:
                statusCode = 400;
                mensagemUsuario = exception.Message;
                break;

            case ArgumentException or ArgumentNullException:
                statusCode = 400;
                mensagemUsuario = "Requisição inválida";
                break;

            case UnauthorizedAccessException:
                statusCode = 401;
                mensagemUsuario = "Não autorizado";
                break;

            default:
                _logger.LogError(exception, "Erro não tratado");
                break;
        }

        var erro = new
        {
            mensagemUsuario,
            mensagemDesenvolvedor
        };

        context.Result = new ObjectResult(new[] { erro })
        {
            StatusCode = statusCode
        };

        context.ExceptionHandled = true;
    }
}
