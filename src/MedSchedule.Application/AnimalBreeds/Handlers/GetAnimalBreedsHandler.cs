using MedSchedule.Application.AnimalBreeds.Queries;
using MedSchedule.Domain.AnimalBreeds.Repositories;

namespace MedSchedule.Application.AnimalBreeds.Handlers
{
    public sealed class GetAnimalBreedsHandler(IAnimalBreedRepository animalBreedRepository)
    {
        public async Task<IReadOnlyList<AnimalBreedResponse>> Handle(GetAnimalBreedsQuery query, CancellationToken ct)
        {
            var animalBreeds = await animalBreedRepository.GetAsync(ct);
            return [.. animalBreeds.Select(ab => new AnimalBreedResponse(ab.Id, ab.Description))];
        }
    }
}
