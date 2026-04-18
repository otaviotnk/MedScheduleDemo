using MedSchedule.Domain.Patients.ValueObjects;

namespace MedSchedule.Application.Patients.Queries
{
    public record GetPatientsQuery();

    public record GuardianResponse(
        Guid Id,
        string FullName,
        string CPF,
        string? Email,
        string? Cellphone);

    public record PatientResponse(
        Guid Id,
        string Name,
        DateOnly BirthDate,
        string Breed,
        GuardianResponse Guardian,
        AnimalSpecies Species);
}
