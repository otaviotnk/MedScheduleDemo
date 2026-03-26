using MedSchedule.Domain.Scheduling.ValueObjects;
using MedSchedule.Domain.Shared;

namespace MedSchedule.Domain.Scheduling.Events
{
    public sealed record AppointmentRescheduled(
    Guid EventId,
    DateTimeOffset OccurredOn,
    Guid AppointmentId,
    TimeSlot OldTimeSlot,
    TimeSlot NewTimeSlot
) : IDomainEvent
    {
        public static AppointmentRescheduled Create(
            Guid appointmentId,
            TimeSlot oldSlot,
            TimeSlot newSlot) => new(Guid.NewGuid(), DateTimeOffset.UtcNow, appointmentId, oldSlot, newSlot);
    }
}
