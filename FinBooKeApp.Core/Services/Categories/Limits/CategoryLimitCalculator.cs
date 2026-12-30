using FinBooKeApp.Data.Models;

namespace FinBooKeApp.Core.Services.Categories.Limits;

public static class CategoryLimitCalculator
{
    public static int GetLimitPeriodValue(TimePeriod period)
    {
        return period switch
        {
            TimePeriod.ONE_MONTH => 1,
            TimePeriod.TWO_MONTHS => 2,
            TimePeriod.THREE_MONTHS => 3,
            TimePeriod.FOUR_MONTHS => 4,
            TimePeriod.FIVE_MONTHS => 5,
            TimePeriod.SIX_MONTHS => 6,
            TimePeriod.SEVEN_MONTHS => 7,
            TimePeriod.EIGHT_MONTHS => 8,
            TimePeriod.NINE_MONTHS => 9,
            TimePeriod.TEN_MONTHS => 10,
            TimePeriod.ELEVEN_MONTHS => 11,
            TimePeriod.TWELVE_MONTHS => 12,
            _ => 0,
        };
    }

    public static decimal NormalizeAmountValue(decimal amount, TimePeriod timePeriod)
    {
        return amount / GetLimitPeriodValue(timePeriod);
    }

    public static decimal DenormalizeAmountValue(decimal amount, TimePeriod timePeriod)
    {
        return amount * GetLimitPeriodValue(timePeriod);
    }

    public static decimal RoundAmount(decimal amount)
    {
        return Math.Ceiling(amount * 100) / 100;
    }

    public static decimal CalculateMonthlyAmountChange(
        decimal oldAmount,
        decimal newAmount,
        TimePeriod oldTimePeriod,
        TimePeriod newTimePeriod
    )
    {
        var oldAmountMonthly = NormalizeAmountValue(oldAmount, oldTimePeriod);
        var newAmountMonthly = NormalizeAmountValue(newAmount, newTimePeriod);
        var change = newAmountMonthly - oldAmountMonthly;
        return RoundAmount(change);
    }

    public static decimal CalculateNewAmount(
        decimal amount,
        decimal monthlyChange,
        TimePeriod timePeriod
    )
    {
        var actualChange = DenormalizeAmountValue(monthlyChange, timePeriod);
        var newAmount = amount + actualChange;
        return RoundAmount(newAmount);
    }
}
