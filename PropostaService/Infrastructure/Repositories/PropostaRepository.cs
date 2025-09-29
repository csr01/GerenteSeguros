using Dapper;
using PropostaService.Domain.Entities;
using PropostaService.Domain.Enums;
using PropostaService.Application.UseCases;
using Shared.DbConnection;

namespace PropostaService.Infrastructure.Repositories;

public class PropostaRepository : IPropostaRepository
{
    private readonly IDbConnectionFactory _connectionFactory;

    public PropostaRepository(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<Guid> CriarAsync(Proposta proposta)
    {
        using var connection = _connectionFactory.CreateConnection();
        var sql = @"INSERT INTO Proposta (Id, Cliente, Produto, Status, DataCriacao)
                    VALUES (@Id, @Cliente, @Produto, @Status, @DataCriacao)";
        await connection.ExecuteAsync(sql, proposta);
        return proposta.Id;
    }

    public async Task<PaginacaoResultado<Proposta>> ListarPaginadoAsync(int pagina, int porPagina, string? cliente = null)
    {
        using var connection = _connectionFactory.CreateConnection();
        var offset = (pagina - 1) * porPagina;

        var whereClause = string.IsNullOrWhiteSpace(cliente) ? "" : "WHERE Cliente = @Cliente";
        var sql = $@"
            SELECT * FROM Proposta {whereClause} ORDER BY DataCriacao DESC OFFSET @Offset ROWS FETCH NEXT @PorPagina ROWS ONLY;
            SELECT COUNT(*) FROM Proposta {whereClause};";

        var parametros = new { Offset = offset, PorPagina = porPagina, Cliente = cliente };

        using var multi = await connection.QueryMultipleAsync(sql, parametros);
        var propostas = await multi.ReadAsync<Proposta>();
        var total = await multi.ReadFirstAsync<int>();

        return new PaginacaoResultado<Proposta>
        {
            Items = propostas,
            Total = total,
            Pagina = pagina,
            PorPagina = porPagina
        };
    }

    public async Task<Proposta?> BuscarPorIdAsync(Guid id)
    {
        using var connection = _connectionFactory.CreateConnection();
        var sql = "SELECT * FROM Proposta WHERE Id = @Id";
        return await connection.QueryFirstOrDefaultAsync<Proposta>(sql, new { Id = id });
    }

    public async Task AlterarStatusAsync(Guid id, PropostaStatus status)
    {
        using var connection = _connectionFactory.CreateConnection();
        var sql = "UPDATE Proposta SET Status = @Status WHERE Id = @Id";
        await connection.ExecuteAsync(sql, new { Id = id, Status = status });
    }

}