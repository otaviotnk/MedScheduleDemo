using MedSchedule.Application.Scheduling.Queries;
using MedSchedule.Domain.Scheduling.Repositories;
using MedSchedule.Domain.Scheduling.ValueObjects;

namespace MedSchedule.Application.Scheduling.Handlers
{
    public sealed class GetAppointmentByIdHandler(IAppointmentRepository repository)
    {
        public async Task<AppointmentResponse?> Handle(
            GetAppointmentByIdQuery query, CancellationToken ct)
        {
            var id = AppointmentId.From(query.AppointmentId);
            var appointment = await repository.GetByIdAsync(id, ct);

            if (appointment is null) return null;

            return new AppointmentResponse(
                appointment.Id.Value,
                appointment.PatientId,
                appointment.DoctorId,
                appointment.TimeSlot.Start,
                appointment.TimeSlot.End,
                appointment.Status.ToString(),
                appointment.CancellationReason?.Code,
                appointment.CreatedAt
            );
        }
    }
}
