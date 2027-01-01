using FinBooKeApp.Core.Services.Categories.Limits;
using FinBooKeApp.Data.Models;

namespace FinBooKeApp.Core.Services.Categories.State;

public class CategoryState(List<Category> categories, List<CategoryLimit> limits)
{
    public readonly CategoryTree CategoryTree = new(categories, limits);
    private readonly Dictionary<Guid, Category> _categories = categories.ToDictionary(category =>
        category.Id
    );
    private readonly Dictionary<Guid, CategoryLimit> _limits = limits.ToDictionary(limit =>
        limit.CategoryId
    );

    public decimal? NormalizedLimitSum(List<Guid> categoryIds)
    {
        decimal? result = null;
        foreach (var categoryId in categoryIds)
        {
            var hasLimit = _limits.TryGetValue(categoryId, out var limit);
            if (!hasLimit)
                continue;
            result ??= 0m;
            result += CategoryLimitCalculator.NormalizeAmountValue(limit!.Amount, limit.Period);
        }
        return result;
    }

    public bool ExistCategoryName(string name)
    {
        return _categories.Any(entry => entry.Value.Name == name);
    }

    public bool ExistCategory(Guid? id)
    {
        if (id == null)
            return false;
        return _categories.ContainsKey(id.Value);
    }
}
