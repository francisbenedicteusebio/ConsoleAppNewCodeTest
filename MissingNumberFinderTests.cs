using Xunit;

namespace ConsoleAppNewTest.Tests;

/// <summary>
/// Unit tests for MissingNumberFinder implementations.
/// </summary>
public class MissingNumberFinderTests
{
    private const int MaxNumber = 50000;
    private const int ExcludedNumber = 628;

    [Fact]
    public void FindMissingUsingSum_ShouldReturnCorrectMissingNumber()
    {
        // Arrange
        var array = ArrayHelper.CreateArrayWithMissingNumber(MaxNumber, ExcludedNumber);

        // Act
        int missing = MissingNumberFinder.FindMissingUsingSum(array, MaxNumber);

        // Assert
        Assert.Equal(ExcludedNumber, missing);
    }

    [Fact]
    public void FindMissingUsingXOR_ShouldReturnCorrectMissingNumber()
    {
        // Arrange
        var array = ArrayHelper.CreateArrayWithMissingNumber(MaxNumber, ExcludedNumber);

        // Act
        int missing = MissingNumberFinder.FindMissingUsingXOR(array, MaxNumber);

        // Assert
        Assert.Equal(ExcludedNumber, missing);
    }

    [Fact]
    public void FindMissingUsingLINQ_ShouldReturnCorrectMissingNumber()
    {
        // Arrange
        var array = ArrayHelper.CreateArrayWithMissingNumber(MaxNumber, ExcludedNumber);

        // Act
        int missing = MissingNumberFinder.FindMissingUsingLINQ(array, MaxNumber);

        // Assert
        Assert.Equal(ExcludedNumber, missing);
    }
}