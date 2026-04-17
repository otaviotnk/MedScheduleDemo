using MedSchedule.Application.Doctors.Queries;
using MedSchedule.Application.Scheduling.Commands;
using Microsoft.AspNetCore.Authorization;
using Wolverine;
using Wolverine.Http;

namespace MedSchedule.Api.Endpoints
{
    public class DoctorEndpoints
    {
        private const string Base = "/doctors";

        [WolverineGet(Base)]
        public static async Task<IResult> GetActives(IMessageBus bus, HttpContext httpContext)
        {
            var result = await bus.InvokeAsync<IReadOnlyList<DoctorResponse>>(new GetDoctorsQuery(httpContext.User));
            return Results.Ok(result);
        }

        [WolverineGet(Base + "/all")]
        public static async Task<IResult> GetAll(IMessageBus bus, HttpContext httpContext)
        {
            var result = await bus.InvokeAsync<IReadOnlyList<DoctorResponse>>(new GetDoctorsQuery(httpContext.User, ActiveOnly: false));
            return Results.Ok(result);
        }

        [Authorize]
        [WolverinePost(Base)]
        public static async Task<ScheduleAppointmentResult> Schedule(ScheduleAppointmentCommand command, IMessageBus bus)
        {
            return await bus.InvokeAsync<ScheduleAppointmentResult>(command);
        }
    }
}
