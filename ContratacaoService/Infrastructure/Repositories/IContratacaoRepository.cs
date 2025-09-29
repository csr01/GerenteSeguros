using ContratacaoService.Domain.Entities;

namespace ContratacaoService.Infrastructure.Repositories
{
    public interface IContratacaoRepository
    {
        Task<Contratacao?> BuscarPorIdAsync(Guid id);
        Task CriarAsync(Contratacao contratacao);
    }
}
