using MedSchedule.Domain.AnimalBreeds.Aggregates;
using MedSchedule.Domain.AnimalBreeds.ValueObjects;

namespace MedSchedule.Domain.AnimalBreeds.Repositories
{
    public interface IAnimalBreedRepository
    {
        Task<IReadOnlyList<AnimalBreed>> GetAsync(CancellationToken ct = default);
        Task<AnimalBreed?> GetByIdAsync(AnimalBreedId id, CancellationToken ct = default);
        Task<bool> ExistsAsync(string description, CancellationToken ct = default);
        Task AddAsync(AnimalBreed breed, CancellationToken ct = default);
        Task UpdateAsync(AnimalBreed breed, CancellationToken ct = default);
    }
}
