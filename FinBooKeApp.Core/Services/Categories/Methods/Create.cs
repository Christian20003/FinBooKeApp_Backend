using FinBooKeApp.Core.Services.Categories.Models;
using FinBooKeApp.Core.Shared.Result;
using FinBooKeApp.Data.Models;

namespace FinBooKeApp.Core.Services.Categories;

public partial class CategoryService : ICategoryService
{
    public async Task<Result<CreateCategoryResult, ServiceResultCode>> CreateCategoryAsync(
        CreateCategoryParams parameters,
        CancellationToken cancellationToken
    )
    {
        LogCreateCategory(parameters.UserId, parameters.Name);
        var (categories, limits) = await LoadDataAsync(parameters, cancellationToken);
        var validation = await ValidateCreateCategoryAsync(
            parameters,
            categories,
            limits,
            cancellationToken
        );
        if (validation != ServiceResultCode.OK)
        {
            LogCreateCategoryFailure(parameters.UserId, parameters.Name, validation);
            return new Result<CreateCategoryResult, ServiceResultCode>(validation);
        }
        var result = await UpdateDatabaseAsync(parameters, categories, limits, cancellationToken);
        LogCreateCategorySuccess(parameters.UserId, parameters.Name);
        return new Result<CreateCategoryResult, ServiceResultCode>(result);
    }

    private Category CreateCategory(string name, string color, Guid userId, List<Guid>? children)
    {
        var category = new Category
        {
            Name = name,
            Color = color,
            UserId = userId,
            Children = children ?? [],
        };
        _categoryCollection.Insert(category);
        return category;
    }

    private CategoryLimit CreateCategoryLimit(
        Guid categoryId,
        decimal amount,
        DateTime? startDate,
        TimePeriod? monthlyPeriod
    )
    {
        var limit = new CategoryLimit
        {
            CategoryId = categoryId,
            Amount = amount,
            Start = startDate ?? DateTime.UtcNow,
            Period = monthlyPeriod ?? TimePeriod.ONE_MONTH,
        };
        _categoryLimitCollection.Insert(limit);
        return limit;
    }

    private Category? AddChildId(Guid childId, Guid? parentId, List<Category> categories)
    {
        if (parentId == null)
            return null;
        var parent = categories.FirstOrDefault(category => category.Id == parentId.Value);
        if (parent == null)
            return null;
        parent.Children = [.. parent.Children, childId];
        _categoryCollection.Update(parent);
        return parent;
    }
}
