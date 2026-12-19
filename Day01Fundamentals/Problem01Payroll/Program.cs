//Console.WriteLine("Hello, World!");

using System.Net.WebSockets;
using System.Runtime.Intrinsics.Arm;
using System.Security.Cryptography;

Console.Write("Employee Name:");
string employeeName = Console.ReadLine()!;

int employeeId;
Console.Write("Employee ID:");
while(!int.TryParse(Console.ReadLine(), out employeeId)){
    Console.WriteLine("EmployeeID must be Integer.");
}

double basicSalary;
Console.Write("Basic Salary:");
while (true)
{
    if (!double.TryParse(Console.ReadLine(), out basicSalary))
    {
        Console.WriteLine("Basic salary must be a numerical value.");
    }
    else if (basicSalary <= 0)
    {
        Console.WriteLine("Basic Salary Must be greater than zero.");
    }
    else
    {
        break;
    }
}


double hraPercentage;
Console.Write("HRA percentage:");
while (true)
{
    if (!double.TryParse(Console.ReadLine()!, out hraPercentage))
    {
        System.Console.WriteLine("Please  numberical value only.");

    }
    else if(hraPercentage<0 || hraPercentage > 100)
    {
        Console.WriteLine("HRA percentage should be between 0 and 100.");
    }
    else
    {
        break;
    }

}

int specialAllowance;
Console.Write("Special Allowance");
while (true)
{
    if (!int.TryParse(Console.ReadLine()!, out specialAllowance))
    {
        Console.WriteLine("Please  numberical value only.");
    }
    else if (specialAllowance < 0)
    {
        Console.WriteLine("Special Allowance cannot be less than 0.");
    }
    else
    {
        break;
    }
}


Console.Write("Professional tax:");
int professionalTax;
while (true)
{
    if (!int.TryParse(Console.ReadLine()!, out professionalTax))
    {
        Console.WriteLine("Please  numberical value only.");
    }
    else if (professionalTax < 0)
    {
        Console.WriteLine("Professional tax cannot be negative.");
    }
    else
    {
        break;
    }
}


double basic = basicSalary;
Console.Write("Basic: ", basic);

double hra = basic * (hraPercentage / 100);
Console.Write("HRA", hra);

Console.Write($"Special allowance:{specialAllowance}");
Console.Write($"Gross monthly: {(basic + hra)}");
Console.Write($"Profession tax: {professionalTax}");
Console.Write($"Net Monthly: {((basic + hra) - professionalTax)}");
Console.Write($"Annual net: {12 * ((basic + hra) - professionalTax)}");


