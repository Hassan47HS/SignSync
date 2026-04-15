using SignSync.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SignSync.Application.Interfaces
{
    public interface ICompanyService
    {
        Task<CompanyDto> CreateAsync(CompanyDto dto);
        Task<List<CompanyDto>> GetAllAsync();
    }
}
