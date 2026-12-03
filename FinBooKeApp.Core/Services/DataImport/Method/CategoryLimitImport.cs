using FinBooKeApp.Core.Shared.Logging;
using FinBooKeApp.Core.Shared.Result;
using FinBooKeApp.Data.Models;
using Microsoft.Extensions.Logging;

namespace FinBooKeApp.Core.Services.DataImport;

public partial class DataImportService : IDataImportService
{
    public async Task<Result<bool>> CategoryLimitImport(
        string filename,
        string path,
        CancellationToken cancellationToken
    )
    {
        LogImportCategoryLimit(filename, path);
        var fullPath = GetFullPath(path, filename);
        var parser = GetParser(filename);
        if (!fullPath.HasValue() || !parser.HasValue())
            return Result.Ok(false);
        var fileContent = _fileSystem.ReadAllText(fullPath.Value!);
        var categories = parser.Value!.Parse<CategoryLimit>(fileContent);
        foreach (var category in categories)
        {
            _categoryLimitCollection.Insert(category);
        }
        await _categoryLimitCollection.SaveAsync(cancellationToken);
        LogImportCategoryLimitSuccess(filename, path);
        return Result.Ok(true);
    }

    [LoggerMessage(
        EventId = LogEvents.DataImportCategoryLimit,
        Level = LogLevel.Information,
        Message = "DataImport: Import new category limit - {Filename}, {Path}"
    )]
    private partial void LogImportCategoryLimit(string filename, string path);

    [LoggerMessage(
        EventId = LogEvents.DataImportCategoryLimitSucess,
        Level = LogLevel.Information,
        Message = "DataImport: Successfully import new category limit - {Filename}, {Path}"
    )]
    private partial void LogImportCategoryLimitSuccess(string filename, string path);
}
