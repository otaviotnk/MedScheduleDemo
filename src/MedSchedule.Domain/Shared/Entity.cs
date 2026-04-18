namespace MedSchedule.Domain.Shared
{
    public abstract class Entity<TId> where TId : notnull
    {
        public TId Id { get; protected set; } = default!;
        public DateTimeOffset CreatedAt { get; protected set; }
        public int? CreatorUserId { get; protected set; }
        public DateTimeOffset? UpdatedAt { get; protected set; }
        public int? UpdaterUserId { get; protected set; }

        private readonly List<IDomainEvent> _domainEvents = [];
        public IReadOnlyList<IDomainEvent> DomainEvents => _domainEvents.AsReadOnly();

        protected void RaiseDomainEvent(IDomainEvent domainEvent)
        {
            _domainEvents.Add(domainEvent);
        }

        public void ClearDomainEvents()
        {
            _domainEvents.Clear();
        }

        public override bool Equals(object? obj)
        {
            if (obj is not Entity<TId> other)
                return false;
            if (ReferenceEquals(this, other))
                return true;
            if (GetType() != other.GetType())
                return false;
            if (Id.Equals(default(TId)) || other.Id.Equals(default(TId)))
                return false;
            return Id.Equals(other.Id);
        }

        public override int GetHashCode() => HashCode.Combine(GetType(), Id);
    }
}
