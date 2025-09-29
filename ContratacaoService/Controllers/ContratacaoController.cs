using Microsoft.AspNetCore.Mvc;
using ContratacaoService.Application.UseCases;
using ContratacaoService.Domain.Entities;
using Swashbuckle.AspNetCore.Annotations;

namespace ContratacaoService.Controllers;

[ApiController]
[Route("api/contratacoes")]
public class ContratacaoController : ControllerBase
{
    private readonly IContratarPropostaUseCase _contratarPropostaUseCase;

    public ContratacaoController(IContratarPropostaUseCase contratarPropostaUseCase)
    {
        _contratarPropostaUseCase = contratarPropostaUseCase;
    }

    /// <summary>
    /// Realiza a contratação de uma proposta aprovada.
    /// </summary>
    /// <param name="propostaId">Id da proposta a ser contratada.</param>
    /// <returns>Dados da contratação realizada.</returns>
    [HttpPost]
    [SwaggerOperation(
        Summary = "Contrata uma proposta aprovada.",
        Description = "Realiza a contratação de uma proposta aprovada pelo Id informado."
    )]
    [SwaggerResponse(200, "Contratação realizada com sucesso.", typeof(Contratacao))]
    [SwaggerResponse(400, "Proposta não aprovada ou inexistente.")]
    public async Task<IActionResult> Contratar([FromBody] Guid propostaId)
    {
        var contratacao = await _contratarPropostaUseCase.ContratarAsync(propostaId);
        if (contratacao == null)
            return BadRequest("Proposta não aprovada ou inexistente.");
        return Ok(contratacao);
    }
}