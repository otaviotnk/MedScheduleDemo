using MedSchedule.Domain.Patients.Aggregates;
using MedSchedule.Domain.Patients.ValueObjects;

namespace MedSchedule.Domain.Patients.Repositories
{
    public interface IPatientRepository
    {
        Task<IReadOnlyList<Patient>> GetAsync(CancellationToken ct = default);
        Task<Patient?> GetByIdAsync(PatientId id, CancellationToken ct = default);
        Task AddAsync(Patient patient, CancellationToken ct = default);
        Task UpdateAsync(Patient patient, CancellationToken ct = default);
        Task DeleteAsync(PatientId id, CancellationToken ct = default);

    }
}
