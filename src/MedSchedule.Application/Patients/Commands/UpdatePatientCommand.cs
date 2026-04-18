using MedSchedule.Domain.Patients.ValueObjects;

namespace MedSchedule.Application.Patients.Commands
{
    public record UpdatePatientCommand(
        Guid Id,
        string Name,
        DateOnly BirthDate,
        string Observations,
        Guid GuardianId,
        Guid BreedId,
        AnimalSpecies Species);
}
