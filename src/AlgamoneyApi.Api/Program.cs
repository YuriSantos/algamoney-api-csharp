using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using AlgamoneyApi.Api.Filters;
using AlgamoneyApi.Application.Interfaces;
using AlgamoneyApi.Application.Services;
using AlgamoneyApi.Domain.Interfaces;
using AlgamoneyApi.Infrastructure.Data.Context;
using AlgamoneyApi.Infrastructure.Repositories;
using AlgamoneyApi.Infrastructure.Security;
using AlgamoneyApi.Infrastructure.Services.Mail;
using AlgamoneyApi.Infrastructure.Services.Storage;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers(options =>
{
    options.Filters.Add<ApiExceptionFilter>();
});

// Swagger/OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Database
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<AlgamoneyDbContext>(options =>
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));

// Settings
builder.Services.Configure<JwtSettings>(builder.Configuration.GetSection("JwtSettings"));
builder.Services.Configure<S3Settings>(builder.Configuration.GetSection("S3Settings"));
builder.Services.Configure<MailSettings>(builder.Configuration.GetSection("MailSettings"));

// JWT Authentication
var jwtSettings = builder.Configuration.GetSection("JwtSettings").Get<JwtSettings>()!;
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = jwtSettings.Issuer,
        ValidAudience = jwtSettings.Audience,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings.SecretKey))
    };
});

// Authorization Policies
builder.Services.AddAuthorization(options =>
{
    // Categorias
    options.AddPolicy("PesquisarCategoria", policy =>
        policy.RequireRole("ROLE_PESQUISAR_CATEGORIA"));
    options.AddPolicy("CadastrarCategoria", policy =>
        policy.RequireRole("ROLE_CADASTRAR_CATEGORIA"));

    // Pessoas
    options.AddPolicy("PesquisarPessoa", policy =>
        policy.RequireRole("ROLE_PESQUISAR_PESSOA"));
    options.AddPolicy("CadastrarPessoa", policy =>
        policy.RequireRole("ROLE_CADASTRAR_PESSOA"));
    options.AddPolicy("RemoverPessoa", policy =>
        policy.RequireRole("ROLE_REMOVER_PESSOA"));

    // Lancamentos
    options.AddPolicy("PesquisarLancamento", policy =>
        policy.RequireRole("ROLE_PESQUISAR_LANCAMENTO"));
    options.AddPolicy("CadastrarLancamento", policy =>
        policy.RequireRole("ROLE_CADASTRAR_LANCAMENTO"));
    options.AddPolicy("RemoverLancamento", policy =>
        policy.RequireRole("ROLE_REMOVER_LANCAMENTO"));
});

// Repositories
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

// Services
builder.Services.AddScoped<IPessoaService, PessoaService>();
builder.Services.AddScoped<ILancamentoService, LancamentoService>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IStorageService, S3StorageService>();
builder.Services.AddScoped<IEmailService, EmailService>();

// CORS
var allowedOrigins = builder.Configuration.GetSection("CorsSettings:AllowedOrigins").Get<string[]>() ?? Array.Empty<string>();
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowSpecificOrigins", policy =>
    {
        policy.WithOrigins(allowedOrigins)
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials();
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Algamoney API v1");
    });
}

app.UseHttpsRedirection();
app.UseCors("AllowSpecificOrigins");
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();
