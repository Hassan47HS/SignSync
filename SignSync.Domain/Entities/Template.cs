using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SignSync.Domain.Entities
{
    public class Template
    {
        public Guid Id { get; set; }
        public Guid CompanyId { get; set; }

        public string Name { get; set; }
        public string HtmlContent { get; set; }
    }
}
