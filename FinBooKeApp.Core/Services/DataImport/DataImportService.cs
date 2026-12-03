using FinBooKeApp.Core.Services.Categories;
using FinBooKeApp.Core.Shared.FileSystem.Interfaces;
using FinBooKeApp.Core.Shared.Logging;
using FinBooKeApp.Core.Shared.Parsing.Interfaces;
using FinBooKeApp.Core.Shared.Parsing.Models;
using FinBooKeApp.Core.Shared.Result;
using FinBooKeApp.Core.Shared.Security.Interfaces;
using FinBooKeApp.Data.Interfaces;
using Microsoft.Extensions.Logging;

namespace FinBooKeApp.Core.Services.DataImport;

public partial class DataImportService(
    IAccountCollection accountCollection,
    ICategoryCollection categoryCollection,
    ICategoryLimitCollection categoryLimitCollection,
    IParserFactory fileParserFactory,
    IFileSystem fileSystem,
    IDataProtection protection,
    IHashProvider hashProvider,
    ILogger<DataImportService> logger
) : IDataImportService
{
    private readonly IAccountCollection _accountCollection = accountCollection;
    private readonly ICategoryCollection _categoryCollection = categoryCollection;
    private readonly ICategoryLimitCollection _categoryLimitCollection = categoryLimitCollection;
    private readonly IParserFactory _fileParserFactory = fileParserFactory;
    private readonly IFileSystem _fileSystem = fileSystem;
    private readonly IDataProtection _protection = protection;
    private readonly IHashProvider _hashProvider = hashProvider;
    private readonly ILogger<DataImportService> _logger = logger;

    private static readonly Dictionary<string, ParserType> SUPPORTED_FORMAT_TYPES = new()
    {
        { ".json", ParserType.JSON },
        { ".xml", ParserType.XML },
        { ".csv", ParserType.CSV },
    };

    private Result<string> GetFullPath(string path, string filename)
    {
        var fullPath = _fileSystem.CombinePath(path, filename);
        if (_fileSystem.FileExists(fullPath))
            return Result.Ok(fullPath);
        LogMissingFile(filename);
        return Result.Error<string>();
    }

    private Result<IParser> GetParser(string filename)
    {
        var extension = _fileSystem.GetFileExtension(filename);
        var existType = SUPPORTED_FORMAT_TYPES.TryGetValue(extension, out var parserType);
        if (!existType)
        {
            LogUnsupportedFormat(filename);
            return Result.Error<IParser>();
        }
        var fileParser = _fileParserFactory.GetParser(parserType);
        return Result.Ok(fileParser);
    }

    [LoggerMessage(
        EventId = LogEvents.DataImportMissingData,
        Level = LogLevel.Information,
        Message = "DataImport: Missing data - {EntryNumber}"
    )]
    private partial void LogMissingData(int entryNumber);

    [LoggerMessage(
        EventId = LogEvents.DataImportMissingFile,
        Level = LogLevel.Information,
        Message = "DataImport: Missing file - {Filename}"
    )]
    private partial void LogMissingFile(string filename);

    [LoggerMessage(
        EventId = LogEvents.DataImportUnsupportedFormat,
        Level = LogLevel.Information,
        Message = "DataImport: Unsupported file type - {Filename}"
    )]
    private partial void LogUnsupportedFormat(string filename);

    [LoggerMessage(
        EventId = LogEvents.DataImportInsertFailed,
        Level = LogLevel.Information,
        Message = "DataImport: Entry could not be inserted - {EntryNumber}"
    )]
    private partial void LogInsertFailed(int entryNumber);
}
