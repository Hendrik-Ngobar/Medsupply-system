using System.Data.Common;

namespace MedsupplySystem.Application.Services;

public interface IDbConnectionFactory
{
    Task<DbConnection> OpenConnectionAsync(CancellationToken cancellationToken = default);
}
