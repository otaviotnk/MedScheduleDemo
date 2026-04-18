using MedSchedule.Domain.AnimalBreeds.ValueObjects;
using MedSchedule.Domain.Guardians.ValueObjects;
using MedSchedule.Domain.Patients.Aggregates;
using MedSchedule.Domain.Patients.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MedSchedule.Infrastructure.Persistence.Configurations
{
    internal class PatientConfiguration : IEntityTypeConfiguration<Patient>
    {
        public void Configure(EntityTypeBuilder<Patient> builder)
        {
            builder.HasKey(p => p.Id);

            builder.Property(p=> p.Id).HasConversion(
                id => id.Value,
                value => PatientId.From(value)
            );

            builder.Property(p => p.Name).IsRequired().HasMaxLength(100);
            builder.Property(p => p.Species).IsRequired();

            builder.Property(p => p.BreedId)
                .HasConversion(
                    id => id.Value,
                    value => AnimalBreedId.From(value))
                .IsRequired();

            builder.Property(p => p.GuardianId)
                .HasConversion(
                    id => id.Value,
                    value => GuardianId.From(value))
                .IsRequired();

            builder.Property(p => p.BirthDate).IsRequired();
        }
    }
}
