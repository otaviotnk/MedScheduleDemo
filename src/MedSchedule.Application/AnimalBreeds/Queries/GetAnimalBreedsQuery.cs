using MedSchedule.Domain.AnimalBreeds.ValueObjects;

namespace MedSchedule.Application.AnimalBreeds.Queries
{
    public record GetAnimalBreedsQuery();

    public sealed record AnimalBreedResponse(AnimalBreedId Id, string Description);
}
