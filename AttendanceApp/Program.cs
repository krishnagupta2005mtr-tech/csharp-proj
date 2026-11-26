using System;
using UniversityLibrary;

class Program
{
    static void Main(string[] args)
    {
        Student s1 = new Student(102, "Amit", "MCA", "Computer Science");

        s1.DisplayDetails();

        Console.ReadKey();
    }
}