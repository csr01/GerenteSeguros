using PropostaService.Application.UseCases;
using PropostaService.Infrastructure.Repositories;
using Shared.Dto;

public class ListarPropostasUseCase : IListarPropostasUseCase
{
    private readonly IPropostaRepository _repository;

    public ListarPropostasUseCase(IPropostaRepository repository)
    {
        _repository = repository;
    }

    public async Task<PaginacaoResultado<PropostaDto>> ListarPaginadoAsync(int pagina, int porPagina, string cliente)
    {
        var propostas = await _repository.ListarPaginadoAsync(pagina, porPagina,cliente);

        return new PaginacaoResultado<PropostaDto>
        {
            Items = propostas.Items.Select(p => new PropostaDto
            {
                Id = p.Id,
                Cliente = p.Cliente,
                Produto = p.Produto,
                Status = p.Status,
                DataCriacao = p.DataCriacao,
            }),
            Pagina = propostas.Pagina,
            PorPagina = propostas.PorPagina,
            Total = propostas.Total
        };
    }

    public async Task<PropostaDto?> ObterPorIdAsync(Guid id)
    {
        var proposta = await _repository.BuscarPorIdAsync(id);

        if(proposta is not null)
            return new PropostaDto
            {
                Id = proposta.Id,
                Cliente = proposta.Cliente,
                Produto = proposta.Produto,
                Status = proposta.Status,
                DataCriacao = proposta.DataCriacao,
            };

        return null;
    }
}