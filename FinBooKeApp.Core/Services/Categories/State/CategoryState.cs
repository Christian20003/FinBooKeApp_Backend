using FinBooKeApp.Data.Models;

namespace FinBooKeApp.Core.Services.Categories.State;

public class CategoryState(List<Category> categories, List<CategoryLimit> limits)
{
    private readonly CategoryTree _categoryTree = new(categories, limits);
    private readonly Dictionary<Guid, Category> _categories = categories.ToDictionary(category =>
        category.Id
    );
    private readonly Dictionary<Guid, CategoryLimit> _limits = limits.ToDictionary(limit =>
        limit.CategoryId
    );
}
