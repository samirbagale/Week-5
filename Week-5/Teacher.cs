using System;

class Teacher
{
    public string Name { get; set; } = string.Empty; // avoid null warning

    public virtual void Teaching()
    {
        Console.WriteLine("Teacher teaches in English.");
    }

    public sealed void SalaryInfo()   // Cannot be overridden
    {
        Console.WriteLine("General salary info.");
    }
}
