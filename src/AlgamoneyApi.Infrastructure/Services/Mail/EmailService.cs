using System.Text;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MimeKit;
using AlgamoneyApi.Application.Interfaces;
using AlgamoneyApi.Domain.Entities;

namespace AlgamoneyApi.Infrastructure.Services.Mail;

public class EmailService : IEmailService
{
    private readonly MailSettings _settings;
    private readonly ILogger<EmailService> _logger;

    public EmailService(IOptions<MailSettings> settings, ILogger<EmailService> logger)
    {
        _settings = settings.Value;
        _logger = logger;
    }

    public async Task EnviarEmailAsync(string remetente, IEnumerable<string> destinatarios, string assunto, string mensagem)
    {
        var email = new MimeMessage();
        email.From.Add(new MailboxAddress(_settings.FromName, _settings.FromEmail));

        foreach (var destinatario in destinatarios)
        {
            email.To.Add(MailboxAddress.Parse(destinatario));
        }

        email.Subject = assunto;
        email.Body = new TextPart(MimeKit.Text.TextFormat.Html) { Text = mensagem };

        using var smtp = new SmtpClient();
        await smtp.ConnectAsync(_settings.Host, _settings.Port, SecureSocketOptions.StartTls);
        await smtp.AuthenticateAsync(_settings.Username, _settings.Password);
        await smtp.SendAsync(email);
        await smtp.DisconnectAsync(true);

        _logger.LogInformation("Email enviado para {Destinatarios}", string.Join(", ", destinatarios));
    }

    public async Task AvisarSobreLancamentosVencidosAsync(IEnumerable<Lancamento> lancamentos, IEnumerable<Usuario> usuarios)
    {
        var destinatarios = usuarios.Select(u => u.Email).ToList();
        if (!destinatarios.Any() || !lancamentos.Any()) return;

        var sb = new StringBuilder();
        sb.AppendLine("<html><body>");
        sb.AppendLine("<h2>Lançamentos Vencidos</h2>");
        sb.AppendLine("<table border='1' style='border-collapse: collapse;'>");
        sb.AppendLine("<tr><th>Descrição</th><th>Pessoa</th><th>Valor</th><th>Vencimento</th></tr>");

        foreach (var lancamento in lancamentos)
        {
            sb.AppendLine($"<tr><td>{lancamento.Descricao}</td><td>{lancamento.Pessoa?.Nome}</td><td>{lancamento.Valor:C}</td><td>{lancamento.DataVencimento:dd/MM/yyyy}</td></tr>");
        }

        sb.AppendLine("</table>");
        sb.AppendLine("</body></html>");

        await EnviarEmailAsync(_settings.FromEmail, destinatarios, "Lançamentos Vencidos", sb.ToString());
    }
}
