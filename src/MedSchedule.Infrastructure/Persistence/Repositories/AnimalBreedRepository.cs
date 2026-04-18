using MedSchedule.Domain.AnimalBreeds.Aggregates;
using MedSchedule.Domain.AnimalBreeds.Repositories;
using MedSchedule.Domain.AnimalBreeds.ValueObjects;
using Microsoft.EntityFrameworkCore;

namespace MedSchedule.Infrastructure.Persistence.Repositories
{
    public sealed class AnimalBreedRepository(MedScheduleDbContext context) : IAnimalBreedRepository
    {
        public async Task AddAsync(AnimalBreed breed, CancellationToken ct = default)
        {
            await context.AddAsync(breed, ct);
        }

        public async Task<IReadOnlyList<AnimalBreed>> GetAsync(CancellationToken ct = default)
        {
            return await context.AnimalBreeds.ToListAsync(ct);
        }

        public async Task<bool> ExistsAsync(string description, CancellationToken ct = default)
        {
            return await context.AnimalBreeds.AnyAsync(a => a.Description.Equals(description, StringComparison.CurrentCultureIgnoreCase), ct);
        }

        public Task<AnimalBreed?> GetByIdAsync(AnimalBreedId id, CancellationToken ct = default)
        {
            return context.AnimalBreeds.FirstOrDefaultAsync(a => a.Id == id, ct);
        }

        public Task UpdateAsync(AnimalBreed breed, CancellationToken ct = default)
        {
            context.AnimalBreeds.Update(breed);
            return Task.CompletedTask;
        }
    }
}
