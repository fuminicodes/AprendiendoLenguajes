using System.Data;
using Npgsql;
using Microsoft.Extensions.Options;
using AprendiendoLenguajes.Infrastructure.Configuration;

namespace AprendiendoLenguajes.Infrastructure.Data;

public class DbConnectionFactory : IDbConnectionFactory
{
    private readonly DatabaseOptions _options;

    public DbConnectionFactory(IOptions<DatabaseOptions> options)
    {
        _options = options.Value;
    }

    public async Task<IDbConnection> CreateConnectionAsync(CancellationToken cancellationToken = default)
    {
        var connection = new NpgsqlConnection(_options.ConnectionString);
        await connection.OpenAsync(cancellationToken);
        return connection;
    }
}