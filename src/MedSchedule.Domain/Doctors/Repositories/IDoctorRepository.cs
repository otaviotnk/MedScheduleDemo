using MedSchedule.Domain.Doctors.Aggregates;
using MedSchedule.Domain.Doctors.ValueObjects;
using System.Security.Claims;

namespace MedSchedule.Domain.Doctors.Repositories
{
    public interface IDoctorRepository
    {
        Task<IReadOnlyList<Doctor>> GetAsync(ClaimsPrincipal claims, CancellationToken ct = default);

        Task<IReadOnlyList<Doctor>> GetActiveAsync(ClaimsPrincipal claims, CancellationToken ct = default);
        Task<Doctor?> GetByIdAsync(DoctorId id, CancellationToken ct = default);
        Task<Doctor?> GetByUserIdAsync(string userId, CancellationToken ct = default);
        Task AddAsync(Doctor doctor, CancellationToken ct = default);
        Task UpdateAsync(Doctor doctor, CancellationToken ct = default);
    }
}
