
using ER_Assignment;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ER_Assignment
{
    internal class CRUDDEMO
    {
        Model1 db = new Model1();

        public void Display()

        {

            var employees = db.Employees.ToList();

            foreach (var e in employees)

            {

                Console.WriteLine($"{e.EmpId}  {e.EmpName}  {e.DeptName}  {e.Salary}  {e.YearOfJoining}");

            }

        }

        public void Insert()

        {

            Employee emp = new Employee();

            Console.WriteLine("Enter Employee ID:");

            emp.EmpId = Console.ReadLine();

            Console.WriteLine("Enter Employee Name:");

            emp.EmpName = Console.ReadLine();

            Console.WriteLine("Enter Department Name:");

            emp.DeptName = Console.ReadLine();

            Console.WriteLine("Enter Salary:");

            emp.Salary = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Enter Year Of Joining:");

            emp.YearOfJoining = Convert.ToInt32(Console.ReadLine());


            db.Employees.Add(emp);

            db.SaveChanges();

            Console.WriteLine("Employee Inserted Successfully");

        }

    }
}