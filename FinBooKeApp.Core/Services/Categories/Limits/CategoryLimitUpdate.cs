using FinBooKeApp.Data.Models;

namespace FinBooKeApp.Core.Services.Categories.Limits;

public record CategoryLimitUpdate
{
    public required Guid CategoryId { init; get; }
    public required decimal? Amount { init; get; }
    public required DateTime? StartDate { init; get; }
    public required TimePeriod? TimePeriod { init; get; }
}
