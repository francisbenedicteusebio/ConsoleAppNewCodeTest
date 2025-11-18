using ConsoleAppNewTest;
using ConsoleAppNewTest.Benchmarks;
using BenchmarkDotNet.Running;
using BenchmarkDotNet.Configs;
using BenchmarkDotNet.Jobs;
using BenchmarkDotNet.Toolchains.InProcess.NoEmit;

Console.WriteLine("=== Missing Number Finder - Demo ===\n");

// Constants
const int MAX_NUMBER = 50000;
const int EXCLUDED_NUMBER = 628;

// Step 1: Create array with missing number
Console.WriteLine("Step 1: Creating array with numbers 1 to 50,000 (excluding number 628)...");
var array = ArrayHelper.CreateArrayWithMissingNumber(MAX_NUMBER, EXCLUDED_NUMBER);
Console.WriteLine($"Array created with {array.Length} elements (randomized)\n");

// Step 2: Find missing number using all three implementations
Console.WriteLine("Step 2: Finding missing number using three different implementations:\n");

// Implementation 1: Sum-based
var result1 = MissingNumberFinder.FindMissingUsingSum(array, MAX_NUMBER);
Console.WriteLine($"1. Sum-based approach:      Missing number = {result1}");

// Implementation 2: XOR
var result2 = MissingNumberFinder.FindMissingUsingXOR(array, MAX_NUMBER);
Console.WriteLine($"2. XOR bitwise approach:    Missing number = {result2}");

// Implementation 3: LINQ
var result3 = MissingNumberFinder.FindMissingUsingLINQ(array, MAX_NUMBER);
Console.WriteLine($"3. LINQ-based approach:     Missing number = {result3}");

Console.WriteLine("\n completed running the 3 implementations.");

// Step 3: Run performance benchmarks
Console.WriteLine("\n" + new string('=', 70));
Console.WriteLine("Step 3: Running Performance Benchmarks");
Console.WriteLine(new string('=', 70));
Console.WriteLine("\nWould you like to run the performance benchmarks? (y/n)");
Console.Write("Your choice: ");

var choice = Console.ReadLine();
if (choice?.ToLower() == "y")
{
    Console.WriteLine("\nRunning benchmarks...\n");
    
    var config = DefaultConfig.Instance
        .AddJob(Job.Default.WithId("net9_0")
            .WithToolchain(InProcessNoEmitToolchain.Instance));
    
    BenchmarkRunner.Run<MissingNumberBenchmarks>(config);
}
else
{
    Console.WriteLine("\nBenchmarks skipped. To run benchmarks later, rebuild in Release mode and run:");
    Console.WriteLine("dotnet run -c Release");
}



Console.WriteLine(new string('=', 70));
Console.WriteLine("\nPress Enter to exit.");
Console.ReadLine();
