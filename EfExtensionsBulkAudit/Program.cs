using EfExtensionsBulkAudit;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Z.BulkOperations;

ServiceCollection services = new ServiceCollection();

services.AddSingleton<OracleContainer>();
services.AddLogging(log => log.SetMinimumLevel(LogLevel.Debug).AddConsole());
services.AddDbContext<BulkAuditDbContext>((sp, options) =>
{
    var oracleConnectionString = sp.GetRequiredService<OracleContainer>().ConnectionString;
    options
        .UseOracle(
            oracleConnectionString,
            oracle =>
            {
                // NOTE: Changing this doesn't seem to affect the outcome
                oracle.UseOracleSQLCompatibility(OracleSQLCompatibility.DatabaseVersion19);
            }
        )
        ;
    options.EnableSensitiveDataLogging();
});

var sp = services.BuildServiceProvider();

var logger = sp.GetRequiredService<ILoggerFactory>().CreateLogger("Program");

logger.LogInformation("Program started");

await sp.GetRequiredService<OracleContainer>().Start();

await using (var scope = sp.CreateAsyncScope())
{
    await scope.ServiceProvider.GetRequiredService<BulkAuditDbContext>().Database.MigrateAsync();
}

var entities = new[]
{
    new OrderDbo
    {
        Id = Guid.NewGuid()
    }
};

await using (var scope = sp.CreateAsyncScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<BulkAuditDbContext>();

    Action<BulkOperation<OrderDbo>> options =
        op =>
        {
// ================== ERROR HERE ===============
// Enable this option to see incorrect SQL is generated
// When disabled, bulk insert works correctly, but lacks the audit function
            op.UseAudit = true;
        };
    await dbContext.BulkInsertAsync(entities, options, CancellationToken.None);
}

logger.LogInformation("Program ended");