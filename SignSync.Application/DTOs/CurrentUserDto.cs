using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SignSync.Application.DTOs
{
    public class CurrentUserDto
    {
        public string Email { get; set; } = string.Empty;

        public string Role { get; set; } = string.Empty;

        public Guid CompanyId { get; set; }
    }
}
