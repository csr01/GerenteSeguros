using PropostaService.Domain.Enums;

namespace Shared.Dto
{
    public class PropostaDto
    {
        public Guid Id { get; set; }
        public string Cliente { get; set; }
        public string Produto { get; set; }
        public PropostaStatus Status { get; set; }
        public DateTime DataCriacao { get; set; }
    }
}
