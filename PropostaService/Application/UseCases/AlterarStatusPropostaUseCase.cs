using PropostaService.Domain.Entities;
using PropostaService.Domain.Enums;
using PropostaService.Infrastructure.Repositories;

namespace PropostaService.Application.UseCases;

public class AlterarStatusPropostaUseCase : IAlterarStatusPropostaUseCase
{
    private readonly IPropostaRepository _repository;

    public AlterarStatusPropostaUseCase(IPropostaRepository repository)
    {
        _repository = repository;
    }

    public async Task<Proposta?> AlterarStatusAsync(Guid propostaId, PropostaStatus novoStatus)
    {
        var proposta = await _repository.BuscarPorIdAsync(propostaId);
        if (proposta == null) return null;

        proposta.Status = novoStatus;
        await _repository.AlterarStatusAsync(propostaId, novoStatus);
        return proposta;
    }
}