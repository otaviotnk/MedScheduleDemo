namespace MedSchedule.Domain.Shared
{
    /// <summary>
    /// Representa violação de regra de negócio — nunca use Exception genérica no Domain.
    /// </summary>
    public class DomainException(string message) : Exception(message);

}
