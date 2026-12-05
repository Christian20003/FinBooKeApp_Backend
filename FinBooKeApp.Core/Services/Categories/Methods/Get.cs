using FinBooKeApp.Core.Services.Categories.Models;
using FinBooKeApp.Core.Shared.Result;
using FinBooKeApp.Data.Models;

namespace FinBooKeApp.Core.Services.Categories;

public partial class CategoryService : ICategoryService
{
    public async Task<Result<CategorySummary, ServiceResultCode>> GetCategoryAsync(
        Guid id,
        Guid userId,
        CancellationToken cancellationToken
    )
    {
        LogGetCategory(userId, id);
        var category = await _categoryCollection.SelectAsync(id, userId, cancellationToken);
        if (category == null)
        {
            LogGetCategoryFailure(userId, id, ServiceResultCode.CATEGORY_DOES_NOT_EXIST);
            return new Result<CategorySummary, ServiceResultCode>(
                ServiceResultCode.CATEGORY_DOES_NOT_EXIST
            );
        }
        var limits = await _categoryLimitCollection.SelectByCategoryId(id, cancellationToken);
        var result = new CategorySummary { Category = category, CategoryLimits = limits };
        LogGetCategorySuccess(userId, id);
        return new Result<CategorySummary, ServiceResultCode>(result);
    }

    public async Task<Result<List<CategorySummary>, ServiceResultCode>> GetCategoriesAsync(
        Guid userId,
        CancellationToken cancellationToken
    )
    {
        LogGetCategories(userId);
        var categories = await _categoryCollection.SelectAsync(userId, cancellationToken);
        var ids = categories.Select(category => category.Id).ToList();
        var limits = await _categoryLimitCollection.SelectByCategoryId(ids, cancellationToken);
        var result = GetCategorySummaries(categories, limits);
        LogGetCategoriesSuccess(userId);
        return new Result<List<CategorySummary>, ServiceResultCode>(result);
    }

    private async Task<(List<Category>, List<CategoryLimit>)> LoadDataAsync(
        CreateCategoryParams param,
        CancellationToken cancellationToken
    )
    {
        var categories = new List<Category>();
        var limits = new List<CategoryLimit>();
        var ids = param.ChildrenIds ?? [];
        if (param.ParentId != null)
            ids.Add(param.ParentId.Value);
        await LoadCategoryAsync(param.Name, param.UserId, categories, cancellationToken);
        foreach (var categoryId in ids)
        {
            await LoadCategoryAsync(categoryId, param.UserId, categories, cancellationToken);
            await LoadParentCategoryAsync(categoryId, param.UserId, categories, cancellationToken);
            await LoadCategoryLimitAsync(categoryId, limits, cancellationToken);
        }
        return (categories, limits);
    }

    private async Task LoadCategoryAsync(
        Guid id,
        Guid userId,
        List<Category> categories,
        CancellationToken cancellationToken
    )
    {
        var category = await _categoryCollection.SelectAsync(id, userId, cancellationToken);
        if (category != null)
            categories.Add(category);
    }

    private async Task LoadCategoryAsync(
        string name,
        Guid userId,
        List<Category> categories,
        CancellationToken cancellationToken
    )
    {
        var category = await _categoryCollection.SelectAsync(name, userId, cancellationToken);
        if (category != null)
            categories.Add(category);
    }

    private async Task LoadParentCategoryAsync(
        Guid id,
        Guid userId,
        List<Category> categories,
        CancellationToken cancellationToken
    )
    {
        var category = await _categoryCollection.SelectParentAsync(id, userId, cancellationToken);
        if (category != null)
            categories.Add(category);
    }

    private async Task LoadCategoryLimitAsync(
        Guid categoryId,
        List<CategoryLimit> limits,
        CancellationToken cancellationToken
    )
    {
        var limit = await _categoryLimitCollection.SelectCurrentLimitByCategoryIdAsync(
            categoryId,
            cancellationToken
        );
        if (limit != null)
            limits.Add(limit);
    }

    private static List<CategorySummary> GetCategorySummaries(
        List<Category> categories,
        List<CategoryLimit> limits
    )
    {
        var result = new List<CategorySummary>();
        foreach (var category in categories)
        {
            var summary = GetCategorySummary(category, limits);
            result.Add(summary);
        }
        return result;
    }

    private static CategorySummary GetCategorySummary(Category category, List<CategoryLimit> limits)
    {
        return new CategorySummary
        {
            Category = category,
            CategoryLimits =
            [
                .. limits
                    .Where(limit => limit.CategoryId == category.Id)
                    .OrderByDescending(limit => limit.Start),
            ],
        };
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
}
