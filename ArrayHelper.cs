namespace ConsoleAppNewTest;

/// <summary>
/// Helper class for array creation and manipulation
/// </summary>
public static class ArrayHelper
{
    public static int[] CreateArrayWithMissingNumber(int maxNumber, int excludedNumber)
    {
        if (excludedNumber < 1 || excludedNumber > maxNumber)
        {
            throw new ArgumentException($"Excluded number must be between 1 and {maxNumber}");
        }

        // Create array with all numbers except the excluded one
        int[] numbers = new int[maxNumber - 1];
        int index = 0;
        
        for (int i = 1; i <= maxNumber; i++)
        {
            if (i != excludedNumber)
            {
                numbers[index++] = i;
            }
        }

        // Randomize the array using Fisher-Yates shuffle
        RandomizeArray(numbers);

        return numbers;
    }

    public static void RandomizeArray(int[] array)
    {
        Random random = new Random();
        int n = array.Length;
        
        for (int i = n - 1; i > 0; i--)
        {
            int j = random.Next(0, i + 1);
            // Swap (Fisher-Yates shuffle)
            (array[i], array[j]) = (array[j], array[i]);
        }
    }
}
