using AlgamoneyApi.Application.DTOs;
using AlgamoneyApi.Application.Exceptions;
using AlgamoneyApi.Application.Interfaces;
using AlgamoneyApi.Domain.Entities;
using AlgamoneyApi.Domain.Interfaces;

namespace AlgamoneyApi.Application.Services;

public class LancamentoService : ILancamentoService
{
    private readonly IUnitOfWork _unitOfWork;

    public LancamentoService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Lancamento?> GetByIdAsync(long id)
    {
        return await _unitOfWork.Lancamentos.GetByIdAsync(id);
    }

    public async Task<PagedResultDto<Lancamento>> FiltrarAsync(LancamentoFilterDto filtro, int page, int size)
    {
        var (items, totalCount) = await _unitOfWork.Lancamentos.FiltrarAsync(
            filtro.Descricao,
            filtro.DataVencimentoDe,
            filtro.DataVencimentoAte,
            page,
            size);

        return PagedResultDto<Lancamento>.Create(items, totalCount, page, size);
    }

    public async Task<PagedResultDto<object>> ResumirAsync(LancamentoFilterDto filtro, int page, int size)
    {
        var (items, totalCount) = await _unitOfWork.Lancamentos.ResumirAsync(
            filtro.Descricao,
            filtro.DataVencimentoDe,
            filtro.DataVencimentoAte,
            page,
            size);

        return PagedResultDto<object>.Create(items, totalCount, page, size);
    }

    public async Task<Lancamento> SalvarAsync(Lancamento lancamento)
    {
        await ValidarPessoaAsync(lancamento.PessoaCodigo);

        await _unitOfWork.Lancamentos.AddAsync(lancamento);
        await _unitOfWork.SaveChangesAsync();
        return lancamento;
    }

    public async Task<Lancamento> AtualizarAsync(long codigo, Lancamento lancamento)
    {
        var lancamentoSalvo = await _unitOfWork.Lancamentos.GetByIdAsync(codigo)
            ?? throw new RecursoNaoEncontradoException();

        await ValidarPessoaAsync(lancamento.PessoaCodigo);

        lancamentoSalvo.Descricao = lancamento.Descricao;
        lancamentoSalvo.DataVencimento = lancamento.DataVencimento;
        lancamentoSalvo.DataPagamento = lancamento.DataPagamento;
        lancamentoSalvo.Valor = lancamento.Valor;
        lancamentoSalvo.Observacao = lancamento.Observacao;
        lancamentoSalvo.Tipo = lancamento.Tipo;
        lancamentoSalvo.Anexo = lancamento.Anexo;
        lancamentoSalvo.CategoriaCodigo = lancamento.CategoriaCodigo;
        lancamentoSalvo.PessoaCodigo = lancamento.PessoaCodigo;

        await _unitOfWork.Lancamentos.UpdateAsync(lancamentoSalvo);
        await _unitOfWork.SaveChangesAsync();
        return lancamentoSalvo;
    }

    public async Task DeletarAsync(long codigo)
    {
        var lancamento = await _unitOfWork.Lancamentos.GetByIdAsync(codigo)
            ?? throw new RecursoNaoEncontradoException();

        await _unitOfWork.Lancamentos.DeleteAsync(lancamento);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task<IEnumerable<object>> EstatisticasPorCategoriaAsync(DateTime mesReferencia)
    {
        return await _unitOfWork.Lancamentos.EstatisticasPorCategoriaAsync(mesReferencia);
    }

    public async Task<IEnumerable<object>> EstatisticasPorDiaAsync(DateTime mesReferencia)
    {
        return await _unitOfWork.Lancamentos.EstatisticasPorDiaAsync(mesReferencia);
    }

    public async Task<IEnumerable<object>> EstatisticasPorPessoaAsync(DateTime inicio, DateTime fim)
    {
        return await _unitOfWork.Lancamentos.EstatisticasPorPessoaAsync(inicio, fim);
    }

    public Task<byte[]> RelatorioPorPessoaAsync(DateTime inicio, DateTime fim)
    {
        // TODO: Implementar geração de relatório PDF
        // Pode usar QuestPDF ou iText para gerar o relatório
        throw new NotImplementedException("Relatório PDF não implementado. Considere usar QuestPDF ou iText.");
    }

    private async Task ValidarPessoaAsync(long pessoaCodigo)
    {
        var pessoa = await _unitOfWork.Pessoas.GetByIdAsync(pessoaCodigo);
        if (pessoa == null || !pessoa.Ativo)
        {
            throw new PessoaInexistenteOuInativaException();
        }
    }
}
