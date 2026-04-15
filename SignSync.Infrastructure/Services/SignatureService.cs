using SignSync.Application.Interfaces;
using SignSync.Infrastructure.Persistence;

namespace SignSync.Infrastructure.Services
{
    public class SignatureService : ISignatureService
    {
        private readonly AppDbContext _context;

        public SignatureService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<string> GenerateAsync(Guid employeeId, Guid templateId)
        {
            var employee = await _context.Employees.FindAsync(employeeId);
            var template = await _context.Templates.FindAsync(templateId);

            if (employee == null || template == null)
                throw new Exception("Invalid employee or template");

            if (employee.CompanyId != template.CompanyId)
                throw new Exception("Template does not belong to the same company");

            var html = template.HtmlContent;

            html = html.Replace("{{name}}", employee.Name ?? "")
                       .Replace("{{title}}", employee.Title ?? "")
                       .Replace("{{email}}", employee.Email ?? "")
                       .Replace("{{phone}}", employee.Phone ?? "");

            return html;
        }
    }
}
