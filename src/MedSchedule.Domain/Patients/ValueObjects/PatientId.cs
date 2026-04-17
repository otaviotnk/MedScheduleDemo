using MedSchedule.Domain.Shared;

namespace MedSchedule.Domain.Patients.ValueObjects
{
    public sealed class PatientId : ValueObject
    {
        public Guid Value { get; }

        private PatientId(Guid value) => Value = value;

        public static PatientId New() => new(Guid.NewGuid());

        public static PatientId From(Guid value)
        {
            if (value == Guid.Empty)
                throw new DomainException("PatientId não pode ser vazio.");

            return new(value);
        }

        protected override IEnumerable<object?> GetValueComponents()
        {
            yield return Value;
        }

        public override string ToString() => Value.ToString();
    }
}
