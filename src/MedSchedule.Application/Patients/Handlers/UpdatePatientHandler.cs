using MedSchedule.Application.Patients.Commands;
using MedSchedule.Domain.Patients.Repositories;
using MedSchedule.Domain.Patients.ValueObjects;
using MedSchedule.Domain.Shared;

namespace MedSchedule.Application.Patients.Handlers
{
    public sealed class UpdatePatientHandler(IPatientRepository patientRepository)
    {
        public async Task Handle(UpdatePatientCommand command, CancellationToken ct = default)
        {
            var patientId = PatientId.From(command.Id);
            var patient = await patientRepository.GetByIdAsync(patientId, ct);

            if (patient == null)
            {
                throw new DomainException("Paciente não encontrado.");
            }

            patient.UpdateInfo(command.Name, command.BirthDate, command.Observations, command.BreedId, command.GuardianId, command.Species);
            await patientRepository.UpdateAsync(patient, ct);
        }
    }
}
