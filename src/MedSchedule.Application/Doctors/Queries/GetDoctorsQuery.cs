using MedSchedule.Domain.Doctors.ValueObjects;
using System.Security.Claims;

namespace MedSchedule.Application.Doctors.Queries
{
    public record GetDoctorsQuery(ClaimsPrincipal Claims, bool ActiveOnly = true);

    public record DoctorResponse(Guid Id, string FullName, string Cellphone, string Email, string CRM, DoctorStatus Status);
}
