namespace MedSchedule.Application.Auth
{
    public interface IProfileResolver
    {
        string Role { get; }
        Task<Guid?> ResolveAsync(string userId, CancellationToken ct = default);
    }
}
