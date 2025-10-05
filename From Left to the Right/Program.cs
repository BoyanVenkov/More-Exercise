int input = int.Parse(Console.ReadLine());

long number1 = 0;
long number2 = 0;


for (int i = 1; i <= input; i++)
{
    string[] numbers = Console.ReadLine().Split().ToArray();

    number1 = long.Parse(numbers[0]);
    number2 = long.Parse(numbers[1]);
    long printedNumber = 0;
    if (number1 > number2)
    {
        number1 = Math.Abs(number1);
        while (number1 > 0)
        {
            printedNumber += number1 % 10;
            number1 /= 10;
        }
    }
    else 
    {
        number2 = Math.Abs(number2);
        while (number2 > 0)
        {
            printedNumber += number2 % 10;
            number2 /= 10;
        
        }
    }


        Console.WriteLine(printedNumber);
}
