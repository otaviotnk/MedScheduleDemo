using MedSchedule.Domain.Scheduling.Aggregates;
using MedSchedule.Domain.Scheduling.Repositories;
using MedSchedule.Domain.Scheduling.ValueObjects;
using Microsoft.EntityFrameworkCore;

namespace MedSchedule.Infrastructure.Persistence.Repositories
{
    public sealed class AppointmentRepository(MedScheduleDbContext context)
    : IAppointmentRepository
    {
        public async Task<Appointment?> GetByIdAsync(
            AppointmentId id, CancellationToken ct = default) =>
            await context.Appointments
                .FirstOrDefaultAsync(a => a.Id == id, ct);

        public async Task<IReadOnlyList<Appointment>> GetByPatientAsync(
            Guid patientId, CancellationToken ct = default) =>
            await context.Appointments
                .Where(a => a.PatientId == patientId)
                .OrderByDescending(a => a.CreatedAt)
                .ToListAsync(ct);

        public async Task<IReadOnlyList<Appointment>> GetByDoctorAndDateAsync(
            Guid doctorId, DateOnly date, CancellationToken ct = default)
        {
            var start = date.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
            var end = date.ToDateTime(TimeOnly.MaxValue, DateTimeKind.Utc);

            return await context.Appointments
                .Where(a => a.DoctorId == doctorId
                    && a.TimeSlot.Start >= start
                    && a.TimeSlot.Start <= end)
                .OrderBy(a => a.TimeSlot.Start)
                .ToListAsync(ct);
        }

        public async Task AddAsync(Appointment appointment, CancellationToken ct = default) =>
            await context.Appointments.AddAsync(appointment, ct);

        public Task UpdateAsync(Appointment appointment, CancellationToken ct = default)
        {
            context.Appointments.Update(appointment);
            return Task.CompletedTask;
        }
    }
}
