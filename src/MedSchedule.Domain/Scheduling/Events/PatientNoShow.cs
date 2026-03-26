using MedSchedule.Domain.Shared;

namespace MedSchedule.Domain.Scheduling.Events
{
    public sealed record PatientNoShow(
    Guid EventId,
    DateTimeOffset OccurredOn,
    Guid AppointmentId,
    Guid PatientId,
    Guid DoctorId
) : IDomainEvent
    {
        public static PatientNoShow Create(
            Guid appointmentId,
            Guid patientId,
            Guid doctorId) => new(Guid.NewGuid(), DateTimeOffset.UtcNow, appointmentId, patientId, doctorId);
    }
}
