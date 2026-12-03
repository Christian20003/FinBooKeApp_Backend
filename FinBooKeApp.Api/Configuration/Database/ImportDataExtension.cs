using FinBooKeApp.Core.Services.DataImport;
using Microsoft.Extensions.Options;

namespace FinBooKeApp.Api.Configuration.Database;

public static class ImportDataExtension
{
    public static async Task<IServiceCollection> ImportData(
        this IServiceCollection services,
        CancellationToken cancellationToken
    )
    {
        var provider = services.BuildServiceProvider();
        var options = provider.GetRequiredService<IOptions<DataImport>>();
        var importService = provider.GetRequiredService<IDataImportService>();

        if (!options.Value.Import)
            return services;

        await importService.UserAccountImport("Users.json", options.Value.Path);
        await importService.CategoryImport("Category.json", options.Value.Path, cancellationToken);
        await importService.CategoryLimitImport(
            "CategoryLimit.json",
            options.Value.Path,
            cancellationToken
        );

        return services;
    }
}
