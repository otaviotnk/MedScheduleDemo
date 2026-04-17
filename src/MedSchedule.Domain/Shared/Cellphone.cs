using System.Text.RegularExpressions;

namespace MedSchedule.Domain.Shared
{
    public sealed class Cellphone : ValueObject
    {
        private static readonly Regex _pattern = new(@"^\(?\d{2}\)?\s?9\d{4}-?\d{4}$", RegexOptions.Compiled);

        public string Value { get; }

        private Cellphone(string value) => Value = value;

        public static Cellphone Create(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new DomainException("Celular é obrigatório.");

            var digits = Regex.Replace(value, @"\D", "");

            if (digits.Length != 11 || !_pattern.IsMatch(value.Trim()))
                throw new DomainException($"Celular inválido: '{value}'. Formato esperado: (11) 98765-4321");

            var formatted = $"({digits[..2]}) {digits[2..7]}-{digits[7..]}";

            return new Cellphone(formatted);
        }

        protected override IEnumerable<object?> GetValueComponents()
        {
            yield return Value;
        }

        public override string ToString() => Value;
    }
}
