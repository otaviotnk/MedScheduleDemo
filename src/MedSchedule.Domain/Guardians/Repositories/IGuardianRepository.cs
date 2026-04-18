using MedSchedule.Domain.Guardians.Aggregates;
using MedSchedule.Domain.Guardians.ValueObjects;

namespace MedSchedule.Domain.Guardians.Repositories
{
    public interface IGuardianRepository
    {
        Task<IReadOnlyList<Guardian>> GetAsync(CancellationToken ct = default);
        Task<Guardian?> GetByIdAsync(GuardianId id, CancellationToken ct = default);
        Task AddAsync(Guardian guardian, CancellationToken ct = default);
        Task UpdateAsync(Guardian guardian, CancellationToken ct = default);
    }
}
