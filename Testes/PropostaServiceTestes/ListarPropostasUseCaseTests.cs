using Moq;
using PropostaService.Domain.Entities;
using PropostaService.Application.UseCases;
using PropostaService.Infrastructure.Repositories;
using PropostaService.Domain.Enums;

namespace Testes.PropostaServiceTestes
{
    public class ListarPropostasUseCaseTests
    {
        [Fact]
        public async Task ListarPaginadoAsync_DeveRetornarPaginacaoResultado()
        {
            // Arrange
            var propostas = new List<Proposta>
        {
            new Proposta { Id = Guid.NewGuid(), Cliente = "Cliente 1", Produto = "Produto 1", Status = PropostaStatus.EmAnalise, DataCriacao = DateTime.UtcNow }
        };

            var paginacao = new PaginacaoResultado<Proposta>
            {
                Items = propostas,
                Total = 1,
                Pagina = 1,
                PorPagina = 10
            };

            var repoMock = new Mock<IPropostaRepository>();
            repoMock.Setup(r => r.ListarPaginadoAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>())).ReturnsAsync(paginacao);

            var useCase = new ListarPropostasUseCase(repoMock.Object);

            // Act
            var resultado = await useCase.ListarPaginadoAsync(1, 10, "12345678988");

            // Assert
            Assert.NotNull(resultado);
            Assert.Single(resultado.Items);
            Assert.Equal(1, resultado.Total);
            Assert.Equal(1, resultado.Pagina);
            Assert.Equal(10, resultado.PorPagina);
        }

        [Fact]
        public async Task ObterPorIdAsync_DeveRetornarProposta_QuandoEncontrada()
        {
            // Arrange
            var propostaId = Guid.NewGuid();
            var propostaEsperada = new Proposta
            {
                Id = propostaId,
                Cliente = "Cliente Teste",
                Produto = "Produto Teste",
                Status = PropostaStatus.EmAnalise,
                DataCriacao = DateTime.UtcNow
            };

            var mockRepo = new Mock<IPropostaRepository>();
            mockRepo.Setup(r => r.BuscarPorIdAsync(propostaId))
                    .ReturnsAsync(propostaEsperada);

            var useCase = new ListarPropostasUseCase(mockRepo.Object);

            // Act
            var resultado = await useCase.ObterPorIdAsync(propostaId);

            // Assert
            Assert.NotNull(resultado);
            Assert.Equal(propostaEsperada.Id, resultado!.Id);
            Assert.Equal(propostaEsperada.Cliente, resultado.Cliente);
            Assert.Equal(propostaEsperada.Produto, resultado.Produto);
            Assert.Equal(propostaEsperada.Status, resultado.Status);
            Assert.Equal(propostaEsperada.DataCriacao, resultado.DataCriacao);
        }

        [Fact]
        public async Task ObterPorIdAsync_DeveRetornarNull_QuandoNaoEncontrada()
        {
            // Arrange
            var propostaId = Guid.NewGuid();
            var mockRepo = new Mock<IPropostaRepository>();
            mockRepo.Setup(r => r.BuscarPorIdAsync(propostaId))
                    .ReturnsAsync((Proposta?)null);

            var useCase = new ListarPropostasUseCase(mockRepo.Object);

            // Act
            var resultado = await useCase.ObterPorIdAsync(propostaId);

            // Assert
            Assert.Null(resultado);
        }
    }
}