using MedSchedule.Domain.Doctors.ValueObjects;
using MedSchedule.Domain.Patients.ValueObjects;
using MedSchedule.Domain.Scheduling.Aggregates;
using MedSchedule.Domain.Scheduling.Repositories;
using MedSchedule.Domain.Scheduling.ValueObjects;
using MedSchedule.Infrastructure.Identity;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace MedSchedule.Infrastructure.Persistence.Repositories
{
    public sealed class AppointmentRepository(MedScheduleDbContext context)
    : IAppointmentRepository
    {
        public async Task<IReadOnlyList<Appointment>> GetAsync(
            ClaimsPrincipal claims, CancellationToken ct = default)
        {
            if (claims.IsInRole(AppRoles.Admin))
                return await context.Appointments
                    .Include(p => p.Doctor)
                    .Include(p => p.Patient)
                    .ToListAsync(ct);

            if (claims.IsInRole(AppRoles.Doctor))
            {
                var doctorIdClaim = claims.FindFirstValue("user_id");
                if (!Guid.TryParse(doctorIdClaim, out var doctorId))
                    return [];

                var doctorEntityId = DoctorId.From(doctorId);

                return await context.Appointments
                    .Include(p => p.Doctor)
                    .Include(p => p.Patient)
                    .Where(a => a.DoctorId == doctorEntityId)
                    .ToListAsync(ct);
            }

            return [];
        }

        public async Task<Appointment?> GetByIdAsync(
            AppointmentId id, CancellationToken ct = default) =>
            await context.Appointments
                .Include(p => p.Doctor)
                .Include(p => p.Patient)
                    .ThenInclude(p=> p.Guardian)
                .Include(p => p.Patient)
                    .ThenInclude(p => p.Breed)
                .FirstOrDefaultAsync(a => a.Id == id, ct);

        public async Task<IReadOnlyList<Appointment>> GetByPatientAsync(
            Guid patientId, CancellationToken ct = default)
        {
            var patientEntityId = PatientId.From(patientId);

            return await context.Appointments
                .Where(a => a.PatientId == patientEntityId)
                .OrderByDescending(a => a.CreatedAt)
                .ToListAsync(ct);
        }

        public async Task<IReadOnlyList<Appointment>> GetByDoctorAndDateAsync(
            Guid doctorId, DateOnly date, CancellationToken ct = default)
        {
            var start = date.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
            var end = date.ToDateTime(TimeOnly.MaxValue, DateTimeKind.Utc);

            var doctorEntityId = DoctorId.From(doctorId);

            return await context.Appointments
                .Where(a => a.DoctorId == doctorEntityId
                    && a.TimeSlot.Start >= start
                    && a.TimeSlot.Start <= end)
                .OrderBy(a => a.TimeSlot.Start)
                .ToListAsync(ct);
        }

        public async Task AddAsync(Appointment appointment, CancellationToken ct = default)
        {
            await context.Appointments.AddAsync(appointment, ct);
        }

        public Task UpdateAsync(Appointment appointment, CancellationToken ct = default)
        {
            context.Appointments.Update(appointment);
            return Task.CompletedTask;
        }
    }
}
