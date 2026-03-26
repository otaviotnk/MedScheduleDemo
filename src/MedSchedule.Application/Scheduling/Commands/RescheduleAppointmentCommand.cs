namespace MedSchedule.Application.Scheduling.Commands
{
    public sealed record RescheduleAppointmentCommand(
    Guid AppointmentId,
    DateTimeOffset NewStart,
    DateTimeOffset NewEnd
);
}
