using MedSchedule.Application.Patients.Commands;
using MedSchedule.Application.Patients.Queries;
using Microsoft.AspNetCore.Authorization;
using Wolverine;
using Wolverine.Http;

namespace MedSchedule.Api.Endpoints
{
    public static class PatientsEndpoints
    {
        private const string Base = "/patients";

        //[Authorize]
        [WolverineGet(Base)]
        public static async Task<IResult> Get(IMessageBus bus)
        {
            var result = await bus.InvokeAsync<IReadOnlyList<PatientResponse>>(new GetPatientsQuery());
            return Results.Ok(result);
        }

        [Authorize]
        [WolverineGet(Base + "/{id}")]
        public static async Task<IResult> GetById(IMessageBus bus, Guid id)
        {
            var result = await bus.InvokeAsync<PatientResponse?>(new GetPatientByIdQuery(id));
            return result == null ? Results.NotFound() : Results.Ok(result);
        }

        [Authorize]
        [WolverinePost(Base)]
        public static async Task<IResult> Create(CreatePatientCommand command, IMessageBus bus)
        {
            await bus.InvokeAsync(command);
            return Results.Created();
        }

        [Authorize]
        [WolverinePut(Base)]
        public static async Task<IResult> Update(UpdatePatientCommand command, IMessageBus bus)
        {
            await bus.InvokeAsync(command);
            return Results.NoContent();
        }
    }
}
