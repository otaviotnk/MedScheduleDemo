using MedSchedule.Domain.Scheduling.Aggregates;
using MedSchedule.Domain.Scheduling.Repositories;
using Microsoft.EntityFrameworkCore;

namespace MedSchedule.Infrastructure.Persistence.Repositories
{
    public sealed class DoctorScheduleRepository(MedScheduleDbContext context)
    : IDoctorScheduleRepository
    {
        public async Task<DoctorSchedule?> GetByDoctorIdAsync(
            Guid doctorId, CancellationToken ct = default) =>
            await context.DoctorSchedules
                .FirstOrDefaultAsync(s => s.DoctorId == doctorId, ct);

        public async Task AddAsync(DoctorSchedule schedule, CancellationToken ct = default) =>
            await context.DoctorSchedules.AddAsync(schedule, ct);

        public Task UpdateAsync(DoctorSchedule schedule, CancellationToken ct = default)
        {
            context.DoctorSchedules.Update(schedule);
            return Task.CompletedTask;
        }
    }
}
