using MedSchedule.Application.Scheduling.Commands;
using MedSchedule.Domain.Scheduling.Repositories;
using MedSchedule.Domain.Scheduling.ValueObjects;
using MedSchedule.Domain.Shared;

namespace MedSchedule.Application.Scheduling.Handlers
{
    public sealed class RescheduleAppointmentHandler(
    IAppointmentRepository appointmentRepository,
    IDoctorScheduleRepository doctorScheduleRepository)
    {
        public async Task Handle(RescheduleAppointmentCommand command, CancellationToken ct)
        {
            var id = AppointmentId.From(command.AppointmentId);

            var appointment = await appointmentRepository.GetByIdAsync(id, ct)
                ?? throw new InvalidOperationException(
                    $"Agendamento {command.AppointmentId} não encontrado.");

            var newSlot = TimeSlot.Create(command.NewStart, command.NewEnd);

            var doctorSchedule = await doctorScheduleRepository
                .GetByDoctorIdAsync(appointment.DoctorId.Value, ct)
                ?? throw new InvalidOperationException("Agenda do médico não encontrada.");

            if (!doctorSchedule.IsAvailable(newSlot))
                throw new DomainException($"O horário {newSlot} não está disponível.");

            var oldSlot = appointment.TimeSlot;

            appointment.Reschedule(newSlot, DateTimeOffset.UtcNow);

            // Troca atômica na agenda do médico
            doctorSchedule.ReleaseSlot(oldSlot);
            doctorSchedule.ReserveSlot(newSlot, appointment.Id.Value);

            await appointmentRepository.UpdateAsync(appointment, ct);
            await doctorScheduleRepository.UpdateAsync(doctorSchedule, ct);
        }
    }
}
