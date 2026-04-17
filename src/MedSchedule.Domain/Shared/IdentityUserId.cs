namespace MedSchedule.Domain.Shared
{
    /// <summary>
    /// Referência ao ID do usuário no sistema de autenticação externo (Identity).
    /// Permite ao domínio referenciar a identidade sem depender de detalhes de infraestrutura.
    /// </summary>
    public sealed class IdentityUserId : ValueObject
    {
        public string Value { get; }

        private IdentityUserId(string value) => Value = value;

        public static IdentityUserId Create(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new DomainException("Id de usuário é obrigatório.");

            return new IdentityUserId(value.Trim());
        }

        protected override IEnumerable<object?> GetValueComponents()
        {
            yield return Value;
        }

        public override string ToString() => Value;
    }
}
