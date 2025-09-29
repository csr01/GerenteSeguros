using Shared.Dto;

namespace PropostaService.Application.UseCases;

public class PaginacaoResultado<T>
{
    public IEnumerable<T> Items { get; set; } = [];
    public int Total { get; set; }
    public int Pagina { get; set; }
    public int PorPagina { get; set; }
}

public interface IListarPropostasUseCase
{
    Task<PaginacaoResultado<PropostaDto>> ListarPaginadoAsync(int pagina, int porPagina, string cliente);
    Task<PropostaDto?> ObterPorIdAsync(Guid id);
}