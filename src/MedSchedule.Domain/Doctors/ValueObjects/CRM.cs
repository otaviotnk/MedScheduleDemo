using MedSchedule.Domain.Shared;
using System.Text.RegularExpressions;

namespace MedSchedule.Domain.Doctors.ValueObjects
{
    public sealed class CRM : ValueObject
    {
        private static readonly Regex _pattern = new(@"^\d{4,6}\/[A-Z]{2}$", RegexOptions.Compiled);

        public string Value { get; }

        private CRM(string value) => Value = value;

        public static CRM Create(string value)
        {
            var normalized = value?.Trim().ToUpper() ?? string.Empty;

            if (!_pattern.IsMatch(normalized))
                throw new DomainException($"CRM inválido: '{value}'. Formato esperado: 12345/SP");

            return new CRM(normalized);
        }

        protected override IEnumerable<object?> GetValueComponents()
        {
            yield return Value;
        }

        public override string ToString() => Value;
    }
}
