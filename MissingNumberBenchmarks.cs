using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Order;

namespace ConsoleAppNewTest.Benchmarks;

/// <summary>
/// Performance benchmarks for comparing the three implementations.
[MemoryDiagnoser]
[Orderer(SummaryOrderPolicy.FastestToSlowest)]
[RankColumn]
public class MissingNumberBenchmarks
{
    private int[]? _testArray;
    private const int MaxNumber = 50000;
    private const int ExcludedNumber = 628;

    /// <summary>
    /// Setup methods
    /// </summary>
    [GlobalSetup]
    public void Setup()
    {
        // this is excluded from benchmark
        _testArray = ArrayHelper.CreateArrayWithMissingNumber(MaxNumber, ExcludedNumber);
    }

    [Benchmark(Description = "Sum-based Approach")]
    public int FindMissingUsingSum()
    {
        return MissingNumberFinder.FindMissingUsingSum(_testArray!, MaxNumber);
    }

    [Benchmark(Description = "XOR Bitwise Approach")]
    public int FindMissingUsingXOR()
    {
        return MissingNumberFinder.FindMissingUsingXOR(_testArray!, MaxNumber);
    }

    [Benchmark(Description = "LINQ-based Approach")]
    public int FindMissingUsingLINQ()
    {
        return MissingNumberFinder.FindMissingUsingLINQ(_testArray!, MaxNumber);
    }
}
