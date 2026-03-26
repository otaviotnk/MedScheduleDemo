using MedSchedule.Domain.Shared;
using System;
using System.Collections.Generic;
using System.Text;

namespace MedSchedule.Domain.Scheduling.ValueObjects
{
    public sealed class CancellationReason : ValueObject
    {
        public static readonly CancellationReason PatientRequest = new("PATIENT_REQUEST");
        public static readonly CancellationReason DoctorUnavailable = new("DOCTOR_UNAVAILABLE");
        public static readonly CancellationReason EmergencyReschedule = new("EMERGENCY_RESCHEDULE");
        public static readonly CancellationReason InsuranceDenied = new("INSURANCE_DENIED");
        public static readonly CancellationReason NoShow = new("NO_SHOW");

        public string Code { get; }

        private CancellationReason(string code) => Code = code;

        public static CancellationReason FromCode(string code) =>
            All.FirstOrDefault(r => r.Code == code)
            ?? throw new DomainException($"Motivo de cancelamento inválido: '{code}'.");

        public static IReadOnlyList<CancellationReason> All =>
        [
            PatientRequest, DoctorUnavailable, EmergencyReschedule, InsuranceDenied, NoShow
        ];

        protected override IEnumerable<object?> GetValueComponents()
        {
            yield return Code;
        }

        public override string ToString() => Code;
    }
}
