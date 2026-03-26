namespace MedSchedule.Domain.Shared
{
    public interface IDomainEvent
    {
        Guid EventId { get; }
        DateTimeOffset OccurredOn { get; }
    }

}
