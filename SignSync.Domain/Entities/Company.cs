using SignSync.Domain.Common;

namespace SignSync.Domain.Entities;

public class Company : BaseEntity
{
    public string Name { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public ICollection<CompanyUser> Users { get; set; }
        = new List<CompanyUser>();
}