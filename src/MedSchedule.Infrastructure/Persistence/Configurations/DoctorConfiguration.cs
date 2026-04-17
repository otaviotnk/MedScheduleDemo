using MedSchedule.Domain.Doctors.Aggregates;
using MedSchedule.Domain.Doctors.ValueObjects;
using MedSchedule.Domain.Scheduling.ValueObjects;
using MedSchedule.Domain.Shared;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MedSchedule.Infrastructure.Persistence.Configurations
{
    internal class DoctorConfiguration : IEntityTypeConfiguration<Doctor>
    {
        public void Configure(EntityTypeBuilder<Doctor> builder)
        {
            builder.HasKey(a => a.Id);
            builder.Property(a => a.Id)
                .HasConversion(
                    id => id.Value,
                    value => DoctorId.From(value));

            builder.Property(a => a.FullName)
                .HasMaxLength(250)
               .IsRequired();

            builder.Property(a => a.Status)
               .IsRequired();

            builder.Property(a => a.CRM)
                .HasMaxLength(20)
               .IsRequired()
                .HasConversion(
                    crm => crm.Value,
                    value => CRM.Create(value));

            builder.Property(a => a.Cellphone)
               .HasMaxLength(15)
               .IsRequired()
               .HasConversion(
                    cellphone => cellphone.Value,
                    value => Cellphone.Create(value));

            builder.Property(a => a.Email)
                .HasMaxLength(50)
               .IsRequired()
               .HasConversion(
                    email => email.Value,
                    value => Email.Create(value));

            builder.Property(a => a.UserId)
                .HasConversion(
                    id => id.Value,
                    value => IdentityUserId.Create(value));
        }
    }
}
