using FinBooKeApp.Core.Shared.Logging;
using FinBooKeApp.Core.Shared.Result;
using FinBooKeApp.Data.Models;
using Microsoft.Extensions.Logging;

namespace FinBooKeApp.Core.Services.DataImport;

public partial class DataImportService : IDataImportService
{
    public async Task<Result<bool>> UserAccountImport(string filename, string path)
    {
        LogImportUserAccount(filename, path);
        var fullPath = GetFullPath(path, filename);
        var parser = GetParser(filename);
        if (!fullPath.HasValue() || !parser.HasValue())
            return Result.Ok(false);
        var fileContent = _fileSystem.ReadAllText(fullPath.Value!);
        var users = parser.Value!.Parse<UserAccount>(fileContent);
        for (int index = 0; index < users.Count(); index++)
        {
            var user = users.ElementAt(index);
            await AddUserAccount(user, index);
        }
        LogImportUserAccountSuccess(filename, path);
        return Result.Ok(true);
    }

    private async Task AddUserAccount(UserAccount userAccount, int index)
    {
        var email = userAccount.Email!;
        userAccount.Email = _protection.ProtectEmail(email);
        userAccount.EmailHash = _hashProvider.Hash(email);
        var password = userAccount.PasswordHash!;
        userAccount.PasswordHash = "";
        var result = await _accountCollection.CreateAccountAsync(userAccount, password);
        if (!result.Succeeded)
            LogInsertFailed(index);
    }

    [LoggerMessage(
        EventId = LogEvents.DataImportUserAccount,
        Level = LogLevel.Information,
        Message = "DataImport: Import new user - {Filename}, {Path}"
    )]
    private partial void LogImportUserAccount(string filename, string path);

    [LoggerMessage(
        EventId = LogEvents.DataImportUserAccountSucess,
        Level = LogLevel.Information,
        Message = "DataImport: Successfully import new user - {Filename}, {Path}"
    )]
    private partial void LogImportUserAccountSuccess(string filename, string path);
}
