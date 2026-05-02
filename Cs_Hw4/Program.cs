using System;
using System.Text.RegularExpressions;
using Cs_Hw4;
Example1();
Example2();
Example3();
Example4();

void Example1()
{
    Console.WriteLine("Task-1");

    try
    {
        Console.WriteLine("1: Dec -> Bin");
        Console.WriteLine("2: Bin -> Dec");

        int choice = int.Parse(Console.ReadLine());
        Console.WriteLine("Enter number:");

        string input = Console.ReadLine();

        switch (choice)
        {
            case 1:
                int dec = int.Parse(input);
                Console.WriteLine(Convert.ToString(dec, 2));
                break;

            case 2:
                int bin = Convert.ToInt32(input, 2);
                Console.WriteLine(bin);
                break;

            default:
                Console.WriteLine("Wrong choice");
                break;
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine("Error: " + ex.Message);
    }
}

void Example2()
{
    Console.WriteLine("Task-2");

    try
    {
        string word = Console.ReadLine().ToLower();

        string[] words = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };

        int index = Array.IndexOf(words, word);

        if (index == -1)
            throw new Exception("Invalid word");

        Console.WriteLine(index);
    }
    catch (Exception ex)
    {
        Console.WriteLine("Error: " + ex.Message);
    }
}

void Example3()
{
    Console.WriteLine("Task-3");

    try
    {
        Passport p = new Passport(
            Console.ReadLine(),
            Console.ReadLine(),
            DateTime.Parse(Console.ReadLine())
        );

        p.Print();
    }
    catch (Exception ex)
    {
        Console.WriteLine("Error: " + ex.Message);
    }
}

void Example4()
{
    Console.WriteLine("Task-4");

    try
    {
        string input = Console.ReadLine().Replace(" ", "");

        string[] ops = { ">=", "<=", "==", "!=", ">", "<" };

        string op = null;

        foreach (var o in ops)
        {
            if (input.Contains(o))
            {
                op = o;
                break;
            }
        }

        if (op == null)
            throw new Exception("Invalid operator");

        string[] parts = input.Split(op);

        if (parts.Length != 2)
            throw new Exception("Invalid format");

        int a = int.Parse(parts[0]);
        int b = int.Parse(parts[1]);

        bool result = op switch
        {
            ">" => a > b,
            "<" => a < b,
            ">=" => a >= b,
            "<=" => a <= b,
            "==" => a == b,
            "!=" => a != b,
            _ => throw new Exception("Unknown operator")
        };

        Console.WriteLine(result);
    }
    catch (Exception ex)
    {
        Console.WriteLine("Error: " + ex.Message);
    }
}