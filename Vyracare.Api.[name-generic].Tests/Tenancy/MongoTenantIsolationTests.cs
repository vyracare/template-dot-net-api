using MongoDB.Driver;
using [assembly-generic].Common.Tenancy;
using [assembly-generic].Infrastructure.Persistence;
using ResourceEntity = [assembly-generic].Features.[resource-generic].Shared.Domain.[resource-generic];
using Xunit;

namespace [assembly-generic].Tests.Tenancy;

public sealed class MongoIntegrationFactAttribute : FactAttribute
{
    public MongoIntegrationFactAttribute()
    {
        if (string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("TEST_MONGO_URI")))
            Skip = "Set TEST_MONGO_URI to an isolated MongoDB to run integration tests.";
    }
}

public sealed class MongoTenantIsolationTests
{
    private sealed class Tenant(string id) : ITenantContext { public string TenantId => id; }

    [MongoIntegrationFact]
    public async Task RecordsAreScopedToTenantForCreateAndReads()
    {
        var client = new MongoClient(Environment.GetEnvironmentVariable("TEST_MONGO_URI"));
        var databaseName = "template_isolation_" + Guid.NewGuid().ToString("N");
        var database = client.GetDatabase(databaseName);
        try
        {
            var a = new Mongo[resource-generic]Repository(database, new Tenant("tenant-a"));
            var b = new Mongo[resource-generic]Repository(database, new Tenant("tenant-b"));
            var one = await a.AddAsync(new ResourceEntity { Name = "from-a" });
            var two = await b.AddAsync(new ResourceEntity { Name = "from-b" });
            Assert.NotNull(await a.GetByIdAsync(one.Id!));
            Assert.Null(await b.GetByIdAsync(one.Id!));
            Assert.Null(await a.GetByIdAsync(two.Id!));
            Assert.Equal("from-a", Assert.Single(await a.ListAsync()).Name);
            Assert.Equal("from-b", Assert.Single(await b.ListAsync()).Name);
        }
        finally { await client.DropDatabaseAsync(databaseName); }
    }
}
