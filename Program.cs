using System;

public class Program
{
    const string NotEnoughNumbers = "계산할 자연수 사이에 공백 하나를 추가해 입력해주세요.";
    const string NotUnsignedInteger = "자연수로 변환할 수 없는 값이 있습니다.";
    const string ResultOverflow = "결과값이 표현할 수 있는 범위를 넘어갔습니다.";

    static int Main(string[] args)
    {
        string input = Console.ReadLine();

        if (string.IsNullOrEmpty(input))
        {
            Console.WriteLine(NotEnoughNumbers);
            return 1;
        }

        string[] inputSplit = input.Split();

        if (inputSplit.Length != 2)
        {
            Console.Error.WriteLine(NotEnoughNumbers);
            return 1;
        }

        if (uint.TryParse(inputSplit[0], out uint firstNumber) == false)
        {
            Console.Error.WriteLine(NotUnsignedInteger);
            return 1;
        }

        if (uint.TryParse(inputSplit[1], out uint secondNumber) == false)
        {
            Console.Error.WriteLine(NotUnsignedInteger);
            return 1;
        }

        uint resultAdd;
        int resultSub;
        uint resultMul;
        uint resultDiv;
        uint resultRem;

        try
        {
            resultAdd = checked(firstNumber + secondNumber);
            resultSub = checked((int)firstNumber - (int)secondNumber);
            resultMul = checked(firstNumber * secondNumber);
            resultDiv = checked(firstNumber / secondNumber);
            resultRem = checked(firstNumber % secondNumber);
        }
        catch (OverflowException)
        {
            Console.Error.WriteLine(ResultOverflow);
            return 1;
        }

        Console.WriteLine(resultAdd);
        Console.WriteLine(resultSub);
        Console.WriteLine(resultMul);
        Console.WriteLine(resultDiv);
        Console.WriteLine(resultRem);

        return 0;
    }
}