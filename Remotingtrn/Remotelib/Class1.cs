


using System;
using System.Collections.Generic;
using Remotingtrn;
 
namespace RemoteLib
{
   
    public class StudentServices : MarshalByRefObject, StudentService
    {
      
        private readonly Dictionary<int, Student> students = new Dictionary<int, Student>
        {
            [1] = new Student { Id = 1, Name = "kanishka", Class = "11TH", TotalMarks = 400 },
            [2] = new Student { Id = 2, Name = "deepa", Class = "10TH", TotalMarks = 320 },
            [3] = new Student { Id = 3, Name = "aswitha", Class = "12TH", TotalMarks = 330 },
            [4] = new Student { Id = 4, Name = "shalini", Class = "10TH", TotalMarks = 450 },
            [5] = new Student { Id = 5, Name = "reena", Class = "12TH", TotalMarks = 250 }
        };


   
        public void ShowAllStudents()
        {
            Console.WriteLine("----- All Students -----");
            foreach (var student in students.Values)
            {
                Console.WriteLine(student); 
            }
        }

       
        public Student GetStudent(int id)
        {
            if (id == 0)
            {
                return new Student { Id = 0, Name = "Default", Class = "NA", TotalMarks = 0 };
            }

            if (!students.ContainsKey(id))
            {
                throw new KeyNotFoundException($"Student with ID {id} not found.");
            }

            var student = students[id];

            if (student.TotalMarks < 300)
            {
                throw new InvalidOperationException(
                    $"Student {student.Name} has insufficient marks (<300).");
            }

            return student;
        }

       
        public override object InitializeLifetimeService() => null;
    }
}