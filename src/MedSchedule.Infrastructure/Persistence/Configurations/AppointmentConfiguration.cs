using MedSchedule.Domain.Doctors.ValueObjects;
using MedSchedule.Domain.Patients.ValueObjects;
using MedSchedule.Domain.Scheduling.Aggregates;
using MedSchedule.Domain.Scheduling.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MedSchedule.Infrastructure.Persistence.Configurations
{
    public sealed class AppointmentConfiguration : IEntityTypeConfiguration<Appointment>
    {
        public void Configure(EntityTypeBuilder<Appointment> builder)
        {
            builder.HasKey(a => a.Id);
            builder.Property(a => a.Id)
                .HasConversion(
                    id => id.Value,
                    value => AppointmentId.From(value));

            builder.Property(a => a.PatientId)
                .HasConversion(
                    id => id.Value,
                    value => PatientId.From(value))
                .IsRequired();

            builder.HasOne(g => g.Patient)
              .WithMany(p => p.Appointments)
              .HasForeignKey(p => p.PatientId)
              .OnDelete(DeleteBehavior.Restrict);

            builder.Property(a => a.DoctorId)
                .HasConversion(
                    id => id.Value,
                    value => DoctorId.From(value))
                .IsRequired();

            builder.HasOne(a => a.Doctor)
                .WithMany(d => d.Appointments)
                .HasForeignKey(a => a.DoctorId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Property(a => a.Status)
                .HasConversion<string>()
                .IsRequired();

            builder.Property(a => a.CancellationReason)
                .HasConversion(
                    r => r == null ? null : r.Code,
                    code => code == null ? null : CancellationReason.FromCode(code));

            builder.Property(a => a.CreatedAt)
                .IsRequired();

            builder.Property(a => a.UpdatedAt);

            // TimeSlot como Owned Type — colunas inline na mesma tabela
            builder.OwnsOne(a => a.TimeSlot, ts =>
            {
                ts.Property(t => t.Start)
                    .IsRequired();

                ts.Property(t => t.End)
                    .IsRequired();
            });

            builder.HasIndex(a => a.DoctorId)
                .HasDatabaseName("ix_appointments_doctor_id");

            builder.HasIndex(a => a.PatientId)
                .HasDatabaseName("ix_appointments_patient_id");

            // Domain events existem só em memória — não são persistidos
            builder.Ignore(a => a.DomainEvents);
        }
    }
}
