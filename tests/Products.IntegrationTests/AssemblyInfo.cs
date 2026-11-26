using Xunit;

// All scenarios share a single database, so they must not run in parallel.
[assembly: CollectionBehavior(DisableTestParallelization = true)]
