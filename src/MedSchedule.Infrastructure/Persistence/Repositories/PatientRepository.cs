using MedSchedule.Domain.Patients.Aggregates;
using MedSchedule.Domain.Patients.Repositories;
using MedSchedule.Domain.Patients.ValueObjects;
using Microsoft.EntityFrameworkCore;

namespace MedSchedule.Infrastructure.Persistence.Repositories
{
    public sealed class PatientRepository(MedScheduleDbContext context) : IPatientRepository
    {       
        public Task AddAsync(Patient patient, CancellationToken ct = default)
        {
            throw new NotImplementedException();
        }

        public Task DeleteAsync(PatientId id, CancellationToken ct = default)
        {
            throw new NotImplementedException();
        }

        public async Task<IReadOnlyList<Patient>> GetAsync(CancellationToken ct = default)
        {
            return await context.Patients
                .Include(p => p.Breed)
                .Include(p => p.Guardian)
                .ToListAsync();
        }

        public async Task<Patient?> GetByIdAsync(PatientId id, CancellationToken ct = default)
        {
            return await context.Patients
                .Include(p => p.Breed)
                .Include(p => p.Guardian)
                .Where(p => p.Id == id).FirstOrDefaultAsync();
        }

        public Task UpdateAsync(Patient patient, CancellationToken ct = default)
        {
            throw new NotImplementedException();
        }
    }
}
