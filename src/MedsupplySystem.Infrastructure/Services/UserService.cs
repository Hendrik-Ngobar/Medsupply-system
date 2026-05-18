using Dapper;
using MedsupplySystem.Application.Common;
using MedsupplySystem.Application.DTOs;
using MedsupplySystem.Application.Services;
using MedsupplySystem.Domain.Entities;
using MedsupplySystem.Infrastructure.Data;
using Microsoft.AspNetCore.Identity;

namespace MedsupplySystem.Infrastructure.Services;

public sealed class UserService(IDbConnectionFactory connectionFactory) : IUserService
{
    private static readonly IReadOnlyDictionary<string, string> Columns = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
    {
        ["UserName"] = "u.user_name",
        ["FullName"] = "u.full_name",
        ["Email"] = "u.email",
        ["IsActive"] = "u.is_active",
        ["AddDate"] = "u.add_date"
    };

    private static readonly IReadOnlyList<string> SearchColumns = ["u.user_name", "u.full_name", "u.email"];
    private readonly PasswordHasher<AppUser> _passwordHasher = new();

    public async Task<GridResult<UserDto>> GetUsersAsync(GridQuery query, CancellationToken cancellationToken = default)
    {
        await using var connection = await connectionFactory.OpenConnectionAsync(cancellationToken);
        var (whereSql, orderSql, parameters) = GridSqlBuilder.Build(query, Columns, "u.full_name ASC", SearchColumns);

        var count = await connection.ExecuteScalarAsync<int>(
            $"""
            SELECT COUNT(*)
            FROM app_users u
            {whereSql}
            """,
            parameters);

        var rows = (await connection.QueryAsync<UserDto>(
            GridSqlBuilder.PagedSql(
                """
                SELECT u.id AS Id,
                       u.user_name AS UserName,
                       u.full_name AS FullName,
                       u.email AS Email,
                       u.photo_path AS PhotoPath,
                       u.is_active AS IsActive,
                       COALESCE(STRING_AGG(r.role_name, ', ' ORDER BY r.role_name), '') AS RoleNames
                """,
                """
                FROM app_users u
                LEFT JOIN user_roles ur ON ur.user_id = u.id
                LEFT JOIN app_roles r ON r.id = ur.role_id
                """,
                whereSql,
                orderSql.Replace("ORDER BY", "GROUP BY u.id ORDER BY")),
            parameters)).ToList();

        return new GridResult<UserDto>(rows, count);
    }

    public async Task<UserDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await using var connection = await connectionFactory.OpenConnectionAsync(cancellationToken);
        var user = await connection.QuerySingleOrDefaultAsync<UserDto>(
            """
            SELECT id AS Id,
                   user_name AS UserName,
                   full_name AS FullName,
                   email AS Email,
                   photo_path AS PhotoPath,
                   is_active AS IsActive
            FROM app_users
            WHERE id = @Id
            """,
            new { Id = id });

        if (user is null)
        {
            return null;
        }

        user.RoleIds = (await connection.QueryAsync<Guid>(
            "SELECT role_id FROM user_roles WHERE user_id = @Id",
            new { Id = id })).ToList();

        return user;
    }

    public async Task<Guid> SaveAsync(UserUpsertRequest request, Guid actorId, CancellationToken cancellationToken = default)
    {
        Validate(request);
        await using var connection = await connectionFactory.OpenConnectionAsync(cancellationToken);
        await using var transaction = await connection.BeginTransactionAsync(cancellationToken);

        var id = request.Id.GetValueOrDefault(Guid.NewGuid());
        if (request.Id is null)
        {
            var user = new AppUser { Id = id, UserName = request.UserName.Trim(), FullName = request.FullName.Trim() };
            var passwordHash = _passwordHasher.HashPassword(user, request.Password ?? "medsupply");
            await connection.ExecuteAsync(
                """
                INSERT INTO app_users (id, user_name, full_name, email, password_hash, is_active, add_date)
                VALUES (@Id, @UserName, @FullName, @Email, @PasswordHash, @IsActive, NOW())
                """,
                new
                {
                    Id = id,
                    UserName = request.UserName.Trim(),
                    FullName = request.FullName.Trim(),
                    Email = NormalizeNullable(request.Email),
                    PasswordHash = passwordHash,
                    request.IsActive
                },
                transaction);
        }
        else
        {
            if (string.IsNullOrWhiteSpace(request.Password))
            {
                await connection.ExecuteAsync(
                    """
                    UPDATE app_users
                    SET user_name = @UserName,
                        full_name = @FullName,
                        email = @Email,
                        is_active = @IsActive,
                        updated_date = NOW()
                    WHERE id = @Id
                    """,
                    new
                    {
                        Id = id,
                        UserName = request.UserName.Trim(),
                        FullName = request.FullName.Trim(),
                        Email = NormalizeNullable(request.Email),
                        request.IsActive
                    },
                    transaction);
            }
            else
            {
                var user = new AppUser { Id = id, UserName = request.UserName.Trim(), FullName = request.FullName.Trim() };
                var passwordHash = _passwordHasher.HashPassword(user, request.Password);
                await connection.ExecuteAsync(
                    """
                    UPDATE app_users
                    SET user_name = @UserName,
                        full_name = @FullName,
                        email = @Email,
                        password_hash = @PasswordHash,
                        is_active = @IsActive,
                        updated_date = NOW()
                    WHERE id = @Id
                    """,
                    new
                    {
                        Id = id,
                        UserName = request.UserName.Trim(),
                        FullName = request.FullName.Trim(),
                        Email = NormalizeNullable(request.Email),
                        PasswordHash = passwordHash,
                        request.IsActive
                    },
                    transaction);
            }
        }

        await connection.ExecuteAsync("DELETE FROM user_roles WHERE user_id = @Id", new { Id = id }, transaction);
        foreach (var roleId in request.RoleIds.Distinct())
        {
            await connection.ExecuteAsync(
                "INSERT INTO user_roles (user_id, role_id) VALUES (@UserId, @RoleId)",
                new { UserId = id, RoleId = roleId },
                transaction);
        }

        await transaction.CommitAsync(cancellationToken);
        return id;
    }

    public async Task UpdatePhotoAsync(Guid userId, string photoPath, Guid actorId, CancellationToken cancellationToken = default)
    {
        await using var connection = await connectionFactory.OpenConnectionAsync(cancellationToken);
        await connection.ExecuteAsync(
            """
            UPDATE app_users
            SET photo_path = @PhotoPath,
                updated_date = NOW()
            WHERE id = @UserId
            """,
            new { UserId = userId, PhotoPath = photoPath });
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await using var connection = await connectionFactory.OpenConnectionAsync(cancellationToken);
        await connection.ExecuteAsync("DELETE FROM app_users WHERE id = @Id", new { Id = id });
    }

    private static void Validate(UserUpsertRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.UserName))
        {
            throw new InvalidOperationException("User name wajib diisi.");
        }

        if (string.IsNullOrWhiteSpace(request.FullName))
        {
            throw new InvalidOperationException("Nama lengkap wajib diisi.");
        }

        if (request.Id is null && string.IsNullOrWhiteSpace(request.Password))
        {
            throw new InvalidOperationException("Password wajib diisi untuk user baru.");
        }
    }

    private static string? NormalizeNullable(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
