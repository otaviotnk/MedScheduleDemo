using MedSchedule.Domain.AnimalBreeds.Aggregates;
using MedSchedule.Domain.AnimalBreeds.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MedSchedule.Infrastructure.Persistence.Configurations
{
    internal class AnimalBreedConfiguration : IEntityTypeConfiguration<AnimalBreed>
    {
        public void Configure(EntityTypeBuilder<AnimalBreed> builder)
        {
            builder.HasKey(ab => ab.Id);

            builder.Property(a => a.Id)
               .HasConversion(
                   id => id.Value,
                   value => AnimalBreedId.From(value));

            builder.Property(ab => ab.Description)
                .IsRequired()
                .HasMaxLength(100);
        }
    }
}
