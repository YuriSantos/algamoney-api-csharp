using AlgamoneyApi.Domain.Entities;

namespace AlgamoneyApi.Application.Interfaces;

public interface IEmailService
{
    Task EnviarEmailAsync(string remetente, IEnumerable<string> destinatarios, string assunto, string mensagem);
    Task AvisarSobreLancamentosVencidosAsync(IEnumerable<Lancamento> lancamentos, IEnumerable<Usuario> usuarios);
}
