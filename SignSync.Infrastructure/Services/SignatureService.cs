using Microsoft.EntityFrameworkCore;
using SignSync.Application.Interfaces;
using SignSync.Infrastructure.Persistence;

namespace SignSync.Infrastructure.Services
{
    public class SignatureService : ISignatureService
    {
        private readonly AppDbContext _context;
        private readonly ICurrentUserService _currentUser;

        public SignatureService(
            AppDbContext context,
            ICurrentUserService currentUser)
        {
            _context = context;
            _currentUser = currentUser;
        }

        public async Task<string> GenerateAsync(
            Guid employeeId,
            Guid templateId)
        {
            var companyId = _currentUser.CompanyId;

            var employee = await _context.Employees
                .FirstOrDefaultAsync(x =>
                    x.Id == employeeId &&
                    x.CompanyId == companyId);

            if (employee == null)
                throw new Exception("Employee not found.");

            var template = await _context.Templates
                .FirstOrDefaultAsync(x =>
                    x.Id == templateId &&
                    x.CompanyId == companyId);

            if (template == null)
                throw new Exception("Template not found.");

            var html = template.HtmlContent;

            html = html.Replace("{{name}}", employee.Name ?? string.Empty)
                       .Replace("{{title}}", employee.Title ?? string.Empty)
                       .Replace("{{email}}", employee.Email ?? string.Empty)
                       .Replace("{{phone}}", employee.Phone ?? string.Empty);

            return html;
        }
    }
}