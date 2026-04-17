using MedSchedule.Domain.Doctors.Aggregates;
using MedSchedule.Domain.Doctors.Repositories;
using MedSchedule.Domain.Doctors.ValueObjects;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace MedSchedule.Infrastructure.Persistence.Repositories
{
    public sealed class DoctorRepository(MedScheduleDbContext context) : IDoctorRepository
    {
        public async Task<IReadOnlyList<Doctor>> GetAsync(ClaimsPrincipal claims, CancellationToken ct = default)
        {
            return await context.Doctors.ToListAsync(ct);
        }

        public async Task<IReadOnlyList<Doctor>> GetActiveAsync(ClaimsPrincipal claims, CancellationToken ct = default)
        {
            return await context.Doctors.Where(d => d.Status == DoctorStatus.Active).ToListAsync(ct);
        }

        public async Task<Doctor?> GetByIdAsync(DoctorId id, CancellationToken ct = default)
        {
            return await context.Doctors.FirstOrDefaultAsync(a => a.Id == id, ct);
        }

        public async Task<Doctor?> GetByUserIdAsync(string userId, CancellationToken ct = default)
        {
            return await context.Doctors.FirstOrDefaultAsync(d => d.UserId.Value == userId, ct);
        }

        public async Task AddAsync(Doctor doctor, CancellationToken ct = default)
        {
            await context.Doctors.AddAsync(doctor, ct);
        }

        public Task UpdateAsync(Doctor doctor, CancellationToken ct = default)
        {
            context.Doctors.Update(doctor);
            return Task.CompletedTask;
        }
    }
}
