using MedSchedule.Application.Patients.Queries;
using MedSchedule.Domain.Patients.Repositories;
using MedSchedule.Domain.Patients.ValueObjects;

namespace MedSchedule.Application.Patients.Handlers
{
    public sealed class GetPatientByIdHandler(IPatientRepository patientRepository)
    {
        public async Task<PatientResponse?> Handle(GetPatientByIdQuery query, CancellationToken ct = default)
        {
            var id = PatientId.From(query.Id);
            var patient = await patientRepository.GetByIdAsync(id, ct);

            if (patient is null) return null;

            return new PatientResponse(
                patient.Id.Value,
                patient.Name,
                patient.BirthDate,
                patient.Breed.Description,
                new GuardianResponse(
                    patient.Guardian.Id.Value,
                    patient.Guardian.FullName,
                    patient.Guardian.CPF.Value,
                    patient.Guardian.Email is null ? null : patient.Guardian.Email.Value,
                    patient.Guardian.Cellphone is null ? null : patient.Guardian.Cellphone.Value),
                patient.Species);
        }
    }
}
