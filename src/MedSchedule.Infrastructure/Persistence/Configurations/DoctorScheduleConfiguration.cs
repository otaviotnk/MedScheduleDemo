using MedSchedule.Domain.Scheduling.Aggregates;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MedSchedule.Infrastructure.Persistence.Configurations
{
    public sealed class DoctorScheduleConfiguration : IEntityTypeConfiguration<DoctorSchedule>
    {
        public void Configure(EntityTypeBuilder<DoctorSchedule> builder)
        {
            builder.ToTable("doctor_schedules");

            builder.HasKey(s => s.Id);

            builder.Property(s => s.Id)
                .HasColumnName("id");

            builder.Property(s => s.DoctorId)
                .HasColumnName("doctor_id")
                .IsRequired();

            builder.Property(s => s.WorkdayStart)
                .HasColumnName("workday_start")
                .IsRequired();

            builder.Property(s => s.WorkdayEnd)
                .HasColumnName("workday_end")
                .IsRequired();

            // BlockedSlots serializado como JSON — simples e eficiente para este caso
            builder.Property(s => s.BlockedSlots)
                .HasColumnName("blocked_slots")
                .HasColumnType("jsonb");

            builder.HasIndex(s => s.DoctorId)
                .IsUnique()
                .HasDatabaseName("ix_doctor_schedules_doctor_id");
        }
    }
}
