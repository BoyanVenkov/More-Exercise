double num1 = double.Parse(Console.ReadLine());
double num2 = double.Parse(Console.ReadLine());

if (num1 > num2)
{
    if (num1 - num2 > Math.Abs(0.000001))
    {
        Console.WriteLine("False");

    }
    else
    {
        Console.WriteLine("True");
    
    }
 

    }
if (num2 > num1)
{
    if (num2 - num1 < Math.Abs(0.000001))
    {
        Console.WriteLine("True");

    }
    else
    {
        Console.WriteLine("False");
    }
}