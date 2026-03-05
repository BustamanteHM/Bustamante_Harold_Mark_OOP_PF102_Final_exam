using System;
using System.Collections.Generic;

namespace MyConsole;




class Program
{
    static void Main()
    {
        List<Student> students = new List<Student>();
        List<Instructor> instructors = new List<Instructor>();

        string choice;
        do
        {
            Console.WriteLine("Choose an option:");
            Console.WriteLine("1. Add Student");
            Console.WriteLine("2. Add Instructor");
            Console.WriteLine("3. Display All");
            Console.WriteLine("4. Exit");
            choice = Console.ReadLine();

            if (choice == "1")
            {
                Student student = new Student();
                Console.WriteLine("Add Student:");
                Console.Write("ID: ");
                student.ID = Convert.ToInt32(Console.ReadLine());
                Console.Write("Name: ");
                student.Name = Console.ReadLine();
                Console.Write("Age: ");
                student.Age = Convert.ToInt32(Console.ReadLine());
                Console.Write("Course: ");
                student.Course = Console.ReadLine();
                students.Add(student);
                Console.WriteLine("Student added successfully.");
            }
            else if (choice == "2")
            {
                Instructor instructor = new Instructor();
                Console.WriteLine("Add Instructor:");
                Console.Write("ID: ");
                instructor.ID = Convert.ToInt32(Console.ReadLine());
                Console.Write("Name: ");
                instructor.Name = Console.ReadLine();
                Console.Write("Age: ");
                instructor.Age = Convert.ToInt32(Console.ReadLine());
                Console.Write("Dept: ");
                instructor.Dept = Console.ReadLine();
                Console.Write("Salary: ");
                instructor.Salary = Convert.ToDecimal(Console.ReadLine());
                instructors.Add(instructor);
                Console.WriteLine("Instructor added successfully.");
            }
            else if (choice == "3")
            {
                Console.WriteLine("Students:");
                foreach (var student in students)
                {
                    Console.WriteLine($"ID: {student.ID}, Name: {student.Name}, Age: {student.Age}, Course: {student.Course}");
                }
                Console.WriteLine("Instructors:");
                foreach (var instructor in instructors)
                {
                    Console.WriteLine($"ID: {instructor.ID}, Name: {instructor.Name}, Age: {instructor.Age}, Dept: {instructor.Dept}, Salary: {instructor.Salary:C}");
                }
            }
            else if (choice != "4")
            {
                Console.WriteLine("Invalid choice. Please try again.");
            }
        } while (choice != "4");
    }
}