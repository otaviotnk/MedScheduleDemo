using MedSchedule.Application.Scheduling.Commands;
using MedSchedule.Application.Scheduling.Queries;
using Microsoft.AspNetCore.Authorization;
using Wolverine;
using Wolverine.Http;

namespace MedSchedule.Api.Endpoints
{

    public static class AppointmentEndpoints
    {
        private const string Base = "/appointments";

        [Authorize]
        [WolverineGet(Base)]
        public static async Task<IResult> Get(IMessageBus bus, HttpContext httpContext)
        {
            //É necessário criar o cadastro de Doutores e de Pacientes para poder filtrar os resultados que serão exibidos para cada tipo de usuário.
            //Por exemplo, um paciente só deve ver os seus agendamentos e um médico só deve ver os agendamentos relacionados a ele.
            var result = await bus.InvokeAsync<IReadOnlyList<AppointmentResponse>>(new GetAppointmentsQuery(httpContext.User));
            return Results.Ok(result);
        }

        [Authorize]
        [WolverinePost(Base)]
        public static async Task<ScheduleAppointmentResult> Schedule(ScheduleAppointmentCommand command, IMessageBus bus)
        {
            return await bus.InvokeAsync<ScheduleAppointmentResult>(command);
        }

        [Authorize]
        [WolverineGet(Base + "/{id:guid}")]
        public static async Task<IResult> GetById(Guid id, IMessageBus bus)
        {
            var result = await bus.InvokeAsync<AppointmentByIdResponse?>(new GetAppointmentByIdQuery(id));

            return result is null
                ? Results.NotFound()
                : Results.Ok(result);
        }

        [Authorize]
        [WolverinePost(Base + "/{id:guid}/confirm")]
        public static async Task<IResult> Confirm(Guid id, IMessageBus bus)
        {
            await bus.InvokeAsync(new ConfirmAppointmentCommand(id));
            return Results.NoContent();
        }

        [Authorize]
        [WolverinePost(Base + "/{id:guid}/cancel")]
        public static async Task<IResult> Cancel(Guid id, CancelAppointmentCommand command, IMessageBus bus)
        {
            await bus.InvokeAsync(command with { AppointmentId = id });
            return Results.NoContent();
        }

        [Authorize]
        [WolverinePost(Base + "/{id:guid}/reschedule")]
        public static async Task<IResult> Reschedule(Guid id, RescheduleAppointmentCommand command, IMessageBus bus)
        {
            await bus.InvokeAsync(command with { AppointmentId = id });
            return Results.NoContent();
        }
    }
}
