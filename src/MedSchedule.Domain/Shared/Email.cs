using System.Text.RegularExpressions;

namespace MedSchedule.Domain.Shared
{
    public sealed class Email : ValueObject
    {
        private static readonly Regex _pattern = new(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.Compiled);

        public string Value { get; }

        private Email(string value) => Value = value;

        public static Email Create(string value)
        {
            if (string.IsNullOrWhiteSpace(value) || !_pattern.IsMatch(value))
                throw new DomainException($"E-mail inválido: '{value}'.");

            return new Email(value.Trim().ToLower());
        }

        protected override IEnumerable<object?> GetValueComponents()
        {
            yield return Value;
        }

        public override string ToString() => Value;
    }
}
