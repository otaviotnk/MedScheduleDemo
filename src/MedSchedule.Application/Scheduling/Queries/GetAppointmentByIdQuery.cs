namespace MedSchedule.Application.Scheduling.Queries
{
    public sealed record GetAppointmentByIdQuery(Guid AppointmentId);

    public sealed record AppointmentResponse(
        Guid Id,
        Guid PatientId,
        Guid DoctorId,
        DateTimeOffset Start,
        DateTimeOffset End,
        string Status,
        string? CancellationReason,
        DateTimeOffset CreatedAt
    );
}
