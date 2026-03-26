using MedSchedule.Domain.Scheduling.Aggregates;
using System;
using System.Collections.Generic;
using System.Text;

namespace MedSchedule.Domain.Scheduling.Repositories
{
    public interface IDoctorScheduleRepository
    {
        Task<DoctorSchedule?> GetByDoctorIdAsync(Guid doctorId, CancellationToken ct = default);

        Task AddAsync(DoctorSchedule schedule, CancellationToken ct = default);

        Task UpdateAsync(DoctorSchedule schedule, CancellationToken ct = default);
    }
}
