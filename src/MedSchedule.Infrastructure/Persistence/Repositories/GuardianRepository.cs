using MedSchedule.Domain.Guardians.Aggregates;
using MedSchedule.Domain.Guardians.Repositories;
using MedSchedule.Domain.Guardians.ValueObjects;
using Microsoft.EntityFrameworkCore;

namespace MedSchedule.Infrastructure.Persistence.Repositories
{
    public sealed class GuardianRepository(MedScheduleDbContext context) : IGuardianRepository
    {
        public async Task AddAsync(Guardian guardian, CancellationToken ct = default)
        {
            await context.Guardians.AddAsync(guardian, ct);
        }

        public async Task<IReadOnlyList<Guardian>> GetAsync(CancellationToken ct = default)
        {
            return await context.Guardians.ToListAsync(ct);
        }

        public async Task<Guardian?> GetByIdAsync(GuardianId id, CancellationToken ct = default)
        {
            return await context.Guardians
                .Include(g => g.Patients)
                .FirstOrDefaultAsync(g => g.Id == id, ct);
        }

        public Task UpdateAsync(Guardian guardian, CancellationToken ct = default)
        {
            context.Guardians.Update(guardian);
            return Task.CompletedTask;
        }
    }
}
