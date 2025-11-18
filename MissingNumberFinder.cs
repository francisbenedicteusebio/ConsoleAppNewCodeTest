using System.Reflection;

namespace ConsoleAppNewTest;

/// <summary>
/// Provides 3 implementations to find a missing number in an array.
/// </summary>
public static class MissingNumberFinder
{
    /// <summary>
    /// Implementation 1: Mathematical Formula (Sum-based approach)
    /// </summary>
    public static int FindMissingUsingSum(int[] numbers, int maxNumber)
    {
        // Calculate the expected sum using the formula
        long expectedSum = (long)maxNumber * (maxNumber + 1) / 2;
        
        long actualSum = 0;
        foreach (int num in numbers)
        {
            actualSum += num;
        }

        // The missing number is: Expected Sum -Actual Sum
        return (int)(expectedSum - actualSum);
    }

    /// <summary>
    /// Implementation 2: XOR Bitwise Operation
    /// </summary>
    public static int FindMissingUsingXOR(int[] numbers, int maxNumber)
    {
        int xorResult = 0;
        
        // XOR all numbers from 1 to maxNumber
        for (int i = 1; i <= maxNumber; i++)
        {
            xorResult ^= i;
        }
        
        // XOR all numbers in the array
        foreach (int num in numbers)
        {
            xorResult ^= num;
        }
        
        // The result is the missing number
        return xorResult;
    }

    /// <summary>
    /// Implementation 3: LINQ-based approach using Except
    /// </summary>
    public static int FindMissingUsingLINQ(int[] numbers, int maxNumber)
    {
        var expectedNumbers = Enumerable.Range(1, maxNumber);
        var missingNumber = expectedNumbers.Except(numbers).FirstOrDefault();
        return missingNumber;
    }
}
