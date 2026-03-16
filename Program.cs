using System;

public static class StatisticsHelper
{
    public static int[] randArray(int n) {
        Random random = new Random();
        int[] numbers = new int[n];

        for (int i = 0; i < numbers.Length; i++)
        {
            numbers[i] = random.Next(1, 100);
        }

        return numbers;
    }

    public static void printArray(int[] arr) {
        for (int i = 0; i < arr.Length; i++)
        {
            Console.Write(arr[i] + " ");
        }
        Console.WriteLine("");
    }

    public static double CalculateAverage(int[] values)
    {
        if (values == null || values.Length == 0) { return 0; }
        int sum = 0;

        for (int i = 0; i < values.Length; i++)
        {
            sum += values[i];
        }

        return (double)sum / values.Length;
    }

    public static int CalculateMax(int[] values)
    {
        if (values == null || values.Length == 0) { return 0; }
        int max = values[0];

        for (int i = 1; i < values.Length; i++)
        {
            if (max < values[i])
            {
                max = values[i];
            }
        }

        return max;
    }

    public static int CalculateMin(int[] values)
    {
        if (values == null || values.Length == 0) { return 0; }

        int min = values[0];

        for (int i = 1; i < values.Length; i++)
        {
            if (min > values[i])
            {
                min = values[i];
            }
        }

        return min;
    }
    
}

class Program
{
    static void Main(string[] args)
    {

        Console.WriteLine("Greetings from both main and feature-conflict branches!");
        int[] numbers = StatisticsHelper.randArray(40);

        Console.WriteLine("Random array:");
        StatisticsHelper.printArray(numbers);

        Console.WriteLine("Average:" + StatisticsHelper.CalculateAverage(numbers));
        Console.WriteLine("Max:" + StatisticsHelper.CalculateMax(numbers));
        Console.WriteLine("Min: " + StatisticsHelper.CalculateMin(numbers));

    }
}