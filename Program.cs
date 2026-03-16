using System;

class Program
{
    static void Main(string[] args)
    {
        Random rand = new Random();

        Console.WriteLine("Greetings!");
        int[] numbers = new int[20];

        for (int i = 0; i < numbers.Length; i++)
        {
            numbers[i] = random.Next(1, 100);
        }

        Console.WriteLine("Random array:");

        for (int i = 0; i < numbers.Length; i++)
        {
            Console.Write(numbers[i] + " ");
        }
    }
}