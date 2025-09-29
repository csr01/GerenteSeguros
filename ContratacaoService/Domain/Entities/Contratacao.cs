namespace ContratacaoService.Domain.Entities;

public class Contratacao
{
    public Guid Id { get; set; }
    public Guid PropostaId { get; set; }
    public DateTime DataContratacao { get; set; }
    public string Cliente { get; set; }
}