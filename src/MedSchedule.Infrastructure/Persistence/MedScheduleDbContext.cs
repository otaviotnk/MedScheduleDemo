using MedSchedule.Domain.AnimalBreeds.Aggregates;
using MedSchedule.Domain.Doctors.Aggregates;
using MedSchedule.Domain.Guardians.Aggregates;
using MedSchedule.Domain.Patients.Aggregates;
using MedSchedule.Domain.Scheduling.Aggregates;
using Microsoft.EntityFrameworkCore;

namespace MedSchedule.Infrastructure.Persistence
{
    public sealed class MedScheduleDbContext(DbContextOptions<MedScheduleDbContext> options)
    : DbContext(options)
    {
        public DbSet<Appointment> Appointments => Set<Appointment>();
        public DbSet<DoctorSchedule> DoctorSchedules => Set<DoctorSchedule>();
        public DbSet<Doctor> Doctors => Set<Doctor>();
        public DbSet<AnimalBreed> AnimalBreeds => Set<AnimalBreed>();
        public DbSet<Guardian> Guardians => Set<Guardian>();
        public DbSet<Patient> Patients => Set<Patient>();


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(MedScheduleDbContext).Assembly);
            base.OnModelCreating(modelBuilder);
        }
    }
}
