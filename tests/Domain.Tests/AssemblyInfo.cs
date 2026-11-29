using Xunit;

// SQL Server integration tests intentionally share a disposable database and reset it.
// Keep test collections sequential so one test cannot drop another test's active database.
[assembly: CollectionBehavior(DisableTestParallelization = true)]
