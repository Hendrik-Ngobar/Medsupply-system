using System.Data.Common;
using MedsupplySystem.Application.Services;
using Microsoft.Extensions.Configuration;
using Npgsql;

namespace MedsupplySystem.Infrastructure.Data;

public sealed class PostgresConnectionFactory(IConfiguration configuration) : IDbConnectionFactory
{
    private readonly string _connectionString = configuration.GetConnectionString("DefaultConnection")
        ?? "Host=localhost;Port=5433;Database=medsupply;Username=adm;Password=medsupply";

    public async Task<DbConnection> OpenConnectionAsync(CancellationToken cancellationToken = default)
    {
        var connection = new NpgsqlConnection(_connectionString);
        await connection.OpenAsync(cancellationToken);
        return connection;
    }
}
