using MedSchedule.Application.AnimalBreeds.Queries;
using MedSchedule.Application.Scheduling.Commands;
using Microsoft.AspNetCore.Authorization;
using Wolverine;
using Wolverine.Http;

namespace MedSchedule.Api.Endpoints
{
    public static class AnimalBreedsEndpoints
    {
        private const string Base = "/animal-breeds";

        [Authorize]
        [WolverineGet(Base)]
        public static async Task<IResult> Get(IMessageBus bus)
        {
            var result = await bus.InvokeAsync<IReadOnlyList<AnimalBreedResponse>>(new GetAnimalBreedsQuery());
            return Results.Ok(result);
        }

        [Authorize]
        [WolverinePost(Base)]
        public static async Task<IResult> Create(ScheduleAppointmentCommand command, IMessageBus bus)
        {
            await bus.InvokeAsync<ScheduleAppointmentResult>(command);
            return Results.Created();
        }
    }
}
