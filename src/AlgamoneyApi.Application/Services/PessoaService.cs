using AlgamoneyApi.Application.DTOs;
using AlgamoneyApi.Application.Exceptions;
using AlgamoneyApi.Application.Interfaces;
using AlgamoneyApi.Domain.Entities;
using AlgamoneyApi.Domain.Interfaces;

namespace AlgamoneyApi.Application.Services;

public class PessoaService : IPessoaService
{
    private readonly IUnitOfWork _unitOfWork;

    public PessoaService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Pessoa?> GetByIdAsync(long id)
    {
        return await _unitOfWork.Pessoas.GetByIdAsync(id);
    }

    public async Task<PagedResultDto<Pessoa>> FindByNomeAsync(string? nome, int page, int size)
    {
        var (items, totalCount) = await _unitOfWork.Pessoas.FindByNomeAsync(nome, page, size);
        return PagedResultDto<Pessoa>.Create(items, totalCount, page, size);
    }

    public async Task<Pessoa> SalvarAsync(Pessoa pessoa)
    {
        foreach (var contato in pessoa.Contatos)
        {
            contato.Pessoa = pessoa;
        }

        await _unitOfWork.Pessoas.AddAsync(pessoa);
        await _unitOfWork.SaveChangesAsync();
        return pessoa;
    }

    public async Task<Pessoa> AtualizarAsync(long codigo, Pessoa pessoa)
    {
        var pessoaSalva = await _unitOfWork.Pessoas.GetByIdAsync(codigo)
            ?? throw new RecursoNaoEncontradoException();

        pessoaSalva.Nome = pessoa.Nome;
        pessoaSalva.Ativo = pessoa.Ativo;
        pessoaSalva.Endereco = pessoa.Endereco;

        // Atualizar contatos
        pessoaSalva.Contatos.Clear();
        foreach (var contato in pessoa.Contatos)
        {
            contato.Pessoa = pessoaSalva;
            pessoaSalva.Contatos.Add(contato);
        }

        await _unitOfWork.Pessoas.UpdateAsync(pessoaSalva);
        await _unitOfWork.SaveChangesAsync();
        return pessoaSalva;
    }

    public async Task DeletarAsync(long codigo)
    {
        var pessoa = await _unitOfWork.Pessoas.GetByIdAsync(codigo)
            ?? throw new RecursoNaoEncontradoException();

        await _unitOfWork.Pessoas.DeleteAsync(pessoa);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task AtualizarPropriedadeAtivoAsync(long codigo, bool ativo)
    {
        var pessoa = await _unitOfWork.Pessoas.GetByIdAsync(codigo)
            ?? throw new RecursoNaoEncontradoException();

        pessoa.Ativo = ativo;
        await _unitOfWork.Pessoas.UpdateAsync(pessoa);
        await _unitOfWork.SaveChangesAsync();
    }
}
