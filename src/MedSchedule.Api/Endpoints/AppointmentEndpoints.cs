using MedSchedule.Application.Scheduling.Commands;
using MedSchedule.Application.Scheduling.Queries;
using Wolverine;
using Wolverine.Http;

namespace MedSchedule.Api.Endpoints
{
    public static class AppointmentEndpoints
    {
        [WolverinePost("/appointments")]
        public static async Task<ScheduleAppointmentResult> Schedule(
            ScheduleAppointmentCommand command,
            IMessageBus bus) =>
            await bus.InvokeAsync<ScheduleAppointmentResult>(command);

        [WolverineGet("/appointments/{id:guid}")]
        public static async Task<IResult> GetById(
            Guid id,
            IMessageBus bus)
        {
            var result = await bus.InvokeAsync<AppointmentResponse?>(
                new GetAppointmentByIdQuery(id));

            return result is null
                ? Results.NotFound()
                : Results.Ok(result);
        }

        [WolverinePost("/appointments/{id:guid}/confirm")]
        public static async Task<IResult> Confirm(
            Guid id,
            IMessageBus bus)
        {
            await bus.InvokeAsync(new ConfirmAppointmentCommand(id));
            return Results.NoContent();
        }

        [WolverinePost("/appointments/{id:guid}/cancel")]
        public static async Task<IResult> Cancel(
            Guid id,
            CancelAppointmentCommand command,
            IMessageBus bus)
        {
            await bus.InvokeAsync(command with { AppointmentId = id });
            return Results.NoContent();
        }

        [WolverinePost("/appointments/{id:guid}/reschedule")]
        public static async Task<IResult> Reschedule(
            Guid id,
            RescheduleAppointmentCommand command,
            IMessageBus bus)
        {
            await bus.InvokeAsync(command with { AppointmentId = id });
            return Results.NoContent();
        }
    }
}
