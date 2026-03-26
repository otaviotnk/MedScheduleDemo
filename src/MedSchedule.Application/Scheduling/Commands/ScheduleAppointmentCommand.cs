using System;
using System.Collections.Generic;
using System.Text;

namespace MedSchedule.Application.Scheduling.Commands
{
    // <summary>
    /// Com Wolverine não precisamos de interfaces como IRequest ou ICommand.
    /// Um record simples já é suficiente — o handler é descoberto por convenção.
    /// </summary>
    public sealed record ScheduleAppointmentCommand(
        Guid PatientId,
        Guid DoctorId,
        DateTimeOffset Start,
        DateTimeOffset End
    );

    public sealed record ScheduleAppointmentResult(Guid AppointmentId);
}
