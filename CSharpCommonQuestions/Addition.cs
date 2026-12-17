using System;

public class Addition
{
    public static void Sum()
    {

        Console.WriteLine("Enter the value of x");
        int x = int.Parse(Console.ReadLine()!);

        Console.WriteLine("Enter the value of y:");
        int y = int.Parse(Console.ReadLine()!);
        Console.WriteLine("Sum: " + (x + y));
        Console.WriteLine("Press any key to exit...");
        Console.ReadKey();
    }

}


