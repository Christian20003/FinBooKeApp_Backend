using FinBooKeApp.Data.Models;

namespace FinBooKeApp.Core.Services.Categories.Limits;

public static class CategoryLimitSynchronizer
{
    public static (List<CategoryLimit> Updates, List<CategoryLimit> Inserts) Synchronize(
        List<CategoryLimit> limits,
        CategoryLimitUpdate update,
        bool syncParents = true
    )
    {
        var updates = new List<CategoryLimit>();
        var inserts = new List<CategoryLimit>();

        var mainLimit = limits.FirstOrDefault(limit => limit.CategoryId == update.CategoryId);
        var mainLimitUpdate = UpsertCategoryLimit(mainLimit, update);
        if (mainLimitUpdate == null)
            return (updates, inserts);
        if (mainLimit == null || mainLimitUpdate.Id != mainLimit.Id)
            inserts.Add(mainLimitUpdate);
        else
            updates.Add(mainLimitUpdate);
        if (!syncParents)
            return (updates, inserts);

        var monthlyChange = CalculateMonthlyAmountChange(
            mainLimit?.Amount,
            update.Amount,
            mainLimit?.Period,
            update.TimePeriod
        );
        foreach (var limit in limits)
        {
            if (limit.CategoryId == update.CategoryId)
                continue;
            var parentUpdate = new CategoryLimitUpdate
            {
                CategoryId = limit.CategoryId,
                Amount = CalculateNewAmount(limit.Amount, monthlyChange, limit.Period),
                StartDate = limit.Start,
                TimePeriod = limit.Period,
            };
            var limitUpdate = UpsertCategoryLimit(limit, parentUpdate);
            if (limitUpdate == null)
                continue;
            if (limitUpdate.Id != limit.Id)
                inserts.Add(limitUpdate);
            else
                updates.Add(limitUpdate);
        }
        return (updates, inserts);
    }

    private static CategoryLimit? UpsertCategoryLimit(
        CategoryLimit? state,
        CategoryLimitUpdate update
    )
    {
        if (!HasCategoryLimitChanged(state, update))
            return null;
        if (!NeedsNewLimitEntry(state))
        {
            return UpdateCategoryLimit(state!, update);
        }
        return new CategoryLimit
        {
            CategoryId = update.CategoryId,
            Amount = update.Amount!.Value,
            Start = update.StartDate!.Value,
            Period = update.TimePeriod!.Value,
        };
    }

    private static CategoryLimit UpdateCategoryLimit(
        CategoryLimit state,
        CategoryLimitUpdate update
    )
    {
        var newState = new CategoryLimit
        {
            Id = state.Id,
            CategoryId = state.CategoryId,
            Amount = state.Amount,
            Start = state.Start,
            Period = state.Period,
            CreatedAt = state.CreatedAt,
            ModifiedAt = state.ModifiedAt,
            DeactivatedAt = state.DeactivatedAt,
        };
        var activeNewState = IsCategoryLimitActive(update);
        var now = DateTime.UtcNow;
        if (!activeNewState)
        {
            newState.DeactivatedAt = now;
        }
        else
        {
            newState.Amount = update.Amount!.Value;
            newState.Start = update.StartDate!.Value;
            newState.Period = update.TimePeriod!.Value;
            newState.DeactivatedAt = null;
        }
        newState.ModifiedAt = now;
        return newState;
    }

    private static bool HasCategoryLimitChanged(CategoryLimit? state, CategoryLimitUpdate update)
    {
        var activeState = IsCategoryLimitActive(state);
        var activeNewState = IsCategoryLimitActive(update);
        if (!activeState && activeNewState)
            return true;
        if (activeState && !activeNewState)
            return true;
        if (state?.Amount != update.Amount)
            return true;
        if (state?.Start != update.StartDate)
            return true;
        if (state?.Period != update.TimePeriod)
            return true;
        return false;
    }

    private static bool IsCategoryLimitActive(CategoryLimit? limit)
    {
        return limit != null && limit.DeactivatedAt == null;
    }

    private static bool IsCategoryLimitActive(CategoryLimitUpdate update)
    {
        return update.Amount != null && update.StartDate != null && update.TimePeriod != null;
    }

    private static bool NeedsNewLimitEntry(CategoryLimit? limit)
    {
        if (limit == null)
            return true;
        var now = DateTime.UtcNow;
        var period = GetLimitPeriodValue(limit.Period);
        return limit.Start.AddMonths(period) < now;
    }

    private static int GetLimitPeriodValue(TimePeriod period)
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

    private static decimal CalculateMonthlyAmountChange(
        decimal? oldAmount,
        decimal? newAmount,
        TimePeriod? oldTimePeriod,
        TimePeriod? newTimePeriod
    )
    {
        var oldStateIsNull = oldAmount == null || oldTimePeriod == null;
        var newStateIsNull = newAmount == null || newTimePeriod == null;
        if (oldStateIsNull && newStateIsNull)
            return 0m;
        if (oldStateIsNull)
            return newAmount!.Value / GetLimitPeriodValue(newTimePeriod!.Value);
        if (newStateIsNull)
            return -(oldAmount!.Value / GetLimitPeriodValue(oldTimePeriod!.Value));
        var oldAmountMonthly = oldAmount!.Value / GetLimitPeriodValue(oldTimePeriod!.Value);
        var newAmountMonthly = newAmount!.Value / GetLimitPeriodValue(newTimePeriod!.Value);
        return Math.Ceiling((newAmountMonthly - oldAmountMonthly) * 100) / 100;
    }

    private static decimal CalculateNewAmount(
        decimal amount,
        decimal monthlyChange,
        TimePeriod timePeriod
    )
    {
        var actualChange = monthlyChange * GetLimitPeriodValue(timePeriod);
        return Math.Ceiling((amount + actualChange) * 100) / 100;
    }
}
