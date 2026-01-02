namespace AlgamoneyApi.Application.Interfaces;

public interface IStorageService
{
    Task<string> SalvarTemporariamenteAsync(Stream arquivo, string nomeOriginal, string contentType);
    Task SalvarAsync(string nomeArquivo);
    Task RemoverAsync(string nomeArquivo);
    Task<string> SubstituirAsync(string nomeAntigo, string nomeNovo);
    string ConfigurarUrl(string nomeArquivo);
}
