using MedSchedule.Application.Doctors.Queries;
using MedSchedule.Domain.Doctors.Aggregates;
using MedSchedule.Domain.Doctors.Repositories;

namespace MedSchedule.Application.Doctors.Handlers
{
    public sealed class GetDoctorsHandler(IDoctorRepository doctorRepository)
    {
        public async Task<IReadOnlyList<DoctorResponse>> Handle(GetDoctorsQuery query, CancellationToken ct)
        {
            IReadOnlyList<Doctor> doctors;

            if (query.ActiveOnly)
            {
                doctors = await doctorRepository.GetActiveAsync(query.Claims, ct);
            }
            else
            {
                doctors = await doctorRepository.GetAsync(query.Claims, ct);
            }

            return [.. doctors.Select(d => new DoctorResponse(
                d.Id.Value,
                d.FullName,
                d.Cellphone.Value,
                d.Email.Value,
                d.CRM.Value,
                d.Status
            ))];
        }
    }
}
