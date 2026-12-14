using FinBooKeApp.Data.Models;

namespace FinBooKeApp.Core.Services.Categories.Builder;

public class CategoryLimitBuilder
{
    public CategoryLimit CategoryLimit { get; }

    public CategoryLimitBuilder(CategoryLimit limit)
    {
        CategoryLimit = new CategoryLimit();
        SetId(limit.Id);
        SetCategoryId(limit.CategoryId);
        SetAmount(limit.Amount);
        SetStartDate(limit.Start);
        SetTimePeriod(limit.Period);
        CategoryLimit.CreatedAt = limit.CreatedAt;
        CategoryLimit.ModifiedAt = limit.ModifiedAt;
    }

    public CategoryLimitBuilder(Guid categoryId)
    {
        CategoryLimit = new CategoryLimit();
        SetCategoryId(categoryId);
    }

    public CategoryLimitBuilder SetAmount(decimal amount)
    {
        if (amount <= 0m)
            throw new ArgumentException("Invalid amount property");
        CategoryLimit.Amount = amount;
        CategoryLimit.ModifiedAt = DateTime.UtcNow;
        return this;
    }

    public CategoryLimitBuilder SetTimePeriod(TimePeriod timePeriod)
    {
        CategoryLimit.Period = timePeriod;
        CategoryLimit.ModifiedAt = DateTime.UtcNow;
        return this;
    }

    public CategoryLimitBuilder SetStartDate(DateTime startDate)
    {
        CategoryLimit.Start = startDate;
        CategoryLimit.ModifiedAt = DateTime.UtcNow;
        return this;
    }

    public CategoryLimitBuilder SetId(Guid id)
    {
        if (id == Guid.Empty)
            throw new ArgumentException("Invalid id property");
        CategoryLimit.Id = id;
        CategoryLimit.ModifiedAt = DateTime.UtcNow;
        return this;
    }

    public CategoryLimitBuilder SetCategoryId(Guid categoryId)
    {
        if (categoryId == Guid.Empty)
            throw new ArgumentException("Invalid categoryId property");
        CategoryLimit.CategoryId = categoryId;
        CategoryLimit.ModifiedAt = DateTime.UtcNow;
        return this;
    }

    public CategoryLimitBuilder SetDeactivatedAt(DateTime? deactivatedAt)
    {
        CategoryLimit.DeactivatedAt = deactivatedAt;
        CategoryLimit.ModifiedAt = DateTime.UtcNow;
        return this;
    }
}
