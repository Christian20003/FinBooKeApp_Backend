using FinBooKeApp.Data.Interfaces;
using Microsoft.Extensions.Logging;

namespace FinBooKeApp.Core.Services.Categories;

public partial class CategoryService(
    ICategoryCollection categoryCollection,
    ICategoryLimitCollection categoryLimitCollection,
    ILogger<CategoryService> logger
) : ICategoryService
{
    private readonly ICategoryCollection _categoryCollection = categoryCollection;
    private readonly ICategoryLimitCollection _categoryLimitCollection = categoryLimitCollection;
    private readonly ILogger<CategoryService> _logger = logger;
}
