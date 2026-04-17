using MedSchedule.Domain.Doctors.Aggregates;
using MedSchedule.Domain.Scheduling.Aggregates;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace MedSchedule.Infrastructure.Persistence
{
    public sealed class MedScheduleDbContext(DbContextOptions<MedScheduleDbContext> options)
    : DbContext(options)
    {
        public DbSet<Appointment> Appointments => Set<Appointment>();
        public DbSet<DoctorSchedule> DoctorSchedules => Set<DoctorSchedule>();
        public DbSet<Doctor> Doctors => Set<Doctor>();


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(MedScheduleDbContext).Assembly);
            base.OnModelCreating(modelBuilder);
        }
    }
}
