using MedSchedule.Domain.Guardians.Aggregates;
using MedSchedule.Domain.Guardians.ValueObjects;
using MedSchedule.Domain.Shared;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MedSchedule.Infrastructure.Persistence.Configurations
{
    internal class GuardianConfiguration : IEntityTypeConfiguration<Guardian>
    {
        public void Configure(EntityTypeBuilder<Guardian> builder)
        {
            builder.HasKey(g => g.Id);

            builder.Property(a => a.Id)
               .HasConversion(
                   id => id.Value,
                   value => GuardianId.From(value));

            builder.Property(g => g.FullName)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(g => g.Email)
                .IsRequired()
                .HasConversion(
                    id => id.Value,
                    value => Email.Create(value))
                .HasMaxLength(100);

            builder.Property(g => g.Cellphone)
                .IsRequired()
                .HasConversion(
                    id => id.Value,
                    value => Cellphone.Create(value))
                .HasMaxLength(20);

            builder.Property(p => p.CPF)
                .IsRequired()
                .HasConversion(
                    id => id.Value,
                    value => CPF.Create(value))
                .HasMaxLength(14);

            builder.HasMany(g => g.Patients)
                .WithOne(p => p.Guardian)
                .HasForeignKey(p => p.GuardianId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
