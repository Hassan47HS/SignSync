using SignSync.Application.DTOs;

namespace SignSync.Application.Interfaces
{
    public interface IEmployeeService
    {
        Task<List<EmployeeDto>> GetAllAsync();
        Task<EmployeeDto> CreateAsync(EmployeeDto dto);
    }
}
