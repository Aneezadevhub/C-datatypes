using System;
    class Program
{
    static void Main(string[] args)
    {
        string name = "Ali";
        int age = 20;
        bool isStudent = true;
        float height = 5.9f;
        char grade = 'A';
        decimal salary = 50000.50m;
        double weight = 70.5;

        Console.WriteLine("Name:" + name);
        Console.WriteLine(age);
        Console.WriteLine($"My height is {height}");
        Console.WriteLine(isStudent);
        Console.WriteLine("Grade:" + grade);
        Console.WriteLine($"Salary: {salary}");
        Console.WriteLine($"Weight: {weight}");


    }
}


