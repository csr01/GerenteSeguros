using ContratacaoService.Domain.Entities;
using ContratacaoService.Infrastructure.Repositories;
using PropostaService.Domain.Enums;
using Shared.Dto;
using System.Net.Http.Json;

namespace ContratacaoService.Application.UseCases;

public class ContratarPropostaUseCase : IContratarPropostaUseCase
{
    private readonly IContratacaoRepository _repository;
    private readonly IHttpClientFactory _httpClientFactory;

    public ContratarPropostaUseCase(IContratacaoRepository repository, IHttpClientFactory httpClientFactory)
    {
        _repository = repository;
        _httpClientFactory = httpClientFactory;
    }

    public async Task<Contratacao?> ContratarAsync(Guid propostaId)
    {
        var client = _httpClientFactory.CreateClient("PropostaService");
        var response = await client.GetAsync($"/api/propostas/{propostaId}");
        if (!response.IsSuccessStatusCode) return null;

        var proposta = await response.Content.ReadFromJsonAsync<PropostaDto>();
        if (proposta == null || proposta.Status != PropostaStatus.Aprovada) return null;

        var contratacao = new Contratacao
        {
            Id = Guid.NewGuid(),
            PropostaId = propostaId,
            DataContratacao = DateTime.UtcNow,
            Cliente = proposta.Cliente
        };

        await _repository.CriarAsync(contratacao);
        return contratacao;
    }

   
}