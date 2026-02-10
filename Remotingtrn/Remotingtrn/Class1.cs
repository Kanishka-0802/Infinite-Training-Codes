
using System;

using System.Threading.Tasks;
 
namespace Remotingtrn

{

    public interface StudentService

    {

        void ShowAllStudents();

        Student GetStudent(int id);

    }

    

    public class Student

    {

        public int Id { get; set; }

        public string Name { get; set; }

        public string Class { get; set; }

        public int TotalMarks { get; set; }

      

        public override string ToString() =>

            $"{Name}, Class: {Class}, Total Marks: {TotalMarks}";

    }

}

