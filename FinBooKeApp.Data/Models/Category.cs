namespace FinBooKeApp.Data.Models;

public class Category
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid UserId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Color { get; set; } = string.Empty;
    public IEnumerable<Guid> Children { get; set; } = [];
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime ModifiedAt { get; set; } = DateTime.UtcNow;
}

public class CategoryLimit
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid CategoryId { get; set; }
    public decimal Amount { get; set; }
    public TimePeriod Period { get; set; }
    public DateTime Start { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime ModifiedAt { get; set; } = DateTime.UtcNow;
    public DateTime? DeactivatedAt { get; set; } = null;
}

public enum TimePeriod
{
    ONE_MONTH = 1,
    TWO_MONTHS = 2,
    THREE_MONTHS = 3,
    FOUR_MONTHS = 4,
    FIVE_MONTHS = 5,
    SIX_MONTHS = 6,
    SEVEN_MONTHS = 7,
    EIGHT_MONTHS = 8,
    NINE_MONTHS = 9,
    TEN_MONTHS = 10,
    ELEVEN_MONTHS = 11,
    TWELVE_MONTHS = 12,
}
