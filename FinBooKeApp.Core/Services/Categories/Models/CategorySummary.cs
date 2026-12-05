using FinBooKeApp.Data.Models;

namespace FinBooKeApp.Core.Services.Categories.Models;

public record CategorySummary
{
    public required Category Category { init; get; }
    public List<CategoryLimit> CategoryLimits { init; get; } = [];
}
