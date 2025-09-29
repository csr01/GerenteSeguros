using Xunit;
using Moq;
using PropostaService.Application.UseCases;
using PropostaService.Domain.Entities;
using PropostaService.Domain.Enums;
using PropostaService.Infrastructure.Repositories;

namespace Testes.PropostaServiceTestes
{
    public class AlterarStatusPropostaUseCaseTests
    {
        [Fact]
        public async Task AlterarStatusAsync_DeveAlterarStatusDaProposta()
        {
            // Arrange
            var propostaId = Guid.NewGuid();
            var proposta = new Proposta
            {
                Id = propostaId,
                Cliente = "Teste",
                Produto = "Teste",
                Status = PropostaStatus.EmAnalise,
                DataCriacao = DateTime.UtcNow
            };

            var repoMock = new Mock<IPropostaRepository>();
            repoMock.Setup(r => r.BuscarPorIdAsync(propostaId)).ReturnsAsync(proposta);
            repoMock.Setup(r => r.AlterarStatusAsync(propostaId, PropostaStatus.Aprovada)).Returns(Task.CompletedTask);

            var useCase = new AlterarStatusPropostaUseCase(repoMock.Object);

            // Act
            var result = await useCase.AlterarStatusAsync(propostaId, PropostaStatus.Aprovada);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(PropostaStatus.Aprovada, result.Status);
        }
    }
}