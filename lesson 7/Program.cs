using System;
using System.Collections.Generic;
using System.Text;
namespace lesson_7;
class Program
{
    static void Main()
    {
        int[] numbers = { 1, 5, 8, 3, 10, 2 };

        ICalc calc = new Array1(numbers);

        Console.WriteLine("Less than 5: " + calc.Less(5));
        Console.WriteLine("Greater than 5: " + calc.Greater(5));
    }
}

class Program2
{
    static void Main()
    {
        IValidator passwordValidator =
            new PasswordValidator("Test1234");

        Console.WriteLine("Password valid: " + passwordValidator.Validate());
    }
}
