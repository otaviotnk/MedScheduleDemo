using FluentAssertions;
using MedSchedule.Domain.Scheduling.Aggregates;
using MedSchedule.Domain.Scheduling.Events;
using MedSchedule.Domain.Scheduling.ValueObjects;
using MedSchedule.Domain.Shared;
using Xunit;

namespace MedSchedule.Tests.Scheduling;

public sealed class AppointmentTests
{
    private static readonly DateTimeOffset Now = DateTimeOffset.UtcNow;
    private static readonly Guid PatientId = Guid.NewGuid();
    private static readonly Guid DoctorId = Guid.NewGuid();

    private static TimeSlot FutureSlot(int hoursFromNow = 2, int durationMinutes = 30) =>
        TimeSlot.Create(Now.AddHours(hoursFromNow), Now.AddHours(hoursFromNow).AddMinutes(durationMinutes));

    // ── Schedule ────────────────────────────────────────────────────

    [Fact]
    public void Schedule_WithValidData_CreatesAppointment()
    {
        var slot = FutureSlot();

        var appointment = Appointment.Schedule(PatientId, DoctorId, slot, Now);

        appointment.PatientId.Value.Should().Be(PatientId);
        appointment.DoctorId.Value.Should().Be(DoctorId);
        appointment.Status.Should().Be(AppointmentStatus.Scheduled);
        appointment.TimeSlot.Should().Be(slot);
    }

    [Fact]
    public void Schedule_WithValidData_RaisesAppointmentScheduledEvent()
    {
        var appointment = Appointment.Schedule(PatientId, DoctorId, FutureSlot(), Now);

        appointment.DomainEvents.Should().ContainSingle()
            .Which.Should().BeOfType<AppointmentScheduled>();
    }

    [Fact]
    public void Schedule_WithPastTimeSlot_ThrowsDomainException()
    {
        var pastSlot = TimeSlot.Create(Now.AddHours(-3), Now.AddHours(-2));

        var act = () => Appointment.Schedule(PatientId, DoctorId, pastSlot, Now);

        act.Should().Throw<DomainException>()
            .WithMessage("*passado*");
    }

    [Fact]
    public void Schedule_WithEmptyPatientId_ThrowsDomainException()
    {
        var act = () => Appointment.Schedule(Guid.Empty, DoctorId, FutureSlot(), Now);

        act.Should().Throw<DomainException>()
            .WithMessage("*PatientId*");
    }

    // ── Cancel ──────────────────────────────────────────────────────

    [Fact]
    public void Cancel_ScheduledAppointment_ChangeStatusToCancelled()
    {
        var appointment = Appointment.Schedule(PatientId, DoctorId, FutureSlot(), Now);

        appointment.Cancel(CancellationReason.PatientRequest, Now);

        appointment.Status.Should().Be(AppointmentStatus.Cancelled);
        appointment.CancellationReason.Should().Be(CancellationReason.PatientRequest);
    }

    [Fact]
    public void Cancel_RaisesAppointmentCancelledEvent()
    {
        var appointment = Appointment.Schedule(PatientId, DoctorId, FutureSlot(), Now);
        appointment.ClearDomainEvents();

        appointment.Cancel(CancellationReason.PatientRequest, Now);

        appointment.DomainEvents.Should().ContainSingle()
            .Which.Should().BeOfType<AppointmentCancelled>();
    }

    [Fact]
    public void Cancel_AlreadyCancelledAppointment_ThrowsDomainException()
    {
        var appointment = Appointment.Schedule(PatientId, DoctorId, FutureSlot(), Now);
        appointment.Cancel(CancellationReason.PatientRequest, Now);

        var act = () => appointment.Cancel(CancellationReason.PatientRequest, Now);

        act.Should().Throw<DomainException>()
            .WithMessage("*já foi cancelada*");
    }

    [Fact]
    public void Cancel_CompletedAppointment_ThrowsDomainException()
    {
        var appointment = Appointment.Schedule(PatientId, DoctorId, FutureSlot(), Now);
        appointment.Confirm(Now);
        appointment.Complete(Now);

        var act = () => appointment.Cancel(CancellationReason.PatientRequest, Now);

        act.Should().Throw<DomainException>();
    }

    [Fact]
    public void Cancel_WithinLateCancellationWindow_SetsIsLateCancellationTrue()
    {
        // Slot daqui a 12h — dentro da janela de 24h
        var slot = FutureSlot(hoursFromNow: 12);
        var appointment = Appointment.Schedule(PatientId, DoctorId, slot, Now);
        appointment.ClearDomainEvents();

        appointment.Cancel(CancellationReason.PatientRequest, Now);

        var evt = appointment.DomainEvents
            .OfType<AppointmentCancelled>()
            .Single();

        evt.IsLateCancellation.Should().BeTrue();
    }

    // ── Reschedule ──────────────────────────────────────────────────

    [Fact]
    public void Reschedule_WithNewValidSlot_UpdatesTimeSlot()
    {
        var appointment = Appointment.Schedule(PatientId, DoctorId, FutureSlot(2), Now);
        var newSlot = FutureSlot(4);

        appointment.Reschedule(newSlot, Now);

        appointment.TimeSlot.Should().Be(newSlot);
        appointment.Status.Should().Be(AppointmentStatus.Rescheduled);
    }

    [Fact]
    public void Reschedule_WithSameSlot_ThrowsDomainException()
    {
        var slot = FutureSlot();
        var appointment = Appointment.Schedule(PatientId, DoctorId, slot, Now);

        var act = () => appointment.Reschedule(slot, Now);

        act.Should().Throw<DomainException>()
            .WithMessage("*igual ao atual*");
    }

    [Fact]
    public void Reschedule_CancelledAppointment_ThrowsDomainException()
    {
        var appointment = Appointment.Schedule(PatientId, DoctorId, FutureSlot(), Now);
        appointment.Cancel(CancellationReason.PatientRequest, Now);

        var act = () => appointment.Reschedule(FutureSlot(4), Now);

        act.Should().Throw<DomainException>();
    }
}