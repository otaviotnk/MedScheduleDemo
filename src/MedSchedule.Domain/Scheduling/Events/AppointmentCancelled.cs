using MedSchedule.Domain.Scheduling.ValueObjects;
using MedSchedule.Domain.Shared;

namespace MedSchedule.Domain.Scheduling.Events
{
    public sealed record AppointmentCancelled(
    Guid EventId,
    DateTimeOffset OccurredOn,
    Guid AppointmentId,
    Guid PatientId,
    CancellationReason Reason,
    bool IsLateCancellation
) : IDomainEvent
    {
        public static AppointmentCancelled Create(
            Guid appointmentId,
            Guid patientId,
            CancellationReason reason,
            bool isLateCancellation) =>
            new(Guid.NewGuid(), DateTimeOffset.UtcNow, appointmentId, patientId, reason, isLateCancellation);
    }
}
