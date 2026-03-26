using MedSchedule.Application.Scheduling.Commands;
using MedSchedule.Domain.Scheduling.Aggregates;
using MedSchedule.Domain.Scheduling.Repositories;
using MedSchedule.Domain.Scheduling.ValueObjects;
using MedSchedule.Domain.Shared;

namespace MedSchedule.Application.Scheduling.Handlers;

/// <summary>
/// Wolverine descobre esse handler por convenção:
/// qualquer classe com um método Handle(TCommand) é automaticamente registrada.
/// Sem herança, sem interface — só o método.
/// <summary>
/// 
public sealed class ScheduleAppointmentHandler(
    IAppointmentRepository appointmentRepository,
    IDoctorScheduleRepository doctorScheduleRepository)
{
    public async Task<ScheduleAppointmentResult> Handle(ScheduleAppointmentCommand command, CancellationToken ct)
    {
        var doctorSchedule = await doctorScheduleRepository
            .GetByDoctorIdAsync(command.DoctorId, ct)
            ?? throw new InvalidOperationException(
                $"Agenda não encontrada para o médico {command.DoctorId}.");

        var timeSlot = TimeSlot.Create(command.Start, command.End);

        if (!doctorSchedule.IsAvailable(timeSlot))
            throw new DomainException($"O horário {timeSlot} não está disponível.");

        var now = DateTimeOffset.UtcNow;
        var appointment = Appointment.Schedule(
            command.PatientId, command.DoctorId, timeSlot, now);

        doctorSchedule.ReserveSlot(timeSlot, appointment.Id.Value);

        await appointmentRepository.AddAsync(appointment, ct);
        await doctorScheduleRepository.UpdateAsync(doctorSchedule, ct);

        return new ScheduleAppointmentResult(appointment.Id.Value);
    }
}