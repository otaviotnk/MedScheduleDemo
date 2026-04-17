namespace MedSchedule.Domain.Shared
{
    public sealed class EntityId : ValueObject
    {
        public Guid Value { get; }

        private EntityId(Guid value) => Value = value;
        public static EntityId New() => new(Guid.NewGuid());

        public static EntityId From(Guid value)
        {
            if (value == Guid.Empty)
                throw new DomainException($"{nameof(EntityId)} não pode ser vazio.");

            return new(value);
        }

        protected override IEnumerable<object?> GetValueComponents()
        {
            yield return Value;
        }

        public override string ToString() => Value.ToString();

    }
}
