using SignSync.Domain.Common;

namespace SignSync.Domain.Entities;

public class CompanyUser : BaseEntity
{
    public Guid CompanyId { get; set; }

    public string FirstName { get; set; } = string.Empty;

    public string LastName { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string PasswordHash { get; set; } = string.Empty;

    public string Role { get; set; } = "Owner";

    public bool IsActive { get; set; } = true;
}