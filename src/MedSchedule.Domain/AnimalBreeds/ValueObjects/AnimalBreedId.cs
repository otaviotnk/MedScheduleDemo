using MedSchedule.Domain.Shared;

namespace MedSchedule.Domain.AnimalBreeds.ValueObjects
{
    public sealed class AnimalBreedId : ValueObject
    {
        public Guid Value { get; }

        private AnimalBreedId(Guid value) => Value = value;
        public static AnimalBreedId New() => new(Guid.NewGuid());

        public static AnimalBreedId From(Guid value)
        {
            if (value == Guid.Empty)
                throw new DomainException("AnimalBreedId não pode ser vazio.");

            return new(value);
        }

        protected override IEnumerable<object?> GetValueComponents()
        {
            yield return Value;
        }

        public override string ToString() => Value.ToString();

    }
}
