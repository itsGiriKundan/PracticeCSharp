using System;

namespace Calculator
{
    public class Addition
    {
        public static void Sum()
        {

            Console.WriteLine("Enter the value of x");
            int x = int.Parse(Console.ReadLine()!);

        Console.WriteLine("Enter the value of only only y:");
        int y = int.Parse(Console.ReadLine()!);

        
 
        Console.WriteLine("Enter the value of z:");
        int z = int.Parse(Console.ReadLine()!);
        Console.WriteLine("Sum: " + (x + y + z));


        Console.WriteLine("Press any key to exit...");
        Console.ReadKey();
    }

    }
}


