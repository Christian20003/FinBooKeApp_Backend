using FinBooKeApp.Core.Services.Categories.Models;
using FinBooKeApp.Data.Models;

namespace FinBooKeApp.Core.Services.Categories;

public partial class CategoryService : ICategoryService
{
    private static bool NeedsNewLimitEntry(CategoryLimit limit)
    {
        var now = DateTime.UtcNow;
        var period = GetLimitPeriodValue(limit.Period);
        return limit.Start.AddMonths(period) < now;
    }

     private async Task<ServiceResultCode> ValidateCreateCategoryAsync(
        CreateCategoryParams param,
        List<Category> categories,
        List<CategoryLimit> limits,
        CancellationToken cancellationToken
    )
    {
        if (DoesCategoryExist(param.Name, categories))
            return ServiceResultCode.CATEGORY_ALREADY_EXIST;
        var result = IsParentValid(param.ParentId, categories);
        if (result != ServiceResultCode.OK)
            return result;
        result = AreChildrenValid(param.ChildrenIds, categories);
        if (result != ServiceResultCode.OK)
            return result;
        result = IsLimitAmountValid(param.LimitAmount, param.ChildrenIds, limits);
        if (result != ServiceResultCode.OK)
            return result;
        return await ExistCycle(param.ParentId, param.ChildrenIds, param.UserId, cancellationToken);
    }

    private async Task<ServiceResultCode> ExistCycle(
        Guid? parentId,
        List<Guid>? childrenIds,
        Guid userId,
        CancellationToken cancellationToken
    )
    {
        if (parentId == null || childrenIds == null)
            return ServiceResultCode.OK;
        while (true)
        {
            if (childrenIds.Contains(parentId.Value))
                return ServiceResultCode.INVALID_CATEGORY_DEPENDENCY;
            var category = await _categoryCollection.SelectParentAsync(
                parentId.Value,
                userId,
                cancellationToken
            );
            if (category is null)
                return ServiceResultCode.OK;
            parentId = category.Id;
        }
    }

    private static ServiceResultCode IsParentValid(
        Guid? parentId,
        List<Category> categories
    )
    {
        if (parentId == null)
            return ServiceResultCode.OK;
        if (DoesCategoryExist(parentId.Value, categories))
            return ServiceResultCode.OK;
        return ServiceResultCode.PARENT_CATEGORY_DOES_NOT_EXIST;
    }

    private static ServiceResultCode AreChildrenValid(
        List<Guid>? childrenIds,
        List<Category> categories
    )
    {
        if (childrenIds == null)
            return ServiceResultCode.OK;
        if (ExistDuplicateId(childrenIds))
            return ServiceResultCode.DUPLICATE_CHILD_ID;
        foreach (var childId in childrenIds)
        {
            if (!DoesCategoryExist(childId, categories))
                return ServiceResultCode.CHILD_CATEGORY_DOES_NOT_EXIST;
        }
        return ServiceResultCode.OK;
    }

    private static ServiceResultCode IsLimitAmountValid(
        decimal? limitAmount,
        List<Guid>? childrenIds,
        List<CategoryLimit> limits
    )
    {
        if (limitAmount == null || childrenIds == null)
            return ServiceResultCode.OK;
        var childrenLimits = limits.Where(limit => childrenIds.Contains(limit.CategoryId)).ToList();
        if (IsLimitAmountValid(limitAmount.Value, childrenLimits))
            return ServiceResultCode.OK;
        return ServiceResultCode.INVALID_CATEGORY_LIMIT;
    }

    private static bool IsLimitAmountValid(decimal parentLimit, List<CategoryLimit> childrenLimits)
    {
        var totalLimit = 0.0m;
        foreach (var childLimit in childrenLimits)
        {
            totalLimit += childLimit.Amount;
        }
        return totalLimit <= parentLimit;
    }

    private static bool DoesCategoryExist(string name, List<Category> categories)
    {
        return categories.Any(category => category.Name == name);
    }

    private static bool DoesCategoryExist(Guid id, List<Category> categories)
    {
        return categories.Any(category => category.Id == id);
    }

    private static bool ExistDuplicateId(List<Guid> ids)
    {
        foreach (var id in ids)
        {
            if (ids.Count(elem => elem == id) > 1)
                return true;
        }
        return false;
    }
}