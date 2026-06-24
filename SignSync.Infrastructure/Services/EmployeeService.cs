using Microsoft.EntityFrameworkCore;
using SignSync.Application.DTOs;
using SignSync.Application.Interfaces;
using SignSync.Domain.Entities;
using SignSync.Infrastructure.Persistence;

namespace SignSync.Infrastructure.Services
{
    public class EmployeeService : IEmployeeService
    {
        private readonly AppDbContext _context;
        private readonly ICurrentUserService _currentUser;

        public EmployeeService(AppDbContext context, ICurrentUserService currentUser)
        {
            _context = context;
            _currentUser = currentUser;

        }

        public async Task<List<EmployeeDto>> GetAllAsync()
        {
            var companyId = _currentUser.CompanyId;

            return await _context.Employees
                .Where(x => x.CompanyId == companyId)
                .Select(x => new EmployeeDto
                {
                    Id = x.Id,
                    Name = x.Name,
                    Title = x.Title,
                    Email = x.Email,
                    Phone = x.Phone
                })
                .ToListAsync();
        }

        public async Task<EmployeeDto> CreateAsync(EmployeeDto dto)
        {
            var entity = new Employee
            {
                Id = Guid.NewGuid(),
                CompanyId = _currentUser.CompanyId,
                Name = dto.Name,
                Title = dto.Title,
                Email = dto.Email,
                Phone = dto.Phone
            };

            _context.Employees.Add(entity);
            await _context.SaveChangesAsync();

            dto.Id = entity.Id;
            return dto;
        }
    }
}
