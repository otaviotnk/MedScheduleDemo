using MedSchedule.Domain.AnimalBreeds.ValueObjects;
using MedSchedule.Domain.Shared;

namespace MedSchedule.Domain.AnimalBreeds.Aggregates
{
    public sealed class AnimalBreed : Entity<AnimalBreedId>
    {
        public string Description { get; private set; } = default!;

        public AnimalBreed() { }

        public static AnimalBreed SetDescription(string description)
        {
            return new AnimalBreed { Description = description };
        }
    }
}
