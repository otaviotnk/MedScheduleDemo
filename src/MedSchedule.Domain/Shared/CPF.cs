using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

namespace MedSchedule.Domain.Shared
{
    public sealed class CPF : ValueObject
    {
        //private static readonly Regex _pattern = new Regex(@"^\d{3}\.\d{3}\.\d{3}-\d{2}$", RegexOptions.Compiled);

        public string Value { get; }

        private CPF(string value) => Value = value;

        public static CPF Create(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new DomainException("CPF é obrigatório.");

            var digits = Regex.Replace(value, @"\D", "");

            //TODO: Adicionar validação de CPF
            if (digits.Length != 11)
                throw new DomainException($"CPF inválido: '{value}'. Formato esperado: 000.000.000-00");

            var formatted = $"{digits[..3]}.{digits[3..6]}.{digits[6..9]}-{digits[9..]}";

            return new CPF(formatted);
        }

        protected override IEnumerable<object?> GetValueComponents()
        {
            yield return Value;
        }

        public override string ToString() => Value;
    }
}
