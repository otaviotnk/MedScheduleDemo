using MedSchedule.Domain.Patients.ValueObjects;

namespace MedSchedule.Application.Patients.Commands
{
    public record CreatePatientCommand(
        string Name,
        DateOnly BirthDate,
        string Observations,
        Guid BreedId,
        CreatePatientGuardian Guardian,
        AnimalSpecies Species);

    public record CreatePatientGuardian(
        string Name,
        string CPF);
}
