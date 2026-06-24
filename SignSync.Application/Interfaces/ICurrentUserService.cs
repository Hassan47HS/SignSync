using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SignSync.Application.Interfaces
{
    public interface ICurrentUserService
    {
        Guid UserId { get; }

        Guid CompanyId { get; }

        string Email { get; }

        string Role { get; }
    }
}
