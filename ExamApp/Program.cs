using System;
using UniversityLibrary;

namespace ExamApp
{
    class Program
    {
        static void Main(string[] args)
        {
            Student s1 = new Student(
                101,
                "Rahul",
                "MCA",
                "Computer Science"
            );

            Console.WriteLine("Exam Application");
            Console.WriteLine("----------------");

            s1.DisplayDetails();

            Console.ReadKey();
        }
    }
}