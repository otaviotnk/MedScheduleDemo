using MedSchedule.Domain.Shared;

namespace MedSchedule.Domain.Guardians.ValueObjects
{
    public sealed class GuardianId : ValueObject
    {
        public Guid Value { get; }

        private GuardianId(Guid value) => Value = value;

        public static GuardianId New() => new(Guid.NewGuid());

        public static GuardianId From(Guid value)
        {
            if (value == Guid.Empty)
                throw new DomainException("GuardianId não pode ser vazio.");

            return new(value);
        }

        protected override IEnumerable<object?> GetValueComponents()
        {
            yield return Value;
        }

        public override string ToString() => Value.ToString();
    }
}
