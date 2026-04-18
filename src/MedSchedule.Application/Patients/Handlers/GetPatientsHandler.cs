using MedSchedule.Application.Patients.Queries;
using MedSchedule.Domain.Patients.Repositories;

namespace MedSchedule.Application.Patients.Handlers
{
    public sealed class GetPatientsHandler(IPatientRepository patientRepository)
    {
        public async Task<IReadOnlyList<PatientResponse>> Handle(GetPatientsQuery query, CancellationToken ct = default)
        {
            var patients = await patientRepository.GetAsync(ct);
            return [.. patients.Select(p => new PatientResponse(
                p.Id.Value,
                p.Name,
                p.BirthDate,
                p.Breed.Description,
                new GuardianResponse(
                    p.Guardian.Id.Value,
                    p.Guardian.FullName,
                    p.Guardian.CPF.Value,
                    p.Guardian.Email is null ? null : p.Guardian.Email.Value,
                    p.Guardian.Cellphone is null ? null : p.Guardian.Cellphone.Value),
                p.Species))];
        }
    }

}
