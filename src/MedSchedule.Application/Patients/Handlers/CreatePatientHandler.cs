using MedSchedule.Application.Patients.Commands;
using MedSchedule.Domain.Patients.Aggregates;
using MedSchedule.Domain.Patients.Repositories;

namespace MedSchedule.Application.Patients.Handlers
{
    public sealed class CreatePatientHandler(IPatientRepository patientRepository)
    {
        public async Task Handle(CreatePatientCommand command, CancellationToken ct = default)
        {
            var patient = Patient.Create(
                command.Name,
                command.BirthDate,
                command.Observations,
                command.BreedId,
                command.Species,
                command.Guardian.Name,
                command.Guardian.CPF
                );

            await patientRepository.AddAsync(patient, ct);
        }
    }
}
