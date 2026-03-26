namespace MedSchedule.Application.Scheduling.Commands
{
    public sealed record CancelAppointmentCommand(
    Guid AppointmentId,
    string CancellationReasonCode
);
}
