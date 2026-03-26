using MedSchedule.Domain.Scheduling.Aggregates;
using MedSchedule.Domain.Scheduling.ValueObjects;
using System;
using System.Collections.Generic;
using System.Text;

namespace MedSchedule.Domain.Scheduling.Repositories
{
    public interface IAppointmentRepository
    {
        Task<Appointment?> GetByIdAsync(AppointmentId id, CancellationToken ct = default);

        Task<IReadOnlyList<Appointment>> GetByPatientAsync(
            Guid patientId, CancellationToken ct = default);

        Task<IReadOnlyList<Appointment>> GetByDoctorAndDateAsync(
            Guid doctorId, DateOnly date, CancellationToken ct = default);

        Task AddAsync(Appointment appointment, CancellationToken ct = default);

        Task UpdateAsync(Appointment appointment, CancellationToken ct = default);
    }
}
