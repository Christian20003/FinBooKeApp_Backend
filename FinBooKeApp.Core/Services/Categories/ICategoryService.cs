using FinBooKeApp.Core.Services.Categories.Models;
using FinBooKeApp.Core.Shared.Result;

namespace FinBooKeApp.Core.Services.Categories;

public interface ICategoryService
{
    public Task<Result<UpdateCategoryResult, ServiceResultCode>> CreateCategoryAsync(
        CreateCategoryParams parameters,
        CancellationToken cancellationToken
    );
    public Task<Result<CategorySummary, ServiceResultCode>> GetCategoryAsync(
        Guid id,
        Guid userId,
        CancellationToken cancellationToken
    );
    public Task<Result<List<CategorySummary>, ServiceResultCode>> GetCategoriesAsync(
        Guid userId,
        CancellationToken cancellationToken
    );
}
