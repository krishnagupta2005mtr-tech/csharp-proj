using System;

namespace UniversityLibrary
{
    public class Student
    {
        public int StudentId;
        public string StudentName;
        public string Course;
        public string Department;

        public Student(int id, string name, string course, string department)
        {
            StudentId = id;
            StudentName = name;
            Course = course;
            Department = department;
        }

        public void DisplayDetails()
        {
            Console.WriteLine("Student ID: " + StudentId);
            Console.WriteLine("Student Name: " + StudentName);
            Console.WriteLine("Course: " + Course);
            Console.WriteLine("Department: " + Department);
        }
    }
}