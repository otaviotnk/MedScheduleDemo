using MedSchedule.Application.Scheduling.Commands;
using MedSchedule.Domain.Scheduling.Repositories;
using MedSchedule.Domain.Scheduling.ValueObjects;

namespace MedSchedule.Application.Scheduling.Handlers
{
    public sealed class CancelAppointmentHandler(
    IAppointmentRepository appointmentRepository,
    IDoctorScheduleRepository doctorScheduleRepository)
    {
        public async Task Handle(CancelAppointmentCommand command, CancellationToken ct)
        {
            var id = AppointmentId.From(command.AppointmentId);

            var appointment = await appointmentRepository.GetByIdAsync(id, ct)
                ?? throw new InvalidOperationException(
                    $"Agendamento {command.AppointmentId} não encontrado.");

            var reason = CancellationReason.FromCode(command.CancellationReasonCode);

            appointment.Cancel(reason, DateTimeOffset.UtcNow);

            var doctorSchedule = await doctorScheduleRepository
                .GetByDoctorIdAsync(appointment.DoctorId.Value, ct);

            doctorSchedule?.ReleaseSlot(appointment.TimeSlot);

            await appointmentRepository.UpdateAsync(appointment, ct);

            if (doctorSchedule is not null)
                await doctorScheduleRepository.UpdateAsync(doctorSchedule, ct);
        }
    }
}
