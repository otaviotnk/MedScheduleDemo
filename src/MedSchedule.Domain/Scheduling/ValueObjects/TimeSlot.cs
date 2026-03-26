using MedSchedule.Domain.Shared;

namespace MedSchedule.Domain.Scheduling.ValueObjects
{
    public sealed class TimeSlot : ValueObject
    {
        public DateTimeOffset Start { get; }
        public DateTimeOffset End { get; }
        public TimeSpan Duration => End - Start;

        private TimeSlot(DateTimeOffset start, DateTimeOffset end)
        {
            Start = start;
            End = end;
        }

        public static TimeSlot Create(DateTimeOffset start, DateTimeOffset end)
        {
            if (end <= start)
                throw new DomainException("O horário de fim deve ser posterior ao de início.");

            if ((end - start).TotalMinutes < 15)
                throw new DomainException("Uma consulta deve ter no mínimo 15 minutos.");

            if ((end - start).TotalHours > 8)
                throw new DomainException("Uma consulta não pode ultrapassar 8 horas.");

            return new TimeSlot(start, end);
        }

        /// <summary>
        /// Regra de sobreposição encapsulada aqui — não no Service, não no Handler.
        /// </summary>
        public bool OverlapsWith(TimeSlot other) =>
            Start < other.End && End > other.Start;

        public bool IsInThePast(DateTimeOffset now) => End < now;

        protected override IEnumerable<object?> GetValueComponents()
        {
            yield return Start;
            yield return End;
        }

        public override string ToString() => $"{Start:dd/MM/yyyy HH:mm} → {End:HH:mm}";
    }
}
