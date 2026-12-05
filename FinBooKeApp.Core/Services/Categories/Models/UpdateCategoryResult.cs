namespace FinBooKeApp.Core.Services.Categories.Models;

public record UpdateCategoryResult
{
    public required CategorySummary PrimaryEntity { init; get; }
    public List<CategorySummary> DependentEntites { init; get; } = [];
}
