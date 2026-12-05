using FinBooKeApp.Core.Services.Categories.Models;
using FinBooKeApp.Data.Models;

namespace FinBooKeApp.Api.Controllers.Categories.Models;

public record CategoryResponseDTO
{
    public CategoryDTO Category { init; get; }
    public List<CategoryDTO> ModifiedCategories { init; get; } = [];

    public CategoryResponseDTO(UpdateCategoryResult result)
    {
        Category = new CategoryDTO(
            result.PrimaryEntity.Category,
            result.PrimaryEntity.CategoryLimits
        );
        foreach (var dependentCategory in result.DependentEntites)
        {
            ModifiedCategories.Add(
                new CategoryDTO(dependentCategory.Category, dependentCategory.CategoryLimits)
            );
        }
    }
}
