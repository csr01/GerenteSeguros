using PropostaService.Domain.Entities;
using PropostaService.Domain.Enums;

namespace PropostaService.Application.UseCases;

public interface IAlterarStatusPropostaUseCase
{
    Task<Proposta?> AlterarStatusAsync(Guid propostaId, PropostaStatus novoStatus);
}