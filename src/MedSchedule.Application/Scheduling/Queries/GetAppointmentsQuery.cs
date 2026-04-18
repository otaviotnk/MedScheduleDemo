using MedSchedule.Domain.Scheduling.ValueObjects;
using System.Security.Claims;

namespace MedSchedule.Application.Scheduling.Queries
{
    public record GetAppointmentsQuery(ClaimsPrincipal Claims);

    public sealed record AppointmentResponse(
        Guid Id,
        Guid PatientId,
        string PatientName,
        Guid DoctorId,
        string DoctorName,
        DateTimeOffset Start,
        DateTimeOffset End,
        AppointmentStatus Status,
        string? CancellationReason,
        DateTimeOffset CreatedAt
    );
}
