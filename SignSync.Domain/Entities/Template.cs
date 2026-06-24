using SignSync.Domain.Common;

namespace SignSync.Domain.Entities;

public class Template : BaseEntity
{
    public Guid CompanyId { get; set; }

    public string Name { get; set; } = string.Empty;

    public string HtmlContent { get; set; } = string.Empty;
}