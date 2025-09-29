using PropostaService.Domain.Enums;
using Shared.Dto;

namespace PropostaService.Domain.Entities;

public class Proposta
{
    public Guid Id { get; set; }
    public string Cliente { get; set; } 
    public string Produto { get; set; } 
    public PropostaStatus Status { get; set; }
    public DateTime DataCriacao { get; set; }

    public Proposta()
    {
    }

    public Proposta(PropostaDto dto)
    {
        Id = Guid.NewGuid();
        Cliente = dto.Cliente;
        Produto = dto.Produto;
        Status = PropostaStatus.EmAnalise;
        DataCriacao = DateTime.Now;
    }
}