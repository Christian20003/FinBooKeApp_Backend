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

    public static CreateCategoryResult GetCreateCategoryResult()
    {
        return new CreateCategoryResult
        {
            CreatedCategory = new Category
            {
                Id = Guid.Parse("70b8c735-0f58-4bcd-9f21-ff704ff7a522"),
                UserId = USER_ID,
                Name = "TestCategory",
                Color = "#ffffff",
            },
            CreatedLimit = new CategoryLimit
            {
                CategoryId = Guid.Parse("70b8c735-0f58-4bcd-9f21-ff704ff7a522"),
                Amount = 500.0m,
                Start = DateTime.UtcNow,
                Period = TimePeriod.ONE_MONTH,
            },
            ModifiedCategories =
            [
                new Category
                {
                    Id = Guid.Parse("0a68e580-898b-4740-b594-ccf112d19112"),
                    UserId = USER_ID,
                    Name = "TestParentCategory",
                    Color = "#000000",
                },
            ],
            ModifiedCategoryLimits =
            [
                new CategoryLimit
                {
                    CategoryId = Guid.Parse("0a68e580-898b-4740-b594-ccf112d19112"),
                    Amount = 1000.0m,
                    Start = DateTime.UtcNow,
                    Period = TimePeriod.ONE_MONTH,
                },
            ],
        };
    }

    public static GetCategoryResult GetCategoryResult()
    {
        return new GetCategoryResult
        {
            Category = new Category
            {
                Id = Guid.Parse("70b8c735-0f58-4bcd-9f21-ff704ff7a522"),
                UserId = USER_ID,
                Name = "TestCategory",
                Color = "#ffffff",
            },
            CategoryLimit =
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

    public static GetCategoriesResult GetCategoriesResult()
    {
        return new GetCategoriesResult
        {
            Categories =
            [
                new Category
                {
                    Id = Guid.Parse("70b8c735-0f58-4bcd-9f21-ff704ff7a522"),
                    UserId = Guid.Parse("7541438e-d201-4fa4-aed1-a8c253713e6e"),
                    Name = "TestCategory1",
                    Color = "#ffffff",
                },
                new Category
                {
                    Id = Guid.Parse("0a68e580-898b-4740-b594-ccf112d19112"),
                    UserId = Guid.Parse("7541438e-d201-4fa4-aed1-a8c253713e6e"),
                    Name = "TestCategory1",
                    Color = "#ffffff",
                },
            ],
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
        };
    }

    public static void SetReturnValueOfCreateCategoryAsync(
        Mock<ICategoryService> mock,
        CategoryServiceResultCode code
    )
    {
        mock.Setup(obj =>
                obj.CreateCategoryAsync(
                    It.IsAny<CreateCategoryParams>(),
                    It.IsAny<CancellationToken>()
                )
            )
            .ReturnsAsync(new Result<CreateCategoryResult, CategoryServiceResultCode>(code));
    }

    public static void SetReturnValueOfCreateCategoryAsync(
        Mock<ICategoryService> mock,
        CreateCategoryResult categoryResult
    )
    {
        mock.Setup(obj =>
                obj.CreateCategoryAsync(
                    It.IsAny<CreateCategoryParams>(),
                    It.IsAny<CancellationToken>()
                )
            )
            .ReturnsAsync(
                new Result<CreateCategoryResult, CategoryServiceResultCode>(categoryResult)
            );
    }

    public static void SetReturnValueOfGetCategoryAsync(
        Mock<ICategoryService> mock,
        CategoryServiceResultCode code
    )
    {
        mock.Setup(obj =>
                obj.GetCategoryAsync(
                    It.IsAny<Guid>(),
                    It.IsAny<Guid>(),
                    It.IsAny<CancellationToken>()
                )
            )
            .ReturnsAsync(new Result<GetCategoryResult, CategoryServiceResultCode>(code));
    }

    public static void SetReturnValueOfGetCategoryAsync(
        Mock<ICategoryService> mock,
        GetCategoryResult categoryResult
    )
    {
        mock.Setup(obj =>
                obj.GetCategoryAsync(
                    It.IsAny<Guid>(),
                    It.IsAny<Guid>(),
                    It.IsAny<CancellationToken>()
                )
            )
            .ReturnsAsync(new Result<GetCategoryResult, CategoryServiceResultCode>(categoryResult));
    }

    public static void SetReturnValueOfGetCategoriesAsync(
        Mock<ICategoryService> mock,
        CategoryServiceResultCode code
    )
    {
        mock.Setup(obj => obj.GetCategoriesAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Result<GetCategoriesResult, CategoryServiceResultCode>(code));
    }

    public static void SetReturnValueOfGetCategoriesAsync(
        Mock<ICategoryService> mock,
        GetCategoriesResult result
    )
    {
        mock.Setup(obj => obj.GetCategoriesAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Result<GetCategoriesResult, CategoryServiceResultCode>(result));
    }
}
