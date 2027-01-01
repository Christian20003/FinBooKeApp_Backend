using FinBooKeApp.Data.Models;

namespace FinBooKeApp.Tests.Mocks.Collections.Categories;

public class InMemoryCollection
{
    public readonly List<Category> Categories;
    public readonly List<CategoryLimit> CategoryLimits;
    public readonly Guid UserId = Guid.NewGuid();

    public readonly List<Category> TrackedCategories = [];
    public readonly List<CategoryLimit> TrackedCategoryLimits = [];

    public InMemoryCollection()
    {
        Categories =
        [
            new()
            {
                Id = Guid.Parse("43137093-2985-4ebe-9366-2bb1f1a6b147"),
                UserId = UserId,
                Name = "TestCategory",
                Color = "#ffffff",
                Children =
                [
                    Guid.Parse("ddbf8c12-54a4-42aa-9f14-870c692c2791"),
                    Guid.Parse("76391eaf-e639-4f74-bf27-54096023084a"),
                ],
            },
            new()
            {
                Id = Guid.Parse("ddbf8c12-54a4-42aa-9f14-870c692c2791"),
                UserId = UserId,
                Name = "TestSubCategory1",
                Color = "#000000",
            },
            new()
            {
                Id = Guid.Parse("76391eaf-e639-4f74-bf27-54096023084a"),
                UserId = UserId,
                Name = "TestSubCategory2",
                Color = "#aaaaaa",
            },
        ];

        CategoryLimits =
        [
            new()
            {
                CategoryId = Guid.Parse("43137093-2985-4ebe-9366-2bb1f1a6b147"),
                Amount = 500.0m,
                Start = DateTime.UtcNow,
                Period = TimePeriod.ONE_MONTH,
            },
            new()
            {
                CategoryId = Guid.Parse("ddbf8c12-54a4-42aa-9f14-870c692c2791"),
                Amount = 200.0m,
                Start = DateTime.UtcNow.AddDays(-10),
                Period = TimePeriod.THREE_MONTHS,
            },
            new()
            {
                CategoryId = Guid.Parse("76391eaf-e639-4f74-bf27-54096023084a"),
                Amount = 100.0m,
                Start = DateTime.UtcNow.AddDays(-2),
                Period = TimePeriod.FOUR_MONTHS,
            },
        ];
    }

    public Category GetParentCategory()
    {
        return Categories.First(item => item.Children.Any());
    }

    public Category GetChildCategory()
    {
        return Categories.First(item => !item.Children.Any());
    }

    public CategoryLimit GetLimit(Guid categoryId)
    {
        return CategoryLimits.First(item => item.CategoryId == categoryId);
    }

    public Category GetCategory(Guid categoryId)
    {
        return Categories.First(item => item.Id == categoryId);
    }

    public static CategoryLimit CreateCategoryLimit()
    {
        return new CategoryLimit
        {
            CategoryId = Guid.Parse("8b3532cc-0157-46ce-9b8f-f7bdba257fc6"),
            Amount = 100.0m,
            Start = DateTime.UtcNow,
            Period = TimePeriod.ONE_MONTH,
        };
    }
}
