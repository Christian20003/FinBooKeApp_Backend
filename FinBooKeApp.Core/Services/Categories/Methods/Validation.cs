using FinBooKeApp.Core.Services.Categories.Limits;
using FinBooKeApp.Core.Services.Categories.Models;
using FinBooKeApp.Core.Services.Categories.State;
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

    private static ServiceResultCode ValidateCreateCategory(
        CreateCategoryParams parameters,
        CategoryState state
    )
    {
        var existName = state.ExistCategoryName(parameters.Name);
        if (existName)
            return ServiceResultCode.CATEGORY_ALREADY_EXIST;
        var result = ValidateCategoryDependencies(
            parameters.ParentId,
            parameters.ChildrenIds,
            state
        );
        if (result != ServiceResultCode.OK)
            return result;
        if (parameters.LimitAmount == null || parameters.LimitTimePeriod == null)
            return ServiceResultCode.OK;
        return ValidateCategoryLimit(
            parameters.ParentId,
            parameters.ChildrenIds,
            parameters.LimitAmount.Value,
            parameters.LimitTimePeriod.Value,
            parameters.SynchronizeParents,
            state
        );
    }

    private static ServiceResultCode ValidateCategoryDependencies(
        Guid? parentId,
        List<Guid>? childrenIds,
        CategoryState state
    )
    {
        var existParent = state.ExistCategory(parentId);
        if (!existParent && parentId != null)
            return ServiceResultCode.PARENT_CATEGORY_DOES_NOT_EXIST;
        var existDuplicateChildId = ExistDuplicateId(childrenIds ?? []);
        if (existDuplicateChildId)
            return ServiceResultCode.DUPLICATE_CHILD_ID;
        var existChildren = childrenIds?.All(childId => state.ExistCategory(childId)) ?? false;
        if (!existChildren && childrenIds != null)
            return ServiceResultCode.CHILD_CATEGORY_DOES_NOT_EXIST;
        if (parentId == null || childrenIds == null)
            return ServiceResultCode.OK;
        var existCycle = state.CategoryTree.ExistCycle(parentId.Value, childrenIds);
        if (existCycle)
            return ServiceResultCode.INVALID_CATEGORY_DEPENDENCY;
        return ServiceResultCode.OK;
    }

    private static ServiceResultCode ValidateCategoryLimit(
        Guid? parentId,
        List<Guid>? childrenIds,
        decimal limitAmount,
        TimePeriod limitTimePeriod,
        bool synchronize,
        CategoryState state
    )
    {
        var normalizedLimit = CategoryLimitCalculator.NormalizeAmountValue(
            limitAmount,
            limitTimePeriod
        );
        var normalizedChildLimit = state.NormalizedLimitSum(childrenIds ?? []);
        if (normalizedLimit < normalizedChildLimit)
            return ServiceResultCode.INVALID_CATEGORY_LIMIT;
        if (parentId == null || synchronize)
            return ServiceResultCode.OK;
        var availableLimits = state.CategoryTree.AvailableNormalizedLimits(parentId.Value);
        var isLimitAvailable = availableLimits.All(limit => limit >= normalizedLimit);
        if (!isLimitAvailable)
            return ServiceResultCode.INVALID_CATEGORY_LIMIT;
        return ServiceResultCode.OK;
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
