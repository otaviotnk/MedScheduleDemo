namespace MedSchedule.Domain.Shared
{
    public abstract class ValueObject
    {
        protected abstract IEnumerable<object?> GetValueComponents();
        public override bool Equals(object? obj)
        {
            if (obj is null || obj.GetType() != GetType()) return false;
            return ((ValueObject)obj).GetValueComponents()
                .SequenceEqual(GetValueComponents());
        }
        public override int GetHashCode() =>
        GetValueComponents()
            .Aggregate(0, (hash, component) =>
                HashCode.Combine(hash, component?.GetHashCode() ?? 0));

        public static bool operator ==(ValueObject? left, ValueObject? right) =>
            left?.Equals(right) ?? right is null;

        public static bool operator !=(ValueObject? left, ValueObject? right) =>
            !(left == right);
    }
}
