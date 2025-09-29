using Dapper;
using Shared.DbConnection;
using System.Data;
using ContratacaoService.Domain.Entities;

namespace ContratacaoService.Infrastructure.Repositories;

public class ContratacaoRepository : IContratacaoRepository
{
    private readonly IDbConnectionFactory _connectionFactory;

    public ContratacaoRepository(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<Contratacao?> BuscarPorIdAsync(Guid id)
    {
        using var connection = _connectionFactory.CreateConnection();
        var sql = "SELECT * FROM Contratacoes WHERE Id = @Id";
        return await connection.QueryFirstOrDefaultAsync<Contratacao>(sql, new { Id = id });
    }
    public async Task CriarAsync(Contratacao contratacao)
    {
        using var connection = _connectionFactory.CreateConnection();
        var query = @"INSERT INTO Contratacoes (Id, PropostaId, DataContratacao) VALUES (@Id, @PropostaId, @DataContratacao)";
        await connection.ExecuteAsync(query, new
        {
            Id = contratacao.Id,
            PropostaId = contratacao.PropostaId,
            DataContratacao = contratacao.DataContratacao
        });
    }
    // Outros métodos também devem usar _connectionFactory.CreateConnection()
}