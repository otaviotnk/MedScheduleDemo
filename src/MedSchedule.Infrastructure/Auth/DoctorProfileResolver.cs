using MedSchedule.Application.Auth;
using MedSchedule.Domain.Doctors.Repositories;
using MedSchedule.Infrastructure.Identity;

namespace MedSchedule.Infrastructure.Auth
{
    public class DoctorProfileResolver(IDoctorRepository doctorRepository) : IProfileResolver
    {
        private readonly IDoctorRepository _doctorRepository = doctorRepository;

        public string Role => AppRoles.Doctor;

        public async Task<Guid?> ResolveAsync(string userId, CancellationToken ct = default)
        {
            var doctor = await _doctorRepository.GetByUserIdAsync(userId, ct);
            return doctor?.Id.Value;
        }
    }
}
