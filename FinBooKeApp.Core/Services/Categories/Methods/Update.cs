using FinBooKeApp.Core.Services.Categories.Models;
using FinBooKeApp.Data.Models;

namespace FinBooKeApp.Core.Services.Categories;

public partial class CategoryService : ICategoryService
{
    private async Task<CreateCategoryResult> UpdateDatabaseAsync(
        CreateCategoryParams param,
        List<Category> categories,
        List<CategoryLimit> limits,
        CancellationToken cancellationToken
    )
    {
        var category = CreateCategory(param.Name, param.Color, param.UserId, param.ChildrenIds);
        CategoryLimit? limit = null;
        if (param.LimitAmount != null)
        {
            limit = CreateCategoryLimit(
                category.Id,
                param.LimitAmount.Value,
                param.LimitStartDate,
                param.LimitTimePeriod
            );
        }
        var parentLimit = AdjustParentLimit(param.ParentId, param.LimitAmount, limits);
        var oldParents = RemoveChildId(categories, param.ChildrenIds ?? []);
        var parent = AddChildId(category.Id, param.ParentId, categories);
        await _categoryCollection.SaveAsync(cancellationToken);
        return new CreateCategoryResult
        {
            CreatedCategory = category,
            CreatedLimit = limit,
            ModifiedCategories = parent == null ? oldParents : [.. oldParents, parent],
            ModifiedCategoryLimits = parentLimit == null ? [] : [parentLimit],
        };
    }

    private CategoryLimit? AdjustParentLimit(
        Guid? parentId,
        decimal? childLimit,
        List<CategoryLimit> limits
    )
    {
        if (parentId == null || childLimit == null)
            return null;
        var parentLimit = limits.FirstOrDefault(limit => limit.CategoryId == parentId.Value);
        if (parentLimit == null)
            return null;
        if (NeedsNewLimitEntry(parentLimit))
        {
            var newLimit = CreateCategoryLimit(
                parentId.Value,
                parentLimit.Amount + childLimit.Value,
                DateTime.UtcNow,
                parentLimit.Period
            );
            _categoryLimitCollection.Insert(newLimit);
            return newLimit;
        }
        parentLimit.Amount += childLimit.Value;
        _categoryLimitCollection.Update(parentLimit);
        return parentLimit;
    }
}
