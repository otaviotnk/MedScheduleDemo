using FluentAssertions;
using MedSchedule.Domain.Scheduling.ValueObjects;
using MedSchedule.Domain.Shared;
using Xunit;

namespace MedSchedule.Tests.Scheduling;

public sealed class TimeSlotTests
{
    private static readonly DateTimeOffset Base = DateTimeOffset.UtcNow;

    // ── Criação ─────────────────────────────────────────────────────

    [Fact]
    public void Create_WithValidRange_Succeeds()
    {
        var act = () => TimeSlot.Create(Base, Base.AddMinutes(30));
        act.Should().NotThrow();
    }

    [Fact]
    public void Create_WithEndBeforeStart_ThrowsDomainException()
    {
        var act = () => TimeSlot.Create(Base, Base.AddMinutes(-10));
        act.Should().Throw<DomainException>().WithMessage("*posterior*");
    }

    [Fact]
    public void Create_WithDurationUnder15Minutes_ThrowsDomainException()
    {
        var act = () => TimeSlot.Create(Base, Base.AddMinutes(10));
        act.Should().Throw<DomainException>().WithMessage("*mínimo 15*");
    }

    [Fact]
    public void Create_WithDurationOver8Hours_ThrowsDomainException()
    {
        var act = () => TimeSlot.Create(Base, Base.AddHours(9));
        act.Should().Throw<DomainException>().WithMessage("*8 horas*");
    }

    // ── Sobreposição ─────────────────────────────────────────────────

    //[Fact]
    //public void OverlapsWith_OverlappingSlots_ReturnsTrue()
    //{
    //    var a = TimeSlot.Create(Base.AddHours(1), Base.AddHours(2));
    //    var b = TimeSlot.Create(Base.AddHours(1, 30), Base.AddHours(3));

    //    a.OverlapsWith(b).Should().BeTrue();
    //}

    [Fact]
    public void OverlapsWith_AdjacentSlots_ReturnsFalse()
    {
        var a = TimeSlot.Create(Base.AddHours(1), Base.AddHours(2));
        var b = TimeSlot.Create(Base.AddHours(2), Base.AddHours(3));

        a.OverlapsWith(b).Should().BeFalse();
    }

    [Fact]
    public void OverlapsWith_NonOverlappingSlots_ReturnsFalse()
    {
        var a = TimeSlot.Create(Base.AddHours(1), Base.AddHours(2));
        var b = TimeSlot.Create(Base.AddHours(3), Base.AddHours(4));

        a.OverlapsWith(b).Should().BeFalse();
    }

    [Fact]
    public void OverlapsWith_SlotContainedWithin_ReturnsTrue()
    {
        var outer = TimeSlot.Create(Base.AddHours(1), Base.AddHours(4));
        var inner = TimeSlot.Create(Base.AddHours(2), Base.AddHours(3));

        outer.OverlapsWith(inner).Should().BeTrue();
    }

    // ── Igualdade ────────────────────────────────────────────────────

    [Fact]
    public void Equality_SameStartAndEnd_AreEqual()
    {
        var a = TimeSlot.Create(Base, Base.AddHours(1));
        var b = TimeSlot.Create(Base, Base.AddHours(1));

        a.Should().Be(b);
    }

    [Fact]
    public void Equality_DifferentEnd_AreNotEqual()
    {
        var a = TimeSlot.Create(Base, Base.AddHours(1));
        var b = TimeSlot.Create(Base, Base.AddHours(2));

        a.Should().NotBe(b);
    }
}