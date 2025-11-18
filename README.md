# Missing Number Finder - Performance Comparison


## Problem Statement

1. Create an integer array containing numbers 1 to 50,000 excluding one number (3,000), then randomize the array
2. Write code that finds and returns the missing integer
3. Implement 3 different solutions (Sum-based, XOR bitwise, LINQ)
4. Write unit tests to ensure correctness
5. Write performance tests using BenchmarkDotNet
6. Performance tests exclude array creation and randomization
7. Analyze advantages and disadvantages of each implementation

## Running the Project

### Normal Execution
```bash
dotnet run
```

### Run in Release Mode (for accurate benchmarks)
```bash
dotnet run -c Release
```

### Run Unit Tests
```bash
dotnet test
```



### Expected Performance Results

| Method                 | Mean      | Error    | StdDev   | Rank | Gen0     | Gen1     | Gen2     | Allocated |
|----------------------- |----------:|---------:|---------:|-----:|---------:|---------:|---------:|----------:|
| 'Sum-based Approach'   |  14.25 us | 0.103 us | 0.092 us |    1 |        - |        - |        - |         - |
| 'XOR Bitwise Approach' |  27.65 us | 0.065 us | 0.051 us |    2 |        - |        - |        - |         - |
| 'LINQ-based Approach'  | 597.88 us | 8.185 us | 7.656 us |    3 | 249.0234 | 249.0234 | 249.0234 |  838556 B |



## Comparison & Analysis

### Sum-Based Approach ( RECOMMENDED Approach)
**Pros:**
- Fastest execution time
- Minimal memory usage
- Simple

**Cons:**
- Potential overflow with very large numbers (mitigated using `long`)


---

### XOR Bitwise Approach
**Pros:**
- Very fast
- No overflow issues
- Minimal memory usage

**Cons:**
- Less intuitive
- Harder to maintain

---

### LINQ-Based Approach
**Pros:**
- readable code
- Easy to understand

**Cons:**
- Significantly slower
- Higher memory allocation


## Prepared by: 
Francis Benedict Eusebio
Date: Nov. 18, 2025




