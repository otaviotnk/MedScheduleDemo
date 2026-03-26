namespace MedSchedule.Domain.Scheduling.ValueObjects
{
    /// <summary>
    /// As transições válidas entre estados são controladas pelo Aggregate — não aqui.
    /// </summary>
    public enum AppointmentStatus
    {
        Scheduled = 1,
        Confirmed = 2,
        Cancelled = 3,
        Completed = 4,
        NoShow = 5,
        Rescheduled = 6
    }
}
