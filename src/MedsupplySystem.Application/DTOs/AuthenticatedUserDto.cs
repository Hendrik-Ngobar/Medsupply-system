namespace MedsupplySystem.Application.DTOs;

public sealed class AuthenticatedUserDto
{
    public Guid Id { get; set; }
    public string UserName { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string? PhotoPath { get; set; }
    public IReadOnlyList<string> Roles { get; set; } = [];
}
