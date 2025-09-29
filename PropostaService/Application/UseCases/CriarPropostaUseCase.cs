using PropostaService.Domain.Entities;
using PropostaService.Infrastructure.Repositories;
using Shared.Dto;

namespace PropostaService.Application.UseCases;

public class CriarPropostaUseCase : ICriarPropostaUseCase
{
    private readonly IPropostaRepository _repository;

    public CriarPropostaUseCase(IPropostaRepository repository)
    {
        _repository = repository;
    }

    public async Task<PropostaDto> CriarAsync(PropostaDto dto)
    {
        var proposta = new Proposta(dto);
        var propstaId = await _repository.CriarAsync(proposta);

        dto.Id = propstaId;
        dto.Status = proposta.Status;
        dto.DataCriacao = proposta.DataCriacao;

        return dto;
    }
}