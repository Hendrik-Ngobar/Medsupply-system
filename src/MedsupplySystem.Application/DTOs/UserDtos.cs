namespace MedsupplySystem.Application.DTOs;

public sealed class UserDto
{
    public Guid Id { get; set; }
    public string UserName { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string? PhotoPath { get; set; }
    public bool IsActive { get; set; }
    public string RoleNames { get; set; } = string.Empty;
    public IReadOnlyList<Guid> RoleIds { get; set; } = [];
}

public sealed class UserUpsertRequest
{
    public Guid? Id { get; set; }
    public string UserName { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string? Password { get; set; }
    public bool IsActive { get; set; } = true;
    public IReadOnlyList<Guid> RoleIds { get; set; } = [];
}
