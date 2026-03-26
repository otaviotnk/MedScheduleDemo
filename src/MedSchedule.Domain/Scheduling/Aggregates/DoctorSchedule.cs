using MedSchedule.Domain.Scheduling.ValueObjects;
using MedSchedule.Domain.Shared;

namespace MedSchedule.Domain.Scheduling.Aggregates
{
    /// <summary>
    /// Gerencia a agenda de um médico. É aqui que a regra de conflito de horário
    /// é aplicada — o Appointment não conhece os outros agendamentos do médico.
    /// </summary>
    public sealed class DoctorSchedule : Entity<Guid>
    {
        private readonly List<TimeSlot> _blockedSlots = [];

        public Guid DoctorId { get; private set; }
        public TimeOnly WorkdayStart { get; private set; }
        public TimeOnly WorkdayEnd { get; private set; }
        public IReadOnlyList<TimeSlot> BlockedSlots => _blockedSlots.AsReadOnly();

        private DoctorSchedule() { }

        public static DoctorSchedule Create(
            Guid doctorId, TimeOnly workdayStart, TimeOnly workdayEnd)
        {
            if (doctorId == Guid.Empty)
                throw new DomainException("DoctorId é obrigatório.");

            if (workdayEnd <= workdayStart)
                throw new DomainException("O horário de fim deve ser posterior ao de início.");

            return new DoctorSchedule
            {
                Id = Guid.NewGuid(),
                DoctorId = doctorId,
                WorkdayStart = workdayStart,
                WorkdayEnd = workdayEnd
            };
        }

        public bool IsAvailable(TimeSlot requested) =>
            IsWithinWorkingHours(requested) &&
            !_blockedSlots.Any(blocked => blocked.OverlapsWith(requested));

        public void ReserveSlot(TimeSlot slot, Guid appointmentId)
        {
            if (!IsAvailable(slot))
                throw new DomainException(
                    $"O horário {slot} não está disponível para o médico.");

            _blockedSlots.Add(slot);
        }

        public void ReleaseSlot(TimeSlot slot)
        {
            var removed = _blockedSlots.Remove(slot);
            if (!removed)
                throw new DomainException($"O horário {slot} não estava reservado.");
        }

        public void BlockSlot(TimeSlot slot)
        {
            if (_blockedSlots.Any(s => s.OverlapsWith(slot)))
                throw new DomainException(
                    "O período informado conflita com um bloqueio existente.");

            _blockedSlots.Add(slot);
        }

        private bool IsWithinWorkingHours(TimeSlot slot)
        {
            var startTime = TimeOnly.FromDateTime(slot.Start.LocalDateTime);
            var endTime = TimeOnly.FromDateTime(slot.End.LocalDateTime);
            return startTime >= WorkdayStart && endTime <= WorkdayEnd;
        }
    }
}
