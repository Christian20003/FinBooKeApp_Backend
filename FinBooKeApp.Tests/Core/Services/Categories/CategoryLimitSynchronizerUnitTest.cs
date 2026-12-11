using FinBooKeApp.Core.Services.Categories.Limits;
using FinBooKeApp.Data.Models;
using FinBooKeApp.Tests.Mocks.Collections.Categories;

namespace FinBooKeApp.Tests.Core.Services.Categories;

public class CategoryLimitSynchronizerUnitTest
{
    private readonly List<CategoryLimit> _limits;

    public CategoryLimitSynchronizerUnitTest()
    {
        _limits = [];
    }

    [Theory]
    [InlineData(100.0, "2026-01-01", TimePeriod.SEVEN_MONTHS)]
    [InlineData(100.0, "2026-01-05", TimePeriod.ONE_MONTH)]
    [InlineData(200.0, "2026-01-01", TimePeriod.ONE_MONTH)]
    public void Synchronize_WhenCategoryLimitPropertyChanged_UpdateMainCategoryLimit(
        decimal amount,
        string startDate,
        TimePeriod timePeriod
    )
    {
        var limit = InMemoryCollection.CreateCategoryLimit();
        limit.Start = new DateTime(2026, 1, 1);
        _limits.Add(limit);
        var date = DateTime.Parse(startDate);
        var update = new CategoryLimitUpdate
        {
            CategoryId = limit.CategoryId,
            Amount = amount,
            StartDate = date,
            TimePeriod = timePeriod,
        };

        var (_, inserts) = CategoryLimitSynchronizer.Synchronize(_limits, update);

        var insert = inserts.First();
        Assert.Equal(update.CategoryId, insert.CategoryId);
        Assert.Equal(update.Amount, insert.Amount);
        Assert.Equal(update.StartDate, insert.Start);
        Assert.Equal(update.TimePeriod, insert.Period);
    }

    [Fact]
    public void Synchronize_WhenCategoryLimitIsTooOld_InsertNewCategoryLimit()
    {
        var limit = InMemoryCollection.CreateCategoryLimit();
        limit.Start = new DateTime(2026, 1, 1);
        _limits.Add(limit);
        var update = new CategoryLimitUpdate
        {
            CategoryId = limit.CategoryId,
            Amount = 300m,
            StartDate = limit.Start,
            TimePeriod = limit.Period,
        };

        var (updates, inserts) = CategoryLimitSynchronizer.Synchronize(_limits, update);

        Assert.NotEmpty(inserts);
        Assert.Empty(updates);
    }

    [Fact]
    public void Synchronize_WhenNoCategoryLimitExist_CreateNewCategoryLimit()
    {
        var limit = InMemoryCollection.CreateCategoryLimit();
        var update = new CategoryLimitUpdate
        {
            CategoryId = limit.CategoryId,
            Amount = limit.Amount,
            StartDate = limit.Start,
            TimePeriod = limit.Period,
        };

        var (updates, inserts) = CategoryLimitSynchronizer.Synchronize(_limits, update);

        Assert.NotEmpty(inserts);
        Assert.Empty(updates);
    }

    [Fact]
    public void Synchronize_WhenCategoryLimitShouldBeRemoved_DeactivateCurrentCategoryLimit()
    {
        var limit = InMemoryCollection.CreateCategoryLimit();
        _limits.Add(limit);
        var update = new CategoryLimitUpdate
        {
            CategoryId = limit.CategoryId,
            Amount = null,
            StartDate = null,
            TimePeriod = null,
        };

        var (updates, _) = CategoryLimitSynchronizer.Synchronize(_limits, update);

        Assert.NotEmpty(updates);
        var updateItem = updates.First();
        Assert.NotNull(updateItem.DeactivatedAt);
    }

    [Fact]
    public void Synchronize_WhenCategoryLimitIsFresh_UpdateExistingCategoryLimit()
    {
        var limit = InMemoryCollection.CreateCategoryLimit();
        _limits.Add(limit);
        var update = new CategoryLimitUpdate
        {
            CategoryId = limit.CategoryId,
            Amount = 300m,
            StartDate = limit.Start,
            TimePeriod = limit.Period,
        };

        var (updates, inserts) = CategoryLimitSynchronizer.Synchronize(_limits, update);

        Assert.NotEmpty(updates);
        Assert.Empty(inserts);
    }

