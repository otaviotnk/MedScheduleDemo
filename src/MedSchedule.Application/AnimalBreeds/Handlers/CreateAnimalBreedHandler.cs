using MedSchedule.Application.AnimalBreeds.Commands;
using MedSchedule.Domain.AnimalBreeds.Aggregates;
using MedSchedule.Domain.AnimalBreeds.Repositories;

namespace MedSchedule.Application.AnimalBreeds.Handlers
{
    public sealed class CreateAnimalBreedHandler(IAnimalBreedRepository animalBreedRepository)
    {
        public async Task Handle(CreateAnimalBreedCommand command, CancellationToken ct = default)
        {
            var existingAnimalBreed = await animalBreedRepository.ExistsAsync(command.Description, ct);

            if (!existingAnimalBreed)
            {
                var animalBreed = AnimalBreed.SetDescription(command.Description);
                await animalBreedRepository.AddAsync(animalBreed, ct);
            }

            return;
        }
    }
}
