using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp_day2
{
    internal class Student
    {
         public string Name;
         public int[] Subject_Marks;
        public void CalculateResult(out int total, out double average, out string grade)
        {
            total = 0;
            foreach (int mark in Subject_Marks)
            {
                total += mark;
            }

            average = total / 3;

            if (average >= 90)
            {
                grade = "A+";
            }
            else if (average >= 80)
            {
                grade = "A";
            }
            else if (average >= 70)
            {
                grade = "B";
            }
            else if (average >= 60)
            {
                grade = "C";
            }
            else if (average >= 50)
            {
                grade = "D";
            }
            else
            {
                grade = "F";
            }
        }

        public void DisplayResult(int total, double average, string grade)
        {
            Console.WriteLine("\n Student Report");
            Console.WriteLine("---------------------------");
            Console.WriteLine($"Name          : {Name}");
            Console.WriteLine($"Total Marks   : {total}");
            Console.WriteLine($"Average       : {average}");
            Console.WriteLine($"Grade         : {grade}");
        }
    
    }
}
