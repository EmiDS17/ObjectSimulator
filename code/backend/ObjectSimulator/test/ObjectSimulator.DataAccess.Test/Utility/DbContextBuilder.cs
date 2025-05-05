using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace ObjectSimulator.DataAccess.Test.Utility;

internal sealed class DbContextBuilder
{
    private static readonly SqliteConnection Connection = new SqliteConnection("DataSource=:memory:");

    public static TestDbContext BuildTestDbContext()
    {
        var options = new DbContextOptionsBuilder<TestDbContext>()
            .UseSqlite(Connection)
            .UseLazyLoadingProxies()
            .Options;

        Connection.Open();

        return new TestDbContext(options);
    }
}
