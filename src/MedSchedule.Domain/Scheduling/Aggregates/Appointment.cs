using MedSchedule.Domain.Doctors.Aggregates;
using MedSchedule.Domain.Doctors.ValueObjects;
using MedSchedule.Domain.Patients.Aggregates;
using MedSchedule.Domain.Patients.ValueObjects;
using MedSchedule.Domain.Scheduling.Events;
using MedSchedule.Domain.Scheduling.ValueObjects;
using MedSchedule.Domain.Shared;

namespace MedSchedule.Domain.Scheduling.Aggregates
{
    public sealed class Appointment : Entity<AppointmentId>
    {
        private static readonly TimeSpan LateCancellationThreshold = TimeSpan.FromHours(24);

        public PatientId PatientId { get; private set; } = default!;
        public Patient? Patient { get; private set; }
        public DoctorId DoctorId { get; private set; } = default!;
        public Doctor Doctor { get; private set; } = default!;
        public TimeSlot TimeSlot { get; private set; } = default!;
        public AppointmentStatus Status { get; private set; }
        public CancellationReason? CancellationReason { get; private set; }                   

        private Appointment() { }

        /// <summary>
        /// Única forma válida de criar um Appointment.
        /// Se qualquer invariante falhar, DomainException é lançada antes de o objeto existir.
        /// </summary>
        public static Appointment Schedule(
            Guid patientId,
            Guid doctorId,
            TimeSlot timeSlot,
            DateTimeOffset now)
        {
            if (patientId == Guid.Empty)
                throw new DomainException("PatientId é obrigatório.");

            if (doctorId == Guid.Empty)
                throw new DomainException("DoctorId é obrigatório.");

            var patientEntityId = PatientId.From(patientId);
            var doctorEntityId = DoctorId.From(doctorId);

            if (timeSlot.IsInThePast(now))
                throw new DomainException("Não é possível agendar uma consulta no passado.");

            var appointment = new Appointment
            {
                Id = AppointmentId.New(),
                PatientId = patientEntityId,
                DoctorId = doctorEntityId,
                TimeSlot = timeSlot,
                Status = AppointmentStatus.Scheduled,
                CreatedAt = now
            };

            appointment.RaiseDomainEvent(
                AppointmentScheduled.Create(
                    appointment.Id.Value, appointment.PatientId.Value, appointment.DoctorId.Value, timeSlot));

            return appointment;
        }

        public void Confirm(DateTimeOffset now)
        {
            EnsureStatus(AppointmentStatus.Scheduled, "confirmar");
            Status = AppointmentStatus.Confirmed;
            UpdatedAt = now;
        }

        public void Cancel(CancellationReason reason, DateTimeOffset now)
        {
            if (Status is AppointmentStatus.Completed or AppointmentStatus.NoShow)
                throw new DomainException(
                    $"Não é possível cancelar uma consulta com status '{Status}'.");

            if (Status == AppointmentStatus.Cancelled)
                throw new DomainException("A consulta já foi cancelada.");

            var isLate = (TimeSlot.Start - now) < LateCancellationThreshold;

            Status = AppointmentStatus.Cancelled;
            CancellationReason = reason;
            UpdatedAt = now;

            RaiseDomainEvent(
                AppointmentCancelled.Create(Id.Value, PatientId.Value, reason, isLate));
        }

        public void Reschedule(TimeSlot newTimeSlot, DateTimeOffset now)
        {
            if (Status is AppointmentStatus.Cancelled
                       or AppointmentStatus.Completed
                       or AppointmentStatus.NoShow)
                throw new DomainException(
                    $"Não é possível reagendar uma consulta com status '{Status}'.");

            if (newTimeSlot.IsInThePast(now))
                throw new DomainException("Não é possível reagendar para um horário no passado.");

            if (newTimeSlot == TimeSlot)
                throw new DomainException("O novo horário é igual ao atual.");

            var oldSlot = TimeSlot;
            TimeSlot = newTimeSlot;
            Status = AppointmentStatus.Rescheduled;
            UpdatedAt = now;

            RaiseDomainEvent(
                AppointmentRescheduled.Create(Id.Value, oldSlot, newTimeSlot));
        }

        public void RegisterNoShow(DateTimeOffset now)
        {
            EnsureStatus(AppointmentStatus.Confirmed, "registrar no-show");

            if (!TimeSlot.IsInThePast(now))
                throw new DomainException(
                    "Não é possível registrar no-show antes do horário da consulta.");

            Status = AppointmentStatus.NoShow;
            UpdatedAt = now;

            RaiseDomainEvent(PatientNoShow.Create(Id.Value, PatientId.Value, DoctorId.Value));
        }

        public void Complete(DateTimeOffset now)
        {
            EnsureStatus(AppointmentStatus.Confirmed, "concluir");
            Status = AppointmentStatus.Completed;
            UpdatedAt = now;
        }

        private void EnsureStatus(AppointmentStatus expected, string action)
        {
            if (Status != expected)
                throw new DomainException(
                    $"Não é possível {action} uma consulta com status '{Status}'. " +
                    $"Status esperado: '{expected}'.");
        }
    }
}
