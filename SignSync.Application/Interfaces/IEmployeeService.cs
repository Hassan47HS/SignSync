using SignSync.Application.DTOs;

namespace SignSync.Application.Interfaces
{
    public interface IEmployeeService
    {
        Task<List<EmployeeDto>> GetAllAsync(Guid companyId);
        Task<EmployeeDto> CreateAsync(EmployeeDto dto);
    }
}
