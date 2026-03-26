using FluentAssertions;
using MedSchedule.Domain.Scheduling.Aggregates;
using MedSchedule.Domain.Scheduling.ValueObjects;
using MedSchedule.Domain.Shared;
using Xunit;

namespace MedSchedule.Tests.Scheduling;

public sealed class DoctorScheduleTests
{
    private static readonly Guid DoctorId = Guid.NewGuid();
    private static readonly TimeOnly Start = new(8, 0);
    private static readonly TimeOnly End = new(20, 0);
    private static readonly DateTimeOffset Base =
    new(DateTime.UtcNow.Date, TimeSpan.Zero); // meia-noite UTC do dia atual

    private static TimeSlot SlotAt(int hour, int durationMinutes = 30) =>
        TimeSlot.Create(
            Base.AddHours(hour),
            Base.AddHours(hour).AddMinutes(durationMinutes));

    private static DoctorSchedule CreateSchedule() =>
        DoctorSchedule.Create(DoctorId, Start, End);
    
    [Fact]
    public void IsAvailable_WithNoBlockedSlots_ReturnsTrue()
    {
        var schedule = CreateSchedule();
        var slot = SlotAt(10);

        schedule.IsAvailable(slot).Should().BeTrue();
    }

    [Fact]
    public void ReserveSlot_BlocksTheSlot()
    {
        var schedule = CreateSchedule();
        var slot = SlotAt(10);

        schedule.ReserveSlot(slot, Guid.NewGuid());

        schedule.IsAvailable(slot).Should().BeFalse();
    }

    [Fact]
    public void ReserveSlot_OverlappingSlot_ThrowsDomainException()
    {
        var schedule = CreateSchedule();
        schedule.ReserveSlot(SlotAt(10), Guid.NewGuid());

        // 10:15 → 10:45 — sobrepõe com 10:00 → 10:30, dentro do horário de trabalho
        var overlapping = TimeSlot.Create(Base.AddHours(10).AddMinutes(15), Base.AddHours(10).AddMinutes(45));
        var act = () => schedule.ReserveSlot(overlapping, Guid.NewGuid());

        act.Should().Throw<DomainException>();
    }

    [Fact]
    public void ReleaseSlot_ReleasesReservedSlot()
    {
        var schedule = CreateSchedule();
        var slot = SlotAt(10);

        schedule.ReserveSlot(slot, Guid.NewGuid());
        schedule.ReleaseSlot(slot);

        schedule.IsAvailable(slot).Should().BeTrue();
    }

    [Fact]
    public void ReleaseSlot_NonExistentSlot_ThrowsDomainException()
    {
        var schedule = CreateSchedule();

        var act = () => schedule.ReleaseSlot(SlotAt(10));

        act.Should().Throw<DomainException>()
            .WithMessage("*não estava reservado*");
    }
}