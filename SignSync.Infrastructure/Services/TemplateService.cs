using Microsoft.EntityFrameworkCore;
using SignSync.Application.DTOs;
using SignSync.Application.Interfaces;
using SignSync.Domain.Entities;
using SignSync.Infrastructure.Persistence;

namespace SignSync.Infrastructure.Services
{
    public class TemplateService : ITemplateService
    {
        private readonly AppDbContext _context;

        public TemplateService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<TemplateDto> CreateAsync(TemplateDto dto)
        {
            var entity = new Template
            {
                Id = Guid.NewGuid(),
                CompanyId = dto.CompanyId,
                Name = dto.Name,
                HtmlContent = dto.HtmlContent
            };

            _context.Templates.Add(entity);
            await _context.SaveChangesAsync();

            dto.Id = entity.Id;
            return dto;
        }

        public async Task<List<TemplateDto>> GetByCompanyAsync(Guid companyId)
        {
            return await _context.Templates
                .Where(x => x.CompanyId == companyId)
                .Select(x => new TemplateDto
                {
                    Id = x.Id,
                    CompanyId = x.CompanyId,
                    Name = x.Name,
                    HtmlContent = x.HtmlContent
                }).ToListAsync();
        }
    }
}
