namespace DefaultNamespace;

public class Program
{
    Console.Write("Enter the Fibonacci number: ");
    int userInput = Convert.ToInt32(Console.ReadLine());

    if (userInput >= 1 && userInput <= 47)
    {
        int result = FibonacciNumberCalculation(userInput);
        Console.WriteLine($"Fibonacci number {userInput}: {result}");
    }
    else
        Console.WriteLine("Enter a number from 1 to 47.");

    int FibonacciNumberCalculation(int number)
    {
        if (number == 1) return 0;
        if (number == 2) return 1;

        return FibonacciNumberCalculation(number - 1) + FibonacciNumberCalculation(number - 2);
    }
}