    [Theory]
    [InlineData(2)]
    [InlineData(3)]
    [InlineData(4)]
    [InlineData(5)]
    public void Synchronize_WhenCategoryLimitHasDependentCategoryLimits_AdjustTheAmountsOfAllDependentCategoryLimits(
        int size
    )
    {
        var mainCategoryId = Guid.Empty;
        for (int i = 0; i < size; i++)
        {
            var categoryId = Guid.NewGuid();
            var limit = InMemoryCollection.CreateCategoryLimit();
            limit.CategoryId = categoryId;
            _limits.Add(limit);
            if (mainCategoryId == Guid.Empty)
                mainCategoryId = categoryId;
        }
        var update = new CategoryLimitUpdate
        {
            CategoryId = mainCategoryId,
            Amount = 300m,
            StartDate = DateTime.UtcNow,
            TimePeriod = TimePeriod.ONE_MONTH,
        };

        var (updates, _) = CategoryLimitSynchronizer.Synchronize(_limits, update);

        Assert.NotEmpty(updates);
        foreach (var item in updates)
        {
            Assert.Equal(300m, item.Amount);
        }
    }

    [Theory]
    [InlineData(TimePeriod.THREE_MONTHS, 33.34)]
    [InlineData(TimePeriod.FIVE_MONTHS, 20.0)]
    [InlineData(TimePeriod.SEVEN_MONTHS, 14.29)]
    [InlineData(TimePeriod.TEN_MONTHS, 10.0)]
    public void Synchronize_WhenCategoryLimitChangesTimePeriod_AdjustTheAmountOffDependentCategoryLimitsRelativeToItsTimePeriod(
        TimePeriod timePeriod,
        decimal expectedAmount
    )
    {
        var mainLimit = InMemoryCollection.CreateCategoryLimit();
        var depLimit = InMemoryCollection.CreateCategoryLimit();
        depLimit.CategoryId = Guid.NewGuid();
        _limits.Add(mainLimit);
        _limits.Add(depLimit);
        var update = new CategoryLimitUpdate
        {
            CategoryId = mainLimit.CategoryId,
            Amount = mainLimit.Amount,
            StartDate = mainLimit.Start,
            TimePeriod = timePeriod,
        };

        var (updates, _) = CategoryLimitSynchronizer.Synchronize(_limits, update);

        var depLimitUpdate = updates.First(item => item.Id != mainLimit.Id);
        Assert.Equal(expectedAmount, depLimitUpdate.Amount);
    }

    [Theory]
    [InlineData(TimePeriod.TWO_MONTHS, 300.0)]
    [InlineData(TimePeriod.FOUR_MONTHS, 500.0)]
    [InlineData(TimePeriod.SIX_MONTHS, 700.0)]
    [InlineData(TimePeriod.NINE_MONTHS, 1000.0)]
    public void Synchronize_WhenCategoryLimitChangesAmount_AdjustTheAmountOffDependentCategoryLimitsRelativeToItsTimePeriod(
        TimePeriod timePeriod,
        decimal expectedAmount
    )
    {
        var mainLimit = InMemoryCollection.CreateCategoryLimit();
        var depLimit = InMemoryCollection.CreateCategoryLimit();
        depLimit.CategoryId = Guid.NewGuid();
        depLimit.Period = timePeriod;
        _limits.Add(mainLimit);
        _limits.Add(depLimit);
        var update = new CategoryLimitUpdate
        {
            CategoryId = mainLimit.CategoryId,
            Amount = 200m,
            StartDate = mainLimit.Start,
            TimePeriod = mainLimit.Period,
        };

        var (updates, _) = CategoryLimitSynchronizer.Synchronize(_limits, update);

        var depLimitUpdate = updates.First(item => item.Id != mainLimit.Id);
        Assert.Equal(expectedAmount, depLimitUpdate.Amount);
    }

    [Fact]
    public void Synchronize_WhenSyncParentsIsFalse_UpdateOnlyMainCategoryLimit()
    {
        var mainLimit = InMemoryCollection.CreateCategoryLimit();
        var depLimit = InMemoryCollection.CreateCategoryLimit();
        depLimit.CategoryId = Guid.NewGuid();
        _limits.Add(mainLimit);
        _limits.Add(depLimit);
        var update = new CategoryLimitUpdate
        {
            CategoryId = mainLimit.CategoryId,
            Amount = 200m,
            StartDate = mainLimit.Start,
            TimePeriod = mainLimit.Period,
        };

        var (updates, _) = CategoryLimitSynchronizer.Synchronize(_limits, update, false);

        Assert.Single(updates);
    }

    [Fact]
    public void Synchronize_WhenCategoryLimitUpdateIsIdentical_KeepResultListsEmpty()
    {
        var mainLimit = InMemoryCollection.CreateCategoryLimit();
        var depLimit = InMemoryCollection.CreateCategoryLimit();
        depLimit.CategoryId = Guid.NewGuid();
        _limits.Add(mainLimit);
        //_limits.Add(depLimit);
        var update = new CategoryLimitUpdate
        {
            CategoryId = mainLimit.CategoryId,
            Amount = mainLimit.Amount,
            StartDate = mainLimit.Start,
            TimePeriod = mainLimit.Period,
        };

        var (updates, inserts) = CategoryLimitSynchronizer.Synchronize(_limits, update, false);

        Assert.Empty(updates);
        Assert.Empty(inserts);
    }
}
