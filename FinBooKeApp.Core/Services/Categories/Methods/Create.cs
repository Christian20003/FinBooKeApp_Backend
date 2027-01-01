using FinBooKeApp.Core.Services.Categories.Models;
using FinBooKeApp.Core.Services.Categories.State;
using FinBooKeApp.Core.Shared.Result;
using FinBooKeApp.Data.Models;

namespace FinBooKeApp.Core.Services.Categories;

public partial class CategoryService : ICategoryService
{
    public async Task<Result<UpdateCategoryResult, ServiceResultCode>> CreateCategoryAsync(
        CreateCategoryParams parameters,
        CancellationToken cancellationToken
    )
    {
        LogCreateCategory(parameters.UserId, parameters.Name);
        var (categories, limits) = await LoadDataAsync(parameters.UserId, cancellationToken);
        var state = new CategoryState(categories, limits);
        var validation = ValidateCreateCategory(parameters, state);
        if (validation != ServiceResultCode.OK)
        {
            LogCreateCategoryFailure(parameters.UserId, parameters.Name, validation);
            return new Result<UpdateCategoryResult, ServiceResultCode>(validation);
        }
        var (categoryUpdates, limitUpdates) = await UpdateDatabaseAsync(
            parameters,
            categories,
            limits,
            cancellationToken
        );
        var primary = categoryUpdates.First(update => update.Name == parameters.Name);
        var dependencies = categoryUpdates.Where(update => update.Name != parameters.Name).ToList();
        var result = new UpdateCategoryResult
        {
            PrimaryEntity = GetCategorySummary(primary, limitUpdates),
            DependentEntites = GetCategorySummaries(dependencies, limitUpdates),
        };
        LogCreateCategorySuccess(parameters.UserId, parameters.Name);
        return new Result<UpdateCategoryResult, ServiceResultCode>(result);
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

    private Category AddChildId(Guid childId, Guid parentId, List<Category> categories)
    {
        var parent = categories.First(category => category.Id == parentId);
        parent.Children = [.. parent.Children, childId];
        _categoryCollection.Update(parent);
        return parent;
    }
}
