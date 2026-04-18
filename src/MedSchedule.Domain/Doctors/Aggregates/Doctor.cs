using MedSchedule.Domain.Doctors.ValueObjects;
using MedSchedule.Domain.Scheduling.Aggregates;
using MedSchedule.Domain.Shared;

namespace MedSchedule.Domain.Doctors.Aggregates
{
    public sealed class Doctor : Entity<DoctorId>
    {
        public IdentityUserId UserId { get; private set; } = default!;
        public string FullName { get; private set; } = default!;
        public Email Email { get; private set; } = default!;
        public Cellphone Cellphone { get; private set; } = default!;
        public CRM CRM { get; private set; } = default!;
        public DoctorStatus Status { get; private set; }

        public ICollection<Appointment> Appointments { get; private set; } = [];
        
        private Doctor() { }

        public static Doctor Create(string userId, string fullName, Email email, Cellphone cellphone, CRM crm)
        {
            if (string.IsNullOrWhiteSpace(fullName))
                throw new DomainException("Nome é obrigatório.");

            return new Doctor
            {
                Id = DoctorId.New(),
                UserId = IdentityUserId.Create(userId),
                FullName = fullName,
                Email = email,
                Cellphone = cellphone,
                CRM = crm,
                Status = DoctorStatus.Active
            };
        }

        public void Activate()
        {
            if (Status == DoctorStatus.Active)
                throw new DomainException("Médico já está ativo.");

            Status = DoctorStatus.Active;
        }

        public void Deactivate()
        {
            if (Status == DoctorStatus.Inactive)
                throw new DomainException("Médico já está inativo.");

            Status = DoctorStatus.Inactive;
        }

        public void UpdateInfo(string fullName, Email email, Cellphone cellphone, CRM crm)
        {
            if (string.IsNullOrWhiteSpace(fullName))
                throw new DomainException("Nome é obrigatório.");

            FullName = fullName;
            Email = email;
            Cellphone = cellphone;
            CRM = crm;
        }
    }
}
