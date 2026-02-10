using System;

namespace ConsoleApp_day2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=========== Student Marks Evaluation System ==========");
            Console.Write("Enter number of students: ");
            int student_num = Convert.ToInt32(Console.ReadLine());

            
            Student[] students = new Student[student_num];

            for (int i = 0; i < student_num; i++)
            {
                Console.WriteLine($"\n Enter details for Student : {i + 1}");
                Console.Write("Enter student name: ");
                string name = Console.ReadLine();

                int[] marks = new int[3];
                for (int j = 0; j < 3; j++)
                {
                    Console.Write($"Enter marks for Subject {j + 1}: ");
                    marks[j] = Convert.ToInt32(Console.ReadLine());
                }


                students[i] = new Student();
                students[i].Name = name;
                students[i].Subject_Marks = marks;


                students[i].CalculateResult(out int total, out double average, out string grade);
                students[i].DisplayResult(total, average, grade);
            }
            Console.ReadLine();

          
        }
    }
}
