using MedSchedule.Domain.Scheduling.Aggregates;
using MedSchedule.Domain.Scheduling.ValueObjects;
using System.Security.Claims;

namespace MedSchedule.Domain.Scheduling.Repositories
{
    public interface IAppointmentRepository
    {
        Task<IReadOnlyList<Appointment>> GetAsync(ClaimsPrincipal claims, CancellationToken ct = default);
        Task<Appointment?> GetByIdAsync(AppointmentId id, CancellationToken ct = default);

        Task<IReadOnlyList<Appointment>> GetByPatientAsync(
            Guid patientId, CancellationToken ct = default);

        Task<IReadOnlyList<Appointment>> GetByDoctorAndDateAsync(
            Guid doctorId, DateOnly date, CancellationToken ct = default);

        Task AddAsync(Appointment appointment, CancellationToken ct = default);

        Task UpdateAsync(Appointment appointment, CancellationToken ct = default);
    }
}
