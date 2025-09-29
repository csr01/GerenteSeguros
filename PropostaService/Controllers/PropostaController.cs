using Microsoft.AspNetCore.Mvc;
using PropostaService.Application.UseCases;
using PropostaService.Domain.Enums;
using Shared.Dto;
using Swashbuckle.AspNetCore.Annotations;

namespace PropostaService.Controllers;

[ApiController]
[Route("api/propostas")]
public class PropostaController : ControllerBase
{
    private readonly ICriarPropostaUseCase _criarProposta;
    private readonly IListarPropostasUseCase _listarPropostas;
    private readonly IAlterarStatusPropostaUseCase _alterarStatus;

    public PropostaController(
        ICriarPropostaUseCase criarProposta,
        IListarPropostasUseCase listarPropostas,
        IAlterarStatusPropostaUseCase alterarStatus)
    {
        _criarProposta = criarProposta;
        _listarPropostas = listarPropostas;
        _alterarStatus = alterarStatus;
    }

    /// <summary>
    /// Cria uma nova proposta.
    /// </summary>
    /// <param name="dto">Dados da proposta.</param>
    /// <returns>Proposta criada.</returns>
    [HttpPost]
    [SwaggerOperation(Summary = "Cria uma nova proposta", Description = "Cria uma proposta e retorna os dados da proposta criada.")]
    [SwaggerResponse(201, "Proposta criada com sucesso", typeof(PropostaDto))]
    public async Task<IActionResult> Criar([FromBody] PropostaDto dto)
    {
        var proposta = await _criarProposta.CriarAsync(dto);
        return CreatedAtAction(nameof(ObterPorId), new { id = proposta.Id }, proposta);
    }

    /// <summary>
    /// Lista propostas de um cliente com paginação.
    /// </summary>
    /// <param name="cliente">Nome do cliente.</param>
    /// <param name="pagina">Número da página.</param>
    /// <param name="porPagina">Itens por página.</param>
    /// <returns>Lista paginada de propostas.</returns>
    [HttpGet("listar/{cliente}")]
    [SwaggerOperation(Summary = "Lista propostas por cliente", Description = "Retorna propostas de um cliente com paginação.")]
    [SwaggerResponse(200, "Lista de propostas", typeof(PaginacaoResultado<PropostaDto>))]
    public async Task<IActionResult> Listar([FromRoute] string cliente, [FromQuery] int pagina = 1, [FromQuery] int porPagina = 10)
    {
        var resultado = await _listarPropostas.ListarPaginadoAsync(pagina, porPagina, cliente);
        return Ok(resultado);
    }

    /// <summary>
    /// Altera o status de uma proposta.
    /// </summary>
    /// <param name="id">Id da proposta.</param>
    /// <param name="status">Novo status.</param>
    /// <returns>Proposta atualizada.</returns>
    [HttpPatch("{id}/status")]
    [SwaggerOperation(Summary = "Altera o status da proposta", Description = "Altera o status de uma proposta existente.")]
    [SwaggerResponse(200, "Proposta atualizada", typeof(PropostaDto))]
    [SwaggerResponse(404, "Proposta não encontrada")]
    public async Task<IActionResult> AlterarStatus(Guid id, [FromBody] PropostaStatus status)
    {
        var proposta = await _alterarStatus.AlterarStatusAsync(id, status);
        if (proposta == null) return NotFound();
        return Ok(proposta);
    }

    /// <summary>
    /// Obtém uma proposta pelo Id.
    /// </summary>
    /// <param name="id">Id da proposta.</param>
    /// <returns>Dados da proposta.</returns>
    [HttpGet("{id}")]
    [SwaggerOperation(Summary = "Obtém proposta por Id", Description = "Retorna os dados de uma proposta pelo Id.")]
    [SwaggerResponse(200, "Proposta encontrada", typeof(PropostaDto))]
    [SwaggerResponse(404, "Proposta não encontrada")]
    public async Task<IActionResult> ObterPorId(Guid id)
    {
        var proposta = await _listarPropostas.ObterPorIdAsync(id);
        if (proposta == null) return NotFound();
        return Ok(proposta);
    }
}