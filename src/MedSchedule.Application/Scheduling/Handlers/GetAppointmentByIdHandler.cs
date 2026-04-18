using MedSchedule.Application.Patients.Queries;
using MedSchedule.Application.Scheduling.Queries;
using MedSchedule.Domain.Scheduling.Repositories;
using MedSchedule.Domain.Scheduling.ValueObjects;

namespace MedSchedule.Application.Scheduling.Handlers
{
    public sealed class GetAppointmentByIdHandler(IAppointmentRepository repository)
    {
        public async Task<AppointmentByIdResponse?> Handle(GetAppointmentByIdQuery query, CancellationToken ct)
        {
            var id = AppointmentId.From(query.AppointmentId);
            var appointment = await repository.GetByIdAsync(id, ct);

            if (appointment is null) return null;

            return new AppointmentByIdResponse(
                appointment.Id.Value,
                appointment.PatientId.Value,
                appointment.Patient.Name,
                new PatientResponse(
                    appointment.PatientId.Value,
                    appointment.Patient.Name,
                    appointment.Patient.BirthDate,
                    appointment.Patient.Breed.Description,
                    new GuardianResponse(
                        appointment.Patient.Guardian.Id.Value,
                        appointment.Patient.Guardian.FullName,
                        appointment.Patient.Guardian.CPF.Value,
                        appointment.Patient.Guardian.Email.Value,
                        appointment.Patient.Guardian.Cellphone.Value
                    ),
                    appointment.Patient.Species
                ),
                appointment.DoctorId.Value,
                appointment.Doctor.FullName,
                appointment.TimeSlot.Start,
                appointment.TimeSlot.End,
                appointment.Status,
                appointment.CancellationReason?.Code,
                appointment.CreatedAt
            );
        }
    }
}
