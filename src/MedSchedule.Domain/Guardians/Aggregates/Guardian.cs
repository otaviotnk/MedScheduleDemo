using MedSchedule.Domain.Guardians.ValueObjects;
using MedSchedule.Domain.Patients.Aggregates;
using MedSchedule.Domain.Shared;

namespace MedSchedule.Domain.Guardians.Aggregates
{
    public sealed class Guardian : Entity<GuardianId>
    {
        public string FullName { get; private set; } = default!;
        public CPF CPF { get; private set; } = default!;
        public Email Email { get; private set; } = default!;
        public Cellphone Cellphone { get; private set; } = default!;
        public ICollection<Patient> Patients { get; private set; } = [];

        public Guardian() { }

        public static Guardian Create(string fullName, string cpf, string email, string cellphone)
        {
            if (string.IsNullOrWhiteSpace(fullName))
                throw new DomainException("Nome é obrigatório.");
            return new Guardian
            {
                Id = GuardianId.New(),
                FullName = fullName,
                CPF = CPF.Create(cpf),
                Email = Email.Create(email),
                Cellphone = Cellphone.Create(cellphone)
            };
        }

        public static Guardian Create(string fullName, string cpf)
        {
            if (string.IsNullOrWhiteSpace(fullName))
                throw new DomainException("Nome é obrigatório.");
            return new Guardian
            {
                Id = GuardianId.New(),
                FullName = fullName,
                CPF = CPF.Create(cpf)
            };
        }

        public void UpdateInfo(string fullName, string cpf, string email, string cellphone)
        {
            if (string.IsNullOrWhiteSpace(fullName))
                throw new DomainException("Nome é obrigatório.");
            FullName = fullName;
            CPF = CPF.Create(cpf);
            Email = Email.Create(email);
            Cellphone = Cellphone.Create(cellphone);
        }

    }
}
