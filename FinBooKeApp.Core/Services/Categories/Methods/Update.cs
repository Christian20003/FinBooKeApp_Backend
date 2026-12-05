using FinBooKeApp.Core.Services.Categories.Models;
using FinBooKeApp.Data.Models;

namespace FinBooKeApp.Core.Services.Categories;

public partial class CategoryService : ICategoryService
{
    private async Task<(List<Category>, List<CategoryLimit>)> UpdateDatabaseAsync(
        CreateCategoryParams param,
        List<Category> categories,
        List<CategoryLimit> limits,
        CancellationToken cancellationToken
    )
    {
        var categoryUpdates = new List<Category>();
        var limitUpdates = new List<CategoryLimit>();

        var category = CreateCategory(param.Name, param.Color, param.UserId, param.ChildrenIds);
        categoryUpdates.Add(category);
        if (param.LimitAmount != null)
        {
            var limit = CreateCategoryLimit(
                category.Id,
                param.LimitAmount.Value,
                param.LimitStartDate,
                param.LimitTimePeriod
            );
            limitUpdates.Add(limit);
        }
        if (param.ParentId != null)
        {
            var parent = AddChildId(category.Id, param.ParentId.Value, categories);
            categoryUpdates.Add(parent);
        }
        if (param.ParentId != null && param.LimitAmount != null)
        {
            var parentLimit = AdjustParentLimit(
                param.ParentId.Value,
                param.LimitAmount.Value,
                limits
            );
            if (parentLimit != null)
                limitUpdates.Add(parentLimit);
        }
        var oldParents = RemoveChildId(categories, param.ChildrenIds ?? []);
        categoryUpdates.AddRange(oldParents);

        await _categoryCollection.SaveAsync(cancellationToken);
        return (categoryUpdates, limitUpdates);
    }

    private CategoryLimit? AdjustParentLimit(
        Guid parentId,
        decimal childLimit,
        List<CategoryLimit> limits
    )
    {
        var parentLimit = limits.FirstOrDefault(limit => limit.CategoryId == parentId);
        if (parentLimit == null)
            return null;
        if (NeedsNewLimitEntry(parentLimit))
        {
            var newLimit = CreateCategoryLimit(
                parentId,
                parentLimit.Amount + childLimit,
                DateTime.UtcNow,
                parentLimit.Period
            );
            _categoryLimitCollection.Insert(newLimit);
            return newLimit;
        }
        parentLimit.Amount += childLimit;
        _categoryLimitCollection.Update(parentLimit);
        return parentLimit;
    }
}
