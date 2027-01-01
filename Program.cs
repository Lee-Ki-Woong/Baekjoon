using System;

public class Program
{
    static int Main(string[] args)
    {
        string input = Console.ReadLine();

        int buddhistYear = int.Parse(input);
        
        int gregorianYear = buddhistYear - 543;

        Console.WriteLine(gregorianYear);

        return 0;
    }
}