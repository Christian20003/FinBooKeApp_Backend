using FinBooKeApp.Core.Shared.Logging;
using FinBooKeApp.Core.Shared.Result;
using FinBooKeApp.Data.Models;
using Microsoft.Extensions.Logging;

namespace FinBooKeApp.Core.Services.DataImport;

public partial class DataImportService : IDataImportService
{
    public async Task<Result<bool>> CategoryImport(
        string filename,
        string path,
        CancellationToken cancellationToken
    )
    {
        LogImportCategory(filename, path);
        var fullPath = GetFullPath(path, filename);
        var parser = GetParser(filename);
        if (!fullPath.HasValue() || !parser.HasValue())
            return Result.Ok(false);
        var fileContent = _fileSystem.ReadAllText(fullPath.Value!);
        var categories = parser.Value!.Parse<Category>(fileContent);
        foreach (var category in categories)
        {
            _categoryCollection.Insert(category);
        }
        await _categoryCollection.SaveAsync(cancellationToken);
        LogImportCategorySuccess(filename, path);
        return Result.Ok(true);
    }

    [LoggerMessage(
        EventId = LogEvents.DataImportCategory,
        Level = LogLevel.Information,
        Message = "DataImport: Import new category - {Filename}, {Path}"
    )]
    private partial void LogImportCategory(string filename, string path);

    [LoggerMessage(
        EventId = LogEvents.DataImportCategorySucess,
        Level = LogLevel.Information,
        Message = "DataImport: Successfully import new category - {Filename}, {Path}"
    )]
    private partial void LogImportCategorySuccess(string filename, string path);
}
