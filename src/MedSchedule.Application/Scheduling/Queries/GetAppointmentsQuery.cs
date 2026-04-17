using System.Security.Claims;

namespace MedSchedule.Application.Scheduling.Queries
{
    public record GetAppointmentsQuery(ClaimsPrincipal Claims);
}
