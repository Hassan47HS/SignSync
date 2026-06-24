namespace SignSync.Application.Interfaces
{
    public interface ISignatureService
    {
        Task<string> GenerateAsync(
            Guid employeeId,
            Guid templateId);
    }
}