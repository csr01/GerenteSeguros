using Shared.Dto;

namespace PropostaService.Application.UseCases;

public interface ICriarPropostaUseCase
{
    Task<PropostaDto> CriarAsync(PropostaDto proposta);
}