using SignSync.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SignSync.Application.Interfaces
{
    public interface ITemplateService
    {
        Task<TemplateDto> CreateAsync(TemplateDto dto);
        Task<List<TemplateDto>> GetByCompanyAsync(Guid companyId);
    }
}
