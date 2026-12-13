using System;

public class Program
{
    const string NotEnoughNumbers = "계산할 숫자 사이에 공백 하나를 추가해 입력해주세요.";
    const string NotInteger = "정수로 변환할 수 없는 값이 있습니다.";
    const string ResultOverflow = "결과값이 표현할 수 있는 범위를 넘어갔습니다.";

    static int Main(string[] args)
    {
        string input = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(input))
        {
            Console.Error.WriteLine(NotEnoughNumbers);
            return 1;
        }

        string[] inputSplit = input.Split();

        if (inputSplit.Length != 2)
        {
            Console.Error.WriteLine(NotEnoughNumbers);
            return 1;
        }

        if (int.TryParse(inputSplit[0], out int firstNumber) == false)
        {
            Console.Error.WriteLine(NotInteger);
            return 1;
        }

        if (int.TryParse(inputSplit[1], out int secondNumber) == false)
        {
            Console.Error.WriteLine(NotInteger);
            return 1;
        }

        int result;

        try
        {
            result = checked(firstNumber - secondNumber);
        }
        catch (OverflowException)
        {
            Console.Error.WriteLine(ResultOverflow);
            return 1;
        }

        Console.WriteLine(result);

        return 0;
    }
}