using MedSchedule.Domain.Patients.ValueObjects;
using MedSchedule.Domain.Shared;

namespace MedSchedule.Domain.Patients.Aggregates
{
    public sealed class Patient: Entity<PatientId>
    {
        public string Name { get; private set; } = default!;
        public DateOnly BirthDate { get; private set; }
        public string Observations { get; private set; } = default!;

        //adicionar raça e espécie depois
    }
}
