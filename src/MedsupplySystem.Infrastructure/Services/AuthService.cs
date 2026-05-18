using Dapper;
using MedsupplySystem.Application.DTOs;
using MedsupplySystem.Application.Services;
using MedsupplySystem.Domain.Entities;
using Microsoft.AspNetCore.Identity;

namespace MedsupplySystem.Infrastructure.Services;

public sealed class AuthService(IDbConnectionFactory connectionFactory) : IAuthService
{
    private readonly PasswordHasher<AppUser> _passwordHasher = new();

    public async Task<AuthenticatedUserDto?> ValidateCredentialsAsync(string userName, string password, CancellationToken cancellationToken = default)
    {
        await using var connection = await connectionFactory.OpenConnectionAsync(cancellationToken);
        var user = await connection.QuerySingleOrDefaultAsync<AppUser>(
            """
            SELECT id AS Id,
                   user_name AS UserName,
                   full_name AS FullName,
                   email AS Email,
                   password_hash AS PasswordHash,
                   photo_path AS PhotoPath,
                   is_active AS IsActive,
                   add_date AS AddDate,
                   updated_date AS UpdatedDate
            FROM app_users
            WHERE LOWER(user_name) = LOWER(@UserName)
            """,
            new { UserName = userName.Trim() });

        if (user is null || !user.IsActive)
        {
            return null;
        }

        var verification = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, password);
        if (verification == PasswordVerificationResult.Failed)
        {
            return null;
        }

        return await BuildProfileAsync(connection, user);
    }

    public async Task<AuthenticatedUserDto?> GetProfileAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        await using var connection = await connectionFactory.OpenConnectionAsync(cancellationToken);
        var user = await connection.QuerySingleOrDefaultAsync<AppUser>(
            """
            SELECT id AS Id,
                   user_name AS UserName,
                   full_name AS FullName,
                   email AS Email,
                   password_hash AS PasswordHash,
                   photo_path AS PhotoPath,
                   is_active AS IsActive,
                   add_date AS AddDate,
                   updated_date AS UpdatedDate
            FROM app_users
            WHERE id = @UserId
            """,
            new { UserId = userId });

        return user is null ? null : await BuildProfileAsync(connection, user);
    }

    private static async Task<AuthenticatedUserDto> BuildProfileAsync(System.Data.IDbConnection connection, AppUser user)
    {
        var roles = (await connection.QueryAsync<string>(
            """
            SELECT r.role_name
            FROM app_roles r
            INNER JOIN user_roles ur ON ur.role_id = r.id
            WHERE ur.user_id = @UserId AND r.is_active = TRUE
            ORDER BY r.role_name
            """,
            new { UserId = user.Id })).ToList();

        return new AuthenticatedUserDto
        {
            Id = user.Id,
            UserName = user.UserName,
            FullName = user.FullName,
            Email = user.Email,
            PhotoPath = user.PhotoPath,
            Roles = roles
        };
    }
}
