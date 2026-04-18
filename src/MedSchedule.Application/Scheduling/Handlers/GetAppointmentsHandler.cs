using MedSchedule.Application.Scheduling.Queries;
using MedSchedule.Domain.Scheduling.Repositories;

namespace MedSchedule.Application.Scheduling.Handlers
{
    public sealed class GetAppointmentsHandler(IAppointmentRepository repository)
    {
        public async Task<IReadOnlyList<AppointmentResponse>> Handle(GetAppointmentsQuery query, CancellationToken ct)
        {
            var appointments = await repository.GetAsync(query.Claims, ct);

            return [.. appointments.Select(p => new AppointmentResponse(
                p.Id.Value,
                p.PatientId.Value,
                p.Patient.Name,
                p.DoctorId.Value,
                p.Doctor.FullName,
                p.TimeSlot.Start,
                p.TimeSlot.End,
                p.Status,
                p.CancellationReason?.Code,
                p.CreatedAt
            ))];
        }
    }
}
