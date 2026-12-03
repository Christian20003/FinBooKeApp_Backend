using FinBooKeApp.Core.Shared.Result;

namespace FinBooKeApp.Core.Services.DataImport;

public interface IDataImportService
{
    public Task<Result<bool>> UserAccountImport(string filename, string path);
    public Task<Result<bool>> CategoryImport(
        string filename,
        string path,
        CancellationToken cancellationToken
    );
    public Task<Result<bool>> CategoryLimitImport(
        string filename,
        string path,
        CancellationToken cancellationToken
    );
}
