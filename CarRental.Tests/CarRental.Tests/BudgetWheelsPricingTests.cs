using CarRental.Api.Providers;
using FluentAssertions;
using Xunit;

namespace CarRental.Tests;

public class BudgetWheelsPricingTests
{
    // Monday to Friday — 4 weekday nights (Mon, Tue, Wed, Thu)
    [Fact]
    public void WeekdayOnly_NoSurcharge_Applied()
    {
        var from = new DateOnly(2025, 1, 6);  // Monday
        var to = new DateOnly(2025, 1, 10); // Friday
        const decimal rate = 40.00m;

        var total = BudgetWheelsProvider.CalculateTotal(rate, from, to);

        total.Should().Be(160.00m); // 4 nights × £40
    }

    // Friday to Monday — 3 weekend nights (Fri, Sat, Sun)
    [Fact]
    public void WeekendOnly_AllNightsSurcharged()
    {
        var from = new DateOnly(2025, 1, 10); // Friday
        var to = new DateOnly(2025, 1, 13); // Monday
        const decimal rate = 40.00m;

        var total = BudgetWheelsProvider.CalculateTotal(rate, from, to);

        // 3 nights × £40 × 1.20 = £144
        total.Should().Be(144.00m);
    }

    // Monday to following Monday — mixed week (4 weekday + 3 weekend nights)
    [Fact]
    public void FullWeek_MixedNights_CorrectTotal()
    {
        var from = new DateOnly(2025, 1, 6);  // Monday
        var to = new DateOnly(2025, 1, 13); // Monday
        const decimal rate = 40.00m;

        var total = BudgetWheelsProvider.CalculateTotal(rate, from, to);

        // Mon, Tue, Wed, Thu = 4 × £40 = £160
        // Fri, Sat, Sun      = 3 × £48 = £144
        // Total              = £304
        total.Should().Be(304.00m);
    }

    // Single day — must not be rate × days (which would be wrong if multiplied)
    [Fact]
    public void SingleWeekendNight_SurchargeApplied()
    {
        var from = new DateOnly(2025, 1, 10); // Friday
        var to = new DateOnly(2025, 1, 11); // Saturday
        const decimal rate = 50.00m;

        var total = BudgetWheelsProvider.CalculateTotal(rate, from, to);

        total.Should().Be(60.00m); // £50 × 1.20
    }

    [Fact]
    public void SingleWeekdayNight_NoSurcharge()
    {
        var from = new DateOnly(2025, 1, 7); // Tuesday
        var to = new DateOnly(2025, 1, 8); // Wednesday
        const decimal rate = 50.00m;

        var total = BudgetWheelsProvider.CalculateTotal(rate, from, to);

        total.Should().Be(50.00m);
    }

    // Verify it's NOT just rate × days (the forbidden approach)
    [Fact]
    public void NotSimpleMultiplication_MixedWeek()
    {
        var from = new DateOnly(2025, 1, 6); // Monday
        var to = new DateOnly(2025, 1, 13);
        const decimal rate = 40.00m;
        var days = (to.DayNumber - from.DayNumber);

        var naiveTotal = rate * days;           // £280 — WRONG
        var correctTotal = BudgetWheelsProvider.CalculateTotal(rate, from, to); // £304 — correct

        correctTotal.Should().NotBe(naiveTotal);
        correctTotal.Should().Be(304.00m);
    }
}
