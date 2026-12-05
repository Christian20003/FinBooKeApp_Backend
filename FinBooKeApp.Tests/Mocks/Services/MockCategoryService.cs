using FinBooKeApp.Core.Services.Categories;
using FinBooKeApp.Core.Services.Categories.Models;
using FinBooKeApp.Core.Shared.Result;
using FinBooKeApp.Data.Models;
using Moq;

namespace FinBooKeApp.Tests.Mocks.Services;

public static class MockCategoryService
{
    public static readonly Guid USER_ID = Guid.Parse("7541438e-d201-4fa4-aed1-a8c253713e6e");

    public static Mock<ICategoryService> GetMock()
    {
        return new Mock<ICategoryService>();
    }

    public static UpdateCategoryResult GetCreateCategoryResult()
    {
        return new UpdateCategoryResult
        {
            PrimaryEntity = new CategorySummary
            {
                Category = new Category
                {
                    Id = Guid.Parse("70b8c735-0f58-4bcd-9f21-ff704ff7a522"),
                    UserId = USER_ID,
                    Name = "TestCategory",
                    Color = "#ffffff",
                },
                CategoryLimits =
                [
                    new CategoryLimit
                    {
                        CategoryId = Guid.Parse("70b8c735-0f58-4bcd-9f21-ff704ff7a522"),
                        Amount = 500.0m,
                        Start = DateTime.UtcNow,
                        Period = TimePeriod.ONE_MONTH,
                    },
                ],
            },
            DependentEntites =
            [
                new CategorySummary
                {
                    Category = new Category
                    {
                        Id = Guid.Parse("0a68e580-898b-4740-b594-ccf112d19112"),
                        UserId = USER_ID,
                        Name = "TestParentCategory",
                        Color = "#000000",
                    },
                    CategoryLimits =
                    [
                        new CategoryLimit
                        {
                            CategoryId = Guid.Parse("0a68e580-898b-4740-b594-ccf112d19112"),
                            Amount = 1000.0m,
                            Start = DateTime.UtcNow,
                            Period = TimePeriod.ONE_MONTH,
                        },
                    ],
                },
            ],
        };
    }

    public static CategorySummary GetCategoryResult()
    {
        return new CategorySummary
        {
            Category = new Category
            {
                Id = Guid.Parse("70b8c735-0f58-4bcd-9f21-ff704ff7a522"),
                UserId = USER_ID,
                Name = "TestCategory",
                Color = "#ffffff",
            },
            CategoryLimits =
            [
                new CategoryLimit
                {
                    CategoryId = Guid.Parse("70b8c735-0f58-4bcd-9f21-ff704ff7a522"),
                    Amount = 1000.0m,
                    Start = DateTime.UtcNow,
                    Period = TimePeriod.ONE_MONTH,
                },
            ],
        };
    }

    public static List<CategorySummary> GetCategoriesResult()
    {
        return
        [
            new CategorySummary
            {
                Category = new Category
                {
                    Id = Guid.Parse("70b8c735-0f58-4bcd-9f21-ff704ff7a522"),
                    UserId = Guid.Parse("7541438e-d201-4fa4-aed1-a8c253713e6e"),
                    Name = "TestCategory1",
                    Color = "#ffffff",
                },
                CategoryLimits =
                [
                    new CategoryLimit
                    {
                        CategoryId = Guid.Parse("70b8c735-0f58-4bcd-9f21-ff704ff7a522"),
                        Amount = 1000.0m,
                        Start = DateTime.UtcNow,
                        Period = TimePeriod.ONE_MONTH,
                    },
                    new CategoryLimit
                    {
                        CategoryId = Guid.Parse("70b8c735-0f58-4bcd-9f21-ff704ff7a522"),
                        Amount = 500.0m,
                        Start = DateTime.UtcNow.AddMonths(-2),
                        Period = TimePeriod.ONE_MONTH,
                    },
                ],
            },
            new CategorySummary
            {
                Category = new Category
                {
                    Id = Guid.Parse("0a68e580-898b-4740-b594-ccf112d19112"),
                    UserId = Guid.Parse("7541438e-d201-4fa4-aed1-a8c253713e6e"),
                    Name = "TestCategory1",
                    Color = "#ffffff",
                },
            },
        ];
    }

    public static void SetReturnValueOfCreateCategoryAsync(
        Mock<ICategoryService> mock,
        ServiceResultCode code
    )
    {
        mock.Setup(obj =>
                obj.CreateCategoryAsync(
                    It.IsAny<CreateCategoryParams>(),
                    It.IsAny<CancellationToken>()
                )
            )
            .ReturnsAsync(new Result<UpdateCategoryResult, ServiceResultCode>(code));
    }

    public static void SetReturnValueOfCreateCategoryAsync(
        Mock<ICategoryService> mock,
        UpdateCategoryResult categoryResult
    )
    {
        mock.Setup(obj =>
                obj.CreateCategoryAsync(
                    It.IsAny<CreateCategoryParams>(),
                    It.IsAny<CancellationToken>()
                )
            )
            .ReturnsAsync(new Result<UpdateCategoryResult, ServiceResultCode>(categoryResult));
    }

    public static void SetReturnValueOfGetCategoryAsync(
        Mock<ICategoryService> mock,
        ServiceResultCode code
    )
    {
        mock.Setup(obj =>
                obj.GetCategoryAsync(
                    It.IsAny<Guid>(),
                    It.IsAny<Guid>(),
                    It.IsAny<CancellationToken>()
                )
            )
            .ReturnsAsync(new Result<CategorySummary, ServiceResultCode>(code));
    }

    public static void SetReturnValueOfGetCategoryAsync(
        Mock<ICategoryService> mock,
        CategorySummary categoryResult
    )
    {
        mock.Setup(obj =>
                obj.GetCategoryAsync(
                    It.IsAny<Guid>(),
                    It.IsAny<Guid>(),
                    It.IsAny<CancellationToken>()
                )
            )
            .ReturnsAsync(new Result<CategorySummary, ServiceResultCode>(categoryResult));
    }

    public static void SetReturnValueOfGetCategoriesAsync(
        Mock<ICategoryService> mock,
        ServiceResultCode code
    )
    {
        mock.Setup(obj => obj.GetCategoriesAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Result<List<CategorySummary>, ServiceResultCode>(code));
    }

    public static void SetReturnValueOfGetCategoriesAsync(
        Mock<ICategoryService> mock,
        List<CategorySummary> result
    )
    {
        mock.Setup(obj => obj.GetCategoriesAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Result<List<CategorySummary>, ServiceResultCode>(result));
    }
}
