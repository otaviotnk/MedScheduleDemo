using MedSchedule.Domain.Scheduling.ValueObjects;
using MedSchedule.Domain.Shared;

namespace MedSchedule.Domain.Scheduling.Events
{
    public sealed record AppointmentScheduled(
    Guid EventId,
    DateTimeOffset OccurredOn,
    Guid AppointmentId,
    Guid PatientId,
    Guid DoctorId,
    TimeSlot TimeSlot
) : IDomainEvent
    {
        public static AppointmentScheduled Create(
            Guid appointmentId,
            Guid patientId,
            Guid doctorId,
            TimeSlot timeSlot) => new(Guid.NewGuid(), DateTimeOffset.UtcNow, appointmentId, patientId, doctorId, timeSlot);
    }
}
