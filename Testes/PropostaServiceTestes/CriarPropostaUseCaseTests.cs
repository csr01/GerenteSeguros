using Moq;
using PropostaService.Domain.Entities;
using PropostaService.Application.UseCases;
using PropostaService.Infrastructure.Repositories;
using PropostaService.Domain.Enums;
using Shared.Dto;

namespace Testes.PropostaServiceTestes
{
    public class CriarPropostaUseCaseTests
    {
        [Fact]
        public async Task CriarAsync_DeveCriarPropostaComStatusEmAnaliseEDataCriacao()
        {
            // Arrange
            var proposta = new PropostaDto
            {
                Cliente = "Cliente Teste",
                Produto = "Produto Teste"
            };

            var repoMock = new Mock<IPropostaRepository>();
            repoMock.Setup(r => r.CriarAsync(It.IsAny<Proposta>())).ReturnsAsync(proposta.Id);

            var useCase = new CriarPropostaUseCase(repoMock.Object);

            // Act
            var idRetornado = await useCase.CriarAsync(proposta);

            // Assert
            Assert.Equal(PropostaStatus.EmAnalise, proposta.Status);
            Assert.True(proposta.DataCriacao <= DateTime.UtcNow);
        }
    }
}