using MedSchedule.Domain.Shared;

namespace MedSchedule.Domain.Scheduling.ValueObjects
{
    public sealed class AppointmentId : ValueObject
    {
        public Guid Value { get; }

        private AppointmentId(Guid value) => Value = value;

        public static AppointmentId New() => new(Guid.NewGuid());

        public static AppointmentId From(Guid value)
        {
            if (value == Guid.Empty)
                throw new DomainException("AppointmentId não pode ser vazio.");

            return new(value);
        }

        protected override IEnumerable<object?> GetValueComponents()
        {
            yield return Value;
        }

        public override string ToString() => Value.ToString();
    }
}
