using Microsoft.Extensions.Logging;
using Testcontainers.Oracle;

namespace EfExtensionsBulkAudit;

public class OracleContainer
{
    private readonly Testcontainers.Oracle.OracleContainer _oracleDb;

    public OracleContainer(ILogger<OracleContainer> logger)
    {
        _oracleDb = new OracleBuilder().WithLogger(logger).Build();
    }

    public async Task Start()
    {
        await _oracleDb.StartAsync();
    }

    public string ConnectionString => _oracleDb.GetConnectionString();
}