using Microsoft.EntityFrameworkCore;
using SignSync.Application.DTOs;
using SignSync.Application.Interfaces;
using SignSync.Domain.Entities;
using SignSync.Infrastructure.Persistence;


namespace SignSync.Infrastructure.Services
{
    public class CompanyService : ICompanyService
    {
        private readonly AppDbContext _context;

        public CompanyService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<CompanyDto> CreateAsync(CompanyDto dto)
        {
            var entity = new Company
            {
                Id = Guid.NewGuid(),
                Name = dto.Name,
                Email = dto.Email
            };

            _context.Companies.Add(entity);
            await _context.SaveChangesAsync();

            dto.Id = entity.Id;
            return dto;
        }

        public async Task<List<CompanyDto>> GetAllAsync()
        {
            return await _context.Companies
                .Select(x => new CompanyDto
                {
                    Id = x.Id,
                    Name = x.Name,
                    Email = x.Email
                }).ToListAsync();
        }
    }
}
