using MedSchedule.Domain.Scheduling.Aggregates;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MedSchedule.Infrastructure.Persistence.Configurations
{
    public sealed class DoctorScheduleConfiguration : IEntityTypeConfiguration<DoctorSchedule>
    {
        public void Configure(EntityTypeBuilder<DoctorSchedule> builder)
        {
            builder.HasKey(s => s.Id);

            builder.Property(s => s.Id);

            builder.Property(s => s.DoctorId)
                .IsRequired();

            builder.Property(s => s.WorkdayStart)
                .IsRequired();

            builder.Property(s => s.WorkdayEnd)
                .IsRequired();

            // BlockedSlots serializado como JSON — simples e eficiente para este caso
            builder.Property(s => s.BlockedSlots)
                .HasColumnType("jsonb");

            builder.HasIndex(s => s.DoctorId)
                .IsUnique()
                .HasDatabaseName("ix_doctor_schedules_doctor_id");
        }
    }
}
