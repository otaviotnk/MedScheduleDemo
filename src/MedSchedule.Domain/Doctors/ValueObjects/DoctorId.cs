using MedSchedule.Domain.Shared;

namespace MedSchedule.Domain.Doctors.ValueObjects
{
    public sealed class DoctorId : ValueObject
    {
        public Guid Value { get; }

        private DoctorId(Guid value) => Value = value;
        public static DoctorId New() => new(Guid.NewGuid());

        public static DoctorId From(Guid value)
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
