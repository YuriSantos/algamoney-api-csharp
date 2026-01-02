using Amazon;
using Amazon.S3;
using Amazon.S3.Model;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using AlgamoneyApi.Application.Interfaces;

namespace AlgamoneyApi.Infrastructure.Services.Storage;

public class S3StorageService : IStorageService
{
    private readonly IAmazonS3 _s3Client;
    private readonly S3Settings _settings;
    private readonly ILogger<S3StorageService> _logger;

    public S3StorageService(IOptions<S3Settings> settings, ILogger<S3StorageService> logger)
    {
        _settings = settings.Value;
        _logger = logger;

        var config = new AmazonS3Config
        {
            RegionEndpoint = RegionEndpoint.GetBySystemName(_settings.Region)
        };

        _s3Client = new AmazonS3Client(_settings.AccessKeyId, _settings.SecretAccessKey, config);
    }

    public async Task<string> SalvarTemporariamenteAsync(Stream arquivo, string nomeOriginal, string contentType)
    {
        var nomeUnico = GerarNomeUnico(nomeOriginal);

        var request = new PutObjectRequest
        {
            BucketName = _settings.BucketName,
            Key = nomeUnico,
            InputStream = arquivo,
            ContentType = contentType,
            CannedACL = S3CannedACL.PublicRead
        };

        request.TagSet.Add(new Tag { Key = "expirar", Value = "true" });

        await _s3Client.PutObjectAsync(request);
        _logger.LogInformation("Arquivo {Nome} enviado para S3 temporariamente", nomeUnico);

        return nomeUnico;
    }

    public async Task SalvarAsync(string nomeArquivo)
    {
        // Remove a tag de expiração
        var request = new PutObjectTaggingRequest
        {
            BucketName = _settings.BucketName,
            Key = nomeArquivo,
            Tagging = new Tagging { TagSet = new List<Tag>() }
        };

        await _s3Client.PutObjectTaggingAsync(request);
        _logger.LogInformation("Arquivo {Nome} salvo permanentemente", nomeArquivo);
    }

    public async Task RemoverAsync(string nomeArquivo)
    {
        if (string.IsNullOrWhiteSpace(nomeArquivo)) return;

        var request = new DeleteObjectRequest
        {
            BucketName = _settings.BucketName,
            Key = nomeArquivo
        };

        await _s3Client.DeleteObjectAsync(request);
        _logger.LogInformation("Arquivo {Nome} removido do S3", nomeArquivo);
    }

    public async Task<string> SubstituirAsync(string nomeAntigo, string nomeNovo)
    {
        await SalvarAsync(nomeNovo);

        if (!string.IsNullOrWhiteSpace(nomeAntigo))
        {
            await RemoverAsync(nomeAntigo);
        }

        return nomeNovo;
    }

    public string ConfigurarUrl(string nomeArquivo)
    {
        if (string.IsNullOrWhiteSpace(nomeArquivo)) return string.Empty;

        return $"https://{_settings.BucketName}.s3.amazonaws.com/{nomeArquivo}";
    }

    private static string GerarNomeUnico(string nomeOriginal)
    {
        var extensao = Path.GetExtension(nomeOriginal);
        return $"{Guid.NewGuid()}{extensao}";
    }
}
