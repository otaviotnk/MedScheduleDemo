using MedSchedule.Domain.AnimalBreeds.Aggregates;
using MedSchedule.Domain.AnimalBreeds.ValueObjects;
using MedSchedule.Domain.Guardians.Aggregates;
using MedSchedule.Domain.Guardians.ValueObjects;
using MedSchedule.Domain.Patients.ValueObjects;
using MedSchedule.Domain.Scheduling.Aggregates;
using MedSchedule.Domain.Shared;

namespace MedSchedule.Domain.Patients.Aggregates
{
    public sealed class Patient : Entity<PatientId>
    {
        public string Name { get; private set; } = default!;
        public DateOnly BirthDate { get; private set; }
        public string Observations { get; private set; } = default!;
        public AnimalBreedId BreedId { get; private set; } = default!;
        public AnimalBreed Breed { get; private set; } = default!;
        public GuardianId GuardianId { get; private set; } = default!;
        public Guardian Guardian { get; private set; } = default!;
        public AnimalSpecies Species { get; private set; } = AnimalSpecies.Other;

        public ICollection<Appointment> Appointments { get; private set; } = [];

        public Patient() { }

        public static Patient Create(string name, DateOnly birthDate, string observations, Guid breedId, Guid guardianId, AnimalSpecies species)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new DomainException("Nome é obrigatório.");

            return new Patient
            {
                Id = PatientId.New(),
                Name = name,
                BirthDate = birthDate,
                Observations = observations,
                BreedId = AnimalBreedId.From(breedId),
                GuardianId = GuardianId.From(guardianId),
                Species = species
            };
        }

        public static Patient Create(
            string name, 
            DateOnly birthDate, 
            string observations, 
            Guid breedId,
            AnimalSpecies species, 
            string guardianName, 
            string guardianCPF)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new DomainException("Nome é obrigatório.");

            return new Patient
            {
                Id = PatientId.New(),
                Name = name,
                BirthDate = birthDate,
                Observations = observations,
                BreedId = AnimalBreedId.From(breedId),
                Species = species,
                Guardian = Guardian.Create(guardianName, guardianCPF)
            };
        }

        public void UpdateInfo(string name, DateOnly birthDate, string observations, Guid breedId, Guid guardianId, AnimalSpecies species)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new DomainException("Nome é obrigatório.");

            Name = name;
            BirthDate = birthDate;
            Observations = observations;
            BreedId = AnimalBreedId.From(breedId);
            GuardianId = GuardianId.From(guardianId);
            Species = species;
        }

        public void UpdateObservations(string observations)
        {
            Observations = observations;
        }

        public void UpdateGuardian(Guid guardianId)
        {
            GuardianId = GuardianId.From(guardianId);
        }
        public void UpdateBreed(Guid breedId)
        {
            BreedId = AnimalBreedId.From(breedId);
        }
    }
}
