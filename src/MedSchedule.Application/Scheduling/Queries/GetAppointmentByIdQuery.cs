using MedSchedule.Application.Patients.Queries;
using MedSchedule.Domain.Scheduling.ValueObjects;

namespace MedSchedule.Application.Scheduling.Queries
{
    public sealed record GetAppointmentByIdQuery(Guid AppointmentId);

    public sealed record AppointmentByIdResponse(
        Guid Id,
        Guid PatientId,
        string PatientName,
        PatientResponse PatientResponse,
        Guid DoctorId,
        string DoctorName,
        DateTimeOffset Start,
        DateTimeOffset End,
        AppointmentStatus Status,
        string? CancellationReason,
        DateTimeOffset CreatedAt
    );    
}
