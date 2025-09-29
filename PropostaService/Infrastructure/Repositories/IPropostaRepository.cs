using PropostaService.Application.UseCases;
using PropostaService.Domain.Entities;
using PropostaService.Domain.Enums;

namespace PropostaService.Infrastructure.Repositories
{
    public interface IPropostaRepository
    {
        Task<Guid> CriarAsync(Proposta proposta);
        Task<PaginacaoResultado<Proposta>> ListarPaginadoAsync(int pagina, int porPagina, string? cliente = null);
        Task<Proposta?> BuscarPorIdAsync(Guid id);
        Task AlterarStatusAsync(Guid id, PropostaStatus status);
    }
}
