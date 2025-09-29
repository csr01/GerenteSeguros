using ContratacaoService.Application.UseCases;
using ContratacaoService.Domain.Entities;
using ContratacaoService.Infrastructure.Repositories;
using Moq;
using Moq.Protected;
using PropostaService.Domain.Enums;
using System.Net;
using System.Net.Http.Json;

namespace Testes.ContratacaoServiceTestes
{
    public class ContratarPropostaUseCaseTests
    {
        [Fact]
        public async Task ContratarAsync_DeveRetornarContratacao_QuandoPropostaAprovada()
        {
            // Arrange
            var propostaId = Guid.NewGuid();
            var repoMock = new Mock<IContratacaoRepository>();
            repoMock.Setup(r => r.CriarAsync(It.IsAny<Contratacao>()));

            var httpMessageHandlerMock = new Mock<HttpMessageHandler>();
            httpMessageHandlerMock
                .Protected()
                .Setup<Task<HttpResponseMessage>>("SendAsync",
                    ItExpr.IsAny<HttpRequestMessage>(),
                    ItExpr.IsAny<CancellationToken>())
                .ReturnsAsync(new HttpResponseMessage
                {
                    StatusCode = HttpStatusCode.OK,
                    Content = JsonContent.Create(new { Id = propostaId, Status = PropostaStatus.Aprovada })
                });

            var httpClient = new HttpClient(httpMessageHandlerMock.Object)
            {
                BaseAddress = new Uri("http://localhost:5000")
            };

            var httpClientFactoryMock = new Mock<IHttpClientFactory>();
            httpClientFactoryMock.Setup(f => f.CreateClient("PropostaService")).Returns(httpClient);

            var useCase = new ContratarPropostaUseCase(repoMock.Object, httpClientFactoryMock.Object);

            // Act
            var contratacao = await useCase.ContratarAsync(propostaId);

            // Assert
            Assert.NotNull(contratacao);
            Assert.Equal(propostaId, contratacao.PropostaId);
        }
    }
}