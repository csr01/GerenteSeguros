using ContratacaoService.Domain.Entities;

namespace ContratacaoService.Application.UseCases;

public interface IContratarPropostaUseCase
{
    Task<Contratacao?> ContratarAsync(Guid propostaId);
}