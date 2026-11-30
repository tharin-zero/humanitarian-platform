using Xunit;

namespace Domain.Tests;

public sealed class SqlServerFactAttribute : FactAttribute
{
    public SqlServerFactAttribute()
    {
        if (string.IsNullOrWhiteSpace(
                Environment.GetEnvironmentVariable(
                    "HUMANITARIAN_TEST_CONNECTION")))
        {
            Skip =
                "Set HUMANITARIAN_TEST_CONNECTION to run SQL Server integration tests.";
        }
    }
}
