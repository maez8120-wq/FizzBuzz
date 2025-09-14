using System;

class Program
{
    static void Main()
    {
        Console.Write("Fizz Buzz");
        Console.Write("\n Enter a number from 1 to 100: ");

        int userInput = Convert.ToInt32(Console.ReadLine());

        if (userInput % 3 == 0 && userInput % 5 > 0)
        {
            Console.Write("fizz");
        }
        else if (userInput % 5 == 0 && userInput % 3 > 0)
        {
            Console.Write("buzz");
        }
        else if (userInput % 3 == 0 && userInput % 5 == 0)
        {
            Console.Write("fizz buzz");
        }
        else
        {
            Console.Write($"{userInput}");
        }


    }
    
}