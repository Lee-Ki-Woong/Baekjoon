using System;

public class Program
{
    static void Main(string[] args)
    {
        string input = Console.ReadLine();

        string[] inputs = input.Split();

        int firstNumber = int.Parse(inputs[0]);

        if(inputs.Length <= 1)
        {
            return;
        }

        int secondNumber = int.Parse(inputs[1]);

        int sum = firstNumber + secondNumber;

        Console.WriteLine(sum);

    }
}

