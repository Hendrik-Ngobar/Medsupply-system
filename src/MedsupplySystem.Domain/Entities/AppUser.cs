namespace MedsupplySystem.Domain.Entities;

public sealed class AppUser
{
    public Guid Id { get; set; }
    public string UserName { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string PasswordHash { get; set; } = string.Empty;
    public string? PhotoPath { get; set; }
    public bool IsActive { get; set; }
    public DateTimeOffset AddDate { get; set; }
    public DateTimeOffset? UpdatedDate { get; set; }
}
